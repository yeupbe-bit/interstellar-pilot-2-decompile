// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Factions
// TypeDefIndex: 1993
// ============================================================================
namespace Pixelfactor.IP.Engine.Factions
{
    public class FactionRecentDamageController
    {
        // ---- Methods ----

        // RVA: 0x20FE434 Offset: 0x20FE434
        public static float CalculateDamageFromLostUnit(Unit unit, UnitClass unitClass, DamageDirectType damageDirectType)
        {
            if ((*(0x3B0BC57) & 1) != 0) {
                x1 = unitClass;
                x19 = unitClass;
                x2 = damageDirectType;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20FE468;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0BC57) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20FE468:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_20FE478;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_20FE478:
            if (*(0x3B067FB) != 0) goto L_20FE498;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20FE498:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20FE4AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20FE4AC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20FE51C;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t1 == 0) {
                x0 = t1;
                goto L_20FE51C;
            }
            if (MEM64(t1 + 0x2D0) == 0) {
                x0 = t1;
                goto L_20FE51C;
            }
            if (MEM64(MEM64(t1 + 0x2D0) + 0x28) == 0) {
                x0 = t1;
                goto L_20FE51C;
            }
            if (unitClass == 0) {
                x0 = t1;
                goto L_20FE51C;
            }
            return t1;
            L_20FE51C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20FE520 Offset: 0x20FE520
        public static float CalculateDamageFromLostPerson(Person person, DamageDirectType damageDirectType)
        {
            if ((*(0x3B0BC58) & 1) != 0) {
                x1 = damageDirectType;
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20FE550;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0BC58) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20FE550:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_20FE560;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_20FE560:
            if (*(0x3B067FB) != 0) goto L_20FE580;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20FE580:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_20FE594;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_20FE594:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20FE5CC;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t1 == 0) {
                x0 = t1;
                goto L_20FE5CC;
            }
            if (MEM64(t1 + 0x2D0) == 0) {
                x0 = t1;
                goto L_20FE5CC;
            }
            if (MEM64(MEM64(t1 + 0x2D0) + 0x28) == 0) {
                x0 = t1;
                goto L_20FE5CC;
            }
            return t1;
            L_20FE5CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20FE5D0 Offset: 0x20FE5D0
        public static void HandleDamageFromSource(Faction damagedFaction, float damage, Faction sourceFaction, Unit sourceUnit, DamageDirectType damageDirectionType)
        {
            if ((*(0x3B0BC59) & 1) != 0) {
                f8 = f0;
                x0 = damagedFaction;
                x1 = damage;
                x19 = damage;
                x2 = sourceFaction;
                x21 = damagedFaction;
                x22 = sourceUnit;
                x3 = sourceUnit;
                x4 = damageDirectionType;
                goto L_20FE614;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0BC59) = 1;
            f8 = f0;
            L_20FE614:
            if (damagedFaction == 0) goto L_20FE750;
            t1 = Pixelfactor.IP.Engine.Factions.Faction.GetOrCreateRecentDamageItem(damagedFaction, damage);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = t1;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20FE648;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = t1;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20FE648:
            if (*(0x3B067FB) != 0) goto L_20FE668;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20FE668:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_20FE67C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_20FE67C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20FE750;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t2 == 0) {
                x0 = t2;
                goto L_20FE750;
            }
            if (MEM64(t2 + 0x2D0) == 0) {
                x0 = t2;
                goto L_20FE750;
            }
            if (MEM64(MEM64(t2 + 0x2D0) + 0x28) == 0) {
                x0 = t2;
                goto L_20FE750;
            }
            if (x20 == 0) {
                x0 = t2;
                goto L_20FE750;
            }
            if (sourceUnit != 1) {
                f8 = ((MEM32(MEM64(MEM64(t2 + 0x2D0) + 0x28) + 0x24) * f8) * ((MEM32(x20 + 0x14) * MEM32(MEM64(MEM64(t2 + 0x2D0) + 0x28) + 0x3C)) + ?));
                goto L_20FE718;
            }
            t3 = Pixelfactor.IP.Engine.Factions.Faction.get_IsAIFactionType(damagedFaction);
            if ((t3 & 1) == 0) {
                f8 = (((MEM32(MEM64(MEM64(t2 + 0x2D0) + 0x28) + 0x24) * f8) * ((MEM32(x20 + 0x14) * MEM32(MEM64(MEM64(t2 + 0x2D0) + 0x28) + 0x3C)) + ?)) * MEM32(MEM64(MEM64(t2 + 0x2D0) + 0x28) + 0x70));
                goto L_20FE718;
            }
            if (damage == 0) {
                x0 = t3;
                goto L_20FE750;
            }
            t4 = Pixelfactor.IP.Engine.Factions.Faction.get_IsAIFactionType(damage);
            if ((t4 & 1) == 0) {
                f8 = (((MEM32(MEM64(MEM64(t2 + 0x2D0) + 0x28) + 0x24) * f8) * ((MEM32(x20 + 0x14) * MEM32(MEM64(MEM64(t2 + 0x2D0) + 0x28) + 0x3C)) + ?)) * MEM32(MEM64(MEM64(t2 + 0x2D0) + 0x28) + 0x70));
                goto L_20FE718;
            }
            if (MEM64(damagedFaction + 0x1A0) == 0) {
                x0 = MEM64(damagedFaction + 0x1A0);
                goto L_20FE750;
            }
            t5 = INDIRECT_CALL(MEM64(MEM64(MEM64(damagedFaction + 0x1A0)) + 0x1F8))(MEM64(damagedFaction + 0x1A0), damage, MEM64(MEM64(MEM64(damagedFaction + 0x1A0)) + 0x200), x3, x4, x5, x6, x7);
            f8 = ((((MEM32(MEM64(MEM64(t2 + 0x2D0) + 0x28) + 0x24) * f8) * ((MEM32(x20 + 0x14) * MEM32(MEM64(MEM64(t2 + 0x2D0) + 0x28) + 0x3C)) + ?)) * MEM32(MEM64(MEM64(t2 + 0x2D0) + 0x28) + 0x70)) * f0);
            L_20FE718:
            MEM32(x20 + 0x14) = max((f8 + MEM32(x20 + 0x14)), 0);
            t6 = UnityEngine.Time.get_time();
            MEM32(x20 + 0x18) = t6;
            return;
            L_20FE750:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20FE754 Offset: 0x20FE754
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
