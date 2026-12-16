namespace LogChart
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblFolder;
        private System.Windows.Forms.TextBox txtFolder;
        private System.Windows.Forms.Button btnBrowse;
        private System.Windows.Forms.Button btnScan;
        private System.Windows.Forms.GroupBox grpLogs;
        private System.Windows.Forms.ListView lvLogs;
        private System.Windows.Forms.Button btnCheckAll;
        private System.Windows.Forms.Button btnUncheckAll;
        private System.Windows.Forms.Label lblLogInfo;
        private System.Windows.Forms.GroupBox grpCols;
        private System.Windows.Forms.TextBox txtColFilter;
        private System.Windows.Forms.Label lblColHint;
        private System.Windows.Forms.CheckedListBox clbCols;
        private System.Windows.Forms.Button btnColAll;
        private System.Windows.Forms.Button btnColNone;
        private System.Windows.Forms.Button btnColRead;
        private System.Windows.Forms.Button btnColSet;
        private System.Windows.Forms.GroupBox grpTrim;
        private System.Windows.Forms.Label lblHead;
        private System.Windows.Forms.NumericUpDown numHead;
        private System.Windows.Forms.Label lblTail;
        private System.Windows.Forms.NumericUpDown numTail;
        private System.Windows.Forms.Label lblOut;
        private System.Windows.Forms.TextBox txtOut;
        private System.Windows.Forms.Button btnOutBrowse;
        private System.Windows.Forms.Button btnOpenFolder;
        private System.Windows.Forms.Label lblOutHint;
        private System.Windows.Forms.TextBox txtLog;
        private System.Windows.Forms.Button btnRun;
        private System.Windows.Forms.Button btnOpenResult;
        private System.Windows.Forms.ProgressBar progressBar1;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelTop = new System.Windows.Forms.Panel();
            this.lblFolder = new System.Windows.Forms.Label();
            this.txtFolder = new System.Windows.Forms.TextBox();
            this.btnBrowse = new System.Windows.Forms.Button();
            this.btnScan = new System.Windows.Forms.Button();
            this.grpLogs = new System.Windows.Forms.GroupBox();
            this.lvLogs = new System.Windows.Forms.ListView();
            this.btnCheckAll = new System.Windows.Forms.Button();
            this.btnUncheckAll = new System.Windows.Forms.Button();
            this.lblLogInfo = new System.Windows.Forms.Label();
            this.grpCols = new System.Windows.Forms.GroupBox();
            this.txtColFilter = new System.Windows.Forms.TextBox();
            this.lblColHint = new System.Windows.Forms.Label();
            this.clbCols = new System.Windows.Forms.CheckedListBox();
            this.btnColAll = new System.Windows.Forms.Button();
            this.btnColNone = new System.Windows.Forms.Button();
            this.btnColRead = new System.Windows.Forms.Button();
            this.btnColSet = new System.Windows.Forms.Button();
            this.grpTrim = new System.Windows.Forms.GroupBox();
            this.lblHead = new System.Windows.Forms.Label();
            this.numHead = new System.Windows.Forms.NumericUpDown();
            this.lblTail = new System.Windows.Forms.Label();
            this.numTail = new System.Windows.Forms.NumericUpDown();
            this.lblOut = new System.Windows.Forms.Label();
            this.txtOut = new System.Windows.Forms.TextBox();
            this.btnOutBrowse = new System.Windows.Forms.Button();
            this.btnOpenFolder = new System.Windows.Forms.Button();
            this.lblOutHint = new System.Windows.Forms.Label();
            this.txtLog = new System.Windows.Forms.TextBox();
            this.btnRun = new System.Windows.Forms.Button();
            this.btnOpenResult = new System.Windows.Forms.Button();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.panelTop.SuspendLayout();
            this.grpLogs.SuspendLayout();
            this.grpCols.SuspendLayout();
            this.grpTrim.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numHead)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTail)).BeginInit();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.panelTop.Controls.Add(this.lblFolder);
            this.panelTop.Controls.Add(this.txtFolder);
            this.panelTop.Controls.Add(this.btnBrowse);
            this.panelTop.Controls.Add(this.btnScan);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1190, 50);
            this.panelTop.TabIndex = 0;
            // 
            // lblFolder
            // 
            this.lblFolder.AutoSize = true;
            this.lblFolder.Location = new System.Drawing.Point(14, 17);
            this.lblFolder.Name = "lblFolder";
            this.lblFolder.Size = new System.Drawing.Size(83, 12);
            this.lblFolder.TabIndex = 0;
            this.lblFolder.Text = "Log 文件夹：";
            // 
            // txtFolder
            // 
            this.txtFolder.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtFolder.Location = new System.Drawing.Point(98, 14);
            this.txtFolder.Name = "txtFolder";
            this.txtFolder.Size = new System.Drawing.Size(838, 21);
            this.txtFolder.TabIndex = 1;
            // 
            // btnBrowse
            // 
            this.btnBrowse.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBrowse.Location = new System.Drawing.Point(944, 12);
            this.btnBrowse.Name = "btnBrowse";
            this.btnBrowse.Size = new System.Drawing.Size(100, 26);
            this.btnBrowse.TabIndex = 2;
            this.btnBrowse.Text = "浏览...";
            this.btnBrowse.UseVisualStyleBackColor = true;
            this.btnBrowse.Click += new System.EventHandler(this.btnBrowse_Click);
            // 
            // btnScan
            // 
            this.btnScan.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnScan.Location = new System.Drawing.Point(1052, 12);
            this.btnScan.Name = "btnScan";
            this.btnScan.Size = new System.Drawing.Size(124, 26);
            this.btnScan.TabIndex = 3;
            this.btnScan.Text = "扫描 Log 文件";
            this.btnScan.UseVisualStyleBackColor = true;
            this.btnScan.Click += new System.EventHandler(this.btnScan_Click);
            // 
            // grpLogs
            // 
            this.grpLogs.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.grpLogs.Controls.Add(this.lvLogs);
            this.grpLogs.Controls.Add(this.btnCheckAll);
            this.grpLogs.Controls.Add(this.btnUncheckAll);
            this.grpLogs.Controls.Add(this.lblLogInfo);
            this.grpLogs.Location = new System.Drawing.Point(12, 60);
            this.grpLogs.Name = "grpLogs";
            this.grpLogs.Size = new System.Drawing.Size(540, 412);
            this.grpLogs.TabIndex = 1;
            this.grpLogs.TabStop = false;
            this.grpLogs.Text = "① Log 文件（勾选需要导出的）";
            // 
            // lvLogs
            // 
            this.lvLogs.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lvLogs.CheckBoxes = true;
            this.lvLogs.FullRowSelect = true;
            this.lvLogs.GridLines = true;
            this.lvLogs.HideSelection = false;
            this.lvLogs.Location = new System.Drawing.Point(12, 22);
            this.lvLogs.Name = "lvLogs";
            this.lvLogs.Size = new System.Drawing.Size(516, 336);
            this.lvLogs.TabIndex = 0;
            this.lvLogs.UseCompatibleStateImageBehavior = false;
            this.lvLogs.View = System.Windows.Forms.View.Details;
            this.lvLogs.ItemChecked += new System.Windows.Forms.ItemCheckedEventHandler(this.lvLogs_ItemChecked);
            // 
            // btnCheckAll
            // 
            this.btnCheckAll.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnCheckAll.Location = new System.Drawing.Point(12, 370);
            this.btnCheckAll.Name = "btnCheckAll";
            this.btnCheckAll.Size = new System.Drawing.Size(80, 26);
            this.btnCheckAll.TabIndex = 1;
            this.btnCheckAll.Text = "全选";
            this.btnCheckAll.UseVisualStyleBackColor = true;
            this.btnCheckAll.Click += new System.EventHandler(this.btnCheckAll_Click);
            // 
            // btnUncheckAll
            // 
            this.btnUncheckAll.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnUncheckAll.Location = new System.Drawing.Point(98, 370);
            this.btnUncheckAll.Name = "btnUncheckAll";
            this.btnUncheckAll.Size = new System.Drawing.Size(80, 26);
            this.btnUncheckAll.TabIndex = 2;
            this.btnUncheckAll.Text = "全不选";
            this.btnUncheckAll.UseVisualStyleBackColor = true;
            this.btnUncheckAll.Click += new System.EventHandler(this.btnUncheckAll_Click);
            // 
            // lblLogInfo
            // 
            this.lblLogInfo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblLogInfo.AutoSize = true;
            this.lblLogInfo.Location = new System.Drawing.Point(190, 377);
            this.lblLogInfo.Name = "lblLogInfo";
            this.lblLogInfo.Size = new System.Drawing.Size(65, 12);
            this.lblLogInfo.TabIndex = 3;
            this.lblLogInfo.Text = "共 0 个 Log";
            // 
            // grpCols
            // 
            this.grpCols.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.grpCols.Controls.Add(this.txtColFilter);
            this.grpCols.Controls.Add(this.lblColHint);
            this.grpCols.Controls.Add(this.clbCols);
            this.grpCols.Controls.Add(this.btnColAll);
            this.grpCols.Controls.Add(this.btnColNone);
            this.grpCols.Controls.Add(this.btnColRead);
            this.grpCols.Controls.Add(this.btnColSet);
            this.grpCols.Location = new System.Drawing.Point(564, 60);
            this.grpCols.Name = "grpCols";
            this.grpCols.Size = new System.Drawing.Size(614, 412);
            this.grpCols.TabIndex = 2;
            this.grpCols.TabStop = false;
            this.grpCols.Text = "② 纵坐标列（勾选要画成曲线的列，可多选）";
            // 
            // txtColFilter
            // 
            this.txtColFilter.Location = new System.Drawing.Point(12, 24);
            this.txtColFilter.Name = "txtColFilter";
            this.txtColFilter.Size = new System.Drawing.Size(300, 21);
            this.txtColFilter.TabIndex = 0;
            this.txtColFilter.TextChanged += new System.EventHandler(this.txtColFilter_TextChanged);
            // 
            // lblColHint
            // 
            this.lblColHint.AutoSize = true;
            this.lblColHint.ForeColor = System.Drawing.Color.Gray;
            this.lblColHint.Location = new System.Drawing.Point(320, 28);
            this.lblColHint.Name = "lblColHint";
            this.lblColHint.Size = new System.Drawing.Size(263, 12);
            this.lblColHint.TabIndex = 1;
            this.lblColHint.Text = "输入关键字过滤列名，例如 Flow / Gap / Torque";
            // 
            // clbCols
            // 
            this.clbCols.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.clbCols.CheckOnClick = true;
            this.clbCols.HorizontalScrollbar = true;
            this.clbCols.Location = new System.Drawing.Point(12, 54);
            this.clbCols.Name = "clbCols";
            this.clbCols.Size = new System.Drawing.Size(590, 308);
            this.clbCols.TabIndex = 2;
            this.clbCols.ItemCheck += new System.Windows.Forms.ItemCheckEventHandler(this.clbCols_ItemCheck);
            // 
            // btnColAll
            // 
            this.btnColAll.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnColAll.Location = new System.Drawing.Point(12, 370);
            this.btnColAll.Name = "btnColAll";
            this.btnColAll.Size = new System.Drawing.Size(80, 26);
            this.btnColAll.TabIndex = 3;
            this.btnColAll.Text = "全选";
            this.btnColAll.UseVisualStyleBackColor = true;
            this.btnColAll.Click += new System.EventHandler(this.btnColAll_Click);
            // 
            // btnColNone
            // 
            this.btnColNone.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnColNone.Location = new System.Drawing.Point(98, 370);
            this.btnColNone.Name = "btnColNone";
            this.btnColNone.Size = new System.Drawing.Size(80, 26);
            this.btnColNone.TabIndex = 4;
            this.btnColNone.Text = "清空";
            this.btnColNone.UseVisualStyleBackColor = true;
            this.btnColNone.Click += new System.EventHandler(this.btnColNone_Click);
            // 
            // btnColRead
            // 
            this.btnColRead.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnColRead.Location = new System.Drawing.Point(184, 370);
            this.btnColRead.Name = "btnColRead";
            this.btnColRead.Size = new System.Drawing.Size(110, 26);
            this.btnColRead.TabIndex = 5;
            this.btnColRead.Text = "只选 Read 列";
            this.btnColRead.UseVisualStyleBackColor = true;
            this.btnColRead.Click += new System.EventHandler(this.btnColRead_Click);
            // 
            // btnColSet
            // 
            this.btnColSet.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnColSet.Location = new System.Drawing.Point(300, 370);
            this.btnColSet.Name = "btnColSet";
            this.btnColSet.Size = new System.Drawing.Size(110, 26);
            this.btnColSet.TabIndex = 6;
            this.btnColSet.Text = "只选 Set 列";
            this.btnColSet.UseVisualStyleBackColor = true;
            this.btnColSet.Click += new System.EventHandler(this.btnColSet_Click);
            // 
            // grpTrim
            // 
            this.grpTrim.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.grpTrim.Controls.Add(this.lblHead);
            this.grpTrim.Controls.Add(this.numHead);
            this.grpTrim.Controls.Add(this.lblTail);
            this.grpTrim.Controls.Add(this.numTail);
            this.grpTrim.Controls.Add(this.lblOut);
            this.grpTrim.Controls.Add(this.txtOut);
            this.grpTrim.Controls.Add(this.btnOutBrowse);
            this.grpTrim.Controls.Add(this.btnOpenFolder);
            this.grpTrim.Controls.Add(this.lblOutHint);
            this.grpTrim.Location = new System.Drawing.Point(12, 480);
            this.grpTrim.Name = "grpTrim";
            this.grpTrim.Size = new System.Drawing.Size(1166, 94);
            this.grpTrim.TabIndex = 3;
            this.grpTrim.TabStop = false;
            this.grpTrim.Text = "③ 数据范围与输出";
            // 
            // lblHead
            // 
            this.lblHead.AutoSize = true;
            this.lblHead.Location = new System.Drawing.Point(14, 28);
            this.lblHead.Name = "lblHead";
            this.lblHead.Size = new System.Drawing.Size(65, 12);
            this.lblHead.TabIndex = 0;
            this.lblHead.Text = "剔除头(秒)";
            // 
            // numHead
            // 
            this.numHead.DecimalPlaces = 1;
            this.numHead.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            this.numHead.Location = new System.Drawing.Point(86, 24);
            this.numHead.Maximum = new decimal(new int[] { 3600, 0, 0, 0 });
            this.numHead.Name = "numHead";
            this.numHead.Size = new System.Drawing.Size(70, 21);
            this.numHead.TabIndex = 1;
            this.numHead.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.numHead.Value = new decimal(new int[] { 3, 0, 0, 0 });
            // 
            // lblTail
            // 
            this.lblTail.AutoSize = true;
            this.lblTail.Location = new System.Drawing.Point(176, 28);
            this.lblTail.Name = "lblTail";
            this.lblTail.Size = new System.Drawing.Size(65, 12);
            this.lblTail.TabIndex = 2;
            this.lblTail.Text = "剔除尾(秒)";
            // 
            // numTail
            // 
            this.numTail.DecimalPlaces = 1;
            this.numTail.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            this.numTail.Location = new System.Drawing.Point(248, 24);
            this.numTail.Maximum = new decimal(new int[] { 3600, 0, 0, 0 });
            this.numTail.Name = "numTail";
            this.numTail.Size = new System.Drawing.Size(70, 21);
            this.numTail.TabIndex = 3;
            this.numTail.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.numTail.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblOut
            // 
            this.lblOut.AutoSize = true;
            this.lblOut.Location = new System.Drawing.Point(340, 28);
            this.lblOut.Name = "lblOut";
            this.lblOut.Size = new System.Drawing.Size(65, 12);
            this.lblOut.TabIndex = 4;
            this.lblOut.Text = "输出文件：";
            // 
            // txtOut
            // 
            this.txtOut.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtOut.Location = new System.Drawing.Point(406, 24);
            this.txtOut.Name = "txtOut";
            this.txtOut.Size = new System.Drawing.Size(600, 21);
            this.txtOut.TabIndex = 5;
            // 
            // btnOutBrowse
            // 
            this.btnOutBrowse.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnOutBrowse.Location = new System.Drawing.Point(1012, 23);
            this.btnOutBrowse.Name = "btnOutBrowse";
            this.btnOutBrowse.Size = new System.Drawing.Size(72, 24);
            this.btnOutBrowse.TabIndex = 6;
            this.btnOutBrowse.Text = "另存...";
            this.btnOutBrowse.UseVisualStyleBackColor = true;
            this.btnOutBrowse.Click += new System.EventHandler(this.btnOutBrowse_Click);
            // 
            // btnOpenFolder
            // 
            this.btnOpenFolder.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnOpenFolder.Location = new System.Drawing.Point(1090, 23);
            this.btnOpenFolder.Name = "btnOpenFolder";
            this.btnOpenFolder.Size = new System.Drawing.Size(64, 24);
            this.btnOpenFolder.TabIndex = 7;
            this.btnOpenFolder.Text = "打开目录";
            this.btnOpenFolder.UseVisualStyleBackColor = true;
            this.btnOpenFolder.Click += new System.EventHandler(this.btnOpenFolder_Click);
            // 
            // lblOutHint
            // 
            this.lblOutHint.AutoSize = true;
            this.lblOutHint.ForeColor = System.Drawing.Color.Gray;
            this.lblOutHint.Location = new System.Drawing.Point(406, 56);
            this.lblOutHint.Name = "lblOutHint";
            this.lblOutHint.Size = new System.Drawing.Size(485, 12);
            this.lblOutHint.TabIndex = 8;
            this.lblOutHint.Text = "生成内容：每个 Log 一个 Sheet（带曲线图）+ 汇总 Sheet + 统计 Sheet（AVERAGE / STDEV.S）";
            // 
            // txtLog
            // 
            this.txtLog.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtLog.BackColor = System.Drawing.Color.White;
            this.txtLog.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.txtLog.Location = new System.Drawing.Point(12, 582);
            this.txtLog.Multiline = true;
            this.txtLog.Name = "txtLog";
            this.txtLog.ReadOnly = true;
            this.txtLog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtLog.Size = new System.Drawing.Size(1166, 150);
            this.txtLog.TabIndex = 4;
            // 
            // btnRun
            // 
            this.btnRun.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnRun.BackColor = System.Drawing.Color.FromArgb(31, 119, 180);
            this.btnRun.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRun.ForeColor = System.Drawing.Color.White;
            this.btnRun.Location = new System.Drawing.Point(12, 740);
            this.btnRun.Name = "btnRun";
            this.btnRun.Size = new System.Drawing.Size(160, 40);
            this.btnRun.TabIndex = 5;
            this.btnRun.Text = "④ 生成 Excel";
            this.btnRun.UseVisualStyleBackColor = false;
            this.btnRun.Click += new System.EventHandler(this.btnRun_Click);
            // 
            // btnOpenResult
            // 
            this.btnOpenResult.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnOpenResult.Enabled = false;
            this.btnOpenResult.Location = new System.Drawing.Point(180, 740);
            this.btnOpenResult.Name = "btnOpenResult";
            this.btnOpenResult.Size = new System.Drawing.Size(140, 40);
            this.btnOpenResult.TabIndex = 6;
            this.btnOpenResult.Text = "打开结果文件";
            this.btnOpenResult.UseVisualStyleBackColor = true;
            this.btnOpenResult.Click += new System.EventHandler(this.btnOpenResult_Click);
            // 
            // progressBar1
            // 
            this.progressBar1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.progressBar1.Location = new System.Drawing.Point(336, 752);
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new System.Drawing.Size(842, 16);
            this.progressBar1.Style = System.Windows.Forms.ProgressBarStyle.Blocks;
            this.progressBar1.TabIndex = 7;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1190, 790);
            this.Controls.Add(this.panelTop);
            this.Controls.Add(this.grpLogs);
            this.Controls.Add(this.grpCols);
            this.Controls.Add(this.grpTrim);
            this.Controls.Add(this.txtLog);
            this.Controls.Add(this.btnRun);
            this.Controls.Add(this.btnOpenResult);
            this.Controls.Add(this.progressBar1);
            this.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Log 数据汇总 / 曲线图生成工具";
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.grpLogs.ResumeLayout(false);
            this.grpLogs.PerformLayout();
            this.grpCols.ResumeLayout(false);
            this.grpCols.PerformLayout();
            this.grpTrim.ResumeLayout(false);
            this.grpTrim.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numHead)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTail)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
