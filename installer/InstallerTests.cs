using System;
using System.IO;
using System.Text;
using System.Linq;

namespace ClaudeWall.Setup {
    internal static class InstallerTests {
        static void Check(bool ok, string label) {
            if (!ok) throw new Exception(label);
            Console.WriteLine("PASS " + label);
        }

        static void Main() {
            string root = Path.Combine(Path.GetTempPath(), "CW-test-" + Guid.NewGuid().ToString("N"));
            string local = Path.Combine(root, "Local 空格 & (x)");
            string roaming = Path.Combine(root, "Roaming");
            string dir = Path.Combine(local, @"Claude-Data\claude_example");
            string path = Path.Combine(dir, "claude_desktop_config.json");
            string exe = Path.Combine(local, @"ClaudeWallpaper\app\ClaudeWallpaper.exe");
            try {
                Check(Installer.Locate(local, roaming).Length == 0, "no Claude installation");
                Directory.CreateDirectory(dir);
                Check(Installer.Locate(local, roaming).Single() == path, "Claude-Data profile");
                Installer.Apply(path, local, false);
                Check(File.ReadAllBytes(exe).SequenceEqual(Installer.Payload()), "extracted executable");
                string generated = File.ReadAllText(path);
                Check(generated.Contains("--claude-extension") && generated.Contains("ClaudeWallpaper.exe"),
                    "first install");
                Installer.Apply(path, local, true);
                Check(File.ReadAllText(path) == "{\"mcpServers\": {}}" && !File.Exists(exe), "uninstall");
                string other = "\"other\":{\"env\":{\"sample\":\"\\u0041\"},\"args\":[null, true, -3.7e12]}";
                string input = "{\r\n  \"id\":900719925474099312345,\"mcpServers\":{" + other + "}}";
                File.WriteAllText(path, input, new UTF8Encoding(true));
                var original = File.ReadAllBytes(path);
                Installer.Apply(path, local, false);
                var first = File.ReadAllBytes(path);
                Check(first[0]==239 && File.ReadAllText(path).Contains(other) &&
                    File.ReadAllText(path).Contains("900719925474099312345"), "preserve BOM, other servers and numbers");
                Check(Directory.GetFiles(dir,"*.bak").Any(x => File.ReadAllBytes(x).SequenceEqual(original)), "exact backup");
                int count = Directory.GetFiles(dir).Length;
                Installer.Apply(path, local, false);
                Check(File.ReadAllBytes(path).SequenceEqual(first) && Directory.GetFiles(dir).Length == count,
                    "repeat install is a no-op");
                Installer.Apply(path, local, true);
                Installer.Apply(path, local, true);
                Check(File.ReadAllText(path).Contains(other) && !File.ReadAllText(path).Contains("--claude-extension"),
                    "preserve other plugins during repeated removal");
                string entry = "\"claude-wallpaper\":{\"command\":\"old/ClaudeWallpaper.exe\",\"args\":[\"--claude-extension\"],\"custom\":7}";
                foreach (string sequence in new[]{entry+","+other, other+","+entry,other+","+entry+",\"third\":{}"}) {
                    var migrated = new Config("{\"mcpServers\":{"+sequence+"}}").Merge(exe, false);
                    var result = new Config(migrated).Merge(exe, true);
                    Check(migrated.Contains("\"custom\":7") && !migrated.Contains("old/") &&
                        new Config(result).Merge(exe, true) == result && result.Contains(other), "manual migration and removal");
                }
                foreach(string bad in new[]{"", "{", "[]", "{\"mcpServers\":[]}", "{\"mcpServers\":{\"claude-wallpaper\":{}}}",
                    "{\"mcpServers\":{},\"mcpServers\":{}}", "{\"x\":01}", "{\"foo\":true,}", "{} garbage"}) {
                    File.WriteAllText(path, bad);
                    bool stopped=false;
                    try { Installer.Apply(path, local, false); } catch (InvalidDataException) {stopped=true;}
                    Check(stopped && File.ReadAllText(path)==bad && !File.Exists(exe), "reject invalid or conflicting config");
                }
                File.WriteAllText(path, "{}");
                using(var locked = File.Open(path,FileMode.Open,FileAccess.Read,FileShare.Read)) {
                    bool failed=false;
                    try { Installer.Apply(path, local, false); } catch(IOException) {failed=true;}
                    Check(failed && !File.Exists(exe) && File.ReadAllText(path)=="{}", "locked config rolls back");
                }
                var classic = Path.Combine(roaming, "Claude");
                Directory.CreateDirectory(classic);
                File.WriteAllText(Path.Combine(classic, Path.GetFileName(path)), "{}");
                Check(Installer.Locate(local, roaming).Length==2, "ambiguous profiles require selection");
                File.Delete(path);
                Check(Installer.Locate(local, roaming).Single().StartsWith(classic), "classic roaming config");
                var store = Path.Combine(local, @"Packages\Claude_test\LocalCache\Roaming\Claude");
                Directory.CreateDirectory(store);
                File.WriteAllText(Path.Combine(store, Path.GetFileName(path)), "{}");
                Check(Installer.Locate(local, roaming).Any(p=>p.StartsWith(store)), "packaged profile");
            } finally {
                // Only files created under this test's unique temporary directory.
                if (Directory.Exists(root)) Directory.Delete(root, true);
            }
        }
    }
}
