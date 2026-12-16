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

        /// <summary>列名，顺序与数据数组一致</summary>
        public List<string> Columns = new List<string>();

        /// <summary>原始数据：相对第一行的秒数</summary>
        public List<double> RawOffsets = new List<double>();

        /// <summary>原始数据：每行一个 double[]，缺失值为 double.NaN</summary>
        public List<double[]> RawValues = new List<double[]>();

        // 按“剔除前 N 秒/后 M 秒”过滤之后的视图，导出只用这两个
        public List<double> Times = new List<double>();
        public List<double[]> Values = new List<double[]>();

        public double RawDuration
        {
            get { return RawOffsets.Count == 0 ? 0 : RawOffsets[RawOffsets.Count - 1]; }
        }

        /// <summary>剔除开头 headSeconds 秒和结尾 tailSeconds 秒</summary>
        public void ApplyTrim(double headSeconds, double tailSeconds)
        {
            Times.Clear();
            Values.Clear();
            if (RawOffsets.Count == 0) return;

            double total = RawOffsets[RawOffsets.Count - 1];
            double from = headSeconds;
            double to = total - tailSeconds;
            for (int i = 0; i < RawOffsets.Count; i++)
            {
                double t = RawOffsets[i];
                if (t < from) continue;
                if (t > to) continue;
                Times.Add(t);
                Values.Add(RawValues[i]);
            }
        }

        public int IndexOfColumn(string name)
        {
            return Columns.FindIndex(c => string.Equals(c, name, StringComparison.OrdinalIgnoreCase));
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
                        hasHeader = d.Columns.Count > 0;
                        continue;
                    }
                    // 第一行的“名称”列（第 2 列），例如 C2W3
                    if (d.Tag.Length == 0 && cells.Length >= 2)
                    {
                        string second = cells[1].Trim();
                        if (second.Length > 0) d.Tag = second;
                    }
                    continue;
                }

                if (IsHeader(cells)) continue;   // 中间重复出现的表头跳过

                DateTime t;
                if (!TryParseTime(cells[0], out t)) continue;
                if (first == DateTime.MinValue) first = t;

                double[] vals = new double[d.Columns.Count];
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
                }

                d.RawOffsets.Add(Math.Round((t - first).TotalSeconds, 3));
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
}
