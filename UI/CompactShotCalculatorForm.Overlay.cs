using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace ShotCalculator
{
    public partial class CompactShotCalculatorForm
    {
        // ---------------------------------------------------------------
        // Vertical-line overlay feature
        // ---------------------------------------------------------------
        private bool TryGetOverlay(string key, string label, out double value)
        {
            string raw = entries["ov_" + key].Text.Trim().Replace(',', '.');
            if (!double.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out value))
            {
                if (!quiet)
                {
                    MessageBox.Show("'" + label + "' must be a number.", "Shot Calculator");
                    entries["ov_" + key].Focus();
                }
                return false;
            }
            return true;
        }

        // Reduces a PB Aim to the 0..1 range used for the line spacing:
        //   negative or 0   -> 0
        //   1.3, 5.5, 3.6   -> 0.3, 0.5, 0.6   (fractional part only)
        //   1.0, 2.0, 3.0   -> 1               (whole numbers count as full)
        private static double PbFraction(double value)
        {
            if (value <= 0)
                return 0.0;

            double frac = Math.Round(value - Math.Floor(value), 2);
            return frac == 0.0 ? 1.0 : frac;
        }

        private void OnRun()
        {
            if (!hasPbAim)
            {
                MessageBox.Show("Click a result row first.", "Shot Calculator");
                return;
            }

            double timeoutSec;
            if (!TryGetOverlay("timeout", "Timeout", out timeoutSec))
                return;
            if (timeoutSec < 0)
            {
                MessageBox.Show("'Timeout' cannot be negative (use 0 for no timeout).", "Shot Calculator");
                entries["ov_timeout"].Focus();
                return;
            }

            showRed = true;
            Redraw();

            redTimer.Stop();    // restart the countdown on every Run
            if (showRed && timeoutSec > 0)
            {
                redTimer.Interval = (int)Math.Max(1.0, Math.Min(Math.Round(timeoutSec * 1000.0), int.MaxValue));
                redTimer.Start();
            }
        }

        // Rebuilds the overlay from the current state:
        //   red lines  = Pb X -/+ Scale*PbFraction(PB Aim), Mark len tall, centered on Mark Y (after Run / row click, timed)
        //   green line = Pb X, full height                                          (while the toggle is on)
        private void Redraw()
        {
            List<LineItem> items = new List<LineItem>();
            double pbX = 0;

            if (showRed)
            {
                double scale, markY, markLen;
                if (!TryGetOverlay("pbx", "Pb X", out pbX) ||
                    !TryGetOverlay("scale", "Scale", out scale) ||
                    !TryGetOverlay("marky", "Mark Y", out markY) ||
                    !TryGetOverlay("marklen", "Mark len", out markLen))
                {
                    showRed = false;
                    redTimer.Stop();
                    return;
                }
                if (markLen <= 0)
                {
                    MessageBox.Show("'Mark len' must be greater than 0.", "Shot Calculator");
                    entries["ov_marklen"].Focus();
                    showRed = false;
                    redTimer.Stop();
                    return;
                }

                int len = Math.Max(1, (int)Math.Round(markLen));
                int top = (int)Math.Round(markY) - len / 2;
                double offset = scale * PbFraction(pbAim);
                items.Add(new LineItem((int)Math.Round(pbX - offset), Color.Red, top, len));
                items.Add(new LineItem((int)Math.Round(pbX + offset), Color.Red, top, len));
            }

            if (chkPbX.Checked)
            {
                if (!TryGetOverlay("pbx", "Pb X", out pbX))
                {
                    suppressToggle = true;
                    chkPbX.Checked = false;
                    suppressToggle = false;
                    return;
                }
                // Added last so it is painted on top of the red lines.
                items.Add(new LineItem((int)Math.Round(pbX), Color.Lime, 0, -1));
            }

            if (items.Count == 0)
            {
                DisposeOverlay();
                return;
            }

            if (overlay != null)
            {
                overlay.SetItems(items);   // reuse the window: no flicker while typing
                return;
            }

            // x / y values are relative to the top-left of the primary screen.
            overlay = new HairlineOverlay(Screen.PrimaryScreen.Bounds, items);
            overlay.Show(); // does not steal focus
        }

        // Called on every keystroke in Pb X. While the Pb X toggle is on, move the lines
        // immediately; half-typed or invalid values are silently ignored.
        private void OnPbXInputChanged()
        {
            if (!chkPbX.Checked)
                return;

            double value;
            string raw = entries["ov_pbx"].Text.Trim().Replace(',', '.');
            if (!double.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out value))
                return;

            quiet = true;
            try { Redraw(); }
            finally { quiet = false; }
        }

        private void DisposeOverlay()
        {
            if (overlay != null)
            {
                overlay.Close();
                overlay.Dispose();
                overlay = null;
            }
        }
    }
}
