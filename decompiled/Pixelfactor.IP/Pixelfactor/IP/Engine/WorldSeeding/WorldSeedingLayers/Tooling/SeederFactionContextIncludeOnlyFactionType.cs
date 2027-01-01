// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.Tooling
// TypeDefIndex: 1525
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.Tooling
{
    public class SeederFactionContextIncludeOnlyFactionType : SeederFactionContextBase
    {
        // ---- Fields ----
        public List<FactionType> IncludeSpecificFactionTypes; // 0x18

        // ---- Methods ----

        // RVA: 0x2007A0C Offset: 0x2007A0C
        public override bool IncludeFaction(Faction faction)
        {
            if ((*(0x3B0B435) & 1) != 0) {
                x0 = this;
                x1 = faction;
                x19 = faction;
                x20 = this;
                goto L_2007A3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionType>.Contains()));
            *(0x3B0B435) = 1;
            L_2007A3C:
            if (faction == 0) goto L_2007A64;
            if (this.IncludeSpecificFactionTypes == 0) {
                x0 = this.IncludeSpecificFactionTypes;
                goto L_2007A64;
            }
            return System.Collections.Generic.List<Int32Enum>.Contains(this.IncludeSpecificFactionTypes, MEM32(faction + 0x1B4)); // tail call
            L_2007A64:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2007A68 Offset: 0x2007A68
        public void .ctor()
        {
            if ((*(0x3B0B436) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<FactionType>));
                goto L_2007AA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionType>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<FactionType>));
            *(0x3B0B436) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<FactionType>));
            L_2007AA8:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2007AEC;
            System.Collections.Generic.List<Int32Enum>.ctor(x0);
            this.IncludeSpecificFactionTypes = x0;
            IL2CPP_WRITE_BARRIER((this + 0x18), x0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_2007AEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
