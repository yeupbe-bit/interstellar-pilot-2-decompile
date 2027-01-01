// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP
// TypeDefIndex: 24
// ============================================================================
namespace Pixelfactor.IP
{
    public static class Geometry
    {
        // ---- Methods ----

        // RVA: 0x1D69AF0 Offset: 0x1D69AF0
        public static float GetTurn(float relativeBearing, float turnRate)
        {
            return relativeBearing;
        }

        // RVA: 0x1D69B14 Offset: 0x1D69B14
        public static float WrapRadiansForBearing(float radians)
        {
            return Pixelfactor.Maths.WrapValue(0, x1, x2); // tail call
        }

        // RVA: 0x1D69B2C Offset: 0x1D69B2C
        public static float WrapDegreesForBearing(float degrees)
        {
            return Pixelfactor.Maths.WrapValue(0, x1, x2); // tail call
        }

        // RVA: 0x1D69B44 Offset: 0x1D69B44
        public static Nullable<float> CalculateProjectileHeading(float bearingToTarget, float angleAtBow, float targetSpeed, float projectileSpeed)
        {
            if ((*(0x3B09CC6) & 1) != 0) {
                f10 = f3;
                f11 = f1;
                f8 = f0;
                f9 = f2;
                x0 = bearingToTarget;
                x1 = angleAtBow;
                x2 = targetSpeed;
                x3 = projectileSpeed;
                goto L_1D69B84;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            *(0x3B09CC6) = 1;
            f10 = f3;
            f11 = f1;
            f8 = f0;
            f9 = f2;
            L_1D69B84:
            if (f9 < 0) goto L_1D69C30;
            if (f10 < 0) goto L_1D69C30;
            if (f9 != 0) {
                x19 = &slot(methodof(System.Nullable<float>..ctor()));
                goto L_1D69BB8;
            }
            local_8 = 0;
            x0 = (sp + 8);
            x1 = methodof(System.Nullable<float>..ctor());
            goto L_1D69C0C;
            L_1D69BB8:
            t1 = sinf(f11);
            if ((f9 / (f10 / t1)) > ?) goto L_1D69C28;
            if ((f9 / (f10 / t1)) < 0) goto L_1D69C28;
            t2 = asinf((f9 / (f10 / t1)));
            Pixelfactor.Maths.WrapValue(0, x1, x2);
            local_8 = 0;
            x0 = (sp + 8);
            x1 = MEM64(x19);
            L_1D69C0C:
            System.Nullable<float>.ctor(x0, x1);
            L_1D69C10:
            return 0;
            L_1D69C28:
            local_8 = 0;
            goto L_1D69C10;
            L_1D69C30:
            il2cpp_helper_0xB0E95C(typeof(System.ArgumentOutOfRangeException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("Invalid Speed" /* string literal */);
            System.ArgumentOutOfRangeException.ctor(x0, x0);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.Geometry.CalculateProjectileHeading()));
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x1D69C7C Offset: 0x1D69C7C
        public static bool GetInteceptPosition(ref Vector3 sourcePosition, float sourceSpd, ref Vector3 target, ref Vector3 targetVelocity, out Vector3 interception)
        {
            MEM32(targetVelocity + 0x8) = MEM32(sourcePosition + 0x8);
            MEM64(targetVelocity) = MEM64(sourcePosition);
            t1 = Pixelfactor.Maths.Sqr(0);
            t2 = Pixelfactor.Maths.Sqr(0);
            t3 = Pixelfactor.Maths.Sqr(0);
            if (((((((MEM32(target) * (MEM32(sourceSpd) - MEM32(sourcePosition))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (((MEM32(target) * (MEM32(sourceSpd) - MEM32(sourcePosition))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4))))) * ((((MEM32(target) * (MEM32(sourceSpd) - MEM32(sourcePosition))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (((MEM32(target) * (MEM32(sourceSpd) - MEM32(sourcePosition))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))))) + ((((((MEM32(target) * MEM32(target)) + (MEM64(target + 0x4) * MEM64(target + 0x4))) + (MEM64(target + 0x4) * MEM64(target + 0x4))) - (f0 * f0)) * ?) * ((t1 + t2) + t3))) == 0) goto L_1D69DB8;
            if (((((((MEM32(target) * (MEM32(sourceSpd) - MEM32(sourcePosition))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (((MEM32(target) * (MEM32(sourceSpd) - MEM32(sourcePosition))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4))))) * ((((MEM32(target) * (MEM32(sourceSpd) - MEM32(sourcePosition))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (((MEM32(target) * (MEM32(sourceSpd) - MEM32(sourcePosition))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))))) + ((((((MEM32(target) * MEM32(target)) + (MEM64(target + 0x4) * MEM64(target + 0x4))) + (MEM64(target + 0x4) * MEM64(target + 0x4))) - (f0 * f0)) * ?) * ((t1 + t2) + t3))) < 0) goto L_1D69DC0;
            if ((((sqrt(((((((MEM32(target) * (MEM32(sourceSpd) - MEM32(sourcePosition))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (((MEM32(target) * (MEM32(sourceSpd) - MEM32(sourcePosition))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4))))) * ((((MEM32(target) * (MEM32(sourceSpd) - MEM32(sourcePosition))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (((MEM32(target) * (MEM32(sourceSpd) - MEM32(sourcePosition))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))))) + ((((((MEM32(target) * MEM32(target)) + (MEM64(target + 0x4) * MEM64(target + 0x4))) + (MEM64(target + 0x4) * MEM64(target + 0x4))) - (f0 * f0)) * ?) * ((t1 + t2) + t3)))) - ((((MEM32(target) * (MEM32(sourceSpd) - MEM32(sourcePosition))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (((MEM32(target) * (MEM32(sourceSpd) - MEM32(sourcePosition))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))))) / (((((MEM32(target) * MEM32(target)) + (MEM64(target + 0x4) * MEM64(target + 0x4))) + (MEM64(target + 0x4) * MEM64(target + 0x4))) - (f0 * f0)) + ((((MEM32(target) * MEM32(target)) + (MEM64(target + 0x4) * MEM64(target + 0x4))) + (MEM64(target + 0x4) * MEM64(target + 0x4))) - (f0 * f0)))) < 0 ? (((-((((MEM32(target) * (MEM32(sourceSpd) - MEM32(sourcePosition))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (((MEM32(target) * (MEM32(sourceSpd) - MEM32(sourcePosition))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))))) - sqrt(((((((MEM32(target) * (MEM32(sourceSpd) - MEM32(sourcePosition))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (((MEM32(target) * (MEM32(sourceSpd) - MEM32(sourcePosition))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4))))) * ((((MEM32(target) * (MEM32(sourceSpd) - MEM32(sourcePosition))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (((MEM32(target) * (MEM32(sourceSpd) - MEM32(sourcePosition))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))))) + ((((((MEM32(target) * MEM32(target)) + (MEM64(target + 0x4) * MEM64(target + 0x4))) + (MEM64(target + 0x4) * MEM64(target + 0x4))) - (f0 * f0)) * ?) * ((t1 + t2) + t3))))) / (((((MEM32(target) * MEM32(target)) + (MEM64(target + 0x4) * MEM64(target + 0x4))) + (MEM64(target + 0x4) * MEM64(target + 0x4))) - (f0 * f0)) + ((((MEM32(target) * MEM32(target)) + (MEM64(target + 0x4) * MEM64(target + 0x4))) + (MEM64(target + 0x4) * MEM64(target + 0x4))) - (f0 * f0)))) : ((sqrt(((((((MEM32(target) * (MEM32(sourceSpd) - MEM32(sourcePosition))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (((MEM32(target) * (MEM32(sourceSpd) - MEM32(sourcePosition))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4))))) * ((((MEM32(target) * (MEM32(sourceSpd) - MEM32(sourcePosition))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (((MEM32(target) * (MEM32(sourceSpd) - MEM32(sourcePosition))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))))) + ((((((MEM32(target) * MEM32(target)) + (MEM64(target + 0x4) * MEM64(target + 0x4))) + (MEM64(target + 0x4) * MEM64(target + 0x4))) - (f0 * f0)) * ?) * ((t1 + t2) + t3)))) - ((((MEM32(target) * (MEM32(sourceSpd) - MEM32(sourcePosition))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (((MEM32(target) * (MEM32(sourceSpd) - MEM32(sourcePosition))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))))) / (((((MEM32(target) * MEM32(target)) + (MEM64(target + 0x4) * MEM64(target + 0x4))) + (MEM64(target + 0x4) * MEM64(target + 0x4))) - (f0 * f0)) + ((((MEM32(target) * MEM32(target)) + (MEM64(target + 0x4) * MEM64(target + 0x4))) + (MEM64(target + 0x4) * MEM64(target + 0x4))) - (f0 * f0))))) <= 0) goto L_1D69DC0;
            MEM64(targetVelocity) = ((MEM64(target) * (((sqrt(((((((MEM32(target) * (MEM32(sourceSpd) - MEM32(sourcePosition))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (((MEM32(target) * (MEM32(sourceSpd) - MEM32(sourcePosition))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4))))) * ((((MEM32(target) * (MEM32(sourceSpd) - MEM32(sourcePosition))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (((MEM32(target) * (MEM32(sourceSpd) - MEM32(sourcePosition))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))))) + ((((((MEM32(target) * MEM32(target)) + (MEM64(target + 0x4) * MEM64(target + 0x4))) + (MEM64(target + 0x4) * MEM64(target + 0x4))) - (f0 * f0)) * ?) * ((t1 + t2) + t3)))) - ((((MEM32(target) * (MEM32(sourceSpd) - MEM32(sourcePosition))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (((MEM32(target) * (MEM32(sourceSpd) - MEM32(sourcePosition))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))))) / (((((MEM32(target) * MEM32(target)) + (MEM64(target + 0x4) * MEM64(target + 0x4))) + (MEM64(target + 0x4) * MEM64(target + 0x4))) - (f0 * f0)) + ((((MEM32(target) * MEM32(target)) + (MEM64(target + 0x4) * MEM64(target + 0x4))) + (MEM64(target + 0x4) * MEM64(target + 0x4))) - (f0 * f0)))) < 0 ? (((-((((MEM32(target) * (MEM32(sourceSpd) - MEM32(sourcePosition))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (((MEM32(target) * (MEM32(sourceSpd) - MEM32(sourcePosition))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))))) - sqrt(((((((MEM32(target) * (MEM32(sourceSpd) - MEM32(sourcePosition))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (((MEM32(target) * (MEM32(sourceSpd) - MEM32(sourcePosition))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4))))) * ((((MEM32(target) * (MEM32(sourceSpd) - MEM32(sourcePosition))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (((MEM32(target) * (MEM32(sourceSpd) - MEM32(sourcePosition))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))))) + ((((((MEM32(target) * MEM32(target)) + (MEM64(target + 0x4) * MEM64(target + 0x4))) + (MEM64(target + 0x4) * MEM64(target + 0x4))) - (f0 * f0)) * ?) * ((t1 + t2) + t3))))) / (((((MEM32(target) * MEM32(target)) + (MEM64(target + 0x4) * MEM64(target + 0x4))) + (MEM64(target + 0x4) * MEM64(target + 0x4))) - (f0 * f0)) + ((((MEM32(target) * MEM32(target)) + (MEM64(target + 0x4) * MEM64(target + 0x4))) + (MEM64(target + 0x4) * MEM64(target + 0x4))) - (f0 * f0)))) : ((sqrt(((((((MEM32(target) * (MEM32(sourceSpd) - MEM32(sourcePosition))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (((MEM32(target) * (MEM32(sourceSpd) - MEM32(sourcePosition))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4))))) * ((((MEM32(target) * (MEM32(sourceSpd) - MEM32(sourcePosition))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (((MEM32(target) * (MEM32(sourceSpd) - MEM32(sourcePosition))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))))) + ((((((MEM32(target) * MEM32(target)) + (MEM64(target + 0x4) * MEM64(target + 0x4))) + (MEM64(target + 0x4) * MEM64(target + 0x4))) - (f0 * f0)) * ?) * ((t1 + t2) + t3)))) - ((((MEM32(target) * (MEM32(sourceSpd) - MEM32(sourcePosition))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (((MEM32(target) * (MEM32(sourceSpd) - MEM32(sourcePosition))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))))) / (((((MEM32(target) * MEM32(target)) + (MEM64(target + 0x4) * MEM64(target + 0x4))) + (MEM64(target + 0x4) * MEM64(target + 0x4))) - (f0 * f0)) + ((((MEM32(target) * MEM32(target)) + (MEM64(target + 0x4) * MEM64(target + 0x4))) + (MEM64(target + 0x4) * MEM64(target + 0x4))) - (f0 * f0)))))) + MEM64(sourceSpd));
            MEM32(targetVelocity + 0x8) = (((((sqrt(((((((MEM32(target) * (MEM32(sourceSpd) - MEM32(sourcePosition))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (((MEM32(target) * (MEM32(sourceSpd) - MEM32(sourcePosition))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4))))) * ((((MEM32(target) * (MEM32(sourceSpd) - MEM32(sourcePosition))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (((MEM32(target) * (MEM32(sourceSpd) - MEM32(sourcePosition))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))))) + ((((((MEM32(target) * MEM32(target)) + (MEM64(target + 0x4) * MEM64(target + 0x4))) + (MEM64(target + 0x4) * MEM64(target + 0x4))) - (f0 * f0)) * ?) * ((t1 + t2) + t3)))) - ((((MEM32(target) * (MEM32(sourceSpd) - MEM32(sourcePosition))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (((MEM32(target) * (MEM32(sourceSpd) - MEM32(sourcePosition))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))))) / (((((MEM32(target) * MEM32(target)) + (MEM64(target + 0x4) * MEM64(target + 0x4))) + (MEM64(target + 0x4) * MEM64(target + 0x4))) - (f0 * f0)) + ((((MEM32(target) * MEM32(target)) + (MEM64(target + 0x4) * MEM64(target + 0x4))) + (MEM64(target + 0x4) * MEM64(target + 0x4))) - (f0 * f0)))) < 0 ? (((-((((MEM32(target) * (MEM32(sourceSpd) - MEM32(sourcePosition))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (((MEM32(target) * (MEM32(sourceSpd) - MEM32(sourcePosition))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))))) - sqrt(((((((MEM32(target) * (MEM32(sourceSpd) - MEM32(sourcePosition))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (((MEM32(target) * (MEM32(sourceSpd) - MEM32(sourcePosition))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4))))) * ((((MEM32(target) * (MEM32(sourceSpd) - MEM32(sourcePosition))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (((MEM32(target) * (MEM32(sourceSpd) - MEM32(sourcePosition))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))))) + ((((((MEM32(target) * MEM32(target)) + (MEM64(target + 0x4) * MEM64(target + 0x4))) + (MEM64(target + 0x4) * MEM64(target + 0x4))) - (f0 * f0)) * ?) * ((t1 + t2) + t3))))) / (((((MEM32(target) * MEM32(target)) + (MEM64(target + 0x4) * MEM64(target + 0x4))) + (MEM64(target + 0x4) * MEM64(target + 0x4))) - (f0 * f0)) + ((((MEM32(target) * MEM32(target)) + (MEM64(target + 0x4) * MEM64(target + 0x4))) + (MEM64(target + 0x4) * MEM64(target + 0x4))) - (f0 * f0)))) : ((sqrt(((((((MEM32(target) * (MEM32(sourceSpd) - MEM32(sourcePosition))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (((MEM32(target) * (MEM32(sourceSpd) - MEM32(sourcePosition))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4))))) * ((((MEM32(target) * (MEM32(sourceSpd) - MEM32(sourcePosition))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (((MEM32(target) * (MEM32(sourceSpd) - MEM32(sourcePosition))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))))) + ((((((MEM32(target) * MEM32(target)) + (MEM64(target + 0x4) * MEM64(target + 0x4))) + (MEM64(target + 0x4) * MEM64(target + 0x4))) - (f0 * f0)) * ?) * ((t1 + t2) + t3)))) - ((((MEM32(target) * (MEM32(sourceSpd) - MEM32(sourcePosition))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (((MEM32(target) * (MEM32(sourceSpd) - MEM32(sourcePosition))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))) + (MEM64(target + 0x4) * (MEM64(sourceSpd + 0x4) - MEM64(sourcePosition + 0x4)))))) / (((((MEM32(target) * MEM32(target)) + (MEM64(target + 0x4) * MEM64(target + 0x4))) + (MEM64(target + 0x4) * MEM64(target + 0x4))) - (f0 * f0)) + ((((MEM32(target) * MEM32(target)) + (MEM64(target + 0x4) * MEM64(target + 0x4))) + (MEM64(target + 0x4) * MEM64(target + 0x4))) - (f0 * f0))))) * MEM32(target + 0x8)) + MEM32(sourceSpd + 0x8));
            L_1D69DB8:
            x0 = 1;
            goto L_1D69DC4;
            L_1D69DC0:
            x0 = 0;
            L_1D69DC4:
            return x0;
        }

        // RVA: 0x1D69DDC Offset: 0x1D69DDC
        public static void RotateVectorRandomlyXY(ref Vector3 directionVector, float minAngle, float maxAngle)
        {
            t1 = UnityEngine.Random.Range(0, minAngle);
            t2 = UnityEngine.Random.Range(0, x1);
            UnityEngine.Quaternion.Internal_FromEulerRad(0);
            UnityEngine.Quaternion.op_Multiply(0, x1);
            MEM64(directionVector) = f0;
            MEM64(directionVector + 0x8) = f1;
            MEM32(directionVector + 0x8) = f2;
            return;
        }

        // RVA: 0x1D69E58 Offset: 0x1D69E58
        public static void RotateVectorRandomlyY(ref Vector3 directionVector, float minAngle, float maxAngle)
        {
            t1 = UnityEngine.Random.Range(0, minAngle);
            UnityEngine.Quaternion.Internal_FromEulerRad(0);
            UnityEngine.Quaternion.op_Multiply(0, x1);
            MEM64(directionVector) = f0;
            MEM64(directionVector + 0x8) = f1;
            MEM32(directionVector + 0x8) = f2;
            return;
        }

        // RVA: 0x1D69EA4 Offset: 0x1D69EA4
        public static Quaternion RandomYRotation()
        {
            t1 = UnityEngine.Random.get_value();
            return UnityEngine.Quaternion.Internal_FromEulerRad(0); // tail call
        }

        // RVA: 0x1D69EE0 Offset: 0x1D69EE0
        public static Vector3 RandomXZUnitVector()
        {
            t1 = UnityEngine.Random.get_value();
            UnityEngine.Quaternion.Internal_FromEulerRad(0);
            if (*(0x3B0666E) != 0) {
                f10 = f2;
                f11 = f3;
                f8 = f0;
                f9 = f1;
                goto L_1D69F4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666E) = 1;
            f10 = f2;
            f11 = f3;
            f8 = f0;
            f9 = f1;
            L_1D69F4C:
            return UnityEngine.Quaternion.op_Multiply(0, x1); // tail call
        }

        // RVA: 0x1D69F88 Offset: 0x1D69F88
        public static Vector3 RandomXZUnitVector(Random random)
        {
            t1 = Pixelfactor.Unity.Utils.RandExtensions.NextFloat(random);
            UnityEngine.Quaternion.Internal_FromEulerRad(0);
            if (*(0x3B0666E) != 0) {
                f10 = f2;
                f11 = f3;
                f8 = f0;
                f9 = f1;
                goto L_1D69FF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666E) = 1;
            f10 = f2;
            f11 = f3;
            f8 = f0;
            f9 = f1;
            L_1D69FF4:
            return UnityEngine.Quaternion.op_Multiply(0, x1); // tail call
        }
    }
}
