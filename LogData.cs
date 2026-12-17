using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace LogChart
{
    /// <summary>一个 log 文件解析后的数据</summary>
    public class LogFileData
    {
        public string FilePath = "";
        public string FileName = "";   // 不含扩展名，直接拿来当 Sheet 名
        public string Tag = "";        // 第一行第 2 列，例如 C2W3

        /// <summary>列名，顺序与数据数组一致（第 0 列通常是 StepID）</summary>
        public List<string> Columns = new List<string>();

        /// <summary>原始数据：相对第一行的秒数</summary>
        public List<double> RawOffsets = new List<double>();

        /// <summary>原始数据：每行的 StepID，解析不到为 -1</summary>
        public List<int> RawSteps = new List<int>();

        /// <summary>原始数据：每行一个 double[]，缺失值为 double.NaN</summary>
        public List<double[]> RawValues = new List<double[]>();

        // 过滤（时间 + StepID）之后的视图，导出只用这两个
        public List<double> Times = new List<double>();
        public List<int> Steps = new List<int>();
        public List<double[]> Values = new List<double[]>();

        public double RawDuration
        {
            get { return RawOffsets.Count == 0 ? 0 : RawOffsets[RawOffsets.Count - 1]; }
        }

        /// <summary>剔除头/尾秒数：只用于统计计算（均值、方差、异常判定），不裁剪曲线与汇总数据</summary>
        public double TrimHead = 0;
        public double TrimTail = 0;

        /// <summary>按 StepID 过滤（空集合=全部）；头尾剔除时间只记录，不裁数据</summary>
        public void ApplyFilter(double headSeconds, double tailSeconds, HashSet<int> stepFilter)
        {
            TrimHead = headSeconds;
            TrimTail = tailSeconds;
            Times.Clear();
            Steps.Clear();
            Values.Clear();
            if (RawOffsets.Count == 0) return;

            bool useStep = stepFilter != null && stepFilter.Count > 0;

            for (int i = 0; i < RawOffsets.Count; i++)
            {
                if (useStep && !stepFilter.Contains(RawSteps[i])) continue;

                Times.Add(RawOffsets[i]);
                Steps.Add(RawSteps[i]);
                Values.Add(RawValues[i]);
            }
        }

        /// <summary>统计窗口起点（首点 + 剔除头秒数）</summary>
        public double StatStart
        {
            get { return Times.Count == 0 ? 0 : Times[0] + TrimHead; }
        }

        /// <summary>统计窗口终点（末点 - 剔除尾秒数）</summary>
        public double StatEnd
        {
            get { return Times.Count == 0 ? 0 : Times[Times.Count - 1] - TrimTail; }
        }

        /// <summary>落在统计窗口内的行索引（均值/方差/异常判定只用这些行）</summary>
        public List<int> StatRowIndexes()
        {
            List<int> rows = new List<int>();
            double from = StatStart, to = StatEnd;
            for (int i = 0; i < Times.Count; i++)
            {
                if (Times[i] < from || Times[i] > to) continue;
                rows.Add(i);
            }
            return rows;
        }

        public int IndexOfColumn(string name)
        {
            return Columns.FindIndex(c => string.Equals(c, name, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>过滤后出现过的 StepID（升序，-1 表示未知）</summary>
        public List<int> DistinctSteps()
        {
            List<int> list = new List<int>();
            foreach (int s in Steps)
            {
                if (!list.Contains(s)) list.Add(s);
            }
            list.Sort();
            return list;
        }
    }

    public static class LogParser
    {
        private static readonly string[] TimeFormats = new string[]
        {
            "yyyy-MM-dd HH:mm:ss:fff",
            "yyyy-MM-dd HH:mm:ss.fff",
            "yyyy-MM-dd HH:mm:ss:FFF",
            "yyyy-MM-dd HH:mm:ss.FFF",
            "yyyy-MM-dd HH:mm:ss",
            "yyyy/MM/dd HH:mm:ss:fff",
            "yyyy/MM/dd HH:mm:ss.fff",
            "yyyy/MM/dd HH:mm:ss"
        };

        public static LogFileData Parse(string path)
        {
            LogFileData d = new LogFileData();
            d.FilePath = path;
            d.FileName = Path.GetFileNameWithoutExtension(path);

            string[] lines = File.ReadAllLines(path, Encoding.Default);
            DateTime first = DateTime.MinValue;
            bool hasHeader = false;
            int stepCellIndex = 2;   // StepID 在 cells 里的位置，默认第 3 格

            for (int li = 0; li < lines.Length; li++)
            {
                string raw = lines[li];
                if (string.IsNullOrEmpty(raw) || raw.Trim().Length == 0) continue;

                string[] cells = raw.Split('\t');

                if (!hasHeader)
                {
                    // 表头：某列写着 StepID
                    if (IsHeader(cells))
                    {
                        d.Columns.Clear();
                        for (int i = 2; i < cells.Length; i++) d.Columns.Add(cells[i].Trim());
                        // 记录 StepID 实际所在列，兼容列顺序不同的机台
                        for (int i = 2; i < cells.Length; i++)
                        {
                            if (string.Equals(cells[i].Trim(), "StepID", StringComparison.OrdinalIgnoreCase))
                            {
                                stepCellIndex = i;
                                break;
                            }
                        }
                        hasHeader = d.Columns.Count > 0;
                        continue;
                    }
                    // 第一行的“名称”列（第 2 列），例如 C2W3
                    if (d.Tag.Length == 0 && cells.Length >= 2)
                    {
                        string second = cells[1].Trim();
                        // 设备名不含空格、不会太长；带空格的说明文字不当设备名
                        if (second.Length > 0 && second.Length <= 20 && second.IndexOf(' ') < 0
                            && second.IndexOf('\t') < 0)
                            d.Tag = second;
                    }
                    continue;
                }

                if (IsHeader(cells)) continue;   // 中间重复出现的表头跳过

                DateTime t;
                if (!TryParseTime(cells[0], out t)) continue;
                if (first == DateTime.MinValue) first = t;

                // StepID：按表头里 StepID 的实际列位置读取（默认第 3 格）
                int step = -1;
                if (stepCellIndex > 1 && stepCellIndex < cells.Length)
                {
                    int tmp;
                    if (int.TryParse(cells[stepCellIndex].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out tmp))
                        step = tmp;
                }

                double[] vals = new double[d.Columns.Count];
                bool anyNumber = false;
                int stepColIndex = d.Columns.FindIndex(x => string.Equals(x, "StepID", StringComparison.OrdinalIgnoreCase));
                for (int i = 0; i < vals.Length; i++)
                {
                    int ci = i + 2;              // 第 0 列时间、第 1 列名称、第 2 列 StepID
                    double v = double.NaN;
                    if (ci < cells.Length)
                    {
                        double tmp;
                        if (double.TryParse(cells[ci].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out tmp))
                            v = tmp;
                    }
                    vals[i] = v;
                    if (!double.IsNaN(v) && i != stepColIndex) anyNumber = true;   // StepID 列不算数据值
                }

                // 只要这一行没有任何数值，就整行丢弃（说明行 / 标记行），后面的数据自动上移
                if (!anyNumber) continue;

                d.RawOffsets.Add(Math.Round((t - first).TotalSeconds, 3));
                d.RawSteps.Add(step);
                d.RawValues.Add(vals);
            }

            return d;
        }

        private static bool IsHeader(string[] cells)
        {
            for (int i = 0; i < cells.Length; i++)
            {
                if (string.Equals(cells[i].Trim(), "StepID", StringComparison.OrdinalIgnoreCase)) return true;
            }
            return false;
        }

        /// <summary>支持 2026-12-03 00:22:34:128 这种毫秒用冒号分隔的写法</summary>
        public static bool TryParseTime(string text, out DateTime value)
        {
            value = DateTime.MinValue;
            if (string.IsNullOrEmpty(text)) return false;
            string s = text.Trim();

            if (DateTime.TryParseExact(s, TimeFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out value))
                return true;

            int i = s.LastIndexOf(':');
            if (i > 8)
            {
                string ms = s.Substring(i + 1).PadRight(3, '0');
                string s2 = s.Substring(0, i) + "." + ms;
                if (DateTime.TryParseExact(s2, TimeFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out value))
                    return true;
            }

            return DateTime.TryParse(s, CultureInfo.InvariantCulture, DateTimeStyles.None, out value);
        }
    }

    /// <summary>统计与重采样的小工具</summary>
    public static class LogMath
    {
        /// <summary>取某列在指定行范围内的有效值（跳过 NaN）</summary>
        public static List<double> ColumnValues(LogFileData d, int columnIndex, List<int> rowIndexes)
        {
            List<double> result = new List<double>();
            for (int k = 0; k < rowIndexes.Count; k++)
            {
                int i = rowIndexes[k];
                if (i < 0 || i >= d.Values.Count) continue;
                double[] v = d.Values[i];
                if (columnIndex < 0 || columnIndex >= v.Length) continue;
                if (double.IsNaN(v[columnIndex])) continue;
                result.Add(v[columnIndex]);
            }
            return result;
        }

        public static double Mean(List<double> values)
        {
            if (values == null || values.Count == 0) return double.NaN;
            double sum = 0;
            for (int i = 0; i < values.Count; i++) sum += values[i];
            return sum / values.Count;
        }

        /// <summary>样本标准差（等价 Excel 的 STDEV.S）</summary>
        public static double SampleStDev(List<double> values)
        {
            if (values == null || values.Count < 2) return double.NaN;
            double mean = Mean(values);
            double sum = 0;
            for (int i = 0; i < values.Count; i++)
            {
                double d = values[i] - mean;
                sum += d * d;
            }
            return Math.Sqrt(sum / (values.Count - 1));
        }

        public static double Min(List<double> values)
        {
            if (values == null || values.Count == 0) return double.NaN;
            double m = values[0];
            for (int i = 1; i < values.Count; i++) if (values[i] < m) m = values[i];
            return m;
        }

        public static double Max(List<double> values)
        {
            if (values == null || values.Count == 0) return double.NaN;
            double m = values[0];
            for (int i = 1; i < values.Count; i++) if (values[i] > m) m = values[i];
            return m;
        }

        /// <summary>线性插值：t 时刻第 columnIndex 列的值，取不到返回 NaN</summary>
        public static double Interpolate(LogFileData d, int columnIndex, double t)
        {
            int n = d.Times.Count;
            if (n == 0) return double.NaN;
            if (t < d.Times[0] || t > d.Times[n - 1]) return double.NaN;

            int lo = 0, hi = n - 1;
            while (lo < hi - 1)
            {
                int mid = (lo + hi) / 2;
                if (d.Times[mid] <= t) lo = mid; else hi = mid;
            }

            double[] v0 = d.Values[lo];
            double[] v1 = d.Values[hi];
            if (columnIndex >= v0.Length || columnIndex >= v1.Length) return double.NaN;

            double y0 = v0[columnIndex];
            double y1 = v1[columnIndex];
            if (double.IsNaN(y0) || double.IsNaN(y1)) return double.NaN;

            double dt = d.Times[hi] - d.Times[lo];
            if (dt <= 0) return y1;
            double k = (t - d.Times[lo]) / dt;
            return y0 + (y1 - y0) * k;
        }
    }
}
