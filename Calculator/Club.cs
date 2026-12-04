using System;

namespace ShotCalculator
{
    internal class ClubInfo
    {
        public readonly ClubType Type;
        public readonly double RotationSpin, RotationCurve, PowerFactor, Degree, PowerBase;

        public ClubInfo(ClubType type, double rotationSpin, double rotationCurve,
                        double powerFactor, double degree, double powerBase)
        {
            Type = type;
            RotationSpin = rotationSpin;
            RotationCurve = rotationCurve;
            PowerFactor = powerFactor;
            Degree = degree;
            PowerBase = powerBase;
        }
    }

    internal class Club
    {
        public ClubType Type = ClubType.Wood;
        public TypeDistance TypeDistance = TypeDistance.BiggerOrEqual58;
        public double RotationSpin = 0.55;
        public double RotationCurve = 1.61;
        public double PowerFactor = 236.0;
        public double Degree = 10.0;
        public double PowerBase = 230.0;

        public void Init(ClubInfo info)
        {
            Type = info.Type;
            RotationSpin = info.RotationSpin;
            RotationCurve = info.RotationCurve;
            PowerFactor = info.PowerFactor;
            Degree = info.Degree;
            PowerBase = info.PowerBase;
        }

        public double GetDregRad() { return Degree * Math.PI / 180.0; }

        private static double PowerByDegree(double degRad, double spn)
        {
            return 0.5 + ((0.5 * (degRad + (spn * K.C_00D19B98))) / (56.0 / 180.0 * Math.PI));
        }

        public double GetPower(PowerOptions extra, double pwrSlot, int ps, double spin)
        {
            double pwrjard = 0.0;
            double psf = SmartCalculator.GetPowerShotFactory(ps);

            if (Type == ClubType.Wood)
            {
                pwrjard = extra.Total(ps) + psf + ((pwrSlot - 15.0) * 2.0);
                pwrjard *= 1.5;
                pwrjard /= PowerBase;
                pwrjard += 1.0;
                pwrjard *= PowerFactor;
            }
            else if (Type == ClubType.Iron)
            {
                pwrjard = ((psf / PowerBase + 1.0) * PowerFactor)
                        + (extra.Total(ps) * PowerFactor * 1.3) / PowerBase;
            }
            else if (Type == ClubType.PW)
            {
                if (TypeDistance == TypeDistance.Less10 || TypeDistance == TypeDistance.Less15 ||
                    TypeDistance == TypeDistance.Less28)
                {
                    pwrjard = (PowerByDegree(GetDregRad(), spin) * (52.0 + (ps != 0 ? 28.0 : 0.0)))
                            + (extra.Total(ps) * PowerFactor) / PowerBase;
                }
                else if (TypeDistance == TypeDistance.Less58)
                {
                    pwrjard = (PowerByDegree(GetDregRad(), spin) * (80.0 + (ps != 0 ? 18.0 : 0.0)))
                            + (extra.Total(ps) * PowerFactor) / PowerBase;
                }
                else if (TypeDistance == TypeDistance.BiggerOrEqual58)
                {
                    pwrjard = ((psf / PowerBase + 1.0) * PowerFactor)
                            + (extra.Total(ps) * PowerFactor) / PowerBase;
                }
            }
            else if (Type == ClubType.PT)
            {
                pwrjard = PowerFactor;
            }

            return pwrjard;
        }

        public double GetPower2(PowerOptions extra, double pwrSlot, int ps)
        {
            double pwrjard = (extra.Auxpart + extra.Mascot + extra.Card) / 2.0 + (pwrSlot - 15.0);
            if (ps != 0)
                pwrjard += extra.PsCard / 2.0;
            pwrjard /= 170.0;
            return pwrjard + 1.5;
        }

        public double GetRange(PowerOptions extra, double pwrSlot, int ps)
        {
            double psf = SmartCalculator.GetPowerShotFactory(ps);
            double range = PowerBase + extra.Total(ps) + psf;

            if (Type == ClubType.Wood)
                range += (pwrSlot - 15.0) * 2.0;

            if (Type == ClubType.PW)
            {
                if (TypeDistance == TypeDistance.Less10 || TypeDistance == TypeDistance.Less15 ||
                    TypeDistance == TypeDistance.Less28)
                {
                    range = 30.0 + (ps != 0 ? 30.0 : 0.0) + extra.Total(ps);
                }
                else if (TypeDistance == TypeDistance.Less58)
                {
                    range = 60.0 + (ps != 0 ? 20.0 : 0.0) + extra.Total(ps);
                }
                else if (TypeDistance == TypeDistance.BiggerOrEqual58)
                {
                    range = PowerBase + extra.Total(ps) + psf;
                }
            }

            return range;
        }
    }
}
