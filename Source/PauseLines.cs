using System;
using System.Collections.Generic;
using System.Text;

namespace Invokyr
{
    internal sealed class PauseLines
    {
        private readonly StringBuilder _text = new();

        private static string Plain(string value) =>
            value.Trim().Replace('<', '‹').Replace('>', '›').Replace('\n', ' ').Replace('\r', ' ');

        internal void Text(string line)
        {
            if (string.IsNullOrWhiteSpace(line)) return;
            if (_text.Length > 0) _text.Append('\n');
            _text.Append(Plain(line));
        }

        internal void Shortcut(string binding, string label)
        {
            if (string.IsNullOrWhiteSpace(label) || string.IsNullOrWhiteSpace(binding) ||
                binding.Trim().Equals("None", StringComparison.OrdinalIgnoreCase)) return;
            Text(label);
            _text.Append("   <color=#FFCF7B>").Append(Plain(binding)).Append("</color>");
        }

        public override string ToString() => _text.ToString();

        internal static string Combine(IEnumerable<KeyValuePair<string, Func<string>>> entries)
        {
            var text = new StringBuilder();
            string previous = null;
            foreach (var entry in entries)
            {
                var lines = entry.Value();
                if (string.IsNullOrWhiteSpace(lines)) continue;
                string title = entry.Key.Split('\n')[0];
                if (title != previous)
                {
                    if (text.Length != 0) text.Append('\n');
                    text.Append("<color=#FFCF7B>").Append(Plain(title)).Append("</color>");
                    previous = title;
                }
                text.Append('\n').Append(lines);
            }
            return text.ToString();
        }
    }
}
