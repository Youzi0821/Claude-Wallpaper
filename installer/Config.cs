using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;

namespace ClaudeWall.Setup {
    // Locate JSON values by offset. Do not round-trip unrelated settings through
    // a serializer: large integers, date-like strings and escaping must survive.
    internal sealed class Config {
        const string Key = "claude-wallpaper";
        const string Servers = "mcpServers";
        static readonly Regex Token = new Regex(
            @"\G(?:""(?:[^""\\\x00-\x1F]|\\(?:[""\\/bfnrt]|u[0-9a-fA-F]{4}))*""|-?(?:0|[1-9][0-9]*)(?:\.[0-9]+)?(?:[Ee][+-]?[0-9]+)?|true|false|null)",
            RegexOptions.CultureInvariant, TimeSpan.FromSeconds(2));
        readonly JavaScriptSerializer json = new JavaScriptSerializer();
        readonly string text;
        int pos;
        readonly Node root;

        sealed class Node {
            public int KeyStart, Start, End, PreviousComma = -1;
            public Dictionary<string,Node> Fields;
            public List<Node> Items;
            public string Value;
            public Node Get(string key) {
                if (Fields == null) throw new InvalidDataException("配置结构异常，需要 JSON 对象。");
                Node result;
                Fields.TryGetValue(key, out result);
                return result;
            }
        }

        public Config(string input) {
            text = input;
            root = Read(0);
            Skip();
            if (pos != text.Length || root.Fields == null) throw Invalid();
        }

        static InvalidDataException Invalid() {
            return new InvalidDataException("Claude 配置不是有效的 JSON 对象，或存在重复字段。原文件已保留。");
        }

        void Skip() {
            while (pos < text.Length && " \t\r\n".IndexOf(text[pos]) >= 0) pos++;
        }

        bool Take(char c) {
            Skip();
            if (pos == text.Length || text[pos] != c) return false;
            pos++;
            return true;
        }

        string Scalar() {
            Match m = Token.Match(text, pos);
            if (!m.Success) throw Invalid();
            pos += m.Length;
            return m.Value[0] == '"' ? json.Deserialize<string>(m.Value) : null;
        }

        Node Read(int depth) {
            if (depth > 128) throw Invalid();
            Skip();
            var n = new Node { Start = pos };
            if (Take('{')) {
                n.Fields = new Dictionary<string,Node>(StringComparer.Ordinal);
                if (!Take('}')) {
                    int comma = -1;
                    do {
                        Skip();
                        int start = pos;
                        string key = Scalar();
                        if (key == null || n.Fields.ContainsKey(key) || !Take(':')) throw Invalid();
                        Node item = Read(depth + 1);
                        item.KeyStart = start;
                        item.PreviousComma = comma;
                        n.Fields.Add(key, item);
                        Skip();
                        comma = pos;
                    } while (Take(','));
                    if (!Take('}')) throw Invalid();
                }
            } else if (Take('[')) {
                n.Items = new List<Node>();
                if (!Take(']')) {
                    do { n.Items.Add(Read(depth + 1)); } while (Take(','));
                    if (!Take(']')) throw Invalid();
                }
            } else n.Value = Scalar();
            n.End = pos;
            return n;
        }

        string Insert(Node obj, string key, string value) {
            return text.Insert(obj.Start + 1, json.Serialize(key) + ": " + value +
                (obj.Fields.Count == 0 ? "" : ", "));
        }

        public string Merge(string exe, bool remove) {
            Node servers = root.Get(Servers);
            Node entry = servers == null ? null : servers.Get(Key);
            if (entry == null) {
                if (remove) return text;
                string value = json.Serialize(new { command = exe, args = new[] { "--claude-extension" } });
                return servers == null ? Insert(root, Servers, "{\"claude-wallpaper\": " + value + "}")
                    : Insert(servers, Key, value);
            }
            var command = entry.Get("command");
            var args = entry.Get("args");
            if (command == null || !String.Equals(Path.GetFileName(command.Value), "ClaudeWallpaper.exe",
                    StringComparison.OrdinalIgnoreCase) || args == null || args.Items == null ||
                    args.Items.Count != 1 || args.Items[0].Value != "--claude-extension")
                throw new InvalidDataException("已有同名配置，但启动命令不匹配。请检查 claude-wallpaper 项。");
            if (!remove) {
                if (command.Value == exe) return text;
                return text.Substring(0, command.Start) + json.Serialize(exe) + text.Substring(command.End);
            }
            if (!String.Equals(command.Value, exe, StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("配置指向其他安装位置，已保留手动配置。");
            int left = entry.PreviousComma < 0 ? entry.KeyStart : entry.PreviousComma;
            int right = entry.End;
            if (entry.PreviousComma < 0 && servers.Fields.Count > 1)
                right = text.IndexOf(',', right) + 1;
            return text.Remove(left, right - left);
        }
    }
}
