// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Test
// TypeDefIndex: 426
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Test
{
    public static class ChangeFactionUtils
    {
        // ---- Methods ----

        // RVA: 0x2193434 Offset: 0x2193434
        public static void ChangeFaction(Unit unit, Faction newFaction, bool silent)
        {
            if ((*(0x3B0C20D) & 1) != 0) {
                x0 = unit;
                x1 = newFaction;
                x19 = unit;
                x2 = silent;
                x20 = silent;
                x21 = newFaction;
                goto L_219347C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C20D) = 1;
            L_219347C:
            if (unit == 0) goto L_2193640;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = MEM64(unit + 0xA8);
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_219349C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = MEM64(unit + 0xA8);
            x24 = &slot(typeof(UnityEngine.Object));
            L_219349C:
            t1 = UnityEngine.Object.op_Equality(x22, 0);
            if ((t1 & 1) == 0) goto L_2193504;
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_21934C0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_21934C0:
            t2 = UnityEngine.Object.op_Inequality(newFaction, 0);
            if ((t2 & 1) == 0) goto L_2193504;
            if (newFaction == 0) {
                x0 = t2;
                goto L_2193640;
            }
            Pixelfactor.IP.Engine.Factions.Faction.ClaimUnit(newFaction, unit, 0, (silent & 1), 0); // tail call
            return;
            L_2193504:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = MEM64(unit + 0xA8);
                x23 = MEM64(unit + 0x88);
                goto L_219351C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = MEM64(unit + 0xA8);
            x23 = MEM64(unit + 0x88);
            L_219351C:
            t3 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t3 & 1) == 0) goto L_21935B0;
            if (MEM64(unit + 0x88) == 0) {
                x0 = t3;
                goto L_2193640;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x23 = MEM64(MEM64(unit + 0x88) + 0x140);
                goto L_219354C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x23 = MEM64(MEM64(unit + 0x88) + 0x140);
            L_219354C:
            t4 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t4 & 1) == 0) goto L_21935B0;
            if (x23 == 0) {
                x0 = t4;
                goto L_2193640;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x24 = MEM64(x23 + 0x58);
                goto L_2193578;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x24 = MEM64(x23 + 0x58);
            L_2193578:
            t5 = UnityEngine.Object.op_Inequality(x24, 0);
            if ((t5 & 1) == 0) goto L_21935A0;
            if (MEM64(x23 + 0x58) == 0) {
                x0 = MEM64(x23 + 0x58);
                goto L_2193640;
            }
            Pixelfactor.IP.Engine.NpcPilot.set_Fleet(MEM64(x23 + 0x58), 0);
            L_21935A0:
            Pixelfactor.IP.Engine.Person.set_Faction(x23, newFaction);
            L_21935B0:
            Pixelfactor.IP.Engine.Unit.set_Faction(unit, newFaction);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21935D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21935D8:
            if (*(0x3B067FB) != 0) goto L_21935F8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21935F8:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_219360C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_219360C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2193640;
            }
            Pixelfactor.IP.Engine.EngineASX.NotifyUnitChangedOwner(MEM64(MEM64(x0 + 0xB8) + 0x10), unit, x22, 0, (silent & 1)); // tail call
            return;
            L_2193640:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
