// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Intel
// TypeDefIndex: 2242
// ============================================================================
namespace Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Intel
{
    public class BuySectorIntelOption : DynamicCommsStageOption
    {
        // ---- Fields ----
        private ICommsController commsController; // 0x28
        public List<Sector> Sectors; // 0x30

        // ---- Methods ----

        // RVA: 0x213B6E0 Offset: 0x213B6E0
        public override void Select(ICommsController commsController)
        {
            if ((*(0x3B0BE99) & 1) != 0) {
                x19 = this;
                x20 = commsController;
                goto L_213B71C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<UniverseMapScreen>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Intel.BuySectorIntelOption.<Select>b__2_0()));
            *(0x3B0BE99) = 1;
            L_213B71C:
            this.commsController = commsController;
            IL2CPP_WRITE_BARRIER((this + 0x28), commsController);
            if (*(0x3B067FC) != 0) goto L_213B74C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_213B74C:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_213B7B4;
            il2cpp_helper_0xB0EBB0(typeof(System.Action<UniverseMapScreen>));
            if (x0 == 0) goto L_213B7B4;
            System.Action<object>.ctor(x0, this, methodof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Intel.BuySectorIntelOption.<Select>b__2_0()));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowCustomUniverseMapScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), x0, 0); // tail call
            return;
            L_213B7B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x213B7B8 Offset: 0x213B7B8
        private void PopulateVisibleSectors(UniverseMapScreen universeMap)
        {
            if ((*(0x3B0BE9A) & 1) != 0) {
                x19 = universeMap;
                x20 = &slot(methodof(System.Linq.Enumerable.ToList<Sector>()));
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x22 = this;
                x23 = 0x3b0b000;
                goto L_213B86C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<Sector>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<int>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<int>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<int>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.Contains()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BE9A) = 1;
            x20 = &slot(methodof(System.Linq.Enumerable.ToList<Sector>()));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x23 = 0x3b0b000;
            L_213B86C:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            t1 = System.Linq.Enumerable.ToList<object>(this.Sectors);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t1;
                goto L_213B898;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t1;
            L_213B898:
            if (*(0x3B067FB) != 0) {
                x24 = 0x3b06000;
                goto L_213B8B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x24 = 0x3b06000;
            L_213B8B8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_213B8CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_213B8CC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_213BC10;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalPlayerSector(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x23 = t2;
                goto L_213B900;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x23 = t2;
            L_213B900:
            t3 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t3 & 1) == 0) {
                x25 = &slot(methodof(System.Collections.Generic.List<Sector>.Contains()));
                x26 = &slot(methodof(System.Collections.Generic.List<Sector>.Add()));
                goto L_213BA44;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x22 = this.Sectors;
                x25 = &slot(methodof(System.Collections.Generic.List<Sector>.Contains()));
                x26 = &slot(methodof(System.Collections.Generic.List<Sector>.Add()));
                goto L_213B938;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x22 = this.Sectors;
            x25 = &slot(methodof(System.Collections.Generic.List<Sector>.Contains()));
            x26 = &slot(methodof(System.Collections.Generic.List<Sector>.Add()));
            L_213B938:
            if (MEM8(x24 + 0x7FB) != 0) goto L_213B954;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x24 + 0x7FB) = 1;
            L_213B954:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_213B968;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_213B968:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_213BC10;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.get_LocalPlayerSector(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (x22 == 0) {
                x0 = t4;
                goto L_213BC10;
            }
            t5 = System.Collections.Generic.List<object>.Contains(x22, t4);
            if ((t5 & 1) != 0) goto L_213BA44;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_213B9A4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_213B9A4:
            if (MEM8(x24 + 0x7FB) != 0) goto L_213B9C0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x24 + 0x7FB) = 1;
            L_213B9C0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_213B9D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_213B9D4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_213BC10;
            }
            t6 = Pixelfactor.IP.Engine.EngineASX.get_LocalPlayerSector(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (x20 == 0) {
                x0 = t6;
                goto L_213BC10;
            }
            MEM32(x20 + 0x1C) = (MEM32(x20 + 0x1C) + 1);
            if (MEM64(x20 + 0x10) == 0) {
                x0 = t6;
                goto L_213BC10;
            }
            if (MEM64(x20 + 0x18) >= MEM32(MEM64(x20 + 0x10) + 0x18)) {
                x1 = t6;
                x9 = MEM64(x26);
                goto L_213BA30;
            }
            MEM32(x20 + 0x18) = (MEM64(x20 + 0x18) + 1);
            MEM64((MEM64(x20 + 0x10) + MEM64(x20 + 0x18)) + 0x20) = t6;
            IL2CPP_WRITE_BARRIER(((MEM64(x20 + 0x10) + MEM64(x20 + 0x18)) + 0x20), t6);
            goto L_213BA44;
            L_213BA30:
            System.Collections.Generic.List<object>.AddWithResize(x20, x1);
            L_213BA44:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_213BA54;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_213BA54:
            if (MEM8(x24 + 0x7FB) != 0) goto L_213BA70;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x24 + 0x7FB) = 1;
            L_213BA70:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_213BA84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_213BA84:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_213BC10;
            }
            t7 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t7 == 0) {
                x0 = t7;
                goto L_213BC10;
            }
            if (MEM64(t7 + 0xA0) == 0) {
                x0 = t7;
                goto L_213BC10;
            }
            if (MEM64(MEM64(t7 + 0xA0) + 0x38) == 0) {
                x0 = MEM64(MEM64(t7 + 0xA0) + 0x38);
                goto L_213BC10;
            }
            t8 = System.Collections.Generic.HashSet<int>.GetEnumerator(MEM64(MEM64(t7 + 0xA0) + 0x38));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t8;
            x23 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<int>.Dispose()));
            x27 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<int>.MoveNext()));
            x28 = 1;
            L_213BAE4:
            t9 = System.Collections.Generic.HashSet.Enumerator<int>.MoveNext((sp + 0x20));
            if ((t9 & 1) == 0) {
                x0 = t9;
                goto L_213BBC4;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_213BB08;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_213BB08:
            if (MEM8(x24 + 0x7FB) != 0) goto L_213BB1C;
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x24 + 0x7FB) = x28;
            L_213BB1C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_213BB30;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_213BB30:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_213BC04;
            }
            t10 = Pixelfactor.IP.Engine.EngineASX.GetSectorById(MEM64(MEM64(x0 + 0xB8) + 0x10), x22);
            if (x20 == 0) {
                x0 = t10;
                goto L_213BC08;
            }
            t11 = System.Collections.Generic.List<object>.Contains(x20, t10);
            if ((t11 & 1) != 0) {
                x0 = t11;
                goto L_213BAE4;
            }
            MEM32(x20 + 0x1C) = (MEM32(x20 + 0x1C) + 1);
            if (MEM64(x20 + 0x10) == 0) {
                x0 = t11;
                goto L_213BC0C;
            }
            if (MEM64(x20 + 0x18) >= MEM32(MEM64(x20 + 0x10) + 0x18)) {
                x22 = t10;
                x9 = MEM64(x26);
                goto L_213BBA8;
            }
            MEM32(x20 + 0x18) = (MEM64(x20 + 0x18) + 1);
            MEM64((MEM64(x20 + 0x10) + MEM64(x20 + 0x18)) + 0x20) = t10;
            IL2CPP_WRITE_BARRIER(((MEM64(x20 + 0x10) + MEM64(x20 + 0x18)) + 0x20), t10);
            goto L_213BAE4;
            L_213BBA8:
            System.Collections.Generic.List<object>.AddWithResize(x20, x22);
            goto L_213BAE4;
            L_213BBC4:
            System.Collections.Generic.HashSet.Enumerator<int>.Dispose((sp + 0x20));
            L_213BBD0:
            if (universeMap == 0) goto L_213BC10;
            MEM64(universeMap + 0xC0) = x20;
            IL2CPP_WRITE_BARRIER((universeMap + 0xC0), x20);
            return;
            L_213BC04:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_213BC08:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_213BC0C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_213BC10:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_213BC34;
            L_213BC34:
            if (x1 != 1) {
                x21 = x0;
                goto L_213BC68;
            }
            t12 = __cxa_begin_catch(x0);
            t13 = __cxa_end_catch(t12);
            System.Collections.Generic.HashSet.Enumerator<int>.Dispose((sp + 0x20));
            if (MEM64(t12) == 0) goto L_213BBD0;
            il2cpp_helper_0xAF5570(MEM64(t12));
            x21 = x0;
            L_213BC68:
            x22 = 0;
            goto L_213BC74;
            L_213BC74:
            System.Collections.Generic.HashSet.Enumerator<int>.Dispose((sp + 0x20));
            if (x22 != 0) goto L_213BC8C;
            _Unwind_Resume(x21);
            L_213BC8C:
            il2cpp_helper_0xAF5570(x22);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x213BC98 Offset: 0x213BC98
        private void SectorPicked(UniverseMapScreen sender, Sector selectedSector)
        {
            if ((*(0x3B0BE9B) & 1) != 0) {
                x1 = sender;
                x2 = selectedSector;
                x20 = this;
                x21 = selectedSector;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_213BCF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Intel.BuySectorIntelConfirmStage));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsHandler));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.ICommsController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BE9B) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_213BCF8:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_213BD08;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_213BD08:
            t1 = UnityEngine.Object.op_Inequality(selectedSector, 0);
            if ((t1 & 1) == 0) goto L_213BD98;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Intel.BuySectorIntelConfirmStage));
            if (x0 == 0) goto L_213BE80;
            Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Intel.BuySectorIntelConfirmStage.ctor(x0);
            MEM64(x0 + 0x20) = selectedSector;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), selectedSector);
            if (this.commsController == 0) goto L_213BE80;
            if (MEM16(MEM64(this.commsController) + 0x12A) == 0) {
                x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsController);
                x19 = x0;
                x21 = this.commsController;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.Comms.ICommsController));
                goto L_213BD88;
            }
            x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsController);
            x10 = (MEM64(MEM64(this.commsController) + 0xB0) + 8);
            x19 = x0;
            x21 = this.commsController;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.Comms.ICommsController));
            x8 = MEM64(this.commsController);
            x9 = MEM16(MEM64(this.commsController) + 0x12A);
            L_213BD70:
            if (MEM64(x10 - 0x8) == x1) goto L_213BDA8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_213BD70;
            }
            L_213BD88:
            il2cpp_helper_0xB00148(x21);
            goto L_213BDB8;
            L_213BD98:
            return;
            L_213BDA8:
            x0 = ((x8 + (MEM32(x10) + 5)) + 0x138);
            L_213BDB8:
            t2 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x8 = t2;
                goto L_213BE00;
            }
            if (MEM8(MEM64(t2) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsHandler) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsHandler);
                x8 = t2;
                goto L_213BE84;
            }
            if (MEM64((MEM64(MEM64(t2) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsHandler) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsHandler)) {
                x1 = typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsHandler);
                x8 = t2;
                goto L_213BE84;
            }
            x8 = t2;
            L_213BE00:
            MEM64(x19 + 0x10) = x8;
            IL2CPP_WRITE_BARRIER((x19 + 0x10), x8);
            if (this.commsController == 0) goto L_213BE80;
            if (MEM16(MEM64(this.commsController) + 0x12A) == 0) {
                x1 = MEM64(x22);
                x20 = this.commsController;
                goto L_213BE48;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(this.commsController) + 0xB0) + 8);
            x20 = this.commsController;
            x8 = MEM64(this.commsController);
            x9 = MEM16(MEM64(this.commsController) + 0x12A);
            L_213BE30:
            if (MEM64(x10 - 0x8) == x1) goto L_213BE58;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_213BE30;
            }
            L_213BE48:
            il2cpp_helper_0xB00148(x20);
            goto L_213BE64;
            L_213BE58:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_213BE64:
            goto MEM64(x0); // indirect jump / switch
            L_213BE80:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_213BE84:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x213BE8C Offset: 0x213BE8C
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }

        // RVA: 0x213BE94 Offset: 0x213BE94
        private void <Select>b__2_0(UniverseMapScreen universeMap)
        {
            if ((*(0x3B0BE9C) & 1) != 0) {
                x0 = this;
                x1 = universeMap;
                x19 = universeMap;
                x20 = this;
                goto L_213BEEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<UniverseMapScreen, Sector>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Intel.BuySectorIntelOption.SectorPicked()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<Sector>()));
            IL2CPP_RUNTIME_CLASS_INIT("Select sector..." /* string literal */);
            *(0x3B0BE9C) = 1;
            L_213BEEC:
            if (universeMap == 0) goto L_213BF9C;
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.set_Title(universeMap, "Select sector..." /* string literal */);
            MEM8(universeMap + 0x158) = 1;
            t1 = System.Linq.Enumerable.ToList<object>(this.Sectors);
            MEM64(universeMap + 0x108) = t1;
            IL2CPP_WRITE_BARRIER((universeMap + 0x108), t1);
            MEM8(universeMap + 0x118) = 0;
            il2cpp_helper_0xB0EBB0(typeof(System.Action<UniverseMapScreen, Sector>));
            if (x0 == 0) goto L_213BF9C;
            System.Action<object, object>.ctor(x0, this, methodof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Intel.BuySectorIntelOption.SectorPicked()));
            MEM64(universeMap + 0x120) = x0;
            IL2CPP_WRITE_BARRIER((universeMap + 0x120), x0);
            Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Intel.BuySectorIntelOption.PopulateVisibleSectors(this, universeMap);
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.RestrictNavigationAway(universeMap); // tail call
            return;
            L_213BF9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
