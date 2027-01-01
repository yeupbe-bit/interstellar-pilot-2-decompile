// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.EngineActions
// TypeDefIndex: 2076
// ============================================================================
namespace Pixelfactor.IP.Engine.EngineActions
{
    public class Action_Player_DiscoverStaticUnitsInSectors : EngineAction
    {
        // ---- Fields ----
        public bool AllScenes; // 0x18
        public List<Sector> Sectors; // 0x20

        // ---- Methods ----

        // RVA: 0x211313C Offset: 0x211313C
        public override ActionType get_Type()
        {
            return 0x27d8;
        }

        // RVA: 0x2113144 Offset: 0x2113144
        public override void Execute()
        {
            if ((*(0x3B0BD00) & 1) != 0) {
                x19 = this;
                goto L_2113190;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BD00) = 1;
            L_2113190:
            Pixelfactor.IP.Engine.EngineActions.EngineAction.Execute(this);
            t1 = Pixelfactor.IP.Engine.EngineActions.EngineAction.get_engine(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_21132AC;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(t1 + 0x4B0);
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_21131CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(t1 + 0x4B0);
            x23 = &slot(typeof(UnityEngine.Object));
            L_21131CC:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_21132B0;
            if (this.AllScenes == 0) goto L_2113220;
            if (x20 == 0) {
                x0 = t2;
                goto L_21132AC;
            }
            t3 = Pixelfactor.IP.Engine.GamePlayer.get_Faction(x20);
            if (t3 == 0) {
                x0 = t3;
                goto L_21132AC;
            }
            if (MEM64(t3 + 0xA0) == 0) {
                x0 = MEM64(t3 + 0xA0);
                goto L_21132AC;
            }
            Pixelfactor.IP.Engine.Factions.FactionIntel.DiscoverAllUnits(MEM64(t3 + 0xA0), 1); // tail call
            return;
            L_2113220:
            if (this.Sectors == 0) {
                x0 = this.Sectors;
                goto L_21132AC;
            }
            x0 = this.Sectors;
            x21 = 0;
            x24 = &slot(methodof(System.Collections.Generic.List<Sector>.get_Item()));
            L_2113234:
            if (x21 >= MEM32(x0 + 0x18)) goto L_21132B0;
            t4 = System.Collections.Generic.List<object>.get_Item(x0, x21);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = t4;
                goto L_2113264;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = t4;
            L_2113264:
            t5 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t5 & 1) == 0) goto L_21132A0;
            if (x20 == 0) {
                x0 = t5;
                goto L_21132AC;
            }
            t6 = Pixelfactor.IP.Engine.GamePlayer.get_Faction(x20);
            if (t6 == 0) {
                x0 = t6;
                goto L_21132AC;
            }
            if (MEM64(t6 + 0xA0) == 0) {
                x0 = MEM64(t6 + 0xA0);
                goto L_21132AC;
            }
            Pixelfactor.IP.Engine.Factions.FactionIntel.DiscoverUnitsInSector(MEM64(t6 + 0xA0), x22);
            L_21132A0:
            if (this.Sectors != 0) {
                x0 = this.Sectors;
                x21 = (x21 + 1);
                goto L_2113234;
            }
            x0 = this.Sectors;
            L_21132AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21132B0:
            return;
        }

        // RVA: 0x21132C4 Offset: 0x21132C4
        public void .ctor()
        {
            if ((*(0x3B0BD01) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<Sector>));
                goto L_2113304;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Sector>));
            *(0x3B0BD01) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<Sector>));
            L_2113304:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2113348;
            System.Collections.Generic.List<object>.ctor(x0);
            this.Sectors = x0;
            IL2CPP_WRITE_BARRIER((this + 0x20), x0);
            Pixelfactor.IP.Engine.EngineActions.EngineAction.ctor(this); // tail call
            return;
            L_2113348:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
