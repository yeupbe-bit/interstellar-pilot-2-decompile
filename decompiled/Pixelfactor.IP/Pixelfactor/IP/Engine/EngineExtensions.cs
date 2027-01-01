// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1277
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public static class EngineExtensions
    {
        // ---- Methods ----

        // RVA: 0x1F70948 Offset: 0x1F70948
        public static int AbandonedCargoCount(EngineASX engine)
        {
            if ((*(0x3B0AEF4) & 1) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineExtensions.<>c__DisplayClass0_0));
                goto L_1F7099C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.EngineExtensions.<>c__DisplayClass0_0.<AbandonedCargoCount>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineExtensions.<>c__DisplayClass0_0));
            *(0x3B0AEF4) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineExtensions.<>c__DisplayClass0_0));
            L_1F7099C:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1F70A60;
            System.Object.ctor(x0);
            MEM32(x0 + 0x10) = 0;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = x0;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F709D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = x0;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F709D0:
            if (*(0x3B067FB) != 0) goto L_1F709F0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F709F0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                x21 = &slot(typeof(System.Action<Unit>));
                goto L_1F70A0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            x21 = &slot(typeof(System.Action<Unit>));
            L_1F70A0C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F70A60;
            System.Action<object>.ctor(x0, x19, methodof(Pixelfactor.IP.Engine.EngineExtensions.<>c__DisplayClass0_0.<AbandonedCargoCount>b__0()));
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F70A60;
            Pixelfactor.IP.Engine.EngineASX.EnumerateUnits(MEM64(MEM64(x0 + 0xB8) + 0x10), x0);
            return MEM32(x19 + 0x10);
            L_1F70A60:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F70A6C Offset: 0x1F70A6C
        public static long GetTotalAsteroidYieldValue(EngineASX engine)
        {
            if ((*(0x3B0AEF5) & 1) != 0) {
                x19 = engine;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineExtensions.<>c__DisplayClass1_0));
                goto L_1F70AB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.EngineExtensions.<>c__DisplayClass1_0.<GetTotalAsteroidYieldValue>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineExtensions.<>c__DisplayClass1_0));
            *(0x3B0AEF5) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineExtensions.<>c__DisplayClass1_0));
            L_1F70AB8:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F70B28;
            System.Object.ctor(x0);
            MEM32(x0 + 0x10) = 0;
            il2cpp_helper_0xB0EBB0(typeof(System.Action<Unit>));
            if (x0 == 0) goto L_1F70B28;
            System.Action<object>.ctor(x0, x0, methodof(Pixelfactor.IP.Engine.EngineExtensions.<>c__DisplayClass1_0.<GetTotalAsteroidYieldValue>b__0()));
            if (engine == 0) goto L_1F70B28;
            Pixelfactor.IP.Engine.EngineASX.EnumerateUnits(engine, x0);
            return MEM64(x0 + 0x10);
            L_1F70B28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F70B34 Offset: 0x1F70B34
        public static long GetTotalAsteroidYieldCount(EngineASX engine)
        {
            if ((*(0x3B0AEF6) & 1) != 0) {
                x19 = engine;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineExtensions.<>c__DisplayClass2_0));
                goto L_1F70B80;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.EngineExtensions.<>c__DisplayClass2_0.<GetTotalAsteroidYieldCount>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineExtensions.<>c__DisplayClass2_0));
            *(0x3B0AEF6) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineExtensions.<>c__DisplayClass2_0));
            L_1F70B80:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F70BF0;
            System.Object.ctor(x0);
            MEM32(x0 + 0x10) = 0;
            il2cpp_helper_0xB0EBB0(typeof(System.Action<Unit>));
            if (x0 == 0) goto L_1F70BF0;
            System.Action<object>.ctor(x0, x0, methodof(Pixelfactor.IP.Engine.EngineExtensions.<>c__DisplayClass2_0.<GetTotalAsteroidYieldCount>b__0()));
            if (engine == 0) goto L_1F70BF0;
            Pixelfactor.IP.Engine.EngineASX.EnumerateUnits(engine, x0);
            return MEM64(x0 + 0x10);
            L_1F70BF0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F70BFC Offset: 0x1F70BFC
        public static int AbandonedCargoValue(EngineASX engine)
        {
            if ((*(0x3B0AEF7) & 1) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineExtensions.<>c__DisplayClass3_0));
                goto L_1F70C50;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.EngineExtensions.<>c__DisplayClass3_0.<AbandonedCargoValue>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineExtensions.<>c__DisplayClass3_0));
            *(0x3B0AEF7) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineExtensions.<>c__DisplayClass3_0));
            L_1F70C50:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1F70D14;
            System.Object.ctor(x0);
            MEM32(x0 + 0x10) = 0;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = x0;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F70C84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = x0;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F70C84:
            if (*(0x3B067FB) != 0) goto L_1F70CA4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F70CA4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                x21 = &slot(typeof(System.Action<Unit>));
                goto L_1F70CC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            x21 = &slot(typeof(System.Action<Unit>));
            L_1F70CC0:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F70D14;
            System.Action<object>.ctor(x0, x19, methodof(Pixelfactor.IP.Engine.EngineExtensions.<>c__DisplayClass3_0.<AbandonedCargoValue>b__0()));
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F70D14;
            Pixelfactor.IP.Engine.EngineASX.EnumerateUnits(MEM64(MEM64(x0 + 0xB8) + 0x10), x0);
            return MEM32(x19 + 0x10);
            L_1F70D14:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F70D20 Offset: 0x1F70D20
        public static int AbandonedStationCount(EngineASX engine)
        {
            if ((*(0x3B0AEF8) & 1) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineExtensions.<>c__DisplayClass4_0));
                goto L_1F70D74;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.EngineExtensions.<>c__DisplayClass4_0.<AbandonedStationCount>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineExtensions.<>c__DisplayClass4_0));
            *(0x3B0AEF8) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineExtensions.<>c__DisplayClass4_0));
            L_1F70D74:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1F70E38;
            System.Object.ctor(x0);
            MEM32(x0 + 0x10) = 0;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = x0;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F70DA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = x0;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F70DA8:
            if (*(0x3B067FB) != 0) goto L_1F70DC8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F70DC8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                x21 = &slot(typeof(System.Action<Unit>));
                goto L_1F70DE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            x21 = &slot(typeof(System.Action<Unit>));
            L_1F70DE4:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F70E38;
            System.Action<object>.ctor(x0, x19, methodof(Pixelfactor.IP.Engine.EngineExtensions.<>c__DisplayClass4_0.<AbandonedStationCount>b__0()));
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F70E38;
            Pixelfactor.IP.Engine.EngineASX.EnumerateUnits(MEM64(MEM64(x0 + 0xB8) + 0x10), x0);
            return MEM32(x19 + 0x10);
            L_1F70E38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F70E44 Offset: 0x1F70E44
        public static int AbandonedShipCount(EngineASX engine)
        {
            if ((*(0x3B0AEF9) & 1) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineExtensions.<>c__DisplayClass5_0));
                goto L_1F70E98;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.EngineExtensions.<>c__DisplayClass5_0.<AbandonedShipCount>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineExtensions.<>c__DisplayClass5_0));
            *(0x3B0AEF9) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineExtensions.<>c__DisplayClass5_0));
            L_1F70E98:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1F70F5C;
            System.Object.ctor(x0);
            MEM32(x0 + 0x10) = 0;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = x0;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F70ECC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = x0;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F70ECC:
            if (*(0x3B067FB) != 0) goto L_1F70EEC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F70EEC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                x21 = &slot(typeof(System.Action<Unit>));
                goto L_1F70F08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            x21 = &slot(typeof(System.Action<Unit>));
            L_1F70F08:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F70F5C;
            System.Action<object>.ctor(x0, x19, methodof(Pixelfactor.IP.Engine.EngineExtensions.<>c__DisplayClass5_0.<AbandonedShipCount>b__0()));
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F70F5C;
            Pixelfactor.IP.Engine.EngineASX.EnumerateUnits(MEM64(MEM64(x0 + 0xB8) + 0x10), x0);
            return MEM32(x19 + 0x10);
            L_1F70F5C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F70F68 Offset: 0x1F70F68
        public static int AbandonedShipValue(EngineASX engine)
        {
            if ((*(0x3B0AEFA) & 1) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineExtensions.<>c__DisplayClass6_0));
                goto L_1F70FBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.EngineExtensions.<>c__DisplayClass6_0.<AbandonedShipValue>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineExtensions.<>c__DisplayClass6_0));
            *(0x3B0AEFA) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineExtensions.<>c__DisplayClass6_0));
            L_1F70FBC:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1F71080;
            System.Object.ctor(x0);
            MEM32(x0 + 0x10) = 0;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = x0;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F70FF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = x0;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F70FF0:
            if (*(0x3B067FB) != 0) goto L_1F71010;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F71010:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                x21 = &slot(typeof(System.Action<Unit>));
                goto L_1F7102C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            x21 = &slot(typeof(System.Action<Unit>));
            L_1F7102C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F71080;
            System.Action<object>.ctor(x0, x19, methodof(Pixelfactor.IP.Engine.EngineExtensions.<>c__DisplayClass6_0.<AbandonedShipValue>b__0()));
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F71080;
            Pixelfactor.IP.Engine.EngineASX.EnumerateUnits(MEM64(MEM64(x0 + 0xB8) + 0x10), x0);
            return MEM32(x19 + 0x10);
            L_1F71080:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F7108C Offset: 0x1F7108C
        public static FactionBountyBoard GetNearestBountyBoardToPlayer(EngineASX engine, int maxJumpDistance = 4)
        {
            if ((*(0x3B0AEFB) & 1) != 0) {
                x0 = engine;
                x1 = maxJumpDistance;
                x19 = maxJumpDistance;
                x20 = engine;
                goto L_1F7110C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Sector, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SectorFinder));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.EngineExtensions.<>c.<GetNearestBountyBoardToPlayer>b__7_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineExtensions.<>c));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0AEFB) = 1;
            L_1F7110C:
            local_c = 0;
            if (engine == 0) goto L_1F713C0;
            t1 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(engine);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1F71140;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1F71140:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F711DC;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) goto L_1F7116C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_1F7116C:
            t3 = Pixelfactor.IP.Engine.UnitExtensions.GetDockUnitOrSelf(x20);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F713C0;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(t3 + 0xA8);
                goto L_1F71194;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(t3 + 0xA8);
            L_1F71194:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_1F711DC;
            if (x20 == 0) {
                x0 = t4;
                goto L_1F713C0;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(x20 + 0x108);
                goto L_1F711C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(x20 + 0x108);
            L_1F711C0:
            t5 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t5 & 1) == 0) goto L_1F711DC;
            x0 = MEM64(x20 + 0x108);
            goto L_1F713AC;
            L_1F711DC:
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F711F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F711F4:
            if (*(0x3B067FB) != 0) {
                x22 = 0x3b06000;
                goto L_1F71214;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x22 = 0x3b06000;
            L_1F71214:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F71228;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F71228:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F713C0;
            }
            t6 = Pixelfactor.IP.Engine.EngineASX.get_LocalPlayerSector(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM8(x22 + 0x7FB) != 0) {
                x20 = t6;
                goto L_1F7125C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            x20 = t6;
            L_1F7125C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F71270;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F71270:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F713C0;
            }
            Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1F71294;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1F71294:
            t7 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t7 & 1) == 0) {
                x0 = 0;
                goto L_1F713AC;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineExtensions.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.EngineExtensions.<>c);
                x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineExtensions.<>c));
                goto L_1F712CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineExtensions.<>c));
            x0 = typeof(Pixelfactor.IP.Engine.EngineExtensions.<>c);
            x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineExtensions.<>c));
            L_1F712CC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1F71334;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<Sector, bool>));
                goto L_1F712F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x24);
            x21 = &slot(typeof(System.Func<Sector, bool>));
            L_1F712F0:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F713C0;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Engine.EngineExtensions.<>c.<GetNearestBountyBoardToPlayer>b__7_0()));
            MEM64(MEM64(MEM64(x24) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x24) + 0xB8) + 0x8), x0);
            x21 = x0;
            L_1F71334:
            if (MEM32(typeof(Pixelfactor.IP.Engine.SectorFinder) + 0xE0) != 0) goto L_1F7134C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.SectorFinder));
            L_1F7134C:
            t8 = Pixelfactor.IP.Engine.SectorFinder.FindNearestSectorWithinJumpDistanceOfSimple(x20, maxJumpDistance, 0, x21, (sp + 12));
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x19 = t8;
                goto L_1F71380;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x19 = t8;
            L_1F71380:
            t9 = UnityEngine.Object.op_Equality(x19, 0);
            if ((t9 & 1) != 0) {
                x0 = 0;
                goto L_1F713AC;
            }
            if (x19 == 0) {
                x0 = 0;
                goto L_1F713C0;
            }
            if (MEM64(x19 + 0x110) == 0) {
                x0 = 0;
                goto L_1F713C0;
            }
            x0 = MEM64(MEM64(x19 + 0x110) + 0x108);
            L_1F713AC:
            return x0;
            L_1F713C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F713C4 Offset: 0x1F713C4
        public static FactionBountyBoard GetNearestBountyBoardToPlayerSector(EngineASX engine)
        {
            if ((*(0x3B0AEFC) & 1) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F71438;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Sector, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SectorFinder));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.EngineExtensions.<>c.<GetNearestBountyBoardToPlayerSector>b__8_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineExtensions.<>c));
            *(0x3B0AEFC) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F71438:
            local_c = 0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F7144C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F7144C:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_1F7146C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_1F7146C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F71480;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F71480:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F71620;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalPlayerSector(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM8(x21 + 0x7FB) != 0) {
                x19 = t1;
                goto L_1F714B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            x19 = t1;
            L_1F714B4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F714C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F714C8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F71620;
            }
            Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F714F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F714F4:
            t2 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t2 & 1) == 0) {
                x0 = 0;
                goto L_1F7160C;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineExtensions.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.EngineExtensions.<>c);
                x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineExtensions.<>c));
                goto L_1F7152C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineExtensions.<>c));
            x0 = typeof(Pixelfactor.IP.Engine.EngineExtensions.<>c);
            x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineExtensions.<>c));
            L_1F7152C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F71594;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x20 = &slot(typeof(System.Func<Sector, bool>));
                goto L_1F71550;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x20 = &slot(typeof(System.Func<Sector, bool>));
            L_1F71550:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1F71620;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Engine.EngineExtensions.<>c.<GetNearestBountyBoardToPlayerSector>b__8_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x10), x0);
            x20 = x0;
            L_1F71594:
            if (MEM32(typeof(Pixelfactor.IP.Engine.SectorFinder) + 0xE0) != 0) goto L_1F715AC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.SectorFinder));
            L_1F715AC:
            t3 = Pixelfactor.IP.Engine.SectorFinder.FindNearestSectorWithinJumpDistanceOfSimple(x19, 4, 0, x20, (sp + 12));
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = t3;
                goto L_1F715E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = t3;
            L_1F715E0:
            t4 = UnityEngine.Object.op_Equality(x19, 0);
            if ((t4 & 1) != 0) {
                x0 = 0;
                goto L_1F7160C;
            }
            if (x19 == 0) {
                x0 = 0;
                goto L_1F71620;
            }
            if (MEM64(x19 + 0x110) == 0) {
                x0 = 0;
                goto L_1F71620;
            }
            x0 = MEM64(MEM64(x19 + 0x110) + 0x108);
            L_1F7160C:
            return x0;
            L_1F71620:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F71624 Offset: 0x1F71624
        public static FactionBountyBoard GetNearestBountyBoardToSector(EngineASX engine, Sector sourceSector)
        {
            if ((*(0x3B0AEFD) & 1) != 0) {
                x1 = sourceSector;
                x19 = sourceSector;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F71690;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Sector, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SectorFinder));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.EngineExtensions.<>c.<GetNearestBountyBoardToSector>b__9_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineExtensions.<>c));
            *(0x3B0AEFD) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F71690:
            local_c = 0;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1F716A4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1F716A4:
            t1 = UnityEngine.Object.op_Inequality(sourceSector, 0);
            if ((t1 & 1) == 0) {
                x0 = 0;
                goto L_1F717BC;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineExtensions.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.EngineExtensions.<>c);
                x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineExtensions.<>c));
                goto L_1F716DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineExtensions.<>c));
            x0 = typeof(Pixelfactor.IP.Engine.EngineExtensions.<>c);
            x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineExtensions.<>c));
            L_1F716DC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x18) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x18);
                goto L_1F71744;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x20 = &slot(typeof(System.Func<Sector, bool>));
                goto L_1F71700;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x20 = &slot(typeof(System.Func<Sector, bool>));
            L_1F71700:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1F717D0;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Engine.EngineExtensions.<>c.<GetNearestBountyBoardToSector>b__9_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x18) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x18), x0);
            x20 = x0;
            L_1F71744:
            if (MEM32(typeof(Pixelfactor.IP.Engine.SectorFinder) + 0xE0) != 0) goto L_1F7175C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.SectorFinder));
            L_1F7175C:
            t2 = Pixelfactor.IP.Engine.SectorFinder.FindNearestSectorWithinJumpDistanceOfSimple(sourceSector, 4, 0, x20, (sp + 12));
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = t2;
                goto L_1F71790;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = t2;
            L_1F71790:
            t3 = UnityEngine.Object.op_Equality(x19, 0);
            if ((t3 & 1) != 0) {
                x0 = 0;
                goto L_1F717BC;
            }
            if (x19 == 0) {
                x0 = 0;
                goto L_1F717D0;
            }
            if (MEM64(x19 + 0x110) == 0) {
                x0 = 0;
                goto L_1F717D0;
            }
            x0 = MEM64(MEM64(x19 + 0x110) + 0x108);
            L_1F717BC:
            return x0;
            L_1F717D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F717D4 Offset: 0x1F717D4
        public static long GetTotalNonBanditNetWorth(EngineASX engine)
        {
            if ((*(0x3B0AEFE) & 1) != 0) {
                x0 = engine;
                x19 = engine;
                goto L_1F71838;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AEFE) = 1;
            L_1F71838:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (engine == 0) goto L_1F71924;
            if (MEM64(engine + 0x458) == 0) {
                x0 = MEM64(engine + 0x458);
                goto L_1F71924;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(engine + 0x458));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x19 = 0;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            x23 = &slot(typeof(UnityEngine.Object));
            L_1F7188C:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F718F8;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = 0x3b0a000;
                goto L_1F718B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = 0x3b0a000;
            L_1F718B0:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F7188C;
            }
            if (x20 == 0) {
                x0 = t3;
                goto L_1F7191C;
            }
            t4 = Pixelfactor.IP.Engine.Factions.Faction.get_IsValidInGame(x20);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1F7188C;
            }
            if (MEM32(x20 + 0x1B4) == 0x40) {
                x0 = t4;
                goto L_1F7188C;
            }
            t5 = Pixelfactor.IP.Engine.Factions.Faction.GetCachedNetWorth(x20);
            x0 = t5;
            x19 = (t5 + x19);
            goto L_1F7188C;
            L_1F718F8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1F71904:
            return x19;
            L_1F7191C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            x22 = x21;
            L_1F71924:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F71940;
            L_1F71940:
            if (x1 != 1) {
                x20 = x0;
                goto L_1F71974;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t6) == 0) goto L_1F71904;
            il2cpp_helper_0xAF5570(MEM64(t6));
            x20 = x0;
            L_1F71974:
            x21 = 0;
            goto L_1F71980;
            L_1F71980:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_1F71998;
            _Unwind_Resume(x20);
            L_1F71998:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F719A4 Offset: 0x1F719A4
        public static long GetTotalBanditNetWorth(EngineASX engine)
        {
            if ((*(0x3B0AEFF) & 1) != 0) {
                x0 = engine;
                x19 = engine;
                goto L_1F71A08;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AEFF) = 1;
            L_1F71A08:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (engine == 0) goto L_1F71AF4;
            if (MEM64(engine + 0x458) == 0) {
                x0 = MEM64(engine + 0x458);
                goto L_1F71AF4;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(engine + 0x458));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x19 = 0;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            x23 = &slot(typeof(UnityEngine.Object));
            L_1F71A5C:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F71AC8;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = 0x3b0a000;
                goto L_1F71A80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = 0x3b0a000;
            L_1F71A80:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F71A5C;
            }
            if (x20 == 0) {
                x0 = t3;
                goto L_1F71AEC;
            }
            t4 = Pixelfactor.IP.Engine.Factions.Faction.get_IsValidInGame(x20);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1F71A5C;
            }
            if (MEM32(x20 + 0x1B4) != 0x40) {
                x0 = t4;
                goto L_1F71A5C;
            }
            t5 = Pixelfactor.IP.Engine.Factions.Faction.GetCachedNetWorth(x20);
            x0 = t5;
            x19 = (t5 + x19);
            goto L_1F71A5C;
            L_1F71AC8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1F71AD4:
            return x19;
            L_1F71AEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            x22 = x21;
            L_1F71AF4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F71B10;
            L_1F71B10:
            if (x1 != 1) {
                x20 = x0;
                goto L_1F71B44;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t6) == 0) goto L_1F71AD4;
            il2cpp_helper_0xAF5570(MEM64(t6));
            x20 = x0;
            L_1F71B44:
            x21 = 0;
            goto L_1F71B50;
            L_1F71B50:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_1F71B68;
            _Unwind_Resume(x20);
            L_1F71B68:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }
    }
}
