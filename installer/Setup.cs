using System;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Reflection;
using System.Windows.Forms;

static class Program
{
    [STAThread]
    static int Main(string[] args)
    {
        bool silent = false, test = false;
        string target = null;
        foreach (string a in args)
        {
            if (string.Equals(a, "/S", StringComparison.OrdinalIgnoreCase)) silent = true;
            else if (string.Equals(a, "/T", StringComparison.OrdinalIgnoreCase)) { test = true; silent = true; }
            else if (a.StartsWith("/D=", StringComparison.OrdinalIgnoreCase)) target = a.Substring(3).Trim('"');
        }
        if (string.IsNullOrEmpty(target))
            target = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "Programs", "CMPLogAnalysis");

        if (silent) return Install(target, test, true);

        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        int code = 1;
        using (Form form = new Form())
        {
            form.Text = "CMP测试log读取分析工具 安装程序";
            form.Width = 470;
            form.Height = 170;
            form.StartPosition = FormStartPosition.CenterScreen;
            form.FormBorderStyle = FormBorderStyle.FixedDialog;
            form.MaximizeBox = false;
            form.MinimizeBox = false;

            Label label = new Label();
            label.Text = "正在安装，请稍候...";
            label.AutoSize = true;
            label.Left = 24;
            label.Top = 24;
            label.Width = 420;

            ProgressBar bar = new ProgressBar();
            bar.Style = ProgressBarStyle.Marquee;
            bar.Left = 24;
            bar.Top = 60;
            bar.Width = 405;
            bar.Height = 18;

            form.Controls.Add(label);
            form.Controls.Add(bar);
            form.Shown += delegate { code = Install(target, test, false); form.Close(); };
            Application.Run(form);
        }
        return code;
    }

    static int Install(string target, bool test, bool quiet)
    {
        string temp = Path.Combine(Path.GetTempPath(), "cmp_setup_" + Guid.NewGuid().ToString("N"));
        try
        {
            Directory.CreateDirectory(temp);
            using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("payload.zip"))
            {
                if (stream == null) throw new Exception("安装包缺少 payload.zip");
                string root = Path.GetFullPath(temp) + Path.DirectorySeparatorChar;
                using (ZipArchive zip = new ZipArchive(stream, ZipArchiveMode.Read))
                {
                    foreach (ZipArchiveEntry entry in zip.Entries)
                    {
                        string full = Path.GetFullPath(Path.Combine(temp, entry.FullName));
                        if (!full.StartsWith(root, StringComparison.OrdinalIgnoreCase)) continue;
                        if (string.IsNullOrEmpty(entry.Name))
                        {
                            Directory.CreateDirectory(full);
                            continue;
                        }
                        Directory.CreateDirectory(Path.GetDirectoryName(full));
                        entry.ExtractToFile(full, true);
                    }
                }
            }

            string cmd = Path.Combine(temp, "install.cmd");
            if (!File.Exists(cmd)) throw new Exception("安装包缺少 install.cmd");

            ProcessStartInfo psi = new ProcessStartInfo("cmd.exe", "/c \"\"" + cmd + "\"\"");
            psi.WorkingDirectory = temp;
            psi.UseShellExecute = false;
            psi.CreateNoWindow = true;
            psi.EnvironmentVariables["CMP_TARGET"] = target;
            if (test) psi.EnvironmentVariables["CMP_TEST"] = "1";
            if (test || quiet) psi.EnvironmentVariables["CMP_QUIET"] = "1";

            using (Process p = Process.Start(psi))
            {
                p.WaitForExit();
                return p.ExitCode;
            }
        }
        catch (Exception ex)
        {
            if (!test)
                MessageBox.Show("安装失败：" + ex.Message, "CMP测试log读取分析工具",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            return 1;
        }
        finally
        {
            try { Directory.Delete(temp, true); } catch { }
        }
    }
}
