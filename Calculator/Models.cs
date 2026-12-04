using System;

namespace ShotCalculator
{
    internal class PowerOptions
    {
        public double Auxpart;     // Ring Power
        public double Mascot;      // Mascot Power
        public double Card;        // Card Power
        public double PsAuxpart;
        public double PsMascot;
        public double PsCard;      // Card Power Shot Power

        public double Total(int option)
        {
            double pwr = Auxpart + Mascot + Card;
            if (option == 1 || option == 2 || option == 3)
                pwr += PsAuxpart + PsMascot + PsCard;
            return pwr;
        }
    }

    internal class PlayerPower
    {
        public double Pwr = 31.0;
        public PowerOptions Options = new PowerOptions();
    }

    internal class Wind
    {
        public double Speed;
        public double Degree;

        public Wind(double speed, double degree) { Speed = speed; Degree = degree; }

        public Vector3D GetWind()
        {
            double rad = Degree * Math.PI / 180.0;
            return new Vector3D(Speed * Math.Sin(rad) * -1.0, 0.0, Speed * Math.Cos(rad));
        }
    }

    internal class ShotOptions
    {
        public double Distance;
        public double PercentShot = 1.0;
        public double Ground;
        public double MiraRad;
        public double SlopeMiraRad;
        public double Spin;
        public double Curva;
        public Vector3D Position = new Vector3D(0.0, 0.0, 0.0);
        public ShotType Shot;
        public int Ps;
        public PlayerPower Power;
    }

    internal class DegreeValues
    {
        public double Cos, Rad, Sin, C, V10, V14, NegSin, NegRad, Cos2, V24, V28, V2C;
    }

    internal class Mat
    {
        public Vector3D V1, V2, V3, V4;
    }
}
