using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace ShotCalculator
{
    /// <summary>
    /// Full-screen, see-through, click-through window. Everything is transparent
    /// except the lines, which are painted as exactly 1px wide rectangles.
    /// </summary>
    internal class LineItem
    {
        public readonly int X;
        public readonly Color Color;
        public readonly int Top;
        public readonly int Length;   // -1 = full height of the screen

        public LineItem(int x, Color color, int top, int length)
        {
            X = x;
            Color = color;
            Top = top;
            Length = length;
        }
    }

    internal class HairlineOverlay : Form
    {
        private const int WS_EX_TRANSPARENT = 0x20;       // mouse clicks pass through
        private const int WS_EX_TOOLWINDOW  = 0x80;       // hide from Alt-Tab
        private const int WS_EX_NOACTIVATE  = 0x08000000;

        private List<LineItem> items;

        public HairlineOverlay(Rectangle bounds, List<LineItem> items)
        {
            this.items = items;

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

        public void SetItems(List<LineItem> newItems)
        {
            items = newItems;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            foreach (LineItem item in items)
            {
                int top = item.Length < 0 ? 0 : item.Top;
                int length = item.Length < 0 ? ClientSize.Height : item.Length;
                using (SolidBrush brush = new SolidBrush(item.Color))
                    e.Graphics.FillRectangle(brush, item.X, top, 1, length);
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
