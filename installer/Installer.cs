using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace ClaudeWall.Setup {
    internal static class Installer {
        const string Title = "Claude Wallpaper · 2.2.0";
        const string Filename = "claude_desktop_config.json";
        static readonly UTF8Encoding Utf8 = new UTF8Encoding(false, true);

        internal static string[] Locate(string local, string roaming) {
            var dirs = new List<string> { Path.Combine(roaming, "Claude") };
            string data = Path.Combine(local, "Claude-Data");
            if (Directory.Exists(data))
                dirs.AddRange(Directory.GetDirectories(data, "claude_*"));
            string packages = Path.Combine(local, "Packages");
            if (Directory.Exists(packages))
                foreach (var dir in Directory.GetDirectories(packages, "Claude_*"))
                    dirs.Add(Path.Combine(dir, @"LocalCache\Roaming\Claude"));
            var paths = dirs.Where(Directory.Exists).Select(d => Path.Combine(d, Filename))
                .Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
            var existing = paths.Where(File.Exists).ToArray();
            return existing.Length > 0 ? existing : paths;
        }

        static string Locate() {
            var paths = Locate(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData));
            if (paths.Length == 1) return paths[0];
            if (paths.Length == 0)
                throw new IOException("未找到 Claude 桌面端的配置目录。请先启动一次 Claude，完全退出后再试。");
            using (var select = new OpenFileDialog {
                Title = "发现多份 Claude 配置，请选中正在使用的 " + Filename,
                InitialDirectory = Path.GetDirectoryName(paths[0]),
                Filter = "Claude configuration|" + Filename,
                FileName = Filename, CheckFileExists = false
            }) {
                if (select.ShowDialog() != DialogResult.OK) return null;
                if (!paths.Contains(select.FileName, StringComparer.OrdinalIgnoreCase))
                    throw new IOException("请选择 Claude 配置目录中的 " + Filename);
                return select.FileName;
            }
        }

        internal static byte[] Payload() {
            using (var source = Assembly.GetExecutingAssembly().GetManifestResourceStream("ClaudeWallpaper.exe"))
            using (var bytes = new MemoryStream()) {
                source.CopyTo(bytes);
                return bytes.ToArray();
            }
        }

        // Stage beside the destination so a rename never crosses volumes.
        static void Write(string path, byte[] expected, byte[] next, string backup) {
            string temp = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
            try {
                using (var output = File.Open(temp, FileMode.CreateNew, FileAccess.Write, FileShare.None)) {
                    output.Write(next, 0, next.Length);
                    output.Flush(true);
                }
                if (expected == null) File.Move(temp, path);
                else {
                    if (!File.ReadAllBytes(path).SequenceEqual(expected))
                        throw new IOException("文件在操作期间发生变化，请退出 Claude 后重试。");
                    File.Replace(temp, path, backup);
                }
            } finally {
                if (File.Exists(temp)) File.Delete(temp);
            }
        }

        internal static string Apply(string path, string local, bool remove, bool shared = false) {
            var exe = Path.Combine(local, @"ClaudeWallpaper\app\ClaudeWallpaper.exe");
            var original = File.Exists(path) ? File.ReadAllBytes(path) : null;
            var text = original == null ? "{}" : Utf8.GetString(original);
            bool bom = text.StartsWith("\uFEFF", StringComparison.Ordinal);
            if (bom) text = text.Substring(1);
            var updated = new Config(text).Merge(exe, remove);
            if (new Config(updated).Merge(exe, remove) != updated)
                throw new InvalidDataException("配置验证失败。");
            var stamp = DateTime.Now.ToString("yyyyMMdd-HHmmss") + "-" + Guid.NewGuid().ToString("N");
            string backup = null;
            if (original != null && updated != text) backup = path + "." + stamp + ".bak";
            byte[] before = File.Exists(exe) ? File.ReadAllBytes(exe) : null;
            byte[] payload = Payload();
            if (!remove && before != null && !payload.SequenceEqual(before)) {
                var name = AssemblyName.GetAssemblyName(exe).Name;
                if (name != "ClaudeWallpaper") throw new IOException("目标路径已有其他程序，未覆盖。");
            }
            bool copy = !remove && (before == null || !payload.SequenceEqual(before));
            string rollback = exe + "." + stamp + ".old";
            if (copy) {
                Directory.CreateDirectory(Path.GetDirectoryName(exe));
                Write(exe, before, payload, before == null ? null : rollback);
            }
            try {
                if (text != updated)
                    Write(path, original, Utf8.GetBytes((bom ? "\uFEFF" : "") + updated), backup);
            } catch {
                if (copy) {
                    if (before == null) File.Delete(exe);
                    else File.Replace(rollback, exe, null);
                }
                throw;
            }
            if (copy && before != null) File.Delete(rollback);
            if (remove && !shared && before != null && before.SequenceEqual(payload)) File.Delete(exe);
            string message = remove ? "已解除挂件配置。保留壁纸偏好和配置备份。" :
                "安装完成。请打开 Wallpaper Engine 和 Claude，单击橙发人物选择壁纸。\n\n" + exe;
            if (remove && before != null && (shared || !before.SequenceEqual(payload)))
                message += "\n存在多份配置或程序版本不同，已保留：" + exe;
            return message + (backup == null ? "" : "\n\n修改前的配置备份：\n" + backup);
        }

        static bool Running() {
            foreach (var p in Process.GetProcessesByName("ClaudeWallpaper"))
                using (p) { if (!p.HasExited) return true; }
            foreach (var p in Process.GetProcessesByName("Claude"))
                using (p) {
                    try {
                        string file = p.MainModule.FileName;
                        if (p.MainWindowHandle != IntPtr.Zero ||
                            file.IndexOf(@"\WindowsApps\Claude_", StringComparison.OrdinalIgnoreCase) >= 0 ||
                            file.IndexOf(@"\AnthropicClaude\", StringComparison.OrdinalIgnoreCase) >= 0 ||
                            file.IndexOf(@"\AppData\Local\Claude\", StringComparison.OrdinalIgnoreCase) >= 0)
                            return true;
                    } catch (InvalidOperationException) {} catch (System.ComponentModel.Win32Exception) {}
                }
            return false;
        }

        [STAThread]
        static int Main(string[] args) {
            Application.EnableVisualStyles();
            try {

                bool remove = args.Length == 1 && args[0] == "--uninstall";
                if (args.Length > 0 && !remove) throw new ArgumentException("未知参数");
                bool first;
                using (var guard = new Mutex(true, @"Local\ClaudeWallpaperInstaller", out first)) {
                    if (!first) throw new IOException("另一个安装窗口已打开。");
                    while (Running()) {
                        if (MessageBox.Show("请从 Claude 菜单选择「退出」，并退出系统托盘中的独立壁纸伴侣，然后点击「重试」。不会自动关闭程序。",
                            Title, MessageBoxButtons.RetryCancel, MessageBoxIcon.Information) != DialogResult.Retry) return 2;
                    }
                    var path = Locate();
                    if (path == null) return 2;
                    string local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
                    if (!remove && File.Exists(Path.Combine(local, @"ClaudeWallpaper\app\ClaudeWallpaper.exe"))) {
                        var choice = MessageBox.Show("已检测到已安装的壁纸伴侣。\n\n是：更新或修复\n否：卸载\n取消：不做修改",
                            Title, MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                        if (choice == DialogResult.Cancel) return 2;
                        remove = choice == DialogResult.No;
                    }
                    if (remove && MessageBox.Show("解除本配置中的壁纸挂件并移除匹配的程序？壁纸偏好和配置备份会保留。",
                        Title, MessageBoxButtons.OKCancel, MessageBoxIcon.Question) != DialogResult.OK) return 2;
                    bool shared = Locate(local, Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData)).Length > 1;
                    var result = Apply(path, local, remove, shared);
                    MessageBox.Show(result, Title, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return 0;
                }
            } catch (Exception e) {

                MessageBox.Show(e.Message, Title, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 1;
            }
        }
    }
}
