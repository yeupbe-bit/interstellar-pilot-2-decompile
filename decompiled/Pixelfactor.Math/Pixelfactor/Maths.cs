// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.Math.dll
// Namespace: Pixelfactor
// TypeDefIndex: 11694
// ============================================================================
namespace Pixelfactor
{
    public static class Maths
    {
        // ---- Methods ----

        // RVA: 0x21FE8D8 Offset: 0x21FE8D8
        public static float WrapValue(float value, float min, float max)
        {
            if (f1 >= f2) {
                x1 = min;
                x2 = max;
                goto L_21FE92C;
            }
            if (f0 < 0) {
                f8 = f2;
                f9 = f1;
                x0 = value;
                goto L_21FE900;
            }
            if (f0 < f2) goto L_21FE920;
            f8 = f2;
            f9 = f1;
            L_21FE900:
            t1 = fmodf((f0 - f9), (f8 - f9));
            if (t1 >= 0) {
                f0 = t1;
                goto L_21FE91C;
            }
            goto L_21FE920;
            L_21FE91C:
            L_21FE920:
            return x0;
            L_21FE92C:
            il2cpp_helper_0xB0E95C(typeof(System.ArgumentException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("Minimum value should be smaller than the maximum" /* string literal */);
            System.ArgumentException.ctor(x0, x0);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.Maths.WrapValue()));
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x21FE978 Offset: 0x21FE978
        public static double Lerp(double minTimeBeforeAsteroidRespawnLower, double minTimeBeforeAsteroidRespawnUpper, double asteroidRespawnTime)
        {
            if ((*(0x3B0C65F) & 1) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                x1 = minTimeBeforeAsteroidRespawnUpper;
                x2 = asteroidRespawnTime;
                x20 = &slot(typeof(System.Math));
                goto L_21FE9BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0C65F) = 1;
            f10 = f2;
            f8 = f0;
            f9 = f1;
            x20 = &slot(typeof(System.Math));
            L_21FE9BC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21FE9CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_21FE9CC:
            if (*(0x3B0C65E) != 0) goto L_21FE9F8;
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Math.ThrowMinMaxException<double>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0C65E) = 1;
            L_21FE9F8:
            return x0;
        }

        // RVA: 0x21FEA2C Offset: 0x21FEA2C
        public static float CalculateStoppingDistance(float spd, float deceleration)
        {
            return spd;
        }

        // RVA: 0x21FEA50 Offset: 0x21FEA50
        public static int WrapValue(int value, int min, int max)
        {
            if (cond_LE) {
                x1 = min;
                x2 = max;
                goto L_21FEA88;
            }
            if (cond_LT) {
                x0 = value;
                x8 = (max - min);
                x9 = (value - min);
                goto L_21FEA6C;
            }
            if (value >= max) {
                x8 = (max - min);
                x9 = (value - min);
                goto L_21FEA6C;
            }
            return value;
            L_21FEA6C:
            if ((((x9 - ((x9 / x8) * x8)) >> 31) & 1) != 0) {
                x8 = (x9 - ((x9 / x8) * x8));
                goto L_21FEA80;
            }
            return ((x9 - ((x9 / x8) * x8)) + min);
            L_21FEA80:
            return (x8 + max);
            L_21FEA88:
            local_-10 = x19;
            local_-8 = x30;
            il2cpp_helper_0xB0E95C(typeof(System.ArgumentException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("Minimum value should be smaller than the maximum" /* string literal */);
            System.ArgumentException.ctor(x0, x0);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.Maths.WrapValue()));
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x21FEAD8 Offset: 0x21FEAD8
        public static float ChangeValue(float current, float desired, float delta)
        {
            if (f3 <= f2) {
                x0 = current;
                goto L_21FEAF8;
            }
            if (f0 <= f1) goto L_21FEAF4;
            f1 = (f0 - f2);
            goto L_21FEAF8;
            L_21FEAF4:
            f1 = (f0 + f2);
            L_21FEAF8:
            return current;
        }

        // RVA: 0x21FEB00 Offset: 0x21FEB00
        public static Quaternion RandomYRotation()
        {
            t1 = UnityEngine.Random.get_value();
            return UnityEngine.Quaternion.Internal_FromEulerRad(0); // tail call
        }

        // RVA: 0x21FEB3C Offset: 0x21FEB3C
        public static Vector3 RandomBoxPosition(float width, float height, float length)
        {
            t1 = UnityEngine.Random.get_value();
            t2 = UnityEngine.Random.get_value();
            t3 = UnityEngine.Random.get_value();
            return x0;
        }

        // RVA: 0x21FEBB4 Offset: 0x21FEBB4
        public static float MaxComponent(ref Vector3 vector)
        {
            return vector;
        }

        // RVA: 0x21FEBD0 Offset: 0x21FEBD0
        public static float Sqr(float a)
        {
            return a;
        }

        // RVA: 0x21FEBD8 Offset: 0x21FEBD8
        public static Vector3 RandomXZDirection()
        {
            t1 = UnityEngine.Random.get_value();
            t2 = sincosf((sp + 12));
            return t2;
        }

        // RVA: 0x21FEC10 Offset: 0x21FEC10
        public static float Sine01(float val)
        {
            t1 = sinf(f0);
            return x0;
        }

        // RVA: 0x21FEC30 Offset: 0x21FEC30
        public static int RoundUpToInt(float val, int rounding)
        {
            if (*(0x3B0729D) != 0) {
                f8 = f0;
                f9 = (float)(val);
                x1 = rounding;
                x19 = val;
                goto L_21FEC68;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0729D) = 1;
            f8 = f0;
            f9 = (float)(val);
            L_21FEC68:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f8 = (f8 / f9);
                goto L_21FEC84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f8 = (f8 / f9);
            L_21FEC84:
            return ((((int)(f8)) == 0x7f800000 ? -0x80000000 : x9) * val);
        }

        // RVA: 0x21FECB4 Offset: 0x21FECB4
        public static int RoundToInt(float val, int rounding)
        {
            if (*(0x3B06C10) != 0) {
                f8 = f0;
                f9 = (float)(val);
                x1 = rounding;
                x19 = val;
                goto L_21FECEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06C10) = 1;
            f8 = f0;
            f9 = (float)(val);
            L_21FECEC:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f9 = (f8 / f9);
                x0 = typeof(System.Math);
                goto L_21FED08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f9 = (f8 / f9);
            L_21FED08:
            modf((sp + 0x18));
            if (f9 >= 0) {
                f8 = ((int)(f9));
                goto L_21FED38;
            }
            if (f0 != ?) {
                f1 = ?;
                f8 = ((int)(f9));
                goto L_21FED60;
            }
            f0 = local_18;
            f1 = ?;
            goto L_21FED4C;
            L_21FED38:
            if (f0 != ?) {
                f1 = ?;
                goto L_21FED6C;
            }
            f0 = local_18;
            f1 = ?;
            L_21FED4C:
            f0 = ((((int)(f0)) & 1) == 0 ? f0 : (f0 + f1));
            goto L_21FED74;
            L_21FED60:
            f0 = ((int)((f8 + f1)));
            goto L_21FED74;
            L_21FED6C:
            f0 = ((int)((f8 + f1)));
            L_21FED74:
            return ((f0 == 0x7ff0000000000000 ? -0x80000000 : ((int)(f0))) * val);
        }

        // RVA: 0x21FEDA0 Offset: 0x21FEDA0
        public static int RandomIntWithPower(int min, int max, float power)
        {
            UnityEngine.Random.get_value();
            t1 = powf(f0, f0);
            if (*(0x3B06C10) != 0) {
                f8 = (float)(min);
                f9 = (((float)(max) - (float)(min)) * (t1 >= 0 ? min(t1, ?) : 0));
                goto L_21FEE0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06C10) = 1;
            f8 = (float)(min);
            f9 = (((float)(max) - (float)(min)) * (t1 >= 0 ? min(t1, ?) : 0));
            L_21FEE0C:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f9 = (f9 + f8);
                x0 = typeof(System.Math);
                goto L_21FEE28;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f9 = (f9 + f8);
            L_21FEE28:
            modf((sp + 0x18));
            if (f9 >= 0) {
                f8 = ((int)(f9));
                goto L_21FEE58;
            }
            if (f0 != ?) {
                f1 = ?;
                f8 = ((int)(f9));
                goto L_21FEE80;
            }
            f0 = local_18;
            f1 = ?;
            goto L_21FEE6C;
            L_21FEE58:
            if (f0 != ?) {
                f1 = ?;
                goto L_21FEE8C;
            }
            f0 = local_18;
            f1 = ?;
            L_21FEE6C:
            f0 = ((((int)(f0)) & 1) == 0 ? f0 : (f0 + f1));
            goto L_21FEE94;
            L_21FEE80:
            f0 = ((int)((f8 + f1)));
            goto L_21FEE94;
            L_21FEE8C:
            f0 = ((int)((f8 + f1)));
            L_21FEE94:
            return (f0 == 0x7ff0000000000000 ? -0x80000000 : ((int)(f0)));
        }

        // RVA: 0x21FEEBC Offset: 0x21FEEBC
        public static int RandomIntWithPower(Random random, int min, int max, float power)
        {
            if (random == 0) {
                x0 = random;
                x1 = min;
                x2 = max;
                x3 = power;
                goto L_21FEFE4;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(random) + 0x1B8))(random, MEM64(MEM64(random) + 0x1C0), max, power, x4, x5, x6, x7);
            t2 = powf(((int)(f0)), f0);
            if (*(0x3B06C10) != 0) {
                f8 = (float)(min);
                f9 = (((float)(max) - (float)(min)) * (t2 >= 0 ? min(t2, ?) : 0));
                goto L_21FEF34;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06C10) = 1;
            f8 = (float)(min);
            f9 = (((float)(max) - (float)(min)) * (t2 >= 0 ? min(t2, ?) : 0));
            L_21FEF34:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f9 = (f9 + f8);
                x0 = typeof(System.Math);
                goto L_21FEF50;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f9 = (f9 + f8);
            L_21FEF50:
            modf((sp + 0x18));
            if (f9 >= 0) {
                f8 = ((int)(f9));
                goto L_21FEF80;
            }
            if (f0 != ?) {
                f1 = ?;
                f8 = ((int)(f9));
                goto L_21FEFA8;
            }
            f0 = local_18;
            f1 = ?;
            goto L_21FEF94;
            L_21FEF80:
            if (f0 != ?) {
                f1 = ?;
                goto L_21FEFB4;
            }
            f0 = local_18;
            f1 = ?;
            L_21FEF94:
            f0 = ((((int)(f0)) & 1) == 0 ? f0 : (f0 + f1));
            goto L_21FEFBC;
            L_21FEFA8:
            f0 = ((int)((f8 + f1)));
            goto L_21FEFBC;
            L_21FEFB4:
            f0 = ((int)((f8 + f1)));
            L_21FEFBC:
            return (f0 == 0x7ff0000000000000 ? -0x80000000 : ((int)(f0)));
            L_21FEFE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21FEFE8 Offset: 0x21FEFE8
        public static float RandomFloatWithPower(float min, float max, float power)
        {
            UnityEngine.Random.get_value();
            t1 = powf(f0, f2);
            return x0;
        }

        // RVA: 0x21FF040 Offset: 0x21FF040
        public static float RandomFloatWithPower(Random random, float min, float max, float power)
        {
            if (random == 0) {
                x0 = random;
                x1 = min;
                x2 = max;
                x3 = power;
                goto L_21FF0A4;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(random) + 0x1B8))(random, MEM64(MEM64(random) + 0x1C0), max, power, x4, x5, x6, x7);
            t2 = powf(((int)(f0)), f2);
            return x0;
            L_21FF0A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21FF0A8 Offset: 0x21FF0A8
        public static float GetDistanceIgnoreY(Vector3 p1, Vector3 p2)
        {
            if (*(0x3B067AE) != 0) {
                f10 = f2;
                f11 = f0;
                f8 = f5;
                f9 = f3;
                x1 = p2;
                goto L_21FF0E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B067AE) = 1;
            f10 = f2;
            f11 = f0;
            f8 = f5;
            f9 = f3;
            L_21FF0E4:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f8 = (f10 - f8);
                f9 = (f11 - f9);
                x0 = typeof(System.Math);
                goto L_21FF104;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f8 = (f10 - f8);
            f9 = (f11 - f9);
            L_21FF104:
            return x0;
        }

        // RVA: 0x21FF124 Offset: 0x21FF124
        public static float GetDistanceIgnoreY(ref Vector3 p1, ref Vector3 p2)
        {
            if (*(0x3B067AE) != 0) {
                f10 = MEM32(p2);
                f11 = MEM32(p2 + 0x8);
                f8 = MEM32(p1);
                f9 = MEM32(p1 + 0x8);
                x1 = p2;
                goto L_21FF160;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B067AE) = 1;
            f10 = MEM32(p2);
            f11 = MEM32(p2 + 0x8);
            f8 = MEM32(p1);
            f9 = MEM32(p1 + 0x8);
            L_21FF160:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f10 = (f8 - f10);
                f8 = (f9 - f11);
                x0 = typeof(System.Math);
                goto L_21FF180;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f10 = (f8 - f10);
            f8 = (f9 - f11);
            L_21FF180:
            return x0;
        }
    }
}
