// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 309
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public static class UnitInfoHelper
    {
        // ---- Methods ----

        // RVA: 0x2154560 Offset: 0x2154560
        public static Color GetUnitDisplayColor(Unit unit, Faction localFaction)
        {
            if ((*(0x3B0BFA4) & 1) != 0) {
                x0 = unit;
                x1 = localFaction;
                x19 = localFaction;
                x20 = unit;
                goto L_2154594;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0BFA4) = 1;
            L_2154594:
            if (unit == 0) goto L_2154634;
            t1 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if (t1 != 8) goto L_21545C0;
            return Pixelfactor.IP.UI.UnitInfoHelper.GetJumpGateDisplayColor(unit); // tail call
            L_21545C0:
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21545D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21545D8:
            if (*(0x3B067FB) != 0) goto L_21545F8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21545F8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_215460C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_215460C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2154634;
            }
            return Pixelfactor.IP.Engine.EngineASX.GetFactionHostilityColor(MEM64(MEM64(x0 + 0xB8) + 0x10), MEM64(unit + 0xA8), localFaction); // tail call
            L_2154634:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2154638 Offset: 0x2154638
        public static Color GetJumpGateDisplayColor(Unit unit)
        {
            if ((*(0x3B0BFA5) & 1) != 0) {
                x19 = unit;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2154678;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BFA5) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_2154678:
            t1 = Pixelfactor.IP.UI.UnitInfoHelper.GetForeignUnitDiscoveredTargetSector(unit);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = t1;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21546A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = t1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21546A0:
            t2 = UnityEngine.Object.op_Inequality(x19, 0);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = t2;
                x9 = MEM32(MEM64(x20) + 0xE0);
                goto L_21546C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = t2;
            L_21546C8:
            if (*(0x3B067FB) != 0) goto L_21546E8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21546E8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21546FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21546FC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_215474C;
            if ((x19 & 1) == 0) {
                x11 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                x8 = MEM64(x0 + 0xB8);
                goto L_2154720;
            }
            x10 = (MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x1b8);
            x11 = (MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x1bc);
            x8 = (MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x1b0);
            x9 = (MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x1b4);
            goto L_2154730;
            L_2154720:
            x10 = (x11 + 0x1c8);
            x11 = (x11 + 0x1cc);
            x8 = (x11 + 0x1c0);
            x9 = (x11 + 0x1c4);
            L_2154730:
            return x0;
            L_215474C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2154750 Offset: 0x2154750
        public static Sector GetForeignUnitDiscoveredTargetSector(Unit unit)
        {
            if ((*(0x3B0BFA6) & 1) != 0) {
                x19 = unit;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_2154784;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BFA6) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_2154784:
            t1 = Pixelfactor.IP.UI.UnitInfoHelper.GetForeignUnitTargetSector(unit);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = t1;
                goto L_21547A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = t1;
            L_21547A4:
            t2 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t2 & 1) == 0) goto L_21547C8;
            t3 = Pixelfactor.IP.Engine.SectorExtensions.IsDiscoveredByLocalFaction(x19);
            if ((t3 & 1) != 0) goto L_21547CC;
            L_21547C8:
            x19 = 0;
            L_21547CC:
            return x19;
        }

        // RVA: 0x21547DC Offset: 0x21547DC
        public static Sector GetForeignUnitTargetSector(Unit unit)
        {
            if ((*(0x3B0BFA7) & 1) != 0) {
                x0 = unit;
                x19 = unit;
                goto L_2154814;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BFA7) = 1;
            L_2154814:
            if (unit == 0) goto L_2154914;
            t1 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if (t1 != 8) {
                x0 = 0;
                goto L_2154908;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(unit + 0xB8);
                goto L_215484C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(unit + 0xB8);
            L_215484C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) {
                x0 = 0;
                goto L_2154908;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2154880;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2154880:
            if (*(0x3B067FB) != 0) goto L_21548A0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21548A0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21548B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21548B4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2154914;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t3 == 0) {
                x0 = t3;
                goto L_2154914;
            }
            if (MEM64(t3 + 0xA0) == 0) {
                x0 = MEM64(t3 + 0xA0);
                goto L_2154914;
            }
            t4 = Pixelfactor.IP.Engine.Factions.FactionIntel.HasWormholeBeenEntered(MEM64(t3 + 0xA0), MEM64(unit + 0xB8));
            if ((t4 & 1) == 0) {
                x0 = 0;
                goto L_2154908;
            }
            if (MEM64(unit + 0xB8) == 0) {
                x0 = 0;
                goto L_2154914;
            }
            if (MEM8(MEM64(unit + 0xB8) + 0x30) == 0) {
                x8 = MEM64(unit + 0xB8);
                goto L_2154904;
            }
            x0 = 0;
            goto L_2154908;
            L_2154904:
            x0 = MEM64(x8 + 0x18);
            L_2154908:
            return x0;
            L_2154914:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
