// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Fleets.ActiveOrders
// TypeDefIndex: 1858
// ============================================================================
namespace Pixelfactor.IP.Engine.Fleets.ActiveOrders
{
    public class ActiveSellShipAtNearestOrder : ActiveSellShipOrder
    {
        // ---- Fields ----
        public SellShipAtNearestOrder SellShipAtNearestOrder; // 0x60
        private SellShipSearchOperation searchOperation; // 0x68
        private float lastStartSearchTime; // 0x70

        // ---- Methods ----

        // RVA: 0x208A420 Offset: 0x208A420
        private void StartSearch()
        {
            if ((*(0x3B0B817) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.Fleets.ActiveOrders.SellShipSearchOperation));
                goto L_208A460;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.ActiveOrders.SellShipSearchOperation));
            *(0x3B0B817) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.Fleets.ActiveOrders.SellShipSearchOperation));
            L_208A460:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_208A554;
            Pixelfactor.IP.Engine.Fleets.ActiveOrders.SellShipSearchOperation.ctor(x0);
            this.searchOperation = x0;
            IL2CPP_WRITE_BARRIER((this + 0x68), x0);
            if (MEM64((this + 0x68) - 0x30) == 0) goto L_208A554;
            if (MEM64((this + 0x68)) == 0) {
                x0 = MEM64((this + 0x68));
                goto L_208A554;
            }
            MEM64(MEM64((this + 0x68)) + 0xA8) = MEM64(MEM64((this + 0x68) - 0x30) + 0xB0);
            IL2CPP_WRITE_BARRIER((MEM64((this + 0x68)) + 0xA8), MEM64(MEM64((this + 0x68) - 0x30) + 0xB0));
            if (this.searchOperation == 0) {
                x0 = this.searchOperation;
                goto L_208A554;
            }
            MEM64(this.searchOperation + 0xB0) = MEM64(this + 0x38);
            IL2CPP_WRITE_BARRIER((this.searchOperation + 0xB0), MEM64(this + 0x38));
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_208A554;
            }
            t1 = Pixelfactor.IP.Engine.Fleet.GetHomeSectorOrCurrent(MEM64(this + 0x38));
            if (MEM64(this + 0x38) == 0) {
                x0 = t1;
                goto L_208A554;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(MEM64(this + 0x38)) + 0x1B8))(MEM64(this + 0x38), MEM64(MEM64(MEM64(this + 0x38)) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (MEM64(this + 0x38) == 0) {
                x0 = t2;
                goto L_208A554;
            }
            t3 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.GetActualMaxJumpDist(this);
            if (this.searchOperation == 0) {
                x0 = t3;
                goto L_208A554;
            }
            Pixelfactor.IP.Engine.Fleets.ActiveOrders.UnitSearchOperation.InitialiseAndStartSearch(this.searchOperation, MEM64(MEM64(this + 0x38) + 0x20), t1, MEM64(MEM64(this + 0x38) + 0x148), t3, 0); // tail call
            return;
            L_208A554:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x208A558 Offset: 0x208A558
        private void Update()
        {
            if ((*(0x3B0B818) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_208A598;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B818) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_208A598:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_208A5AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_208A5AC:
            if (MEM8(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_208A630;
            t1 = INDIRECT_CALL(MEM64(MEM64(this) + 0x1A8))(this, MEM64(MEM64(this) + 0x1B0), x2, x3, x4, x5, x6, x7);
            if ((t1 & 1) == 0) goto L_208A630;
            if (this.searchOperation == 0) goto L_208A630;
            if (MEM8(this.searchOperation + 0x18) != 0) goto L_208A630;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this + 0x38);
                goto L_208A5F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this + 0x38);
            L_208A5F8:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_208A630;
            UnityEngine.Time.get_deltaTime();
            if (this.searchOperation == 0) goto L_208A63C;
            Pixelfactor.IP.Engine.Fleets.ActiveOrders.UnitSearchOperation.Process(this.searchOperation, 0); // tail call
            return;
            L_208A630:
            return;
            L_208A63C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x208A650 Offset: 0x208A650
        protected override void tick(float elapsedTime)
        {
            if ((*(0x3B0B819) & 1) != 0) {
                f8 = f0;
                x1 = elapsedTime;
                x19 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_208A690;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B819) = 1;
            f8 = f0;
            x22 = &slot(typeof(UnityEngine.Object));
            L_208A690:
            Pixelfactor.IP.Engine.Fleets.ActiveOrders.ActiveSellShipOrder.tick(this, x1);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = (this + 0x50);
                x21 = MEM64(this + 0x50);
                goto L_208A6B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = (this + 0x50);
            x21 = MEM64(this + 0x50);
            L_208A6B4:
            t1 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t1 & 1) == 0) goto L_208A74C;
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.set_IsIdle(this, 1);
            if (this.searchOperation == 0) goto L_208A71C;
            if (MEM8(this.searchOperation + 0x18) == 0) goto L_208A74C;
            MEM64(x20) = MEM64(this.searchOperation + 0x20);
            IL2CPP_WRITE_BARRIER(x20, MEM64(this.searchOperation + 0x20));
            MEM64((this + 0x68)) = 0;
            IL2CPP_WRITE_BARRIER((this + 0x68), 0); // tail call
            return;
            L_208A71C:
            t2 = UnityEngine.Time.get_time();
            if (t2 <= (this.lastStartSearchTime + ?)) goto L_208A74C;
            Pixelfactor.IP.Engine.Fleets.ActiveOrders.ActiveSellShipAtNearestOrder.StartSearch(this);
            t3 = UnityEngine.Time.get_time();
            this.lastStartSearchTime = t3;
            L_208A74C:
            return;
        }

        // RVA: 0x208A640 Offset: 0x208A640
        public bool get_IsSearching()
        {
            return (this.searchOperation != 0 ? 1 : 0);
        }

        // RVA: 0x208A760 Offset: 0x208A760
        protected override string GetStatusTextInternal(Faction localFaction)
        {
            if ((*(0x3B0B81A) & 1) != 0) {
                x1 = localFaction;
                x19 = localFaction;
                x20 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_208A7C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UnitNamer));
            IL2CPP_RUNTIME_CLASS_INIT("Move to " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Looking for buyer" /* string literal */);
            *(0x3B0B81A) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_208A7C0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = MEM64(this + 0x50);
                goto L_208A7D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = MEM64(this + 0x50);
            L_208A7D4:
            t1 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_208A804;
            }
            return "Looking for buyer" /* string literal */;
            L_208A804:
            if (MEM64(this + 0x38) == 0) goto L_208A870;
            if (MEM32(typeof(Pixelfactor.IP.UnitNamer) + 0xE0) != 0) {
                x20 = MEM64(this + 0x50);
                x21 = MEM64(MEM64(this + 0x38) + 0x20);
                x22 = &slot("Move to " /* string literal */);
                goto L_208A834;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UnitNamer));
            x20 = MEM64(this + 0x50);
            x21 = MEM64(MEM64(this + 0x38) + 0x20);
            x22 = &slot("Move to " /* string literal */);
            L_208A834:
            t2 = Pixelfactor.IP.UnitNamer.GetFriendlyNameInBracketsAndFactionShortNameAndLastKnownSector(localFaction, x21, x20, 1, 0);
            return System.String.Concat(MEM64(x22), t2); // tail call
            L_208A870:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x208A874 Offset: 0x208A874
        public void .ctor()
        {
            MEM32(this + 0x58) = 0x3f800000;
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.ctor(this); // tail call
            return;
        }
    }
}
