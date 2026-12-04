using System;

namespace ShotCalculator
{
    // ---------------------------------------------------------------------
    // Result type used by the UI
    // ---------------------------------------------------------------------
    public class ShotResult
    {
        public string Shot { get; set; }
        public string Club { get; set; }
        public int Ps { get; set; }
        public double PowerPct { get; set; }
        public double RangeYards { get; set; }
        public double PbAim { get; set; }
        public double RawDesvio { get; set; }
    }
}
