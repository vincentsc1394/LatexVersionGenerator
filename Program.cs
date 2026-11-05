using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace LatexVersionGenerator
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
        }
    }

    // ============================================================
    //  資料模型
    // ============================================================
    public class ChoiceItem
    {
        public string Content = "";
        public char Type = 'N'; // N=普通, K=正確, F=固定
    }

    public class QuestionInfo
    {
        public string Label = "";
        public List<ChoiceItem> Choices = new List<ChoiceItem>();
    }

    public class VersionResult
    {
        public int[] Perm = { 1, 2, 3, 4 };
        public string LabelText = "(A)(B)(C)(D)";
        public string CorrectLetter = "A";
    }

    // ============================================================
    //  固定項關鍵詞
    // ============================================================
    public static class FixedKeywords
    {
        public static readonly string[] Keywords = new[]
        {
            "以上皆是", "以上皆非", "以上都對", "以上都不對",
            "all of the above", "none of the above",
            "both a and b", "neither a nor b",
            "none of these"
        };

        public static bool IsFixed(string content)
        {
            string lower = content.ToLowerInvariant();
            foreach (var kw in Keywords)
                if (lower.Contains(kw.ToLowerInvariant())) return true;
            return false;
        }
    }

    // ============================================================
    //  題庫解析 (同時支援舊格式 \choice 與新格式 \choiceA{})
    // ============================================================
    public static class BankParser
    {
        public static Dictionary<string, QuestionInfo> Parse(string path)
        {
            string text = File.ReadAllText(path, Encoding.UTF8);
            var result = new Dictionary<string, QuestionInfo>();

            var mcqRegex = new Regex(@"\\McQuestion\{([^}]+)\}", RegexOptions.Multiline);
            foreach (Match m in mcqRegex.Matches(text))
            {
                string label = m.Groups[1].Value.Trim();
                if (result.ContainsKey(label)) continue;

                int afterMcq = m.Index + m.Length;
                int beginIdx = text.IndexOf(@"\begin{choices}", afterMcq, StringComparison.Ordinal);
                if (beginIdx < 0) continue;

                string between = text.Substring(afterMcq, beginIdx - afterMcq);
                if (between.Contains(@"\csdef")) continue;

                int endIdx = text.IndexOf(@"\end{choices}", beginIdx, StringComparison.Ordinal);
                if (endIdx < 0) continue;

                int bodyStart = beginIdx + @"\begin{choices}".Length;
                string body = text.Substring(bodyStart, endIdx - bodyStart);

                var cmdRegex = new Regex(@"\\(KeyChoice|FixedKeyChoice|FixedChoice|choice)([ABCD])?(?=\s|\{)");
                var matches = cmdRegex.Matches(body);
                var items = new List<ChoiceItem>();

                for (int i = 0; i < matches.Count; i++)
                {
                    var mm = matches[i];
                    string cmdName = mm.Groups[1].Value;
                    int cs = mm.Index + mm.Length;
                    int ce = (i + 1 < matches.Count) ? matches[i + 1].Index : body.Length;
                    string raw = body.Substring(cs, ce - cs).Trim();
                    if (raw.StartsWith("{") && raw.EndsWith("}"))
                        raw = raw.Substring(1, raw.Length - 2).Trim();

                    var ci = new ChoiceItem { Content = raw };
                    switch (cmdName)
                    {
                        case "choice": ci.Type = 'N'; break;
                        case "KeyChoice": ci.Type = 'K'; break;
                        case "FixedChoice": ci.Type = 'F'; break;
                        case "FixedKeyChoice": ci.Type = 'P'; break;  // ★ 固定且正確
                    }
                    items.Add(ci);
                }

                // 二次判定：只針對沒有顯式標記、但含關鍵詞的 C/D 項
                for (int i = 0; i < items.Count && i < 4; i++)
                {
                    if (items.Count != 4) break;

                    char posChar = "ABCD"[i];
                    if ((posChar == 'C' || posChar == 'D') && FixedKeywords.IsFixed(items[i].Content))
                    {
                        if (items[i].Type == 'K') items[i].Type = 'P';   // 正確 → 固定且正確
                        else if (items[i].Type == 'N') items[i].Type = 'F'; // 普通 → 固定
                    }
                }

                result[label] = new QuestionInfo { Label = label, Choices = items };
            }

            return result;
        }
    }

    // ============================================================
    //  排列生成
    // ============================================================
    public static class PermGenerator
    {
        // 保留原有的 Generate 方法作為非 4 選項題目的備用
        public static VersionResult Generate(QuestionInfo q, int versionIdx, int globalSeed)
        {
            if (q.Choices.Count != 4)
            {
                return new VersionResult
                {
                    Perm = new[] { 1, 2, 3, 4 },
                    LabelText = "(A)(B)(C)(D)",
                    CorrectLetter = "?"
                };
            }

            if (versionIdx == 0)
            {
                return new VersionResult
                {
                    Perm = new[] { 1, 2, 3, 4 },
                    LabelText = "(A)(B)(C)(D)",
                    CorrectLetter = FindCorrectLetter(q, new[] { 1, 2, 3, 4 })
                };
            }

            var rng = new Random(globalSeed + q.Label.GetHashCode() + versionIdx * 9973);
            var movablePos = new List<int>();
            var targetPos = new List<int>();
            for (int i = 0; i < q.Choices.Count; i++)
            {
                if (q.Choices[i].Type == 'F' || q.Choices[i].Type == 'P') continue;
                movablePos.Add(i + 1);
                targetPos.Add(i + 1);
            }

            var shuffledTargets = targetPos.OrderBy(x => rng.Next()).ToList();
            var perm = new int[4];
            for (int i = 0; i < 4; i++) perm[i] = i + 1;
            for (int i = 0; i < movablePos.Count; i++)
                perm[shuffledTargets[i] - 1] = movablePos[i];

            return new VersionResult
            {
                Perm = perm,
                LabelText = BuildLabelText(perm),
                CorrectLetter = FindCorrectLetter(q, perm)
            };
        }

        // ★ 新增：根據「指定的目標答案位置」來產生排列
        public static int[] GeneratePerm(QuestionInfo q, int targetLetter, Random rng)
        {
            int correctIdx = -1;
            HashSet<int> fixedIndices = new HashSet<int>();
            for (int i = 0; i < 4; i++)
            {
                if (q.Choices[i].Type == 'K' || q.Choices[i].Type == 'P') correctIdx = i;
                if (q.Choices[i].Type == 'F' || q.Choices[i].Type == 'P') fixedIndices.Add(i);
            }

            int[] perm = new int[4];
            for (int i = 0; i < 4; i++) perm[i] = -1;

            // 將正確答案放在指定的目標位置 (targetLetter)
            perm[targetLetter] = correctIdx + 1;

            // 固定選項保持在原位
            foreach (int fix in fixedIndices)
            {
                if (fix != correctIdx)
                {
                    perm[fix] = fix + 1;
                }
            }

            List<int> remainingSources = new List<int>();
            List<int> remainingTargets = new List<int>();
            for (int i = 0; i < 4; i++)
            {
                if (perm[i] == -1) remainingTargets.Add(i);
                if (i != correctIdx && !fixedIndices.Contains(i)) remainingSources.Add(i);
            }

            // 剩下的選項隨機打亂
            remainingTargets = remainingTargets.OrderBy(x => rng.Next()).ToList();

            for (int i = 0; i < remainingSources.Count; i++)
            {
                perm[remainingTargets[i]] = remainingSources[i] + 1;
            }

            return perm;
        }

        public static string FindCorrectLetter(QuestionInfo q, int[] perm)
        {
            for (int i = 0; i < perm.Length; i++)
            {
                int origIdx = perm[i] - 1;
                if (origIdx >= 0 && origIdx < q.Choices.Count)
                {
                    char t = q.Choices[origIdx].Type;
                    if (t == 'K' || t == 'P') return "ABCD"[i].ToString();
                }
            }
            return "?";
        }

        public static string BuildLabelText(int[] perm)
        {
            var newLabels = new string[4];
            for (int i = 0; i < 4; i++)
                newLabels[i] = "ABCD"[perm[i] - 1].ToString();
            return "(" + string.Join(")(", newLabels) + ")";
        }
    }
    // ============================================================
    //  題庫轉換：舊格式 -> 新格式
    // ============================================================
    public static class BankConverter
    {
        public static string Convert(string path, out int convertedCount)
        {
            string text = File.ReadAllText(path, Encoding.UTF8);
            convertedCount = 0;

            var sb = new StringBuilder();
            int lastEnd = 0;

            var mcqRegex = new Regex(@"\\McQuestion\{([^}]+)\}", RegexOptions.Multiline);
            foreach (Match m in mcqRegex.Matches(text))
            {
                int afterMcq = m.Index + m.Length;
                int beginIdx = text.IndexOf(@"\begin{choices}", afterMcq, StringComparison.Ordinal);
                if (beginIdx < 0) continue;

                string between = text.Substring(afterMcq, beginIdx - afterMcq);
                if (between.Contains(@"\csdef")) continue;

                int endIdx = text.IndexOf(@"\end{choices}", beginIdx, StringComparison.Ordinal);
                if (endIdx < 0) continue;

                int bodyStart = beginIdx + @"\begin{choices}".Length;
                string body = text.Substring(bodyStart, endIdx - bodyStart);

                var items = new List<ChoiceItem>();
                var cmdRegex = new Regex(@"\\(KeyChoice|FixedKeyChoice|FixedChoice|choice)([ABCD])?(?=\s|\{)");
                var cmdMatches = cmdRegex.Matches(body);
                for (int i = 0; i < cmdMatches.Count; i++)
                {
                    var mm = cmdMatches[i];
                    string cmdName = mm.Groups[1].Value;
                    int cs = mm.Index + mm.Length;
                    int ce = (i + 1 < cmdMatches.Count) ? cmdMatches[i + 1].Index : body.Length;
                    string raw = body.Substring(cs, ce - cs).Trim();
                    if (raw.StartsWith("{") && raw.EndsWith("}"))
                        raw = raw.Substring(1, raw.Length - 2).Trim();

                    var ci = new ChoiceItem { Content = raw };
                    switch (cmdName)
                    {
                        case "choice": ci.Type = 'N'; break;
                        case "KeyChoice": ci.Type = 'K'; break;
                        case "FixedChoice": ci.Type = 'F'; break;
                        case "FixedKeyChoice": ci.Type = 'P'; break;  // ★
                    }
                    items.Add(ci);
                }

                // 二次判定：補上「有關鍵詞但沒顯式標記」的 C/D 項
                for (int i = 0; i < items.Count && i < 4; i++)
                {
                    char posChar = "ABCD"[i];
                    if ((posChar == 'C' || posChar == 'D') && FixedKeywords.IsFixed(items[i].Content))
                    {
                        if (items[i].Type == 'K') items[i].Type = 'P';
                        else if (items[i].Type == 'N') items[i].Type = 'F';
                    }
                }

                // 產生新格式
                var newCmds = new List<string>();
                for (int i = 0; i < items.Count; i++)
                {
                    char posChar = "ABCD"[i];
                    string newCmd;
                    if (items[i].Type == 'K')
                        newCmd = "\\KeyChoice" + posChar;
                    else if (items[i].Type == 'P')
                        newCmd = "\\FixedKeyChoice" + posChar;   // ★ 保留 Fixed 前綴
                    else if (items[i].Type == 'F')
                        newCmd = "\\FixedChoice" + posChar;
                    else
                        newCmd = "\\choice" + posChar;
                    newCmds.Add("\t\t" + newCmd + "{" + items[i].Content + "}");
                }

                string newBody = "\n" + string.Join("\n", newCmds) + "\n\t";
                sb.Append(text, lastEnd, bodyStart - lastEnd);
                sb.Append(newBody);
                lastEnd = endIdx;
                convertedCount++;
            }

            sb.Append(text, lastEnd, text.Length - lastEnd);
            return sb.ToString();
        }
    }

    // ============================================================
    //  對照檔產生器
    // ============================================================
    // ============================================================
    //  對照檔產生器 (★ 核心演算法修改)
    // ============================================================
    // ============================================================
    //  對照檔產生器 (★ 核心演算法修改)
    // ============================================================
    // ============================================================
    //  對照檔產生器
    // ============================================================
    public static class MapTexWriter
    {
        public static void Write(string outputPath, List<string> labelsInOrder,
            Dictionary<string, QuestionInfo> bank, int seed)
        {
            var rng = new Random(seed);

            // 第一階段：解析所有 4 選項題目，並記錄其屬性
            var validLabels = new List<string>();
            var validQuestions = new List<QuestionInfo>();
            var fixedIndicesDict = new Dictionary<string, HashSet<int>>();
            var correctIdxDict = new Dictionary<string, int>();

            foreach (var label in labelsInOrder)
            {
                if (!bank.TryGetValue(label, out var q)) continue;
                if (q.Choices.Count != 4) continue;

                validLabels.Add(label);
                validQuestions.Add(q);

                int correctIdx = -1;
                HashSet<int> fixedIndices = new HashSet<int>();
                for (int i = 0; i < 4; i++)
                {
                    if (q.Choices[i].Type == 'K' || q.Choices[i].Type == 'P') correctIdx = i;
                    if (q.Choices[i].Type == 'F' || q.Choices[i].Type == 'P') fixedIndices.Add(i);
                }
                correctIdxDict[label] = correctIdx;
                fixedIndicesDict[label] = fixedIndices;
            }

            // 第二階段：貪婪演算法分配 B/C/D 版的目標答案
            var assignments = new Dictionary<string, int[]>();
            int[,] counts = new int[3, 4]; // 紀錄 B/C/D 版，答案 A/B/C/D 出現的次數

            foreach (var label in validLabels)
            {
                int A_q = correctIdxDict[label];
                HashSet<int> fixedIndices = fixedIndicesDict[label];

                // 找出該題合法的目標答案位置
                List<int> V = new List<int>();
                if (fixedIndices.Contains(A_q))
                {
                    V.Add(A_q);
                }
                else
                {
                    for (int i = 0; i < 4; i++)
                        if (!fixedIndices.Contains(i)) V.Add(i);
                }

                int[] assign = new int[4];
                assign[0] = A_q; // A 版固定為原始答案

                // 若只有一個合法答案 (例如 FixedKeyChoiceD)
                if (V.Count == 1)
                {
                    assign[1] = V[0];
                    assign[2] = V[0];
                    assign[3] = V[0];
                    for (int v = 0; v < 3; v++) counts[v, V[0]]++;
                    assignments[label] = assign;
                    continue;
                }

                // 候選答案不排除 A_q，直接從所有合法位置中挑選
                List<int> R = V;

                List<int> bestAssignment = null;
                double bestScore = double.MaxValue;

                // 窮舉 B/C/D 版的所有可能答案組合
                foreach (int b in R)
                {
                    foreach (int c in R)
                    {
                        foreach (int d in R)
                        {
                            double score = 0;
                            int[] temp = { b, c, d };

                            // 計算這三個答案的分散程度，避免重複排列
                            int uniqueCount = temp.Distinct().Count();
                            if (uniqueCount == 1) score += 500; // 三個都一樣，給予極大懲罰
                            else if (uniqueCount == 2) score += 50;  // 有兩個一樣，給予小懲罰

                            for (int v = 0; v < 3; v++)
                            {
                                int ans = temp[v];
                                int currentCount = counts[v, ans];

                                // 單一版本中，單一字母超過 6 次給予重罰
                                if (currentCount + 1 > 6) score += 1000;
                                score += Math.Pow(currentCount + 1, 2);
                            }

                            if (score < bestScore)
                            {
                                bestScore = score;
                                bestAssignment = new List<int> { b, c, d };
                            }
                        }
                    }
                }

                // 安全機制：如果過濾後沒有合法組合，退回預設值
                if (bestAssignment == null)
                {
                    bestAssignment = new List<int> { R[0], R[0], R[0] };
                }

                assign[1] = bestAssignment[0];
                assign[2] = bestAssignment[1];
                assign[3] = bestAssignment[2];
                for (int v = 0; v < 3; v++) counts[v, assign[v + 1]]++;
                assignments[label] = assign;
            }

            // 第三階段：產生並輸出 .tex 檔
            var sb = new StringBuilder();
            sb.AppendLine("% Auto-generated by LatexVersionGenerator");
            sb.AppendLine("% " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            sb.AppendLine();

            foreach (var label in labelsInOrder)
            {
                if (!bank.TryGetValue(label, out var q))
                {
                    sb.AppendLine($"% WARNING: label not found in bank: {label}");
                    continue;
                }

                if (q.Choices.Count != 4)
                {
                    // 非 4 選項題目的備用處理
                    var versions = new VersionResult[4];
                    for (int v = 0; v < 4; v++) versions[v] = PermGenerator.Generate(q, v, seed);

                    for (int v = 0; v < 4; v++)
                    {
                        char ver = "ABCD"[v];
                        sb.AppendLine($"\\csdef{{Ver{ver}:{label}}}{{{string.Join(",", versions[v].Perm)}}}");
                    }
                    for (int v = 0; v < 4; v++)
                    {
                        char ver = "ABCD"[v];
                        sb.AppendLine($"\\csdef{{VerLabel{ver}:{label}}}{{{versions[v].LabelText}}}");
                    }
                    continue;
                }

                int[] assign = assignments[label];
                var assignedVersions = new VersionResult[4];
                var usedLabels = new HashSet<string>();

                for (int v = 0; v < 4; v++)
                {
                    if (v == 0)
                    {
                        assignedVersions[v] = new VersionResult
                        {
                            Perm = new[] { 1, 2, 3, 4 },
                            LabelText = "(A)(B)(C)(D)",
                            CorrectLetter = "ABCD"[assign[0]].ToString()
                        };
                        usedLabels.Add(assignedVersions[v].LabelText);
                    }
                    else
                    {
                        int targetLetter = assign[v];
                        int[] perm;
                        string labelText;
                        int attempts = 0;

                        // 嘗試生成不重複的排列，最多試 50 次
                        do
                        {
                            perm = PermGenerator.GeneratePerm(q, targetLetter, rng);
                            labelText = PermGenerator.BuildLabelText(perm);
                            attempts++;
                        } while (usedLabels.Contains(labelText) && attempts < 50);

                        assignedVersions[v] = new VersionResult
                        {
                            Perm = perm,
                            LabelText = labelText,
                            CorrectLetter = "ABCD"[targetLetter].ToString()
                        };
                        usedLabels.Add(labelText);
                    }
                }

                for (int v = 0; v < 4; v++)
                {
                    char ver = "ABCD"[v];
                    sb.AppendLine($"\\csdef{{Ver{ver}:{label}}}{{{string.Join(",", assignedVersions[v].Perm)}}}");
                }
                for (int v = 0; v < 4; v++)
                {
                    char ver = "ABCD"[v];
                    sb.AppendLine($"\\csdef{{VerLabel{ver}:{label}}}{{{assignedVersions[v].LabelText}}}");
                }

                // 檢查排列重複狀況
                var distinct = new HashSet<string>();
                for (int v = 0; v < 4; v++)
                    distinct.Add(string.Join(",", assignedVersions[v].Perm));

                int movableCount = q.Choices.Count(c => c.Type != 'F' && c.Type != 'P');
                if (distinct.Count < 4)
                {
                    sb.AppendLine($"% WARNING: {label} 只有 {distinct.Count} 種不同排列" +
                                  $"（可動選項 {movableCount} 個），B/C/D 版本可能重複");
                }
            }

            sb.AppendLine();
            sb.AppendLine("% ==== Answer Keys ====");
            for (int i = 0; i < labelsInOrder.Count; i++)
            {
                string label = labelsInOrder[i];
                if (!bank.TryGetValue(label, out var q)) continue;

                int qIndex = i + 1;
                for (int v = 0; v < 4; v++)
                {
                    char ver = "ABCD"[v];
                    string ans;
                    if (q.Choices.Count == 4)
                    {
                        ans = "ABCD"[assignments[label][v]].ToString();
                    }
                    else
                    {
                        ans = PermGenerator.Generate(q, v, seed).CorrectLetter;
                    }
                    sb.AppendLine($"\\csdef{{MCQAnswerKey{ver}:{qIndex}}}{{{ans}}}");
                }
            }

            File.WriteAllText(outputPath, sb.ToString(), new UTF8Encoding(false));
        }
    }
    // ============================================================
    //  試卷解析
    // ============================================================
    public static class ExamParser
    {
        public static List<string> ParseMcqLabels(string path)
        {
            string text = File.ReadAllText(path, Encoding.UTF8);
            var labels = new List<string>();
            foreach (var line in text.Split('\n'))
            {
                string trimmed = line.TrimStart();
                if (trimmed.StartsWith("%")) continue;
                var m = Regex.Match(line,
                    @"\\AddMCQ\{[^}]*\}\{[^}]*\}\{[^}]*\}\{([^}]+)\}");
                if (m.Success) labels.Add(m.Groups[1].Value.Trim());
            }
            return labels;
        }

        public static List<string> ParseInputPaths(string examPath)
        {
            string text = File.ReadAllText(examPath, Encoding.UTF8);
            var paths = new List<string>();
            foreach (var line in text.Split('\n'))
            {
                string trimmed = line.TrimStart();
                if (trimmed.StartsWith("%")) continue;
                var m = Regex.Match(line, @"\\input\{([^}]+)\}");
                if (m.Success)
                {
                    string p = m.Groups[1].Value.Trim();
                    if (p.Contains("utility")) continue;
                    if (p.Contains("permutation")) continue;
                    if (p.Contains("_map")) continue;
                    paths.Add(p);
                }
            }
            return paths;
        }
    }

}