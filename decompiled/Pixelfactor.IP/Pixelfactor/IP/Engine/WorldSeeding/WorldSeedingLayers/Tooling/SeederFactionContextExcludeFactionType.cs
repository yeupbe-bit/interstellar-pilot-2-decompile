// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.Tooling
// TypeDefIndex: 1523
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.Tooling
{
    public class SeederFactionContextExcludeFactionType : SeederFactionContextBase
    {
        // ---- Fields ----
        public List<FactionType> ExcludeSpecificFactionTypes; // 0x18

        // ---- Methods ----

        // RVA: 0x20077F4 Offset: 0x20077F4
        public override bool IncludeFaction(Faction faction)
        {
            if ((*(0x3B0B431) & 1) != 0) {
                x1 = faction;
                x19 = faction;
                x20 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_200783C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionType>.Contains()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B431) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_200783C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_200784C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_200784C:
            t1 = UnityEngine.Object.op_Inequality(faction, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_2007888;
            }
            if (faction == 0) {
                x0 = t1;
                goto L_20078A0;
            }
            if (this.ExcludeSpecificFactionTypes == 0) {
                x0 = this.ExcludeSpecificFactionTypes;
                goto L_20078A0;
            }
            t2 = System.Collections.Generic.List<Int32Enum>.Contains(this.ExcludeSpecificFactionTypes, MEM32(faction + 0x1B4));
            x0 = t2;
            x8 = (t2 ^ 1);
            goto L_200788C;
            L_2007888:
            x8 = 0;
            L_200788C:
            return (x8 & 1);
            L_20078A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20078A4 Offset: 0x20078A4
        public void .ctor()
        {
            if ((*(0x3B0B432) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<FactionType>));
                goto L_20078E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionType>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<FactionType>));
            *(0x3B0B432) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<FactionType>));
            L_20078E4:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2007928;
            System.Collections.Generic.List<Int32Enum>.ctor(x0);
            this.ExcludeSpecificFactionTypes = x0;
            IL2CPP_WRITE_BARRIER((this + 0x18), x0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_2007928:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
