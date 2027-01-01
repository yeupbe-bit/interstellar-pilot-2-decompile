// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1114
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public static class GamePlayerExtensions
    {
        // ---- Methods ----

        // RVA: 0x1F1E22C Offset: 0x1F1E22C
        public static bool NotTheSameFactionAs(GamePlayer player, Unit unit)
        {
            if ((*(0x3B0AB82) & 1) != 0) {
                x1 = unit;
                x19 = unit;
                x20 = player;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F1E268;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AB82) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F1E268:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1F1E278;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1F1E278:
            t1 = UnityEngine.Object.op_Equality(unit, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1F1E2A0;
            }
            L_1F1E28C:
            return 1;
            L_1F1E2A0:
            if (player == 0) goto L_1F1E340;
            if (MEM64(player + 0x48) == 0) goto L_1F1E340;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(MEM64(player + 0x48) + 0x88);
                goto L_1F1E2C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(MEM64(player + 0x48) + 0x88);
            L_1F1E2C0:
            t2 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F1E300;
            }
            if (unit == 0) {
                x0 = t2;
                goto L_1F1E340;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(unit + 0xA8);
                goto L_1F1E2EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(unit + 0xA8);
            L_1F1E2EC:
            t3 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t3 & 1) != 0) goto L_1F1E28C;
            x0 = t3;
            L_1F1E300:
            if (MEM64(player + 0x48) == 0) goto L_1F1E340;
            if (unit == 0) goto L_1F1E340;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = MEM64(unit + 0xA8);
                x20 = MEM64(MEM64(player + 0x48) + 0x88);
                goto L_1F1E324;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = MEM64(unit + 0xA8);
            x20 = MEM64(MEM64(player + 0x48) + 0x88);
            L_1F1E324:
            return UnityEngine.Object.op_Inequality(x20, x19); // tail call
            L_1F1E340:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F1E344 Offset: 0x1F1E344
        public static bool NotTheSameFactionAs(GamePlayer player, Faction faction)
        {
            if ((*(0x3B0AB83) & 1) != 0) {
                x0 = player;
                x1 = faction;
                x19 = faction;
                x20 = player;
                goto L_1F1E378;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AB83) = 1;
            L_1F1E378:
            if (player == 0) goto L_1F1E424;
            if (MEM64(player + 0x48) == 0) goto L_1F1E424;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(MEM64(player + 0x48) + 0x88);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F1E3A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(MEM64(player + 0x48) + 0x88);
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F1E3A0:
            t1 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1F1E3EC;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1F1E3C4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1F1E3C4:
            t2 = UnityEngine.Object.op_Equality(faction, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F1E3EC;
            }
            return 1;
            L_1F1E3EC:
            if (MEM64(player + 0x48) == 0) goto L_1F1E424;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(MEM64(player + 0x48) + 0x88);
                goto L_1F1E408;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(MEM64(player + 0x48) + 0x88);
            L_1F1E408:
            return UnityEngine.Object.op_Inequality(x20, faction); // tail call
            L_1F1E424:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
