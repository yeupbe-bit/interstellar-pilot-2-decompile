// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1413
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public static class VirtueHandler
    {
        // ---- Methods ----

        // RVA: 0x1FE2C30 Offset: 0x1FE2C30
        public static void HandleSectorCapturedFromFaction(Faction capturedFaction, Faction oldSectorOwner)
        {
            return;
        }

        // RVA: 0x1FE2C34 Offset: 0x1FE2C34
        public static void HandleIllegalGoodsTraded(Faction tradingFaction, float cargoValue)
        {
            if ((*(0x3B0B34C) & 1) != 0) {
                f8 = f0;
                x1 = cargoValue;
                x19 = tradingFaction;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1FE2C70;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0B34C) = 1;
            f8 = f0;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1FE2C70:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1FE2C80;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1FE2C80:
            if (*(0x3B07B16) != 0) goto L_1FE2CA0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1FE2CA0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FE2CB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FE2CB4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FE2CF8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1FE2CF8;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x20) == 0) goto L_1FE2CF8;
            Pixelfactor.IP.Engine.VirtueHandler.ChangeVirtue(tradingFaction, x1); // tail call
            return;
            L_1FE2CF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FE2E74 Offset: 0x1FE2E74
        public static void HandleIllegalStationConstruction(Faction constructorFaction)
        {
            if ((*(0x3B0B34D) & 1) != 0) {
                x19 = constructorFaction;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1FE2EA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0B34D) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1FE2EA8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1FE2EB8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1FE2EB8:
            if (*(0x3B07B16) != 0) goto L_1FE2ED8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1FE2ED8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FE2EEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FE2EEC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FE2F20;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1FE2F20;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x20) == 0) goto L_1FE2F20;
            Pixelfactor.IP.Engine.VirtueHandler.ChangeVirtue(constructorFaction, x1); // tail call
            return;
            L_1FE2F20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FE2F24 Offset: 0x1FE2F24
        public static void HandleCargoStolen(Faction thievingFaction, Faction factionLostOut, int cargoValue)
        {
            return;
        }

        // RVA: 0x1FE2F28 Offset: 0x1FE2F28
        public static void HandleUnitCaptured(Faction capturingFaction, Faction capturedUnitFaction, UnitClass unitClass)
        {
        }

        // RVA: 0x1FE313C Offset: 0x1FE313C
        public static float GetSignificanceOfKilledUnit(UnitClass unitClass, Faction killedFaction, bool killedFactionIsCivilian)
        {
            if (unitClass == 0) {
                x0 = unitClass;
                x1 = killedFaction;
                x2 = killedFactionIsCivilian;
                goto L_1FE31DC;
            }
            if ((killedFactionIsCivilian & 1) == 0) {
                f0 = (((float)(MEM32(unitClass + 0xC0)) / *(0x2B433C0)) >= 0 ? ((min(((float)(MEM32(unitClass + 0xC0)) / *(0x2B433C0)), ?) * ?) + ?) : ?);
                goto L_1FE31A4;
            }
            if (MEM32(unitClass + 0xE0) != 1) {
                f0 = ((((float)(MEM32(unitClass + 0xC0)) / *(0x2B433C0)) >= 0 ? ((min(((float)(MEM32(unitClass + 0xC0)) / *(0x2B433C0)), ?) * ?) + ?) : ?) + ?);
                x8 = MEM32(unitClass + 0xE0);
                goto L_1FE31BC;
            }
            goto L_1FE31D4;
            L_1FE31A4:
            if (killedFaction == 0) goto L_1FE31DC;
            if (MEM32(killedFaction + 0x150) <= ?) goto L_1FE31D4;
            x8 = MEM32(unitClass + 0xE0);
            L_1FE31BC:
            if (x8 != 2) goto L_1FE31D4;
            L_1FE31D4:
            return unitClass;
            L_1FE31DC:
            IL2CPP_THROW_NULL_REFERENCE(unitClass);
        }

        // RVA: 0x1FE2F34 Offset: 0x1FE2F34
        public static void HandleUnitKilled(Faction killerFaction, Faction killedFaction, UnitClass unitClass, float multiplier = 1)
        {
            if ((*(0x3B0B34E) & 1) != 0) {
                f8 = f0;
                x1 = killedFaction;
                x19 = killerFaction;
                x2 = unitClass;
                x20 = killedFaction;
                x21 = unitClass;
                x22 = &slot(typeof(UnityEngine.Object));
                x3 = multiplier;
                goto L_1FE2F8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B34E) = 1;
            f8 = f0;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1FE2F8C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1FE2F9C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1FE2F9C:
            t1 = UnityEngine.Object.op_Equality(killerFaction, 0);
            if ((t1 & 1) != 0) goto L_1FE3120;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1FE2FC0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1FE2FC0:
            t2 = UnityEngine.Object.op_Equality(killedFaction, 0);
            if ((t2 & 1) != 0) goto L_1FE3120;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1FE2FE4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1FE2FE4:
            t3 = UnityEngine.Object.op_Equality(unitClass, 0);
            if ((t3 & 1) != 0) goto L_1FE3120;
            if (killedFaction == 0) {
                x0 = t3;
                goto L_1FE3138;
            }
            t4 = Pixelfactor.IP.Engine.Factions.Faction.get_IsCivilianFromFactionType(killedFaction);
            t5 = Pixelfactor.IP.Engine.VirtueHandler.GetSignificanceOfKilledUnit(unitClass, killedFaction, (t4 & 1));
            if (MEM32(killedFaction + 0x150) <= *(0x2B42E20)) {
                f1 = MEM32(killedFaction + 0x150);
                f9 = t5;
                x22 = t4;
                goto L_1FE304C;
            }
            f0 = (MEM32(killedFaction + 0x150) + *(0x2B433B4));
            f2 = *(0x2B433B8);
            f9 = t5;
            x22 = t4;
            goto L_1FE306C;
            L_1FE304C:
            if (((x22 | (f1 >= 0 ? 1 : 0)) & 1) != 0) {
                f0 = 0;
                goto L_1FE3070;
            }
            f0 = (*(0x2B42588) - f1);
            f2 = *(0x2B42588);
            L_1FE306C:
            f0 = (f0 / f2);
            L_1FE3070:
            if (((x22 & 1) != 0 ? (f0 + *(0x2B433BC)) : f0) == 0) goto L_1FE3120;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                f10 = ((x22 & 1) != 0 ? (f0 + *(0x2B433BC)) : f0);
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1FE30A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            f10 = ((x22 & 1) != 0 ? (f0 + *(0x2B433BC)) : f0);
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1FE30A4:
            if (*(0x3B07B16) != 0) goto L_1FE30C4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1FE30C4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FE30D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FE30D8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FE3138;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1FE3138;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x20) == 0) goto L_1FE3138;
            Pixelfactor.IP.Engine.VirtueHandler.ChangeVirtue(killerFaction, x1); // tail call
            return;
            L_1FE3120:
            return;
            L_1FE3138:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FE2CFC Offset: 0x1FE2CFC
        private static void ChangeVirtue(Faction faction, float significance)
        {
            if ((*(0x3B0B34F) & 1) != 0) {
                f8 = f0;
                x0 = faction;
                x1 = significance;
                x19 = faction;
                goto L_1FE2D44;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Person>.get_Count()));
            *(0x3B0B34F) = 1;
            f8 = f0;
            L_1FE2D44:
            if (faction == 0) goto L_1FE2E70;
            if (MEM64(faction + 0x208) == 0) goto L_1FE2E70;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                f10 = MEM32(faction + 0x150);
                f11 = 0;
                f12 = (((float)(MEM32(MEM64(faction + 0x208) + 0x20)) / 0x42480000) >= 0 ? min(((float)(MEM32(MEM64(faction + 0x208) + 0x20)) / 0x42480000), ?) : 0);
                f9 = ?;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1FE2D94;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            f10 = MEM32(faction + 0x150);
            f11 = 0;
            f12 = (((float)(MEM32(MEM64(faction + 0x208) + 0x20)) / 0x42480000) >= 0 ? min(((float)(MEM32(MEM64(faction + 0x208) + 0x20)) / 0x42480000), ?) : 0);
            f9 = ?;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1FE2D94:
            if (*(0x3B07B16) != 0) goto L_1FE2DB4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1FE2DB4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FE2DC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FE2DC8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FE2E70;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1FE2E70;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) == 0) goto L_1FE2E70;
            Pixelfactor.IP.Engine.Factions.Faction.ChangeVirtue(faction, 0); // tail call
            return;
            L_1FE2E70:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
