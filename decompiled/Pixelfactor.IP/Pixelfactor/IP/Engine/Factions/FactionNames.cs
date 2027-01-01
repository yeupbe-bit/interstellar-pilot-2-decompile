// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Factions
// TypeDefIndex: 1988
// ============================================================================
namespace Pixelfactor.IP.Engine.Factions
{
    public class FactionNames : MonoBehaviour
    {
        // ---- Fields ----
        private List<FactionNames.FactionName> names; // 0x18
        private List<FactionNames.FactionSuffix> suffixes; // 0x20
        private Dictionary<int, FactionNames.FactionName> namesById; // 0x28
        private Dictionary<int, FactionNames.FactionSuffix> suffixesById; // 0x30
        public TextAsset NamesFile; // 0x38
        public TextAsset SuffixesFile; // 0x40
        private bool hasInit; // 0x48
        private HashSet<int> reservedSuffixIds; // 0x50
        private List<int> unassignedFactionNameIds; // 0x58
        private HashSet<int> reservedFactionNameIds; // 0x60
        private int[] suffixIdCache; // 0x68

        // ---- Methods ----

        // RVA: 0x20FACE0 Offset: 0x20FACE0
        public void Init()
        {
            local_178 = MEM64(x22 + 0x28);
            if ((*(0x3B0BC3C) & 1) != 0) {
                x0 = this;
                x19 = this;
                x20 = 0x3b0b000;
                x28 = (sp + 0xb0);
                goto L_20FAE50;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, FactionNames.FactionSuffix>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, FactionNames.FactionName>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, FactionNames.FactionSuffix>.ContainsKey()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, FactionNames.FactionName>.ContainsKey()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<FactionNames.FactionName>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionNames.FactionName>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionNames.FactionSuffix>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionNames.FactionSuffix>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionNames.FactionName>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionNames.FactionName>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionNames.FactionSuffix>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionNaming.FactionNamesImporter));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<FactionNames.FactionName, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<FactionNames.FactionName>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<FactionNames.FactionName>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int[]));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<int>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<int>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionNames.FactionName>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionNames.FactionSuffix>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionNames.FactionSuffix>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.Factions.FactionNames.<>c.<Init>b__13_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionNames.<>c));
            *(0x3B0BC3C) = 1;
            x20 = 0x3b0b000;
            x28 = (sp + 0xb0);
            L_20FAE50:
            local_158 = 0;
            local_160 = 0;
            local_150 = 0;
            local_168 = 0;
            local_70 = f0;
            local_78 = f0;
            local_50 = f0;
            local_58 = f0;
            local_30 = f0;
            local_38 = f0;
            local_20 = f0;
            MEM64(x28 + 0x8C) = f0;
            local_120 = f0;
            local_128 = f0;
            if (this.hasInit != 0) goto L_20FB3D4;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.Factions.FactionNaming.FactionNamesImporter));
            if (x0 == 0) goto L_20FB41C;
            local_8 = x22;
            Pixelfactor.IP.Engine.Factions.FactionNaming.FactionNamesImporter.ctor(x0);
            local_10 = x0;
            t1 = Pixelfactor.IP.Engine.Factions.FactionNaming.FactionNamesImporter.ReadNames(x0, this.NamesFile);
            this.names = t1;
            IL2CPP_WRITE_BARRIER((this + 0x18), t1);
            local_18 = (this + 0x18);
            if (MEM64((this + 0x18)) == 0) {
                x0 = MEM64((this + 0x18));
                x20 = (this + 0x18);
                goto L_20FB41C;
            }
            t2 = System.Collections.Generic.List<FactionNames.FactionName>.GetEnumerator(MEM64((this + 0x18)));
            local_60 = local_e0;
            local_68 = local_e8;
            local_80 = local_100;
            x0 = t2;
            x20 = ((sp + 0x60) + 0x14);
            x22 = ((sp + 0x90) | 4);
            x24 = &slot(methodof(System.Collections.Generic.Dictionary<int, FactionNames.FactionName>.Add()));
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<FactionNames.FactionName>.MoveNext()));
            L_20FAF3C:
            t3 = System.Collections.Generic.List.Enumerator<FactionNames.FactionName>.MoveNext((sp + 0x60));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20FAFB8;
            }
            local_150 = MEM64(x20);
            MEM64(x28 + 0xAC) = MEM64(x20 + 0xC);
            if (this.namesById == 0) {
                x0 = this.namesById;
                goto L_20FB404;
            }
            t4 = System.Collections.Generic.Dictionary<int, FactionNames.FactionName>.ContainsKey(this.namesById, x21);
            if ((t4 & 1) != 0) {
                x0 = t4;
                goto L_20FAF3C;
            }
            local_e0 = MEM64(x20);
            MEM64(x28 + 0x3C) = MEM64(x28 + 0xAC);
            if (this.namesById == 0) {
                x0 = this.namesById;
                goto L_20FB414;
            }
            local_90 = x21;
            MEM64(x22 + 0xC) = MEM64(x28 + 0x3C);
            MEM64(x22) = MEM64(x20);
            System.Collections.Generic.Dictionary<int, FactionNames.FactionName>.Add(this.namesById, x21, (sp + 0x90));
            goto L_20FAF3C;
            L_20FAFB8:
            System.Collections.Generic.List.Enumerator<FactionNames.FactionName>.Dispose((sp + 0x60));
            t5 = Pixelfactor.IP.Engine.Factions.FactionNaming.FactionNamesImporter.ReadSuffixes(x0, this.SuffixesFile);
            this.suffixes = t5;
            IL2CPP_WRITE_BARRIER((this + 0x20), t5);
            if (MEM64((this + 0x20)) == 0) {
                x0 = MEM64((this + 0x20));
                x22 = (this + 0x20);
                goto L_20FB41C;
            }
            il2cpp_helper_0x20FC648(MEM64((this + 0x20))); // tail call
            return;
            L_20FB358:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_20FB390;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_20FB378:
            if (MEM64(x10 - 0x8) == x1) goto L_20FB3A0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20FB378;
            }
            L_20FB390:
            il2cpp_helper_0xB00148(x20);
            goto L_20FB3AC;
            L_20FB3A0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20FB3AC:
            t6 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            x0 = t6;
            L_20FB3B8:
            if (x22 != 0) goto L_20FB428;
            if (x21 == 12) goto L_20FB3CC;
            if (x21 != 0) goto L_20FB3D4;
            L_20FB3CC:
            this.hasInit = 1;
            L_20FB3D4:
            if (MEM64(x22 + 0x28) != MEM64(x22 + 0x28)) goto L_20FB420;
            return;
            L_20FB404:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            IL2CPP_THROW_NULL_REFERENCE(x0);
            IL2CPP_THROW_NULL_REFERENCE(x0);
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20FB414:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20FB41C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20FB420:
            t7 = __stack_chk_fail(x0);
            IL2CPP_THROW_NULL_REFERENCE(t7);
            L_20FB428:
            il2cpp_helper_0xAF5570(x22);
            goto L_20FB534;
            L_20FB534:
            if (x1 != 1) {
                x24 = x0;
                goto L_20FB560;
            }
            t8 = __cxa_begin_catch(x0);
            t9 = __cxa_end_catch(t8);
            if (x20 != 0) {
                x0 = t9;
                x21 = 0;
                x22 = MEM64(t8);
                goto L_20FB358;
            }
            x0 = t9;
            x21 = 0;
            x22 = MEM64(t8);
            goto L_20FB3B8;
            L_20FB560:
            if (x20 == 0) {
                x22 = 0;
                goto L_20FB5C8;
            }
            x22 = 0;
            L_20FB568:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_20FB5A0;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_20FB588:
            if (MEM64(x10 - 0x8) == x1) goto L_20FB5B0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20FB588;
            }
            L_20FB5A0:
            il2cpp_helper_0xB00148(x20);
            goto L_20FB5BC;
            L_20FB5B0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20FB5BC:
            t10 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_20FB5C8:
            if (x22 != 0) goto L_20FB5D4;
            _Unwind_Resume(x24);
            L_20FB5D4:
            il2cpp_helper_0xAF5570(x22);
            if (x20 != 0) {
                x24 = x0;
                goto L_20FB568;
            }
            x24 = x0;
            goto L_20FB5C8;
        }

        // RVA: 0x20FB5EC Offset: 0x20FB5EC
        public void ClearAndRandomize(Random random)
        {
            if ((*(0x3B0BC3D) & 1) != 0) {
                x19 = this;
                x20 = random;
                x21 = &slot(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.Shuffle<int>()));
                goto L_20FB634;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.Shuffle<int>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Clear()));
            *(0x3B0BC3D) = 1;
            x21 = &slot(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.Shuffle<int>()));
            L_20FB634:
            Pixelfactor.Unity.Utils.CollectionExtensions.Shuffle<int>(this.unassignedFactionNameIds, random);
            if (this.reservedFactionNameIds == 0) {
                x0 = this.reservedFactionNameIds;
                goto L_20FB668;
            }
            System.Collections.Generic.HashSet<int>.Clear(this.reservedFactionNameIds); // tail call
            return;
            L_20FB668:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20FB66C Offset: 0x20FB66C
        public bool TryGenerateAndAssignName(Faction faction, FactionType factionType)
        {
            if ((*(0x3B0BC3E) & 1) != 0) {
                x19 = factionType;
                x20 = faction;
                x21 = this;
                goto L_20FB6A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0BC3E) = 1;
            L_20FB6A4:
            t1 = Pixelfactor.IP.Engine.Factions.FactionNames.TryGenerateAndAssignName(this, faction, factionType, 1);
            if ((t1 & 1) == 0) goto L_20FB6D0;
            return 1;
            L_20FB6D0:
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20FB6E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20FB6E8:
            if (*(0x3B067FB) != 0) goto L_20FB708;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20FB708:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_20FB71C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_20FB71C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20FB75C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) == 0) goto L_20FB75C;
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x140) = (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x140) + 1);
            return Pixelfactor.IP.Engine.Factions.FactionNames.TryGenerateAndAssignName(this, faction, factionType, 0); // tail call
            L_20FB75C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20FB760 Offset: 0x20FB760
        public bool TryGenerateAndAssignName(Faction faction, FactionType factionType, bool ensureUnique)
        {
            if ((*(0x3B0BC3F) & 1) != 0) {
                x0 = this;
                x1 = faction;
                x19 = faction;
                x2 = factionType;
                x20 = this;
                x21 = factionType;
                x22 = ensureUnique;
                x3 = ensureUnique;
                goto L_20FB7A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, FactionNames.FactionName>.get_Item()));
            *(0x3B0BC3F) = 1;
            L_20FB7A0:
            local_2c = 0;
            local_20 = 0;
            if (faction == 0) goto L_20FB8D0;
            Pixelfactor.IP.Engine.Factions.Faction.ClearGeneratedName(faction);
            local_2c = -1;
            if ((ensureUnique & 1) == 0) goto L_20FB7EC;
            t1 = Pixelfactor.IP.Engine.Factions.FactionNames.GetAndReserveUniqueFactionName(this, factionType, (sp + 0x20), (sp + 0x2c), x4);
            if ((t1 & 1) == 0) goto L_20FB7EC;
            if (((0x3b0b000 >> 31) & 1) == 0) {
                x23 = 0x3b0b000;
                goto L_20FB808;
            }
            goto L_20FB888;
            L_20FB7EC:
            t2 = Pixelfactor.IP.Engine.Factions.FactionNames.GetNonUniqueRandomNameId(this, factionType, x2);
            local_2c = t2;
            if (((t2 >> 31) & 1) != 0) goto L_20FB888;
            x23 = t2;
            L_20FB808:
            if (this.namesById == 0) {
                x0 = this.namesById;
                goto L_20FB8D0;
            }
            System.Collections.Generic.Dictionary<int, FactionNames.FactionName>.get_Item(this.namesById, x23);
            t3 = Pixelfactor.IP.Engine.Factions.FactionNames.GetRandomSuffixId(this, (ensureUnique & 1), local_8, factionType, x4);
            t4 = Pixelfactor.IP.Engine.Factions.FactionNames.GetNameById(this, x23, t3);
            t5 = Pixelfactor.IP.Engine.Factions.FactionNames.GetShortNameById(this, x23, x2);
            t6 = System.String.IsNullOrEmpty(t4);
            if ((t6 & 1) != 0) goto L_20FB888;
            t7 = System.String.IsNullOrEmpty(t5);
            if ((t7 & 1) == 0) {
                x0 = t7;
                x20 = t5;
                x21 = t3;
                x22 = t4;
                goto L_20FB8A0;
            }
            L_20FB888:
            x0 = 0;
            L_20FB88C:
            return x0;
            L_20FB8A0:
            MEM64(faction + 0x1C0) = x22;
            IL2CPP_WRITE_BARRIER((faction + 0x1c0), x22);
            MEM64(faction + 0x1E8) = x20;
            IL2CPP_WRITE_BARRIER((faction + 0x1e8), x20);
            MEM32(faction + 0x218) = x23;
            MEM32(faction + 0x21C) = x21;
            x0 = 1;
            goto L_20FB88C;
            L_20FB8D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20FBFC4 Offset: 0x20FBFC4
        public void SetNameAndShortNameFromGeneratedValues(Faction faction)
        {
            if (faction == 0) {
                x0 = this;
                x1 = faction;
                goto L_20FC018;
            }
            t1 = Pixelfactor.IP.Engine.Factions.FactionNames.GetNameById(this, MEM32(faction + 0x218), MEM32(faction + 0x21C));
            MEM64(faction + 0x1C0) = t1;
            IL2CPP_WRITE_BARRIER((faction + 0x1c0), t1);
            t2 = Pixelfactor.IP.Engine.Factions.FactionNames.GetShortNameById(this, MEM32(faction + 0x218), x2);
            MEM64(faction + 0x1E8) = t2;
            IL2CPP_WRITE_BARRIER((faction + 0x1e8), t2); // tail call
            return;
            L_20FC018:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20FB8D4 Offset: 0x20FB8D4
        public bool GetAndReserveUniqueFactionName(FactionType factionTypeFlags, float factionVirtue, out string foundName, out int foundId)
        {
            if ((*(0x3B0BC40) & 1) != 0) {
                f8 = f0;
                x19 = this;
                x2 = factionVirtue;
                x20 = foundName;
                x21 = factionVirtue;
                x22 = factionTypeFlags;
                x3 = foundName;
                x4 = foundId;
                goto L_20FB964;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, FactionNames.FactionName>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<int>.RemoveAt()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionNames.FactionName>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<int>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<int>.get_Item()));
            *(0x3B0BC40) = 1;
            f8 = f0;
            L_20FB964:
            MEM64(factionVirtue) = 0;
            IL2CPP_WRITE_BARRIER(factionVirtue, 0);
            MEM32(foundName) = -1;
            if (this.names == 0) goto L_20FBAA0;
            if (MEM32(this.names + 0x18) < 1) goto L_20FBA78;
            if (this.unassignedFactionNameIds == 0) goto L_20FBAA0;
            if (MEM32(this.unassignedFactionNameIds + 0x18) < 1) goto L_20FBA78;
            x23 = MEM32(this.unassignedFactionNameIds + 0x18);
            x25 = &slot(methodof(System.Collections.Generic.HashSet<int>.Add()));
            x26 = &slot(methodof(System.Collections.Generic.List<int>.RemoveAt()));
            x27 = &slot(methodof(System.Collections.Generic.List<int>.get_Item()));
            x28 = &slot(methodof(System.Collections.Generic.Dictionary<int, FactionNames.FactionName>.get_Item()));
            L_20FB9C4:
            if (x23 <= 0) goto L_20FBA78;
            if (this.unassignedFactionNameIds == 0) {
                x0 = this.unassignedFactionNameIds;
                goto L_20FBAA0;
            }
            t1 = System.Collections.Generic.List<int>.get_Item(this.unassignedFactionNameIds, (x23 - 1));
            if (this.namesById == 0) {
                x0 = t1;
                goto L_20FBAA0;
            }
            System.Collections.Generic.Dictionary<int, FactionNames.FactionName>.get_Item(this.namesById, t1);
            if (local_1c < f8) {
                x23 = (x23 - 1);
                goto L_20FB9C4;
            }
            if (local_18 > f8) {
                x23 = (x23 - 1);
                goto L_20FB9C4;
            }
            if ((local_10 & factionTypeFlags) != factionTypeFlags) {
                x23 = (x23 - 1);
                goto L_20FB9C4;
            }
            if ((local_14 & 1) == 0) {
                x23 = (x23 - 1);
                goto L_20FB9C4;
            }
            MEM64(factionVirtue) = local_8;
            IL2CPP_WRITE_BARRIER(factionVirtue, local_8);
            MEM32(foundName) = local_0;
            if (this.unassignedFactionNameIds == 0) {
                x0 = this.unassignedFactionNameIds;
                goto L_20FBAA0;
            }
            System.Collections.Generic.List<int>.RemoveAt(this.unassignedFactionNameIds, (x23 - 1));
            if (this.reservedFactionNameIds == 0) {
                x0 = this.reservedFactionNameIds;
                goto L_20FBAA0;
            }
            System.Collections.Generic.HashSet<int>.Add(this.reservedFactionNameIds, t1);
            x0 = 1;
            goto L_20FBA7C;
            L_20FBA78:
            x0 = 0;
            L_20FBA7C:
            return x0;
            L_20FBAA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20FBAA4 Offset: 0x20FBAA4
        private int GetNonUniqueRandomNameId(FactionType factionTypeFlags, float factionVirtue = 0.5)
        {
            if ((*(0x3B0BC41) & 1) != 0) {
                f8 = f0;
                x0 = this;
                x1 = factionTypeFlags;
                x19 = factionTypeFlags;
                x2 = factionVirtue;
                x20 = this;
                goto L_20FBAF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionNames.FactionName>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionNames.FactionName>.get_Item()));
            *(0x3B0BC41) = 1;
            f8 = f0;
            L_20FBAF0:
            if (this.names == 0) goto L_20FBBB0;
            if (MEM32(this.names + 0x18) < 1) goto L_20FBB8C;
            t1 = UnityEngine.Random.Range(0, MEM32(this.names + 0x18));
            x0 = t1;
            x21 = t1;
            x22 = t1;
            x23 = &slot(methodof(System.Collections.Generic.List<FactionNames.FactionName>.get_Item()));
            x9 = this.names;
            L_20FBB24:
            if (x9 == 0) goto L_20FBBB0;
            t2 = System.Collections.Generic.List<FactionNames.FactionName>.get_Item(x9, x22);
            if (local_1c < f8) {
                x0 = t2;
                goto L_20FBB6C;
            }
            if (local_18 > f8) {
                x0 = t2;
                goto L_20FBB6C;
            }
            if ((local_10 & factionTypeFlags) != factionTypeFlags) {
                x0 = t2;
                goto L_20FBB6C;
            }
            if ((local_14 & 1) != 0) goto L_20FBB94;
            x0 = t2;
            L_20FBB6C:
            if (this.names == 0) goto L_20FBBB0;
            if (((x22 + 1) < MEM32(this.names + 0x18) ? (x22 + 1) : 0) != x21) {
                x22 = ((x22 + 1) < MEM32(this.names + 0x18) ? (x22 + 1) : 0);
                x9 = this.names;
                goto L_20FBB24;
            }
            L_20FBB8C:
            x0 = -1;
            goto L_20FBB98;
            L_20FBB94:
            x0 = local_0;
            L_20FBB98:
            return x0;
            L_20FBBB0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20FBBB4 Offset: 0x20FBBB4
        private int GetRandomSuffixId(bool ensureUnique, string factionName, FactionType factionTypeFlags, float factionVirtue = 0.5)
        {
            if ((*(0x3B0BC42) & 1) != 0) {
                f8 = f0;
                x1 = ensureUnique;
                x19 = this;
                x2 = factionName;
                x20 = factionTypeFlags;
                x21 = factionName;
                x22 = ensureUnique;
                x23 = 0x3b0b000;
                x3 = factionTypeFlags;
                x4 = factionVirtue;
                goto L_20FBC48;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionNames.FactionSuffix>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionNames.FactionSuffix>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionNames.FactionSuffix>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Contains()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionNames.FactionSuffix>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionNames.FactionSuffix>.get_Count()));
            *(0x3B0BC42) = 1;
            f8 = f0;
            x23 = 0x3b0b000;
            L_20FBC48:
            local_60 = f0;
            local_68 = f0;
            local_40 = f0;
            local_48 = f0;
            if (this.suffixes == 0) {
                x0 = this.suffixes;
                goto L_20FBDC8;
            }
            if (MEM32(this.suffixes + 0x18) < 1) goto L_20FBD94;
            t1 = System.Collections.Generic.List<FactionNames.FactionSuffix>.GetEnumerator(this.suffixes);
            local_50 = local_10;
            local_58 = local_18;
            local_40 = local_0;
            local_70 = local_30;
            x0 = t1;
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<FactionNames.FactionSuffix>.Dispose()));
            x26 = 0;
            x27 = &slot(methodof(System.Collections.Generic.List.Enumerator<FactionNames.FactionSuffix>.MoveNext()));
            x28 = &slot(methodof(System.Collections.Generic.HashSet<int>.Contains()));
            L_20FBCB0:
            t2 = System.Collections.Generic.List.Enumerator<FactionNames.FactionSuffix>.MoveNext((sp + 0x40));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20FBD4C;
            }
            if ((local_30 & 1) == 0) {
                x0 = t2;
                goto L_20FBCB0;
            }
            if ((ensureUnique & 1) == 0) {
                x0 = t2;
                goto L_20FBCF0;
            }
            if (this.reservedSuffixIds == 0) {
                x0 = this.reservedSuffixIds;
                goto L_20FBDC0;
            }
            t3 = System.Collections.Generic.HashSet<int>.Contains(this.reservedSuffixIds, x24);
            if ((t3 & 1) != 0) {
                x0 = t3;
                goto L_20FBCB0;
            }
            x0 = t3;
            L_20FBCF0:
            if (MEM32(this.suffixes + 0x18) != 1) goto L_20FBCB0;
            if (f10 > f8) goto L_20FBCB0;
            if (f9 < f8) goto L_20FBCB0;
            if (factionName == 0) goto L_20FBDC4;
            t4 = System.String.Contains(factionName, x23, 3);
            if ((t4 & 1) != 0) {
                x0 = t4;
                goto L_20FBCB0;
            }
            if (this.suffixIdCache == 0) {
                x0 = t4;
                x23 = (x26 + 1);
                goto L_20FBDCC;
            }
            if (x26 >= MEM32(this.suffixIdCache + 0x18)) {
                x0 = t4;
                x23 = (x26 + 1);
                goto L_20FBDD0;
            }
            MEM32((this.suffixIdCache + x26) + 0x20) = x24;
            x0 = t4;
            x26 = (x26 + 1);
            goto L_20FBCB0;
            L_20FBD4C:
            System.Collections.Generic.List.Enumerator<FactionNames.FactionSuffix>.Dispose((sp + 0x40));
            x23 = x26;
            L_20FBD5C:
            if (x23 < 1) goto L_20FBD94;
            t5 = UnityEngine.Random.Range(0, x23);
            if (this.suffixIdCache == 0) {
                x0 = t5;
                x19 = this.suffixIdCache;
                goto L_20FBDC8;
            }
            if (t5 >= MEM32(this.suffixIdCache + 0x18)) {
                x0 = t5;
                x19 = this.suffixIdCache;
                goto L_20FBDD4;
            }
            x0 = MEM32((this.suffixIdCache + t5) + 0x20);
            goto L_20FBD98;
            L_20FBD94:
            x0 = -1;
            L_20FBD98:
            return x0;
            L_20FBDC0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20FBDC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20FBDC8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20FBDCC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20FBDD0:
            il2cpp_helper_0xB0EBC8(x0);
            L_20FBDD4:
            il2cpp_helper_0xB0EBC8(x0);
            x20 = x0;
            goto L_20FBE00;
            L_20FBE00:
            if (x1 != 1) goto L_20FBE30;
            t6 = __cxa_begin_catch(x20);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<FactionNames.FactionSuffix>.Dispose((sp + 0x40));
            if (MEM64(t6) == 0) goto L_20FBD5C;
            il2cpp_helper_0xAF5570(MEM64(t6));
            L_20FBE30:
            x21 = 0;
            goto L_20FBE3C;
            L_20FBE3C:
            System.Collections.Generic.List.Enumerator<FactionNames.FactionSuffix>.Dispose((sp + 0x40));
            if (x21 != 0) goto L_20FBE54;
            _Unwind_Resume(x20);
            L_20FBE54:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20FBE60 Offset: 0x20FBE60
        public string GetNameById(int nameId, int suffixId)
        {
            if ((*(0x3B0BC43) & 1) != 0) {
                x1 = nameId;
                x19 = suffixId;
                x2 = suffixId;
                x20 = this;
                x21 = nameId;
                goto L_20FBEB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, FactionNames.FactionSuffix>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, FactionNames.FactionName>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(" " /* string literal */);
            *(0x3B0BC43) = 1;
            L_20FBEB4:
            local_30 = f0;
            local_38 = f0;
            local_10 = f0;
            local_18 = f0;
            local_0 = f0;
            if (this.namesById == 0) {
                x0 = this.namesById;
                goto L_20FBF44;
            }
            t1 = System.Collections.Generic.Dictionary<int, FactionNames.FactionName>.TryGetValue(this.namesById, nameId, (sp + 0x30));
            if ((t1 & 1) == 0) goto L_20FBF2C;
            if (this.suffixesById == 0) {
                x0 = this.suffixesById;
                goto L_20FBF44;
            }
            t2 = System.Collections.Generic.Dictionary<int, FactionNames.FactionSuffix>.TryGetValue(this.suffixesById, suffixId, sp);
            if ((t2 & 1) == 0) goto L_20FBF2C;
            t3 = System.String.Concat(f0, " " /* string literal */, local_8);
            x0 = t3;
            goto L_20FBF30;
            L_20FBF2C:
            x0 = 0;
            L_20FBF30:
            return x0;
            L_20FBF44:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20FBF48 Offset: 0x20FBF48
        public string GetShortNameById(int nameId, int suffixId)
        {
            if ((*(0x3B0BC44) & 1) != 0) {
                x1 = nameId;
                x19 = nameId;
                x2 = suffixId;
                x20 = this;
                goto L_20FBF7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, FactionNames.FactionName>.TryGetValue()));
            *(0x3B0BC44) = 1;
            L_20FBF7C:
            local_0 = f0;
            local_8 = f0;
            if (this.namesById == 0) {
                x0 = this.namesById;
                goto L_20FBFC0;
            }
            t1 = System.Collections.Generic.Dictionary<int, FactionNames.FactionName>.TryGetValue(this.namesById, nameId, sp);
            return ((t1 & 1) != 0 ? f0 : 0);
            L_20FBFC0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20FC01C Offset: 0x20FC01C
        public string GetSuffixById(int suffixId)
        {
            if ((*(0x3B0BC45) & 1) != 0) {
                x1 = suffixId;
                x19 = suffixId;
                x20 = this;
                goto L_20FC050;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, FactionNames.FactionSuffix>.TryGetValue()));
            *(0x3B0BC45) = 1;
            L_20FC050:
            local_10 = f0;
            local_18 = f0;
            local_0 = f0;
            if (this.suffixesById == 0) {
                x0 = this.suffixesById;
                goto L_20FC098;
            }
            t1 = System.Collections.Generic.Dictionary<int, FactionNames.FactionSuffix>.TryGetValue(this.suffixesById, suffixId, sp);
            return ((t1 & 1) != 0 ? local_8 : 0);
            L_20FC098:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20FC09C Offset: 0x20FC09C
        public string GetShortSuffixById(int suffixId)
        {
            if ((*(0x3B0BC46) & 1) != 0) {
                x1 = suffixId;
                x19 = suffixId;
                x20 = this;
                goto L_20FC0D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, FactionNames.FactionSuffix>.TryGetValue()));
            *(0x3B0BC46) = 1;
            L_20FC0D0:
            local_10 = f0;
            local_18 = f0;
            local_0 = f0;
            if (this.suffixesById == 0) {
                x0 = this.suffixesById;
                goto L_20FC124;
            }
            t1 = System.Collections.Generic.Dictionary<int, FactionNames.FactionSuffix>.TryGetValue(this.suffixesById, suffixId, sp);
            if ((t1 & 1) == 0) goto L_20FC110;
            if (f0 != 0) {
                x0 = f0;
                goto L_20FC114;
            }
            x0 = local_8;
            goto L_20FC114;
            L_20FC110:
            x0 = 0;
            L_20FC114:
            return x0;
            L_20FC124:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20FC128 Offset: 0x20FC128
        public bool IsAssigned(int id)
        {
            if ((*(0x3B0BC47) & 1) != 0) {
                x1 = id;
                x19 = id;
                x20 = this;
                goto L_20FC158;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Contains()));
            *(0x3B0BC47) = 1;
            L_20FC158:
            if (this.reservedFactionNameIds == 0) {
                x0 = this.reservedFactionNameIds;
                goto L_20FC17C;
            }
            return System.Collections.Generic.HashSet<int>.Contains(this.reservedFactionNameIds, id); // tail call
            L_20FC17C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20FC180 Offset: 0x20FC180
        public void ReserveName(int id)
        {
            if ((*(0x3B0BC48) & 1) != 0) {
                x1 = id;
                x19 = id;
                x20 = this;
                goto L_20FC1C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Contains()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<int>.Remove()));
            *(0x3B0BC48) = 1;
            L_20FC1C8:
            if (this.reservedFactionNameIds == 0) {
                x0 = this.reservedFactionNameIds;
                goto L_20FC234;
            }
            t1 = System.Collections.Generic.HashSet<int>.Contains(this.reservedFactionNameIds, id);
            if ((t1 & 1) == 0) goto L_20FC1F4;
            return;
            L_20FC1F4:
            if (this.reservedFactionNameIds == 0) {
                x0 = this.reservedFactionNameIds;
                goto L_20FC234;
            }
            System.Collections.Generic.HashSet<int>.Add(this.reservedFactionNameIds, id);
            if (this.unassignedFactionNameIds == 0) {
                x0 = this.unassignedFactionNameIds;
                goto L_20FC234;
            }
            return System.Collections.Generic.List<int>.Remove(this.unassignedFactionNameIds, id); // tail call
            L_20FC234:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20FC238 Offset: 0x20FC238
        public void FreeName(int id)
        {
            if ((*(0x3B0BC49) & 1) != 0) {
                x19 = id;
                x20 = this;
                goto L_20FC274;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Remove()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<int>.Add()));
            *(0x3B0BC49) = 1;
            L_20FC274:
            t1 = Pixelfactor.IP.Engine.Factions.FactionNames.IsAssigned(this, id);
            if ((t1 & 1) == 0) goto L_20FC2E8;
            if (this.reservedFactionNameIds == 0) {
                x0 = this.reservedFactionNameIds;
                goto L_20FC310;
            }
            System.Collections.Generic.HashSet<int>.Remove(this.reservedFactionNameIds, id);
            if (this.unassignedFactionNameIds == 0) {
                x0 = this.unassignedFactionNameIds;
                goto L_20FC310;
            }
            MEM32(this.unassignedFactionNameIds + 0x1C) = (MEM32(this.unassignedFactionNameIds + 0x1C) + 1);
            if (MEM64(this.unassignedFactionNameIds + 0x10) == 0) {
                x0 = this.unassignedFactionNameIds;
                goto L_20FC310;
            }
            if (MEM64(this.unassignedFactionNameIds + 0x18) >= MEM32(MEM64(this.unassignedFactionNameIds + 0x10) + 0x18)) {
                x9 = methodof(System.Collections.Generic.List<int>.Add());
                goto L_20FC2F4;
            }
            MEM32(this.unassignedFactionNameIds + 0x18) = (MEM64(this.unassignedFactionNameIds + 0x18) + 1);
            MEM32((MEM64(this.unassignedFactionNameIds + 0x10) + MEM64(this.unassignedFactionNameIds + 0x18)) + 0x20) = id;
            L_20FC2E8:
            return;
            L_20FC2F4:
            System.Collections.Generic.List<int>.AddWithResize(this.unassignedFactionNameIds, id); // tail call
            return;
            L_20FC310:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20FC314 Offset: 0x20FC314
        public void ReserveSuffix(int generatedSuffixId)
        {
            if ((*(0x3B0BC4A) & 1) != 0) {
                x1 = generatedSuffixId;
                x19 = generatedSuffixId;
                x20 = this;
                goto L_20FC350;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Contains()));
            *(0x3B0BC4A) = 1;
            L_20FC350:
            if (this.reservedSuffixIds == 0) {
                x0 = this.reservedSuffixIds;
                goto L_20FC3A0;
            }
            t1 = System.Collections.Generic.HashSet<int>.Contains(this.reservedSuffixIds, generatedSuffixId);
            if ((t1 & 1) == 0) goto L_20FC37C;
            return;
            L_20FC37C:
            if (this.reservedSuffixIds == 0) {
                x0 = this.reservedSuffixIds;
                goto L_20FC3A0;
            }
            return System.Collections.Generic.HashSet<int>.Add(this.reservedSuffixIds, generatedSuffixId); // tail call
            L_20FC3A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20FC3A4 Offset: 0x20FC3A4
        public void FreeSuffix(int generatedNameId)
        {
            if ((*(0x3B0BC4B) & 1) != 0) {
                x1 = generatedNameId;
                x19 = generatedNameId;
                x20 = this;
                goto L_20FC3D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Remove()));
            *(0x3B0BC4B) = 1;
            L_20FC3D4:
            if (this.reservedSuffixIds == 0) {
                x0 = this.reservedSuffixIds;
                goto L_20FC3F8;
            }
            return System.Collections.Generic.HashSet<int>.Remove(this.reservedSuffixIds, generatedNameId); // tail call
            L_20FC3F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20FC3FC Offset: 0x20FC3FC
        public int get_ReservedNameCount()
        {
            if ((*(0x3B0BC4C) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_20FC428;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.get_Count()));
            *(0x3B0BC4C) = 1;
            L_20FC428:
            if (this.reservedFactionNameIds == 0) goto L_20FC440;
            return MEM32(this.reservedFactionNameIds + 0x20);
            L_20FC440:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20FC444 Offset: 0x20FC444
        public int get_FreeNameCount()
        {
            if ((*(0x3B0BC4D) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_20FC470;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<int>.get_Count()));
            *(0x3B0BC4D) = 1;
            L_20FC470:
            if (this.unassignedFactionNameIds == 0) goto L_20FC488;
            return MEM32(this.unassignedFactionNameIds + 0x18);
            L_20FC488:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20FC48C Offset: 0x20FC48C
        public IEnumerable<FactionNames.FactionName> get_Names()
        {
            return this.names;
        }

        // RVA: 0x20FC494 Offset: 0x20FC494
        public void .ctor()
        {
            if ((*(0x3B0BC4E) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.Dictionary<int, FactionNames.FactionName>));
                goto L_20FC520;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, FactionNames.FactionName>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, FactionNames.FactionSuffix>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<int, FactionNames.FactionSuffix>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<int, FactionNames.FactionName>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.HashSet<int>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<int>));
            *(0x3B0BC4E) = 1;
            x21 = &slot(typeof(System.Collections.Generic.Dictionary<int, FactionNames.FactionName>));
            L_20FC520:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_20FC640;
            System.Collections.Generic.Dictionary<int, FactionNames.FactionName>.ctor(x0, 0xc8);
            this.namesById = x0;
            IL2CPP_WRITE_BARRIER((this + 0x28), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, FactionNames.FactionSuffix>));
            if (x0 == 0) goto L_20FC640;
            System.Collections.Generic.Dictionary<int, FactionNames.FactionSuffix>.ctor(x0, 0xc8);
            this.suffixesById = x0;
            IL2CPP_WRITE_BARRIER((this + 0x30), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.HashSet<int>));
            if (x0 == 0) goto L_20FC640;
            System.Collections.Generic.HashSet<int>.ctor(x0);
            this.reservedSuffixIds = x0;
            IL2CPP_WRITE_BARRIER((this + 0x50), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<int>));
            if (x0 == 0) goto L_20FC640;
            System.Collections.Generic.List<int>.ctor(x0);
            this.unassignedFactionNameIds = x0;
            IL2CPP_WRITE_BARRIER((this + 0x58), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.HashSet<int>));
            if (x0 == 0) goto L_20FC640;
            System.Collections.Generic.HashSet<int>.ctor(x0);
            this.reservedFactionNameIds = x0;
            IL2CPP_WRITE_BARRIER((this + 0x60), x0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_20FC640:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            Pixelfactor.IP.Engine.Factions.FactionNames.<>c..cctor(); // tail call
            return;
        }
    }
}
