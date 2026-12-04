using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Windows.Forms;

namespace ShotCalculator
{
    public partial class CompactShotCalculatorForm
    {
        // ---------------------------------------------------------------
        // setting.ini: overrides the default input values
        // ---------------------------------------------------------------
        private const string SettingsFileName = "setting.ini";

        // Applies setting.ini (in the same folder as the exe) over the defaults.
        // No file = nothing happens. Bad or unknown lines are skipped and reported once.
        private void LoadSettings()
        {
            string path = Path.Combine(Application.StartupPath, SettingsFileName);
            if (!File.Exists(path))
                return;

            List<string> problems = new List<string>();
            Dictionary<string, string> values = null;

            try
            {
                values = IniFile.Read(path);
            }
            catch (Exception ex)
            {
                problems.Add("Cannot read the file: " + ex.Message);
            }

            if (values != null)
            {
                foreach (KeyValuePair<string, string> kv in values)
                {
                    if (string.Equals(kv.Key, "auto_fit", StringComparison.OrdinalIgnoreCase))
                    {
                        bool on;
                        if (TryParseFlag(kv.Value, out on))
                            autoFitCheck.Checked = on;
                        else
                            problems.Add(kv.Key + ": '" + kv.Value + "' must be 1 or 0.");
                        continue;
                    }

                    string target = FindEntryKey(kv.Key);
                    if (target == null)
                    {
                        problems.Add(kv.Key + ": unknown setting.");
                        continue;
                    }

                    string text = kv.Value.Replace(',', '.');
                    double d;
                    if (!double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out d))
                    {
                        problems.Add(kv.Key + ": '" + kv.Value + "' is not a number.");
                        continue;
                    }

                    entries[target].Text = text;
                }
            }

            if (problems.Count > 0)
            {
                string message = SettingsFileName + " has problems (defaults kept for these):\n\n"
                    + string.Join("\n", problems.ToArray());
                Shown += delegate
                {
                    MessageBox.Show(message, "Shot Calculator", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                };
            }
        }

        // ini keys are case-insensitive, the entries dictionary is not.
        private string FindEntryKey(string iniKey)
        {
            foreach (string k in entries.Keys)
                if (string.Equals(k, iniKey, StringComparison.OrdinalIgnoreCase))
                    return k;
            return null;
        }

        private static bool TryParseFlag(string raw, out bool value)
        {
            string s = raw.Trim().ToLowerInvariant();
            if (s == "1" || s == "true" || s == "yes" || s == "on") { value = true; return true; }
            if (s == "0" || s == "false" || s == "no" || s == "off") { value = false; return true; }
            value = false;
            return false;
        }
    }
}
