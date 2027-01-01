// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1282
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public static class TruceHelper
    {
        // ---- Methods ----

        // RVA: 0x1F74D2C Offset: 0x1F74D2C
        public static void PlayerMakeTruceWithCreditsExchange(Faction playerFaction, Person playerPilot, Faction otherFaction, int costToPlayer)
        {
            if ((*(0x3B0AF29) & 1) != 0) {
                x1 = playerPilot;
                x19 = otherFaction;
                x2 = otherFaction;
                x20 = playerPilot;
                x21 = playerFaction;
                x22 = costToPlayer;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x3 = costToPlayer;
                goto L_1F74D78;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0AF29) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F74D78:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1F74D88;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1F74D88:
            if (*(0x3B067FB) != 0) goto L_1F74DA8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F74DA8:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1F74DBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1F74DBC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F74E38;
            }
            Pixelfactor.IP.Engine.EngineASX.AddCreditsToPlayerFactionWithMsg(MEM64(MEM64(x0 + 0xB8) + 0x10), (-costToPlayer), 12, otherFaction, 0, 0);
            if (otherFaction == 0) goto L_1F74E38;
            local_0 = 0;
            local_8 = 0;
            local_10 = 0;
            Pixelfactor.IP.Engine.Factions.Faction.ApplyTransaction(otherFaction, costToPlayer, 12, playerFaction, 0, 0, 0, 0);
            Pixelfactor.IP.Engine.TruceHelper.PlayerMakeTruce(playerFaction, playerPilot, otherFaction); // tail call
            return;
            L_1F74E38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F74E3C Offset: 0x1F74E3C
        public static void PlayerMakeTruce(Faction playerFaction, Person playerPilot, Faction otherFaction)
        {
            if ((*(0x3B0AF2A) & 1) != 0) {
                x1 = playerPilot;
                x19 = otherFaction;
                x2 = otherFaction;
                x20 = playerFaction;
                x21 = playerPilot;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1F74E88;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.Faction));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AF2A) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1F74E88:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1F74E98;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1F74E98:
            t1 = UnityEngine.Object.op_Inequality(playerPilot, 0);
            if ((t1 & 1) == 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.Factions.Faction));
                goto L_1F74EC4;
            }
            Pixelfactor.IP.Engine.BountyHelper.ReleaseBountiesOnPersonPlacedByFaction(playerPilot, otherFaction);
            x22 = &slot(typeof(Pixelfactor.IP.Engine.Factions.Faction));
            L_1F74EC4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1F74ED4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1F74ED4:
            Pixelfactor.IP.Engine.Factions.Faction.MakePeace(playerFaction, otherFaction); // tail call
            return;
        }

        // RVA: 0x1F74EF0 Offset: 0x1F74EF0
        public static int CalculateTruceCost(Faction requestor, FactionAIBase factionAI)
        {
            if (requestor == 0) {
                x0 = requestor;
                x1 = factionAI;
                goto L_1F74FB0;
            }
            t1 = Pixelfactor.IP.Engine.Factions.Faction.GetCachedNetWorth(requestor);
            if (factionAI == 0) {
                x0 = t1;
                goto L_1F74FB0;
            }
            if (MEM64(factionAI + 0xA8) == 0) {
                x0 = MEM64(factionAI + 0xA8);
                goto L_1F74FB0;
            }
            t2 = Pixelfactor.IP.Engine.Factions.Faction.GetCachedNetWorth(MEM64(factionAI + 0xA8));
            if (((float)(t1) < 0 ? (float)(t1) : (float)(t2)) <= 0) goto L_1F74F9C;
            if (MEM64(factionAI + 0xA8) == 0) {
                x0 = MEM64(factionAI + 0xA8);
                goto L_1F74FB0;
            }
            t3 = Pixelfactor.IP.Engine.Factions.Faction.GetOpinion(MEM64(factionAI + 0xA8), requestor);
            t4 = Pixelfactor.Maths.RoundToInt(0x1f4, 0);
            x0 = (t4 + 0x1f4);
            goto L_1F74FA0;
            L_1F74F9C:
            x0 = 0x1f4;
            L_1F74FA0:
            return x0;
            L_1F74FB0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
