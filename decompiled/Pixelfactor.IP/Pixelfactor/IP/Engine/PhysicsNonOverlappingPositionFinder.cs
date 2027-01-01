// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1414
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public static class PhysicsNonOverlappingPositionFinder
    {
        // ---- Fields ----
        public static int NumDirectionChecks; // 0x0
        private const float IncrementMultiplier = 1.5;

        // ---- Methods ----

        // RVA: 0x1FE31E0 Offset: 0x1FE31E0
        public static Vector3 FindSectorPosition(Sector sector, Vector3 checkSectorPosition, float radius, LayerMask layerMask, int iterations = 4)
        {
            if ((*(0x3B0B350) & 1) != 0) {
                f10 = f0;
                f11 = f3;
                f8 = f2;
                f9 = f1;
                x1 = checkSectorPosition;
                x19 = radius;
                x2 = radius;
                x20 = checkSectorPosition;
                x21 = sector;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
                x3 = layerMask;
                x4 = iterations;
                goto L_1FE3254;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
            *(0x3B0B350) = 1;
            f10 = f0;
            f11 = f3;
            f8 = f2;
            f9 = f1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
            L_1FE3254:
            local_0 = 0;
            local_8 = 0;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1FE3268;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1FE3268:
            t1 = Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder.FindSectorPositionOrNull(sector, (checkSectorPosition & 0xffffffff), radius, x3, x4);
            local_0 = t1;
            local_8 = x1;
            if ((t1 & 0xff) == 0) {
                x0 = t1;
                goto L_1FE32B4;
            }
            t2 = System.Nullable<Vector3>.get_Value(sp);
            f10 = f0;
            f8 = f2;
            f9 = f1;
            x0 = t2;
            L_1FE32B4:
            return x0;
        }

        // RVA: 0x1FE32DC Offset: 0x1FE32DC
        public static Nullable<Vector3> FindSectorPositionOrNull(Sector sector, Vector3 checkSectorPosition, float radius, LayerMask layerMask, int iterations = 4)
        {
            local_10 = f1;
            local_18 = f2;
            local_c = f0;
            if ((*(0x3B0B351) & 1) != 0) {
                f11 = f3;
                x0 = sector;
                x1 = checkSectorPosition;
                x19 = sector;
                x2 = radius;
                x21 = checkSectorPosition;
                x27 = radius;
                x3 = layerMask;
                x4 = iterations;
                goto L_1FE33AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(object[]));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(float));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            IL2CPP_RUNTIME_CLASS_INIT("Max attempts {0} reached when trying to find safe deployment position in {1} at position {2} with radius: {3}" /* string literal */);
            *(0x3B0B351) = 1;
            f11 = f3;
            L_1FE33AC:
            if (sector == 0) goto L_1FE38F0;
            Pixelfactor.IP.Engine.Sector.ToWorldPosition(sector, 0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder) + 0xE0) != 0) {
                f12 = f0;
                f13 = f1;
                f8 = f2;
                x25 = &slot(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
                goto L_1FE33E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
            f12 = f0;
            f13 = f1;
            f8 = f2;
            x25 = &slot(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
            L_1FE33E8:
            t1 = UnityEngine.LayerMask.op_Implicit((checkSectorPosition & 0xffffffff));
            t2 = UnityEngine.Physics.CheckSphere(t1, 2, 0, x3);
            if ((t2 & 1) == 0) {
                x0 = t2;
                x20 = &slot(methodof(System.Nullable<Vector3>..ctor()));
                goto L_1FE3880;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                f8 = *(0x2ADDF9C);
                x0 = MEM64(x25);
                x22 = (checkSectorPosition & 0xffffffff);
                goto L_1FE343C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            f8 = *(0x2ADDF9C);
            x0 = MEM64(x25);
            x22 = (checkSectorPosition & 0xffffffff);
            L_1FE343C:
            local_18 = (f11 * f8);
            t3 = UnityEngine.Random.Range(0, MEM32(MEM64(x0 + 0xB8)));
            if (radius < 1) {
                x21 = &slot(typeof(UnityEngine.Vector3));
                goto L_1FE36C0;
            }
            local_0 = (((f11 * f8) + 0x42200000) * ?);
            local_4 = radius;
            f10 = max(((f11 * f8) * ?), ?);
            f11 = *(0x2ADDBE8);
            x10 = 0;
            x20 = 0x3b06000;
            x21 = &slot(typeof(UnityEngine.Vector3));
            x23 = t3;
            x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x26 = 1;
            x28 = 0x43b40000;
            L_1FE34BC:
            local_8 = x10;
            x27 = 0;
            L_1FE34C4:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_1FE34D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_1FE34D8:
            if (x27 >= MEM32(MEM64(x0 + 0xB8))) {
                x2 = MEM32(MEM64(x0 + 0xB8));
                goto L_1FE36A8;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x2 = MEM32(MEM64(x0 + 0xB8));
                goto L_1FE3500;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x2 = MEM32(MEM64(MEM64(x25) + 0xB8));
            L_1FE3500:
            t4 = Pixelfactor.Maths.WrapValue((x23 + x27), 0, x2);
            UnityEngine.Quaternion.Internal_FromEulerRad(0);
            if (local_b66e != 0) {
                f12 = f1;
                f13 = f2;
                f8 = f0;
                f9 = f3;
                goto L_1FE3568;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            local_b66e = x26;
            f12 = f1;
            f13 = f2;
            f8 = f0;
            f9 = f3;
            L_1FE3568:
            UnityEngine.Quaternion.op_Multiply(0, x1);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                f12 = f0;
                f13 = f1;
                f15 = f2;
                goto L_1FE35B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            f12 = f0;
            f13 = f1;
            f15 = f2;
            L_1FE35B8:
            if (MEM8(x20 + 0x7FB) != 0) goto L_1FE35CC;
            IL2CPP_RUNTIME_CLASS_INIT(x24);
            MEM8(x20 + 0x7FB) = x26;
            L_1FE35CC:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_1FE35E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_1FE35E0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1FE38F0;
            }
            t5 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t5 == 0) {
                x0 = t5;
                goto L_1FE38F0;
            }
            if (MEM64(t5 + 0x1E8) == 0) {
                x0 = t5;
                goto L_1FE38F0;
            }
            t6 = Pixelfactor.IP.Engine.UnitOutOfBoundsValidator.IsLocalPositionWithinBounds(0, 0, x2);
            if ((t6 & 1) == 0) goto L_1FE36A0;
            Pixelfactor.IP.Engine.Sector.ToWorldPosition(sector, 0);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                f12 = (local_14 + f15);
                f13 = (f1 + f13);
                f14 = (f0 + f12);
                f15 = f0;
                f8 = f1;
                f9 = f2;
                goto L_1FE3674;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            f12 = (local_14 + f15);
            f13 = (f1 + f13);
            f14 = (f0 + f12);
            f15 = f0;
            f8 = f1;
            f9 = f2;
            L_1FE3674:
            t7 = UnityEngine.LayerMask.op_Implicit(x22);
            t8 = UnityEngine.Physics.CheckSphere(t7, 2, 0, x3);
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_1FE3898;
            }
            L_1FE36A0:
            x27 = (x27 + 1);
            goto L_1FE34C4;
            L_1FE36A8:
            if ((x10 + 1) != radius) {
                f10 = ((((f11 * f8) + 0x42200000) * ?) + f10);
                x10 = (x10 + 1);
                goto L_1FE34BC;
            }
            x27 = radius;
            L_1FE36C0:
            if (MEM32(typeof(Pixelfactor.IP.LogWrapper) + 0xE0) != 0) goto L_1FE36D8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.LogWrapper));
            L_1FE36D8:
            t9 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t9 & 1) == 0) goto L_1FE3878;
            il2cpp_helper_0xB0E9F0(typeof(object[]));
            local_2c = radius;
            il2cpp_helper_0xB0EA88(typeof(int));
            if (x0 == 0) goto L_1FE38F0;
            if (x0 == 0) {
                x20 = x0;
                x22 = x0;
                goto L_1FE3734;
            }
            il2cpp_helper_0xB0EA84(x0);
            if (x0 == 0) goto L_1FE38F8;
            x20 = x0;
            x22 = x0;
            L_1FE3734:
            if (MEM32(x22 + 0x18) == 0) goto L_1FE38F4;
            MEM64(x22 + 0x20) = x20;
            IL2CPP_WRITE_BARRIER((x22 + 0x20), x20);
            if (MEM64(sector + 0xB0) == 0) {
                x19 = MEM64(sector + 0xB0);
                goto L_1FE3768;
            }
            il2cpp_helper_0xB0EA84(MEM64(sector + 0xB0));
            if (x0 == 0) goto L_1FE38F8;
            x19 = MEM64(sector + 0xB0);
            L_1FE3768:
            if (MEM32(x22 + 0x18) <= 1) goto L_1FE38F4;
            MEM64(x22 + 0x28) = x19;
            IL2CPP_WRITE_BARRIER((x22 + 0x28), x19);
            local_20 = f0;
            local_28 = local_14;
            local_24 = f1;
            il2cpp_helper_0xB0EA88(MEM64(x21));
            if (x0 == 0) {
                x19 = x0;
                goto L_1FE37C4;
            }
            il2cpp_helper_0xB0EA84(x0);
            if (x0 == 0) goto L_1FE38F8;
            x19 = x0;
            L_1FE37C4:
            if (MEM32(x22 + 0x18) <= 2) goto L_1FE38F4;
            MEM64(x22 + 0x30) = x19;
            IL2CPP_WRITE_BARRIER((x22 + 0x30), x19);
            local_1c = (f11 * f8);
            il2cpp_helper_0xB0EA88(typeof(float));
            if (x0 == 0) {
                x19 = x0;
                goto L_1FE3818;
            }
            il2cpp_helper_0xB0EA84(x0);
            if (x0 == 0) goto L_1FE38F8;
            x19 = x0;
            L_1FE3818:
            if (MEM32(x22 + 0x18) <= 3) goto L_1FE38F4;
            MEM64(x22 + 0x38) = x19;
            IL2CPP_WRITE_BARRIER((x22 + 0x38), x19);
            t10 = System.String.Format("Max attempts {0} reached when trying to find safe deployment position in {1} at position {2} with radius: {3}" /* string literal */, x22);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x19 = t10;
                goto L_1FE386C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x19 = t10;
            L_1FE386C:
            UnityEngine.Debug.LogWarning(x19);
            L_1FE3878:
            local_30 = 0;
            local_38 = 0;
            goto L_1FE38BC;
            L_1FE3880:
            local_30 = 0;
            local_38 = 0;
            x0 = (sp + 0x30);
            x1 = MEM64(x20);
            goto L_1FE38B8;
            L_1FE3898:
            local_30 = 0;
            local_38 = 0;
            x0 = (sp + 0x30);
            x1 = methodof(System.Nullable<Vector3>..ctor());
            L_1FE38B8:
            System.Nullable<Vector3>.ctor(x0, x1);
            L_1FE38BC:
            return 0;
            L_1FE38F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FE38F4:
            il2cpp_helper_0xB0EBC8(x0);
            L_1FE38F8:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x1FE3904 Offset: 0x1FE3904
        public static bool IsOverlapping(Vector3 position, float radius, LayerMask layerMask)
        {
            UnityEngine.LayerMask.op_Implicit((position & 0xffffffff));
            return UnityEngine.Physics.CheckSphere(x0, 2, 0, x3); // tail call
        }

        // RVA: 0x1FE3954 Offset: 0x1FE3954
        private static void .cctor()
        {
            if ((*(0x3B0B352) & 1) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
                goto L_1FE3984;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
            *(0x3B0B352) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
            L_1FE3984:
            MEM32(MEM64(MEM64(x20) + 0xB8)) = 6;
            return;
        }
    }
}
