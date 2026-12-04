using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ShotCalculator
{
    /// <summary>
    /// Full-screen, see-through, click-through window that paints 18 crossing
    /// lines (every 10 degrees, 0..170) centered on a point. 0 degrees is
    /// vertical, angles go clockwise. Even steps (0, 20, 40...) are red,
    /// odd steps (10, 30, 50...) are green.
    /// </summary>
    internal class ProtractorOverlay : Form
    {
        private const int WS_EX_TRANSPARENT = 0x20;       // mouse clicks pass through
        private const int WS_EX_TOOLWINDOW  = 0x80;       // hide from Alt-Tab
        private const int WS_EX_NOACTIVATE  = 0x08000000;

        private const int LineCount = 18;
        private const double StepDeg = 10.0;

        private float cx, cy, len;

        public ProtractorOverlay(Rectangle bounds)
        {
            AutoScaleMode = AutoScaleMode.None;
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;
            TopMost = true;
            DoubleBuffered = true;
            BackColor = Color.Magenta;
            TransparencyKey = Color.Magenta; // magenta pixels become invisible
            Bounds = bounds;
        }

        public void SetParams(float cx, float cy, float len)
        {
            this.cx = cx;
            this.cy = cy;
            this.len = len;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.None;   // no anti-aliasing: clean 1px lines
            g.PixelOffsetMode = PixelOffsetMode.None;

            float half = len / 2f;

            using (Pen red = new Pen(Color.Red, 1f))
            using (Pen green = new Pen(Color.Lime, 1f))
            {
                for (int i = 0; i < LineCount; i++)
                {
                    double a = i * StepDeg * Math.PI / 180.0;
                    // 0 deg = straight up, clockwise (screen Y points down).
                    double dx = Math.Sin(a);
                    double dy = -Math.Cos(a);

                    int x1 = (int)Math.Round(cx - half * dx);
                    int y1 = (int)Math.Round(cy - half * dy);
                    int x2 = (int)Math.Round(cx + half * dx);
                    int y2 = (int)Math.Round(cy + half * dy);

                    g.DrawLine((i % 2 == 0) ? red : green, x1, y1, x2, y2);
                }
            }
        }

        protected override bool ShowWithoutActivation
        {
            get { return true; }
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= WS_EX_TRANSPARENT | WS_EX_TOOLWINDOW | WS_EX_NOACTIVATE;
                return cp;
            }
        }
    }
}
