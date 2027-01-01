// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.Tooling
// TypeDefIndex: 1522
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.Tooling
{
    public class SeederFactionContextExcludeFactions : SeederFactionContextBase
    {
        // ---- Fields ----
        public List<Faction> Factions; // 0x18

        // ---- Methods ----

        // RVA: 0x2007708 Offset: 0x2007708
        public override bool IncludeFaction(Faction faction)
        {
            if ((*(0x3B0B42F) & 1) != 0) {
                x1 = faction;
                x19 = faction;
                x20 = this;
                goto L_2007738;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.Contains()));
            *(0x3B0B42F) = 1;
            L_2007738:
            if (this.Factions == 0) {
                x0 = this.Factions;
                goto L_2007768;
            }
            t1 = System.Collections.Generic.List<object>.Contains(this.Factions, faction);
            return ((-t1) & 1);
            L_2007768:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x200776C Offset: 0x200776C
        public void .ctor()
        {
            if ((*(0x3B0B430) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<Faction>));
                goto L_20077AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Faction>));
            *(0x3B0B430) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<Faction>));
            L_20077AC:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_20077F0;
            System.Collections.Generic.List<object>.ctor(x0);
            this.Factions = x0;
            IL2CPP_WRITE_BARRIER((this + 0x18), x0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_20077F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
