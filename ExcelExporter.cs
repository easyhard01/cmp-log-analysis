using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Reflection;

namespace LogChart
{
    /// <summary>调用本机 Excel 生成带曲线图的工作簿</summary>
    public class ExcelExporter : IDisposable
    {
        private dynamic _app;
        private dynamic _book;

        private static readonly int xlXYScatterLines = 74;
        private static readonly int xlCalculationManual = -4135;
        private static readonly int xlCalculationAutomatic = -4105;
        private static readonly int xlLegendPositionBottom = -4107;
        private static readonly int xlMarkerStyleNone = -4142;

        private static readonly Color[] SeriesColors = new Color[]
        {
            Color.FromArgb(0x1F,0x77,0xB4), Color.FromArgb(0xFF,0x7F,0x0E),
            Color.FromArgb(0x2C,0xA0,0x2C), Color.FromArgb(0xD6,0x27,0x28),
            Color.FromArgb(0x94,0x67,0xBD), Color.FromArgb(0x8C,0x56,0x4B),
            Color.FromArgb(0xE3,0x77,0xC2), Color.FromArgb(0x7F,0x7F,0x7F),
            Color.FromArgb(0xBC,0xBD,0x22), Color.FromArgb(0x17,0xBE,0xCF)
        };

        private class SheetInfo
        {
            public LogFileData Data;
            public string SheetName = "";
            public int DataRows;
            public Dictionary<string, int> ColumnIndex = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        }

        /// <summary>生成整本 Excel，返回实际生成的 Sheet 数</summary>
        public int Export(List<LogFileData> files, List<string> selectedColumns,
                          double trimHead, double trimTail, string outputPath, Action<string> log)
        {
            if (files == null || files.Count == 0) throw new InvalidOperationException("没有可导出的 Log 文件。");
            if (log == null) log = delegate { };
            if (selectedColumns == null) selectedColumns = new List<string>();

            string dir = Path.GetDirectoryName(outputPath);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir);

            OpenExcel();
            try
            {
                dynamic sheets = _book.Worksheets;
                HashSet<string> usedNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                List<SheetInfo> infos = new List<SheetInfo>();
                int created = 0;

                // 逐个 Log 写明细 Sheet
                foreach (LogFileData f in files)
                {
                    f.ApplyTrim(trimHead, trimTail);
                    if (f.Times.Count == 0)
                    {
                        log("  " + f.FileName + " 剔除后没有数据，跳过。");
                        continue;
                    }

                    string sheetName = MakeSheetName(f.FileName, usedNames);
                    dynamic ws;
                    if (created == 0) ws = sheets[1];
                    else ws = sheets.Add(Missing.Value, sheets[sheets.Count], 1, Missing.Value);

                    ws.Name = sheetName;
                    created++;

                    SheetInfo info = WriteDetailSheet(ws, f, selectedColumns, sheetName);
                    infos.Add(info);
                    log("  " + sheetName + "：" + f.Times.Count + " 行");
                }

                if (infos.Count == 0) throw new InvalidOperationException("所有 Log 剔除后都没有数据，请检查时间范围设置。");

                // 汇总 Sheet
                usedNames.Add("汇总");
                usedNames.Add("统计");
                dynamic sumWs = sheets.Add(Missing.Value, sheets[sheets.Count], 1, Missing.Value);
                sumWs.Name = "汇总";
                log("  正在写汇总 Sheet ...");
                WriteSummarySheet(sumWs, infos, selectedColumns, trimHead, trimTail);

                // 统计 Sheet
                dynamic statWs = sheets.Add(Missing.Value, sheets[sheets.Count], 1, Missing.Value);
                statWs.Name = "统计";
                log("  正在写统计 Sheet（AVERAGE / STDEV.S） ...");
                WriteStatsSheet(statWs, infos, selectedColumns);

                // 汇总排到第一个位置
                sumWs.Move(sheets[1], Missing.Value);

                _app.Calculation = xlCalculationAutomatic;
                try { _app.Calculate(); } catch { }

                if (File.Exists(outputPath)) File.Delete(outputPath);
                _book.SaveAs(outputPath, 51);   // 51 = xlsx
                return infos.Count;
            }
            finally
            {
                CloseExcel();
            }
        }

        // ---------------- 明细 Sheet ----------------

        private SheetInfo WriteDetailSheet(dynamic ws, LogFileData f, List<string> chartCols, string sheetName)
        {
            int nCol = f.Columns.Count;
            int nRow = f.Times.Count;

            object[,] arr = new object[nRow + 1, nCol + 1];
            arr[0, 0] = "时间(s)";
            for (int j = 0; j < nCol; j++) arr[0, j + 1] = f.Columns[j];
            for (int i = 0; i < nRow; i++)
            {
                arr[i + 1, 0] = f.Times[i];
                double[] vals = f.Values[i];
                for (int j = 0; j < nCol; j++)
                {
                    double v = j < vals.Length ? vals[j] : double.NaN;
                    arr[i + 1, j + 1] = double.IsNaN(v) ? null : (object)v;
                }
            }

            dynamic rng = ws.Range[ws.Cells[1, 1], ws.Cells[nRow + 1, nCol + 1]];
            rng.Value2 = arr;

            // 表头样式
            dynamic hdr = ws.Range[ws.Cells[1, 1], ws.Cells[1, nCol + 1]];
            hdr.Font.Bold = true;
            hdr.Interior.Color = ColorTranslator.ToOle(Color.FromArgb(217, 225, 242));
            hdr.HorizontalAlignment = -4108;   // 居中
            hdr.WrapText = true;
            hdr.VerticalAlignment = -4108;

            // 时间列格式
            dynamic timeCol = ws.Range[ws.Cells[2, 1], ws.Cells[nRow + 1, 1]];
            timeCol.NumberFormat = "0.000";

            ws.Columns.AutoFit();
            ws.Columns[1].ColumnWidth = 10;
            for (int c = 2; c <= nCol + 1; c++)
            {
                if ((double)ws.Columns[c].ColumnWidth > 18) ws.Columns[c].ColumnWidth = 18;
            }

            SheetInfo info = new SheetInfo();
            info.Data = f;
            info.SheetName = sheetName;
            info.DataRows = nRow;
            for (int j = 0; j < nCol; j++) info.ColumnIndex[f.Columns[j]] = j + 2;   // Excel 列号，B=2

            // 曲线图（画在数据右侧，避免压住数据）
            List<string> drawCols = new List<string>();
            foreach (string c in chartCols)
            {
                if (info.ColumnIndex.ContainsKey(c)) drawCols.Add(c);
            }
            if (drawCols.Count == 0 && nCol > 0) drawCols.Add(f.Columns[0]);

            if (drawCols.Count > 0)
            {
                double left = (double)ws.Cells[1, nCol + 2].Left + 10;
                dynamic ch = AddChart(ws, sheetName + " 曲线", left, 8, 660, 400);
                int colorIdx = 0;
                foreach (string col in drawCols)
                {
                    AddSeries(ch, ws, 1, info.ColumnIndex[col], 2, nRow + 1,
                              col, SeriesColors[colorIdx % SeriesColors.Length]);
                    colorIdx++;
                }
                SetAxisTitles(ch, "时间(s)", UnitOf(drawCols[0]));
            }

            return info;
        }

        // ---------------- 汇总 Sheet ----------------

        private void WriteSummarySheet(dynamic ws, List<SheetInfo> infos, List<string> cols,
                                       double trimHead, double trimTail)
        {
            int maxCol = Math.Max(2, cols.Count + 1);
            ws.Cells[1, 1].Value2 = string.Format("Log 数据汇总（已剔除前 {0} 秒、后 {1} 秒）", trimHead, trimTail);
            if (maxCol > 1) ws.Range[ws.Cells[1, 1], ws.Cells[1, maxCol]].Merge();
            ws.Cells[1, 1].Font.Bold = true;
            ws.Cells[1, 1].Font.Size = 12;

            int row = 3;
            List<int> segStartRows = new List<int>();
            List<int> segRowCounts = new List<int>();
            foreach (SheetInfo info in infos)
            {
                // 段标题
                string title = info.SheetName;
                if (!string.IsNullOrEmpty(info.Data.Tag)) title += "  (" + info.Data.Tag + ")";
                ws.Cells[row, 1].Value2 = title;
                if (maxCol > 1) ws.Range[ws.Cells[row, 1], ws.Cells[row, maxCol]].Merge();
                ws.Cells[row, 1].Font.Bold = true;
                ws.Cells[row, 1].Interior.Color = ColorTranslator.ToOle(Color.FromArgb(221, 235, 247));
                row++;

                // 表头
                ws.Cells[row, 1].Value2 = "时间(s)";
                for (int j = 0; j < cols.Count; j++) ws.Cells[row, j + 2].Value2 = cols[j];
                dynamic hdr = ws.Range[ws.Cells[row, 1], ws.Cells[row, Math.Max(2, cols.Count + 1)]];
                hdr.Font.Bold = true;
                hdr.Interior.Color = ColorTranslator.ToOle(Color.FromArgb(217, 225, 242));
                row++;

                int r0 = row;
                int rows = info.Data.Times.Count;
                int m = cols.Count;

                if (m > 0 && rows > 0)
                {
                    object[,] arr = new object[rows, m + 1];
                    int[] dataIdx = new int[m];
                    for (int j = 0; j < m; j++)
                    {
                        int excelCol;
                        dataIdx[j] = info.ColumnIndex.TryGetValue(cols[j], out excelCol) ? excelCol - 2 : -1;
                    }

                    for (int i = 0; i < rows; i++)
                    {
                        arr[i, 0] = info.Data.Times[i];
                        double[] v = info.Data.Values[i];
                        for (int j = 0; j < m; j++)
                        {
                            int k = dataIdx[j];
                            arr[i, j + 1] = (k < 0 || k >= v.Length) ? null
                                          : (double.IsNaN(v[k]) ? null : (object)v[k]);
                        }
                    }

                    ws.Range[ws.Cells[r0, 1], ws.Cells[r0 + rows - 1, m + 1]].Value2 = arr;
                    ws.Range[ws.Cells[r0, 1], ws.Cells[r0 + rows - 1, 1]].NumberFormat = "0.000";
                }

                segStartRows.Add(r0);
                segRowCounts.Add(rows);
                row = r0 + rows + 1;   // 空一行
            }

            ws.Columns.AutoFit();
            ws.Columns[1].ColumnWidth = 10;

            if (cols.Count == 0)
            {
                ws.Cells[row + 1, 1].Value2 = "提示：没有勾选任何列，请回到界面勾选后再生成。";
                ws.Cells[row + 1, 1].Font.Color = ColorTranslator.ToOle(Color.Red);
                return;
            }

            // 汇总曲线图：所有 Log 的所有选中列都画在一张图上
            double left = (double)ws.Cells[1, Math.Max(3, cols.Count + 3)].Left + 20;
            dynamic ch = AddChart(ws, "汇总曲线", left, 8, 720, 420);

            int colorIdx = 0;
            for (int i = 0; i < infos.Count; i++)
            {
                SheetInfo info = infos[i];
                int segStart = segStartRows[i];
                int rows = segRowCounts[i];
                if (rows <= 0) continue;
                int segEnd = segStart + rows - 1;

                for (int j = 0; j < cols.Count; j++)
                {
                    if (!info.ColumnIndex.ContainsKey(cols[j])) continue;   // 该 Log 没这一列
                    string seriesName = string.IsNullOrEmpty(info.Data.Tag)
                        ? info.SheetName + " " + cols[j]
                        : info.Data.Tag + " " + cols[j];
                    AddSeries(ch, ws, 1, j + 2, segStart, segEnd, seriesName,
                              SeriesColors[colorIdx % SeriesColors.Length]);
                    colorIdx++;
                }
            }
            SetAxisTitles(ch, "时间(s)", "数值（单位见图例列名）");
        }

        // ---------------- 统计 Sheet ----------------

        private void WriteStatsSheet(dynamic ws, List<SheetInfo> infos, List<string> cols)
        {
            string[] heads = new string[] { "Log", "列名", "样本数", "AVERAGE", "STDEV.S" };
            for (int i = 0; i < heads.Length; i++) ws.Cells[1, i + 1].Value2 = heads[i];
            dynamic hdr = ws.Range[ws.Cells[1, 1], ws.Cells[1, heads.Length]];
            hdr.Font.Bold = true;
            hdr.Interior.Color = ColorTranslator.ToOle(Color.FromArgb(217, 225, 242));

            int row = 2;
            foreach (SheetInfo info in infos)
            {
                foreach (string col in cols)
                {
                    int excelCol;
                    if (!info.ColumnIndex.TryGetValue(col, out excelCol)) continue;

                    string letter = ColumnLetter(excelCol);
                    string sheetRef = "'" + info.SheetName.Replace("'", "''") + "'";
                    string rng = sheetRef + "!" + letter + "2:" + letter + (info.DataRows + 1);

                    ws.Cells[row, 1].Value2 = info.SheetName;
                    ws.Cells[row, 2].Value2 = col;
                    ws.Cells[row, 3].Value2 = info.DataRows;
                    ws.Cells[row, 4].Formula = "=IFERROR(AVERAGE(" + rng + "),\"\")";
                    ws.Cells[row, 5].Formula = "=IFERROR(STDEV.S(" + rng + "),\"\")";
                    row++;
                }
            }

            if (row > 2)
            {
                ws.Range[ws.Cells[2, 4], ws.Cells[row - 1, 5]].NumberFormat = "0.0000";
            }
            else
            {
                ws.Cells[2, 1].Value2 = "没有勾选任何列，无法统计。";
                ws.Cells[2, 1].Font.Color = ColorTranslator.ToOle(Color.Red);
            }
            ws.Columns.AutoFit();
            ws.Columns[2].ColumnWidth = 36;
        }

        // ---------------- 图表与工具 ----------------

        private dynamic AddChart(dynamic ws, string title, double left, double top, double width, double height)
        {
            dynamic shp = ws.Shapes.AddChart2(-1, xlXYScatterLines, (float)left, (float)top, (float)width, (float)height);
            dynamic ch = shp.Chart;

            // Excel 可能按活动单元格自动带入数据系列，先清空
            try
            {
                dynamic defSeries = ch.SeriesCollection();
                while ((int)defSeries.Count > 0) defSeries.Item(1).Delete();
            }
            catch { }

            ch.HasTitle = true;
            ch.ChartTitle.Text = title;
            ch.ChartTitle.Font.Size = 11;
            ch.HasLegend = true;
            ch.Legend.Position = xlLegendPositionBottom;
            ch.Legend.Font.Size = 8;
            ch.ChartArea.Font.Size = 9;
            return ch;
        }

        private void AddSeries(dynamic ch, dynamic ws, int xCol, int yCol, int r0, int r1, string name, Color color)
        {
            dynamic sc = ch.SeriesCollection();
            dynamic s = sc.NewSeries();
            s.XValues = ws.Range[ws.Cells[r0, xCol], ws.Cells[r1, xCol]];
            s.Values = ws.Range[ws.Cells[r0, yCol], ws.Cells[r1, yCol]];
            s.Name = name;
            try { s.MarkerStyle = xlMarkerStyleNone; } catch { }
            try
            {
                s.Format.Line.ForeColor.RGB = ColorTranslator.ToOle(color);
                s.Format.Line.Weight = 1.25;
            }
            catch { }
        }

        private void SetAxisTitles(dynamic ch, string xTitle, string yTitle)
        {
            try
            {
                dynamic ax = ch.Axes(1);
                ax.HasTitle = true;
                ax.AxisTitle.Text = xTitle;
                ax.AxisTitle.Font.Size = 10;
                ax.TickLabels.Font.Size = 9;
                ax.HasMajorGridlines = true;
            }
            catch { }
            try
            {
                dynamic ay = ch.Axes(2);
                ay.HasTitle = true;
                ay.AxisTitle.Text = yTitle;
                ay.AxisTitle.Font.Size = 10;
                ay.TickLabels.Font.Size = 9;
                ay.HasMajorGridlines = true;
            }
            catch { }
        }

        /// <summary>从列名里取单位，如 FlowControl1 Read/ml/min -> ml/min</summary>
        private static string UnitOf(string columnName)
        {
            if (string.IsNullOrEmpty(columnName)) return "数值";
            string s = columnName.Trim();

            int sp = s.LastIndexOf(' ');                       // 去掉 Read/Set 前面的名字
            if (sp >= 0 && sp < s.Length - 1) s = s.Substring(sp + 1);

            int slash = s.IndexOf('/');                        // 去掉 Read/ 或 Set/
            if (slash >= 0 && slash < s.Length - 1) return s.Substring(slash + 1).Trim();
            return "数值";
        }

        private static string ColumnLetter(int index)
        {
            string s = "";
            while (index > 0)
            {
                int m = (index - 1) % 26;
                s = (char)('A' + m) + s;
                index = (index - 1) / 26;
            }
            return s;
        }

        private static string MakeSheetName(string raw, HashSet<string> used)
        {
            string name = raw == null ? "Sheet" : raw;
            char[] bad = new char[] { ':', '\\', '/', '?', '*', '[', ']' };
            foreach (char c in bad) name = name.Replace(c, '_');
            name = name.Trim().Trim('\'');
            if (name.Length == 0) name = "Sheet";
            if (name.Length > 31) name = name.Substring(0, 31);

            string baseName = name;
            int n = 1;
            while (used.Contains(name)
                   || string.Equals(name, "汇总", StringComparison.OrdinalIgnoreCase)
                   || string.Equals(name, "统计", StringComparison.OrdinalIgnoreCase))
            {
                string suffix = "(" + n + ")";
                int keep = Math.Min(baseName.Length, 31 - suffix.Length);
                name = baseName.Substring(0, keep) + suffix;
                n++;
            }
            used.Add(name);
            return name;
        }

        // ---------------- Excel 生命周期 ----------------

        private void OpenExcel()
        {
            Type t = Type.GetTypeFromProgID("Excel.Application");
            if (t == null)
                throw new InvalidOperationException("本机没有检测到 Excel（或未正确安装），无法生成带图表的 Excel。");

            _app = Activator.CreateInstance(t);
            _app.Visible = false;
            _app.DisplayAlerts = false;
            _app.ScreenUpdating = false;
            _book = _app.Workbooks.Add();
            _app.Calculation = xlCalculationManual;
        }

        private void CloseExcel()
        {
            try { if (_book != null) _book.Close(false); }
            catch { }
            try { if (_app != null) _app.Quit(); }
            catch { }
            _book = null;
            _app = null;
            GC.Collect();
            GC.WaitForPendingFinalizers();
        }

        public void Dispose()
        {
            CloseExcel();
        }
    }
}
