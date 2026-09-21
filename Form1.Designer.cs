namespace LatexVersionGenerator
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabConvert = new System.Windows.Forms.TabPage();
            this.tabMap = new System.Windows.Forms.TabPage();

            // ---- 頁籤一：轉換 ----
            this.lblConvertDir = new System.Windows.Forms.Label();
            this.txtConvertDir = new System.Windows.Forms.TextBox();
            this.btnBrowseDir = new System.Windows.Forms.Button();
            this.btnConvert = new System.Windows.Forms.Button();
            this.lblConvertLog = new System.Windows.Forms.Label();
            this.txtConvertLog = new System.Windows.Forms.TextBox();

            // ---- 頁籤二：對照 ----
            this.lblExam = new System.Windows.Forms.Label();
            this.txtExam = new System.Windows.Forms.TextBox();
            this.btnBrowseExam = new System.Windows.Forms.Button();
            this.lblSeed = new System.Windows.Forms.Label();
            this.numSeed = new System.Windows.Forms.NumericUpDown();
            this.btnGenerateMap = new System.Windows.Forms.Button();
            this.lblMapLog = new System.Windows.Forms.Label();
            this.txtMapLog = new System.Windows.Forms.TextBox();

            this.tabControl.SuspendLayout();
            this.tabConvert.SuspendLayout();
            this.tabMap.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSeed)).BeginInit();
            this.SuspendLayout();

            // ============================================================
            // tabControl
            // ============================================================
            this.tabControl.Controls.Add(this.tabConvert);
            this.tabControl.Controls.Add(this.tabMap);
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl.Location = new System.Drawing.Point(0, 0);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(920, 720);
            this.tabControl.TabIndex = 0;

            // ============================================================
            // tabConvert
            // ============================================================
            this.tabConvert.Controls.Add(this.lblConvertDir);
            this.tabConvert.Controls.Add(this.txtConvertDir);
            this.tabConvert.Controls.Add(this.btnBrowseDir);
            this.tabConvert.Controls.Add(this.btnConvert);
            this.tabConvert.Controls.Add(this.lblConvertLog);
            this.tabConvert.Controls.Add(this.txtConvertLog);
            this.tabConvert.Location = new System.Drawing.Point(4, 24);
            this.tabConvert.Name = "tabConvert";
            this.tabConvert.Padding = new System.Windows.Forms.Padding(3);
            this.tabConvert.Size = new System.Drawing.Size(912, 692);
            this.tabConvert.TabIndex = 0;
            this.tabConvert.Text = "① 轉換題庫格式";
            this.tabConvert.UseVisualStyleBackColor = true;

            // lblConvertDir
            this.lblConvertDir.AutoSize = true;
            this.lblConvertDir.Location = new System.Drawing.Point(10, 18);
            this.lblConvertDir.Name = "lblConvertDir";
            this.lblConvertDir.Size = new System.Drawing.Size(70, 15);
            this.lblConvertDir.TabIndex = 0;
            this.lblConvertDir.Text = "檔案目錄：";

            // txtConvertDir
            this.txtConvertDir.Anchor = ((System.Windows.Forms.AnchorStyles)
                (((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                | System.Windows.Forms.AnchorStyles.Right)));
            this.txtConvertDir.Location = new System.Drawing.Point(110, 12);
            this.txtConvertDir.Name = "txtConvertDir";
            this.txtConvertDir.Size = new System.Drawing.Size(660, 23);
            this.txtConvertDir.TabIndex = 1;

            // btnBrowseDir
            this.btnBrowseDir.Anchor = ((System.Windows.Forms.AnchorStyles)
                ((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBrowseDir.Location = new System.Drawing.Point(780, 11);
            this.btnBrowseDir.Name = "btnBrowseDir";
            this.btnBrowseDir.Size = new System.Drawing.Size(100, 34);
            this.btnBrowseDir.TabIndex = 2;
            this.btnBrowseDir.Text = "瀏覽...";
            this.btnBrowseDir.UseVisualStyleBackColor = true;

            // btnConvert
            this.btnConvert.Location = new System.Drawing.Point(110, 52);
            this.btnConvert.Name = "btnConvert";
            this.btnConvert.Size = new System.Drawing.Size(300, 34);
            this.btnConvert.TabIndex = 3;
            this.btnConvert.Text = "開始轉換（含子目錄）";
            this.btnConvert.UseVisualStyleBackColor = true;

            // lblConvertLog
            this.lblConvertLog.AutoSize = true;
            this.lblConvertLog.Location = new System.Drawing.Point(10, 105);
            this.lblConvertLog.Name = "lblConvertLog";
            this.lblConvertLog.Size = new System.Drawing.Size(70, 15);
            this.lblConvertLog.TabIndex = 4;
            this.lblConvertLog.Text = "轉換資訊：";

            // txtConvertLog
            this.txtConvertLog.Anchor = ((System.Windows.Forms.AnchorStyles)
                ((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                | System.Windows.Forms.AnchorStyles.Left)
                | System.Windows.Forms.AnchorStyles.Right)));
            this.txtConvertLog.Font = new System.Drawing.Font("Consolas", 9F);
            this.txtConvertLog.Location = new System.Drawing.Point(10, 130);
            this.txtConvertLog.Multiline = true;
            this.txtConvertLog.Name = "txtConvertLog";
            this.txtConvertLog.ReadOnly = true;
            this.txtConvertLog.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtConvertLog.Size = new System.Drawing.Size(880, 520);
            this.txtConvertLog.TabIndex = 5;
            this.txtConvertLog.WordWrap = false;

            // ============================================================
            // tabMap
            // ============================================================
            this.tabMap.Controls.Add(this.lblExam);
            this.tabMap.Controls.Add(this.txtExam);
            this.tabMap.Controls.Add(this.btnBrowseExam);
            this.tabMap.Controls.Add(this.lblSeed);
            this.tabMap.Controls.Add(this.numSeed);
            this.tabMap.Controls.Add(this.btnGenerateMap);
            this.tabMap.Controls.Add(this.lblMapLog);
            this.tabMap.Controls.Add(this.txtMapLog);
            this.tabMap.Location = new System.Drawing.Point(4, 24);
            this.tabMap.Name = "tabMap";
            this.tabMap.Padding = new System.Windows.Forms.Padding(3);
            this.tabMap.Size = new System.Drawing.Size(912, 692);
            this.tabMap.TabIndex = 1;
            this.tabMap.Text = "② 產生選項對照";
            this.tabMap.UseVisualStyleBackColor = true;

            // lblExam
            this.lblExam.AutoSize = true;
            this.lblExam.Location = new System.Drawing.Point(10, 18);
            this.lblExam.Name = "lblExam";
            this.lblExam.Size = new System.Drawing.Size(70, 15);
            this.lblExam.TabIndex = 0;
            this.lblExam.Text = "試卷檔案：";

            // txtExam
            this.txtExam.Anchor = ((System.Windows.Forms.AnchorStyles)
                (((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                | System.Windows.Forms.AnchorStyles.Right)));
            this.txtExam.Location = new System.Drawing.Point(110, 12);
            this.txtExam.Name = "txtExam";
            this.txtExam.Size = new System.Drawing.Size(660, 23);
            this.txtExam.TabIndex = 1;

            // btnBrowseExam
            this.btnBrowseExam.Anchor = ((System.Windows.Forms.AnchorStyles)
                ((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBrowseExam.Location = new System.Drawing.Point(780, 11);
            this.btnBrowseExam.Name = "btnBrowseExam";
            this.btnBrowseExam.Size = new System.Drawing.Size(100, 34);
            this.btnBrowseExam.TabIndex = 2;
            this.btnBrowseExam.Text = "瀏覽...";
            this.btnBrowseExam.UseVisualStyleBackColor = true;

            // lblSeed
            this.lblSeed.AutoSize = true;
            this.lblSeed.Location = new System.Drawing.Point(10, 55);
            this.lblSeed.Name = "lblSeed";
            this.lblSeed.Size = new System.Drawing.Size(70, 15);
            this.lblSeed.TabIndex = 3;
            this.lblSeed.Text = "隨機種子：";

            // numSeed
            this.numSeed.Location = new System.Drawing.Point(110, 50);
            this.numSeed.Maximum = new decimal(new int[] { 2147483647, 0, 0, 0 });
            this.numSeed.Name = "numSeed";
            this.numSeed.Size = new System.Drawing.Size(120, 23);
            this.numSeed.TabIndex = 4;

            // btnGenerateMap
            this.btnGenerateMap.Location = new System.Drawing.Point(250, 48);
            this.btnGenerateMap.Name = "btnGenerateMap";
            this.btnGenerateMap.Size = new System.Drawing.Size(300, 34);
            this.btnGenerateMap.TabIndex = 5;
            this.btnGenerateMap.Text = "產生選項對照檔";
            this.btnGenerateMap.UseVisualStyleBackColor = true;

            // lblMapLog
            this.lblMapLog.AutoSize = true;
            this.lblMapLog.Location = new System.Drawing.Point(10, 105);
            this.lblMapLog.Name = "lblMapLog";
            this.lblMapLog.Size = new System.Drawing.Size(70, 15);
            this.lblMapLog.TabIndex = 6;
            this.lblMapLog.Text = "對照資訊：";

            // txtMapLog
            this.txtMapLog.Anchor = ((System.Windows.Forms.AnchorStyles)
                ((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                | System.Windows.Forms.AnchorStyles.Left)
                | System.Windows.Forms.AnchorStyles.Right)));
            this.txtMapLog.Font = new System.Drawing.Font("Consolas", 9F);
            this.txtMapLog.Location = new System.Drawing.Point(10, 130);
            this.txtMapLog.Multiline = true;
            this.txtMapLog.Name = "txtMapLog";
            this.txtMapLog.ReadOnly = true;
            this.txtMapLog.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtMapLog.Size = new System.Drawing.Size(880, 520);
            this.txtMapLog.TabIndex = 7;
            this.txtMapLog.WordWrap = false;

            // ============================================================
            // Form1
            // ============================================================
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(920, 720);
            this.Controls.Add(this.tabControl);
            this.MinimumSize = new System.Drawing.Size(800, 600);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "LaTeX 選項版本產生器 v1";

            this.tabControl.ResumeLayout(false);
            this.tabConvert.ResumeLayout(false);
            this.tabConvert.PerformLayout();
            this.tabMap.ResumeLayout(false);
            this.tabMap.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSeed)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabConvert;
        private System.Windows.Forms.TabPage tabMap;

        private System.Windows.Forms.Label lblConvertDir;
        private System.Windows.Forms.TextBox txtConvertDir;
        private System.Windows.Forms.Button btnBrowseDir;
        private System.Windows.Forms.Button btnConvert;
        private System.Windows.Forms.Label lblConvertLog;
        private System.Windows.Forms.TextBox txtConvertLog;

        private System.Windows.Forms.Label lblExam;
        private System.Windows.Forms.TextBox txtExam;
        private System.Windows.Forms.Button btnBrowseExam;
        private System.Windows.Forms.Label lblSeed;
        private System.Windows.Forms.NumericUpDown numSeed;
        private System.Windows.Forms.Button btnGenerateMap;
        private System.Windows.Forms.Label lblMapLog;
        private System.Windows.Forms.TextBox txtMapLog;
    }
}