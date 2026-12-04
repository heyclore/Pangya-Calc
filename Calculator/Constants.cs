using System;

namespace ShotCalculator
{
    // ---------------------------------------------------------------------
    // Constants & enums
    // ---------------------------------------------------------------------
    internal static class K
    {
        public const double DesvioScalePangyaToYard = 0.3125 / 1.5;

        public const double C_00D046A8 = -1.0;
        public const double C_00D00190 = 0.75;
        public const double C_00D083A0 = 0.02;     // step time
        public const double C_00D66CF8 = 3.0;
        public const double C_00D3D028 = 0.00008;  // Magnus / drag
        public const double C_00D1A888 = 12.566371;
        public const double C_00D3D210 = 25.132742;
        public const double C_00CFF040 = 0.1;
        public const double C_00D66CA0 = 0.5;
        public const double C_00D17908 = 0.349065847694874;
        public const double C_00D19B98 = 0.0698131695389748;
        public const double C_00D16758 = 0.01;

        public const double SlopeBreakToCurveSlope = 0.00875;
    }

    internal enum TypeDistance { Less10 = 0, Less15 = 1, Less28 = 2, Less58 = 3, BiggerOrEqual58 = 4 }
    internal enum ClubType { Wood = 0, Iron = 1, PW = 2, PT = 3 }
    internal enum ShotType { Dunk = 0, Tomahawk = 1, Spike = 2, Cobra = 3 }
}
