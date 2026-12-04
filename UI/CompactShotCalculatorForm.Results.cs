using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace ShotCalculator
{
    public partial class CompactShotCalculatorForm
    {
        private void BuildGrid()
        {
            grid.Dock = DockStyle.Fill;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.ReadOnly = true;
            grid.RowHeadersVisible = false;
            grid.MultiSelect = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersHeight = 20;
            grid.RowTemplate.Height = 18;
            grid.BackgroundColor = SystemColors.Window;
            grid.BorderStyle = BorderStyle.None;
            grid.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            string[] headers = new string[] { "Shot", "Club", "PS", "Pwr%", "Range", "PB Aim" };
            float[] weights = new float[] { 24f, 13f, 12f, 17f, 17f, 20f };
            for (int i = 0; i < headers.Length; i++)
            {
                DataGridViewTextBoxColumn col = new DataGridViewTextBoxColumn();
                col.HeaderText = headers[i];
                col.FillWeight = weights[i];
                col.MinimumWidth = 30;
                col.SortMode = DataGridViewColumnSortMode.NotSortable;
                grid.Columns.Add(col);
            }
            grid.SelectionChanged += OnResultSelect;
            grid.CellClick += OnResultClick;
        }

        // Clicking any result row uses its PB Aim as the spacing value and runs the red lines.
        private void OnResultClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;   // header click

            object tag = grid.Rows[e.RowIndex].Tag;
            if (!(tag is double))
                return;

            double value = (double)tag;
            if (PbFraction(value) == 0.0)
                return;   // 0 (or negative): do not trigger Run, keep the last valid value

            pbAim = value;
            hasPbAim = true;
            OnRun();
        }

        private void OnResultSelect(object sender, EventArgs e)
        {
            if (grid.SelectedRows.Count == 0) return;
            DataGridViewCellCollection c = grid.SelectedRows[0].Cells;
            Debug.WriteLine(string.Format("Selected: {0} | {1} | {2} -> {3}, {4}, {5}",
                c[0].Value, c[1].Value, c[2].Value, c[3].Value, c[4].Value, c[5].Value));
        }

        private Dictionary<string, double> GetFloatValues()
        {
            Dictionary<string, double> values = new Dictionary<string, double>();
            foreach (KeyValuePair<string, TextBox> kv in entries)
            {
                if (kv.Key.StartsWith("ov_"))
                    continue;   // overlay inputs are not shot-calculator values

                string raw = kv.Value.Text.Trim();
                if (raw.Length == 0)
                    throw new FormatException(string.Format("'{0}' cannot be empty.", kv.Key));

                double d;
                if (!double.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out d))
                    throw new FormatException(string.Format("'{0}' must be a valid float (got '{1}').", kv.Key, raw));

                values[kv.Key] = d;
            }
            return values;
        }

        private void OnCalculate()
        {
            List<ShotResult> shots;
            try
            {
                Dictionary<string, double> v = GetFloatValues();
                shots = SmartCalculator.CalculateShots(
                    v["width"], v["height"], v["smart_dev_limit"], autoFitCheck.Checked,
                    v["power"], v["ring_power"], v["card_power"], v["mascot_power"], v["card_ps_power"],
                    v["calc_distance"], v["calc_height"], v["calc_wind"], v["calc_degree"],
                    v["calc_ground"], v["calc_spin"], v["calc_curve"], v["calc_slope_break"]);
            }
            catch (FormatException ex)
            {
                MessageBox.Show(ex.Message, "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            grid.Rows.Clear();
            hasPbAim = false;   // the old value no longer matches any row

            if (shots == null || shots.Count == 0)
            {
                // Indicator row instead of a popup. It has no PB Aim attached, so clicking it does nothing.
                int emptyIndex = grid.Rows.Add("No result", "-", "-", "-", "-", "-");
                DataGridViewRow emptyRow = grid.Rows[emptyIndex];
                emptyRow.DefaultCellStyle.ForeColor = Color.Gray;
                emptyRow.DefaultCellStyle.Font = italicFont;
                emptyRow.DefaultCellStyle.SelectionForeColor = Color.Gray;
                emptyRow.DefaultCellStyle.SelectionBackColor = SystemColors.Window;   // never looks selected
                grid.ClearSelection();
                return;
            }

            CultureInfo ci = CultureInfo.InvariantCulture;
            foreach (ShotResult s in shots)
            {
                int rowIndex = grid.Rows.Add(
                    s.Shot,
                    s.Club,
                    s.Ps.ToString(ci) + "PS",
                    s.PowerPct.ToString("F1", ci) + "%",
                    s.RangeYards.ToString("F1", ci) + "y",
                    s.PbAim.ToString("F2", ci));
                grid.Rows[rowIndex].Tag = s.PbAim;
            }
            grid.ClearSelection();
        }
    }
}
