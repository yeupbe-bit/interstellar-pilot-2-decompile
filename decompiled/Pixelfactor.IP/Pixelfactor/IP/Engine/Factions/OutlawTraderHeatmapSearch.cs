// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Factions
// TypeDefIndex: 2022
// ============================================================================
namespace Pixelfactor.IP.Engine.Factions
{
    public class OutlawTraderHeatmapSearch
    {
        // ---- Fields ----
        private Sector <HomeSector>k__BackingField; // 0x10
        private Fleet <Fleet>k__BackingField; // 0x18
        private int <CurrentSearchIndex>k__BackingField; // 0x20
        private Nullable<TraderHeatmapTarget> bestTarget; // 0x28
        private float bestScore; // 0x50

        // ---- Methods ----

        // RVA: 0x2108A00 Offset: 0x2108A00
        public Sector get_HomeSector()
        {
            return this.<HomeSector>k__BackingField;
        }

        // RVA: 0x2108A08 Offset: 0x2108A08
        public void set_HomeSector(Sector value)
        {
            this.<HomeSector>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x10), value); // tail call
            return;
        }

        // RVA: 0x2108A10 Offset: 0x2108A10
        public Fleet get_Fleet()
        {
            return this.<Fleet>k__BackingField;
        }

        // RVA: 0x2108A18 Offset: 0x2108A18
        public void set_Fleet(Fleet value)
        {
            this.<Fleet>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
            return;
        }

        // RVA: 0x2108A20 Offset: 0x2108A20
        public int get_CurrentSearchIndex()
        {
            return this.<CurrentSearchIndex>k__BackingField;
        }

        // RVA: 0x2108A28 Offset: 0x2108A28
        public void set_CurrentSearchIndex(int value)
        {
            this.<CurrentSearchIndex>k__BackingField = value;
            return;
        }

        // RVA: 0x2108A30 Offset: 0x2108A30
        public Nullable<TraderHeatmapTarget> get_BestTarget()
        {
            MEM64(x8 + 0x20) = MEM64(this + 0x48);
            MEM64(x8) = this.bestTarget;
            MEM64(x8 + 0x8) = MEM64(this + 0x38);
            return this;
        }

        // RVA: 0x2108A48 Offset: 0x2108A48
        public static OutlawTraderHeatmapSearch Init(Fleet fleet)
        {
            if ((*(0x3B0BCA9) & 1) != 0) {
                x19 = fleet;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.Factions.OutlawTraderHeatmapSearch));
                goto L_2108A7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.OutlawTraderHeatmapSearch));
            *(0x3B0BCA9) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.Factions.OutlawTraderHeatmapSearch));
            L_2108A7C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2108AE0;
            MEM32(x0 + 0x20) = -1;
            System.Object.ctor(x0);
            MEM64(x0 + 0x18) = fleet;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), fleet);
            if (fleet == 0) goto L_2108AE0;
            t1 = Pixelfactor.IP.Engine.Fleet.GetHomeSectorOrCurrent(fleet);
            MEM64(x0 + 0x10) = t1;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t1);
            MEM32(x0 + 0x20) = -1;
            return x0;
            L_2108AE0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2108AF4 Offset: 0x2108AF4
        public void ProcessSearch()
        {
            if ((*(0x3B0BCAA) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2108B7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TraderHeatmapTarget>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TraderHeatmapTarget>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.GetValueOrDefault()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<TraderHeatmapTarget>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<TraderHeatmapTarget>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BCAA) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2108B7C:
            local_38 = 0;
            local_30 = 0;
            this.<CurrentSearchIndex>k__BackingField = (this.<CurrentSearchIndex>k__BackingField + 1);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x22 = (this.<CurrentSearchIndex>k__BackingField + 1);
                goto L_2108BA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x22 = (this.<CurrentSearchIndex>k__BackingField + 1);
            L_2108BA0:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_2108BC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_2108BC0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_2108BD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_2108BD4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2108E04;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x48) == 0) goto L_2108E04;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x48) + 0x10) == 0) goto L_2108E04;
            if (x22 >= MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x48) + 0x10) + 0x18)) goto L_2108DEC;
            if (MEM32(x0 + 0xE0) != 0) goto L_2108C08;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_2108C08:
            if (MEM8(x21 + 0x7FB) != 0) goto L_2108C24;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_2108C24:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_2108C38;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_2108C38:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2108E04;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x48) == 0) goto L_2108E04;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x48) + 0x10) == 0) {
                x0 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x48) + 0x10);
                goto L_2108E04;
            }
            System.Collections.Generic.List<TraderHeatmapTarget>.get_Item(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x48) + 0x10), this.<CurrentSearchIndex>k__BackingField);
            local_30 = local_8;
            local_38 = local_10;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = local_0;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_2108C9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = local_0;
            x22 = &slot(typeof(UnityEngine.Object));
            L_2108C9C:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_2108DEC;
            if (this.<Fleet>k__BackingField == 0) {
                x0 = t1;
                goto L_2108E04;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x22 = MEM64(this.<Fleet>k__BackingField + 0x148);
                goto L_2108CCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x22 = MEM64(this.<Fleet>k__BackingField + 0x148);
            L_2108CCC:
            t2 = UnityEngine.Object.op_Inequality(x21, x22);
            if ((t2 & 1) == 0) goto L_2108DEC;
            if (this.<Fleet>k__BackingField == 0) {
                x0 = t2;
                goto L_2108E04;
            }
            if (MEM64(this.<Fleet>k__BackingField + 0x148) == 0) {
                x0 = MEM64(this.<Fleet>k__BackingField + 0x148);
                goto L_2108E04;
            }
            t3 = Pixelfactor.IP.Engine.Factions.Faction.GetEffectiveOpinionOrNull(MEM64(this.<Fleet>k__BackingField + 0x148), x21);
            if ((t3 >> 32) >= 0) goto L_2108DEC;
            if (this.<Fleet>k__BackingField == 0) {
                x0 = t3;
                goto L_2108E04;
            }
            if (MEM64(this.<Fleet>k__BackingField + 0x148) == 0) {
                x0 = t3;
                goto L_2108E04;
            }
            if (MEM64(MEM64(this.<Fleet>k__BackingField + 0x148) + 0xA0) == 0) {
                x0 = MEM64(MEM64(this.<Fleet>k__BackingField + 0x148) + 0xA0);
                goto L_2108E04;
            }
            t4 = Pixelfactor.IP.Engine.Factions.FactionIntel.GetUniversePath(MEM64(MEM64(this.<Fleet>k__BackingField + 0x148) + 0xA0), this.<HomeSector>k__BackingField, x20);
            if (t4 == 0) goto L_2108DEC;
            if (((MEM32(t4 + 0x10) >> 31) & 1) != 0) goto L_2108DEC;
            if (this.<Fleet>k__BackingField == 0) {
                x0 = t4;
                goto L_2108E04;
            }
            if (MEM64(this.<Fleet>k__BackingField + 0xC8) == 0) {
                x0 = t4;
                goto L_2108E04;
            }
            if (MEM32(t4 + 0x10) > MEM32(MEM64(this.<Fleet>k__BackingField + 0xC8) + 0x34)) goto L_2108DEC;
            if (this.bestTarget == 0) {
                f0 = (f8 + ((float)(MEM32(t4 + 0x10)) * *(0x2B433BC)));
                x22 = (this + 0x28);
                goto L_2108D90;
            }
            if ((f8 + ((float)(MEM32(t4 + 0x10)) * *(0x2B433BC))) <= this.bestScore) goto L_2108DEC;
            f0 = (f8 + ((float)(MEM32(t4 + 0x10)) * *(0x2B433BC)));
            x22 = (this + 0x28);
            L_2108D90:
            this.bestScore = f0;
            local_20 = 0;
            local_54 = f8;
            local_0 = f0;
            local_8 = f0;
            local_40 = x20;
            local_48 = local_8;
            local_50 = local_10;
            local_58 = x21;
            System.Nullable<TraderHeatmapTarget>.ctor(sp, (sp + 0x40));
            MEM64(x22 + 0x20) = 0;
            MEM64(x22) = f0;
            MEM64(x22 + 0x8) = f0;
            IL2CPP_WRITE_BARRIER((this + 0x30), 0);
            L_2108DEC:
            return;
            L_2108E04:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2108E08 Offset: 0x2108E08
        public bool get_IsSearching()
        {
            if ((*(0x3B0BCAB) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2108E48;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TraderHeatmapTarget>.get_Count()));
            *(0x3B0BCAB) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2108E48:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = this.<CurrentSearchIndex>k__BackingField;
                goto L_2108E5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = this.<CurrentSearchIndex>k__BackingField;
            L_2108E5C:
            if (*(0x3B067FB) != 0) goto L_2108E7C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2108E7C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_2108E90;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_2108E90:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2108EC4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x48) == 0) goto L_2108EC4;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x48) + 0x10) == 0) goto L_2108EC4;
            return (x19 < MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x48) + 0x10) + 0x18) ? 1 : 0);
            L_2108EC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2108AE4 Offset: 0x2108AE4
        public void .ctor()
        {
            this.<CurrentSearchIndex>k__BackingField = -1;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
