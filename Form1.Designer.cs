namespace LogChart
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        // 顶部标题区
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubTitle;

        // 文件夹工具条
        private System.Windows.Forms.Panel pnlToolbar;
        private System.Windows.Forms.Label lblFolder;
        private System.Windows.Forms.TextBox txtFolder;
        private System.Windows.Forms.Button btnBrowse;
        private System.Windows.Forms.Button btnScan;
        private System.Windows.Forms.CheckBox chkRecursive;

        // 卡片一：Log 文件
        private System.Windows.Forms.Panel pnlLogs;
        private System.Windows.Forms.Label lblStep1;
        private System.Windows.Forms.ListView lvLogs;
        private System.Windows.Forms.Button btnCheckAll;
        private System.Windows.Forms.Button btnUncheckAll;
        private System.Windows.Forms.Label lblLogInfo;

        // 卡片二：纵坐标列
        private System.Windows.Forms.Panel pnlCols;
        private System.Windows.Forms.Label lblStep2;
        private System.Windows.Forms.TextBox txtColFilter;
        private System.Windows.Forms.Label lblColHint;
        private System.Windows.Forms.CheckedListBox clbCols;
        private System.Windows.Forms.Button btnColAll;
        private System.Windows.Forms.Button btnColNone;
        private System.Windows.Forms.Button btnColRead;
        private System.Windows.Forms.Button btnColSet;

        // 卡片四：预览
        private System.Windows.Forms.Panel pnlPreview;
        private System.Windows.Forms.Label lblStep4;
        private System.Windows.Forms.Panel pnlPreviewChart;
        private System.Windows.Forms.Label lblPreviewHint;
        private System.Windows.Forms.Button btnRefreshPreview;

        // 卡片三：数据范围与输出
        private System.Windows.Forms.Panel pnlOpts;
        private System.Windows.Forms.Label lblStep3;
        private System.Windows.Forms.Label lblHead;
        private System.Windows.Forms.NumericUpDown numHead;
        private System.Windows.Forms.Label lblTail;
        private System.Windows.Forms.NumericUpDown numTail;
        private System.Windows.Forms.Label lblStepFilter;
        private System.Windows.Forms.TextBox txtSteps;
        private System.Windows.Forms.CheckBox chkResample;
        private System.Windows.Forms.NumericUpDown numInterval;
        private System.Windows.Forms.Label lblInterval;
        private System.Windows.Forms.Label lblOut;
        private System.Windows.Forms.TextBox txtOut;
        private System.Windows.Forms.Button btnOutBrowse;
        private System.Windows.Forms.Button btnOpenFolder;
        private System.Windows.Forms.CheckBox chkPng;
        private System.Windows.Forms.Label lblOutHint;

        // 底部
        private System.Windows.Forms.TextBox txtLog;
        private System.Windows.Forms.Button btnRun;
        private System.Windows.Forms.Button btnOpenResult;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ProgressBar progressBar1;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubTitle = new System.Windows.Forms.Label();
            this.pnlToolbar = new System.Windows.Forms.Panel();
            this.lblFolder = new System.Windows.Forms.Label();
            this.txtFolder = new System.Windows.Forms.TextBox();
            this.btnBrowse = new System.Windows.Forms.Button();
            this.btnScan = new System.Windows.Forms.Button();
            this.chkRecursive = new System.Windows.Forms.CheckBox();
            this.pnlLogs = new System.Windows.Forms.Panel();
            this.lblStep1 = new System.Windows.Forms.Label();
            this.lvLogs = new System.Windows.Forms.ListView();
            this.btnCheckAll = new System.Windows.Forms.Button();
            this.btnUncheckAll = new System.Windows.Forms.Button();
            this.lblLogInfo = new System.Windows.Forms.Label();
            this.pnlCols = new System.Windows.Forms.Panel();
            this.lblStep2 = new System.Windows.Forms.Label();
            this.txtColFilter = new System.Windows.Forms.TextBox();
            this.lblColHint = new System.Windows.Forms.Label();
            this.clbCols = new System.Windows.Forms.CheckedListBox();
            this.btnColAll = new System.Windows.Forms.Button();
            this.btnColNone = new System.Windows.Forms.Button();
            this.btnColRead = new System.Windows.Forms.Button();
            this.btnColSet = new System.Windows.Forms.Button();
            this.pnlPreview = new System.Windows.Forms.Panel();
            this.lblStep4 = new System.Windows.Forms.Label();
            this.pnlPreviewChart = new System.Windows.Forms.Panel();
            this.lblPreviewHint = new System.Windows.Forms.Label();
            this.btnRefreshPreview = new System.Windows.Forms.Button();
            this.pnlOpts = new System.Windows.Forms.Panel();
            this.lblStep3 = new System.Windows.Forms.Label();
            this.lblHead = new System.Windows.Forms.Label();
            this.numHead = new System.Windows.Forms.NumericUpDown();
            this.lblTail = new System.Windows.Forms.Label();
            this.numTail = new System.Windows.Forms.NumericUpDown();
            this.lblStepFilter = new System.Windows.Forms.Label();
            this.txtSteps = new System.Windows.Forms.TextBox();
            this.chkResample = new System.Windows.Forms.CheckBox();
            this.numInterval = new System.Windows.Forms.NumericUpDown();
            this.lblInterval = new System.Windows.Forms.Label();
            this.lblOut = new System.Windows.Forms.Label();
            this.txtOut = new System.Windows.Forms.TextBox();
            this.btnOutBrowse = new System.Windows.Forms.Button();
            this.btnOpenFolder = new System.Windows.Forms.Button();
            this.chkPng = new System.Windows.Forms.CheckBox();
            this.lblOutHint = new System.Windows.Forms.Label();
            this.txtLog = new System.Windows.Forms.TextBox();
            this.btnRun = new System.Windows.Forms.Button();
            this.btnOpenResult = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();

            this.pnlHeader.SuspendLayout();
            this.pnlToolbar.SuspendLayout();
            this.pnlLogs.SuspendLayout();
            this.pnlCols.SuspendLayout();
            this.pnlPreview.SuspendLayout();
            this.pnlOpts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numHead)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTail)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numInterval)).BeginInit();
            this.SuspendLayout();

            // ---------------- 顶部标题区 ----------------
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(31, 95, 168);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblSubTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1280, 76);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.Font = new System.Drawing.Font("微软雅黑", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(24, 12);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(330, 28);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "CMP测试log读取分析工具";
            // 
            // lblSubTitle
            // 
            this.lblSubTitle.AutoSize = true;
            this.lblSubTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblSubTitle.ForeColor = System.Drawing.Color.FromArgb(201, 217, 236);
            this.lblSubTitle.Location = new System.Drawing.Point(26, 46);
            this.lblSubTitle.Name = "lblSubTitle";
            this.lblSubTitle.Size = new System.Drawing.Size(482, 17);
            this.lblSubTitle.TabIndex = 1;
            this.lblSubTitle.Text = "v1.0   ·   by.总体部 张喜旺（欢迎随时沟通）";
            // 
            // ---------------- 文件夹工具条 ----------------
            // 
            // pnlToolbar
            // 
            this.pnlToolbar.Controls.Add(this.lblFolder);
            this.pnlToolbar.Controls.Add(this.txtFolder);
            this.pnlToolbar.Controls.Add(this.btnBrowse);
            this.pnlToolbar.Controls.Add(this.btnScan);
            this.pnlToolbar.Controls.Add(this.chkRecursive);
            this.pnlToolbar.Location = new System.Drawing.Point(0, 76);
            this.pnlToolbar.Name = "pnlToolbar";
            this.pnlToolbar.Size = new System.Drawing.Size(1280, 52);
            this.pnlToolbar.TabIndex = 1;
            // 
            // lblFolder
            // 
            this.lblFolder.AutoSize = true;
            this.lblFolder.ForeColor = System.Drawing.Color.FromArgb(31, 58, 95);
            this.lblFolder.Location = new System.Drawing.Point(20, 17);
            this.lblFolder.Name = "lblFolder";
            this.lblFolder.Size = new System.Drawing.Size(71, 17);
            this.lblFolder.TabIndex = 0;
            this.lblFolder.Text = "Log 文件夹";
            // 
            // txtFolder
            // 
            this.txtFolder.Location = new System.Drawing.Point(108, 13);
            this.txtFolder.Name = "txtFolder";
            this.txtFolder.Size = new System.Drawing.Size(700, 23);
            this.txtFolder.TabIndex = 1;
            // 
            // btnBrowse
            // 
            this.btnBrowse.Location = new System.Drawing.Point(816, 11);
            this.btnBrowse.Name = "btnBrowse";
            this.btnBrowse.Size = new System.Drawing.Size(90, 28);
            this.btnBrowse.TabIndex = 2;
            this.btnBrowse.Text = "浏览...";
            this.btnBrowse.UseVisualStyleBackColor = true;
            this.btnBrowse.Click += new System.EventHandler(this.btnBrowse_Click);
            // 
            // btnScan
            // 
            this.btnScan.Location = new System.Drawing.Point(914, 11);
            this.btnScan.Name = "btnScan";
            this.btnScan.Size = new System.Drawing.Size(160, 28);
            this.btnScan.TabIndex = 3;
            this.btnScan.Text = "扫描 Log 文件";
            this.btnScan.UseVisualStyleBackColor = true;
            this.btnScan.Click += new System.EventHandler(this.btnScan_Click);
            // 
            // chkRecursive
            // 
            this.chkRecursive.AutoSize = true;
            this.chkRecursive.ForeColor = System.Drawing.Color.FromArgb(31, 58, 95);
            this.chkRecursive.Location = new System.Drawing.Point(1090, 16);
            this.chkRecursive.Name = "chkRecursive";
            this.chkRecursive.Size = new System.Drawing.Size(99, 21);
            this.chkRecursive.TabIndex = 4;
            this.chkRecursive.Text = "含子文件夹";
            this.chkRecursive.UseVisualStyleBackColor = true;
            // 
            // ---------------- 卡片一 ----------------
            // 
            // pnlLogs
            // 
            this.pnlLogs.Controls.Add(this.lblStep1);
            this.pnlLogs.Controls.Add(this.lvLogs);
            this.pnlLogs.Controls.Add(this.btnCheckAll);
            this.pnlLogs.Controls.Add(this.btnUncheckAll);
            this.pnlLogs.Controls.Add(this.lblLogInfo);
            this.pnlLogs.Location = new System.Drawing.Point(16, 140);
            this.pnlLogs.Name = "pnlLogs";
            this.pnlLogs.Size = new System.Drawing.Size(470, 430);
            this.pnlLogs.TabIndex = 2;
            // 
            // lblStep1
            // 
            this.lblStep1.AutoSize = true;
            this.lblStep1.Font = new System.Drawing.Font("微软雅黑", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblStep1.ForeColor = System.Drawing.Color.FromArgb(31, 95, 168);
            this.lblStep1.Location = new System.Drawing.Point(14, 12);
            this.lblStep1.Name = "lblStep1";
            this.lblStep1.Size = new System.Drawing.Size(158, 19);
            this.lblStep1.TabIndex = 0;
            this.lblStep1.Text = "① 选择 Log 文件";
            // 
            // lvLogs
            // 
            this.lvLogs.BackColor = System.Drawing.Color.White;
            this.lvLogs.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lvLogs.CheckBoxes = true;
            this.lvLogs.FullRowSelect = true;
            this.lvLogs.GridLines = false;
            this.lvLogs.HideSelection = false;
            this.lvLogs.Location = new System.Drawing.Point(14, 40);
            this.lvLogs.Name = "lvLogs";
            this.lvLogs.Size = new System.Drawing.Size(442, 332);
            this.lvLogs.TabIndex = 1;
            this.lvLogs.UseCompatibleStateImageBehavior = false;
            this.lvLogs.View = System.Windows.Forms.View.Details;
            this.lvLogs.ItemChecked += new System.Windows.Forms.ItemCheckedEventHandler(this.lvLogs_ItemChecked);
            // 
            // btnCheckAll
            // 
            this.btnCheckAll.Location = new System.Drawing.Point(14, 384);
            this.btnCheckAll.Name = "btnCheckAll";
            this.btnCheckAll.Size = new System.Drawing.Size(80, 28);
            this.btnCheckAll.TabIndex = 2;
            this.btnCheckAll.Text = "全选";
            this.btnCheckAll.UseVisualStyleBackColor = true;
            this.btnCheckAll.Click += new System.EventHandler(this.btnCheckAll_Click);
            // 
            // btnUncheckAll
            // 
            this.btnUncheckAll.Location = new System.Drawing.Point(100, 384);
            this.btnUncheckAll.Name = "btnUncheckAll";
            this.btnUncheckAll.Size = new System.Drawing.Size(80, 28);
            this.btnUncheckAll.TabIndex = 3;
            this.btnUncheckAll.Text = "全不选";
            this.btnUncheckAll.UseVisualStyleBackColor = true;
            this.btnUncheckAll.Click += new System.EventHandler(this.btnUncheckAll_Click);
            // 
            // lblLogInfo
            // 
            this.lblLogInfo.AutoSize = true;
            this.lblLogInfo.ForeColor = System.Drawing.Color.FromArgb(122, 140, 163);
            this.lblLogInfo.Location = new System.Drawing.Point(190, 390);
            this.lblLogInfo.Name = "lblLogInfo";
            this.lblLogInfo.Size = new System.Drawing.Size(83, 17);
            this.lblLogInfo.TabIndex = 4;
            this.lblLogInfo.Text = "共 0 个 Log";
            // 
            // ---------------- 卡片二 ----------------
            // 
            // pnlCols
            // 
            this.pnlCols.Controls.Add(this.lblStep2);
            this.pnlCols.Controls.Add(this.txtColFilter);
            this.pnlCols.Controls.Add(this.lblColHint);
            this.pnlCols.Controls.Add(this.clbCols);
            this.pnlCols.Controls.Add(this.btnColAll);
            this.pnlCols.Controls.Add(this.btnColNone);
            this.pnlCols.Controls.Add(this.btnColRead);
            this.pnlCols.Controls.Add(this.btnColSet);
            this.pnlCols.Location = new System.Drawing.Point(494, 140);
            this.pnlCols.Name = "pnlCols";
            this.pnlCols.Size = new System.Drawing.Size(410, 430);
            this.pnlCols.TabIndex = 3;
            // 
            // lblStep2
            // 
            this.lblStep2.AutoSize = true;
            this.lblStep2.Font = new System.Drawing.Font("微软雅黑", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblStep2.ForeColor = System.Drawing.Color.FromArgb(31, 95, 168);
            this.lblStep2.Location = new System.Drawing.Point(14, 12);
            this.lblStep2.Name = "lblStep2";
            this.lblStep2.Size = new System.Drawing.Size(216, 19);
            this.lblStep2.TabIndex = 0;
            this.lblStep2.Text = "② 选择纵坐标列（可多选）";
            // 
            // txtColFilter
            // 
            this.txtColFilter.Location = new System.Drawing.Point(14, 40);
            this.txtColFilter.Name = "txtColFilter";
            this.txtColFilter.Size = new System.Drawing.Size(200, 23);
            this.txtColFilter.TabIndex = 1;
            this.txtColFilter.TextChanged += new System.EventHandler(this.txtColFilter_TextChanged);
            // 
            // lblColHint
            // 
            this.lblColHint.AutoSize = true;
            this.lblColHint.ForeColor = System.Drawing.Color.FromArgb(122, 140, 163);
            this.lblColHint.Location = new System.Drawing.Point(220, 44);
            this.lblColHint.Name = "lblColHint";
            this.lblColHint.Size = new System.Drawing.Size(95, 17);
            this.lblColHint.TabIndex = 2;
            this.lblColHint.Text = "如 Flow / Gap";
            // 
            // clbCols
            // 
            this.clbCols.BackColor = System.Drawing.Color.White;
            this.clbCols.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.clbCols.CheckOnClick = true;
            this.clbCols.HorizontalScrollbar = true;
            this.clbCols.Location = new System.Drawing.Point(14, 70);
            this.clbCols.Name = "clbCols";
            this.clbCols.Size = new System.Drawing.Size(382, 304);
            this.clbCols.TabIndex = 3;
            this.clbCols.ItemCheck += new System.Windows.Forms.ItemCheckEventHandler(this.clbCols_ItemCheck);
            // 
            // btnColAll
            // 
            this.btnColAll.Location = new System.Drawing.Point(14, 384);
            this.btnColAll.Name = "btnColAll";
            this.btnColAll.Size = new System.Drawing.Size(66, 28);
            this.btnColAll.TabIndex = 4;
            this.btnColAll.Text = "全选";
            this.btnColAll.UseVisualStyleBackColor = true;
            this.btnColAll.Click += new System.EventHandler(this.btnColAll_Click);
            // 
            // btnColNone
            // 
            this.btnColNone.Location = new System.Drawing.Point(86, 384);
            this.btnColNone.Name = "btnColNone";
            this.btnColNone.Size = new System.Drawing.Size(58, 28);
            this.btnColNone.TabIndex = 5;
            this.btnColNone.Text = "清空";
            this.btnColNone.UseVisualStyleBackColor = true;
            this.btnColNone.Click += new System.EventHandler(this.btnColNone_Click);
            // 
            // btnColRead
            // 
            this.btnColRead.Location = new System.Drawing.Point(150, 384);
            this.btnColRead.Name = "btnColRead";
            this.btnColRead.Size = new System.Drawing.Size(116, 28);
            this.btnColRead.TabIndex = 6;
            this.btnColRead.Text = "只选 Read 列";
            this.btnColRead.UseVisualStyleBackColor = true;
            this.btnColRead.Click += new System.EventHandler(this.btnColRead_Click);
            // 
            // btnColSet
            // 
            this.btnColSet.Location = new System.Drawing.Point(272, 384);
            this.btnColSet.Name = "btnColSet";
            this.btnColSet.Size = new System.Drawing.Size(116, 28);
            this.btnColSet.TabIndex = 7;
            this.btnColSet.Text = "只选 Set 列";
            this.btnColSet.UseVisualStyleBackColor = true;
            this.btnColSet.Click += new System.EventHandler(this.btnColSet_Click);
            // 
            // ---------------- 卡片四：预览 ----------------
            // 
            // pnlPreview
            // 
            this.pnlPreview.Controls.Add(this.lblStep4);
            this.pnlPreview.Controls.Add(this.pnlPreviewChart);
            this.pnlPreview.Controls.Add(this.lblPreviewHint);
            this.pnlPreview.Controls.Add(this.btnRefreshPreview);
            this.pnlPreview.Location = new System.Drawing.Point(912, 140);
            this.pnlPreview.Name = "pnlPreview";
            this.pnlPreview.Size = new System.Drawing.Size(352, 430);
            this.pnlPreview.TabIndex = 4;
            // 
            // lblStep4
            // 
            this.lblStep4.AutoSize = true;
            this.lblStep4.Font = new System.Drawing.Font("微软雅黑", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblStep4.ForeColor = System.Drawing.Color.FromArgb(31, 95, 168);
            this.lblStep4.Location = new System.Drawing.Point(14, 12);
            this.lblStep4.Name = "lblStep4";
            this.lblStep4.Size = new System.Drawing.Size(116, 19);
            this.lblStep4.TabIndex = 0;
            this.lblStep4.Text = "③ 曲线预览";
            // 
            // pnlPreviewChart
            // 
            this.pnlPreviewChart.BackColor = System.Drawing.Color.White;
            this.pnlPreviewChart.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlPreviewChart.Location = new System.Drawing.Point(14, 40);
            this.pnlPreviewChart.Name = "pnlPreviewChart";
            this.pnlPreviewChart.Size = new System.Drawing.Size(324, 330);
            this.pnlPreviewChart.TabIndex = 1;
            this.pnlPreviewChart.Paint += new System.Windows.Forms.PaintEventHandler(this.PreviewChart_Paint);
            this.pnlPreviewChart.Resize += new System.EventHandler(this.PreviewChart_Resize);
            this.pnlPreviewChart.MouseMove += new System.Windows.Forms.MouseEventHandler(this.PreviewChart_MouseMove);
            this.pnlPreviewChart.MouseLeave += new System.EventHandler(this.PreviewChart_MouseLeave);
            // 
            // lblPreviewHint
            // 
            this.lblPreviewHint.AutoSize = true;
            this.lblPreviewHint.ForeColor = System.Drawing.Color.FromArgb(122, 140, 163);
            this.lblPreviewHint.Location = new System.Drawing.Point(14, 378);
            this.lblPreviewHint.Name = "lblPreviewHint";
            this.lblPreviewHint.Size = new System.Drawing.Size(191, 17);
            this.lblPreviewHint.TabIndex = 2;
            this.lblPreviewHint.Text = "对比所选 Log 的前 3 列";
            // 
            // btnRefreshPreview
            // 
            this.btnRefreshPreview.Location = new System.Drawing.Point(232, 372);
            this.btnRefreshPreview.Name = "btnRefreshPreview";
            this.btnRefreshPreview.Size = new System.Drawing.Size(106, 26);
            this.btnRefreshPreview.TabIndex = 3;
            this.btnRefreshPreview.Text = "刷新预览";
            this.btnRefreshPreview.UseVisualStyleBackColor = true;
            this.btnRefreshPreview.Click += new System.EventHandler(this.btnRefreshPreview_Click);
            // 
            // ---------------- 卡片三 ----------------
            // 
            // pnlOpts
            // 
            this.pnlOpts.Controls.Add(this.lblStep3);
            this.pnlOpts.Controls.Add(this.lblHead);
            this.pnlOpts.Controls.Add(this.numHead);
            this.pnlOpts.Controls.Add(this.lblTail);
            this.pnlOpts.Controls.Add(this.numTail);
            this.pnlOpts.Controls.Add(this.lblStepFilter);
            this.pnlOpts.Controls.Add(this.txtSteps);
            this.pnlOpts.Controls.Add(this.chkResample);
            this.pnlOpts.Controls.Add(this.numInterval);
            this.pnlOpts.Controls.Add(this.lblInterval);
            this.pnlOpts.Controls.Add(this.lblOut);
            this.pnlOpts.Controls.Add(this.txtOut);
            this.pnlOpts.Controls.Add(this.btnOutBrowse);
            this.pnlOpts.Controls.Add(this.btnOpenFolder);
            this.pnlOpts.Controls.Add(this.chkPng);
            this.pnlOpts.Controls.Add(this.lblOutHint);
            this.pnlOpts.Location = new System.Drawing.Point(16, 580);
            this.pnlOpts.Name = "pnlOpts";
            this.pnlOpts.Size = new System.Drawing.Size(1248, 124);
            this.pnlOpts.TabIndex = 5;
            // 
            // lblStep3
            // 
            this.lblStep3.AutoSize = true;
            this.lblStep3.Font = new System.Drawing.Font("微软雅黑", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblStep3.ForeColor = System.Drawing.Color.FromArgb(31, 95, 168);
            this.lblStep3.Location = new System.Drawing.Point(14, 8);
            this.lblStep3.Name = "lblStep3";
            this.lblStep3.Size = new System.Drawing.Size(166, 19);
            this.lblStep3.TabIndex = 0;
            this.lblStep3.Text = "④ 数据范围与输出";
            // 
            // lblHead
            // 
            this.lblHead.AutoSize = true;
            this.lblHead.ForeColor = System.Drawing.Color.FromArgb(31, 58, 95);
            this.lblHead.Location = new System.Drawing.Point(16, 40);
            this.lblHead.Name = "lblHead";
            this.lblHead.Size = new System.Drawing.Size(77, 17);
            this.lblHead.TabIndex = 1;
            this.lblHead.Text = "剔除头(秒)";
            // 
            // numHead
            // 
            this.numHead.DecimalPlaces = 1;
            this.numHead.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            this.numHead.Location = new System.Drawing.Point(98, 36);
            this.numHead.Maximum = new decimal(new int[] { 3600, 0, 0, 0 });
            this.numHead.Name = "numHead";
            this.numHead.Size = new System.Drawing.Size(64, 23);
            this.numHead.TabIndex = 2;
            this.numHead.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.numHead.Value = new decimal(new int[] { 3, 0, 0, 0 });
            this.numHead.ValueChanged += new System.EventHandler(this.FilterChanged);
            // 
            // lblTail
            // 
            this.lblTail.AutoSize = true;
            this.lblTail.ForeColor = System.Drawing.Color.FromArgb(31, 58, 95);
            this.lblTail.Location = new System.Drawing.Point(172, 40);
            this.lblTail.Name = "lblTail";
            this.lblTail.Size = new System.Drawing.Size(77, 17);
            this.lblTail.TabIndex = 3;
            this.lblTail.Text = "剔除尾(秒)";
            // 
            // numTail
            // 
            this.numTail.DecimalPlaces = 1;
            this.numTail.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            this.numTail.Location = new System.Drawing.Point(252, 36);
            this.numTail.Maximum = new decimal(new int[] { 3600, 0, 0, 0 });
            this.numTail.Name = "numTail";
            this.numTail.Size = new System.Drawing.Size(64, 23);
            this.numTail.TabIndex = 4;
            this.numTail.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.numTail.Value = new decimal(new int[] { 1, 0, 0, 0 });
            this.numTail.ValueChanged += new System.EventHandler(this.FilterChanged);
            // 
            // lblStepFilter
            // 
            this.lblStepFilter.AutoSize = true;
            this.lblStepFilter.ForeColor = System.Drawing.Color.FromArgb(31, 58, 95);
            this.lblStepFilter.Location = new System.Drawing.Point(330, 40);
            this.lblStepFilter.Name = "lblStepFilter";
            this.lblStepFilter.Size = new System.Drawing.Size(218, 17);
            this.lblStepFilter.TabIndex = 5;
            this.lblStepFilter.Text = "只看 StepID（如 1,2 或 1-3）";
            // 
            // txtSteps
            // 
            this.txtSteps.Location = new System.Drawing.Point(558, 36);
            this.txtSteps.Name = "txtSteps";
            this.txtSteps.Size = new System.Drawing.Size(130, 23);
            this.txtSteps.TabIndex = 6;
            this.txtSteps.TextChanged += new System.EventHandler(this.FilterChanged);
            // 
            // chkResample
            // 
            this.chkResample.AutoSize = true;
            this.chkResample.ForeColor = System.Drawing.Color.FromArgb(31, 58, 95);
            this.chkResample.Location = new System.Drawing.Point(702, 38);
            this.chkResample.Name = "chkResample";
            this.chkResample.Size = new System.Drawing.Size(99, 21);
            this.chkResample.TabIndex = 7;
            this.chkResample.Text = "重采样对齐";
            this.chkResample.UseVisualStyleBackColor = true;
            // 
            // numInterval
            // 
            this.numInterval.DecimalPlaces = 2;
            this.numInterval.Increment = new decimal(new int[] { 5, 0, 0, 131072 });
            this.numInterval.Location = new System.Drawing.Point(802, 36);
            this.numInterval.Maximum = new decimal(new int[] { 60, 0, 0, 0 });
            this.numInterval.Minimum = new decimal(new int[] { 1, 0, 0, 131072 });
            this.numInterval.Name = "numInterval";
            this.numInterval.Size = new System.Drawing.Size(62, 23);
            this.numInterval.TabIndex = 8;
            this.numInterval.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.numInterval.Value = new decimal(new int[] { 30, 0, 0, 131072 });
            // 
            // lblInterval
            // 
            this.lblInterval.AutoSize = true;
            this.lblInterval.ForeColor = System.Drawing.Color.FromArgb(122, 140, 163);
            this.lblInterval.Location = new System.Drawing.Point(868, 40);
            this.lblInterval.Name = "lblInterval";
            this.lblInterval.Size = new System.Drawing.Size(79, 17);
            this.lblInterval.TabIndex = 9;
            this.lblInterval.Text = "秒 / 点（对比图）";
            // 
            // lblOut
            // 
            this.lblOut.AutoSize = true;
            this.lblOut.ForeColor = System.Drawing.Color.FromArgb(31, 58, 95);
            this.lblOut.Location = new System.Drawing.Point(16, 76);
            this.lblOut.Name = "lblOut";
            this.lblOut.Size = new System.Drawing.Size(65, 17);
            this.lblOut.TabIndex = 10;
            this.lblOut.Text = "输出文件";
            // 
            // txtOut
            // 
            this.txtOut.Location = new System.Drawing.Point(88, 72);
            this.txtOut.Name = "txtOut";
            this.txtOut.Size = new System.Drawing.Size(760, 23);
            this.txtOut.TabIndex = 11;
            // 
            // btnOutBrowse
            // 
            this.btnOutBrowse.Location = new System.Drawing.Point(856, 71);
            this.btnOutBrowse.Name = "btnOutBrowse";
            this.btnOutBrowse.Size = new System.Drawing.Size(86, 26);
            this.btnOutBrowse.TabIndex = 12;
            this.btnOutBrowse.Text = "另存...";
            this.btnOutBrowse.UseVisualStyleBackColor = true;
            this.btnOutBrowse.Click += new System.EventHandler(this.btnOutBrowse_Click);
            // 
            // btnOpenFolder
            // 
            this.btnOpenFolder.Location = new System.Drawing.Point(948, 71);
            this.btnOpenFolder.Name = "btnOpenFolder";
            this.btnOpenFolder.Size = new System.Drawing.Size(106, 26);
            this.btnOpenFolder.TabIndex = 13;
            this.btnOpenFolder.Text = "打开目录";
            this.btnOpenFolder.UseVisualStyleBackColor = true;
            this.btnOpenFolder.Click += new System.EventHandler(this.btnOpenFolder_Click);
            // 
            // chkPng
            // 
            this.chkPng.AutoSize = true;
            this.chkPng.ForeColor = System.Drawing.Color.FromArgb(31, 58, 95);
            this.chkPng.Location = new System.Drawing.Point(1066, 74);
            this.chkPng.Name = "chkPng";
            this.chkPng.Size = new System.Drawing.Size(147, 21);
            this.chkPng.TabIndex = 14;
            this.chkPng.Text = "同时导出图表 PNG";
            this.chkPng.UseVisualStyleBackColor = true;
            // 
            // lblOutHint
            // 
            this.lblOutHint.AutoSize = true;
            this.lblOutHint.ForeColor = System.Drawing.Color.FromArgb(122, 140, 163);
            this.lblOutHint.Location = new System.Drawing.Point(88, 100);
            this.lblOutHint.Name = "lblOutHint";
            this.lblOutHint.Size = new System.Drawing.Size(647, 17);
            this.lblOutHint.TabIndex = 15;
            this.lblOutHint.Text = "生成内容：明细 Sheet（带曲线图、异常点标红） + 汇总 + 统计（含 Min/Max/超差） + 异常清单 + 可选对比图";
            // 
            // ---------------- 底部 ----------------
            // 
            // txtLog
            // 
            this.txtLog.BackColor = System.Drawing.Color.White;
            this.txtLog.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtLog.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.txtLog.Location = new System.Drawing.Point(16, 766);
            this.txtLog.Multiline = true;
            this.txtLog.Name = "txtLog";
            this.txtLog.ReadOnly = true;
            this.txtLog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtLog.Size = new System.Drawing.Size(1248, 84);
            this.txtLog.TabIndex = 7;
            // 
            // btnRun
            // 
            this.btnRun.Font = new System.Drawing.Font("微软雅黑", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnRun.Location = new System.Drawing.Point(16, 712);
            this.btnRun.Name = "btnRun";
            this.btnRun.Size = new System.Drawing.Size(190, 46);
            this.btnRun.TabIndex = 6;
            this.btnRun.Text = "⑤ 生成 Excel";
            this.btnRun.UseVisualStyleBackColor = true;
            this.btnRun.Click += new System.EventHandler(this.btnRun_Click);
            // 
            // btnOpenResult
            // 
            this.btnOpenResult.Location = new System.Drawing.Point(216, 712);
            this.btnOpenResult.Name = "btnOpenResult";
            this.btnOpenResult.Size = new System.Drawing.Size(150, 46);
            this.btnOpenResult.TabIndex = 7;
            this.btnOpenResult.Text = "打开结果文件";
            this.btnOpenResult.UseVisualStyleBackColor = true;
            this.btnOpenResult.Click += new System.EventHandler(this.btnOpenResult_Click);
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(122, 140, 163);
            this.lblStatus.Location = new System.Drawing.Point(386, 728);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(35, 17);
            this.lblStatus.TabIndex = 9;
            this.lblStatus.Text = "就绪";
            // 
            // progressBar1
            // 
            this.progressBar1.Location = new System.Drawing.Point(16, 858);
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new System.Drawing.Size(1248, 10);
            this.progressBar1.Style = System.Windows.Forms.ProgressBarStyle.Blocks;
            this.progressBar1.TabIndex = 8;
            // 
            // Form1
            // 
            this.AllowDrop = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(242, 245, 249);
            this.ClientSize = new System.Drawing.Size(1280, 878);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlToolbar);
            this.Controls.Add(this.pnlLogs);
            this.Controls.Add(this.pnlCols);
            this.Controls.Add(this.pnlPreview);
            this.Controls.Add(this.pnlOpts);
            this.Controls.Add(this.btnRun);
            this.Controls.Add(this.btnOpenResult);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.txtLog);
            this.Controls.Add(this.progressBar1);
            this.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "CMP测试log读取分析工具 v1.0";
            this.DragEnter += new System.Windows.Forms.DragEventHandler(this.Form1_DragEnter);
            this.DragDrop += new System.Windows.Forms.DragEventHandler(this.Form1_DragDrop);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlToolbar.ResumeLayout(false);
            this.pnlToolbar.PerformLayout();
            this.pnlLogs.ResumeLayout(false);
            this.pnlLogs.PerformLayout();
            this.pnlCols.ResumeLayout(false);
            this.pnlCols.PerformLayout();
            this.pnlPreview.ResumeLayout(false);
            this.pnlPreview.PerformLayout();
            this.pnlOpts.ResumeLayout(false);
            this.pnlOpts.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numHead)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTail)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numInterval)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
