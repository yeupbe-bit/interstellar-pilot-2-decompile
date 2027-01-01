// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Factions
// TypeDefIndex: 1989
// ============================================================================
namespace Pixelfactor.IP.Engine.Factions
{
    public static class FactionOpinionSetter
    {
        // ---- Methods ----

        // RVA: 0x20FD6C8 Offset: 0x20FD6C8
        public static float GetOpinionBasedOnDifferences(Faction f1, Faction f2)
        {
            if (f1 == 0) {
                x0 = f1;
                x1 = f2;
                goto L_20FD764;
            }
            t1 = Pixelfactor.IP.Engine.Factions.FactionOpinionSetter.GetBaseOpinionTo(f1, f2);
            if (f2 == 0) goto L_20FD764;
            t2 = Pixelfactor.IP.Engine.Factions.FactionOpinionSetter.GetOpinionMultiplier(f1, f2, x2);
            return x0;
            L_20FD764:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20FD768 Offset: 0x20FD768
        private static float GetBaseOpinionTo(Faction f1, Faction f2)
        {
            t1 = UnityEngine.Random.get_value();
            if (f1 == 0) goto L_20FD86C;
            if (f2 == 0) goto L_20FD86C;
            if (MEM32(f2 + 0x1B4) == 0x800) {
                f8 = (((t1 >= 0 ? ((min(t1, ?) * *(0x2B421D8)) + *(0x2B433B0)) : *(0x2B433B0)) - (MEM32(f1 + 0x14C) * *(0x2B421D8))) + (((MEM32(f1 + 0x158) + MEM32(f1 + 0x158)) + ?) * *(0x2B421D8)));
                x19 = f1;
                goto L_20FD818;
            }
            if (MEM32(f2 + 0x1B4) != 8) {
                f8 = (((t1 >= 0 ? ((min(t1, ?) * *(0x2B421D8)) + *(0x2B433B0)) : *(0x2B433B0)) - (MEM32(f1 + 0x14C) * *(0x2B421D8))) + (((MEM32(f1 + 0x158) + MEM32(f1 + 0x158)) + ?) * *(0x2B421D8)));
                goto L_20FD854;
            }
            t2 = UnityEngine.Random.get_value();
            f0 = (t2 >= 0 ? ((min(t2, ?) * *(0x2B421D8)) + *(0x2B433BC)) : *(0x2B433BC));
            f8 = (((t1 >= 0 ? ((min(t1, ?) * *(0x2B421D8)) + *(0x2B433B0)) : *(0x2B433B0)) - (MEM32(f1 + 0x14C) * *(0x2B421D8))) + (((MEM32(f1 + 0x158) + MEM32(f1 + 0x158)) + ?) * *(0x2B421D8)));
            goto L_20FD850;
            L_20FD818:
            t3 = UnityEngine.Random.get_value();
            t4 = Pixelfactor.IP.Engine.Factions.Faction.get_IsCivilianFromFactionType(f1);
            if ((t4 & 1) == 0) {
                f8 = (f8 + (t3 * ?));
                x0 = t4;
                goto L_20FD854;
            }
            t5 = Pixelfactor.Maths.RandomFloatWithPower(0, x1, x2);
            f0 = t5;
            f8 = (f8 + (t3 * ?));
            L_20FD850:
            f8 = (f8 - f0);
            L_20FD854:
            return x0;
            L_20FD86C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20FD870 Offset: 0x20FD870
        private static float GetOpinionMultiplier(Faction f1, Faction f2, float opinion)
        {
            if ((*(0x3B0BC50) & 1) != 0) {
                f8 = f0;
                x0 = f1;
                x1 = f2;
                x19 = f2;
                x2 = opinion;
                x20 = f1;
                goto L_20FD8AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BC50) = 1;
            f8 = f0;
            L_20FD8AC:
            if (f1 == 0) goto L_20FD99C;
            if (MEM32(f1 + 0x1B4) != 8) {
                x8 = MEM32(f1 + 0x1B4);
                goto L_20FD8D8;
            }
            L_20FD8C4:
            return x0;
            L_20FD8D8:
            if (f2 == 0) goto L_20FD99C;
            if (MEM32(f2 + 0x1B4) == 8) goto L_20FD8C4;
            if (MEM32(f2 + 0x1B4) == 0x400) goto L_20FD8C4;
            if (MEM32(f2 + 0x1B4) == 2) goto L_20FD8C4;
            if (x8 != 0x20) goto L_20FD994;
            if (MEM32(f2 + 0x1B4) != 0x20) goto L_20FD910;
            goto L_20FD8C4;
            L_20FD910:
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(f2 + 0x70);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_20FD92C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(f2 + 0x70);
            x22 = &slot(typeof(UnityEngine.Object));
            L_20FD92C:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_20FD994;
            }
            if (MEM64(f2 + 0x70) == 0) {
                x0 = t1;
                goto L_20FD99C;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(MEM64(f2 + 0x70) + 0x110);
                goto L_20FD95C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(MEM64(f2 + 0x70) + 0x110);
            L_20FD95C:
            t2 = UnityEngine.Object.op_Equality(x21, f1);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20FD994;
            }
            t3 = Pixelfactor.IP.Engine.Factions.Faction.get_IsCivilianFromFactionType(f2);
            if (f8 >= 0) {
                x0 = t3;
                goto L_20FD994;
            }
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20FD994;
            }
            x0 = t3;
            goto L_20FD8C4;
            L_20FD994:
            goto L_20FD8C4;
            L_20FD99C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
