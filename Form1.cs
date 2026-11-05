using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace LatexVersionGenerator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            // ★ 預設顯示第二個頁籤 (索引從 0 開始，所以 1 代表第二個)
            tabControl.SelectedIndex = 1;
            this.Text += " v2";
            // ---- 事件綁定 ----
            btnBrowseDir.Click += (s, e) =>
            {
                using var dlg = new FolderBrowserDialog();
                if (dlg.ShowDialog() == DialogResult.OK) txtConvertDir.Text = dlg.SelectedPath;
            };
            btnConvert.Click += (s, e) => RunConvert();

            btnBrowseExam.Click += (s, e) =>
            {
                using var dlg = new OpenFileDialog { Filter = "TeX files|*.tex" };
                if (dlg.ShowDialog() == DialogResult.OK) txtExam.Text = dlg.FileName;
            };
            btnGenerateMap.Click += (s, e) => RunGenerateMap();

            // ---- 隨機種子預設為今日 ----
            numSeed.Value = int.Parse(DateTime.Now.ToString("yyyyMMdd"));
        }

        // ============================================================
        //  頁籤一：轉換
        // ============================================================
        private void RunConvert()
        {
            txtConvertLog.Clear();

            string dir = txtConvertDir.Text.Trim();
            if (string.IsNullOrEmpty(dir) || !Directory.Exists(dir))
            {
                LogConvert("錯誤：請選擇有效的目錄。");
                return;
            }

            try
            {
                var files = Directory.EnumerateFiles(dir, "*.tex", SearchOption.AllDirectories)
                    .OrderBy(f => f).ToList();
                LogConvert($"共找到 {files.Count} 個 .tex 檔案。");
                LogConvert("");

                int ok = 0, skip = 0, fail = 0;

                foreach (var f in files)
                {
                    string nameNoExt = Path.GetFileNameWithoutExtension(f);

                    if (nameNoExt.EndsWith("O"))
                    {
                        LogConvert($"跳過：{f}（備份檔）");
                        skip++;
                        continue;
                    }

                    try
                    {
                        string originalText = File.ReadAllText(f, Encoding.UTF8);

                        if (Regex.IsMatch(originalText,
                            @"\\(choice|KeyChoice|FixedChoice|FixedKeyChoice)[ABCD]\{"))
                        {
                            LogConvert($"跳過：{f}（已是新格式）");
                            skip++;
                            continue;
                        }

                        string converted = BankConverter.Convert(f, out int cnt);

                        if (cnt == 0)
                        {
                            LogConvert($"略過：{f}（未發現舊格式選項）");
                            skip++;
                            continue;
                        }

                        string dirName = Path.GetDirectoryName(f);
                        if (string.IsNullOrEmpty(dirName))
                        {
                            LogConvert($"略過：{f}（無法取得目錄）");
                            skip++;
                            continue;
                        }

                        string backupPath = Path.Combine(dirName, nameNoExt + "O.tex");

                        if (File.Exists(backupPath))
                        {
                            LogConvert($"跳過：{f}（備份檔 {nameNoExt}O.tex 已存在）");
                            skip++;
                            continue;
                        }

                        File.WriteAllText(backupPath, originalText, new UTF8Encoding(false));
                        File.WriteAllText(f, converted, new UTF8Encoding(false));

                        LogConvert($"轉換：{f}（{cnt} 題）");
                        LogConvert($"    備份 → {backupPath}");
                        ok++;
                    }
                    catch (Exception ex)
                    {
                        LogConvert($"錯誤：{f}");
                        LogConvert($"     {ex.Message}");
                        fail++;
                    }
                }

                LogConvert("");
                LogConvert($"完成：成功 {ok}，略過 {skip}，失敗 {fail}。");
                LogConvert("提示：原檔已備份為 *O.tex，試卷不需修改 \\input 路徑。");
            }
            catch (Exception ex)
            {
                LogConvert("錯誤：" + ex.Message);
            }
        }

        // ============================================================
        //  頁籤二：產生對照
        // ============================================================
        private void RunGenerateMap()
        {
            txtMapLog.Clear();

            string examPath = txtExam.Text.Trim();
            if (string.IsNullOrEmpty(examPath) || !File.Exists(examPath))
            {
                LogMap("錯誤：請選擇有效的試卷檔案。");
                return;
            }

            try
            {
                string examDir = Path.GetDirectoryName(examPath);
                if (string.IsNullOrEmpty(examDir))
                {
                    LogMap("錯誤：無法取得試卷目錄。");
                    return;
                }

                string baseName = Path.GetFileNameWithoutExtension(examPath);
                int lastUs = baseName.LastIndexOf('_');
                string prefix = lastUs >= 0
                    ? baseName.Substring(0, lastUs + 1)
                    : baseName + "_";
                string mapName = prefix + "map.tex";
                string mapPath = Path.Combine(examDir, mapName);

                LogMap($"試卷：{examPath}");
                LogMap($"對照檔：{mapPath}");
                LogMap("");

                var labels = ExamParser.ParseMcqLabels(examPath);
                LogMap($"讀取到 {labels.Count} 題：");
                foreach (var l in labels) LogMap("  " + l);
                LogMap("");

                var inputPaths = ExamParser.ParseInputPaths(examPath);
                LogMap($"試卷中讀取到 {inputPaths.Count} 個 \\input 路徑。");

                var bank = new Dictionary<string, QuestionInfo>();
                foreach (var relPath in inputPaths)
                {
                    string absPath = Path.GetFullPath(Path.Combine(examDir, relPath));

                    if (!File.Exists(absPath))
                    {
                        LogMap($"  [跳過] 找不到檔案：{absPath}");
                        continue;
                    }

                    LogMap($"  解析：{absPath}");
                    var d = BankParser.Parse(absPath);
                    foreach (var kv in d)
                        if (!bank.ContainsKey(kv.Key)) bank[kv.Key] = kv.Value;
                }

                LogMap($"題庫索引：{bank.Count} 題。");
                LogMap("");

                MapTexWriter.Write(mapPath, labels, bank, (int)numSeed.Value);

                int missing = 0;
                foreach (var l in labels)
                {
                    if (!bank.ContainsKey(l))
                    {
                        LogMap($"警告：題庫中找不到 {l}");
                        missing++;
                    }
                }

                LogMap("");
                LogMap($"完成。對照檔已寫入：{mapPath}");
                if (missing > 0)
                    LogMap($"有 {missing} 題找不到，請檢查。");
            }
            catch (Exception ex)
            {
                LogMap("錯誤：" + ex.Message);
                LogMap(ex.StackTrace ?? "");
            }
        }

        private void LogConvert(string s) => txtConvertLog.AppendText(s + Environment.NewLine);
        private void LogMap(string s) => txtMapLog.AppendText(s + Environment.NewLine);
    }
}