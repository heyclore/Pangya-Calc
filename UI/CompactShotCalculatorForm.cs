using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace ShotCalculator
{
    public partial class CompactShotCalculatorForm : Form
    {
        private const int Cols = 3;       // label/entry pairs per row
        private const int CellW = 96;     // width of one pair
        private const int LabelW = 52;
        private const int EntryW = 40;
        private const int RowH = 22;
        private const int PadX = 4;

        private readonly Dictionary<string, TextBox> entries = new Dictionary<string, TextBox>();
        private readonly CheckBox autoFitCheck = new CheckBox();
        private readonly DataGridView grid = new DataGridView();
        private Font boldFont;
        private Font italicFont;

        // Vertical-line overlay feature (Pb X / Scale / Mark Y / Timeout / Mark len)
        private readonly CheckBox chkPbX = new CheckBox();
        private HairlineOverlay overlay;
        private bool showRed;          // true after Run, false after Clear
        private bool suppressToggle;   // avoids re-entrancy when chkPbX is changed in code
        private bool hasPbAim;         // true once a result row has been clicked
        private double pbAim;          // PB Aim of the last clicked result row
        private bool quiet;            // true during live updates: no error boxes, no focus changes

        // Protractor feature
        private readonly CheckBox chkProt = new CheckBox();
        private ProtractorOverlay protOverlay;
        private bool suppressProtToggle;   // avoids re-entrancy when chkProt is changed in code
        private readonly System.Windows.Forms.Timer redTimer = new System.Windows.Forms.Timer();

        public CompactShotCalculatorForm()
        {
            Font = new Font(SystemFonts.DefaultFont.FontFamily, 7.5f);
            boldFont = new Font(Font, FontStyle.Bold);
            italicFont = new Font(Font, FontStyle.Italic);

            Text = "Shot Calculator";
            ClientSize = new Size(PadX * 2 + CellW * Cols, 600);
            MinimumSize = new Size(Size.Width, 420);
            StartPosition = FormStartPosition.CenterScreen;

            // Added in this order so docking gives: inputs (top), button, grid (fill)
            BuildGrid();
            Controls.Add(grid);

            Button btn = new Button();
            btn.Text = "Calculate";
            btn.Dock = DockStyle.Top;
            btn.Height = 24;
            btn.Click += delegate { OnCalculate(); };
            Controls.Add(btn);
            AcceptButton = btn;

            Panel inputs = new Panel();
            inputs.Dock = DockStyle.Top;
            Controls.Add(inputs);

            int y = 2;
            AddGroup(inputs, "Helper", new string[][]
            {
                new string[] { "Pb X", "ov_pbx", "300" },          // center X of the line pair (px from left of screen)
                new string[] { "Scale", "ov_scale", "1" },         // multiplier
                new string[] { "Mark Y", "ov_marky", "400" },      // center Y of the red lines (px from top of screen)
                new string[] { "Timeout", "ov_timeout", "10" },    // seconds before the red lines clear (0 = never)
                new string[] { "Mark len", "ov_marklen", "100" }   // red line length in px
            }, false, ref y);

            // The toggle sits in the free cell at the end of the last row of the group.
            chkPbX.Appearance = Appearance.Button;
            chkPbX.TextAlign = ContentAlignment.MiddleCenter;
            chkPbX.Text = "Pb X toggle";
            chkPbX.SetBounds(PadX + CellW * 2, y - RowH - 2, CellW - 4, 20);
            chkPbX.CheckedChanged += delegate { if (!suppressToggle) Redraw(); };
            inputs.Controls.Add(chkPbX);
            entries["ov_pbx"].TextChanged += delegate { OnPbXInputChanged(); };

            // Protractor inputs + toggle, appended to the Helper section.
            AddCell(inputs, 0, y, "Prot X", "ov_px", "700");       // center X (px from left of screen)
            AddCell(inputs, 1, y, "Prot Y", "ov_py", "600");       // center Y (px from top of screen)
            AddCell(inputs, 2, y, "Prot len", "ov_plen", "200");   // total length of each line (px)
            y += RowH;

            chkProt.Appearance = Appearance.Button;
            chkProt.TextAlign = ContentAlignment.MiddleCenter;
            chkProt.Text = "Protractor";
            chkProt.SetBounds(PadX, y, CellW - 4, 20);
            chkProt.CheckedChanged += delegate { OnProtractorToggle(); };
            inputs.Controls.Add(chkProt);
            y += RowH + 2;

            // Live update while the protractor is on (set up after the defaults are in place).
            entries["ov_px"].TextChanged += delegate { OnProtractorInputChanged(); };
            entries["ov_py"].TextChanged += delegate { OnProtractorInputChanged(); };
            entries["ov_plen"].TextChanged += delegate { OnProtractorInputChanged(); };

            AddGroup(inputs, "Resolution / Smart", new string[][]
            {
                new string[] { "Width", "width", "0" },
                new string[] { "Height", "height", "0" },
                new string[] { "Smart dev", "smart_dev_limit", "0" }
            }, true, ref y);

            AddGroup(inputs, "Char stats", new string[][]
            {
                new string[] { "Power", "power", "66" },
                new string[] { "Ring Pwr", "ring_power", "10" },
                new string[] { "Card Pwr", "card_power", "3" },
                new string[] { "Mascot Pwr", "mascot_power", "0" },
                new string[] { "Card Shot", "card_ps_power", "8" }
            }, false, ref y);

            AddGroup(inputs, "Mycella", new string[][]
            {
                new string[] { "Degree", "mycella_degree", "0" },
                new string[] { "Align deg", "mycella_align_degree", "0" },
                new string[] { "Slope brk", "mycella_slope_break", "0" }
            }, false, ref y);

            Button mycellaBtn = new Button();
            mycellaBtn.Text = "Calculate Slope";
            mycellaBtn.SetBounds(PadX, y, CellW * 2 - 8, 20);
            mycellaBtn.Click += delegate { OnCalculateSlope(); };
            inputs.Controls.Add(mycellaBtn);
            y += RowH;

            AddGroup(inputs, "Calc", new string[][]
            {
                new string[] { "Distance", "calc_distance", "0" },
                new string[] { "Height", "calc_height", "0" },
                new string[] { "Wind", "calc_wind", "0" },
                new string[] { "Degree", "calc_degree", "0" },
                new string[] { "Ground", "calc_ground", "0" },
                new string[] { "Spin", "calc_spin", "7" },
                new string[] { "Curve", "calc_curve", "0" },
                new string[] { "Slope brk", "calc_slope_break", "0" }
            }, false, ref y);

            inputs.Height = y + 2;

            LoadSettings();   // setting.ini (next to the exe) overrides the defaults above

            redTimer.Tick += delegate
            {
                redTimer.Stop();
                showRed = false;   // only the red lines expire; the green line stays
                Redraw();
            };

            FormClosed += delegate { redTimer.Stop(); redTimer.Dispose(); DisposeOverlay(); DisposeProtOverlay(); };
        }

        // Header + fields laid out Cols per row. Optionally appends an "Auto fit" checkbox cell.
        private void AddGroup(Panel p, string title, string[][] items, bool withAutoFit, ref int y)
        {
            Label header = new Label();
            header.Text = title;
            header.Font = boldFont;
            header.SetBounds(PadX, y, CellW * Cols, 14);
            p.Controls.Add(header);
            y += 15;

            int total = items.Length + (withAutoFit ? 1 : 0);

            for (int i = 0; i < items.Length; i++)
            {
                int x = PadX + (i % Cols) * CellW;
                int rowY = y + (i / Cols) * RowH;

                Label lbl = new Label();
                lbl.Text = items[i][0] + ":";
                lbl.SetBounds(x, rowY + 3, LabelW, 14);

                TextBox tb = new TextBox();
                tb.Text = items[i][2];
                tb.SetBounds(x + LabelW, rowY, EntryW, 20);
                tb.Enter += delegate(object s, EventArgs e) { ((TextBox)s).SelectAll(); };

                p.Controls.Add(lbl);
                p.Controls.Add(tb);
                entries[items[i][1]] = tb;
            }

            if (withAutoFit)
            {
                int i = items.Length;
                int x = PadX + (i % Cols) * CellW;
                int rowY = y + (i / Cols) * RowH;

                Label lbl = new Label();
                lbl.Text = "Auto fit:";
                lbl.SetBounds(x, rowY + 3, LabelW, 14);

                autoFitCheck.SetBounds(x + LabelW, rowY + 1, 18, 18);

                p.Controls.Add(lbl);
                p.Controls.Add(autoFitCheck);
            }

            int rows = (total + Cols - 1) / Cols;
            y += rows * RowH + 2;
        }

        private double ParseEntry(string key)
        {
            string raw = entries[key].Text.Trim();
            if (raw.Length == 0)
                throw new FormatException(string.Format("'{0}' cannot be empty.", key));

            double d;
            if (!double.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out d))
                throw new FormatException(string.Format("'{0}' must be a valid float (got '{1}').", key, raw));
            return d;
        }

        private static double SlopeByResolution(double height, bool autoFit)
        {
            if (height < 480)
                return 1.0;

            double value = height / 480.0;
            if (!autoFit)
                value = value < 0 ? Math.Ceiling(value) : Math.Floor(value);
            if (value == 0)
                value = 1.0;
            return value;
        }

        // Mycella: fills Calc "Degree" and "Slope brk" from the Mycella inputs.
        private void OnCalculateSlope()
        {
            double shotDegree;
            double alignDegree;
            double slopeBreak;
            double height;

            try
            {
                shotDegree = ParseEntry("mycella_degree");
                alignDegree = ParseEntry("mycella_align_degree");
                slopeBreak = ParseEntry("mycella_slope_break");
                height = ParseEntry("height");
            }
            catch (FormatException ex)
            {
                MessageBox.Show(ex.Message, "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            double slopeReal = Math.Abs(Math.Cos(Math.Abs(Math.PI / 180.0 * (shotDegree - alignDegree)))) * slopeBreak;
            double adjusted = Math.Round(slopeReal / SlopeByResolution(height, autoFitCheck.Checked), 3);

            entries["calc_degree"].Text = shotDegree.ToString(CultureInfo.InvariantCulture);
            entries["calc_slope_break"].Text = adjusted.ToString("F3", CultureInfo.InvariantCulture);
        }

        // One label + entry placed in a given column / row (used to extend a section by hand).
        private void AddCell(Panel p, int col, int rowY, string label, string key, string def)
        {
            int x = PadX + col * CellW;

            Label lbl = new Label();
            lbl.Text = label + ":";
            lbl.SetBounds(x, rowY + 3, LabelW, 14);

            TextBox tb = new TextBox();
            tb.Text = def;
            tb.SetBounds(x + LabelW, rowY, EntryW, 20);
            tb.Enter += delegate(object s, EventArgs e) { ((TextBox)s).SelectAll(); };

            p.Controls.Add(lbl);
            p.Controls.Add(tb);
            entries[key] = tb;
        }
    }
}
