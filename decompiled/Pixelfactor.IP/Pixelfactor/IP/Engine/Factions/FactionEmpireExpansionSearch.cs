// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Factions
// TypeDefIndex: 1965
// ============================================================================
namespace Pixelfactor.IP.Engine.Factions
{
    public class FactionEmpireExpansionSearch
    {
        // ---- Fields ----
        private FactionAIBase factionAI; // 0x10
        private List<FactionEmpireExpansionSearch.FactionEmpireExpansionSearchItem> searchItems; // 0x18
        private float bestSectorScore; // 0x20
        private Sector bestSector; // 0x28
        public bool ScoreControlledSectors; // 0x30

        // ---- Methods ----

        // RVA: 0x20EF1F8 Offset: 0x20EF1F8
        public void Initialise(FactionAIBase factionAI)
        {
            if ((*(0x3B0BBCB) & 1) != 0) {
                x19 = factionAI;
                x20 = this;
                goto L_20EF228;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionEmpireExpansionSearch.FactionEmpireExpansionSearchItem>.Clear()));
            *(0x3B0BBCB) = 1;
            L_20EF228:
            this.bestSector = 0;
            IL2CPP_WRITE_BARRIER((this + 0x28), 0);
            MEM32((this + 0x28) - 0x8) = 0;
            if (MEM64((this + 0x28) - 0x10) == 0) goto L_20EF28C;
            MEM32(MEM64((this + 0x28) - 0x10) + 0x18) = 0;
            MEM32(MEM64((this + 0x28) - 0x10) + 0x1C) = (MEM32(MEM64((this + 0x28) - 0x10) + 0x1C) + 1);
            if (MEM32(MEM64((this + 0x28) - 0x10) + 0x18) < 1) {
                x2 = MEM32(MEM64((this + 0x28) - 0x10) + 0x18);
                goto L_20EF26C;
            }
            System.Array.Clear(MEM64(MEM64((this + 0x28) - 0x10) + 0x10), 0, MEM32(MEM64((this + 0x28) - 0x10) + 0x18));
            L_20EF26C:
            this.factionAI = factionAI;
            IL2CPP_WRITE_BARRIER((this + 0x10), factionAI);
            Pixelfactor.IP.Engine.Factions.FactionEmpireExpansionSearch.PopulateSearchItems(this); // tail call
            return;
            L_20EF28C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20EF290 Offset: 0x20EF290
        private void PopulateSearchItems()
        {
            if ((*(0x3B0BBCC) & 1) != 0) {
                x0 = this;
                x19 = this;
                x20 = 0x3b0b000;
                goto L_20EF33C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Sector>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Sector>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Sector>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Sector>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionEmpireExpansionSearch.FactionEmpireExpansionSearchItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorNeighbour>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BBCC) = 1;
            x20 = 0x3b0b000;
            L_20EF33C:
            local_68 = 0;
            local_70 = 0;
            local_60 = 0;
            local_40 = f0;
            local_48 = f0;
            local_30 = 0;
            local_38 = 0;
            if (this.factionAI == 0) goto L_20EF700;
            if (MEM64(this.factionAI + 0xA8) == 0) goto L_20EF700;
            if (MEM64(MEM64(this.factionAI + 0xA8) + 0xC0) == 0) {
                x0 = MEM64(MEM64(this.factionAI + 0xA8) + 0xC0);
                goto L_20EF700;
            }
            t1 = System.Collections.Generic.HashSet<object>.GetEnumerator(MEM64(MEM64(this.factionAI + 0xA8) + 0xC0));
            local_60 = local_10;
            local_70 = local_20;
            x0 = t1;
            x22 = &slot(methodof(System.Collections.Generic.List<FactionEmpireExpansionSearch.FactionEmpireExpansionSearchItem>.Add()));
            x23 = &slot(typeof(UnityEngine.Object));
            x24 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Sector>.Dispose()));
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose()));
            x26 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Sector>.MoveNext()));
            x27 = &slot(methodof(System.Collections.Generic.List<SectorNeighbour>.GetEnumerator()));
            x28 = &slot(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.MoveNext()));
            L_20EF3C4:
            t2 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x60));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20EF59C;
            }
            if (local_20 == 0) {
                x0 = t2;
                goto L_20EF6F0;
            }
            if (MEM64(local_20 + 0xB8) == 0) {
                x0 = MEM64(local_20 + 0xB8);
                goto L_20EF6F4;
            }
            t3 = System.Collections.Generic.List<SectorNeighbour>.GetEnumerator(MEM64(local_20 + 0xB8));
            local_40 = local_10;
            local_48 = local_18;
            x0 = t3;
            L_20EF3F8:
            t4 = System.Collections.Generic.List.Enumerator<SectorNeighbour>.MoveNext((sp + 0x40));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_20EF4FC;
            }
            local_30 = local_50;
            t5 = Pixelfactor.IP.Engine.SectorNeighbour.get_IsStableConnection((sp + 0x30));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_20EF3F8;
            }
            if (local_50 == 0) {
                x0 = t5;
                goto L_20EF514;
            }
            if (this.factionAI == 0) {
                x0 = t5;
                goto L_20EF51C;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(local_50 + 0x110);
                x21 = MEM64(this.factionAI + 0xA8);
                goto L_20EF448;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(local_50 + 0x110);
            x21 = MEM64(this.factionAI + 0xA8);
            L_20EF448:
            t6 = UnityEngine.Object.op_Inequality(x20, x21);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_20EF3F8;
            }
            if (this.factionAI == 0) {
                x0 = t6;
                goto L_20EF524;
            }
            if (MEM64(this.factionAI + 0xA8) == 0) {
                x0 = t6;
                goto L_20EF52C;
            }
            if (MEM64(MEM64(this.factionAI + 0xA8) + 0xA0) == 0) {
                x0 = MEM64(MEM64(this.factionAI + 0xA8) + 0xA0);
                goto L_20EF534;
            }
            t7 = Pixelfactor.IP.Engine.Factions.FactionIntel.CanTraverseIntoNeighbour(MEM64(MEM64(this.factionAI + 0xA8) + 0xA0), local_50, 0);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_20EF3F8;
            }
            local_10 = local_50;
            IL2CPP_WRITE_BARRIER((sp + 0x10), local_50);
            if (this.searchItems == 0) {
                x20 = this.searchItems;
                goto L_20EF53C;
            }
            MEM32(this.searchItems + 0x1C) = (MEM32(this.searchItems + 0x1C) + 1);
            if (MEM64(this.searchItems + 0x10) == 0) {
                x1 = local_50;
                x20 = this.searchItems;
                goto L_20EF544;
            }
            if (MEM64(this.searchItems + 0x18) >= MEM32(MEM64(this.searchItems + 0x10) + 0x18)) {
                x1 = local_50;
                x20 = this.searchItems;
                x9 = MEM64(x22);
                goto L_20EF4E4;
            }
            MEM32(this.searchItems + 0x18) = (MEM64(this.searchItems + 0x18) + 1);
            MEM64((MEM64(this.searchItems + 0x10) + MEM64(this.searchItems + 0x18)) + 0x20) = local_50;
            IL2CPP_WRITE_BARRIER(((MEM64(this.searchItems + 0x10) + MEM64(this.searchItems + 0x18)) + 0x20), 0);
            x20 = this.searchItems;
            goto L_20EF3F8;
            L_20EF4E4:
            System.Collections.Generic.List<FactionEmpireExpansionSearch.FactionEmpireExpansionSearchItem>.AddWithResize(x20, x1);
            goto L_20EF3F8;
            L_20EF4FC:
            System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose((sp + 0x40));
            if (0 == 0) {
                x20 = 0;
                goto L_20EF3C4;
            }
            x20 = 0;
            goto L_20EF6F8;
            L_20EF514:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20EF6F0;
            L_20EF51C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20EF6F0;
            L_20EF524:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20EF6F0;
            L_20EF52C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20EF6F0;
            L_20EF534:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20EF6F0;
            L_20EF53C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20EF6F0;
            L_20EF544:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20EF6F0;
            L_20EF59C:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x60));
            L_20EF5A8:
            if (this.factionAI == 0) goto L_20EF700;
            if (MEM64(this.factionAI + 0xA8) == 0) goto L_20EF700;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this.factionAI + 0xA8) + 0x70);
                goto L_20EF5CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(MEM64(this.factionAI + 0xA8) + 0x70);
            L_20EF5CC:
            t8 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t8 & 1) == 0) goto L_20EF6A4;
            if (this.factionAI == 0) {
                x0 = t8;
                goto L_20EF700;
            }
            if (MEM64(this.factionAI + 0xA8) == 0) {
                x0 = t8;
                goto L_20EF700;
            }
            if (MEM64(MEM64(this.factionAI + 0xA8) + 0x70) == 0) {
                x0 = t8;
                goto L_20EF700;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(this.factionAI + 0xA8) + 0x70) + 0x110);
                goto L_20EF60C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(MEM64(MEM64(this.factionAI + 0xA8) + 0x70) + 0x110);
            L_20EF60C:
            t9 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t9 & 1) == 0) goto L_20EF6A4;
            if (this.factionAI == 0) {
                x0 = t9;
                goto L_20EF700;
            }
            if (MEM64(this.factionAI + 0xA8) == 0) {
                x0 = t9;
                goto L_20EF700;
            }
            local_10 = MEM64(MEM64(this.factionAI + 0xA8) + 0x70);
            IL2CPP_WRITE_BARRIER((sp + 0x10), MEM64(MEM64(this.factionAI + 0xA8) + 0x70));
            if (this.searchItems == 0) {
                x19 = this.searchItems;
                goto L_20EF700;
            }
            MEM32(this.searchItems + 0x1C) = (MEM32(this.searchItems + 0x1C) + 1);
            if (MEM64(this.searchItems + 0x10) == 0) {
                x1 = MEM64(MEM64(this.factionAI + 0xA8) + 0x70);
                x19 = this.searchItems;
                goto L_20EF700;
            }
            if (MEM64(this.searchItems + 0x18) >= MEM32(MEM64(this.searchItems + 0x10) + 0x18)) {
                x1 = MEM64(MEM64(this.factionAI + 0xA8) + 0x70);
                x19 = this.searchItems;
                x9 = MEM64(x22);
                goto L_20EF690;
            }
            MEM32(this.searchItems + 0x18) = (MEM64(this.searchItems + 0x18) + 1);
            MEM64((MEM64(this.searchItems + 0x10) + MEM64(this.searchItems + 0x18)) + 0x20) = MEM64(MEM64(this.factionAI + 0xA8) + 0x70);
            IL2CPP_WRITE_BARRIER(((MEM64(this.searchItems + 0x10) + MEM64(this.searchItems + 0x18)) + 0x20), 0);
            goto L_20EF6A4;
            L_20EF690:
            System.Collections.Generic.List<FactionEmpireExpansionSearch.FactionEmpireExpansionSearchItem>.AddWithResize(x19, x1);
            L_20EF6A4:
            return;
            L_20EF6F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20EF6F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20EF6F8:
            il2cpp_helper_0xAF5570(x20);
            L_20EF700:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20EF724;
            L_20EF724:
            if (x1 != 1) goto L_20EF750;
            t10 = __cxa_begin_catch(x0);
            t11 = __cxa_end_catch(t10);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x60));
            if (MEM64(t10) == 0) goto L_20EF5A8;
            il2cpp_helper_0xAF5570(MEM64(t10));
            L_20EF750:
            x19 = x0;
            x20 = 0;
            goto L_20EF760;
            L_20EF760:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x60));
            if (x20 != 0) goto L_20EF778;
            _Unwind_Resume(x19);
            L_20EF778:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20EF894 Offset: 0x20EF894
        public void ProcessUntilCompletion()
        {
            x0 = this;
            x19 = this;
            L_20EF89C:
            t1 = Pixelfactor.IP.Engine.Factions.FactionEmpireExpansionSearch.get_HasFinished(this);
            if ((t1 & 1) != 0) goto L_20EF8C0;
            t2 = Pixelfactor.IP.Engine.Factions.FactionEmpireExpansionSearch.GetItemsToProcess(this);
            Pixelfactor.IP.Engine.Factions.FactionEmpireExpansionSearch.ProcessItems(this, t2);
            x0 = this;
            goto L_20EF89C;
            L_20EF8C0:
            return;
        }

        // RVA: 0x20EF8C8 Offset: 0x20EF8C8
        public void Process()
        {
            t1 = Pixelfactor.IP.Engine.Factions.FactionEmpireExpansionSearch.GetItemsToProcess(this);
            Pixelfactor.IP.Engine.Factions.FactionEmpireExpansionSearch.ProcessItems(this, t1); // tail call
            return;
        }

        // RVA: 0x20EF934 Offset: 0x20EF934
        private int GetItemsToProcess()
        {
            if ((*(0x3B0BBCD) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_20EF970;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionEmpireExpansionSearch.FactionEmpireExpansionSearchItem>.get_Count()));
            *(0x3B0BBCD) = 1;
            L_20EF970:
            if (this.searchItems == 0) goto L_20EFA68;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = MEM32(this.searchItems + 0x18);
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20EF994;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = MEM32(this.searchItems + 0x18);
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20EF994:
            if (*(0x3B067FB) != 0) goto L_20EF9B4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20EF9B4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20EF9C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20EF9C8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20EFA68;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_PerformanceSettings(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t1 == 0) {
                x0 = t1;
                goto L_20EFA68;
            }
            t2 = UnityEngine.Time.get_deltaTime();
            if (*(0x3B0729D) != 0) {
                f8 = t2;
                f9 = MEM32(t1 + 0x80);
                goto L_20EFA10;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0729D) = 1;
            f8 = t2;
            f9 = MEM32(t1 + 0x80);
            L_20EFA10:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f8 = (f9 * f8);
                goto L_20EFA2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f8 = (f9 * f8);
            L_20EFA2C:
            return (x19 < ((((int)(f8)) == 0x7f800000 ? -0x80000000 : x9) > 1 ? (((int)(f8)) == 0x7f800000 ? -0x80000000 : x9) : (0 + 1)) ? x19 : ((((int)(f8)) == 0x7f800000 ? -0x80000000 : x9) > 1 ? (((int)(f8)) == 0x7f800000 ? -0x80000000 : x9) : (0 + 1)));
            L_20EFA68:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20EFA6C Offset: 0x20EFA6C
        public void ProcessItems(int processCount)
        {
            if ((*(0x3B0BBCE) & 1) != 0) {
                x0 = this;
                x1 = processCount;
                x19 = processCount;
                x20 = this;
                goto L_20EFA9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionEmpireExpansionSearch.FactionEmpireExpansionSearchItem>.get_Count()));
            *(0x3B0BBCE) = 1;
            L_20EFA9C:
            if (processCount < 1) goto L_20EFAC8;
            L_20EFAA4:
            if (this.searchItems == 0) goto L_20EFAD4;
            if (MEM32(this.searchItems + 0x18) < 1) goto L_20EFAC8;
            Pixelfactor.IP.Engine.Factions.FactionEmpireExpansionSearch.ProcessNextItem(this);
            if (MEM32(this.searchItems + 0x18) != 1) {
                x19 = (processCount - 1);
                goto L_20EFAA4;
            }
            L_20EFAC8:
            return;
            L_20EFAD4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20EFC4C Offset: 0x20EFC4C
        private void OnNoMoreSearchItems()
        {
            return;
        }

        // RVA: 0x20EFAD8 Offset: 0x20EFAD8
        private void ProcessNextItem()
        {
            if ((*(0x3B0BBCF) & 1) != 0) {
                x19 = this;
                goto L_20EFB54;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionEmpireExpansionSearch.FactionEmpireExpansionSearchItem>.RemoveAt()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionEmpireExpansionSearch.FactionEmpireExpansionSearchItem>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionEmpireExpansionSearch.FactionEmpireExpansionSearchItem>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.GetValueOrDefault()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BBCF) = 1;
            L_20EFB54:
            local_8 = 0;
            if (this.searchItems == 0) {
                x0 = this.searchItems;
                goto L_20EFC48;
            }
            t1 = System.Collections.Generic.List<FactionEmpireExpansionSearch.FactionEmpireExpansionSearchItem>.get_Item(this.searchItems, (MEM32(this.searchItems + 0x18) - 1));
            if (this.searchItems == 0) {
                x0 = t1;
                goto L_20EFC48;
            }
            System.Collections.Generic.List<FactionEmpireExpansionSearch.FactionEmpireExpansionSearchItem>.RemoveAt(this.searchItems, (MEM32(this.searchItems + 0x18) - 1));
            t2 = Pixelfactor.IP.Engine.Factions.FactionEmpireExpansionSearch.ScoreSector(this, t1);
            local_8 = t2;
            if ((t2 & 0xff) == 0) goto L_20EFC34;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = (this + 0x28);
                x22 = t2;
                x23 = this.bestSector;
                goto L_20EFBDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = (this + 0x28);
            x22 = t2;
            x23 = this.bestSector;
            L_20EFBDC:
            t3 = UnityEngine.Object.op_Equality(x23, 0);
            if ((t3 & 1) != 0) goto L_20EFC0C;
            if ((x22 & 0xff) == 0) goto L_20EFC34;
            if (this.bestSectorScore >= 0) goto L_20EFC34;
            L_20EFC0C:
            this.bestSector = x20;
            IL2CPP_WRITE_BARRIER(x21, x20);
            t4 = System.Nullable<float>.get_Value((sp + 8));
            this.bestSectorScore = t4;
            L_20EFC34:
            return;
            L_20EFC48:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20EFC50 Offset: 0x20EFC50
        private Nullable<float> ScoreSector(Sector sector)
        {
            if ((*(0x3B0BBD0) & 1) != 0) {
                x0 = this;
                x1 = sector;
                x19 = this;
                x20 = sector;
                goto L_20EFCD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorNeighbour>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BBD0) = 1;
            L_20EFCD0:
            local_30 = f0;
            local_38 = f0;
            local_20 = 0;
            local_28 = 0;
            if (sector == 0) goto L_20EFF58;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(sector + 0x110);
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_20EFCFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(sector + 0x110);
            x24 = &slot(typeof(UnityEngine.Object));
            L_20EFCFC:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_20EFD18;
            if (this.ScoreControlledSectors == 0) goto L_20EFF40;
            L_20EFD18:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = MEM64(sector + 0x110);
                goto L_20EFD2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = MEM64(sector + 0x110);
            L_20EFD2C:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) {
                f8 = ?;
                goto L_20EFDC0;
            }
            if (this.factionAI == 0) {
                f8 = ?;
                x0 = t2;
                goto L_20EFF58;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                f8 = ?;
                x21 = MEM64(sector + 0x110);
                x22 = MEM64(this.factionAI + 0xA8);
                goto L_20EFD64;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            f8 = ?;
            x21 = MEM64(sector + 0x110);
            x22 = MEM64(this.factionAI + 0xA8);
            L_20EFD64:
            t3 = UnityEngine.Object.op_Inequality(x21, x22);
            if ((t3 & 1) == 0) {
                f0 = 0;
                goto L_20EFDC4;
            }
            if (this.factionAI == 0) {
                x0 = t3;
                goto L_20EFF58;
            }
            if (MEM64(this.factionAI + 0xA8) == 0) {
                x0 = MEM64(this.factionAI + 0xA8);
                goto L_20EFF58;
            }
            t4 = Pixelfactor.IP.Engine.Factions.Faction.GetOpinion(MEM64(this.factionAI + 0xA8), MEM64(sector + 0x110));
            f0 = (((((MEM32(MEM64(this.factionAI + 0xA8) + 0x14C) + MEM32(MEM64(this.factionAI + 0xA8) + 0x14C)) + ?) * f8) + 0) - (t4 * f8));
            goto L_20EFDC4;
            L_20EFDC0:
            f0 = ?;
            L_20EFDC4:
            if (MEM64(sector + 0xB8) == 0) {
                x0 = MEM64(sector + 0xB8);
                goto L_20EFF58;
            }
            t5 = System.Collections.Generic.List<SectorNeighbour>.GetEnumerator(MEM64(sector + 0xB8));
            local_30 = local_0;
            local_38 = local_8;
            f10 = *(0x2B433BC);
            f11 = ?;
            f8 = (MEM8(sector + 0x11A) == 0 ? (MEM8(sector + 0x118) == 0 ? f0 : (f0 + ?)) : ((MEM8(sector + 0x118) == 0 ? f0 : (f0 + ?)) + f8));
            f9 = ?;
            x0 = t5;
            x22 = &slot(methodof(System.Nullable<float>..ctor()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose()));
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.MoveNext()));
            L_20EFE34:
            t6 = System.Collections.Generic.List.Enumerator<SectorNeighbour>.MoveNext((sp + 0x30));
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_20EFEFC;
            }
            local_20 = local_40;
            t7 = Pixelfactor.IP.Engine.SectorNeighbour.get_IsStableConnection((sp + 0x20));
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_20EFE34;
            }
            if (this.factionAI == 0) {
                x0 = t7;
                goto L_20EFF4C;
            }
            if (MEM64(this.factionAI + 0xA8) == 0) {
                x0 = t7;
                goto L_20EFF50;
            }
            if (MEM64(MEM64(this.factionAI + 0xA8) + 0xA0) == 0) {
                x0 = MEM64(MEM64(this.factionAI + 0xA8) + 0xA0);
                goto L_20EFF54;
            }
            t8 = Pixelfactor.IP.Engine.Factions.FactionIntel.IsSectorDiscovered(MEM64(MEM64(this.factionAI + 0xA8) + 0xA0), local_40);
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_20EFE34;
            }
            if (local_40 == 0) {
                x0 = t8;
                goto L_20EFF5C;
            }
            if (this.factionAI == 0) {
                x0 = t8;
                goto L_20EFF60;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = MEM64(local_40 + 0x110);
                x21 = MEM64(this.factionAI + 0xA8);
                goto L_20EFEA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = MEM64(local_40 + 0x110);
            x21 = MEM64(this.factionAI + 0xA8);
            L_20EFEA8:
            t9 = UnityEngine.Object.op_Equality(x20, x21);
            if ((t9 & 1) != 0) {
                f0 = f9;
                x0 = t9;
                goto L_20EFEF4;
            }
            if (local_40 == 0) {
                x0 = t9;
                goto L_20EFF64;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = MEM64(local_40 + 0x110);
                goto L_20EFEDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = MEM64(local_40 + 0x110);
            L_20EFEDC:
            t10 = UnityEngine.Object.op_Inequality(x20, 0);
            f0 = ((t10 & 1) != 0 ? f11 : f10);
            x0 = t10;
            L_20EFEF4:
            f8 = (f8 + f0);
            goto L_20EFE34;
            L_20EFEFC:
            System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose((sp + 0x30));
            L_20EFF08:
            local_58 = 0;
            System.Nullable<float>.ctor((sp + 0x58), MEM64(x22));
            x0 = 0;
            L_20EFF20:
            return x0;
            L_20EFF40:
            local_58 = 0;
            x0 = 0;
            goto L_20EFF20;
            L_20EFF4C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20EFF50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20EFF54:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20EFF58:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20EFF5C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20EFF60:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20EFF64:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20EFF98;
            L_20EFF98:
            if (x1 != 1) {
                x19 = x0;
                goto L_20EFFCC;
            }
            t11 = __cxa_begin_catch(x0);
            t12 = __cxa_end_catch(t11);
            System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose((sp + 0x30));
            if (MEM64(t11) == 0) goto L_20EFF08;
            il2cpp_helper_0xAF5570(MEM64(t11));
            x19 = x0;
            L_20EFFCC:
            x20 = 0;
            goto L_20EFFD8;
            L_20EFFD8:
            System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose((sp + 0x30));
            if (x20 != 0) goto L_20EFFF0;
            _Unwind_Resume(x19);
            L_20EFFF0:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20F0058 Offset: 0x20F0058
        public Sector get_BestSector()
        {
            return this.bestSector;
        }

        // RVA: 0x20F0060 Offset: 0x20F0060
        public float get_BestSectorScore()
        {
            return this;
        }

        // RVA: 0x20EF8E4 Offset: 0x20EF8E4
        public bool get_HasFinished()
        {
            if ((*(0x3B0BBD1) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_20EF910;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionEmpireExpansionSearch.FactionEmpireExpansionSearchItem>.get_Count()));
            *(0x3B0BBD1) = 1;
            L_20EF910:
            if (this.searchItems == 0) goto L_20EF930;
            return (MEM32(this.searchItems + 0x18) == 0 ? 1 : 0);
            L_20EF930:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20F0068 Offset: 0x20F0068
        public FactionAIBase get_FactionAI()
        {
            return this.factionAI;
        }

        // RVA: 0x20F0070 Offset: 0x20F0070
        public void .ctor()
        {
            if ((*(0x3B0BBD2) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<FactionEmpireExpansionSearch.FactionEmpireExpansionSearchItem>));
                goto L_20F00B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionEmpireExpansionSearch.FactionEmpireExpansionSearchItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<FactionEmpireExpansionSearch.FactionEmpireExpansionSearchItem>));
            *(0x3B0BBD2) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<FactionEmpireExpansionSearch.FactionEmpireExpansionSearchItem>));
            L_20F00B0:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_20F0100;
            System.Collections.Generic.List<FactionEmpireExpansionSearch.FactionEmpireExpansionSearchItem>.ctor(x0, 0x14);
            this.searchItems = x0;
            IL2CPP_WRITE_BARRIER((this + 0x18), x0);
            this.ScoreControlledSectors = 1;
            System.Object.ctor(this); // tail call
            return;
            L_20F0100:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
