// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldGeneration
// TypeDefIndex: 1586
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldGeneration
{
    public class WorldBlueprintSectorGenerator
    {
        // ---- Fields ----
        private List<SectorBlueprint> sectorBlueprints; // 0x10
        private List<Line> sectorLines; // 0x18
        private HashSet<string> existingSectorNames; // 0x20
        private bool <UseRandomSectorNames>k__BackingField; // 0x28
        private List<string> <CustomSectorNames>k__BackingField; // 0x30
        private readonly Random <Random>k__BackingField; // 0x38
        private Queue<string> availableSectorNames; // 0x40

        // ---- Methods ----

        // RVA: 0x2019F3C Offset: 0x2019F3C
        public bool get_UseRandomSectorNames()
        {
            return this.<UseRandomSectorNames>k__BackingField;
        }

        // RVA: 0x2019F44 Offset: 0x2019F44
        public void set_UseRandomSectorNames(bool value)
        {
            this.<UseRandomSectorNames>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x2019F50 Offset: 0x2019F50
        public List<string> get_CustomSectorNames()
        {
            return this.<CustomSectorNames>k__BackingField;
        }

        // RVA: 0x2019F58 Offset: 0x2019F58
        public void set_CustomSectorNames(List<string> value)
        {
            this.<CustomSectorNames>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x30), value); // tail call
            return;
        }

        // RVA: 0x2019F60 Offset: 0x2019F60
        public Random get_Random()
        {
            return this.<Random>k__BackingField;
        }

        // RVA: 0x2018430 Offset: 0x2018430
        public void .ctor(Random random)
        {
            if ((*(0x3B0B4B0) & 1) != 0) {
                x1 = random;
                x19 = random;
                x20 = this;
                x22 = &slot(typeof(System.Collections.Generic.List<SectorBlueprint>));
                goto L_20184C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<string>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.HashSet<string>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Line>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorBlueprint>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Line>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<SectorBlueprint>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<string>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Queue<string>));
            *(0x3B0B4B0) = 1;
            x22 = &slot(typeof(System.Collections.Generic.List<SectorBlueprint>));
            L_20184C0:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_20185C8;
            System.Collections.Generic.List<object>.ctor(x0);
            this.sectorBlueprints = x0;
            IL2CPP_WRITE_BARRIER((this + 0x10), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<Line>));
            if (x0 == 0) goto L_20185C8;
            System.Collections.Generic.List<object>.ctor(x0);
            this.sectorLines = x0;
            IL2CPP_WRITE_BARRIER((this + 0x18), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.HashSet<string>));
            if (x0 == 0) goto L_20185C8;
            System.Collections.Generic.HashSet<object>.ctor(x0, 0x40);
            this.existingSectorNames = x0;
            IL2CPP_WRITE_BARRIER((this + 0x20), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Queue<string>));
            if (x0 == 0) goto L_20185C8;
            System.Collections.Generic.Queue<object>.ctor(x0, 0x20);
            this.availableSectorNames = x0;
            IL2CPP_WRITE_BARRIER((this + 0x40), x0);
            System.Object.ctor(this);
            this.<Random>k__BackingField = random;
            IL2CPP_WRITE_BARRIER((this + 0x38), random); // tail call
            return;
            L_20185C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2019F68 Offset: 0x2019F68
        private SectorBlueprint GetNextNode(List<SectorBlueprint> nodes, WorldGeneratorSettings settings)
        {
            if ((*(0x3B0B4B1) & 1) != 0) {
                x1 = nodes;
                x19 = this;
                x2 = settings;
                x20 = settings;
                x21 = nodes;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorGenerator.<>c__DisplayClass17_0));
                goto L_2019FE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandomWeighted<WorldBlueprintSectorGenerator.WeightedNode>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<SectorBlueprint, WorldBlueprintSectorGenerator.WeightedNode>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<WorldBlueprintSectorGenerator.WeightedNode>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<SectorBlueprint, WorldBlueprintSectorGenerator.WeightedNode>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorGenerator.<>c__DisplayClass17_0.<GetNextNode>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorGenerator.<>c__DisplayClass17_0));
            *(0x3B0B4B1) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorGenerator.<>c__DisplayClass17_0));
            L_2019FE8:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_201A0B8;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), this);
            MEM64(x0 + 0x18) = nodes;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), nodes);
            MEM64(x0 + 0x20) = settings;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), settings);
            il2cpp_helper_0xB0EBB0(typeof(System.Func<SectorBlueprint, WorldBlueprintSectorGenerator.WeightedNode>));
            if (x0 == 0) goto L_201A0B8;
            System.Func<object, WorldBlueprintSectorGenerator.WeightedNode>.ctor(x0, x0, methodof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorGenerator.<>c__DisplayClass17_0.<GetNextNode>b__0()));
            t1 = System.Linq.Enumerable.Select<object, WorldBlueprintSectorGenerator.WeightedNode>(MEM64((x0 + 0x18)), x0);
            System.Linq.Enumerable.ToList<WorldBlueprintSectorGenerator.WeightedNode>(t1);
            return Pixelfactor.Unity.Utils.CollectionExtensions.GetRandomWeighted<WorldBlueprintSectorGenerator.WeightedNode>(x0, this.<Random>k__BackingField, -1); // tail call
            L_201A0B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x201A0C4 Offset: 0x201A0C4
        private float WeightNodeBySnakinessSetting(IEnumerable<SectorBlueprint> nodes, SectorBlueprint node, float snakiness)
        {
            if ((*(0x3B0B4B2) & 1) != 0) {
                f8 = f0;
                x1 = nodes;
                x19 = node;
                x2 = node;
                x20 = nodes;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorGenerator.<>c));
                x3 = snakiness;
                goto L_201A138;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Max<SectorBlueprint>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<SectorBlueprint, int>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorConnection>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorGenerator.<>c.<WeightNodeBySnakinessSetting>b__18_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorGenerator.<>c));
            *(0x3B0B4B2) = 1;
            f8 = f0;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorGenerator.<>c));
            L_201A138:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_201A14C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_201A14C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_201A1B4;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<SectorBlueprint, int>));
                goto L_201A170;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x21 = &slot(typeof(System.Func<SectorBlueprint, int>));
            L_201A170:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_201A21C;
            System.Func<object, int>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorGenerator.<>c.<WeightNodeBySnakinessSetting>b__18_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x8), x0);
            x21 = x0;
            L_201A1B4:
            t1 = System.Linq.Enumerable.Max<object>(nodes, x21);
            if (node == 0) {
                x0 = t1;
                goto L_201A21C;
            }
            if (MEM64(node + 0x28) == 0) {
                x0 = t1;
                goto L_201A21C;
            }
            return t1;
            L_201A21C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20185CC Offset: 0x20185CC
        public List<SectorBlueprint> Generate(WorldGeneratorSettings settings)
        {
            if ((*(0x3B0B4B3) & 1) != 0) {
                x1 = settings;
                x19 = this;
                x20 = settings;
                goto L_2018730;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<SectorBlueprint, Vector3>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<SectorBlueprint>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<string>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<SectorBlueprint, Vector3>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorBlueprint>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<string>.RemoveAt()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorBlueprint>.Remove()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorBlueprint>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorConnection>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<string>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<string>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorBlueprint>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<string>.Enqueue()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldGeneration.Models.SectorConnection));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorGenerator.<>c.<Generate>b__19_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorGenerator.<>c));
            IL2CPP_RUNTIME_CLASS_INIT(" connected to " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" and " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Created new sector node " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Forcing to use random sector names as no name list was provided or name list did not have enough names" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Created new connection between " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Exceeed maximum number of attempts when tryingn to generate sector" /* string literal */);
            *(0x3B0B4B3) = 1;
            L_2018730:
            Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorGenerator.Clear(this);
            if (settings == 0) goto L_2018DA4;
            if (this.<Random>k__BackingField == 0) {
                x0 = this.<Random>k__BackingField;
                goto L_2018DA4;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this.<Random>k__BackingField) + 0x198))(this.<Random>k__BackingField, MEM32(settings + 0x30), (MEM32(settings + 0x34) + 1), MEM64(MEM64(this.<Random>k__BackingField) + 0x1A0), x4, x5, x6, x7);
            if (this.<UseRandomSectorNames>k__BackingField != 0) {
                x21 = t1;
                goto L_201884C;
            }
            if (this.<CustomSectorNames>k__BackingField == 0) {
                x21 = t1;
                x22 = &slot(typeof(UnityEngine.Debug));
                goto L_2018780;
            }
            if (MEM32(this.<CustomSectorNames>k__BackingField + 0x18) >= t1) {
                x0 = this.<CustomSectorNames>k__BackingField;
                x21 = t1;
                goto L_20187B0;
            }
            x21 = t1;
            x22 = &slot(typeof(UnityEngine.Debug));
            L_2018780:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x22 = &slot("Forcing to use random sector names as no name list was provided or name list did not have enough names" /* string literal */);
                goto L_2018798;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x22 = &slot("Forcing to use random sector names as no name list was provided or name list did not have enough names" /* string literal */);
            L_2018798:
            UnityEngine.Debug.LogError(MEM64(x22));
            this.<UseRandomSectorNames>k__BackingField = 1;
            goto L_201884C;
            L_20187B0:
            t2 = System.Linq.Enumerable.ToList<object>(x0);
            if (x21 < 1) goto L_201884C;
            if (t2 == 0) {
                x0 = t2;
                goto L_2018DA4;
            }
            x22 = t2;
            x25 = &slot(methodof(System.Collections.Generic.List<string>.get_Item()));
            x26 = &slot(methodof(System.Collections.Generic.Queue<string>.Enqueue()));
            x27 = &slot(methodof(System.Collections.Generic.List<string>.RemoveAt()));
            x28 = x21;
            L_20187EC:
            if (this.<Random>k__BackingField == 0) {
                x0 = this.<Random>k__BackingField;
                goto L_2018DA4;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(this.<Random>k__BackingField) + 0x198))(this.<Random>k__BackingField, 0, MEM32(x22 + 0x18), MEM64(MEM64(this.<Random>k__BackingField) + 0x1A0), x4, x5, x6, x7);
            t4 = System.Collections.Generic.List<object>.get_Item(x22, t3);
            if (this.availableSectorNames == 0) {
                x0 = t4;
                goto L_2018DA4;
            }
            System.Collections.Generic.Queue<object>.Enqueue(this.availableSectorNames, t4);
            System.Collections.Generic.List<object>.RemoveAt(x22, t3);
            if (x21 != 1) {
                x28 = (x28 - 1);
                goto L_20187EC;
            }
            L_201884C:
            if (*(0x3B0666F) != 0) {
                x22 = &slot(methodof(System.Linq.Enumerable.ToList<SectorBlueprint>()));
                goto L_2018874;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            x22 = &slot(methodof(System.Linq.Enumerable.ToList<SectorBlueprint>()));
            L_2018874:
            Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorGenerator.CreateAndAddNewSector(this, settings, x2);
            t5 = System.Linq.Enumerable.ToList<object>(this.sectorBlueprints);
            if (this.sectorBlueprints == 0) {
                x0 = t5;
                goto L_2018DA4;
            }
            f12 = *(0x2ADDBE8);
            x0 = t5;
            x22 = t5;
            x26 = &slot(typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorGenerator.<>c));
            x27 = 0;
            x28 = &slot(methodof(System.Collections.Generic.List<SectorBlueprint>.get_Item()));
            x8 = this.sectorBlueprints;
            L_20188D4:
            if (MEM32(x8 + 0x18) >= x21) goto L_2018D34;
            if (x22 == 0) goto L_2018DA4;
            if (x27 >= x29) goto L_2018D34;
            if (MEM32(x22 + 0x18) <= 0) goto L_2018D34;
            t6 = Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorGenerator.GetNextNode(this, x22, settings);
            if (t6 == 0) {
                x0 = t6;
                goto L_2018DA4;
            }
            if (MEM64(t6 + 0x28) == 0) {
                x0 = t6;
                goto L_2018DA4;
            }
            if (MEM32(MEM64(t6 + 0x28) + 0x18) >= MEM32(settings + 0x44)) {
                x0 = t6;
                goto L_2018D24;
            }
            Pixelfactor.IP.Geometry.RandomXZUnitVector(this.<Random>k__BackingField);
            t7 = Pixelfactor.IP.Engine.WorldGeneration.Models.SectorBlueprint.ConnectionExistsAtDirection(t6, x1, x2);
            if ((t7 & 1) != 0) {
                x0 = t7;
                goto L_2018D24;
            }
            t8 = Pixelfactor.Unity.Utils.RandExtensions.NextFloat(this.<Random>k__BackingField, 0, x2);
            if (MEM8(settings + 0x2C) == 0) {
                f10 = f2;
                f11 = t8;
                f13 = MEM32(t6 + 0x14);
                f14 = MEM32(t6 + 0x18);
                f15 = MEM32(t6 + 0x1C);
                f8 = f0;
                f9 = f1;
                x23 = t6;
                goto L_2018A84;
            }
            t9 = Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorGenerator.GetSnapNode(this, settings, t6, x3);
            if (t9 == 0) {
                f10 = f2;
                f11 = t8;
                f13 = MEM32(t6 + 0x14);
                f14 = MEM32(t6 + 0x18);
                f15 = MEM32(t6 + 0x1C);
                f8 = f0;
                f9 = f1;
                x23 = t6;
                goto L_2018A84;
            }
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.WorldGeneration.Models.SectorConnection));
            if (x0 == 0) goto L_2018DA4;
            Pixelfactor.IP.Engine.WorldGeneration.Models.SectorConnection.ctor(x0, t9);
            Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorGenerator.ApplyConnection(this, t6, x0);
            if (MEM32(typeof(Pixelfactor.IP.LogWrapper) + 0xE0) != 0) {
                x23 = t6;
                x24 = x0;
                x25 = t9;
                goto L_20189E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.LogWrapper));
            x23 = t6;
            x24 = x0;
            x25 = t9;
            L_20189E0:
            t10 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t10 & 1) == 0) {
                x0 = t10;
                goto L_2018A48;
            }
            t11 = System.String.Concat("Created new connection between " /* string literal */, MEM64(x25 + 0x40), " and " /* string literal */, MEM64(x23 + 0x40));
            if (MEM32(typeof(Pixelfactor.IP.LogWrapper) + 0xE0) != 0) {
                x25 = t11;
                goto L_2018A34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.LogWrapper));
            x25 = t11;
            L_2018A34:
            Pixelfactor.IP.LogWrapper.Log(x25, 0, 1);
            L_2018A48:
            if (MEM64(x23 + 0x28) == 0) goto L_2018DA4;
            if (MEM32(MEM64(x23 + 0x28) + 0x18) < MEM32(settings + 0x44)) goto L_2018A78;
            t12 = System.Collections.Generic.List<object>.Remove(x22, x23);
            x0 = t12;
            L_2018A78:
            if (MEM64(x24 + 0x10) != 0) {
                x1 = MEM64(x24 + 0x10);
                goto L_2018CF8;
            }
            x1 = MEM64(x24 + 0x10);
            goto L_2018DA4;
            L_2018A84:
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x0 = MEM64(x26);
                x24 = this.sectorBlueprints;
                goto L_2018A9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x0 = MEM64(x26);
            x24 = this.sectorBlueprints;
            L_2018A9C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) != 0) {
                x25 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2018B14;
            }
            if (MEM32(x0 + 0xE0) != 0) goto L_2018AB8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x26);
            L_2018AB8:
            il2cpp_helper_0xB0EBB0(typeof(System.Func<SectorBlueprint, Vector3>));
            if (x0 == 0) goto L_2018DA4;
            System.Func<object, Vector3>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorGenerator.<>c.<Generate>b__19_0()));
            MEM64(MEM64(MEM64(x26) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x26) + 0xB8) + 0x10), x0);
            x25 = x0;
            x28 = &slot(methodof(System.Collections.Generic.List<SectorBlueprint>.get_Item()));
            L_2018B14:
            t13 = System.Linq.Enumerable.Select<object, Vector3>(x24, x25);
            t14 = Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorGenerator.SectorIntersectsArea(t13, x1, x2);
            if ((t14 & 1) != 0) {
                x0 = t14;
                goto L_2018D24;
            }
            t15 = Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorGenerator.ConnectionIntersects(this, x1, x2, x3, x4);
            if ((t15 & 1) != 0) {
                x0 = t15;
                goto L_2018D24;
            }
            t16 = Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorGenerator.CreateAndAddNewSector(this, settings, x2);
            if (MEM32(typeof(Pixelfactor.IP.LogWrapper) + 0xE0) != 0) {
                x24 = t16;
                goto L_2018BBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.LogWrapper));
            x24 = t16;
            L_2018BBC:
            t17 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t17 & 1) == 0) {
                x0 = t17;
                goto L_2018C28;
            }
            if (x24 == 0) {
                x0 = t17;
                goto L_2018DA4;
            }
            t18 = System.String.Concat("Created new sector node " /* string literal */, MEM64(x24 + 0x40), " connected to " /* string literal */, MEM64(x23 + 0x40));
            if (MEM32(typeof(Pixelfactor.IP.LogWrapper) + 0xE0) != 0) {
                x25 = t18;
                goto L_2018C14;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.LogWrapper));
            x25 = t18;
            L_2018C14:
            Pixelfactor.IP.LogWrapper.Log(x25, 0, 1);
            L_2018C28:
            MEM32(x22 + 0x1C) = (MEM32(x22 + 0x1C) + 1);
            if (MEM64(x22 + 0x10) == 0) goto L_2018DA4;
            if (MEM64(x22 + 0x18) >= MEM32(MEM64(x22 + 0x10) + 0x18)) {
                x9 = methodof(System.Collections.Generic.List<SectorBlueprint>.Add());
                goto L_2018C74;
            }
            MEM32(x22 + 0x18) = (MEM64(x22 + 0x18) + 1);
            MEM64((MEM64(x22 + 0x10) + MEM64(x22 + 0x18)) + 0x20) = x24;
            IL2CPP_WRITE_BARRIER(((MEM64(x22 + 0x10) + MEM64(x22 + 0x18)) + 0x20), x24);
            goto L_2018C8C;
            L_2018C74:
            System.Collections.Generic.List<object>.AddWithResize(x22, x24);
            L_2018C8C:
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.WorldGeneration.Models.SectorConnection));
            if (x0 == 0) goto L_2018DA4;
            Pixelfactor.IP.Engine.WorldGeneration.Models.SectorConnection.ctor(x0, x24);
            Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorGenerator.ApplyConnection(this, x23, x0);
            if (MEM64(x23 + 0x28) == 0) goto L_2018DA4;
            if (MEM32(MEM64(x23 + 0x28) + 0x18) < MEM32(settings + 0x44)) {
                x25 = x0;
                goto L_2018CF0;
            }
            t19 = System.Collections.Generic.List<object>.Remove(x22, x23);
            x0 = t19;
            x25 = x0;
            L_2018CF0:
            if (MEM64(x25 + 0x10) == 0) {
                x1 = MEM64(x25 + 0x10);
                goto L_2018DA4;
            }
            x1 = MEM64(x25 + 0x10);
            L_2018CF8:
            if (MEM64(x1 + 0x28) == 0) goto L_2018DA4;
            if (MEM32(MEM64(x1 + 0x28) + 0x18) < MEM32(settings + 0x44)) goto L_2018D24;
            t20 = System.Collections.Generic.List<object>.Remove(x22, x1);
            x0 = t20;
            L_2018D24:
            if (this.sectorBlueprints != 0) {
                x27 = (x27 + 1);
                x8 = this.sectorBlueprints;
                goto L_20188D4;
            }
            goto L_2018DA4;
            L_2018D34:
            if (x27 < x29) goto L_2018D70;
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) goto L_2018D54;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            L_2018D54:
            UnityEngine.Debug.LogWarning("Exceeed maximum number of attempts when tryingn to generate sector" /* string literal */);
            if (this.sectorBlueprints == 0) goto L_2018DA4;
            x8 = this.sectorBlueprints;
            L_2018D70:
            x20 = 0;
            L_2018D74:
            if (x20 >= MEM32(x8 + 0x18)) goto L_2018DA8;
            t21 = System.Collections.Generic.List<object>.get_Item(x8, x20);
            if (t21 == 0) {
                x0 = t21;
                goto L_2018DA4;
            }
            MEM32(t21 + 0x10) = x20;
            if (this.sectorBlueprints != 0) {
                x20 = (x20 + 1);
                x8 = this.sectorBlueprints;
                goto L_2018D74;
            }
            x0 = t21;
            L_2018DA4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2018DA8:
            return x8;
        }

        // RVA: 0x201A2E0 Offset: 0x201A2E0
        private SectorBlueprint CreateAndAddNewSector(WorldGeneratorSettings settings, Vector3 newSectorPosition)
        {
            t1 = Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorGenerator.CreateNewSector(settings, this.<Random>k__BackingField, newSectorPosition);
            Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorGenerator.NameSector(this, t1);
            Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorGenerator.AddSector(this, t1);
            return t1;
        }

        // RVA: 0x201AF90 Offset: 0x201AF90
        private void AddSector(SectorBlueprint newSectorNode)
        {
            if ((*(0x3B0B4B4) & 1) != 0) {
                x1 = newSectorNode;
                x19 = newSectorNode;
                x20 = this;
                goto L_201AFCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<string>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorBlueprint>.Add()));
            *(0x3B0B4B4) = 1;
            L_201AFCC:
            if (this.sectorBlueprints == 0) {
                x0 = this.sectorBlueprints;
                goto L_201B064;
            }
            MEM32(this.sectorBlueprints + 0x1C) = (MEM32(this.sectorBlueprints + 0x1C) + 1);
            if (MEM64(this.sectorBlueprints + 0x10) == 0) {
                x0 = this.sectorBlueprints;
                goto L_201B064;
            }
            if (MEM64(this.sectorBlueprints + 0x18) >= MEM32(MEM64(this.sectorBlueprints + 0x10) + 0x18)) {
                x0 = this.sectorBlueprints;
                x9 = methodof(System.Collections.Generic.List<SectorBlueprint>.Add());
                goto L_201B028;
            }
            MEM32(this.sectorBlueprints + 0x18) = (MEM64(this.sectorBlueprints + 0x18) + 1);
            MEM64((MEM64(this.sectorBlueprints + 0x10) + MEM64(this.sectorBlueprints + 0x18)) + 0x20) = newSectorNode;
            IL2CPP_WRITE_BARRIER(((MEM64(this.sectorBlueprints + 0x10) + MEM64(this.sectorBlueprints + 0x18)) + 0x20), newSectorNode);
            if (newSectorNode != 0) goto L_201B040;
            goto L_201B064;
            L_201B028:
            System.Collections.Generic.List<object>.AddWithResize(x0, newSectorNode);
            if (newSectorNode == 0) goto L_201B064;
            L_201B040:
            if (this.existingSectorNames == 0) {
                x0 = this.existingSectorNames;
                goto L_201B064;
            }
            return System.Collections.Generic.HashSet<object>.Add(this.existingSectorNames, MEM64(newSectorNode + 0x40)); // tail call
            L_201B064:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x201A220 Offset: 0x201A220
        private void Clear()
        {
            if ((*(0x3B0B4B5) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_201A264;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<string>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorBlueprint>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Line>.Clear()));
            *(0x3B0B4B5) = 1;
            L_201A264:
            if (this.sectorBlueprints == 0) goto L_201A2DC;
            MEM32(this.sectorBlueprints + 0x18) = 0;
            MEM32(this.sectorBlueprints + 0x1C) = (MEM32(this.sectorBlueprints + 0x1C) + 1);
            if (MEM32(this.sectorBlueprints + 0x18) < 1) {
                x2 = MEM32(this.sectorBlueprints + 0x18);
                goto L_201A290;
            }
            System.Array.Clear(MEM64(this.sectorBlueprints + 0x10), 0, MEM32(this.sectorBlueprints + 0x18));
            L_201A290:
            if (this.sectorLines == 0) goto L_201A2DC;
            MEM32(this.sectorLines + 0x18) = 0;
            MEM32(this.sectorLines + 0x1C) = (MEM32(this.sectorLines + 0x1C) + 1);
            if (MEM32(this.sectorLines + 0x18) < 1) {
                x2 = MEM32(this.sectorLines + 0x18);
                goto L_201A2BC;
            }
            System.Array.Clear(MEM64(this.sectorLines + 0x10), 0, MEM32(this.sectorLines + 0x18));
            L_201A2BC:
            if (this.existingSectorNames == 0) {
                x0 = this.existingSectorNames;
                goto L_201A2DC;
            }
            System.Collections.Generic.HashSet<object>.Clear(this.existingSectorNames); // tail call
            return;
            L_201A2DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x201AC18 Offset: 0x201AC18
        private void ApplyConnection(SectorBlueprint node, SectorConnection connection)
        {
            if ((*(0x3B0B4B6) & 1) != 0) {
                x0 = this;
                x1 = node;
                x19 = this;
                x2 = connection;
                x20 = node;
                x21 = connection;
                goto L_201AC80;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldGeneration.Models.Line));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Line>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorConnection>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldGeneration.Models.SectorConnection));
            *(0x3B0B4B6) = 1;
            L_201AC80:
            if (node == 0) goto L_201AE64;
            if (MEM64(node + 0x28) == 0) {
                x0 = MEM64(node + 0x28);
                goto L_201AE64;
            }
            MEM32(MEM64(node + 0x28) + 0x1C) = (MEM32(MEM64(node + 0x28) + 0x1C) + 1);
            if (MEM64(MEM64(node + 0x28) + 0x10) == 0) {
                x0 = MEM64(node + 0x28);
                goto L_201AE64;
            }
            if (MEM64(MEM64(node + 0x28) + 0x18) >= MEM32(MEM64(MEM64(node + 0x28) + 0x10) + 0x18)) {
                x0 = MEM64(node + 0x28);
                x24 = &slot(methodof(System.Collections.Generic.List<SectorConnection>.Add()));
                x9 = methodof(System.Collections.Generic.List<SectorConnection>.Add());
                goto L_201ACE0;
            }
            MEM32(MEM64(node + 0x28) + 0x18) = (MEM64(MEM64(node + 0x28) + 0x18) + 1);
            MEM64((MEM64(MEM64(node + 0x28) + 0x10) + MEM64(MEM64(node + 0x28) + 0x18)) + 0x20) = connection;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(node + 0x28) + 0x10) + MEM64(MEM64(node + 0x28) + 0x18)) + 0x20), connection);
            if (connection != 0) {
                x24 = &slot(methodof(System.Collections.Generic.List<SectorConnection>.Add()));
                goto L_201ACF8;
            }
            goto L_201AE64;
            L_201ACE0:
            System.Collections.Generic.List<object>.AddWithResize(x0, connection);
            if (connection == 0) goto L_201AE64;
            L_201ACF8:
            if (MEM64(connection + 0x10) == 0) goto L_201AE64;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.WorldGeneration.Models.SectorConnection));
            if (x0 == 0) goto L_201AE64;
            Pixelfactor.IP.Engine.WorldGeneration.Models.SectorConnection.ctor(x0, node);
            if (MEM64(MEM64(connection + 0x10) + 0x28) == 0) goto L_201AE64;
            MEM32(MEM64(MEM64(connection + 0x10) + 0x28) + 0x1C) = (MEM32(MEM64(MEM64(connection + 0x10) + 0x28) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(connection + 0x10) + 0x28) + 0x10) == 0) goto L_201AE64;
            if (MEM64(MEM64(MEM64(connection + 0x10) + 0x28) + 0x18) >= MEM32(MEM64(MEM64(MEM64(connection + 0x10) + 0x28) + 0x10) + 0x18)) {
                x22 = MEM64(MEM64(connection + 0x10) + 0x28);
                x23 = x0;
                x9 = MEM64(x24);
                goto L_201AD70;
            }
            MEM32(MEM64(MEM64(connection + 0x10) + 0x28) + 0x18) = (MEM64(MEM64(MEM64(connection + 0x10) + 0x28) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(connection + 0x10) + 0x28) + 0x10) + MEM64(MEM64(MEM64(connection + 0x10) + 0x28) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(connection + 0x10) + 0x28) + 0x10) + MEM64(MEM64(MEM64(connection + 0x10) + 0x28) + 0x18)) + 0x20), x0);
            goto L_201AD88;
            L_201AD70:
            System.Collections.Generic.List<object>.AddWithResize(x22, x23);
            L_201AD88:
            if (MEM64(connection + 0x10) == 0) goto L_201AE64;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.WorldGeneration.Models.Line));
            if (x0 == 0) goto L_201AE64;
            Pixelfactor.IP.Engine.WorldGeneration.Models.Line.ctor(x0, x1, x2);
            if (this.sectorLines == 0) {
                x0 = this.sectorLines;
                goto L_201AE64;
            }
            MEM32(this.sectorLines + 0x1C) = (MEM32(this.sectorLines + 0x1C) + 1);
            if (MEM64(this.sectorLines + 0x10) == 0) {
                x0 = this.sectorLines;
                goto L_201AE64;
            }
            if (MEM64(this.sectorLines + 0x18) >= MEM32(MEM64(this.sectorLines + 0x10) + 0x18)) {
                x20 = x0;
                x9 = methodof(System.Collections.Generic.List<Line>.Add());
                goto L_201AE38;
            }
            MEM32(this.sectorLines + 0x18) = (MEM64(this.sectorLines + 0x18) + 1);
            MEM64((MEM64(this.sectorLines + 0x10) + MEM64(this.sectorLines + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(this.sectorLines + 0x10) + MEM64(this.sectorLines + 0x18)) + 0x20), x0); // tail call
            return;
            L_201AE38:
            System.Collections.Generic.List<object>.AddWithResize(((MEM64(this.sectorLines + 0x10) + MEM64(this.sectorLines + 0x18)) + 0x20), x20); // tail call
            return;
            L_201AE64:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x201A64C Offset: 0x201A64C
        private static bool SectorIntersectsArea(IEnumerable<Vector3> sectorPositions, Vector3 newPosition, float sectorRadius)
        {
            if ((*(0x3B0B4B7) & 1) != 0) {
                f10 = f0;
                f11 = f3;
                f8 = f2;
                f9 = f1;
                x0 = sectorPositions;
                x1 = newPosition;
                x19 = sectorPositions;
                x2 = sectorRadius;
                x20 = 0x3b0b000;
                goto L_201A6C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Vector3>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Vector3>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            *(0x3B0B4B7) = 1;
            f10 = f0;
            f11 = f3;
            f8 = f2;
            f9 = f1;
            x20 = 0x3b0b000;
            L_201A6C4:
            if (sectorPositions == 0) goto L_201A91C;
            if (MEM16(MEM64(sectorPositions) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Vector3>);
                goto L_201A700;
            }
            x1 = typeof(System.Collections.Generic.IEnumerable<Vector3>);
            x10 = (MEM64(MEM64(sectorPositions) + 0xB0) + 8);
            x8 = MEM64(sectorPositions);
            x9 = MEM16(MEM64(sectorPositions) + 0x12A);
            L_201A6E8:
            if (MEM64(x10 - 0x8) == x1) goto L_201A710;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_201A6E8;
            }
            L_201A700:
            il2cpp_helper_0xB00148(sectorPositions);
            goto L_201A71C;
            L_201A710:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_201A71C:
            t1 = INDIRECT_CALL(MEM64(x0))(sectorPositions, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t1;
                x19 = t1;
                x22 = &slot(typeof(System.IDisposable));
                goto L_201A920;
            }
            f14 = (f11 + f11);
            x0 = t1;
            x19 = t1;
            x20 = &slot(typeof(System.Math));
            x21 = &slot(typeof(System.Collections.IEnumerator));
            x22 = &slot(typeof(System.IDisposable));
            x23 = &slot(typeof(System.Collections.Generic.IEnumerator<Vector3>));
            x24 = 0x3b06000;
            x25 = 1;
            L_201A75C:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x21);
                goto L_201A78C;
            }
            x1 = MEM64(x21);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_201A774:
            if (MEM64(x10 - 0x8) == x1) goto L_201A79C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_201A774;
            }
            L_201A78C:
            il2cpp_helper_0xB00148(x19);
            goto L_201A7A8;
            L_201A79C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_201A7A8:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_201A880;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_201A7E8;
            }
            x0 = t2;
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_201A7D0:
            if (MEM64(x10 - 0x8) == x1) goto L_201A7F8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_201A7D0;
            }
            L_201A7E8:
            il2cpp_helper_0xB00148(x19);
            goto L_201A804;
            L_201A7F8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_201A804:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM8(x24 + 0x710) != 0) {
                f11 = f0;
                f12 = f1;
                f13 = f2;
                goto L_201A830;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x24 + 0x710) = x25;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            L_201A830:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_201A840;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_201A840:
            if (sqrt((((f13 - f8) * (f13 - f8)) + (((f11 - f10) * (f11 - f10)) + ((f12 - f9) * (f12 - f9))))) >= 0) goto L_201A75C;
            if (x19 != 0) {
                x20 = 0;
                x21 = 1;
                x23 = 4;
                goto L_201A890;
            }
            x20 = 0;
            x21 = 1;
            x23 = 4;
            goto L_201A8E8;
            L_201A880:
            if (x19 == 0) {
                x20 = 0;
                x21 = 0;
                x23 = 5;
                goto L_201A8E8;
            }
            x20 = 0;
            x21 = 0;
            x23 = 5;
            L_201A890:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_201A8C0;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_201A8A8:
            if (MEM64(x10 - 0x8) == x1) goto L_201A8D0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_201A8A8;
            }
            L_201A8C0:
            il2cpp_helper_0xB00148(x19);
            goto L_201A8DC;
            L_201A8D0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_201A8DC:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            x0 = t4;
            L_201A8E8:
            if (x20 != 0) goto L_201A924;
            return ((x23 == 4 ? 1 : 0) & x21);
            L_201A91C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_201A920:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_201A924:
            il2cpp_helper_0xAF5570(x20);
            goto L_201A938;
            L_201A938:
            if (x1 != 1) {
                x21 = x0;
                goto L_201A964;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            if (x19 != 0) {
                x0 = t6;
                x20 = MEM64(t5);
                x21 = 0;
                x23 = 0;
                goto L_201A890;
            }
            x0 = t6;
            x20 = MEM64(t5);
            x21 = 0;
            x23 = 0;
            goto L_201A8E8;
            L_201A964:
            if (x19 == 0) {
                x20 = 0;
                goto L_201A9C4;
            }
            x20 = 0;
            L_201A96C:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_201A99C;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_201A984:
            if (MEM64(x10 - 0x8) == x1) goto L_201A9AC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_201A984;
            }
            L_201A99C:
            il2cpp_helper_0xB00148(x19);
            goto L_201A9B8;
            L_201A9AC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_201A9B8:
            t7 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_201A9C4:
            if (x20 != 0) goto L_201A9D0;
            _Unwind_Resume(x21);
            L_201A9D0:
            il2cpp_helper_0xAF5570(x20);
            if (x19 != 0) {
                x21 = x0;
                goto L_201A96C;
            }
            x21 = x0;
            goto L_201A9C4;
        }

        // RVA: 0x201B104 Offset: 0x201B104
        private static bool AreConnected(SectorBlueprint node1, SectorBlueprint node2)
        {
            if ((*(0x3B0B4B8) & 1) != 0) {
                x0 = node1;
                x1 = node2;
                x19 = node1;
                x20 = node2;
                goto L_201B18C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Contains<SectorBlueprint>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<SectorConnection, SectorBlueprint>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToArray<SectorBlueprint>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<SectorConnection, SectorBlueprint>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorGenerator.<>c.<AreConnected>b__25_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorGenerator.<>c.<AreConnected>b__25_1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorGenerator.<>c));
            *(0x3B0B4B8) = 1;
            L_201B18C:
            if (node1 == 0) goto L_201B340;
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorGenerator.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorGenerator.<>c);
                x21 = MEM64(node1 + 0x28);
                x25 = &slot(typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorGenerator.<>c));
                goto L_201B1B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorGenerator.<>c));
            x0 = typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorGenerator.<>c);
            x21 = MEM64(node1 + 0x28);
            x25 = &slot(typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorGenerator.<>c));
            L_201B1B0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x18) != 0) {
                x22 = MEM64(MEM64(x0 + 0xB8) + 0x18);
                x26 = &slot(typeof(System.Func<SectorConnection, SectorBlueprint>));
                goto L_201B218;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x26 = &slot(typeof(System.Func<SectorConnection, SectorBlueprint>));
                goto L_201B1D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x25);
            x26 = &slot(typeof(System.Func<SectorConnection, SectorBlueprint>));
            L_201B1D4:
            il2cpp_helper_0xB0EBB0(MEM64(x26));
            if (x0 == 0) goto L_201B340;
            System.Func<object, object>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorGenerator.<>c.<AreConnected>b__25_0()));
            MEM64(MEM64(MEM64(x25) + 0xB8) + 0x18) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x25) + 0xB8) + 0x18), x0);
            x22 = x0;
            L_201B218:
            t1 = System.Linq.Enumerable.Select<object, object>(x21, x22);
            t2 = System.Linq.Enumerable.ToArray<object>(t1);
            if (node2 == 0) {
                x0 = t2;
                goto L_201B340;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                x21 = t2;
                x22 = MEM64(node2 + 0x28);
                x27 = &slot(methodof(System.Linq.Enumerable.ToArray<SectorBlueprint>()));
                x28 = &slot(methodof(System.Linq.Enumerable.Select<SectorConnection, SectorBlueprint>()));
                goto L_201B260;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            x21 = t2;
            x22 = MEM64(node2 + 0x28);
            x27 = &slot(methodof(System.Linq.Enumerable.ToArray<SectorBlueprint>()));
            x28 = &slot(methodof(System.Linq.Enumerable.Select<SectorConnection, SectorBlueprint>()));
            L_201B260:
            if (MEM64(MEM64(x0 + 0xB8) + 0x20) != 0) {
                x23 = MEM64(MEM64(x0 + 0xB8) + 0x20);
                goto L_201B2C0;
            }
            if (MEM32(x0 + 0xE0) != 0) goto L_201B27C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x25);
            L_201B27C:
            il2cpp_helper_0xB0EBB0(MEM64(x26));
            if (x0 == 0) goto L_201B340;
            System.Func<object, object>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorGenerator.<>c.<AreConnected>b__25_1()));
            MEM64(MEM64(MEM64(x25) + 0xB8) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x25) + 0xB8) + 0x20), x0);
            x23 = x0;
            L_201B2C0:
            t3 = System.Linq.Enumerable.Select<object, object>(x22, x23);
            t4 = System.Linq.Enumerable.ToArray<object>(t3);
            t5 = System.Linq.Enumerable.Contains<object>(x21, node2);
            if ((t5 & 1) == 0) {
                x22 = t4;
                x24 = &slot(methodof(System.Linq.Enumerable.Contains<SectorBlueprint>()));
                goto L_201B318;
            }
            return 1;
            L_201B318:
            return System.Linq.Enumerable.Contains<object>(x22, node1); // tail call
            L_201B340:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x201A9E8 Offset: 0x201A9E8
        private bool ConnectionIntersects(Vector3 pos1, Vector3 pos2, float lengthAddition, float otherLineLengthAddition)
        {
            if ((*(0x3B0B4B9) & 1) != 0) {
                f10 = f5;
                f11 = f3;
                f12 = f2;
                f13 = f0;
                f8 = f7;
                f9 = f6;
                x0 = this;
                x1 = pos1;
                x19 = this;
                x2 = pos2;
                x3 = lengthAddition;
                x4 = otherLineLengthAddition;
                goto L_201AA6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Line>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Line>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Line>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Line>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector2>.get_HasValue()));
            *(0x3B0B4B9) = 1;
            f10 = f5;
            f11 = f3;
            f12 = f2;
            f13 = f0;
            f8 = f7;
            f9 = f6;
            L_201AA6C:
            local_20 = 0;
            local_28 = 0;
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            local_38 = f13;
            local_40 = f12;
            local_30 = f11;
            local_38 = f10;
            if (f9 <= 0) goto L_201AAA8;
            Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorGenerator.ExtendLine((sp + 0x38), (sp + 0x30), x2, x3, x4);
            L_201AAA8:
            if (this.sectorLines == 0) {
                x0 = this.sectorLines;
                goto L_201AB8C;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.sectorLines);
            x0 = t1;
            x19 = &slot(methodof(System.Collections.Generic.List.Enumerator<Line>.Dispose()));
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<Line>.MoveNext()));
            L_201AADC:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x18));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_201AB4C;
            }
            if (0 == 0) {
                x0 = t2;
                goto L_201AB88;
            }
            local_10 = *(0x10);
            local_18 = *(0x14);
            local_8 = *(0x18);
            local_10 = *(0x1C);
            if (f8 <= 0) {
                x0 = t2;
                goto L_201AB24;
            }
            Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorGenerator.ExtendLine((sp + 0x10), (sp + 8), x2, x3, x4);
            L_201AB24:
            t3 = Pixelfactor.IP.Engine.WorldGeneration.Models.Line.Intersection(x0, x1, x2, x3);
            if ((t3 & 0xff) == 0) {
                x0 = t3;
                goto L_201AADC;
            }
            x0 = t3;
            x20 = 1;
            x21 = 6;
            goto L_201AB54;
            L_201AB4C:
            x20 = 0;
            x21 = 7;
            L_201AB54:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x18));
            L_201AB60:
            return ((x21 == 6 ? 1 : 0) & x20);
            L_201AB88:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_201AB8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_201AB9C;
            L_201AB9C:
            if (x1 != 1) {
                x19 = x0;
                goto L_201ABD8;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x18));
            if (MEM64(t4) != 0) {
                x20 = MEM64(t4);
                goto L_201ABE0;
            }
            x20 = MEM64(t4);
            x21 = 0;
            goto L_201AB60;
            L_201ABD8:
            x20 = 0;
            goto L_201ABEC;
            L_201ABE0:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_201ABEC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x18));
            if (x20 != 0) goto L_201AC0C;
            _Unwind_Resume(x19);
            L_201AC0C:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x201B344 Offset: 0x201B344
        private static void ExtendLine(Vector2 p1, Vector2 p2, float lengthAddition, out Vector2 result1, out Vector2 result2)
        {
            if (*(0x3B067AA) != 0) {
                f10 = f4;
                f11 = f1;
                f12 = f0;
                f8 = f3;
                f9 = f2;
                x1 = p2;
                x19 = p2;
                x2 = lengthAddition;
                x20 = p1;
                x3 = result1;
                x4 = result2;
                goto L_201B398;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B067AA) = 1;
            f10 = f4;
            f11 = f1;
            f12 = f0;
            f8 = f3;
            f9 = f2;
            L_201B398:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f13 = (f8 - f11);
                f14 = (f9 - f12);
                goto L_201B3B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f13 = (f8 - f11);
            f14 = (f9 - f12);
            L_201B3B8:
            if (sqrt(((f14 * f14) + (f13 * f13))) <= *(0x2ADDC54)) goto L_201B3E4;
            f0 = (f14 / sqrt(((f14 * f14) + (f13 * f13))));
            f1 = (f13 / sqrt(((f14 * f14) + (f13 * f13))));
            goto L_201B418;
            L_201B3E4:
            if (*(0x3B0670E) != 0) goto L_201B404;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector2));
            *(0x3B0670E) = 1;
            L_201B404:
            f0 = MEM32(MEM64(typeof(UnityEngine.Vector2) + 0xB8));
            f1 = MEM32(MEM64(typeof(UnityEngine.Vector2) + 0xB8) + 0x4);
            L_201B418:
            MEM64(p1) = (f12 - (f0 * f10));
            MEM64(p1 + 0x8) = (f11 - (f1 * f10));
            MEM64(p2) = (f9 + (f0 * f10));
            MEM64(p2 + 0x8) = (f8 + (f1 * f10));
            return;
        }

        // RVA: 0x201A51C Offset: 0x201A51C
        private SectorBlueprint GetSnapNode(WorldGeneratorSettings settings, SectorBlueprint currentNode, Vector3 position)
        {
            if ((*(0x3B0B4BA) & 1) != 0) {
                x1 = settings;
                x19 = this;
                x2 = currentNode;
                x20 = currentNode;
                x21 = settings;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorGenerator.<>c__DisplayClass28_0));
                x3 = position;
                goto L_201A590;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<SectorBlueprint>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<SectorBlueprint>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<SectorBlueprint, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorGenerator.<>c__DisplayClass28_0.<GetSnapNode>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorGenerator.<>c__DisplayClass28_0));
            *(0x3B0B4BA) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorGenerator.<>c__DisplayClass28_0));
            L_201A590:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_201A648;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), this);
            MEM64(x0 + 0x18) = settings;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), settings);
            MEM64(x0 + 0x20) = currentNode;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), currentNode);
            il2cpp_helper_0xB0EBB0(typeof(System.Func<SectorBlueprint, bool>));
            if (x0 == 0) goto L_201A648;
            System.Func<object, bool>.ctor(x0, x0, methodof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorGenerator.<>c__DisplayClass28_0.<GetSnapNode>b__0()));
            System.Linq.Enumerable.Where<object>(this.sectorBlueprints, x0);
            return Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(x0, this.<Random>k__BackingField); // tail call
            L_201A648:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x201B58C Offset: 0x201B58C
        private bool CanSnapToNode(WorldGeneratorSettings settings, SectorBlueprint currentNode, SectorBlueprint snappedNode)
        {
            if ((*(0x3B0B4BB) & 1) != 0) {
                x0 = this;
                x1 = settings;
                x19 = this;
                x2 = currentNode;
                x20 = snappedNode;
                x21 = settings;
                x22 = currentNode;
                x3 = snappedNode;
                goto L_201B5D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorConnection>.get_Count()));
            *(0x3B0B4BB) = 1;
            L_201B5D0:
            if (snappedNode == currentNode) goto L_201B704;
            if (snappedNode == 0) goto L_201B728;
            if (MEM64(snappedNode + 0x28) == 0) goto L_201B728;
            if (settings == 0) goto L_201B728;
            if (MEM32(MEM64(snappedNode + 0x28) + 0x18) >= MEM32(settings + 0x44)) goto L_201B704;
            t1 = Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorGenerator.AreConnected(snappedNode, currentNode);
            if ((t1 & 1) != 0) goto L_201B704;
            if (currentNode == 0) {
                x0 = t1;
                goto L_201B728;
            }
            if (*(0x3B06710) != 0) {
                f10 = MEM32(currentNode + 0x14);
                f11 = MEM64(currentNode + 0x18);
                f8 = MEM32(snappedNode + 0x14);
                f9 = MEM64(snappedNode + 0x18);
                goto L_201B63C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06710) = 1;
            f10 = MEM32(currentNode + 0x14);
            f11 = MEM64(currentNode + 0x18);
            f8 = MEM32(snappedNode + 0x14);
            f9 = MEM64(snappedNode + 0x18);
            L_201B63C:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f10 = (f8 - f10);
                f8 = (f9 - f11);
                goto L_201B65C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f10 = (f8 - f10);
            f8 = (f9 - f11);
            L_201B65C:
            if (sqrt(((f8 * f8) + ((f10 * f10) + (f8 * f8)))) >= 0) goto L_201B704;
            t2 = Pixelfactor.IP.Engine.WorldGeneration.Models.SectorBlueprint.ConnectionExistsAtDirection(currentNode, snappedNode, x2);
            if ((t2 & 1) != 0) goto L_201B704;
            t3 = Pixelfactor.IP.Engine.WorldGeneration.Models.SectorBlueprint.ConnectionExistsAtDirection(snappedNode, currentNode, x2);
            if ((t3 & 1) != 0) goto L_201B704;
            t4 = Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorGenerator.ConnectionIntersects(this, x1, x2, x3, x4);
            if ((t4 & 1) == 0) goto L_201B720;
            L_201B704:
            x0 = 0;
            L_201B708:
            return x0;
            L_201B720:
            x0 = 1;
            goto L_201B708;
            L_201B728:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x201AF0C Offset: 0x201AF0C
        private void NameSector(SectorBlueprint sector)
        {
            if ((*(0x3B0B4BC) & 1) != 0) {
                x1 = sector;
                x19 = sector;
                x20 = this;
                goto L_201AF3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<string>.Dequeue()));
            *(0x3B0B4BC) = 1;
            L_201AF3C:
            if (this.<UseRandomSectorNames>k__BackingField == 0) goto L_201AF58;
            t1 = Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorGenerator.GetRandomSectorName(this.<Random>k__BackingField, this.existingSectorNames);
            if (sector != 0) {
                x0 = t1;
                goto L_201AF74;
            }
            x0 = t1;
            goto L_201AF8C;
            L_201AF58:
            if (this.availableSectorNames == 0) {
                x0 = this.availableSectorNames;
                goto L_201AF8C;
            }
            t2 = System.Collections.Generic.Queue<object>.Dequeue(this.availableSectorNames);
            if (sector == 0) {
                x0 = t2;
                goto L_201AF8C;
            }
            x0 = t2;
            L_201AF74:
            MEM64(sector + 0x40) = x0;
            IL2CPP_WRITE_BARRIER((sector + 0x40), x0); // tail call
            return;
            L_201AF8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x201AE68 Offset: 0x201AE68
        public static SectorBlueprint CreateNewSector(Vector3 position, WorldGeneratorSettings settings, Random random)
        {
            if ((*(0x3B0B4BD) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x1 = settings;
                x19 = settings;
                x2 = random;
                x20 = position;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.WorldGeneration.Models.SectorBlueprint));
                goto L_201AEB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldGeneration.Models.SectorBlueprint));
            *(0x3B0B4BD) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.WorldGeneration.Models.SectorBlueprint));
            L_201AEB8:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_201AF08;
            Pixelfactor.IP.Engine.WorldGeneration.Models.SectorBlueprint.ctor(x0);
            MEM64(x0 + 0x14) = f10;
            MEM64(x0 + 0x1C) = f9;
            MEM32(x0 + 0x1C) = f8;
            if (position == 0) goto L_201AF08;
            t1 = Pixelfactor.Unity.Utils.RandExtensions.NextFloat(settings, 0, x2);
            MEM32(x0 + 0x20) = t1;
            return x0;
            L_201AF08:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2007E2C Offset: 0x2007E2C
        public static string GetRandomSectorName(Random random, IEnumerable<string> existingNames)
        {
            if ((*(0x3B0B4BE) & 1) != 0) {
                x1 = existingNames;
                x19 = random;
                x20 = existingNames;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_2007E7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT("Unknown " /* string literal */);
            *(0x3B0B4BE) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_2007E7C:
            local_18 = 0;
            local_c = 0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_2007E94;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_2007E94:
            if (*(0x3B07B16) != 0) {
                x23 = 0x3b07000;
                goto L_2007EB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x23 = 0x3b07000;
            L_2007EB4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2007EC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2007EC8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2007FF0;
            if (MEM8(x23 + 0xB16) != 0) {
                x22 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x130);
                goto L_2007EF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x23 + 0xB16) = 1;
            x0 = MEM64(x21);
            x22 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x130);
            L_2007EF4:
            if (MEM32(x0 + 0xE0) != 0) goto L_2007F04;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x21);
            L_2007F04:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2007FF0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x130) == 0) goto L_2007FF0;
            if (MEM8(x23 + 0xB16) != 0) {
                f8 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x130) + 0x18);
                goto L_2007F38;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x23 + 0xB16) = 1;
            f8 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x130) + 0x18);
            x0 = MEM64(x21);
            L_2007F38:
            if (MEM32(x0 + 0xE0) != 0) goto L_2007F48;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x21);
            L_2007F48:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2007FF0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x130) == 0) goto L_2007FF0;
            if (x22 == 0) goto L_2007FF0;
            t1 = Pixelfactor.IP.Engine.SectorNaming.SectorNamer.TryGenerateName(x22, existingNames, 0x14, random, (sp + 0x18), 0, x6);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_2007F90;
            }
            x0 = 0;
            goto L_2007FD8;
            L_2007F90:
            if (random == 0) goto L_2007FF0;
            t2 = INDIRECT_CALL(MEM64(MEM64(random) + 0x198))(random, 0x65, 0x369, MEM64(MEM64(random) + 0x1A0), x4, x5, x6, x7);
            local_c = t2;
            t3 = System.Int32.ToString((sp + 12));
            t4 = System.String.Concat("Unknown " /* string literal */, t3);
            x0 = t4;
            L_2007FD8:
            return x0;
            L_2007FF0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
