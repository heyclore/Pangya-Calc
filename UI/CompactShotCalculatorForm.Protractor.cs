using System;
using System.Globalization;
using System.Windows.Forms;

namespace ShotCalculator
{
    public partial class CompactShotCalculatorForm
    {
        // ---------------------------------------------------------------
        // Protractor feature
        // ---------------------------------------------------------------
        private bool TryGetProtNumber(string key, out double value)
        {
            string raw = entries["ov_" + key].Text.Trim().Replace(',', '.');
            return double.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out value);
        }

        private bool TryReadProtInputs(out double x, out double y, out double len)
        {
            x = y = len = 0;
            return TryGetProtNumber("px", out x) && TryGetProtNumber("py", out y)
                && TryGetProtNumber("plen", out len) && len > 0;
        }

        private void OnProtractorToggle()
        {
            if (suppressProtToggle)
                return;

            if (!chkProt.Checked)
            {
                DisposeProtOverlay();
                return;
            }

            double x, y, len;
            if (!TryReadProtInputs(out x, out y, out len))
            {
                MessageBox.Show("Prot X, Prot Y and Prot len must be numbers (Prot len > 0).", "Shot Calculator");
                suppressProtToggle = true;
                chkProt.Checked = false;
                suppressProtToggle = false;
                return;
            }

            DisposeProtOverlay();
            protOverlay = new ProtractorOverlay(Screen.PrimaryScreen.Bounds);
            protOverlay.SetParams((float)x, (float)y, (float)len);
            protOverlay.Show(); // does not steal focus
        }

        // Called on every keystroke. While the protractor is on, move the lines
        // immediately; half-typed or invalid values are silently ignored.
        private void OnProtractorInputChanged()
        {
            if (!chkProt.Checked || protOverlay == null)
                return;

            double x, y, len;
            if (TryReadProtInputs(out x, out y, out len))
                protOverlay.SetParams((float)x, (float)y, (float)len);
        }

        private void DisposeProtOverlay()
        {
            if (protOverlay != null)
            {
                protOverlay.Close();
                protOverlay.Dispose();
                protOverlay = null;
            }
        }
    }
}
