using System;

namespace ShotCalculator
{
    internal class Ball
    {
        public Vector3D Position = new Vector3D(0.0, 0.0, 0.0);
        public Vector3D Slope = new Vector3D(0.0, 1.0, 0.0);
        public Vector3D Velocity = new Vector3D(0.0, 0.0, 0.0);

        public int StateProcess = 0;
        public double MaxHeight = 0.0;
        public double MaxAltura = 0.0;
        public int NumMaxHeight = -1;
        public int Count = 0;

        public double Ball28, Ball2C, Ball30, Ball3C, Ball40;

        public double Curva = 0.0;
        public double Spin = 0.0;
        public double RotationCurve = 0.0;
        public double RotationSpin = 0.0;

        public int Ball44 = 0, Ball48 = 0, Ball70 = -1, Ball90 = 0, BallBC = 0, BallC4 = 0, BallC8 = 0;

        public double Mass = 0.045926999;
        public double Diametro = 0.14698039;

        // Note: like the original, rotation_curve / rotation_spin are NOT copied.
        public void Copy(Ball o)
        {
            Position = o.Position.Clone();
            Slope = o.Slope.Clone();
            Velocity = o.Velocity.Clone();
            StateProcess = o.StateProcess;
            MaxHeight = o.MaxHeight;
            MaxAltura = o.MaxAltura;
            Spin = o.Spin;
            Curva = o.Curva;
            Count = o.Count;
            NumMaxHeight = o.NumMaxHeight;
            Ball28 = o.Ball28;
            Ball2C = o.Ball2C;
            Ball30 = o.Ball30;
            Ball3C = o.Ball3C;
            Ball40 = o.Ball40;
            Ball44 = o.Ball44;
            Ball48 = o.Ball48;
            Ball70 = o.Ball70;
            Ball90 = o.Ball90;
            BallBC = o.BallBC;
            BallC4 = o.BallC4;
            BallC8 = o.BallC8;
        }
    }
}
