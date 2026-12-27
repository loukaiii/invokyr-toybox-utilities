using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace Invokyr
{
    internal static class IniFile
    {
        // Only call at startup. A live reload must never recreate a file being edited.
        internal static string ReadText(string path, string resource, bool fillEmpty = false)
        {
            var file = new FileInfo(path);
            if (!file.Exists || (fillEmpty && file.Length == 0))
            {
                using var template = typeof(IniFile).Assembly.GetManifestResourceStream(resource)
                    ?? throw new InvalidDataException($"Missing embedded defaults for {resource}.");
                file.Directory.Create();
                using var output = file.Open(FileMode.OpenOrCreate, FileAccess.Write);
                if (output.Length == 0) template.CopyTo(output);
            }
            return File.ReadAllText(path);
        }

        // Preserve order and repeated keys. Each consumer decides which duplicates are valid.
        internal readonly struct Line
        {
            internal readonly int Number;
            internal readonly string Text, Header, Key, Value;

            internal Line(int number, string text)
            {
                Number = number;
                Text = text;
                Header = Key = Value = null;
                if (text[0] == '[')
                {
                    Header = text[^1] == ']' ? text[1..^1].Trim() : "";
                    return;
                }
                int split = text.IndexOf('=');
                if (split < 0) return;
                Key = text[..split].TrimEnd();
                Value = text[(split + 1)..].TrimStart();
            }
        }

        internal static IEnumerable<Line> Parse(string text)
        {
            using var reader = new StringReader(text);
            int number = 0;
            while (reader.ReadLine() is string raw)
            {
                ++number;
                string line = raw.Trim();
                if (line.Length == 0 || line[0] is '#' or ';' || line.StartsWith("//", StringComparison.Ordinal)) continue;
                yield return new Line(number, line);
            }
        }

        internal static Dictionary<string, string> Section(IEnumerable<Line> lines, string name)
        {
            var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            bool active = false;
            foreach (var line in lines)
            {
                if (line.Header != null) active = line.Header.Equals(name, StringComparison.OrdinalIgnoreCase);
                else if (active && !string.IsNullOrEmpty(line.Key)) values[line.Key] = line.Value;
            }
            return values;
        }

        internal static bool TryNumber(string text, out float value) =>
            float.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value) && float.IsFinite(value);
    }
}
