// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Core
// TypeDefIndex: 2172
// ============================================================================
namespace Pixelfactor.IP.Engine.Core
{
    public class NeutralitySyncer
    {
        // ---- Fields ----
        private int currentFactionRelationIndex; // 0x10

        // ---- Methods ----

        // RVA: 0x21303AC Offset: 0x21303AC
        public void SyncFor(Faction faction)
        {
            if ((*(0x3B0BE1A) & 1) != 0) {
                x0 = this;
                x1 = faction;
                x19 = faction;
                x20 = this;
                goto L_2130400;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionAttitude>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionAttitude>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BE1A) = 1;
            L_2130400:
            if (faction == 0) goto L_21304C4;
            if (MEM64(faction + 0x170) == 0) {
                x0 = MEM64(faction + 0x170);
                goto L_21304C4;
            }
            if (MEM32(MEM64(faction + 0x170) + 0x18) == 0) goto L_21304C8;
            if (MEM32(MEM64(faction + 0x170) + 0x18) < 1) goto L_21304C8;
            this.currentFactionRelationIndex = (this.currentFactionRelationIndex + 1);
            x0 = MEM64(faction + 0x170);
            x1 = (this.currentFactionRelationIndex + 1);
            x23 = (MEM32(MEM64(faction + 0x170) + 0x18) < 15 ? MEM32(MEM64(faction + 0x170) + 0x18) : 15);
            x24 = 0;
            x25 = &slot(methodof(System.Collections.Generic.List<FactionAttitude>.get_Item()));
            x26 = &slot(typeof(UnityEngine.Object));
            L_2130448:
            if (x1 < MEM32(x0 + 0x18)) goto L_213045C;
            this.currentFactionRelationIndex = 0;
            x1 = 0;
            L_213045C:
            t1 = System.Collections.Generic.List<object>.get_Item(x0, x1);
            if (t1 == 0) goto L_21304A4;
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x21 = t1;
                x22 = MEM64(t1 + 0x28);
                goto L_2130480;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x21 = t1;
            x22 = MEM64(t1 + 0x28);
            L_2130480:
            t2 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t2 & 1) == 0) goto L_21304A4;
            Pixelfactor.IP.Engine.Factions.Faction.SyncNeutrality(faction, MEM64(x21 + 0x28));
            L_21304A4:
            if ((x24 + 1) >= x23) goto L_21304C8;
            this.currentFactionRelationIndex = (this.currentFactionRelationIndex + 1);
            if (MEM64(faction + 0x170) != 0) {
                x0 = MEM64(faction + 0x170);
                x1 = (this.currentFactionRelationIndex + 1);
                x24 = (x24 + 1);
                goto L_2130448;
            }
            x0 = MEM64(faction + 0x170);
            x1 = (this.currentFactionRelationIndex + 1);
            L_21304C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21304C8:
            return;
        }

        // RVA: 0x21304E0 Offset: 0x21304E0
        public void .ctor()
        {
            this.currentFactionRelationIndex = -1;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
