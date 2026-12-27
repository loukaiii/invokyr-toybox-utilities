using System;
using System.Collections.Generic;
using System.Globalization;

namespace Invokyr
{
    // An explicit [Shortcuts] section owns the entire map.
    internal static class ShortcutMap
    {
        internal static bool TryRead(IEnumerable<IniFile.Line> lines, string[] actions, Action<string> warn, out string[] keys)
        {
            keys = new string[actions.Length];
            Array.Fill(keys, "None");
            bool found = false;
            bool active = false;
            foreach (var line in lines)
            {
                if (line.Header != null)
                {
                    active = line.Header.Equals("Shortcuts", StringComparison.OrdinalIgnoreCase);
                    found |= active;
                    continue;
                }
                if (!active) continue;

                int number = line.Number;
                string key = null;
                if (line.Key == null || (line.Key.Length > 0 && !TryKey(line.Key, out key)))
                {
                    warn?.Invoke($"Invalid shortcut on line {number}. Use debug1 to debug12 or F1 to F24 followed by = and an action.");
                    continue;
                }
                string action = line.Value;
                int previous = key == null ? -1 : Array.IndexOf(keys, key);
                if (action.Length == 0)
                {
                    if (previous >= 0) keys[previous] = "None";
                    continue;
                }

                int index = 0;
                while (index < actions.Length && !action.Equals(actions[index], StringComparison.OrdinalIgnoreCase)) ++index;
                if (index == actions.Length)
                {
                    warn?.Invoke($"Unknown shortcut action '{action}' on line {number}. Expected one of {string.Join(", ", actions)}.");
                    continue;
                }
                // A blank key unbinds the named action, leaving other bindings intact.
                if (key == null)
                {
                    keys[index] = "None";
                    continue;
                }
                // Last valid assignment wins for both a repeated key and a repeated action.
                if (previous >= 0 && previous != index)
                {
                    warn?.Invoke($"Line {number} reassigns {key} from {actions[previous]} to {action}.");
                    keys[previous] = "None";
                }
                if (keys[index] != "None" && keys[index] != key)
                    warn?.Invoke($"Line {number} moves {action} from {keys[index]} to {key}.");
                keys[index] = key;
            }
            return found;
        }

        internal static bool TryKey(string value, out string key)
        {
            key = null;
            if (string.IsNullOrWhiteSpace(value)) return false;
            value = value.Trim();
            // Invokyr binds Debug13 to the middle mouse button. F13 remains a valid keyboard key.
            bool debug = value.StartsWith("debug", StringComparison.OrdinalIgnoreCase);
            if (!debug && !value.StartsWith("F", StringComparison.OrdinalIgnoreCase)) return false;
            int start = debug ? 5 : 1;
            if (value.Length - start is not (1 or 2) || value[start] == '0' ||
                !int.TryParse(value.AsSpan(start), NumberStyles.None, CultureInfo.InvariantCulture, out int n) ||
                n < 1 || n > (debug ? 12 : 24)) return false;
            key = "F" + n.ToString(CultureInfo.InvariantCulture);
            return true;
        }
    }
}
