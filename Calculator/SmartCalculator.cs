using System;
using System.Collections.Generic;

// Port of smart_calculator.py (Pangya oblique launch physics & shot solver).
// C# 5 compatible.

namespace ShotCalculator
{
    // ---------------------------------------------------------------------
    // Public API
    // ---------------------------------------------------------------------
    internal class FoundPower
    {
        public double Power = -1.0;
        public double Desvio = 0.0;
        public double PowerRange = 0.0;
    }

    public static class SmartCalculator
    {
        internal static readonly Vector3D VectSlope = new Vector3D(0.0, 0.0, 1.0);

        private static readonly Random DefaultRandom = new Random();

        internal static readonly string[] ClubInfoEnum = new string[]
        {
            "_1W", "_2W", "_3W",
            "_2I", "_3I", "_4I", "_5I", "_6I", "_7I", "_8I", "_9I",
            "PW", "SW", "PT1", "PT2"
        };

        internal static readonly Dictionary<string, ClubInfo> ClubInfoTable = new Dictionary<string, ClubInfo>
        {
            { "_1W", new ClubInfo(ClubType.Wood, 0.55, 1.61, 236.0, 10.0, 230.0) },
            { "_2W", new ClubInfo(ClubType.Wood, 0.50, 1.41, 204.0, 13.0, 210.0) },
            { "_3W", new ClubInfo(ClubType.Wood, 0.45, 1.26, 176.0, 16.0, 190.0) },
            { "_2I", new ClubInfo(ClubType.Iron, 0.45, 1.07, 161.0, 20.0, 180.0) },
            { "_3I", new ClubInfo(ClubType.Iron, 0.45, 0.95, 149.0, 24.0, 170.0) },
            { "_4I", new ClubInfo(ClubType.Iron, 0.45, 0.83, 139.0, 28.0, 160.0) },
            { "_5I", new ClubInfo(ClubType.Iron, 0.45, 0.73, 131.0, 32.0, 150.0) },
            { "_6I", new ClubInfo(ClubType.Iron, 0.41, 0.67, 124.0, 36.0, 140.0) },
            { "_7I", new ClubInfo(ClubType.Iron, 0.36, 0.61, 118.0, 40.0, 130.0) },
            { "_8I", new ClubInfo(ClubType.Iron, 0.30, 0.57, 114.0, 44.0, 120.0) },
            { "_9I", new ClubInfo(ClubType.Iron, 0.25, 0.53, 110.0, 48.0, 110.0) },
            { "PW",  new ClubInfo(ClubType.PW,   0.18, 0.49, 107.0, 52.0, 100.0) },
            { "SW",  new ClubInfo(ClubType.PW,   0.17, 0.42, 93.0,  56.0, 80.0) },
            { "PT1", new ClubInfo(ClubType.PT,   0.00, 0.00, 30.0,  0.00, 20.0) },
            { "PT2", new ClubInfo(ClubType.PT,   0.00, 0.00, 21.0,  0.00, 10.0) }
        };

        internal static double GetPowerShotFactory(int ps)
        {
            if (ps == 1) return 10.0;
            if (ps == 2) return 20.0;
            if (ps == 3) return 15.0;
            return 0.0;
        }

        internal static TypeDistance CalculeTypeDistance(double distance)
        {
            if (distance >= 58.0) return TypeDistance.BiggerOrEqual58;
            if (distance < 10.0) return TypeDistance.Less10;
            if (distance < 15.0) return TypeDistance.Less15;
            if (distance < 28.0) return TypeDistance.Less28;
            return TypeDistance.Less58;
        }

        // -----------------------------------------------------------------
        // Power solver
        // -----------------------------------------------------------------
        private static FoundPower FindPower(
            PlayerPower powerPlayer, ClubInfo clubInfo, ShotType shot, int powerShot,
            double distancia, double altura, double vento, double angulo, double terreno,
            double spin, double curva, double slope, Vector3D slopeVec,
            double? mira, double? percent, Func<double> rng)
        {
            double alturaColision = altura * 1.094 * 3.2;
            double distanciaScale = distancia * 3.2;
            Ball vball = new Ball();
            Club vclub = new Club();

            if (clubInfo != null)
                vclub.Init(clubInfo);

            vclub.TypeDistance = CalculeTypeDistance(distancia);

            double slopeMiraRad = 0.0;
            if (slopeVec != null)
            {
                slopeMiraRad = slopeVec.Y;
                vball.Slope = slopeVec.Clone();
                vball.Slope.Y = 1.0;
            }
            else
            {
                vball.Slope = new Vector3D(slope * K.SlopeBreakToCurveSlope * -1.0, 1.0, 0.0);
            }

            double margin = 0.05;
            int limitChecking = 1000;
            int count = 0;
            bool isFind = false;
            FoundPower found = new FoundPower();

            Wind vwind = new Wind(vento, angulo);

            PlayerPower resolved = powerPlayer;
            if (resolved == null)
            {
                resolved = new PlayerPower();
                resolved.Pwr = 31.0;
                resolved.Options.Mascot = 4.0;
                resolved.Options.Card = 4.0;
                resolved.Options.PsCard = 8.0;
            }

            ShotOptions options = new ShotOptions();
            options.Distance = distancia;
            options.PercentShot = percent.HasValue ? percent.Value : 1.0;
            options.Ground = terreno;
            options.MiraRad = mira.HasValue ? mira.Value : 0.0;
            options.SlopeMiraRad = slopeMiraRad;
            options.Spin = spin / 30.0;
            options.Curva = curva / 30.0;
            options.Position = new Vector3D(0.0, 0.0, 0.0);
            options.Shot = shot;
            options.Ps = powerShot;
            options.Power = resolved;

            double powerRange = vclub.GetRange(resolved.Options, resolved.Pwr, options.Ps);

            QuadTree qt = new QuadTree();
            int lado = 0;
            double feed = 0.00006;

            while (!isFind && count < limitChecking)
            {
                count++;

                if (options.PercentShot > 1.3)
                    options.PercentShot = 1.3;
                else if (options.PercentShot < 0.0)
                    options.PercentShot = 0.1;

                qt.InitShot(vball, vclub, vwind, options, rng);
                double ret = FindAlturaColision(qt, vball, alturaColision, distanciaScale, margin);

                if (ret == 0.0)
                {
                    isFind = true;
                }
                else
                {
                    if (options.PercentShot == 1.3 && ret > 0) break;
                    if (options.PercentShot == 0.1 && ret < 0) break;

                    if (lado == 0)
                    {
                        lado = ret < 0 ? -1 : 1;
                    }
                    else if ((ret < 0 && lado == 1) || (ret > 0 && lado == -1))
                    {
                        feed *= 0.5;
                    }

                    options.PercentShot += ret * feed;
                }
            }

            if (isFind)
            {
                found.Power = options.PercentShot;
                found.Desvio = (vball.Position.X +
                    (options.Position.X + (Math.Tan(options.MiraRad) * distanciaScale)))
                    * K.DesvioScalePangyaToYard;
                found.PowerRange = powerRange;
            }

            return found;
        }

        private static double FindAlturaColision(QuadTree qt, Ball vball, double targetY,
                                                 double distanciaScale, double margin)
        {
            int stepCount = 0;
            Ball copyBall = new Ball();

            while (true)
            {
                copyBall.Copy(vball);
                qt.BallProcess(K.C_00D083A0, null);
                if (!((vball.Position.Y > targetY || vball.NumMaxHeight == -1) && stepCount < 3000))
                    break;
                stepCount++;
            }

            double denom = vball.Position.Y - copyBall.Position.Y;
            double lastStep = denom != 0 ? Math.Abs((targetY - copyBall.Position.Y) / denom) : 0.0;

            vball.Copy(copyBall);
            qt.BallProcess(K.C_00D083A0, K.C_00D083A0 * lastStep);

            if (Math.Abs(distanciaScale - vball.Position.Z) <= margin)
                return 0.0;
            return distanciaScale - vball.Position.Z;
        }

        // -----------------------------------------------------------------
        // Entry point (same parameter order as the Python version)
        // -----------------------------------------------------------------
        public static List<ShotResult> CalculateShots(
            double width, double height, double smartDevLimit, bool autoFit,
            double power, double ringPower, double cardPower, double mascotPower, double cardPsPower,
            double distance, double elevation, double wind, double degree,
            double ground, double spin, double curve, double slopeBreak,
            Func<double> rng = null)
        {
            if (rng == null)
                rng = delegate { return DefaultRandom.NextDouble(); };

            if (ground == 0.0)
                ground = 100.0;

            double adjustedDegree = 180.0 - degree;

            PlayerPower player = new PlayerPower();
            player.Pwr = power;
            player.Options.Auxpart = ringPower;
            player.Options.Mascot = mascotPower;
            player.Options.Card = cardPower;
            player.Options.PsAuxpart = 0.0;
            player.Options.PsMascot = 0.0;
            player.Options.PsCard = cardPsPower;

            string[] shotNames = new string[] { "DUNK", "SPIKE", "TOMAHAWK" };
            ShotType[] shotEnums = new ShotType[] { ShotType.Dunk, ShotType.Spike, ShotType.Tomahawk };

            List<string> tomahawkClubs = new List<string>();
            foreach (string c in ClubInfoEnum)
                if (c != "PW" && c != "SW")
                    tomahawkClubs.Add(c);

            string[][] clubSets = new string[][]
            {
                new string[] { "_1W", "_2W", "_3W", "_6I" },
                new string[] { "_1W", "_2W", "_3W" },
                tomahawkClubs.ToArray()
            };
            int[][] psSets = new int[][]
            {
                new int[] { 0, 1, 2 },
                new int[] { 1, 2 },
                new int[] { 1, 2 }
            };

            List<ShotResult> results = new List<ShotResult>();

            for (int s = 0; s < shotNames.Length; s++)
            {
                string shotName = shotNames[s];

                foreach (string clubName in clubSets[s])
                {
                    ClubInfo clubInfo = ClubInfoTable[clubName];
                    bool isWood = clubName == "_1W" || clubName == "_2W" || clubName == "_3W";

                    foreach (int powerShot in psSets[s])
                    {
                        if (shotName == "TOMAHAWK" && powerShot == 2 && !isWood)
                            continue;

                        FoundPower f = FindPower(player, clubInfo, shotEnums[s], powerShot,
                            distance, elevation, wind, adjustedDegree, ground, spin, curve,
                            slopeBreak, null, null, null, rng);

                        // Refinement: re-solve aiming at the previous deviation, starting from
                        // the previous power, until the deviation settles (< 0.05 change).
                        // The last attempt becomes the final result.
                        if (f.Power != -1.0)
                        {
                            int guard = 0;   // safety cap (the Python has no limit)
                            while (guard < 100)
                            {
                                guard++;
                                FoundPower prev = f;
                                f = FindPower(player, clubInfo, shotEnums[s], powerShot,
                                    distance, elevation, wind, adjustedDegree, ground, spin, curve,
                                    slopeBreak, null,
                                    Math.Atan2(prev.Desvio * 1.5, distance), prev.Power, rng);

                                if (!(f.Power != -1.0
                                      && prev.Power != -1.0
                                      && Math.Abs(prev.Desvio - f.Desvio) >= 0.05))
                                    break;
                            }
                        }

                        if (f.Power == -1.0)
                            continue;

                        string clubLabel = clubName.TrimStart('_');
                        double pwrVal = f.Power;

                        if (shotName == "DUNK")
                        {
                            if (clubLabel == "6I" && powerShot != 0) continue;
                            if (clubLabel != "6I" && (pwrVal < 0.5 || pwrVal > 1.01)) continue;
                        }
                        else if (pwrVal < 0.79 || pwrVal > 1.01)
                        {
                            continue;
                        }

                        ShotResult r = new ShotResult();
                        r.Shot = shotName;
                        r.Club = clubLabel;
                        r.Ps = powerShot;
                        r.PowerPct = Math.Round(pwrVal * 100.0, 1);
                        r.RangeYards = Math.Round(f.PowerRange * pwrVal, 1);
                        r.PbAim = Math.Round(f.Desvio / -4.334, 2);
                        r.RawDesvio = f.Desvio;
                        results.Add(r);
                    }
                }
            }

            return results;
        }
    }
}
