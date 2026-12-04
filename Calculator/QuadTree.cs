using System;

namespace ShotCalculator
{
    // ---------------------------------------------------------------------
    // Trajectory simulation
    // ---------------------------------------------------------------------
    internal class QuadTree
    {
        public Ball Ball = new Ball();
        public Club Club = new Club();
        public Wind Wind = new Wind(0.0, 0.0);

        public double GravityFactor = 1.0;
        public double Gravity = 34.295295715332;

        private Vector3D vect21D8 = new Vector3D(0.0, 0.0, 0.0);
        private Vector3D ballPositionInit = new Vector3D(0.0, 0.0, 0.0);
        private double powerRangeShot = 0.0;

        private ShotType shot = ShotType.Dunk;
        private double powerFactorShot = 0.0;
        private double percentShotSqrt = 0.0;
        private int spikeInit = -1;
        private int spikeMed = -1;
        private double powerFactor = 0.0;
        private int cobraInit = -1;

        private double GetGravity() { return Gravity * GravityFactor; }

        public void InitShot(Ball ball, Club club, Wind wind, ShotOptions o, Func<double> rng)
        {
            Ball = ball;
            Club = club;
            Wind = wind;

            shot = o.Shot;
            spikeInit = -1;
            spikeMed = -1;
            cobraInit = -1;

            Ball.Position = o.Position.Clone();
            ballPositionInit = o.Position.Clone();

            Club.TypeDistance = SmartCalculator.CalculeTypeDistance(o.Distance);
            Ball.MaxHeight = Ball.Position.Y;
            Ball.Count = 0;
            Ball.NumMaxHeight = -1;

            PlayerPower cfg = o.Power;
            double pwr = Club.GetPower(cfg.Options, cfg.Pwr, o.Ps, o.Spin);
            powerRangeShot = Club.GetRange(cfg.Options, cfg.Pwr, o.Ps);
            powerFactor = pwr;

            double percentSqrt = Math.Sqrt(o.PercentShot);
            pwr *= percentSqrt;

            if (shot == ShotType.Tomahawk || shot == ShotType.Spike)
                pwr *= 1.3;
            else
                pwr *= 1.0;

            pwr *= Math.Sqrt(o.Ground * 0.01);

            powerFactorShot = pwr;
            percentShotSqrt = percentSqrt;

            Ball.Curva = o.Curva;
            Ball.Spin = o.Spin;

            DegreeValues value1 = GetValuesDegree(o.MiraRad + (0.0 - (Ball.Curva * K.C_00D17908)), 1);
            double degRad = Club.TypeDistance == TypeDistance.BiggerOrEqual58
                ? Club.GetDregRad()
                : Club.GetDregRad() + (Ball.Spin * K.C_00D19B98);
            DegreeValues value2 = GetValuesDegree(degRad, 0);

            double randVal = rng();
            Ball.Curva -= GetSlope(o.MiraRad - o.SlopeMiraRad, randVal);

            pwr *= (Math.Abs(Ball.Curva) * 0.1) + 1.0;

            Vector3D vectA = new Vector3D(value2.NegSin, value2.NegRad, value2.Cos2);
            vectA.MultiplyScalar(pwr);

            Vector3D v1 = new Vector3D(value1.Cos, value1.Rad, value1.Sin);
            Vector3D v2 = new Vector3D(value1.C, value1.V10, value1.V14);
            Vector3D v3 = new Vector3D(value1.NegSin, value1.NegRad, value1.Cos2);
            Vector3D v4 = new Vector3D(value1.V24, value1.V28, value1.V2C);

            Ball.Velocity.X = v2.X * vectA.Y + vectA.X * v1.X + v3.X * vectA.Z + v4.X;
            Ball.Velocity.Y = v1.Y * vectA.X + v2.Y * vectA.Y + v3.Y * vectA.Z + v4.Y;
            Ball.Velocity.Z = v1.Z * vectA.X + v2.Z * vectA.Y + v3.Z * vectA.Z + v4.Z;

            Ball.RotationCurve = Ball.Curva * o.PercentShot;
            Ball.RotationSpin = Club.TypeDistance == TypeDistance.BiggerOrEqual58
                ? (Club.GetPower2(cfg.Options, cfg.Pwr, o.Ps) * o.PercentShot) * o.PercentShot
                : 0.0;

            Ball.Ball48 = Ball.Ball44;
        }

        private static Mat ValuesDegreeToMatrix(DegreeValues v)
        {
            Mat m = new Mat();
            m.V1 = new Vector3D(v.Cos, v.Rad, v.Sin);
            m.V2 = new Vector3D(v.C, v.V10, v.V14);
            m.V3 = new Vector3D(v.NegSin, v.NegRad, v.Cos2);
            m.V4 = new Vector3D(v.V24, v.V28, v.V2C);
            return m;
        }

        private static Vector3D Row(Vector3D a, Mat m)
        {
            return new Vector3D(
                a.X * m.V1.X + a.Y * m.V2.X + a.Z * m.V3.X,
                a.X * m.V1.Y + a.Y * m.V2.Y + a.Z * m.V3.Y,
                a.X * m.V1.Z + a.Y * m.V2.Z + a.Z * m.V3.Z);
        }

        private static Mat ApplyMatrix(Mat m1, Mat m2)
        {
            Mat r = new Mat();
            r.V1 = Row(m1.V1, m2);
            r.V2 = Row(m1.V2, m2);
            r.V3 = Row(m1.V3, m2);
            r.V4 = Row(m1.V4, m2).Add(m2.V4);
            return r;
        }

        private double GetSlope(double mira, double lineBall)
        {
            Vector3D cross = Ball.Slope.Clone().Cross(SmartCalculator.VectSlope);

            Mat slopeMatrix = new Mat();
            slopeMatrix.V1 = cross.Clone().Normalize();
            slopeMatrix.V2 = Ball.Slope.Clone();
            slopeMatrix.V3 = cross.Clone().Cross(Ball.Slope).Normalize();
            slopeMatrix.V4 = new Vector3D(0.0, 0.0, 0.0);

            DegreeValues value1 = GetValuesDegree(mira * -1.0, 1);
            DegreeValues value2 = GetValuesDegree(lineBall * -2.0, 1);

            Mat m1 = ApplyMatrix(ValuesDegreeToMatrix(value2), slopeMatrix);
            Mat m2 = ApplyMatrix(m1, ValuesDegreeToMatrix(value1));

            return m2.V2.X * K.C_00D66CA0;
        }

        private static DegreeValues GetValuesDegree(double degree, int option)
        {
            DegreeValues d = new DegreeValues();
            double c = Math.Cos(degree);
            double s = Math.Sin(degree);

            if (option == 0)
            {
                d.Cos = 1.0; d.Rad = 0.0; d.Sin = 0.0;
                d.C = 0.0; d.V10 = c; d.V14 = -s;
                d.NegSin = 0.0; d.NegRad = s; d.Cos2 = c;
            }
            else if (option == 1)
            {
                d.Cos = c; d.Rad = 0.0; d.Sin = s;
                d.C = 0.0; d.V10 = 1.0; d.V14 = 0.0;
                d.NegSin = -s; d.NegRad = 0.0; d.Cos2 = c;
            }
            return d;
        }

        public void BallProcess(double steptime, double? final)
        {
            BounceProcess(steptime, final);

            if (shot == ShotType.Cobra && cobraInit < 0)
            {
                if (percentShotSqrt < Math.Sqrt(0.8))
                    percentShotSqrt = Math.Sqrt(0.8);

                if (Ball.Count == 0)
                {
                    Ball.Velocity.Y = 0.0;
                    Ball.Velocity.Normalize().MultiplyScalar(powerFactorShot);
                }

                double diff = Ball.Position.Clone().Sub(ballPositionInit).Length();
                double cobraInitUp = ((powerRangeShot * percentShotSqrt) - 100.0) * 3.2;

                if (diff >= cobraInitUp)
                {
                    double powerMultiply = 0.0;
                    if (Club.Type == ClubType.Wood)
                    {
                        if (Club.PowerBase == 230.0) powerMultiply = 74.0;
                        else if (Club.PowerBase == 210.0) powerMultiply = 76.0;
                        else if (Club.PowerBase == 190.0) powerMultiply = 80.0;
                    }

                    cobraInit = Ball.Count;
                    Ball.Velocity.Normalize().MultiplyScalar(powerMultiply).MultiplyScalar(percentShotSqrt);
                    Ball.RotationSpin = 2.5;
                }
            }
            else
            {
                if (spikeInit < 0 && cobraInit < 0 && Club.TypeDistance == TypeDistance.BiggerOrEqual58)
                {
                    Ball.RotationSpin -= (K.C_00D66CA0 - (Ball.Spin * K.C_00CFF040)) * K.C_00D083A0;
                }
                else if ((shot == ShotType.Spike && spikeInit >= 0) || (shot == ShotType.Cobra && cobraInit >= 0))
                {
                    Ball.RotationSpin -= K.C_00D083A0;
                }

                if (shot == ShotType.Spike && Ball.Count == 0)
                {
                    Ball.Velocity.Y = 0.0;
                    Ball.Velocity.Normalize().MultiplyScalar(powerFactorShot);
                    Ball.Velocity.Normalize().MultiplyScalar(72.5).MultiplyScalar(percentShotSqrt * 2.0);
                    Ball.RotationSpin = 3.1;
                    spikeInit = Ball.Count;
                }

                if (shot == ShotType.Spike
                    && Ball.NumMaxHeight >= 0
                    && (Ball.NumMaxHeight + 0x3C) < Ball.Count
                    && spikeMed < 0)
                {
                    spikeMed = Ball.Count;

                    if (Club.Type == ClubType.Wood)
                    {
                        double pf = powerFactor * percentShotSqrt;
                        double newPower;

                        if (Club.PowerBase == 230.0)
                        {
                            newPower = 344.0;
                            if (pf < 344.0) newPower -= pf; else newPower = 0.0;
                            newPower = newPower / 112.0 * 21.5;
                            Ball.Velocity.Y = -8.0 - newPower;
                        }
                        else if (Club.PowerBase == 210.0)
                        {
                            newPower = 306.0;
                            if (pf < 306.0) newPower -= pf; else newPower = 0.0;
                            newPower = newPower / 105.0 * 20.5;
                            Ball.Velocity.Y = -10.3 - newPower;
                        }
                        else if (Club.PowerBase == 190.0)
                        {
                            newPower = 273.0;
                            if (pf < 273.0) newPower -= pf; else newPower = 0.0;
                            newPower = newPower / 100.0 * 20.2;
                            Ball.Velocity.Y = -10.8 - newPower;
                        }
                    }

                    Ball.Velocity.MultiplyScalar(percentShotSqrt * 7.0);
                    Ball.RotationSpin = Ball.Spin;
                }
            }

            if (Ball.Velocity.Y < 0 && Ball.NumMaxHeight < 0)
            {
                Ball.MaxAltura = Ball.Position.Y;
                Ball.NumMaxHeight = Ball.Count;
            }

            Ball.Count += 1;
        }

        private void BounceProcess(double steptime, double? final)
        {
            if (shot == ShotType.Spike
                && Ball.NumMaxHeight >= 0
                && (Ball.NumMaxHeight + 0x3C) > Ball.Count)
            {
                return;
            }

            Vector3D accell = ApplyForce();
            Vector3D other = accell.Clone();
            other.DivideScalar(Ball.Mass).MultiplyScalar(steptime);
            Ball.Velocity.Add(other);

            if (Ball.NumMaxHeight == -1)
            {
                Vector3D tmp = vect21D8.Clone().DivideScalar(Ball.Mass).MultiplyScalar(steptime);
                Ball.Velocity.Add(tmp);
            }

            Ball.Ball2C += Ball.RotationCurve * K.C_00D1A888 * steptime;
            Ball.Ball30 += Ball.RotationSpin * K.C_00D3D210 * steptime;

            double dt = final.HasValue ? final.Value : steptime;
            Ball.Position.Add(Ball.Velocity.Clone().MultiplyScalar(dt));
        }

        private Vector3D ApplyForce()
        {
            Vector3D ret = new Vector3D(0.0, 0.0, 0.0);

            if (Ball.RotationCurve != 0)
            {
                Vector3D vectorb = new Vector3D(Ball.Velocity.Z * K.C_00D046A8, 0.0, Ball.Velocity.X);
                vectorb.Normalize();
                if (cobraInit < 0 || spikeInit < 0)
                    vectorb.MultiplyScalar(K.C_00D00190 * Ball.RotationCurve * Club.RotationCurve);
                ret.Add(vectorb);
            }

            if (shot == ShotType.Spike && spikeInit < 0)
                return new Vector3D(0.0, 0.0, 0.0);
            if (shot == ShotType.Cobra && cobraInit < 0)
                return ret;

            Vector3D windVect = Wind.GetWind();
            windVect.MultiplyScalar(shot == ShotType.Spike ? K.C_00D16758 : K.C_00D083A0);
            ret.Add(windVect);

            ret.Y = ret.Y - (GetGravity() * Ball.Mass);

            if (Ball.RotationSpin != 0)
                ret.Y = ret.Y + (Club.RotationSpin * K.C_00D66CF8 * Ball.RotationSpin);

            Vector3D vel = Ball.Velocity.Clone();
            vel.MultiplyScalar(vel.Length() * K.C_00D3D028);
            ret.Sub(vel);

            return ret;
        }
    }
}
