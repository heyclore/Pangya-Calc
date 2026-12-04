using System;
using System.Collections.Generic;
using System.IO;

namespace ShotCalculator
{
    /// <summary>
    /// Minimal ini reader: "key=value" lines; blank lines, ';' / '#' comments and
    /// [section] headers are ignored. Keys are case-insensitive; a later duplicate wins.
    /// </summary>
    internal static class IniFile
    {
        public static Dictionary<string, string> Read(string path)
        {
            Dictionary<string, string> values =
                new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            foreach (string rawLine in File.ReadAllLines(path))
            {
                string line = rawLine.Trim();
                if (line.Length == 0 || line[0] == ';' || line[0] == '#' || line[0] == '[')
                    continue;

                int eq = line.IndexOf('=');
                if (eq <= 0)
                    continue;

                string key = line.Substring(0, eq).Trim();
                string value = line.Substring(eq + 1);

                // allow a trailing comment:  power=66 ; my note
                int comment = value.IndexOfAny(new char[] { ';', '#' });
                if (comment >= 0)
                    value = value.Substring(0, comment);

                values[key] = value.Trim();
            }

            return values;
        }
    }
}
