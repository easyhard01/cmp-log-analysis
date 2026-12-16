using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Windows.Forms;

namespace LogChart
{
    public partial class Form1 : Form
    {
        private readonly List<LogFileData> _files = new List<LogFileData>();
        private readonly HashSet<string> _checkedColumns = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        private bool _busy;
        private bool _fillingCols;

        public Form1()
        {
            InitializeComponent();

            lvLogs.Columns.Add("文件", 190);
            lvLogs.Columns.Add("名称", 70);
            lvLogs.Columns.Add("行数", 70);
            lvLogs.Columns.Add("时长(s)", 75);
            lvLogs.Columns.Add("列数", 90);

            txtFolder.Text = Application.StartupPath;
            txtOut.Text = Path.Combine(Application.StartupPath, "Log汇总.xlsx");
            numHead.Value = 3m;
            numTail.Value = 1m;

            UiLog("使用步骤：选文件夹 → 扫描 Log → 勾选纵坐标列 → 设置剔除时间 → 生成 Excel。");
        }

        // ---------------- 通用 ----------------

        private void UiLog(string msg)
        {
            if (InvokeRequired)
            {
                try { BeginInvoke(new Action<string>(UiLog), msg); }
                catch { }
                return;
            }
            txtLog.AppendText(DateTime.Now.ToString("HH:mm:ss") + "  " + msg + Environment.NewLine);
        }

        private void MessageBoxShow(string msg)
        {
            if (InvokeRequired)
            {
                try { BeginInvoke(new Action<string>(MessageBoxShow), msg); }
                catch { }
                return;
            }
            MessageBox.Show(this, msg, "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void RunAsync(Action work, Action done)
        {
            Thread th = new Thread(delegate()
            {
                bool ok = false;
                try
                {
                    work();
                    ok = true;
                }
                catch (Exception ex)
                {
                    UiLog("出错：" + ex.Message);
                    MessageBoxShow("出错：" + ex.Message);
                }
                if (ok && done != null)
                {
                    try { BeginInvoke(done); }
                    catch { }
                }
                else
                {
                    try { BeginInvoke(new Action(delegate { SetBusy(false); })); }
                    catch { }
                }
            });
            th.IsBackground = true;
            th.SetApartmentState(ApartmentState.STA);
            th.Start();
        }

        private void SetBusy(bool busy)
        {
            _busy = busy;
            Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
            btnBrowse.Enabled = !busy;
            btnScan.Enabled = !busy;
            btnRun.Enabled = !busy;
            btnOutBrowse.Enabled = !busy;
            progressBar1.Style = busy ? ProgressBarStyle.Marquee : ProgressBarStyle.Blocks;
            progressBar1.MarqueeAnimationSpeed = busy ? 40 : 0;
        }

        // ---------------- 扫描 ----------------

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog dlg = new FolderBrowserDialog())
            {
                dlg.Description = "选择 Log 文件夹";
                if (Directory.Exists(txtFolder.Text)) dlg.SelectedPath = txtFolder.Text;
                if (dlg.ShowDialog(this) == DialogResult.OK) txtFolder.Text = dlg.SelectedPath;
            }
        }

        private void btnScan_Click(object sender, EventArgs e)
        {
            if (_busy) return;
            string dir = txtFolder.Text.Trim();
            if (!Directory.Exists(dir))
            {
                MessageBox.Show(this, "文件夹不存在：" + dir, "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _checkedColumns.Clear();
            txtLog.Clear();
            SetBusy(true);
            UiLog("开始扫描：" + dir);

            RunAsync(delegate
            {
                string[] files = Directory.GetFiles(dir, "*.txt");
                Array.Sort(files, StringComparer.OrdinalIgnoreCase);
                List<LogFileData> list = new List<LogFileData>();

                foreach (string f in files)
                {
                    try
                    {
                        LogFileData d = LogParser.Parse(f);
                        if (d.Columns.Count == 0 || d.RawValues.Count == 0)
                        {
                            UiLog("跳过（没识别到表头或数据）：" + Path.GetFileName(f));
                            continue;
                        }
                        list.Add(d);
                        UiLog("读取 " + d.FileName + "：行数 " + d.RawValues.Count +
                              "，时长 " + d.RawDuration.ToString("0.0") + " 秒，列数 " + d.Columns.Count);
                    }
                    catch (Exception ex)
                    {
                        UiLog("读取失败 " + Path.GetFileName(f) + "：" + ex.Message);
                    }
                }

                Invoke(new Action(delegate { FillFileList(list); }));
            },
            delegate
            {
                SetBusy(false);
                UiLog("扫描完成，共 " + _files.Count + " 个 Log。请勾选纵坐标列后生成 Excel。");
            });
        }

        private void FillFileList(List<LogFileData> list)
        {
            _files.Clear();
            _files.AddRange(list);

            lvLogs.BeginUpdate();
            lvLogs.Items.Clear();
            foreach (LogFileData d in list)
            {
                ListViewItem it = new ListViewItem(d.FileName);
                it.SubItems.Add(d.Tag);
                it.SubItems.Add(d.RawValues.Count.ToString());
                it.SubItems.Add(d.RawDuration.ToString("0.0"));
                it.SubItems.Add(d.Columns.Count.ToString());
                it.Tag = d;
                it.Checked = true;
                lvLogs.Items.Add(it);
            }
            lvLogs.EndUpdate();

            // 默认勾选前两列，方便直接点生成
            List<string> all = AllColumnNames();
            for (int i = 0; i < all.Count && i < 2; i++) _checkedColumns.Add(all[i]);
            RebuildColumnList();

            UpdateLogInfo();
        }

        // ---------------- 列列表 ----------------

        private List<string> AllColumnNames()
        {
            List<string> names = new List<string>();
            HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (LogFileData d in _files)
            {
                foreach (string c in d.Columns)
                {
                    if (seen.Add(c)) names.Add(c);
                }
            }
            return names;
        }

        private void RebuildColumnList()
        {
            _fillingCols = true;
            clbCols.BeginUpdate();
            clbCols.Items.Clear();
            string filter = txtColFilter.Text.Trim();
            foreach (string n in AllColumnNames())
            {
                if (filter.Length > 0 && n.IndexOf(filter, StringComparison.OrdinalIgnoreCase) < 0) continue;
                int i = clbCols.Items.Add(n);
                clbCols.SetItemChecked(i, _checkedColumns.Contains(n));
            }
            clbCols.EndUpdate();
            _fillingCols = false;
        }

        private void txtColFilter_TextChanged(object sender, EventArgs e)
        {
            RebuildColumnList();
        }

        private void clbCols_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            if (_fillingCols) return;
            if (clbCols.Items.Count <= e.Index) return;
            string name = clbCols.Items[e.Index].ToString();
            if (e.NewValue == CheckState.Checked) _checkedColumns.Add(name);
            else _checkedColumns.Remove(name);
        }

        private void btnColAll_Click(object sender, EventArgs e)
        {
            foreach (object o in clbCols.Items) _checkedColumns.Add(o.ToString());
            RebuildColumnList();
        }

        private void btnColNone_Click(object sender, EventArgs e)
        {
            if (txtColFilter.Text.Trim().Length == 0)
            {
                _checkedColumns.Clear();
            }
            else
            {
                foreach (object o in clbCols.Items) _checkedColumns.Remove(o.ToString());
            }
            RebuildColumnList();
        }

        private void btnColRead_Click(object sender, EventArgs e)
        {
            _checkedColumns.Clear();
            foreach (string n in AllColumnNames())
            {
                if (n.IndexOf(" Read", StringComparison.OrdinalIgnoreCase) >= 0) _checkedColumns.Add(n);
            }
            RebuildColumnList();
        }

        private void btnColSet_Click(object sender, EventArgs e)
        {
            _checkedColumns.Clear();
            foreach (string n in AllColumnNames())
            {
                if (n.IndexOf(" Set", StringComparison.OrdinalIgnoreCase) >= 0) _checkedColumns.Add(n);
            }
            RebuildColumnList();
        }

        // ---------------- Log 列表按钮 ----------------

        private void btnCheckAll_Click(object sender, EventArgs e)
        {
            foreach (ListViewItem it in lvLogs.Items) it.Checked = true;
        }

        private void btnUncheckAll_Click(object sender, EventArgs e)
        {
            foreach (ListViewItem it in lvLogs.Items) it.Checked = false;
        }

        private void lvLogs_ItemChecked(object sender, ItemCheckedEventArgs e)
        {
            UpdateLogInfo();
        }

        private void UpdateLogInfo()
        {
            lblLogInfo.Text = "共 " + _files.Count + " 个 Log，已勾选 " + lvLogs.CheckedItems.Count + " 个";
        }

        // ---------------- 输出路径 ----------------

        private void btnOutBrowse_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog dlg = new SaveFileDialog())
            {
                dlg.Filter = "Excel 文件|*.xlsx";
                dlg.FileName = "Log汇总.xlsx";
                if (Directory.Exists(Path.GetDirectoryName(txtOut.Text))) dlg.InitialDirectory = Path.GetDirectoryName(txtOut.Text);
                if (dlg.ShowDialog(this) == DialogResult.OK) txtOut.Text = dlg.FileName;
            }
        }

        private void btnOpenFolder_Click(object sender, EventArgs e)
        {
            string dir = Path.GetDirectoryName(txtOut.Text);
            if (Directory.Exists(dir)) Process.Start("explorer.exe", "\"" + dir + "\"");
        }

        private void btnOpenResult_Click(object sender, EventArgs e)
        {
            string path = txtOut.Text;
            if (File.Exists(path))
            {
                try { Process.Start(path); }
                catch (Exception ex) { MessageBoxShow("打不开文件：" + ex.Message); }
            }
            else
            {
                MessageBoxShow("文件还没有生成：" + path);
            }
        }

        // ---------------- 生成 Excel ----------------

        private void btnRun_Click(object sender, EventArgs e)
        {
            if (_busy) return;

            List<LogFileData> sel = new List<LogFileData>();
            foreach (ListViewItem it in lvLogs.CheckedItems)
            {
                LogFileData d = it.Tag as LogFileData;
                if (d != null) sel.Add(d);
            }
            if (sel.Count == 0)
            {
                MessageBox.Show(this, "请先勾选至少一个 Log 文件。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            List<string> cols = new List<string>();
            foreach (string n in AllColumnNames())
            {
                if (_checkedColumns.Contains(n)) cols.Add(n);
            }
            if (cols.Count == 0)
            {
                MessageBox.Show(this, "请先勾选至少一列作为纵坐标（Y 轴）。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string outPath = txtOut.Text.Trim();
            if (outPath.Length == 0)
            {
                MessageBox.Show(this, "请填写输出文件路径。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!outPath.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase)) outPath += ".xlsx";
            txtOut.Text = outPath;

            if (File.Exists(outPath))
            {
                DialogResult r = MessageBox.Show(this, "文件已存在，要覆盖吗？\r\n" + outPath, "确认",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (r != DialogResult.Yes) return;
            }

            double head = (double)numHead.Value;
            double tail = (double)numTail.Value;

            SetBusy(true);
            UiLog("开始生成：" + sel.Count + " 个 Log，选中 " + cols.Count + " 列，剔除前 " + head + " 秒、后 " + tail + " 秒。");

            RunAsync(delegate
            {
                ExcelExporter ex = new ExcelExporter();
                try
                {
                    ex.Export(sel, cols, head, tail, outPath, UiLog);
                }
                finally
                {
                    ex.Dispose();
                }
            },
            delegate
            {
                SetBusy(false);
                btnOpenResult.Enabled = File.Exists(outPath);
                UiLog("生成完成：" + outPath);
                MessageBox.Show(this, "Excel 已生成：\r\n" + outPath, "完成", MessageBoxButtons.OK, MessageBoxIcon.Information);
            });
        }
    }
}
