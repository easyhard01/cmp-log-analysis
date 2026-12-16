using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Reflection;

namespace LogChart
{
    /// <summary>一次导出的全部参数</summary>
    public class ExportOptions
    {
        public List<LogFileData> Files = new List<LogFileData>();
        public List<string> Columns = new List<string>();
        public double TrimHead;
        public double TrimTail;
        public HashSet<int> StepFilter = new HashSet<int>();   // 空 = 不过滤
        public bool Resample;
        public double ResampleInterval = 0.3;
        public string OutputPath = "";
        public Action<string> Log = delegate { };
        public Action<int, int> Progress = delegate { };
    }

    /// <summary>调用本机 Excel 生成带曲线图的工作簿</summary>
    public class ExcelExporter : IDisposable
    {
        private dynamic _app;
        private dynamic _book;

        private static readonly int xlXYScatterSmooth = 72;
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

        private ExportOptions _opt;
        private List<Anomaly> _anomalies;
        private int _totalSteps;
        private int _doneSteps;

        private class SheetInfo
        {
            public LogFileData Data;
            public string SheetName = "";
            public int DataRows;
            public int AnomalyCount;
            public Dictionary<string, int> ColumnIndex = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        }

        private class Anomaly
        {
            public string SheetName = "";
            public string Column = "";
            public int RowNo;
            public int Step = -1;
            public double Time;
            public double Value;
            public double Mean;
            public double Limit;   // 3σ
        }

        // ==================== 主流程 ====================

        public int Export(ExportOptions o)
        {
            if (o == null) throw new InvalidOperationException("导出参数为空。");
            if (o.Files == null || o.Files.Count == 0) throw new InvalidOperationException("没有可导出的 Log 文件。");
            if (o.Columns == null) o.Columns = new List<string>();
            if (o.Log == null) o.Log = delegate { };
            if (o.Progress == null) o.Progress = delegate { };

            _opt = o;
            _anomalies = new List<Anomaly>();
            _doneSteps = 0;
            _totalSteps = o.Files.Count + 4 + (o.Resample ? 1 : 0);

            string dir = Path.GetDirectoryName(o.OutputPath);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir);

            OpenExcel();
            try
            {
                dynamic sheets = _book.Worksheets;
                HashSet<string> usedNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                List<SheetInfo> infos = new List<SheetInfo>();
                int created = 0;

                // 1. 逐个 Log 写明细 Sheet
                foreach (LogFileData f in o.Files)
                {
                    f.ApplyFilter(o.TrimHead, o.TrimTail, o.StepFilter);
                    if (f.Times.Count == 0)
                    {
                        string reason = "";
                        if (o.StepFilter != null && o.StepFilter.Count > 0)
                        {
                            int matched = 0;
                            for (int i = 0; i < f.RawSteps.Count; i++)
                                if (o.StepFilter.Contains(f.RawSteps[i])) matched++;
                            List<int> want = new List<int>(o.StepFilter);
                            want.Sort();
                            string wantText = string.Join(",", want.ConvertAll(x => x.ToString()).ToArray());
                            reason = matched > 0
                                ? "（StepID " + wantText + " 的数据全部落在剔除时间段内，可调小剔除秒数）"
                                : "（原始数据里没有 StepID " + wantText + "）";
                        }
                        else
                        {
                            reason = "（剔除头尾后没有剩余数据）";
                        }
                        o.Log("  " + f.FileName + " 过滤后没有数据，跳过" + reason + "。");
                        NextStep("");
                        continue;
                    }

                    string sheetName = MakeSheetName(f.FileName, usedNames);
                    dynamic ws;
                    if (created == 0) ws = sheets[1];
                    else ws = sheets.Add(Missing.Value, sheets[sheets.Count], 1, Missing.Value);

                    ws.Name = sheetName;
                    created++;

                    SheetInfo info = WriteDetailSheet(ws, f, o.Columns, sheetName);
                    infos.Add(info);
                    o.Log("  " + sheetName + "：" + f.Times.Count + " 行" +
                          (info.AnomalyCount > 0 ? "，异常点 " + info.AnomalyCount + " 个（已标红）" : ""));
                    NextStep("");
                }

                if (infos.Count == 0) throw new InvalidOperationException("所有 Log 过滤后都没有数据，请检查时间范围 / StepID 设置。");

                usedNames.Add("汇总");
                usedNames.Add("统计");
                usedNames.Add("异常清单");
                usedNames.Add("对比");

                // 2. 汇总 Sheet
                dynamic sumWs = sheets.Add(Missing.Value, sheets[sheets.Count], 1, Missing.Value);
                sumWs.Name = "汇总";
                o.Log("  正在写汇总 Sheet ...");
                WriteSummarySheet(sumWs, infos, o.Columns, o.TrimHead, o.TrimTail);
                NextStep("汇总完成");

                // 3. 统计 Sheet（按 StepID 分组）
                dynamic statWs = sheets.Add(Missing.Value, sheets[sheets.Count], 1, Missing.Value);
                statWs.Name = "统计";
                o.Log("  正在写统计 Sheet（AVERAGE / STDEV.S / Min / Max / 超差） ...");
                WriteStatsSheet(statWs, infos, o.Columns);
                NextStep("统计完成");

                // 4. 重采样对比 Sheet
                if (o.Resample)
                {
                    dynamic cmpWs = sheets.Add(Missing.Value, sheets[sheets.Count], 1, Missing.Value);
                    cmpWs.Name = "对比";
                    o.Log("  正在写重采样对比 Sheet（间隔 " + o.ResampleInterval + " 秒） ...");
                    WriteCompareSheet(cmpWs, infos, o.Columns, o.ResampleInterval);
                    NextStep("对比表完成");
                }

                // 5. 异常清单
                dynamic anoWs = sheets.Add(Missing.Value, sheets[sheets.Count], 1, Missing.Value);
                anoWs.Name = "异常清单";
                WriteAnomalySheet(anoWs);
                NextStep("异常清单完成");

                // 6. 保存
                sumWs.Move(sheets[1], Missing.Value);
                _app.Calculation = xlCalculationAutomatic;
                try { _app.Calculate(); } catch { }

                if (File.Exists(o.OutputPath)) File.Delete(o.OutputPath);
                _book.SaveAs(o.OutputPath, 51);   // 51 = xlsx
                NextStep("文件已保存");

                return infos.Count;
            }
            finally
            {
                CloseExcel();
            }
        }

        private void NextStep(string msg)
        {
            _doneSteps++;
            try { _opt.Progress(_doneSteps, _totalSteps); } catch { }
            if (!string.IsNullOrEmpty(msg)) _opt.Log("  " + msg);
        }

        // ==================== 明细 Sheet ====================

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

            dynamic hdr = ws.Range[ws.Cells[1, 1], ws.Cells[1, nCol + 1]];
            hdr.Font.Bold = true;
            hdr.Interior.Color = ColorTranslator.ToOle(Color.FromArgb(217, 225, 242));
            hdr.HorizontalAlignment = -4108;
            hdr.WrapText = true;
            hdr.VerticalAlignment = -4108;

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
            for (int j = 0; j < nCol; j++) info.ColumnIndex[f.Columns[j]] = j + 2;

            // 异常点：按列算均值与 3σ，超出的单元格标红，并记录到清单
            for (int j = 0; j < nCol; j++)
            {
                List<int> allRows = new List<int>();
                for (int i = 0; i < nRow; i++) allRows.Add(i);
                List<double> values = LogMath.ColumnValues(f, j, allRows);
                if (values.Count < 3) continue;

                double mean = LogMath.Mean(values);
                double sd = LogMath.SampleStDev(values);
                if (double.IsNaN(sd) || sd <= 0) continue;
                double limit = 3 * sd;

                int marked = 0;
                for (int i = 0; i < nRow && marked < 300; i++)
                {
                    double[] vals = f.Values[i];
                    if (j >= vals.Length) continue;
                    double v = vals[j];
                    if (double.IsNaN(v)) continue;
                    if (Math.Abs(v - mean) <= limit) continue;

                    dynamic cell = ws.Cells[i + 2, j + 2];
                    cell.Font.Color = ColorTranslator.ToOle(Color.FromArgb(192, 0, 0));
                    cell.Font.Bold = true;
                    cell.Interior.Color = ColorTranslator.ToOle(Color.FromArgb(255, 235, 235));
                    marked++;

                    Anomaly a = new Anomaly();
                    a.SheetName = sheetName;
                    a.Column = f.Columns[j];
                    a.RowNo = i + 2;
                    a.Step = f.Steps[i];
                    a.Time = f.Times[i];
                    a.Value = v;
                    a.Mean = mean;
                    a.Limit = limit;
                    _anomalies.Add(a);
                }
                info.AnomalyCount += marked;
            }

            // 曲线图
            List<string> drawCols = new List<string>();
            foreach (string c in chartCols)
            {
                if (info.ColumnIndex.ContainsKey(c)) drawCols.Add(c);
            }
            if (drawCols.Count == 0 && nCol > 0) drawCols.Add(f.Columns[0]);

            if (drawCols.Count > 0)
            {
                double left = (double)ws.Cells[1, nCol + 2].Left + 10;
                for (int ci = 0; ci < drawCols.Count; ci++)
                {
                    string col = drawCols[ci];
                    dynamic ch = AddChart(ws, col, left, 8 + ci * 310.0, 640, 300);
                    AddSeries(ch, ws, 1, info.ColumnIndex[col], 2, nRow + 1,
                              sheetName + " " + col, SeriesColors[0]);
                    SetAxisTitles(ch, "时间(s)", UnitOf(col),
                                  ColumnHasPositive(info.Data, info.ColumnIndex[col] - 2));
                }
            }

            return info;
        }

        // ==================== 汇总 Sheet ====================

        private void WriteSummarySheet(dynamic ws, List<SheetInfo> infos, List<string> cols,
                                       double trimHead, double trimTail)
        {
            int n = Math.Max(1, cols.Count);
            int totalCols = 1 + infos.Count * n;
            string title = string.Format("Log 数据汇总（已剔除前 {0} 秒、后 {1} 秒", trimHead, trimTail);
            if (_opt.StepFilter != null && _opt.StepFilter.Count > 0)
            {
                List<int> steps = new List<int>(_opt.StepFilter);
                steps.Sort();
                title += "，只含 StepID " + string.Join(",", steps.ConvertAll(x => x.ToString()).ToArray());
            }
            title += "）";
            ws.Cells[1, 1].Value2 = title;
            ws.Range[ws.Cells[1, 1], ws.Cells[1, Math.Max(2, totalCols)]].Merge();
            ws.Cells[1, 1].Font.Bold = true;
            ws.Cells[1, 1].Font.Size = 12;

            if (cols.Count == 0)
            {
                ws.Cells[3, 1].Value2 = "提示：没有勾选任何列，请回到界面勾选后再生成。";
                ws.Cells[3, 1].Font.Color = ColorTranslator.ToOle(Color.Red);
                return;
            }

            const int headRow = 3;   // 第 3 行：Log 名称（横向展开，按所选列数合并）
            const int nameRow = 4;   // 第 4 行：列名
            const int dataRow = 5;   // 第 5 行起：数据

            ws.Cells[headRow, 1].Value2 = "时间(s)";
            dynamic timeHdr = ws.Range[ws.Cells[headRow, 1], ws.Cells[nameRow, 1]];
            timeHdr.Merge();
            timeHdr.Font.Bold = true;
            timeHdr.Interior.Color = ColorTranslator.ToOle(Color.FromArgb(217, 225, 242));

            List<int> segCols = new List<int>();
            List<int> segRows = new List<int>();
            int maxDataRows = 0;

            for (int i = 0; i < infos.Count; i++)
            {
                SheetInfo info = infos[i];
                int c0 = 2 + i * n;
                string caption = info.SheetName;
                if (!string.IsNullOrEmpty(info.Data.Tag)) caption += "  (" + info.Data.Tag + ")";

                ws.Cells[headRow, c0].Value2 = caption;
                dynamic lh = ws.Range[ws.Cells[headRow, c0], ws.Cells[headRow, c0 + n - 1]];
                if (n > 1) lh.Merge();
                lh.Font.Bold = true;
                lh.HorizontalAlignment = -4108;
                lh.Interior.Color = ColorTranslator.ToOle(Color.FromArgb(221, 235, 247));

                for (int j = 0; j < n; j++)
                {
                    ws.Cells[nameRow, c0 + j].Value2 = cols[j];
                    ws.Cells[nameRow, c0 + j].Font.Bold = true;
                    ws.Cells[nameRow, c0 + j].Interior.Color = ColorTranslator.ToOle(Color.FromArgb(217, 225, 242));
                }

                int rows = info.Data.Times.Count;
                if (rows > 0)
                {
                    object[,] arr = new object[rows, n];
                    int[] dataIdx = new int[n];
                    for (int j = 0; j < n; j++)
                    {
                        int excelCol;
                        dataIdx[j] = info.ColumnIndex.TryGetValue(cols[j], out excelCol) ? excelCol - 2 : -1;
                    }

                    for (int r = 0; r < rows; r++)
                    {
                        double[] v = info.Data.Values[r];
                        for (int j = 0; j < n; j++)
                        {
                            int k = dataIdx[j];
                            arr[r, j] = (k < 0 || k >= v.Length)
                                ? null
                                : (double.IsNaN(v[k]) ? null : (object)v[k]);
                        }
                    }

                    ws.Range[ws.Cells[dataRow, c0], ws.Cells[dataRow + rows - 1, c0 + n - 1]].Value2 = arr;
                }

                segCols.Add(c0);
                segRows.Add(rows);
                if (rows > maxDataRows) maxDataRows = rows;
            }

            // 时间列共用：取第一个有数据的 Log 的时间轴
            if (maxDataRows > 0)
            {
                for (int i = 0; i < infos.Count; i++)
                {
                    if (infos[i].Data.Times.Count == 0) continue;
                    int len = Math.Min(infos[i].Data.Times.Count, maxDataRows);
                    object[,] tArr = new object[len, 1];
                    for (int r = 0; r < len; r++) tArr[r, 0] = infos[i].Data.Times[r];
                    ws.Range[ws.Cells[dataRow, 1], ws.Cells[dataRow + len - 1, 1]].Value2 = tArr;
                    ws.Range[ws.Cells[dataRow, 1], ws.Cells[dataRow + len - 1, 1]].NumberFormat = "0.000";
                    break;
                }
            }

            ws.Columns.AutoFit();
            ws.Columns[1].ColumnWidth = 10;

            double left = (double)ws.Cells[1, Math.Max(3, totalCols + 2)].Left + 20;
            for (int j = 0; j < cols.Count; j++)
            {
                dynamic ch = AddChart(ws, cols[j], left, 8 + j * 330.0, 720, 320);
                int colorIdx = 0;
                for (int i = 0; i < infos.Count; i++)
                {
                    int rows = segRows[i];
                    if (rows <= 0) continue;
                    if (!infos[i].ColumnIndex.ContainsKey(cols[j])) continue;
                    string seriesName = infos[i].SheetName + " " + cols[j];
                    AddSeries(ch, ws, 1, segCols[i] + j, dataRow, dataRow + rows - 1,
                              seriesName, SeriesColors[colorIdx % SeriesColors.Length]);
                    colorIdx++;
                }
                bool hasPos = false;
                for (int i = 0; i < infos.Count && !hasPos; i++)
                {
                    int ec;
                    if (!infos[i].ColumnIndex.TryGetValue(cols[j], out ec)) continue;
                    if (ColumnHasPositive(infos[i].Data, ec - 2)) hasPos = true;
                }
                SetAxisTitles(ch, "时间(s)", UnitOf(cols[j]), hasPos);
            }

            // ===== 汇总统计表（参考样例）：每列一块，列出来源 Sheet 的点数 / 窗口 / 均值 / STDEV.S =====
            int statRow = dataRow + maxDataRows + 3;
            for (int j = 0; j < cols.Count; j++)
            {
                string unit = UnitOf(cols[j]);
                // 统一窗口：取所有 Log 剔除后数据的交集，保证每一行显示一样
                double winStart = double.MinValue, winEnd = double.MaxValue;
                bool hasWin = false;
                for (int i = 0; i < infos.Count; i++)
                {
                    List<double> tsAll = infos[i].Data.Times;
                    if (tsAll.Count == 0) continue;
                    if (tsAll[0] > winStart) winStart = tsAll[0];
                    if (tsAll[tsAll.Count - 1] < winEnd) winEnd = tsAll[tsAll.Count - 1];
                    hasWin = true;
                }
                if (!hasWin || winStart > winEnd) { winStart = 0; winEnd = 0; }

                string cap = cols[j] + " 均值与样本标准差 STDEV.S（窗口 " +
                             winStart.ToString("0.000") + "s ≤ t ≤ " + winEnd.ToString("0.000") + "s）";
                ws.Cells[statRow, 1].Value2 = cap;
                dynamic capRange = ws.Range[ws.Cells[statRow, 1], ws.Cells[statRow, 8]];
                capRange.Merge();
                ws.Cells[statRow, 1].Font.Bold = true;
                ws.Cells[statRow, 1].Interior.Color = ColorTranslator.ToOle(Color.FromArgb(221, 235, 247));
                statRow++;

                string[] statHeads = new string[]
                {
                    "序号", "来源Sheet", "Flow列", "参与统计点数", "窗口起始时间(s)", "窗口结束时间(s)",
                    "均值(" + unit + ")", "STDEV.S(" + unit + ")"
                };
                for (int c = 0; c < statHeads.Length; c++)
                {
                    ws.Cells[statRow, c + 1].Value2 = statHeads[c];
                    ws.Cells[statRow, c + 1].Font.Bold = true;
                    ws.Cells[statRow, c + 1].Interior.Color = ColorTranslator.ToOle(Color.FromArgb(217, 225, 242));
                }
                statRow++;

                int seq = 1;
                int blockStart = statRow;
                for (int i = 0; i < infos.Count; i++)
                {
                    SheetInfo info = infos[i];
                    int excelCol;
                    if (!info.ColumnIndex.TryGetValue(cols[j], out excelCol)) continue;
                    int dataIdx = excelCol - 2;

                    List<double> vals = new List<double>();
                    for (int r = 0; r < info.Data.Values.Count; r++)
                    {
                        double[] rowVals = info.Data.Values[r];
                        if (dataIdx >= 0 && dataIdx < rowVals.Length && !double.IsNaN(rowVals[dataIdx]))
                            vals.Add(rowVals[dataIdx]);
                    }
                    if (vals.Count == 0) continue;

                    ws.Cells[statRow, 1].Value2 = seq;
                    ws.Cells[statRow, 2].Value2 = info.SheetName;
                    // Flow 列：该列在汇总表数据区里的真实列位置（每个 Log 横排占 n 列）
                    ws.Cells[statRow, 3].Value2 = ColumnLetter(segCols[i] + j);
                    ws.Cells[statRow, 4].Value2 = vals.Count;
                    ws.Cells[statRow, 5].Value2 = winStart;
                    ws.Cells[statRow, 6].Value2 = winEnd;
                    ws.Cells[statRow, 7].Value2 = LogMath.Mean(vals);
                    ws.Cells[statRow, 8].Value2 = LogMath.SampleStDev(vals);
                    statRow++;
                    seq++;
                }
                if (statRow > blockStart)
                {
                    ws.Range[ws.Cells[blockStart, 5], ws.Cells[statRow - 1, 6]].NumberFormat = "0.000";
                    ws.Range[ws.Cells[blockStart, 7], ws.Cells[statRow - 1, 8]].NumberFormat = "0.0000";
                }
                statRow += 2;
            }
        }

        // ==================== 统计 Sheet ====================

        private void WriteStatsSheet(dynamic ws, List<SheetInfo> infos, List<string> cols)
        {
            string[] heads = new string[]
            {
                "Log", "StepID", "列名", "样本数", "AVERAGE", "STDEV.S", "Min", "Max", "极差", "超出±3σ点数"
            };
            for (int i = 0; i < heads.Length; i++) ws.Cells[1, i + 1].Value2 = heads[i];
            dynamic hdr = ws.Range[ws.Cells[1, 1], ws.Cells[1, heads.Length]];
            hdr.Font.Bold = true;
            hdr.Interior.Color = ColorTranslator.ToOle(Color.FromArgb(217, 225, 242));
            hdr.WrapText = true;
            hdr.HorizontalAlignment = -4108;

            int row = 2;
            bool groupByStep = _opt.StepFilter != null && _opt.StepFilter.Count > 0;
            foreach (SheetInfo info in infos)
            {
                if (info.Data.Times.Count == 0) continue;
                List<int> steps = groupByStep ? info.Data.DistinctSteps() : new List<int>();
                if (steps.Count == 0) steps.Add(-1);   // -1 表示不区分 StepID，整条 Log 一起统计

                foreach (int step in steps)
                {
                    List<int> rowIdx = new List<int>();
                    for (int i = 0; i < info.Data.Steps.Count; i++)
                    {
                        if (!groupByStep || info.Data.Steps[i] == step) rowIdx.Add(i);
                    }
                    if (rowIdx.Count == 0) continue;

                    foreach (string col in cols)
                    {
                        int excelCol;
                        if (!info.ColumnIndex.TryGetValue(col, out excelCol)) continue;
                        List<double> vals = LogMath.ColumnValues(info.Data, excelCol - 2, rowIdx);
                        if (vals.Count == 0) continue;

                        double mean = LogMath.Mean(vals);
                        double sd = LogMath.SampleStDev(vals);
                        double min = LogMath.Min(vals);
                        double max = LogMath.Max(vals);
                        int outliers = 0;
                        if (!double.IsNaN(sd) && sd > 0)
                        {
                            for (int k = 0; k < vals.Count; k++)
                            {
                                if (Math.Abs(vals[k] - mean) > 3 * sd) outliers++;
                            }
                        }

                        ws.Cells[row, 1].Value2 = info.SheetName;
                        ws.Cells[row, 2].Value2 = step < 0 ? "-" : step.ToString();
                        ws.Cells[row, 3].Value2 = col;
                        ws.Cells[row, 4].Value2 = vals.Count;
                        ws.Cells[row, 5].Value2 = NumOrEmpty(mean);
                        ws.Cells[row, 6].Value2 = NumOrEmpty(sd);
                        ws.Cells[row, 7].Value2 = NumOrEmpty(min);
                        ws.Cells[row, 8].Value2 = NumOrEmpty(max);
                        ws.Cells[row, 9].Value2 = NumOrEmpty(max - min);
                        ws.Cells[row, 10].Value2 = outliers;
                        row++;
                    }
                }
            }

            if (row > 2)
            {
                ws.Range[ws.Cells[2, 5], ws.Cells[row - 1, 9]].NumberFormat = "0.0000";
                ws.Range[ws.Cells[1, 1], ws.Cells[row - 1, 10]].Borders.LineStyle = 1;
                ws.Range[ws.Cells[1, 1], ws.Cells[row - 1, 10]].Borders.Color = ColorTranslator.ToOle(Color.FromArgb(213, 222, 234));
            }
            else
            {
                ws.Cells[2, 1].Value2 = "没有可统计的数据。";
                ws.Cells[2, 1].Font.Color = ColorTranslator.ToOle(Color.Red);
            }
            ws.Columns.AutoFit();
            ws.Columns[3].ColumnWidth = 34;
        }

        private static object NumOrEmpty(double v)
        {
            return double.IsNaN(v) ? (object)null : v;
        }

        // ==================== 重采样对比 Sheet ====================

        private class CompareSegment
        {
            public string Column = "";
            public List<SheetInfo> Use = new List<SheetInfo>();
            public int Row;
            public int Rows;
            public int MaxCol;
        }

        private void WriteCompareSheet(dynamic ws, List<SheetInfo> infos, List<string> cols, double interval)
        {
            if (interval <= 0) interval = 0.3;

            int lastCol = Math.Max(2, cols.Count + 1);
            ws.Cells[1, 1].Value2 = string.Format("重采样对齐对比（固定间隔 {0:0.###} 秒，线性插值）", interval);
            if (lastCol > 1) ws.Range[ws.Cells[1, 1], ws.Cells[1, lastCol]].Merge();
            ws.Cells[1, 1].Font.Bold = true;
            ws.Cells[1, 1].Font.Size = 12;

            List<CompareSegment> segments = new List<CompareSegment>();
            int row = 3;

            foreach (string col in cols)
            {
                List<SheetInfo> use = new List<SheetInfo>();
                foreach (SheetInfo info in infos)
                {
                    if (info.ColumnIndex.ContainsKey(col) && info.Data.Times.Count > 0) use.Add(info);
                }
                if (use.Count == 0) continue;

                double end = double.MaxValue;
                foreach (SheetInfo u in use)
                {
                    double t = u.Data.Times[u.Data.Times.Count - 1];
                    if (t < end) end = t;
                }
                if (end < 0) continue;
                int n = (int)Math.Floor(end / interval) + 1;
                if (n <= 0) continue;

                int maxCol = 1 + use.Count;

                ws.Cells[row, 1].Value2 = col;
                if (maxCol > 1) ws.Range[ws.Cells[row, 1], ws.Cells[row, maxCol]].Merge();
                ws.Cells[row, 1].Font.Bold = true;
                ws.Cells[row, 1].Interior.Color = ColorTranslator.ToOle(Color.FromArgb(221, 235, 247));
                row++;

                ws.Cells[row, 1].Value2 = "时间(s)";
                for (int k = 0; k < use.Count; k++)
                {
                    string name = string.IsNullOrEmpty(use[k].Data.Tag) ? use[k].SheetName : use[k].Data.Tag;
                    ws.Cells[row, k + 2].Value2 = name;
                }
                dynamic hdr = ws.Range[ws.Cells[row, 1], ws.Cells[row, maxCol]];
                hdr.Font.Bold = true;
                hdr.Interior.Color = ColorTranslator.ToOle(Color.FromArgb(217, 225, 242));
                row++;

                int r0 = row;
                object[,] arr = new object[n, maxCol];
                for (int i = 0; i < n; i++)
                {
                    double t = i * interval;
                    arr[i, 0] = Math.Round(t, 3);
                    for (int k = 0; k < use.Count; k++)
                    {
                        int ci = use[k].ColumnIndex[col] - 2;
                        double v = LogMath.Interpolate(use[k].Data, ci, t);
                        arr[i, k + 1] = double.IsNaN(v) ? null : (object)v;
                    }
                }
                ws.Range[ws.Cells[r0, 1], ws.Cells[r0 + n - 1, maxCol]].Value2 = arr;
                ws.Range[ws.Cells[r0, 1], ws.Cells[r0 + n - 1, 1]].NumberFormat = "0.000";

                CompareSegment seg = new CompareSegment();
                seg.Column = col;
                seg.Use = use;
                seg.Row = r0;
                seg.Rows = n;
                seg.MaxCol = maxCol;
                segments.Add(seg);

                row = r0 + n + 1;
            }

            ws.Columns.AutoFit();
            ws.Columns[1].ColumnWidth = 10;

            foreach (CompareSegment seg in segments)
            {
                double left = (double)ws.Cells[1, seg.MaxCol + 3].Left + 20;
                double top = (double)ws.Cells[Math.Max(1, seg.Row - 2), 1].Top - 4;
                dynamic ch = AddChart(ws, "对比_" + seg.Column, left, top, 680, 380);
                int colorIdx = 0;
                foreach (SheetInfo u in seg.Use)
                {
                    AddSeries(ch, ws, 1, colorIdx + 2, seg.Row, seg.Row + seg.Rows - 1,
                              u.SheetName + " " + seg.Column, SeriesColors[colorIdx % SeriesColors.Length]);
                    colorIdx++;
                }
                bool segPos = false;
                foreach (SheetInfo u in seg.Use)
                {
                    int ec;
                    if (!u.ColumnIndex.TryGetValue(seg.Column, out ec)) continue;
                    if (ColumnHasPositive(u.Data, ec - 2)) { segPos = true; break; }
                }
                SetAxisTitles(ch, "时间(s)", UnitOf(seg.Column), segPos);
            }
        }

        // ==================== 异常清单 Sheet ====================

        private void WriteAnomalySheet(dynamic ws)
        {
            string[] heads = new string[]
            {
                "Log", "列名", "明细行号", "时间(s)", "StepID", "数值", "均值", "±3σ 下限", "±3σ 上限"
            };
            for (int i = 0; i < heads.Length; i++) ws.Cells[1, i + 1].Value2 = heads[i];
            dynamic hdr = ws.Range[ws.Cells[1, 1], ws.Cells[1, heads.Length]];
            hdr.Font.Bold = true;
            hdr.Interior.Color = ColorTranslator.ToOle(Color.FromArgb(217, 225, 242));
            hdr.WrapText = true;

            if (_anomalies.Count == 0)
            {
                ws.Cells[2, 1].Value2 = "本次导出没有超出 ±3σ 的异常点。";
                ws.Cells[2, 1].Font.Color = ColorTranslator.ToOle(Color.FromArgb(0, 128, 0));
                ws.Columns.AutoFit();
                return;
            }

            List<Anomaly> list = new List<Anomaly>(_anomalies);
            list.Sort(delegate(Anomaly a, Anomaly b)
            {
                int c = string.Compare(a.SheetName, b.SheetName, StringComparison.OrdinalIgnoreCase);
                if (c != 0) return c;
                c = string.Compare(a.Column, b.Column, StringComparison.OrdinalIgnoreCase);
                if (c != 0) return c;
                return a.Time.CompareTo(b.Time);
            });

            int row = 2;
            foreach (Anomaly a in list)
            {
                ws.Cells[row, 1].Value2 = a.SheetName;
                ws.Cells[row, 2].Value2 = a.Column;
                ws.Cells[row, 3].Value2 = a.RowNo;
                ws.Cells[row, 4].Value2 = a.Time;
                ws.Cells[row, 5].Value2 = a.Step < 0 ? "-" : a.Step.ToString();
                ws.Cells[row, 6].Value2 = a.Value;
                ws.Cells[row, 7].Value2 = a.Mean;
                ws.Cells[row, 8].Value2 = a.Mean - a.Limit;
                ws.Cells[row, 9].Value2 = a.Mean + a.Limit;
                ws.Cells[row, 4].NumberFormat = "0.000";
                ws.Cells[row, 6].NumberFormat = "0.0000";
                ws.Cells[row, 7].NumberFormat = "0.0000";
                ws.Cells[row, 8].NumberFormat = "0.0000";
                ws.Cells[row, 9].NumberFormat = "0.0000";
                row++;
            }

            dynamic body = ws.Range[ws.Cells[1, 1], ws.Cells[row - 1, heads.Length]];
            body.Borders.LineStyle = 1;
            body.Borders.Color = ColorTranslator.ToOle(Color.FromArgb(213, 222, 234));
            ws.Columns.AutoFit();
            ws.Columns[2].ColumnWidth = 34;
        }

        // ==================== 图表与工具 ====================

        private dynamic AddChart(dynamic ws, string title, double left, double top, double width, double height)
        {
            dynamic shp = ws.Shapes.AddChart2(-1, xlXYScatterSmooth, (float)left, (float)top, (float)width, (float)height);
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
            try { s.Smooth = true; } catch { }
            try { s.MarkerStyle = xlMarkerStyleNone; } catch { }
            try
            {
                s.Format.Line.ForeColor.RGB = ColorTranslator.ToOle(color);
                s.Format.Line.Weight = 1.25;
            }
            catch { }
        }

        private void SetAxisTitles(dynamic ch, string xTitle, string yTitle, bool hasPositiveData)
        {
            try
            {
                dynamic ax = ch.Axes(1);
                ax.HasTitle = true;
                ax.AxisTitle.Text = xTitle;
                ax.AxisTitle.Font.Size = 10;
                ax.TickLabels.Font.Size = 9;
                ax.TickLabels.NumberFormat = "0.0";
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
                ay.TickLabels.NumberFormat = "0.###";
                ay.HasMajorGridlines = true;
            }
            catch { }
            // Y 轴从 0 开始，不出现负数刻度；整列都是负数时把 0 放到顶部，避免图空白
            try
            {
                dynamic ay2 = ch.Axes(2);
                if (hasPositiveData) ay2.MinimumScale = 0;
                else ay2.MaximumScale = 0;
            }
            catch { }
        }

        private static bool ColumnHasPositive(LogFileData data, int dataIdx)
        {
            for (int r = 0; r < data.Values.Count; r++)
            {
                double[] v = data.Values[r];
                if (dataIdx >= 0 && dataIdx < v.Length && !double.IsNaN(v[dataIdx]) && v[dataIdx] > 0)
                    return true;
            }
            return false;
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
                   || string.Equals(name, "统计", StringComparison.OrdinalIgnoreCase)
                   || string.Equals(name, "对比", StringComparison.OrdinalIgnoreCase)
                   || string.Equals(name, "异常清单", StringComparison.OrdinalIgnoreCase))
            {
                string suffix = "(" + n + ")";
                int keep = Math.Min(baseName.Length, 31 - suffix.Length);
                name = baseName.Substring(0, keep) + suffix;
                n++;
            }
            used.Add(name);
            return name;
        }

        // ==================== Excel 生命周期 ====================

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
