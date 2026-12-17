using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace LogChart
{
    public partial class Form1 : Form
    {
        private readonly List<LogFileData> _files = new List<LogFileData>();
        private readonly HashSet<string> _checkedColumns = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        private bool _busy;

        private List<string> _rememberedColumns;
        private List<string> _rememberedFiles;

        private static readonly Color[] PreviewColors = new Color[]
        {
            Color.FromArgb(0x1F,0x77,0xB4), Color.FromArgb(0xFF,0x7F,0x0E),
            Color.FromArgb(0x2C,0xA0,0x2C), Color.FromArgb(0xD6,0x27,0x28),
            Color.FromArgb(0x94,0x67,0xBD), Color.FromArgb(0x8C,0x56,0x4B),
            Color.FromArgb(0xE3,0x77,0xC2), Color.FromArgb(0x17,0xBE,0xCF)
        };

        private string SettingsFile
        {
            get { return Path.Combine(Application.StartupPath, "settings.ini"); }
        }

        public Form1()
        {
            InitializeComponent();
            DoubleBuffered = true;

            lvLogs.Columns.Add("文件", 170);
            lvLogs.Columns.Add("名称", 60);
            lvLogs.Columns.Add("行数", 55);
            lvLogs.Columns.Add("时长(s)", 60);
            lvLogs.Columns.Add("列数", 55);

            ImageList rowHeight = new ImageList();
            rowHeight.ImageSize = new Size(1, 24);
            lvLogs.SmallImageList = rowHeight;

            txtFolder.Text = Application.StartupPath;
            txtOut.Text = Path.Combine(Application.StartupPath, "Log汇总_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".xlsx");
            numHead.Value = 3m;
            numTail.Value = 1m;

            ApplyTheme();
            LoadSettings();

            UiLog("使用步骤：选文件夹 → 扫描 Log → 勾选纵坐标列（右侧可预览）→ 设置过滤条件 → 生成 Excel。");
            UiLog("也可以直接把 txt 文件或文件夹拖进窗口。");

            this.Shown += delegate
            {
                if (!_busy && Directory.Exists(txtFolder.Text)) ScanFolder();
            };
        }

        // ---------------- 界面样式 ----------------

        private void ApplyTheme()
        {
            Color accent = Color.FromArgb(31, 95, 168);
            Color accentDark = Color.FromArgb(24, 76, 138);
            Color border = Color.FromArgb(200, 212, 227);
            Color text = Color.FromArgb(31, 58, 95);

            foreach (Control c in GetAllControls(this))
            {
                Button b = c as Button;
                if (b == null) continue;
                b.FlatStyle = FlatStyle.Flat;
                b.FlatAppearance.BorderSize = 1;
                b.FlatAppearance.BorderColor = border;
                b.FlatAppearance.MouseOverBackColor = Color.FromArgb(232, 240, 250);
                b.FlatAppearance.MouseDownBackColor = Color.FromArgb(214, 228, 245);
                b.BackColor = Color.White;
                b.ForeColor = text;
                b.Cursor = Cursors.Hand;
            }

            foreach (Button b in new Button[] { btnScan, btnRun })
            {
                b.FlatAppearance.BorderSize = 0;
                b.BackColor = accent;
                b.ForeColor = Color.White;
                b.FlatAppearance.MouseOverBackColor = accentDark;
                b.FlatAppearance.MouseDownBackColor = accentDark;
            }

            progressBar1.ForeColor = accent;

            foreach (Panel p in new Panel[] { pnlLogs, pnlCols, pnlOpts, pnlPreview })
            {
                p.BackColor = Color.White;
                p.Paint += CardPaint;
            }

            lblStatus.Text = "就绪";
            lblStatus.ForeColor = Color.FromArgb(122, 140, 163);
        }

        private void CardPaint(object sender, PaintEventArgs e)
        {
            Panel p = (Panel)sender;
            using (Pen pen = new Pen(Color.FromArgb(213, 222, 234)))
            {
                e.Graphics.DrawRectangle(pen, 0, 0, p.ClientSize.Width - 1, p.ClientSize.Height - 1);
            }
            using (SolidBrush brush = new SolidBrush(Color.FromArgb(31, 95, 168)))
            {
                e.Graphics.FillRectangle(brush, 1, 1, p.ClientSize.Width - 2, 3);
            }
        }

        private static IEnumerable<Control> GetAllControls(Control root)
        {
            foreach (Control c in root.Controls)
            {
                yield return c;
                foreach (Control sub in GetAllControls(c)) yield return sub;
            }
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

        /// <summary>把异常写进程序目录的 LogChart_error.log，方便远程排查</summary>
        private static void WriteErrorLog(Exception ex)
        {
            try
            {
                string path = Path.Combine(Application.StartupPath, "LogChart_error.log");
                using (StreamWriter w = new StreamWriter(path, true, System.Text.Encoding.UTF8))
                {
                    w.WriteLine("==== " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " ====");
                    w.WriteLine(ex.ToString());
                    w.WriteLine();
                }
            }
            catch { }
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
                    WriteErrorLog(ex);
                    UiLog("出错：" + ex.Message + "（详见 LogChart_error.log）");
                    MessageBoxShow("出错：" + ex.Message + "\r\n\r\n详细信息已写入 LogChart_error.log");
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
            if (!busy) progressBar1.Value = 0;
            lblStatus.Text = busy ? "正在处理，请稍候..." : "就绪";
            lblStatus.ForeColor = busy ? Color.FromArgb(31, 95, 168) : Color.FromArgb(122, 140, 163);
        }

        private void ProgressUpdate(int done, int total)
        {
            if (InvokeRequired)
            {
                try { BeginInvoke(new Action<int, int>(ProgressUpdate), done, total); }
                catch { }
                return;
            }
            progressBar1.Style = ProgressBarStyle.Continuous;
            progressBar1.Maximum = Math.Max(1, total);
            progressBar1.Value = Math.Min(done, total);
        }

        // ---------------- 扫描 ----------------

        /// <summary>把文件名里的时间戳换成当前时间；没有就追加，再保证不重名。</summary>
        private static string MakeUniquePath(string path)
        {
            string dir = Path.GetDirectoryName(path);
            string name = Path.GetFileNameWithoutExtension(path);
            string ext = Path.GetExtension(path);
            string stamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            name = System.Text.RegularExpressions.Regex.Replace(name, @"_\d{8}_\d{6}", "_" + stamp);
            if (!name.Contains("_" + stamp)) name = name + "_" + stamp;
            string full = Path.Combine(dir, name + ext);
            int index = 2;
            while (File.Exists(full))
            {
                full = Path.Combine(dir, name + "_" + index + ext);
                index++;
            }
            return full;
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog dlg = new FolderBrowserDialog())
            {
                dlg.Description = "选择 Log 文件夹";
                if (Directory.Exists(txtFolder.Text)) dlg.SelectedPath = txtFolder.Text;
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    txtFolder.Text = dlg.SelectedPath;
                    ScanFolder();
                }
            }
        }

        private void btnScan_Click(object sender, EventArgs e)
        {
            ScanFolder();
        }

        private void ScanFolder()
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

            bool recursive = chkRecursive.Checked;

            RunAsync(delegate
            {
                SearchOption option = recursive ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly;
                string[] files = Directory.GetFiles(dir, "*.txt", option);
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

                // 按文件名自然排序：0 (2)、0 (3) … 0 (9)、0 (10)、0 (11)，避免 0 (10) 排到 0 (2) 前面
                list.Sort(delegate(LogFileData x, LogFileData y)
                {
                    return NaturalCompare(x.FileName, y.FileName);
                });

                Invoke(new Action(delegate { FillFileList(list); }));
            },
            delegate
            {
                SetBusy(false);
                UiLog("扫描完成，共 " + _files.Count + " 个 Log。");
                SaveSettings();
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

            // 恢复上次勾选的 Log
            if (_rememberedFiles != null && _rememberedFiles.Count > 0)
            {
                foreach (ListViewItem it in lvLogs.Items)
                {
                    it.Checked = _rememberedFiles.Contains(it.Text);
                }
                _rememberedFiles = null;
            }
            lvLogs.EndUpdate();

            // 恢复上次勾选的列，否则默认前两列
            List<string> all = AllColumnNames();
            if (_rememberedColumns != null && _rememberedColumns.Count > 0)
            {
                foreach (string c in _rememberedColumns)
                {
                    if (all.Exists(x => string.Equals(x, c, StringComparison.OrdinalIgnoreCase)))
                        _checkedColumns.Add(c);
                }
                _rememberedColumns = null;
            }
            if (_checkedColumns.Count == 0)
            {
                // 默认勾选常用两列：FlowControl3 Read + Chem1inletPress Read
                string[] prefer = { "FlowControl3 Read/ml/min", "Chem1inletPress Read/kpa" };
                foreach (string p in prefer)
                {
                    foreach (string c in all)
                    {
                        if (string.Equals(c, p, StringComparison.OrdinalIgnoreCase) && !_checkedColumns.Contains(c))
                        {
                            _checkedColumns.Add(c);
                            break;
                        }
                    }
                }
                // 找不到就退回前两列（跳过 StepID）
                foreach (string c in all)
                {
                    if (_checkedColumns.Count >= 2) break;
                    if (string.Equals(c, "StepID", StringComparison.OrdinalIgnoreCase)) continue;   // 步骤号不适合当曲线
                    if (_checkedColumns.Contains(c)) continue;
                    _checkedColumns.Add(c);
                }
            }

            RebuildColumnList();
            UpdateLogInfo();
            InvalidatePreview();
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
            bool restore = true;
            try
            {
                restore = true;
                clbCols.BeginUpdate();
                clbCols.Items.Clear();
                string filter = txtColFilter.Text.Trim();
                foreach (string n in AllColumnNames())
                {
                    if (filter.Length > 0 && n.IndexOf(filter, StringComparison.OrdinalIgnoreCase) < 0) continue;
                    int i = clbCols.Items.Add(n);
                    clbCols.SetItemChecked(i, _checkedColumns.Contains(n));
                }
            }
            finally
            {
                if (restore) clbCols.EndUpdate();
            }
        }

        private void txtColFilter_TextChanged(object sender, EventArgs e)
        {
            RebuildColumnList();
        }

        private void clbCols_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            if (clbCols.Items.Count <= e.Index) return;
            string name = clbCols.Items[e.Index].ToString();
            if (e.NewValue == CheckState.Checked) _checkedColumns.Add(name);
            else _checkedColumns.Remove(name);
            InvalidatePreview();
        }

        private void btnColAll_Click(object sender, EventArgs e)
        {
            foreach (object o in clbCols.Items) _checkedColumns.Add(o.ToString());
            RebuildColumnList();
            InvalidatePreview();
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
            InvalidatePreview();
        }

        private void btnColRead_Click(object sender, EventArgs e)
        {
            _checkedColumns.Clear();
            foreach (string n in AllColumnNames())
            {
                if (n.IndexOf(" Read", StringComparison.OrdinalIgnoreCase) >= 0) _checkedColumns.Add(n);
            }
            RebuildColumnList();
            InvalidatePreview();
        }

        private void btnColSet_Click(object sender, EventArgs e)
        {
            _checkedColumns.Clear();
            foreach (string n in AllColumnNames())
            {
                if (n.IndexOf(" Set", StringComparison.OrdinalIgnoreCase) >= 0) _checkedColumns.Add(n);
            }
            RebuildColumnList();
            InvalidatePreview();
        }

        // ---------------- Log 列表 ----------------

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
            InvalidatePreview();
        }

        private void UpdateLogInfo()
        {
            lblLogInfo.Text = "共 " + _files.Count + " 个 Log，已勾选 " + lvLogs.CheckedItems.Count + " 个";
        }

        private List<LogFileData> CheckedFileList()
        {
            List<LogFileData> list = new List<LogFileData>();
            foreach (ListViewItem it in lvLogs.CheckedItems)
            {
                LogFileData d = it.Tag as LogFileData;
                if (d != null) list.Add(d);
            }
            return list;
        }

        private List<string> CheckedColumnList()
        {
            List<string> cols = new List<string>();
            foreach (string n in AllColumnNames())
            {
                if (_checkedColumns.Contains(n)) cols.Add(n);
            }
            return cols;
        }

        // ---------------- 过滤条件 ----------------

        /// <summary>解析 "1,2" 或 "1-3" 这样的 StepID 条件</summary>
        private static HashSet<int> ParseStepFilter(string text)
        {
            HashSet<int> set = new HashSet<int>();
            if (string.IsNullOrEmpty(text)) return set;

            string[] parts = text.Split(new char[] { ',', '，', ' ', ';', '、' }, StringSplitOptions.RemoveEmptyEntries);
            for (int pi = 0; pi < parts.Length; pi++)
            {
                string p = parts[pi];
                // "1 - 3" 会被空格拆成 1 / - / 3，这里合并成范围
                if (p == "-" && pi > 0 && pi < parts.Length - 1)
                {
                    int a0, b0;
                    if (int.TryParse(parts[pi - 1], out a0) && int.TryParse(parts[pi + 1], out b0))
                    {
                        if (a0 > b0) { int t0 = a0; a0 = b0; b0 = t0; }
                        for (int i = a0; i <= b0 && i - a0 < 1000; i++) set.Add(i);
                        pi++;
                        continue;
                    }
                }
                int dash = p.IndexOf('-');
                if (dash > 0)
                {
                    int a, b;
                    if (int.TryParse(p.Substring(0, dash), out a) && int.TryParse(p.Substring(dash + 1), out b))
                    {
                        if (a > b) { int t = a; a = b; b = t; }
                        for (int i = a; i <= b && i - a < 1000; i++) set.Add(i);
                    }
                }
                else
                {
                    int v;
                    if (int.TryParse(p, out v)) set.Add(v);
                }
            }
            return set;
        }

        // 自然排序：0、0 (2)、0 (3) … 0 (9)、0 (10)、0 (11)，数字段按大小比较
        private static int NaturalCompare(string a, string b)
        {
            if (a == null) a = "";
            if (b == null) b = "";
            int i = 0, j = 0;
            while (i < a.Length && j < b.Length)
            {
                if (char.IsDigit(a[i]) && char.IsDigit(b[j]))
                {
                    int si = i, sj = j;
                    while (i < a.Length && char.IsDigit(a[i])) i++;
                    while (j < b.Length && char.IsDigit(b[j])) j++;
                    string na = a.Substring(si, i - si).TrimStart('0');
                    string nb = b.Substring(sj, j - sj).TrimStart('0');
                    if (na.Length != nb.Length) return na.Length - nb.Length;
                    int c = string.CompareOrdinal(na, nb);
                    if (c != 0) return c;
                }
                else
                {
                    char ca = char.ToLowerInvariant(a[i]);
                    char cb = char.ToLowerInvariant(b[j]);
                    if (ca != cb) return ca.CompareTo(cb);
                    i++;
                    j++;
                }
            }
            if (i >= a.Length && j >= b.Length) return 0;
            return i >= a.Length ? -1 : 1;   // 短名在前，例如 0.txt 排在 0 (2).txt 前面
        }

        private void FilterChanged(object sender, EventArgs e)
        {
            InvalidatePreview();
        }

        // ---------------- 预览 ----------------

        private List<PreviewBlock> _previewBlocks = new List<PreviewBlock>();
        private Point _previewMouse = new Point(-1, -1);

        private class PreviewBlock
        {
            public Rectangle Plot;
            public double MinT, MaxT, MinV, MaxV;
            public List<PointF[]> Series = new List<PointF[]>();
            public List<string> Names = new List<string>();
            public List<Color> Colors = new List<Color>();
        }

        private void PreviewChart_MouseMove(object sender, MouseEventArgs e)
        {
            _previewMouse = e.Location;
            pnlPreviewChart.Invalidate();
        }

        private void PreviewChart_MouseLeave(object sender, EventArgs e)
        {
            _previewMouse = new Point(-1, -1);
            pnlPreviewChart.Invalidate();
        }

        private void InvalidatePreview()
        {
            try { pnlPreviewChart.Invalidate(); }
            catch { }
        }

        private void PreviewChart_Resize(object sender, EventArgs e)
        {
            pnlPreviewChart.Invalidate();
        }

        private void btnRefreshPreview_Click(object sender, EventArgs e)
        {
            InvalidatePreview();
        }

        private void PreviewChart_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);

            Rectangle rect = pnlPreviewChart.ClientRectangle;
            using (Pen border = new Pen(Color.FromArgb(213, 222, 234)))
            {
                g.DrawRectangle(border, 0, 0, rect.Width - 1, rect.Height - 1);
            }

            try { DrawPreview(g, rect); }
            catch (Exception ex) { UiLog("预览绘制异常：" + ex.Message); }
        }

        private void DrawPreview(Graphics g, Rectangle rect)
        {
            using (Font small = new Font("微软雅黑", 7.5F))
            {
                _previewBlocks.Clear();
                List<LogFileData> files = CheckedFileList();
                List<string> cols = CheckedColumnList();
                if (files.Count == 0) { DrawHint(g, rect, small, "先扫描并勾选 Log 文件"); return; }
                if (cols.Count == 0) { DrawHint(g, rect, small, "勾选至少一列作为纵坐标"); return; }

                double head = (double)numHead.Value;
                double tail = (double)numTail.Value;
                HashSet<int> steps = ParseStepFilter(txtSteps.Text);

                // 每个 Log 过滤后的行索引
                List<List<int>> idxList = new List<List<int>>();
                foreach (LogFileData f in files)
                {
                    List<int> idx = new List<int>();
                    double total = f.RawDuration;
                    for (int i = 0; i < f.RawOffsets.Count; i++)
                    {
                        double t = f.RawOffsets[i];
                        if (t < head || t > total - tail) continue;
                        if (steps.Count > 0 && !steps.Contains(f.RawSteps[i])) continue;
                        idx.Add(i);
                    }
                    idxList.Add(idx);
                }

                int colCount = Math.Min(3, cols.Count);

                // 曲线为全部时间；统计窗口受剔除头/尾影响
                double rangeMin = double.MaxValue, rangeMax = double.MinValue;
                double statMin = double.MinValue, statMax = double.MaxValue;
                for (int k = 0; k < files.Count; k++)
                {
                    List<int> idx = idxList[k];
                    if (idx.Count == 0) continue;
                    double t0 = files[k].RawOffsets[idx[0]];
                    double t1 = files[k].RawOffsets[idx[idx.Count - 1]];
                    if (t0 < rangeMin) rangeMin = t0;
                    if (t1 > rangeMax) rangeMax = t1;
                    if (t0 + head > statMin) statMin = t0 + head;
                    if (t1 - tail < statMax) statMax = t1 - tail;
                }
                float rangeW = 0;
                using (SolidBrush rb = new SolidBrush(Color.FromArgb(120, 135, 155)))
                {
                    if (rangeMin <= rangeMax)
                    {
                        string rangeText = "全部 " + rangeMin.ToString("0.0") + "~" + rangeMax.ToString("0.0") +
                                           "s（统计窗口 " + statMin.ToString("0.0") + "~" + statMax.ToString("0.0") +
                                           "s，剔除前 " + head.ToString("0.#") + " / 后 " + tail.ToString("0.#") + " 秒）";
                        rangeW = g.MeasureString(rangeText, small).Width;
                        g.DrawString(rangeText, small, rb, rect.Width - rangeW - 8, 9);
                    }
                }

                // 顶部图例：颜色对应 Log
                float lx = 8;
                using (SolidBrush tb = new SolidBrush(Color.FromArgb(70, 85, 105)))
                {
                    int maxLegend = Math.Min(files.Count, 8);
                    for (int k = 0; k < maxLegend; k++)
                    {
                        string name = files[k].FileName;
                        using (SolidBrush cb = new SolidBrush(PreviewColors[k % PreviewColors.Length]))
                        {
                            g.FillRectangle(cb, lx, 9, 12, 3);
                        }
                        g.DrawString(name, small, tb, lx + 15, 2);
                        lx += g.MeasureString(name, small).Width + 26;
                        if (lx > rect.Width - 70 - rangeW) break;
                    }
                }

                int left = 44, right = 8, top = 32, bottom = 18;
                int blockGap = 10;
                int blockH = (rect.Height - top - bottom - blockGap * (colCount - 1)) / colCount;
                if (blockH < 30) blockH = 30;
                int plotW = Math.Max(20, rect.Width - left - right);

                for (int c = 0; c < colCount; c++)
                {
                    Rectangle plot = new Rectangle(left, top + c * (blockH + blockGap), plotW, blockH);

                    List<PointF[]> series = new List<PointF[]>();
                    List<int> owners = new List<int>();
                    double minT = double.MaxValue, maxT = double.MinValue;
                    double minV = double.MaxValue, maxV = double.MinValue;

                    for (int k = 0; k < files.Count; k++)
                    {
                        int ci = files[k].IndexOfColumn(cols[c]);
                        if (ci < 0) continue;
                        List<PointF> pts = new List<PointF>();
                        List<int> idx = idxList[k];
                        for (int m = 0; m < idx.Count; m++)
                        {
                            int i = idx[m];
                            double[] v = files[k].RawValues[i];
                            if (ci >= v.Length) continue;
                            double y = v[ci];
                            if (double.IsNaN(y)) continue;
                            double t = files[k].RawOffsets[i];
                            pts.Add(new PointF((float)t, (float)y));
                            if (t < minT) minT = t;
                            if (t > maxT) maxT = t;
                            if (y < minV) minV = y;
                            if (y > maxV) maxV = y;
                        }
                        if (pts.Count > 1)
                        {
                            series.Add(pts.ToArray());
                            owners.Add(k);
                        }
                    }

                    using (SolidBrush tb = new SolidBrush(Color.FromArgb(31, 58, 95)))
                    {
                        g.DrawString(cols[c], small, tb, plot.Left, plot.Top - 14);
                    }

                    if (series.Count == 0) continue;
                    if (maxT <= minT) maxT = minT + 1;
                    if (maxV <= minV) { maxV = minV + 1; minV = minV - 1; }

                    PreviewBlock block = new PreviewBlock();
                    block.Plot = plot;
                    block.MinT = minT; block.MaxT = maxT; block.MinV = minV; block.MaxV = maxV;
                    block.Series = series;
                    for (int k = 0; k < owners.Count; k++)
                    {
                        block.Names.Add(files[owners[k]].FileName);
                        block.Colors.Add(PreviewColors[owners[k] % PreviewColors.Length]);
                    }
                    _previewBlocks.Add(block);

                    using (Pen grid = new Pen(Color.FromArgb(235, 240, 246)))
                    using (Pen axis = new Pen(Color.FromArgb(170, 185, 205)))
                    using (SolidBrush label = new SolidBrush(Color.FromArgb(110, 125, 145)))
                    {
                        g.DrawLine(grid, plot.Left, plot.Top + plot.Height / 2f, plot.Right, plot.Top + plot.Height / 2f);
                        g.DrawString(maxV.ToString("0.##"), small, label, 3, plot.Top - 6);
                        g.DrawString(minV.ToString("0.##"), small, label, 3, plot.Bottom - 10);
                        g.DrawString(minT.ToString("0.#"), small, label, plot.Left, plot.Bottom + 3);
                        string maxS = maxT.ToString("0.#");
                        SizeF sz = g.MeasureString(maxS, small);
                        g.DrawString(maxS, small, label, plot.Right - sz.Width, plot.Bottom + 3);
                        g.DrawLine(axis, plot.Left, plot.Top, plot.Left, plot.Bottom);
                        g.DrawLine(axis, plot.Left, plot.Bottom, plot.Right, plot.Bottom);
                    }

                    for (int k = 0; k < series.Count; k++)
                    {
                        PointF[] pts = series[k];
                        PointF[] mapped = new PointF[pts.Length];
                        for (int i = 0; i < pts.Length; i++)
                        {
                            float x = plot.Left + (float)((pts[i].X - minT) / (maxT - minT) * plot.Width);
                            float y = plot.Bottom - (float)((pts[i].Y - minV) / (maxV - minV) * plot.Height);
                            mapped[i] = new PointF(x, y);
                        }
                        using (Pen pen = new Pen(PreviewColors[owners[k] % PreviewColors.Length], 1.3f))
                        {
                            g.DrawLines(pen, mapped);
                        }
                    }
                }

                DrawCrosshair(g, small);
            }
        }

        /// <summary>鼠标十字线 + 各曲线最近点的数值</summary>
        private void DrawCrosshair(Graphics g, Font small)
        {
            if (_previewMouse.X < 0 || _previewMouse.Y < 0) return;

            foreach (PreviewBlock b in _previewBlocks)
            {
                Rectangle p = b.Plot;
                if (_previewMouse.X < p.Left || _previewMouse.X > p.Right) continue;
                if (_previewMouse.Y < p.Top || _previewMouse.Y > p.Bottom) continue;

                double t = b.MinT + (double)(_previewMouse.X - p.Left) / Math.Max(1, p.Width) * (b.MaxT - b.MinT);

                using (Pen cross = new Pen(Color.FromArgb(130, 140, 160)))
                {
                    cross.DashStyle = DashStyle.Dash;
                    cross.DashPattern = new float[] { 4f, 3f };
                    g.DrawLine(cross, _previewMouse.X, p.Top, _previewMouse.X, p.Bottom);
                }

                System.Text.StringBuilder sb = new System.Text.StringBuilder();
                sb.Append("t=" + t.ToString("0.00") + "s");
                for (int k = 0; k < b.Series.Count && k < 6; k++)
                {
                    PointF[] pts = b.Series[k];
                    int lo = 0, hi = pts.Length - 1;
                    while (lo < hi)
                    {
                        int mid = (lo + hi) / 2;
                        if (pts[mid].X < t) lo = mid + 1; else hi = mid;
                    }
                    int i0 = lo;
                    if (i0 > 0 && Math.Abs(pts[i0 - 1].X - t) < Math.Abs(pts[i0].X - t)) i0--;
                    float vx = p.Left + (float)((pts[i0].X - b.MinT) / Math.Max(1e-9, b.MaxT - b.MinT) * p.Width);
                    float vy = p.Bottom - (float)((pts[i0].Y - b.MinV) / Math.Max(1e-9, b.MaxV - b.MinV) * p.Height);
                    using (SolidBrush db = new SolidBrush(b.Colors[k]))
                    {
                        g.FillEllipse(db, vx - 3, vy - 3, 6, 6);
                    }
                    sb.Append("   " + b.Names[k] + "=" + pts[i0].Y.ToString("0.##"));
                }

                SizeF sz = g.MeasureString(sb.ToString(), small);
                RectangleF box = new RectangleF(p.Left + 4, p.Top + 3, sz.Width + 8, sz.Height + 2);
                using (SolidBrush bg = new SolidBrush(Color.FromArgb(235, 255, 255, 255)))
                using (Pen bp = new Pen(Color.FromArgb(206, 216, 231)))
                using (SolidBrush tb = new SolidBrush(Color.FromArgb(35, 52, 78)))
                {
                    g.FillRectangle(bg, box);
                    g.DrawRectangle(bp, box.X, box.Y, box.Width, box.Height);
                    g.DrawString(sb.ToString(), small, tb, box.Left + 4, box.Top + 1);
                }
                break;
            }
        }

        private void DrawHint(Graphics g, Rectangle rect, Font font, string text)
        {
            using (SolidBrush b = new SolidBrush(Color.FromArgb(150, 162, 178)))
            using (StringFormat sf = new StringFormat())
            {
                sf.Alignment = StringAlignment.Center;
                sf.LineAlignment = StringAlignment.Center;
                g.DrawString(text, font, b, new RectangleF(0, 0, rect.Width, rect.Height), sf);
            }
        }

        // ---------------- 输出路径 ----------------

        private void btnOutBrowse_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog dlg = new SaveFileDialog())
            {
                dlg.Filter = "Excel 文件|*.xlsx";
                dlg.FileName = Path.GetFileName(txtOut.Text);
                string dir = Path.GetDirectoryName(txtOut.Text);
                if (Directory.Exists(dir)) dlg.InitialDirectory = dir;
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

            List<LogFileData> sel = CheckedFileList();
            if (sel.Count == 0)
            {
                MessageBox.Show(this, "请先勾选至少一个 Log 文件。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            List<string> cols = CheckedColumnList();
            if (cols.Count == 0)
            {
                MessageBox.Show(this, "请先勾选至少一列作为纵坐标（Y 轴）。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string outPath = txtOut.Text.Trim();
            if (outPath.Length == 0)
            {
                // 没填路径就让用户选一个，不报错
                using (SaveFileDialog dlg = new SaveFileDialog())
                {
                    dlg.Title = "选择输出 Excel 文件";
                    dlg.Filter = "Excel 文件|*.xlsx";
                    dlg.FileName = "Log汇总分析_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".xlsx";
                    string dir = txtFolder.Text.Trim();
                    if (Directory.Exists(dir)) dlg.InitialDirectory = dir;
                    if (dlg.ShowDialog(this) != DialogResult.OK) return;
                    outPath = dlg.FileName;
                    txtOut.Text = outPath;
                }
            }
            if (!outPath.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase)) outPath += ".xlsx";
            // 文件名自动带时间戳，避免同名覆盖；同一秒重复生成会追加序号
            outPath = MakeUniquePath(outPath);
            txtOut.Text = outPath;

            ExportOptions opt = new ExportOptions();
            opt.Files = sel;
            opt.Columns = cols;
            opt.TrimHead = (double)numHead.Value;
            opt.TrimTail = (double)numTail.Value;
            opt.StepFilter = ParseStepFilter(txtSteps.Text);
            opt.Resample = chkResample.Checked;
            opt.ResampleInterval = (double)numInterval.Value;
            opt.OutputPath = outPath;
            opt.Log = UiLog;
            opt.Progress = ProgressUpdate;

            SetBusy(true);
            UiLog("开始生成：" + sel.Count + " 个 Log，选中 " + cols.Count + " 列，曲线含全部时间，统计剔除前 " +
                  opt.TrimHead + " 秒、后 " + opt.TrimTail + " 秒" +
                  (opt.StepFilter.Count > 0 ? "，StepID 过滤 " + opt.StepFilter.Count + " 个" : "") +
                  (opt.Resample ? "，重采样 " + opt.ResampleInterval + " 秒" : "") + "。");

            RunAsync(delegate
            {
                ExcelExporter ex = new ExcelExporter();
                try
                {
                    ex.Export(opt);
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
                SaveSettings();
                MessageBox.Show(this, "Excel 已生成：\r\n" + outPath, "完成", MessageBoxButtons.OK, MessageBoxIcon.Information);
            });
        }

        // ---------------- 拖拽 ----------------

        private void Form1_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop)) e.Effect = DragDropEffects.Copy;
            else e.Effect = DragDropEffects.None;
        }

        private void Form1_DragDrop(object sender, DragEventArgs e)
        {
            string[] items = e.Data.GetData(DataFormats.FileDrop) as string[];
            if (items == null || items.Length == 0) return;

            string path = items[0];
            if (Directory.Exists(path))
            {
                txtFolder.Text = path;
                ScanFolder();
            }
            else if (File.Exists(path))
            {
                txtFolder.Text = Path.GetDirectoryName(path);
                ScanFolder();
            }
        }

        // ---------------- 设置记忆 ----------------

        private void LoadSettings()
        {
            try
            {
                string file = SettingsFile;
                if (!File.Exists(file)) return;

                Dictionary<string, string> map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                foreach (string line in File.ReadAllLines(file, Encoding.UTF8))
                {
                    if (line.Length == 0) continue;
                    int i = line.IndexOf('=');
                    if (i <= 0) continue;
                    map[line.Substring(0, i).Trim()] = line.Substring(i + 1);
                }

                string v;
                decimal dv;

                if (map.TryGetValue("folder", out v) && Directory.Exists(v)) txtFolder.Text = v;
                if (map.TryGetValue("output", out v) && v.Trim().Length > 0) txtOut.Text = v;
                if (map.TryGetValue("trimhead", out v) && decimal.TryParse(v, NumberStyles.Float, CultureInfo.InvariantCulture, out dv) && dv >= 0 && dv <= numHead.Maximum) numHead.Value = dv;
                if (map.TryGetValue("trimtail", out v) && decimal.TryParse(v, NumberStyles.Float, CultureInfo.InvariantCulture, out dv) && dv >= 0 && dv <= numTail.Maximum) numTail.Value = dv;
                if (map.TryGetValue("steps", out v)) txtSteps.Text = v;
                if (map.TryGetValue("columns", out v)) _rememberedColumns = SplitList(v);
                if (map.TryGetValue("files", out v)) _rememberedFiles = SplitList(v);
                if (map.TryGetValue("resample", out v)) chkResample.Checked = v.Trim() == "1";
                if (map.TryGetValue("interval", out v) && decimal.TryParse(v, NumberStyles.Float, CultureInfo.InvariantCulture, out dv) && dv >= numInterval.Minimum && dv <= numInterval.Maximum) numInterval.Value = dv;
                if (map.TryGetValue("recursive", out v)) chkRecursive.Checked = v.Trim() == "1";
            }
            catch { }
        }

        private void SaveSettings()
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("folder=" + txtFolder.Text.Trim());
                sb.AppendLine("output=" + txtOut.Text.Trim());
                sb.AppendLine("trimhead=" + numHead.Value.ToString(CultureInfo.InvariantCulture));
                sb.AppendLine("trimtail=" + numTail.Value.ToString(CultureInfo.InvariantCulture));
                sb.AppendLine("steps=" + txtSteps.Text.Trim());
                sb.AppendLine("columns=" + string.Join("|", CheckedColumnList().ToArray()));
                List<string> names = new List<string>();
                foreach (ListViewItem it in lvLogs.CheckedItems) names.Add(it.Text);
                sb.AppendLine("files=" + string.Join("|", names.ToArray()));
                sb.AppendLine("resample=" + (chkResample.Checked ? "1" : "0"));
                sb.AppendLine("interval=" + numInterval.Value.ToString(CultureInfo.InvariantCulture));
                sb.AppendLine("recursive=" + (chkRecursive.Checked ? "1" : "0"));
                File.WriteAllText(SettingsFile, sb.ToString(), Encoding.UTF8);
            }
            catch { }
        }

        private static List<string> SplitList(string text)
        {
            List<string> list = new List<string>();
            if (string.IsNullOrEmpty(text)) return list;
            foreach (string s in text.Split(new char[] { '|' }, StringSplitOptions.RemoveEmptyEntries))
            {
                string t = s.Trim();
                if (t.Length > 0) list.Add(t);
            }
            return list;
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            SaveSettings();
        }
    }
}
