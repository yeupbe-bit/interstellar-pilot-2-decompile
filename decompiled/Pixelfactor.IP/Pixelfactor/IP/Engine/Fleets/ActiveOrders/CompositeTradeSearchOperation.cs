// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Fleets.ActiveOrders
// TypeDefIndex: 1862
// ============================================================================
namespace Pixelfactor.IP.Engine.Fleets.ActiveOrders
{
    public class CompositeTradeSearchOperation
    {
        // ---- Fields ----
        private CompositeTradeSearchState currentState; // 0x10
        private AITradeRoute tradeRouteResult; // 0x18
        private bool hasFinished; // 0x20
        private ActiveAutonomousTradeOrder tradeOrder; // 0x28
        private Fleet fleet; // 0x30
        private TradeSearchOptions <TradeSearchOptions>k__BackingField; // 0x38
        private TradeSearchFleetStats <FleetStats>k__BackingField; // 0x40
        private TradeSearchOperation tradeSearchOperation; // 0x48
        private bool hadTradeableCargoUnableToSell; // 0x50
        private bool <AllowSellCompatibleEquipment>k__BackingField; // 0x51

        // ---- Methods ----

        // RVA: 0x208BFE8 Offset: 0x208BFE8
        public TradeSearchOptions get_TradeSearchOptions()
        {
            return this.<TradeSearchOptions>k__BackingField;
        }

        // RVA: 0x208BFF0 Offset: 0x208BFF0
        public void set_TradeSearchOptions(TradeSearchOptions value)
        {
            this.<TradeSearchOptions>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x38), value); // tail call
            return;
        }

        // RVA: 0x208BFF8 Offset: 0x208BFF8
        public TradeSearchFleetStats get_FleetStats()
        {
            return this.<FleetStats>k__BackingField;
        }

        // RVA: 0x208C000 Offset: 0x208C000
        private void set_FleetStats(TradeSearchFleetStats value)
        {
            this.<FleetStats>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x40), value); // tail call
            return;
        }

        // RVA: 0x208C008 Offset: 0x208C008
        public bool get_AllowSellCompatibleEquipment()
        {
            return this.<AllowSellCompatibleEquipment>k__BackingField;
        }

        // RVA: 0x208C010 Offset: 0x208C010
        public void set_AllowSellCompatibleEquipment(bool value)
        {
            this.<AllowSellCompatibleEquipment>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x208C01C Offset: 0x208C01C
        public void Initialise(ActiveAutonomousTradeOrder order)
        {
            if ((*(0x3B0B82B) & 1) != 0) {
                x19 = this;
                x20 = order;
                goto L_208C04C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.ActiveOrders.TradeSearchOptions));
            *(0x3B0B82B) = 1;
            L_208C04C:
            this.hasFinished = 0;
            this.currentState = 1;
            this.tradeRouteResult = 0;
            IL2CPP_WRITE_BARRIER((this + 0x18), 0);
            this.tradeOrder = order;
            MEM8((this + 0x28) + 0x28) = 0;
            IL2CPP_WRITE_BARRIER((this + 0x28), order);
            if (MEM64((this + 0x28)) == 0) goto L_208C124;
            this.fleet = MEM64(MEM64((this + 0x28)) + 0x38);
            IL2CPP_WRITE_BARRIER((this + 0x30), MEM64(MEM64((this + 0x28)) + 0x38));
            if (this.<FleetStats>k__BackingField == 0) {
                x1 = MEM64((this + 0x30));
                x20 = (this + 0x40);
                goto L_208C0B8;
            }
            Pixelfactor.IP.Engine.Fleets.ActiveOrders.TradeSearchFleetStats.Update(this.<FleetStats>k__BackingField, MEM64((this + 0x30)));
            goto L_208C0D4;
            L_208C0B8:
            t1 = Pixelfactor.IP.Engine.Fleets.ActiveOrders.TradeSearchFleetStats.Create(x1);
            MEM64(x20) = t1;
            IL2CPP_WRITE_BARRIER(x20, t1);
            L_208C0D4:
            if (this.<TradeSearchOptions>k__BackingField != 0) goto L_208C110;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.Fleets.ActiveOrders.TradeSearchOptions));
            if (x0 == 0) goto L_208C124;
            Pixelfactor.IP.Engine.Fleets.ActiveOrders.TradeSearchOptions.ctor(x0);
            MEM64((this + 0x38)) = x0;
            IL2CPP_WRITE_BARRIER((this + 0x38), x0);
            L_208C110:
            this.currentState = 1;
            return;
            L_208C124:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x208C128 Offset: 0x208C128
        public bool get_HadTradeableCargoUnableToSell()
        {
            return this.hadTradeableCargoUnableToSell;
        }

        // RVA: 0x208C130 Offset: 0x208C130
        public void ProcessUntilCompletion()
        {
            if (this.hasFinished != 0) goto L_208C160;
            f8 = *(0x2ADDD84);
            x19 = this;
            L_208C14C:
            Pixelfactor.IP.Engine.Fleets.ActiveOrders.CompositeTradeSearchOperation.Process(this, x1);
            if (this.hasFinished == 0) goto L_208C14C;
            L_208C160:
            return;
        }

        // RVA: 0x208C16C Offset: 0x208C16C
        public void Process(float elapsedTime)
        {
            if ((this.currentState - 1) > 3) goto L_208C2CC;
            goto (0x208c1a0 + MEM8(0x2b44180[(this.currentState - 1)])); // indirect jump / switch
            L_208C2CC:
            return;
        }

        // RVA: 0x208CBFC Offset: 0x208CBFC
        private bool StartSearchForNewTradeRouteIfAble()
        {
            if ((*(0x3B0B82C) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_208CC28;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.TradeSearchOperation));
            *(0x3B0B82C) = 1;
            L_208CC28:
            if (this.<FleetStats>k__BackingField == 0) goto L_208CCC8;
            if (MEM32(this.<FleetStats>k__BackingField + 0x14) >= ?) goto L_208CC48;
            x0 = 0;
            goto L_208CCBC;
            L_208CC48:
            this.currentState = 2;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.TradeSearchOperation));
            if (x0 == 0) goto L_208CCC8;
            Pixelfactor.IP.Engine.AI.ActiveOrders.TradeSearchOperation.ctor(x0);
            MEM64(x0 + 0x70) = this.<FleetStats>k__BackingField;
            IL2CPP_WRITE_BARRIER((x0 + 0x70), this.<FleetStats>k__BackingField);
            MEM64(x0 + 0x68) = this.<TradeSearchOptions>k__BackingField;
            IL2CPP_WRITE_BARRIER((x0 + 0x68), this.<TradeSearchOptions>k__BackingField);
            this.tradeSearchOperation = x0;
            IL2CPP_WRITE_BARRIER((this + 0x48), x0);
            if (MEM64((this + 0x48)) == 0) {
                x0 = MEM64((this + 0x48));
                goto L_208CCC8;
            }
            Pixelfactor.IP.Engine.AI.ActiveOrders.TradeSearchOperation.InitialiseAndStartSearch(MEM64((this + 0x48)), this.tradeOrder);
            x0 = 1;
            L_208CCBC:
            return x0;
            L_208CCC8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x208DE34 Offset: 0x208DE34
        private bool CanSearchForNewTradeRoute()
        {
            if (this.<FleetStats>k__BackingField == 0) {
                x0 = this;
                goto L_208DE58;
            }
            return (MEM32(this.<FleetStats>k__BackingField + 0x14) >= ? ? 1 : 0);
            L_208DE58:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x208DE5C Offset: 0x208DE5C
        public float GetSearchPercentageComplete()
        {
            if (this.currentState != 2) {
                x0 = this;
                goto L_208DE78;
            }
            if (this.tradeSearchOperation == 0) {
                x0 = this.tradeSearchOperation;
                goto L_208DE78;
            }
            return Pixelfactor.IP.Engine.AI.ActiveOrders.TradeSearchOperation.GetSearchPercentageComplete(this.tradeSearchOperation); // tail call
            L_208DE78:
            return x0;
        }

        // RVA: 0x208CBC8 Offset: 0x208CBC8
        private void Finish(AITradeRoute tradeRoute)
        {
            this.tradeRouteResult = tradeRoute;
            IL2CPP_WRITE_BARRIER((this + 0x18), tradeRoute);
            this.tradeSearchOperation = 0;
            MEM8((this + 0x48) - 0x28) = 1;
            IL2CPP_WRITE_BARRIER((this + 0x48), 0);
            MEM32((this + 0x48) - 0x38) = 0;
            return;
        }

        // RVA: 0x208DE80 Offset: 0x208DE80
        public AITradeRoute get_Result()
        {
            return this.tradeRouteResult;
        }

        // RVA: 0x208DE88 Offset: 0x208DE88
        public bool get_HasFinished()
        {
            return this.hasFinished;
        }

        // RVA: 0x208DE90 Offset: 0x208DE90
        public void .ctor()
        {
            this.<AllowSellCompatibleEquipment>k__BackingField = 1;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
