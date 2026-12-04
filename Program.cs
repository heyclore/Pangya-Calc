using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace ShotCalculator
{
    internal static class Program
    {
        [DllImport("user32.dll")]
        private static extern bool SetProcessDPIAware();

        [STAThread]
        private static void Main()
        {
            // Must run before any window is created, so 1 px = 1 real screen pixel.
            SetProcessDPIAware();

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new CompactShotCalculatorForm());
        }
    }
}
