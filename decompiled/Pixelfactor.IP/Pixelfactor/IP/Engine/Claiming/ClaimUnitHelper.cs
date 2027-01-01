// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Claiming
// TypeDefIndex: 2259
// ============================================================================
namespace Pixelfactor.IP.Engine.Claiming
{
    public static class ClaimUnitHelper
    {
        // ---- Methods ----

        // RVA: 0x2142410 Offset: 0x2142410
        public static bool CanClaimUnit(Unit unit)
        {
            if ((*(0x3B0BEE2) & 1) != 0) {
                x19 = unit;
                goto L_214243C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BEE2) = 1;
            L_214243C:
            t1 = Pixelfactor.IP.Engine.Claiming.ClaimUnitHelper.IsClaimableUnitType(unit);
            if ((t1 & 1) == 0) goto L_214252C;
            if (unit == 0) {
                x0 = t1;
                goto L_214253C;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_IsDismantling(unit);
            if ((t2 & 1) != 0) goto L_214252C;
            t3 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if (t3 != 2) {
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_21424BC;
            }
            if (MEM64(unit + 0xE0) == 0) {
                x0 = t3;
                goto L_214253C;
            }
            if (MEM32(MEM64(unit + 0xE0) + 0x38) != 0x400) {
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_21424BC;
            }
            if (MEM64(unit + 0x20) == 0) {
                x0 = t3;
                goto L_214253C;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(unit + 0x20) + 0x110);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_21424A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(unit + 0x20) + 0x110);
            x21 = &slot(typeof(UnityEngine.Object));
            L_21424A8:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) != 0) goto L_214252C;
            L_21424BC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(unit + 0xA8);
                goto L_21424D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(unit + 0xA8);
            L_21424D0:
            t5 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t5 & 1) == 0) goto L_214252C;
            t6 = UnityEngine.Time.get_time();
            if (MEM64(unit + 0x88) == 0) goto L_214253C;
            if (t6 <= MEM32(MEM64(unit + 0x88) + 0x3C)) goto L_214252C;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = MEM64(unit + 0xD0);
                goto L_2142514;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = MEM64(unit + 0xD0);
            L_2142514:
            return UnityEngine.Object.op_Equality(x19, 0); // tail call
            L_214252C:
            return 0;
            L_214253C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21425F0 Offset: 0x21425F0
        public static bool CanStartNewClaim(Unit unit, Faction claimingFaction)
        {
            if ((*(0x3B0BEE3) & 1) != 0) {
                x1 = claimingFaction;
                x19 = claimingFaction;
                x20 = unit;
                goto L_2142624;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0BEE3) = 1;
            L_2142624:
            t1 = Pixelfactor.IP.Engine.Claiming.ClaimUnitHelper.CanClaimUnit(unit);
            if ((t1 & 1) == 0) goto L_21426A8;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2142648;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2142648:
            if (*(0x3B067FB) != 0) goto L_2142668;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2142668:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_214267C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_214267C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21426BC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x28) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x28);
                goto L_21426BC;
            }
            t2 = Pixelfactor.IP.Engine.Claiming.ClaimController.GetClaimByFaction(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x28), unit, claimingFaction);
            x0 = (t2 == 0 ? 1 : 0);
            goto L_21426AC;
            L_21426A8:
            x0 = 0;
            L_21426AC:
            return x0;
            L_21426BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2142540 Offset: 0x2142540
        public static bool IsClaimableUnitType(Unit unit)
        {
            if ((*(0x3B0BEE4) & 1) != 0) {
                x19 = unit;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2142580;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0BEE4) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_2142580:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_2142590;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_2142590:
            t1 = UnityEngine.Object.op_Inequality(unit, 0);
            if ((t1 & 1) == 0) goto L_21425DC;
            if (unit == 0) {
                x0 = t1;
                goto L_21425EC;
            }
            if (MEM8(unit + 0x30) == 0) goto L_21425DC;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) goto L_21425C8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_21425C8:
            return Pixelfactor.IP.Engine.UnitExtensions.IsStationOrShip(unit); // tail call
            L_21425DC:
            return 0;
            L_21425EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
