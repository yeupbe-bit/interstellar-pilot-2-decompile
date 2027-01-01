// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Fleets
// TypeDefIndex: 739
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Fleets
{
    public class FleetsHelper
    {
        // ---- Methods ----

        // RVA: 0x1E7EB78 Offset: 0x1E7EB78
        public static IEnumerable<Fleet> GetPlayerFleets(bool includeSingleShips = True)
        {
            if ((*(0x3B0A517) & 1) != 0) {
                x20 = includeSingleShips;
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.Fleets.FleetsHelper.<>c__DisplayClass0_0));
                goto L_1E7EBE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<Fleet>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Fleet, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Fleets.FleetsHelper.<>c__DisplayClass0_0.<GetPlayerFleets>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Fleets.FleetsHelper.<>c__DisplayClass0_0));
            *(0x3B0A517) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.Fleets.FleetsHelper.<>c__DisplayClass0_0));
            L_1E7EBE0:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E7ECBC;
            System.Object.ctor(x0);
            MEM8(x0 + 0x10) = (includeSingleShips & 1);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = x0;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E7EC18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = x0;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E7EC18:
            if (*(0x3B067FB) != 0) goto L_1E7EC38;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1E7EC38:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1E7EC4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1E7EC4C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1E7ECBC;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t1 == 0) {
                x0 = t1;
                goto L_1E7ECBC;
            }
            il2cpp_helper_0xB0EBB0(typeof(System.Func<Fleet, bool>));
            if (x0 == 0) goto L_1E7ECBC;
            System.Func<object, bool>.ctor(x0, x19, methodof(Pixelfactor.IP.UI.Screens.Fleets.FleetsHelper.<>c__DisplayClass0_0.<GetPlayerFleets>b__0()));
            return System.Linq.Enumerable.Where<object>(MEM64(t1 + 0x1A8), x0); // tail call
            L_1E7ECBC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E7ECC8 Offset: 0x1E7ECC8
        public static IEnumerable<Fleet> GetOrderedPlayerFleets(bool includeSingleShips = True)
        {
            if ((*(0x3B0A518) & 1) != 0) {
                x19 = includeSingleShips;
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.Fleets.FleetsHelper.<>c__DisplayClass1_0));
                goto L_1E7ED84;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderBy<Fleet, float>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ThenBy<Fleet, int>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ThenBy<Fleet, string>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Fleet, string>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Fleet, int>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Fleet, float>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Fleets.FleetsHelper.<>c.<GetOrderedPlayerFleets>b__1_1()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Fleets.FleetsHelper.<>c.<GetOrderedPlayerFleets>b__1_2()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Fleets.FleetsHelper.<>c__DisplayClass1_0.<GetOrderedPlayerFleets>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Fleets.FleetsHelper.<>c__DisplayClass1_0));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Fleets.FleetsHelper.<>c));
            *(0x3B0A518) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.Fleets.FleetsHelper.<>c__DisplayClass1_0));
            L_1E7ED84:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E7F00C;
            System.Object.ctor(x0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = x0;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E7EDB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = x0;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E7EDB4:
            if (*(0x3B067FB) != 0) {
                x22 = 0x3b06000;
                goto L_1E7EDD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x22 = 0x3b06000;
            L_1E7EDD4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1E7EDE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1E7EDE8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1E7F00C;
            MEM64(x20 + 0x10) = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
            IL2CPP_WRITE_BARRIER((x20 + 0x10), MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8));
            if (MEM8(x22 + 0x7FB) != 0) goto L_1E7EE20;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_1E7EE20:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1E7EE34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1E7EE34:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1E7F00C;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t1 == 0) {
                x0 = t1;
                goto L_1E7F00C;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(t1) + 0x1B8))(t1, MEM64(MEM64(t1) + 0x1C0), x2, x3, x4, x5, x6, x7);
            MEM64(x20 + 0x18) = f0;
            MEM64(x20 + 0x20) = f1;
            MEM32(x20 + 0x20) = f2;
            t3 = Pixelfactor.IP.UI.Screens.Fleets.FleetsHelper.GetPlayerFleets((includeSingleShips & 1));
            il2cpp_helper_0xB0EBB0(typeof(System.Func<Fleet, float>));
            if (x0 == 0) goto L_1E7F00C;
            System.Func<object, float>.ctor(x0, x20, methodof(Pixelfactor.IP.UI.Screens.Fleets.FleetsHelper.<>c__DisplayClass1_0.<GetOrderedPlayerFleets>b__0()));
            t4 = System.Linq.Enumerable.OrderBy<object, float>(t3, x0);
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.Fleets.FleetsHelper.<>c) + 0xE0) != 0) {
                x19 = t4;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.Fleets.FleetsHelper.<>c));
                x8 = typeof(Pixelfactor.IP.UI.Screens.Fleets.FleetsHelper.<>c);
                goto L_1E7EEDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.Fleets.FleetsHelper.<>c));
            x19 = t4;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.Fleets.FleetsHelper.<>c));
            x8 = typeof(Pixelfactor.IP.UI.Screens.Fleets.FleetsHelper.<>c);
            L_1E7EEDC:
            if (MEM64(MEM64(x8 + 0xB8) + 0x8) != 0) {
                x20 = MEM64(MEM64(x8 + 0xB8) + 0x8);
                goto L_1E7EF48;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x20 = &slot(typeof(System.Func<Fleet, int>));
                goto L_1E7EF04;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x20 = &slot(typeof(System.Func<Fleet, int>));
            x8 = MEM64(x22);
            L_1E7EF04:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1E7F00C;
            System.Func<object, int>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Fleets.FleetsHelper.<>c.<GetOrderedPlayerFleets>b__1_1()));
            MEM64(MEM64(MEM64(x22) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x22) + 0xB8) + 0x8), x0);
            x20 = x0;
            L_1E7EF48:
            t5 = System.Linq.Enumerable.ThenBy<object, int>(x19, x20);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = t5;
                x8 = MEM64(x22);
                goto L_1E7EF7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = t5;
            x8 = MEM64(x22);
            L_1E7EF7C:
            if (MEM64(MEM64(x8 + 0xB8) + 0x10) != 0) {
                x20 = MEM64(MEM64(x8 + 0xB8) + 0x10);
                goto L_1E7EFE8;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x20 = &slot(typeof(System.Func<Fleet, string>));
                goto L_1E7EFA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x20 = &slot(typeof(System.Func<Fleet, string>));
            x8 = MEM64(x22);
            L_1E7EFA4:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1E7F00C;
            System.Func<object, object>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Fleets.FleetsHelper.<>c.<GetOrderedPlayerFleets>b__1_2()));
            MEM64(MEM64(MEM64(x22) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x22) + 0xB8) + 0x10), x0);
            x20 = x0;
            L_1E7EFE8:
            return System.Linq.Enumerable.ThenBy<object, object>(x19, x20); // tail call
            L_1E7F00C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E7F018 Offset: 0x1E7F018
        public static float GetDistanceOfFleetFromLocalUnit(Fleet fleet, Sector localSector, Vector3 localPosition)
        {
            if (fleet == 0) {
                x0 = fleet;
                x1 = localSector;
                x2 = localPosition;
                goto L_1E7F0F0;
            }
            if (MEM64(fleet + 0x20) == 0) {
                x0 = MEM64(fleet + 0x20);
                goto L_1E7F0F0;
            }
            t1 = Pixelfactor.IP.Engine.Sector.GetJumpDistanceToAdjustedForDisconnected(MEM64(fleet + 0x20), localSector);
            if (t1 == 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x19 = fleet;
                goto L_1E7F064;
            }
            x0 = t1;
            goto L_1E7F0DC;
            L_1E7F064:
            t2 = INDIRECT_CALL(MEM64(MEM64(fleet) + 0x1B8))(fleet, MEM64(MEM64(fleet) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (*(0x3B06710) != 0) {
                f11 = f0;
                f12 = f1;
                f13 = f2;
                goto L_1E7F0A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06710) = 1;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            L_1E7F0A0:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f10 = (f10 - f11);
                f8 = (f8 - f13);
                f9 = (f9 - f12);
                x0 = typeof(System.Math);
                goto L_1E7F0C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f10 = (f10 - f11);
            f8 = (f8 - f13);
            f9 = (f9 - f12);
            L_1E7F0C4:
            L_1E7F0DC:
            return x0;
            L_1E7F0F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E7F0F4 Offset: 0x1E7F0F4
        public static bool ShouldShowFleet(Fleet fleet, bool showSingleShips = True)
        {
            if ((*(0x3B0A519) & 1) != 0) {
                x1 = showSingleShips;
                x19 = showSingleShips;
                x20 = fleet;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1E7F13C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A519) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1E7F13C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1E7F14C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1E7F14C:
            t1 = UnityEngine.Object.op_Inequality(fleet, 0);
            if ((t1 & 1) == 0) goto L_1E7F1D4;
            if (fleet == 0) {
                x0 = t1;
                goto L_1E7F1E8;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(fleet) + 0x1C8))(fleet, MEM64(MEM64(fleet) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) goto L_1E7F1D4;
            t3 = Pixelfactor.IP.Engine.Fleet.get_LeaderUnit(fleet);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = t3;
                goto L_1E7F19C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = t3;
            L_1E7F19C:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) goto L_1E7F1D4;
            if (MEM64(fleet + 0x128) == 0) {
                x0 = t4;
                goto L_1E7F1E8;
            }
            if (MEM32(MEM64(fleet + 0x128) + 0x18) < 1) goto L_1E7F1D4;
            x0 = (((MEM32(MEM64(fleet + 0x128) + 0x18) != 1 ? 1 : 0) | showSingleShips) & 1);
            goto L_1E7F1D8;
            L_1E7F1D4:
            x0 = 0;
            L_1E7F1D8:
            return x0;
            L_1E7F1E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E7F1EC Offset: 0x1E7F1EC
        public static bool PlayerHasAnyVisibleFleets(bool includeSingleShips = True)
        {
            if ((*(0x3B0A51A) & 1) != 0) {
                x19 = includeSingleShips;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E7F254;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.GetEnumerator()));
            *(0x3B0A51A) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E7F254:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1E7F26C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1E7F26C:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_1E7F28C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_1E7F28C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1E7F2A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1E7F2A0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1E7F344;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t1 == 0) {
                x0 = t1;
                goto L_1E7F344;
            }
            if (MEM64(t1 + 0x1A8) == 0) {
                x0 = MEM64(t1 + 0x1A8);
                goto L_1E7F344;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(t1 + 0x1A8));
            x0 = t2;
            x19 = (includeSingleShips & 1);
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<Fleet>.Dispose()));
            L_1E7F2E8:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1E7F314;
            }
            t4 = Pixelfactor.IP.UI.Screens.Fleets.FleetsHelper.ShouldShowFleet(0, x19);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1E7F2E8;
            }
            x0 = t4;
            x19 = 1;
            x20 = 4;
            goto L_1E7F31C;
            L_1E7F314:
            x19 = 0;
            x20 = 5;
            L_1E7F31C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1E7F328:
            return ((x20 == 4 ? 1 : 0) & x19);
            L_1E7F344:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E7F34C:
            if (x1 != 1) {
                x20 = x0;
                goto L_1E7F380;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t5) != 0) {
                x19 = MEM64(t5);
                goto L_1E7F388;
            }
            x19 = MEM64(t5);
            x20 = 0;
            goto L_1E7F328;
            L_1E7F380:
            x19 = 0;
            goto L_1E7F394;
            L_1E7F388:
            il2cpp_helper_0xAF5570(x19);
            x20 = x0;
            L_1E7F394:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x19 != 0) goto L_1E7F3AC;
            _Unwind_Resume(x20);
            L_1E7F3AC:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1E7F3B8 Offset: 0x1E7F3B8
        public static void ViewFleet(Fleet fleet)
        {
            if ((*(0x3B0A51B) & 1) != 0) {
                x0 = fleet;
                x19 = fleet;
                goto L_1E7F3E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A51B) = 1;
            L_1E7F3E4:
            if (fleet == 0) goto L_1E7F4B8;
            t1 = Pixelfactor.IP.Engine.Fleet.get_LeaderUnit(fleet);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                goto L_1E7F414;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            L_1E7F414:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if (*(0x3B067FC) != 0) {
                x0 = t2;
                x21 = t2;
                goto L_1E7F448;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x21 = t2;
            L_1E7F448:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E7F4B8;
            if ((x21 & 1) == 0) {
                x20 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
                goto L_1E7F48C;
            }
            t3 = Pixelfactor.IP.Engine.Fleet.get_LeaderUnit(fleet);
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowSectorMapScreenShowingUnit(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), t3); // tail call
            return;
            L_1E7F48C:
            t4 = INDIRECT_CALL(MEM64(MEM64(fleet) + 0x1B8))(fleet, MEM64(MEM64(fleet) + 0x1C0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowSectorMapScreenShowingSectorPosition(x20, MEM64(fleet + 0x20), 0); // tail call
            return;
            L_1E7F4B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E7F4BC Offset: 0x1E7F4BC
        public static void TooManyShipsInFleetMessage()
        {
            if ((*(0x3B0A51C) & 1) != 0) goto L_1E7F4F4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT("Too many ships (Max: {0})" /* string literal */);
            *(0x3B0A51C) = 1;
            L_1E7F4F4:
            if (*(0x3B067FC) != 0) {
                x20 = &slot("Too many ships (Max: {0})" /* string literal */);
                x21 = &slot(typeof(int));
                goto L_1E7F524;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x20 = &slot("Too many ships (Max: {0})" /* string literal */);
            x21 = &slot(typeof(int));
            L_1E7F524:
            local_c = 8;
            il2cpp_helper_0xB0EA88(MEM64(x21));
            t1 = System.String.Format(MEM64(x20), x0);
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x0 = t1;
                goto L_1E7F598;
            }
            Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), t1, 1, 0, 1, 0, 0x202);
            return;
            L_1E7F598:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E7F59C Offset: 0x1E7F59C
        public static bool ShouldShowFleetContextMenu(Unit unit)
        {
            if ((*(0x3B0A51D) & 1) != 0) {
                x19 = unit;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_1E7F5DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0A51D) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_1E7F5DC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1E7F5F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot(typeof(UnityEngine.Object));
            L_1E7F5F4:
            t1 = Pixelfactor.IP.Engine.UnitExtensions.GetFleet(unit);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = t1;
                goto L_1E7F618;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = t1;
            L_1E7F618:
            t2 = UnityEngine.Object.op_Equality(x19, 0);
            return ((-t2) & 1);
        }

        // RVA: 0x1E7F63C Offset: 0x1E7F63C
        public static bool ShouldShowFleetContextMenu(Fleet fleet)
        {
            if ((*(0x3B0A51E) & 1) != 0) {
                x19 = fleet;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1E7F670;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A51E) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1E7F670:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1E7F680;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1E7F680:
            t1 = UnityEngine.Object.op_Equality(fleet, 0);
            return ((-t1) & 1);
        }

        // RVA: 0x1E7F6A4 Offset: 0x1E7F6A4
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
