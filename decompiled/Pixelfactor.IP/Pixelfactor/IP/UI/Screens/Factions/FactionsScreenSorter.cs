// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Factions
// TypeDefIndex: 770
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Factions
{
    public class FactionsScreenSorter : ListSorter, IComparer<Faction>
    {
        // ---- Fields ----
        public FactionsSortMode SortMode; // 0x24

        // ---- Methods ----

        // RVA: 0x1E8959C Offset: 0x1E8959C
        public override int GetSortMode()
        {
            return this.SortMode;
        }

        // RVA: 0x1E895A4 Offset: 0x1E895A4
        public override void SetSortMode(int sortType)
        {
            this.SortMode = sortType;
            return;
        }

        // RVA: 0x1E895AC Offset: 0x1E895AC
        public override List<string> GetSortOptionNames()
        {
            if ((*(0x3B0A59A) & 1) != 0) {
                x19 = &slot(typevar(Pixelfactor.IP.UI.Screens.Factions.FactionsSortMode));
                x20 = &slot(typeof(System.Type));
                goto L_1E89608;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Enum));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<string>()));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.UI.Screens.Factions.FactionsSortMode));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Type));
            *(0x3B0A59A) = 1;
            x19 = &slot(typevar(Pixelfactor.IP.UI.Screens.Factions.FactionsSortMode));
            x20 = &slot(typeof(System.Type));
            L_1E89608:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = MEM64(x19);
                x21 = &slot(typeof(System.Enum));
                goto L_1E89624;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = MEM64(x19);
            x21 = &slot(typeof(System.Enum));
            L_1E89624:
            t1 = System.Type.GetTypeFromHandle(x19);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = t1;
                x20 = &slot(methodof(System.Linq.Enumerable.ToList<string>()));
                goto L_1E89650;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = t1;
            x20 = &slot(methodof(System.Linq.Enumerable.ToList<string>()));
            L_1E89650:
            System.Enum.GetNames(x19);
            return System.Linq.Enumerable.ToList<object>(x0); // tail call
        }

        // RVA: 0x1E8966C Offset: 0x1E8966C
        public int Compare(Faction x, Faction y)
        {
            if ((*(0x3B0A59B) & 1) != 0) {
                x0 = this;
                x1 = x;
                x19 = this;
                x2 = y;
                x20 = y;
                x21 = x;
                goto L_1E896A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A59B) = 1;
            L_1E896A8:
            local_18 = 0;
            local_8 = 0;
            if (this.SortMode == 0) goto L_1E89760;
            if (this.SortMode == 3) goto L_1E896EC;
            if (this.SortMode != 1) goto L_1E8979C;
            if (y == 0) goto L_1E897F0;
            local_1c = MEM32(y + 0x160);
            if (x == 0) goto L_1E897F0;
            t1 = System.Int32.CompareTo((sp + 0x1c), MEM32(x + 0x160));
            x0 = t1;
            goto L_1E897D4;
            L_1E896EC:
            if (x == 0) goto L_1E897F0;
            if (MEM64(x + 0x198) == 0) {
                x0 = MEM64(x + 0x198);
                goto L_1E897F0;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(x + 0x198));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = t2;
                goto L_1E89720;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = t2;
            L_1E89720:
            t3 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t3 & 1) == 0) goto L_1E897A0;
            t4 = Pixelfactor.IP.UI.Screens.Factions.FactionsScreenSorter.GetFactionOpinionSortValue(t3, x, x22);
            local_18 = t4;
            Pixelfactor.IP.UI.Screens.Factions.FactionsScreenSorter.GetFactionOpinionSortValue(x0, y, x22);
            t5 = System.Single.CompareTo((sp + 0x18), 0);
            x0 = t5;
            goto L_1E897D4;
            L_1E89760:
            if (x == 0) goto L_1E897F0;
            t6 = Pixelfactor.IP.Engine.Factions.Faction.GetCachedNetWorth(x);
            if (y == 0) {
                x0 = t6;
                goto L_1E897F0;
            }
            t7 = Pixelfactor.IP.Engine.Factions.Faction.GetCachedNetWorth(y);
            local_8 = t7;
            t8 = System.Int64.CompareTo((sp + 8), t6);
            x0 = t8;
            goto L_1E897D4;
            L_1E8979C:
            if (x21 == 0) goto L_1E897F0;
            L_1E897A0:
            t9 = Pixelfactor.IP.Engine.Factions.Faction.GetLongNameElseShort(x21);
            if (y == 0) {
                x0 = t9;
                goto L_1E897F0;
            }
            t10 = Pixelfactor.IP.Engine.Factions.Faction.GetLongNameElseShort(y);
            if (t9 == 0) {
                x0 = t10;
                goto L_1E897F0;
            }
            t11 = System.String.CompareTo(t9, t10);
            x0 = t11;
            L_1E897D4:
            return (MEM32(this + 0x20) * x0);
            L_1E897F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E897F4 Offset: 0x1E897F4
        private float GetFactionOpinionSortValue(Faction faction, Faction targetFaction)
        {
            if (faction == 0) {
                x0 = this;
                x1 = faction;
                x2 = targetFaction;
                goto L_1E8985C;
            }
            t1 = Pixelfactor.IP.Engine.Factions.Faction.GetNeutralityWithInternal(faction, targetFaction);
            t2 = Pixelfactor.IP.Engine.Factions.Faction.GetOpinion(faction, targetFaction);
            return x0;
            L_1E8985C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E89860 Offset: 0x1E89860
        public void .ctor()
        {
            Pixelfactor.IP.UI.Controls.ListSorter.ctor(this); // tail call
            return;
        }
    }
}
