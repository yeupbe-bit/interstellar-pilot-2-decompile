// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Testing.FactionControl
// TypeDefIndex: 967
// ============================================================================
namespace Pixelfactor.IP.Testing.FactionControl
{
    public static class FactionControlUtil
    {
        // ---- Methods ----

        // RVA: 0x1ECF1E8 Offset: 0x1ECF1E8
        public static void SwitchLocalPlayerFactionTo(Faction faction)
        {
            if ((*(0x3B0A890) & 1) != 0) {
                x19 = faction;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1ECF2A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FleetOrder>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FleetOrder>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FleetOrder>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FleetOrder>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0A890) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1ECF2A8:
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1ECF2C8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1ECF2C8:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_1ECF2E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_1ECF2E8:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1ECF2FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1ECF2FC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1ECF7C0;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_1ECF330;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x24 = &slot(typeof(UnityEngine.Object));
            L_1ECF330:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1ECF76C;
            if (faction == 0) {
                x0 = t2;
                goto L_1ECF7C0;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = MEM64(faction + 0x1A0);
                goto L_1ECF35C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = MEM64(faction + 0x1A0);
            L_1ECF35C:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1ECF3A0;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = MEM64(faction + 0x1A0);
                goto L_1ECF384;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = MEM64(faction + 0x1A0);
            L_1ECF384:
            UnityEngine.Object.DestroyImmediate(x20);
            Pixelfactor.IP.Engine.Factions.Faction.set_FactionAI(faction, 0);
            L_1ECF3A0:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1ECF3B0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1ECF3B0:
            if (MEM8(x21 + 0x7FB) != 0) goto L_1ECF3CC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_1ECF3CC:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1ECF3E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1ECF3E0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1ECF7C0;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.get_LocalPilottedUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = t4;
                goto L_1ECF40C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = t4;
            L_1ECF40C:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) goto L_1ECF444;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) goto L_1ECF438;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_1ECF438:
            Pixelfactor.IP.UI.Screens.OrdersHelper.StopUnitAndCancelAutoPilot(x20);
            L_1ECF444:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1ECF454;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1ECF454:
            if (MEM8(x21 + 0x7FB) != 0) goto L_1ECF470;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_1ECF470:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1ECF484;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1ECF484:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1ECF7C0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) == 0) goto L_1ECF7C0;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) + 0x48) == 0) {
                x0 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) + 0x48);
                goto L_1ECF7C0;
            }
            Pixelfactor.IP.Engine.Person.set_Faction(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) + 0x48), faction);
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_1ECF4BC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_1ECF4BC:
            t6 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t6 & 1) == 0) goto L_1ECF4E4;
            if (x20 == 0) {
                x0 = t6;
                goto L_1ECF7C0;
            }
            Pixelfactor.IP.Engine.Unit.set_Faction(x20, faction);
            L_1ECF4E4:
            Pixelfactor.IP.Testing.FactionControl.FactionControlUtil.SetupFactionForPlayerControl(faction);
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1ECF4FC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1ECF4FC:
            if (MEM8(x21 + 0x7FB) != 0) goto L_1ECF518;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_1ECF518:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1ECF52C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1ECF52C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1ECF7C0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678);
                goto L_1ECF7C0;
            }
            Pixelfactor.IP.Engine.WorldBase.CalculateSectorSecurityLevels(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678));
            if (MEM64(faction + 0x1A8) == 0) {
                x0 = MEM64(faction + 0x1A8);
                goto L_1ECF7C0;
            }
            t7 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(faction + 0x1A8));
            local_40 = local_8;
            local_50 = local_18;
            x0 = t7;
            x25 = 1;
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<FleetOrder>.Dispose()));
            x27 = &slot(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            x28 = &slot(methodof(System.Collections.Generic.List<FleetOrder>.GetEnumerator()));
            L_1ECF598:
            t8 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_1ECF6A8;
            }
            if (x20 == 0) {
                x0 = t8;
                goto L_1ECF7B8;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = MEM64(x20 + 0x110);
                goto L_1ECF5C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = MEM64(x20 + 0x110);
            L_1ECF5C4:
            t9 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t9 & 1) == 0) goto L_1ECF5FC;
            if (MEM64(x20 + 0x110) == 0) {
                x0 = t9;
                goto L_1ECF7C4;
            }
            if (MEM64(MEM64(x20 + 0x110) + 0x40) == 0) {
                x0 = t9;
                goto L_1ECF7C8;
            }
            MEM32(MEM64(MEM64(x20 + 0x110) + 0x40) + 0x30) = 0;
            MEM8(MEM64(MEM64(x20 + 0x110) + 0x40) + 0x28) = 0;
            if (MEM32(MEM64(MEM64(x20 + 0x110) + 0x40) + 0x38) != 0) {
                x8 = MEM64(MEM64(x20 + 0x110) + 0x40);
                goto L_1ECF5FC;
            }
            MEM32(MEM64(MEM64(x20 + 0x110) + 0x40) + 0x38) = x25;
            x8 = MEM64(MEM64(x20 + 0x110) + 0x40);
            L_1ECF5FC:
            if (MEM64(x20 + 0x180) == 0) {
                x0 = MEM64(x20 + 0x180);
                goto L_1ECF7BC;
            }
            t10 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(x20 + 0x180));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t10;
            L_1ECF620:
            t11 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t11 & 1) == 0) {
                x0 = t11;
                goto L_1ECF650;
            }
            if (local_18 == 0) {
                x0 = t11;
                goto L_1ECF680;
            }
            MEM32(local_18 + 0x30) = 0;
            MEM8(local_18 + 0x28) = 0;
            if (MEM32(local_18 + 0x38) != 0) {
                x0 = t11;
                goto L_1ECF620;
            }
            MEM32(local_18 + 0x38) = x25;
            x0 = t11;
            goto L_1ECF620;
            L_1ECF650:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (0 != 0) {
                x21 = 0;
                goto L_1ECF7B0;
            }
            if (11 == 11) goto L_1ECF674;
            if (11 != 0) goto L_1ECF758;
            L_1ECF674:
            Pixelfactor.IP.Testing.FactionControl.FactionControlUtil.SetupFleetForPlayerControl(x20);
            goto L_1ECF598;
            L_1ECF680:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1ECF7B0;
            L_1ECF6A8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            L_1ECF6BC:
            Pixelfactor.IP.Engine.Factions.Faction.CreateStatsIfNull(faction);
            Pixelfactor.IP.Engine.Factions.Faction.ClearGeneratedName(faction);
            Pixelfactor.IP.Engine.Factions.Faction.RemoveRankingSystemCompletely(faction);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = 0x3b06000;
                goto L_1ECF6F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = 0x3b06000;
            L_1ECF6F4:
            if (MEM8(x20 + 0x7FB) != 0) goto L_1ECF710;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x20 + 0x7FB) = 1;
            L_1ECF710:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1ECF724;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1ECF724:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1ECF7C0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) == 0) goto L_1ECF7C0;
            Pixelfactor.IP.Engine.Factions.Faction.set_LeaderPerson(faction, MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) + 0x48));
            Pixelfactor.IP.Engine.Factions.Faction.RemoveAllPlacedBounty(faction);
            goto L_1ECF76C;
            L_1ECF758:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            L_1ECF76C:
            return;
            L_1ECF7B0:
            il2cpp_helper_0xAF5570(x21);
            L_1ECF7B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1ECF7BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1ECF7C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1ECF7C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1ECF7C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1ECF800;
            L_1ECF800:
            local_0 = x0;
            if (x1 != 1) goto L_1ECF840;
            t12 = __cxa_begin_catch(x0);
            t13 = __cxa_end_catch(t12);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t12) == 0) goto L_1ECF6BC;
            il2cpp_helper_0xAF5570(MEM64(t12));
            L_1ECF840:
            x20 = 0;
            goto L_1ECF84C;
            L_1ECF84C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x20 != 0) goto L_1ECF86C;
            _Unwind_Resume(x0);
            L_1ECF86C:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1ECF878 Offset: 0x1ECF878
        private static void SetupFactionForPlayerControl(Faction faction)
        {
            if ((*(0x3B0A891) & 1) != 0) {
                x0 = faction;
                x19 = faction;
                goto L_1ECF8B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Clear()));
            *(0x3B0A891) = 1;
            L_1ECF8B0:
            if (faction == 0) goto L_1ECF95C;
            if (MEM64(faction + 0xF0) == 0) {
                x0 = MEM64(faction + 0xF0);
                goto L_1ECF95C;
            }
            System.Collections.Generic.HashSet<int>.Clear(MEM64(faction + 0xF0));
            MEM32(faction + 0x1B4) = 0x4000;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1ECF8EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1ECF8EC:
            if (*(0x3B07B16) != 0) goto L_1ECF90C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1ECF90C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1ECF920;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1ECF920:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1ECF95C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0xD8) == 0) goto L_1ECF95C;
            MEM8(faction + 0x1F1) = 1;
            MEM32(faction + 0x14C) = 0x3f000000;
            MEM32(faction + 0x148) = MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0xD8) + 0x148);
            MEM32(faction + 0x154) = 0x3f000000;
            return;
            L_1ECF95C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ECFC08 Offset: 0x1ECFC08
        public static void SwitchLocalPlayerFactionToAndDestroyExisting(Faction faction)
        {
            if ((*(0x3B0A892) & 1) != 0) {
                x19 = faction;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1ECFC3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0A892) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1ECFC3C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1ECFC4C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1ECFC4C:
            if (*(0x3B067FB) != 0) goto L_1ECFC6C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1ECFC6C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1ECFC80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1ECFC80:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1ECFCC4;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            Pixelfactor.IP.Testing.FactionControl.FactionControlUtil.SwitchLocalPlayerFactionTo(faction);
            if (t1 == 0) goto L_1ECFCC4;
            Pixelfactor.IP.Engine.Factions.Faction.DestroyAllFactionPeople(t1);
            Pixelfactor.IP.Engine.Factions.Faction.SafeDestroy(t1); // tail call
            return;
            L_1ECFCC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ECFCC8 Offset: 0x1ECFCC8
        public static void SwitchLocalPlayerFactionToAndAutomateExisting(Faction faction)
        {
            if ((*(0x3B0A893) & 1) != 0) {
                x19 = faction;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1ECFCFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0A893) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1ECFCFC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1ECFD0C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1ECFD0C:
            if (*(0x3B067FB) != 0) goto L_1ECFD2C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1ECFD2C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1ECFD40;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1ECFD40:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1ECFD70;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            Pixelfactor.IP.Testing.FactionControl.FactionControlUtil.SwitchLocalPlayerFactionTo(faction);
            Pixelfactor.IP.Testing.FactionControl.FactionControlUtil.AutomateFaction(t1); // tail call
            return;
            L_1ECFD70:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ECFD74 Offset: 0x1ECFD74
        public static void AutomateFaction(Faction faction)
        {
            if (faction == 0) {
                x0 = faction;
                goto L_1ECFDC0;
            }
            t1 = Pixelfactor.IP.Engine.Factions.Faction.get_IsCivilianFromFactionType(faction);
            MEM32(faction + 0x1B4) = 0x8000;
            MEM8(faction + 0x1B0) = (t1 & 1);
            Pixelfactor.IP.Engine.Factions.Faction.CreateAndInitFactionAIFromType(faction, 5);
            Pixelfactor.IP.Scenarios.FactionSpawner.AssignFactionName(faction, 0x8000);
            Pixelfactor.IP.Testing.FactionControl.FactionControlUtil.SetupFactionForAIControl(faction); // tail call
            return;
            L_1ECFDC0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ED0058 Offset: 0x1ED0058
        private static void SetupFactionForAIControl(Faction faction)
        {
            if ((*(0x3B0A894) & 1) != 0) {
                x0 = faction;
                x19 = faction;
                goto L_1ED010C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FleetOrder>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FleetOrder>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FleetOrder>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FleetOrder>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A894) = 1;
            L_1ED010C:
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (faction == 0) goto L_1ED0458;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(faction + 0x140);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1ED013C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(faction + 0x140);
            x21 = &slot(typeof(UnityEngine.Object));
            L_1ED013C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1ED0170;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(faction + 0x140);
                goto L_1ED0164;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(faction + 0x140);
            L_1ED0164:
            UnityEngine.Object.Destroy(x20);
            L_1ED0170:
            if (MEM64(faction + 0xF0) == 0) {
                x0 = MEM64(faction + 0xF0);
                goto L_1ED0458;
            }
            System.Collections.Generic.HashSet<int>.Clear(MEM64(faction + 0xF0));
            t2 = Pixelfactor.IP.Scenarios.FactionSpawner.GetRandomTradeEfficiency();
            MEM32(faction + 0x148) = t2;
            Pixelfactor.IP.Engine.Factions.Faction.RemoveRankingSystemCompletely(faction);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(faction + 0x1D0);
                goto L_1ED01B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(faction + 0x1D0);
            L_1ED01B0:
            t3 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t3 & 1) == 0) goto L_1ED0234;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1ED01DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1ED01DC:
            if (*(0x3B07B16) != 0) {
                x22 = 0x3b07000;
                goto L_1ED01FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x22 = 0x3b07000;
            L_1ED01FC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1ED0210;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1ED0210:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1ED0458;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1ED0458;
            MEM64((faction + 0x1d0)) = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x5B0);
            IL2CPP_WRITE_BARRIER((faction + 0x1d0), MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x5B0));
            L_1ED0234:
            if (MEM64(faction + 0x1A0) == 0) {
                x0 = MEM64(faction + 0x1A0);
                goto L_1ED0458;
            }
            Pixelfactor.IP.Engine.Factions.FactionAIBase.TryCreateOrPickLeaderIfNone(MEM64(faction + 0x1A0));
            if (MEM64(faction + 0x1A0) == 0) {
                x0 = MEM64(faction + 0x1A0);
                goto L_1ED0458;
            }
            Pixelfactor.IP.Engine.Factions.FactionAIBase.PlaceLeaderAtBestStation(MEM64(faction + 0x1A0));
            if (MEM64(faction + 0x1A0) == 0) {
                x0 = MEM64(faction + 0x1A0);
                goto L_1ED0458;
            }
            Pixelfactor.IP.Engine.Factions.FactionAIBase.AssignAllPilotRanks(MEM64(faction + 0x1A0), 0);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(faction + 0x88);
                goto L_1ED027C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(faction + 0x88);
            L_1ED027C:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_1ED02B0;
            if (MEM64(faction + 0x88) == 0) {
                x0 = t4;
                goto L_1ED0458;
            }
            MEM32(faction + 0x154) = MEM32(MEM64(faction + 0x88) + 0x9C);
            MEM64((faction + 0x14c)) = MEM64(MEM64(faction + 0x88) + 0x94);
            L_1ED02B0:
            if (MEM64(faction + 0x1A8) == 0) {
                x0 = MEM64(faction + 0x1A8);
                goto L_1ED0458;
            }
            t5 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(faction + 0x1A8));
            local_40 = local_8;
            local_50 = local_18;
            x0 = t5;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Fleet>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<FleetOrder>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            x25 = &slot(methodof(System.Collections.Generic.List<FleetOrder>.GetEnumerator()));
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<FleetOrder>.MoveNext()));
            L_1ED0304:
            t6 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_1ED03F8;
            }
            if (x20 == 0) {
                x0 = t6;
                goto L_1ED0444;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = MEM64(x20 + 0x110);
                goto L_1ED0330;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = MEM64(x20 + 0x110);
            L_1ED0330:
            t7 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t7 & 1) == 0) goto L_1ED0364;
            if (MEM64(x20 + 0x110) == 0) {
                x0 = MEM64(x20 + 0x110);
                goto L_1ED0454;
            }
            t8 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.get_TimeElapsed(MEM64(x20 + 0x110));
            Pixelfactor.IP.Testing.FactionControl.FactionControlUtil.SetupOrderForAI(MEM64(MEM64(x20 + 0x110) + 0x40), x1);
            L_1ED0364:
            if (MEM64(x20 + 0x180) == 0) {
                x0 = MEM64(x20 + 0x180);
                goto L_1ED0448;
            }
            t9 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(x20 + 0x180));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t9;
            L_1ED0388:
            t10 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t10 & 1) == 0) {
                x0 = t10;
                goto L_1ED03A8;
            }
            Pixelfactor.IP.Testing.FactionControl.FactionControlUtil.SetupOrderForAI(local_18, x1);
            goto L_1ED0388;
            L_1ED03A8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (0 != 0) {
                x20 = 0;
                goto L_1ED044C;
            }
            if (5 == 5) goto L_1ED0304;
            if (5 == 0) goto L_1ED0304;
            goto L_1ED03F8;
            L_1ED03F8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            L_1ED0404:
            return;
            L_1ED0444:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1ED0448:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1ED044C:
            il2cpp_helper_0xAF5570(x20);
            L_1ED0454:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1ED0458:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1ED048C;
            L_1ED048C:
            if (x1 != 1) {
                x19 = x0;
                goto L_1ED04C0;
            }
            t11 = __cxa_begin_catch(x0);
            t12 = __cxa_end_catch(t11);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t11) == 0) goto L_1ED0404;
            il2cpp_helper_0xAF5570(MEM64(t11));
            x19 = x0;
            L_1ED04C0:
            x20 = 0;
            goto L_1ED04CC;
            L_1ED04CC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x20 != 0) goto L_1ED04E4;
            _Unwind_Resume(x19);
            L_1ED04E4:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1ED0688 Offset: 0x1ED0688
        public static void LeaveCurrentPlayerFactionAndAutomate(out Faction oldPlayerFaction, out Faction newPlayerFaction)
        {
            if ((*(0x3B0A895) & 1) != 0) {
                x1 = newPlayerFaction;
                x19 = oldPlayerFaction;
                x20 = newPlayerFaction;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1ED06FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Object.Instantiate<Faction>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0A895) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1ED06FC:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1ED070C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1ED070C:
            if (*(0x3B067FB) != 0) {
                x24 = 0x3b06000;
                goto L_1ED072C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x24 = 0x3b06000;
            L_1ED072C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1ED0740;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1ED0740:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1ED0A04;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            MEM64(oldPlayerFaction) = t1;
            IL2CPP_WRITE_BARRIER(oldPlayerFaction, t1);
            if (MEM8(x24 + 0x7FB) != 0) goto L_1ED0780;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x24 + 0x7FB) = 1;
            L_1ED0780:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1ED0794;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1ED0794:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1ED0A04;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalPilottedUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = t2;
                x25 = &slot(typeof(UnityEngine.Object));
                goto L_1ED07C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = t2;
            x25 = &slot(typeof(UnityEngine.Object));
            L_1ED07C8:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1ED0808;
            }
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1ED07FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1ED07FC:
            Pixelfactor.IP.UI.Screens.OrdersHelper.StopUnitAndCancelAutoPilot(x21);
            L_1ED0808:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1ED0818;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1ED0818:
            if (*(0x3B07B16) != 0) goto L_1ED0838;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1ED0838:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1ED084C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1ED084C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1ED0A04;
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x22 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0xD8);
                x26 = &slot(methodof(UnityEngine.Object.Instantiate<Faction>()));
                goto L_1ED0874;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x22 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0xD8);
            x26 = &slot(methodof(UnityEngine.Object.Instantiate<Faction>()));
            L_1ED0874:
            t4 = UnityEngine.Object.Instantiate<object>(x22);
            MEM64(newPlayerFaction) = t4;
            IL2CPP_WRITE_BARRIER(newPlayerFaction, t4);
            if (MEM64(newPlayerFaction) == 0) {
                x0 = MEM64(newPlayerFaction);
                goto L_1ED0A04;
            }
            MEM32(MEM64(newPlayerFaction) + 0x1F4) = -1;
            Pixelfactor.IP.Engine.Factions.Faction.Init(MEM64(newPlayerFaction));
            if (MEM64(newPlayerFaction) == 0) {
                x0 = MEM64(newPlayerFaction);
                goto L_1ED0A04;
            }
            Pixelfactor.IP.Engine.Factions.Faction.set_Credits(MEM64(newPlayerFaction), 0x7530);
            t5 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t5 & 1) == 0) goto L_1ED08E4;
            if (x21 == 0) {
                x0 = t5;
                goto L_1ED0A04;
            }
            Pixelfactor.IP.Engine.Unit.set_Faction(x21, MEM64(newPlayerFaction));
            L_1ED08E4:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1ED08F4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1ED08F4:
            if (MEM8(x24 + 0x7FB) != 0) goto L_1ED0910;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x24 + 0x7FB) = 1;
            L_1ED0910:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1ED0924;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1ED0924:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1ED0A04;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) == 0) goto L_1ED0A04;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) + 0x48) == 0) {
                x0 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) + 0x48);
                goto L_1ED0A04;
            }
            Pixelfactor.IP.Engine.Person.set_Faction(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) + 0x48), MEM64(newPlayerFaction));
            if (MEM8(x24 + 0x7FB) != 0) {
                x20 = MEM64(newPlayerFaction);
                goto L_1ED096C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x24 + 0x7FB) = 1;
            x20 = MEM64(newPlayerFaction);
            L_1ED096C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1ED0980;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1ED0980:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1ED0A04;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) == 0) goto L_1ED0A04;
            if (x20 == 0) goto L_1ED0A04;
            Pixelfactor.IP.Engine.Factions.Faction.set_LeaderPerson(x20, MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) + 0x48));
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x20 = MEM64(oldPlayerFaction);
                goto L_1ED09BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x20 = MEM64(oldPlayerFaction);
            L_1ED09BC:
            t6 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t6 & 1) == 0) goto L_1ED09EC;
            Pixelfactor.IP.Testing.FactionControl.FactionControlUtil.AutomateFaction(MEM64(oldPlayerFaction)); // tail call
            return;
            L_1ED09EC:
            return;
            L_1ED0A04:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ECF98C Offset: 0x1ECF98C
        private static void SetupFleetForPlayerControl(Fleet fleet)
        {
            if ((*(0x3B0A896) & 1) != 0) {
                x0 = fleet;
                x20 = fleet;
                goto L_1ECF9BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0A896) = 1;
            L_1ECF9BC:
            if (fleet == 0) goto L_1ECFC04;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x22 = MEM64(fleet + 0xC8);
                goto L_1ECF9DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x22 = MEM64(fleet + 0xC8);
            L_1ECF9DC:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_1ECF9FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_1ECF9FC:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1ECFA10;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1ECFA10:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1ECFC04;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x668) == 0) goto L_1ECFC04;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x668) + 0xC8) == 0) goto L_1ECFC04;
            if (x22 == 0) goto L_1ECFC04;
            MEM32(x22 + 0x30) = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x668) + 0xC8) + 0x30);
            if (MEM8(x21 + 0x7FB) != 0) {
                x22 = MEM64(fleet + 0xC8);
                goto L_1ECFA58;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x21 + 0x7FB) = 1;
            x0 = MEM64(x19);
            x22 = MEM64(fleet + 0xC8);
            L_1ECFA58:
            if (MEM32(x0 + 0xE0) != 0) goto L_1ECFA68;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x19);
            L_1ECFA68:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1ECFC04;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x668) == 0) goto L_1ECFC04;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x668) + 0xC8) == 0) goto L_1ECFC04;
            if (x22 == 0) goto L_1ECFC04;
            MEM8(x22 + 0x2C) = MEM8(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x668) + 0xC8) + 0x2C);
            if (MEM8(x21 + 0x7FB) != 0) {
                x22 = MEM64(fleet + 0xC8);
                goto L_1ECFAB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x21 + 0x7FB) = 1;
            x0 = MEM64(x19);
            x22 = MEM64(fleet + 0xC8);
            L_1ECFAB0:
            if (MEM32(x0 + 0xE0) != 0) goto L_1ECFAC0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x19);
            L_1ECFAC0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1ECFC04;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x668) == 0) goto L_1ECFC04;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x668) + 0xC8) == 0) goto L_1ECFC04;
            if (x22 == 0) goto L_1ECFC04;
            MEM32(x22 + 0x40) = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x668) + 0xC8) + 0x40);
            MEM32(fleet + 0x40) = 0;
            if (MEM8(x21 + 0x7FB) != 0) {
                x22 = MEM64(fleet + 0xC8);
                goto L_1ECFB0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x21 + 0x7FB) = 1;
            x0 = MEM64(x19);
            x22 = MEM64(fleet + 0xC8);
            L_1ECFB0C:
            if (MEM32(x0 + 0xE0) != 0) goto L_1ECFB1C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x19);
            L_1ECFB1C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1ECFC04;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x668) == 0) goto L_1ECFC04;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x668) + 0xC8) == 0) goto L_1ECFC04;
            if (x22 == 0) goto L_1ECFC04;
            MEM32(x22 + 0x24) = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x668) + 0xC8) + 0x24);
            if (MEM8(x21 + 0x7FB) != 0) {
                x22 = MEM64(fleet + 0xC8);
                goto L_1ECFB64;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x21 + 0x7FB) = 1;
            x0 = MEM64(x19);
            x22 = MEM64(fleet + 0xC8);
            L_1ECFB64:
            if (MEM32(x0 + 0xE0) != 0) goto L_1ECFB74;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x19);
            L_1ECFB74:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1ECFC04;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x668) == 0) goto L_1ECFC04;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x668) + 0xC8) == 0) goto L_1ECFC04;
            if (x22 == 0) goto L_1ECFC04;
            MEM32(x22 + 0x28) = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x668) + 0xC8) + 0x28);
            if (MEM8(x21 + 0x7FB) != 0) {
                x20 = MEM64(fleet + 0xC8);
                goto L_1ECFBBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x21 + 0x7FB) = 1;
            x0 = MEM64(x19);
            x20 = MEM64(fleet + 0xC8);
            L_1ECFBBC:
            if (MEM32(x0 + 0xE0) != 0) goto L_1ECFBCC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x19);
            L_1ECFBCC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1ECFC04;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x668) == 0) goto L_1ECFC04;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x668) + 0xC8) == 0) goto L_1ECFC04;
            if (x20 == 0) goto L_1ECFC04;
            MEM32(x20 + 0x20) = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x668) + 0xC8) + 0x20);
            return;
            L_1ECFC04:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ECF960 Offset: 0x1ECF960
        private static void SetupOrderForPlayer(FleetOrder queuedOrder)
        {
            if (queuedOrder == 0) {
                x0 = queuedOrder;
                goto L_1ECF988;
            }
            MEM32(queuedOrder + 0x30) = 0;
            MEM8(queuedOrder + 0x28) = 0;
            if (MEM32(queuedOrder + 0x38) != 0) goto L_1ECF980;
            MEM32(queuedOrder + 0x38) = 1;
            L_1ECF980:
            return;
            L_1ECF988:
            IL2CPP_THROW_NULL_REFERENCE(queuedOrder);
        }

        // RVA: 0x1ED0620 Offset: 0x1ED0620
        private static void SetupOrderForAI(FleetOrder queuedOrder, float elapsedTime)
        {
            if (queuedOrder == 0) {
                x0 = queuedOrder;
                x1 = elapsedTime;
                goto L_1ED0684;
            }
            MEM8(queuedOrder + 0x28) = 1;
            if (MEM32(queuedOrder + 0x30) != 0) goto L_1ED0678;
            t1 = UnityEngine.Random.Range(0, elapsedTime);
            t2 = INDIRECT_CALL(MEM64(MEM64(queuedOrder) + 0x178))(queuedOrder, MEM64(MEM64(queuedOrder) + 0x180), x2, x3, x4, x5, x6, x7);
            MEM32(queuedOrder + 0x30) = ((t1 * f0) + f0);
            L_1ED0678:
            return;
            L_1ED0684:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
