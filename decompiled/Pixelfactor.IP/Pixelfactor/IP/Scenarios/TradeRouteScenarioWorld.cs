// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Scenarios
// TypeDefIndex: 994
// ============================================================================
namespace Pixelfactor.IP.Scenarios
{
    public class TradeRouteScenarioWorld : WorldAdvanced
    {
        // ---- Fields ----
        private int numBlackSailShipsDestroyed; // 0x1AC
        public Faction PirateFaction; // 0x1B0
        public int RequiredDestroyedShipCount; // 0x1B8
        public TriggerGroup ShipsKilledTrigger; // 0x1C0

        // ---- Methods ----

        // RVA: 0x1ED8C48 Offset: 0x1ED8C48
        public int get_NumBlackSailShipsDestroyed()
        {
            return this.numBlackSailShipsDestroyed;
        }

        // RVA: 0x1ED8C50 Offset: 0x1ED8C50
        public void set_NumBlackSailShipsDestroyed(int value)
        {
            this.numBlackSailShipsDestroyed = value;
            return;
        }

        // RVA: 0x1ED8C58 Offset: 0x1ED8C58
        protected override void OnNewGame()
        {
            if ((*(0x3B0A8D6) & 1) != 0) {
                x19 = this;
                goto L_1ED8CA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Unit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Scenarios.TradeRouteScenarioWorld.<>c.<OnNewGame>b__7_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Scenarios.TradeRouteScenarioWorld.<>c));
            *(0x3B0A8D6) = 1;
            L_1ED8CA0:
            Pixelfactor.IP.Engine.World.OnNewGame(this);
            if (MEM64(this + 0xE0) == 0) {
                x0 = MEM64(this + 0xE0);
                goto L_1ED8D6C;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(this + 0xE0));
            if (t1 == 0) {
                x0 = t1;
                goto L_1ED8D6C;
            }
            if (MEM32(typeof(Pixelfactor.IP.Scenarios.TradeRouteScenarioWorld.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Scenarios.TradeRouteScenarioWorld.<>c);
                x19 = MEM64(t1 + 0xA0);
                x22 = &slot(typeof(Pixelfactor.IP.Scenarios.TradeRouteScenarioWorld.<>c));
                goto L_1ED8CE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Scenarios.TradeRouteScenarioWorld.<>c));
            x0 = typeof(Pixelfactor.IP.Scenarios.TradeRouteScenarioWorld.<>c);
            x19 = MEM64(t1 + 0xA0);
            x22 = &slot(typeof(Pixelfactor.IP.Scenarios.TradeRouteScenarioWorld.<>c));
            L_1ED8CE4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1ED8D4C;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x20 = &slot(typeof(System.Func<Unit, bool>));
                goto L_1ED8D08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x22);
            x20 = &slot(typeof(System.Func<Unit, bool>));
            L_1ED8D08:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1ED8D6C;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Scenarios.TradeRouteScenarioWorld.<>c.<OnNewGame>b__7_0()));
            MEM64(MEM64(MEM64(x22) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x22) + 0xB8) + 0x8), x0);
            x20 = x0;
            L_1ED8D4C:
            if (x19 == 0) goto L_1ED8D6C;
            Pixelfactor.IP.Engine.Factions.FactionIntel.DiscoverAllNormalWormholes(x19, x20); // tail call
            return;
            L_1ED8D6C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ED8D70 Offset: 0x1ED8D70
        protected override void OnUnitKilled(Unit unit, Faction attackerFaction)
        {
            if ((*(0x3B0A8D7) & 1) != 0) {
                x19 = this;
                x20 = unit;
                x21 = attackerFaction;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1ED8DB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A8D7) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1ED8DB0:
            Pixelfactor.IP.Engine.WorldBase.OnUnitKilled(this, unit, attackerFaction);
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1ED8DD4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1ED8DD4:
            t1 = UnityEngine.Object.op_Inequality(attackerFaction, 0);
            if ((t1 & 1) == 0) goto L_1ED8E70;
            if (attackerFaction == 0) {
                x0 = t1;
                goto L_1ED8E80;
            }
            t2 = Pixelfactor.IP.Engine.Factions.Faction.get_IsPlayerFaction(attackerFaction);
            if ((t2 & 1) == 0) goto L_1ED8E70;
            if (unit == 0) {
                x0 = t2;
                goto L_1ED8E80;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(unit + 0xA8);
                x21 = this.PirateFaction;
                goto L_1ED8E18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(unit + 0xA8);
            x21 = this.PirateFaction;
            L_1ED8E18:
            t3 = UnityEngine.Object.op_Equality(x20, x21);
            if ((t3 & 1) == 0) goto L_1ED8E70;
            this.numBlackSailShipsDestroyed = (this.numBlackSailShipsDestroyed + 1);
            if ((this.numBlackSailShipsDestroyed + 1) != this.RequiredDestroyedShipCount) goto L_1ED8E70;
            if (this.ShipsKilledTrigger == 0) {
                x0 = this.ShipsKilledTrigger;
                goto L_1ED8E80;
            }
            t4 = UnityEngine.Component.get_gameObject(this.ShipsKilledTrigger);
            if (t4 == 0) {
                x0 = t4;
                goto L_1ED8E80;
            }
            UnityEngine.GameObject.SetActive(t4, 1); // tail call
            return;
            L_1ED8E70:
            return;
            L_1ED8E80:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ED8E84 Offset: 0x1ED8E84
        public void .ctor()
        {
            this.RequiredDestroyedShipCount = 5;
            Pixelfactor.IP.Engine.WorldAdvanced.ctor(this); // tail call
            return;
        }
    }
}
