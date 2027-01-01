// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.AI.ActiveOrders
// TypeDefIndex: 1903
// ============================================================================
namespace Pixelfactor.IP.Engine.AI.ActiveOrders
{
    public class ActiveSellCargoOrder : ActiveFleetOrder
    {
        // ---- Fields ----
        private const float timeBeforeFindBuyer = 4;
        private CargoClass sellCargoClass; // 0x50
        private CargoTrader curTraderTarget; // 0x58
        private float nextBuyerFind; // 0x60
        public SellCargoOrder SellCargoObjective; // 0x68
        private double sellExpireTime; // 0x70
        private ActiveSellCargoOrderState state; // 0x78

        // ---- Methods ----

        // RVA: 0x209D284 Offset: 0x209D284
        public ActiveSellCargoOrderState get_State()
        {
            return this.state;
        }

        // RVA: 0x209D28C Offset: 0x209D28C
        public void set_State(ActiveSellCargoOrderState value)
        {
            if (this.state != value) {
                x0 = this;
                x1 = value;
                goto L_209D2A4;
            }
            return;
            L_209D2A4:
            this.state = value;
            if (value != 2) {
                x19 = this;
                goto L_209D30C;
            }
            if (MEM8(this + 0x28) == 1) goto L_209D2D0;
            MEM8(this + 0x28) = 1;
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.ResetTimeoutTime(this);
            L_209D2D0:
            if (this.SellCargoObjective == 0) goto L_209D344;
            if (MEM32(this.SellCargoObjective + 0x58) <= 0) goto L_209D2FC;
            if (MEM64(this + 0x30) == 0) goto L_209D344;
            f0 = (MEM64(MEM64(this + 0x30) + 0x600) + ((int)(MEM32(this.SellCargoObjective + 0x58))));
            goto L_209D304;
            L_209D2FC:
            t1 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTradeOrder.GetTradeCompletionTime(MEM64(this + 0x38), MEM64(this + 0x30));
            f0 = t1;
            L_209D304:
            this.sellExpireTime = f0;
            x1 = this.state;
            L_209D30C:
            if (MEM8(this + 0x28) == (x1 == 0 ? 1 : 0)) goto L_209D338;
            MEM8(this + 0x28) = (x1 == 0 ? 1 : 0);
            if (x1 != 0) goto L_209D338;
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.ResetTimeoutTime(this);
            L_209D338:
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.ResetTargetPosition(this); // tail call
            return;
            L_209D344:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x209D370 Offset: 0x209D370
        public CargoClass get_SellCargoClass()
        {
            return this.sellCargoClass;
        }

        // RVA: 0x209D378 Offset: 0x209D378
        public void set_SellCargoClass(CargoClass value)
        {
            this.sellCargoClass = value;
            IL2CPP_WRITE_BARRIER((this + 0x50), value); // tail call
            return;
        }

        // RVA: 0x209D380 Offset: 0x209D380
        protected override string GetStatusTextInternal(Faction localFaction)
        {
            if ((*(0x3B0B8DB) & 1) != 0) {
                x1 = localFaction;
                x19 = localFaction;
                x20 = this;
                goto L_209D424;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UnitNamer));
            IL2CPP_RUNTIME_CLASS_INIT("Move to {0}" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Transferring cargo to dock" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Sell " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" at " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" to dock" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Transferring " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Looking for buyer" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Looking for buyer of " /* string literal */);
            *(0x3B0B8DB) = 1;
            L_209D424:
            if (this.state == 2) {
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_209D5B8;
            }
            if (this.state == 1) {
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_209D4A8;
            }
            if (this.state != 0) goto L_209D5A0;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = this.sellCargoClass;
                goto L_209D458;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = this.sellCargoClass;
            L_209D458:
            t1 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t1 & 1) == 0) goto L_209D634;
            if (this.sellCargoClass == 0) {
                x0 = this.sellCargoClass;
                goto L_209D6D0;
            }
            t2 = Pixelfactor.IP.Engine.CargoClass.GetShortNameElseLong(this.sellCargoClass);
            return System.String.Concat("Looking for buyer of " /* string literal */, t2); // tail call
            L_209D4A8:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.curTraderTarget;
                goto L_209D4BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.curTraderTarget;
            L_209D4BC:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_209D5A0;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.sellCargoClass;
                goto L_209D4E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.sellCargoClass;
            L_209D4E4:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                x22 = &slot(typeof(Pixelfactor.IP.UnitNamer));
                goto L_209D654;
            }
            if (this.sellCargoClass == 0) {
                x0 = this.sellCargoClass;
                goto L_209D6D0;
            }
            t5 = Pixelfactor.IP.Engine.CargoClass.GetShortNameElseLong(this.sellCargoClass);
            if (MEM64(this + 0x38) == 0) {
                x0 = t5;
                goto L_209D6D0;
            }
            if (this.curTraderTarget == 0) {
                x0 = this.curTraderTarget;
                goto L_209D6D0;
            }
            t6 = Pixelfactor.IP.Engine.CargoTrader.get_Unit(this.curTraderTarget);
            if (MEM32(typeof(Pixelfactor.IP.UnitNamer) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this + 0x38) + 0x20);
                x21 = t5;
                x22 = t6;
                x23 = &slot(" at " /* string literal */);
                x24 = &slot("Sell " /* string literal */);
                goto L_209D558;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UnitNamer));
            x20 = MEM64(MEM64(this + 0x38) + 0x20);
            x21 = t5;
            x22 = t6;
            x23 = &slot(" at " /* string literal */);
            x24 = &slot("Sell " /* string literal */);
            L_209D558:
            t7 = Pixelfactor.IP.UnitNamer.GetFriendlyNameInBracketsAndFactionShortNameAndLastKnownSector(x19, x20, x22, 1, 1);
            return System.String.Concat(MEM64(x24), x21, MEM64(x23), t7); // tail call
            L_209D5A0:
            return Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.GetStatusTextInternal(x20, x21); // tail call
            L_209D5B8:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = MEM64(x20 + 0x50);
                goto L_209D5CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = MEM64(x20 + 0x50);
            L_209D5CC:
            t8 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t8 & 1) == 0) goto L_209D628;
            if (MEM64(x20 + 0x50) == 0) {
                x0 = MEM64(x20 + 0x50);
                goto L_209D6D0;
            }
            t9 = Pixelfactor.IP.Engine.CargoClass.GetShortNameElseLong(MEM64(x20 + 0x50));
            return System.String.Concat("Transferring " /* string literal */, t9, " to dock" /* string literal */); // tail call
            L_209D628:
            x8 = &slot("Transferring cargo to dock" /* string literal */);
            goto L_209D63C;
            L_209D634:
            x8 = &slot("Looking for buyer" /* string literal */);
            L_209D63C:
            return MEM64(x8);
            L_209D654:
            if (MEM64(x20 + 0x38) == 0) goto L_209D6D0;
            if (MEM64(x20 + 0x58) == 0) {
                x0 = MEM64(x20 + 0x58);
                goto L_209D6D0;
            }
            t10 = Pixelfactor.IP.Engine.CargoTrader.get_Unit(MEM64(x20 + 0x58));
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x20 + 0x38) + 0x20);
                x21 = t10;
                x23 = &slot("Move to {0}" /* string literal */);
                goto L_209D690;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(MEM64(x20 + 0x38) + 0x20);
            x21 = t10;
            x23 = &slot("Move to {0}" /* string literal */);
            L_209D690:
            t11 = Pixelfactor.IP.UnitNamer.GetFriendlyNameInBracketsAndFactionShortNameAndLastKnownSector(x19, x20, x21, 1, 1);
            return System.String.Format(MEM64(x23), t11); // tail call
            L_209D6D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x209D6D4 Offset: 0x209D6D4
        public CargoClass FindBestCargoToSell(out float volume)
        {
            MEM32(volume) = -0x40800000;
            if (this.SellCargoObjective == 0) {
                x0 = this;
                x1 = volume;
                goto L_209D748;
            }
            if (MEM8(this.SellCargoObjective + 0x79) == 0) {
                x19 = volume;
                x20 = this;
                goto L_209D710;
            }
            goto L_209D738;
            L_209D710:
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_209D748;
            }
            t1 = Pixelfactor.IP.Engine.Fleet.GetCargoBayClasses(MEM64(this + 0x38));
            if (this.SellCargoObjective == 0) {
                x0 = t1;
                goto L_209D748;
            }
            L_209D738:
            return Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveSellCargoOrder.FindBestCargoToSell(this, t1, MEM8(this.SellCargoObjective + 0x78), 1, volume); // tail call
            L_209D748:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x209D74C Offset: 0x209D74C
        public CargoClass FindBestCargoToSell(IEnumerable<CargoClass> cargos, bool includeEquipment, bool checkFactionWillTrade, out float volume)
        {
            if ((*(0x3B0B8DC) & 1) != 0) {
                x0 = this;
                x1 = cargos;
                x19 = cargos;
                x2 = includeEquipment;
                x20 = volume;
                x21 = checkFactionWillTrade;
                x22 = this;
                x23 = includeEquipment;
                x24 = 0x3b0b000;
                x3 = checkFactionWillTrade;
                x4 = volume;
                goto L_209D7CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<CargoClass>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<CargoClass>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B8DC) = 1;
            x24 = 0x3b0b000;
            L_209D7CC:
            MEM32(volume) = -0x40800000;
            if (cargos == 0) goto L_209DA58;
            if (MEM16(MEM64(cargos) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<CargoClass>);
                goto L_209D810;
            }
            x1 = typeof(System.Collections.Generic.IEnumerable<CargoClass>);
            x10 = (MEM64(MEM64(cargos) + 0xB0) + 8);
            x8 = MEM64(cargos);
            x9 = MEM16(MEM64(cargos) + 0x12A);
            L_209D7F8:
            if (MEM64(x10 - 0x8) == x1) goto L_209D820;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_209D7F8;
            }
            L_209D810:
            il2cpp_helper_0xB00148(cargos);
            goto L_209D82C;
            L_209D820:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_209D82C:
            t1 = INDIRECT_CALL(MEM64(x0))(cargos, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t1;
                x19 = t1;
                x24 = &slot(typeof(System.IDisposable));
                goto L_209DA5C;
            }
            f8 = 0;
            x0 = t1;
            x19 = t1;
            x20 = 0;
            x24 = &slot(typeof(System.IDisposable));
            x25 = &slot(typeof(System.Collections.IEnumerator));
            x26 = &slot(typeof(System.Collections.Generic.IEnumerator<CargoClass>));
            x27 = &slot(typeof(UnityEngine.Object));
            x28 = (includeEquipment & 1);
            L_209D86C:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x25);
                goto L_209D89C;
            }
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_209D884:
            if (MEM64(x10 - 0x8) == x1) goto L_209D8AC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_209D884;
            }
            L_209D89C:
            il2cpp_helper_0xB00148(x19);
            goto L_209D8B8;
            L_209D8AC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_209D8B8:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_209D9C0;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x26);
                goto L_209D8F8;
            }
            x0 = t2;
            x1 = MEM64(x26);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_209D8E0:
            if (MEM64(x10 - 0x8) == x1) goto L_209D908;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_209D8E0;
            }
            L_209D8F8:
            il2cpp_helper_0xB00148(x19);
            goto L_209D914;
            L_209D908:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_209D914:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t3 == 0) {
                x0 = t3;
                goto L_209DA48;
            }
            if (((MEM8(t3 + 0x48) ^ 1) | x28) == 0) {
                x0 = t3;
                goto L_209D86C;
            }
            if ((checkFactionWillTrade & 1) == 0) {
                x23 = t3;
                goto L_209D95C;
            }
            if (MEM64(this + 0x38) == 0) {
                x0 = t3;
                goto L_209DA50;
            }
            if (MEM64(MEM64(this + 0x38) + 0x148) == 0) {
                x0 = MEM64(MEM64(this + 0x38) + 0x148);
                goto L_209DA54;
            }
            t4 = Pixelfactor.IP.Engine.Factions.Faction.WillTradeCargoType(MEM64(MEM64(this + 0x38) + 0x148), t3);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_209D86C;
            }
            x23 = t3;
            L_209D95C:
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_209DA4C;
            }
            t5 = Pixelfactor.IP.Engine.Fleet.GetCargoCount(MEM64(this + 0x38), x23);
            if ((MEM32(x23 + 0x64) * (float)(t5)) <= 0) {
                x0 = t5;
                goto L_209D86C;
            }
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                f9 = (MEM32(x23 + 0x64) * (float)(t5));
                goto L_209D994;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            f9 = (MEM32(x23 + 0x64) * (float)(t5));
            L_209D994:
            t6 = UnityEngine.Object.op_Equality(x20, 0);
            f8 = ((((f9 > f8 ? 1 : 0) | t6) & 1) != 0 ? f9 : f8);
            x0 = t6;
            x20 = ((((f9 > f8 ? 1 : 0) | t6) & 1) != 0 ? x23 : x20);
            goto L_209D86C;
            L_209D9C0:
            x22 = 0;
            L_209D9C4:
            if (x19 == 0) goto L_209DA20;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_209D9F8;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_209D9E0:
            if (MEM64(x10 - 0x8) == x1) goto L_209DA08;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_209D9E0;
            }
            L_209D9F8:
            il2cpp_helper_0xB00148(x19);
            goto L_209DA14;
            L_209DA08:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_209DA14:
            t7 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_209DA20:
            if (x22 != 0) goto L_209DA60;
            return x20;
            L_209DA48:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_209DA4C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_209DA50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_209DA54:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_209DA58:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_209DA5C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_209DA60:
            il2cpp_helper_0xAF5570(x22);
            x20 = 0;
            x21 = x0;
            goto L_209DA9C;
            L_209DA9C:
            if (x1 != 1) goto L_209DAB8;
            t8 = __cxa_begin_catch(x21);
            t9 = __cxa_end_catch(t8);
            x0 = t9;
            x22 = MEM64(t8);
            goto L_209D9C4;
            L_209DAB8:
            if (x19 == 0) {
                x22 = 0;
                goto L_209DB18;
            }
            x22 = 0;
            L_209DAC0:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_209DAF0;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_209DAD8:
            if (MEM64(x10 - 0x8) == x1) goto L_209DB00;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_209DAD8;
            }
            L_209DAF0:
            il2cpp_helper_0xB00148(x19);
            goto L_209DB0C;
            L_209DB00:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_209DB0C:
            t10 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_209DB18:
            if (x22 != 0) goto L_209DB24;
            _Unwind_Resume(x21);
            L_209DB24:
            il2cpp_helper_0xAF5570(x22);
            if (x19 != 0) {
                x21 = x0;
                goto L_209DAC0;
            }
            x21 = x0;
            goto L_209DB18;
        }

        // RVA: 0x209DB3C Offset: 0x209DB3C
        protected override void onInit()
        {
            this.state = 0;
            return;
        }

        // RVA: 0x209DB44 Offset: 0x209DB44
        protected override void tick(float elapsedTime)
        {
            if ((*(0x3B0B8DD) & 1) != 0) {
                x0 = this;
                x1 = elapsedTime;
                x19 = this;
                goto L_209DBD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT("Trying to sell cargo but no longer docked" /* string literal */);
            *(0x3B0B8DD) = 1;
            L_209DBD8:
            local_30 = 0;
            local_38 = 0;
            local_20 = 0;
            local_28 = 0;
            if (this.state == 2) {
                x25 = &slot(typeof(UnityEngine.Object));
                goto L_209DD18;
            }
            if (this.state == 1) {
                x25 = &slot(typeof(UnityEngine.Object));
                goto L_209DCB8;
            }
            if (this.state != 0) goto L_209E068;
            if (MEM64(this + 0x30) == 0) {
                x25 = &slot(typeof(UnityEngine.Object));
                goto L_209E088;
            }
            if (MEM64(MEM64(this + 0x30) + 0x600) <= this.sellExpireTime) goto L_209E068;
            t1 = UnityEngine.Time.get_time();
            if (t1 <= this.nextBuyerFind) goto L_209E068;
            local_3c = 0;
            t2 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveSellCargoOrder.FindBestCargoToSell(this, (sp + 0x3c));
            this.sellCargoClass = t2;
            IL2CPP_WRITE_BARRIER((this + 0x50), t2);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64((this + 0x50));
                x25 = &slot(typeof(UnityEngine.Object));
                goto L_209DC64;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64((this + 0x50));
            x25 = &slot(typeof(UnityEngine.Object));
            L_209DC64:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if (this.SellCargoObjective == 0) {
                x0 = t3;
                goto L_209E088;
            }
            if ((t3 & 1) == 0) {
                x8 = this.SellCargoObjective;
                goto L_209DEE4;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x20 = MEM64(this.SellCargoObjective + 0x60);
                goto L_209DC94;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x20 = MEM64(this.SellCargoObjective + 0x60);
            L_209DC94:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_209DEF0;
            if (this.SellCargoObjective == 0) {
                x0 = t4;
                goto L_209E088;
            }
            x1 = MEM64(this.SellCargoObjective + 0x60);
            goto L_209DF00;
            L_209DCB8:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x20 = this.curTraderTarget;
                goto L_209DCCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x20 = this.curTraderTarget;
            L_209DCCC:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) goto L_209E05C;
            if (this.curTraderTarget == 0) {
                x0 = this.curTraderTarget;
                goto L_209E088;
            }
            t6 = Pixelfactor.IP.Engine.CargoTrader.get_Unit(this.curTraderTarget);
            if (MEM64(this + 0x38) == 0) {
                x0 = t6;
                goto L_209E088;
            }
            t7 = Pixelfactor.IP.Engine.Fleet.AllUnitsAtDock(MEM64(this + 0x38), t6);
            if ((t7 & 1) == 0) goto L_209E068;
            x0 = this;
            x1 = 2;
            goto L_209E064;
            L_209DD18:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x20 = this.curTraderTarget;
                goto L_209DD2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x20 = this.curTraderTarget;
            L_209DD2C:
            t8 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t8 & 1) == 0) goto L_209E05C;
            if (MEM64(this + 0x30) == 0) {
                x0 = t8;
                goto L_209E088;
            }
            if (MEM64(MEM64(this + 0x30) + 0x600) <= this.sellExpireTime) goto L_209E068;
            if (this.curTraderTarget == 0) {
                x0 = this.curTraderTarget;
                goto L_209E088;
            }
            t9 = Pixelfactor.IP.Engine.CargoTrader.get_Unit(this.curTraderTarget);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x20 = t9;
                goto L_209DD80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x20 = t9;
            L_209DD80:
            t10 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t10 & 1) == 0) goto L_209DEB0;
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_209E088;
            }
            t11 = Pixelfactor.IP.Engine.Fleet.GetCargoCount(MEM64(this + 0x38), this.sellCargoClass);
            if (MEM64(this + 0x38) == 0) {
                x0 = t11;
                goto L_209E088;
            }
            t12 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTradeOrder.CanSellCargo(MEM64(MEM64(this + 0x38) + 0x148), this.sellCargoClass, t11, x20, (sp + 0x38), x5);
            if ((t12 & 1) == 0) goto L_209DFC4;
            if (MEM64(this + 0x38) == 0) {
                x0 = t12;
                goto L_209E088;
            }
            if (MEM64(MEM64(this + 0x38) + 0x120) == 0) {
                x0 = MEM64(MEM64(this + 0x38) + 0x120);
                goto L_209E088;
            }
            t13 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(this + 0x38) + 0x120));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t13;
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            x28 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            L_209DE20:
            t14 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t14 & 1) == 0) {
                x0 = t14;
                goto L_209DFE4;
            }
            if (x23 == 0) {
                x0 = t14;
                goto L_209E08C;
            }
            if (MEM32(local_b0 + 0xE0) != 0) {
                x21 = MEM64(x23 + 0x18);
                x22 = this.sellCargoClass;
                goto L_209DE50;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            x21 = MEM64(x23 + 0x18);
            x22 = this.sellCargoClass;
            L_209DE50:
            t15 = Pixelfactor.IP.Engine.UnitExtensions.GetCargoCountOf(x21, x22);
            if ((x27 < t15 ? x27 : t15) < 1) {
                x0 = t15;
                goto L_209DE20;
            }
            if (MEM64(this + 0x38) == 0) {
                x0 = t15;
                x27 = (x27 - (x27 < t15 ? x27 : t15));
                goto L_209E094;
            }
            t16 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.get_CreditsSource(this);
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTradeOrder.SellCargo(MEM64(MEM64(this + 0x38) + 0x148), MEM64(x23 + 0x18), this.sellCargoClass, (x27 < t15 ? x27 : t15), x20, t16);
            x27 = (x27 - (x27 < t15 ? x27 : t15));
            goto L_209DE20;
            L_209DEB0:
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = &slot("Trying to sell cargo but no longer docked" /* string literal */);
                goto L_209DED0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = &slot("Trying to sell cargo but no longer docked" /* string literal */);
            L_209DED0:
            UnityEngine.Debug.LogError(MEM64(x20), this);
            goto L_209E068;
            L_209DEE4:
            if (MEM8(x8 + 0x55) != 0) goto L_209DF94;
            goto L_209DFAC;
            L_209DEF0:
            t17 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveSellCargoOrder.FindBestBuyer(this, this.sellCargoClass);
            x1 = t17;
            L_209DF00:
            this.curTraderTarget = x1;
            IL2CPP_WRITE_BARRIER((this + 0x58), x1);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x20 = this.curTraderTarget;
                goto L_209DF20;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x20 = this.curTraderTarget;
            L_209DF20:
            t18 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t18 & 1) == 0) goto L_209DF60;
            if (this.state == 1) goto L_209DFAC;
            this.state = 1;
            if (MEM8(this + 0x28) == 0) goto L_209DF54;
            MEM8(this + 0x28) = 0;
            L_209DF54:
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.ResetTargetPosition(this);
            goto L_209DFAC;
            L_209DF60:
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_209E088;
            }
            t19 = Pixelfactor.IP.Engine.Fleet.get_IsOwnedByPlayer(MEM64(this + 0x38));
            if ((t19 & 1) != 0) {
                x0 = t19;
                goto L_209DF84;
            }
            Pixelfactor.IP.Engine.Core.FleetExtensions.DumpTradeableCargoOfType(MEM64(this + 0x38), this.sellCargoClass);
            L_209DF84:
            if (this.SellCargoObjective == 0) goto L_209E088;
            if (MEM8(this.SellCargoObjective + 0x54) == 0) goto L_209DFAC;
            L_209DF94:
            t20 = INDIRECT_CALL(MEM64(MEM64(this) + 0x258))(this, 0, MEM64(MEM64(this) + 0x260), x3, x4, x5, x6, x7);
            L_209DFAC:
            t21 = UnityEngine.Time.get_time();
            this.nextBuyerFind = (t21 + ?);
            goto L_209E068;
            L_209DFC4:
            if (MEM8(this + 0x28) == 1) goto L_209E068;
            MEM8(this + 0x28) = 1;
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.ResetTimeoutTime(this);
            goto L_209E068;
            L_209DFE4:
            local_38 = x27;
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_209DFF4:
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_209E088;
            }
            t22 = Pixelfactor.IP.Engine.Fleet.get_LeaderUnit(MEM64(this + 0x38));
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x20 = t22;
                goto L_209E01C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x20 = t22;
            L_209E01C:
            t23 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t23 & 1) == 0) goto L_209E04C;
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_209E088;
            }
            t24 = Pixelfactor.IP.Engine.Fleet.get_LeaderUnit(MEM64(this + 0x38));
            if (t24 == 0) {
                x0 = t24;
                goto L_209E088;
            }
            Pixelfactor.IP.Engine.Unit.TryPlayCargoDoorAudio(t24);
            L_209E04C:
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_209E088;
            }
            Pixelfactor.IP.Engine.Fleet.InvalidateCargoUsageStats(MEM64(this + 0x38));
            L_209E05C:
            x0 = this;
            x1 = 0;
            L_209E064:
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveSellCargoOrder.set_State(this, x1);
            L_209E068:
            return;
            L_209E088:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_209E08C:
            local_38 = x27;
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_209E094:
            local_38 = x27;
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_209E0A0:
            x20 = x0;
            goto L_209E0BC;
            L_209E0BC:
            if (x1 != 1) goto L_209E0EC;
            t25 = __cxa_begin_catch(x20);
            t26 = __cxa_end_catch(t25);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t25) == 0) goto L_209DFF4;
            il2cpp_helper_0xAF5570(MEM64(t25));
            L_209E0EC:
            x21 = 0;
            goto L_209E0F8;
            L_209E0F8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_209E110;
            _Unwind_Resume(x20);
            L_209E110:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x209E674 Offset: 0x209E674
        protected override void onFleetReachedTarget()
        {
            if ((*(0x3B0B8DE) & 1) != 0) {
                x19 = this;
                goto L_209E6A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B8DE) = 1;
            L_209E6A0:
            if (this.state != 1) goto L_209E6F4;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.curTraderTarget;
                goto L_209E6C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.curTraderTarget;
            L_209E6C8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveSellCargoOrder.set_State(this, ((t1 & 1) != 0 ? 2 : 0)); // tail call
            return;
            L_209E6F4:
            return;
        }

        // RVA: 0x209E700 Offset: 0x209E700
        protected override void onFinalizeObjective()
        {
            this.curTraderTarget = 0;
            IL2CPP_WRITE_BARRIER((this + 0x58), 0);
            this.sellCargoClass = 0;
            IL2CPP_WRITE_BARRIER((this + 0x50), 0);
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveSellCargoOrder.set_State(this, 0); // tail call
            return;
        }

        // RVA: 0x209E734 Offset: 0x209E734
        protected override void resetTargetPosition()
        {
            if ((*(0x3B0B8DF) & 1) != 0) {
                x19 = this;
                goto L_209E760;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B8DF) = 1;
            L_209E760:
            if (this.state == 2) {
                x8 = &slot(typeof(UnityEngine.Object));
                goto L_209E77C;
            }
            if (this.state != 1) goto L_209E7D8;
            x8 = &slot(typeof(UnityEngine.Object));
            L_209E77C:
            if (MEM32(MEM64(x8) + 0xE0) != 0) {
                x20 = this.curTraderTarget;
                goto L_209E790;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x8));
            x20 = this.curTraderTarget;
            L_209E790:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_209E7D8;
            if (this.curTraderTarget == 0) {
                x0 = this.curTraderTarget;
                goto L_209E7E4;
            }
            t2 = Pixelfactor.IP.Engine.CargoTrader.get_Unit(this.curTraderTarget);
            if (MEM64(this + 0x38) == 0) {
                x0 = t2;
                goto L_209E7E4;
            }
            Pixelfactor.IP.Engine.Fleet.SetTargetToDock(MEM64(this + 0x38), this, t2); // tail call
            return;
            L_209E7D8:
            return;
            L_209E7E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x209E11C Offset: 0x209E11C
        private CargoTrader FindBestBuyer(CargoClass c)
        {
            if ((*(0x3B0B8E0) & 1) != 0) {
                x1 = c;
                x19 = this;
                x20 = c;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_209E17C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.TradeSearchOperation));
            *(0x3B0B8E0) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_209E17C:
            local_48 = 0;
            local_44 = 0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_209E194;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_209E194:
            t1 = UnityEngine.Object.op_Inequality(c, 0);
            if ((t1 & 1) == 0) {
                x0 = 0;
                goto L_209E2CC;
            }
            local_48 = 0;
            t2 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.GetActualMaxJumpDist(this);
            if (MEM64(this + 0x38) == 0) {
                x0 = t2;
                goto L_209E2F4;
            }
            t3 = Pixelfactor.IP.Engine.Fleet.GetCargoCount(MEM64(this + 0x38), this.sellCargoClass);
            if (MEM64(this + 0x38) == 0) {
                x0 = t3;
                goto L_209E2F4;
            }
            Pixelfactor.IP.Engine.Fleet.GetCachedMinMoveSpeed(MEM64(this + 0x38));
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_209E2F4;
            }
            t4 = Pixelfactor.IP.Engine.Fleet.GetDistanceScorePerMetreTravelled(MEM64(this + 0x38), 0);
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_209E2F4;
            }
            t5 = Pixelfactor.IP.Engine.Fleet.GetHomeSectorOrCurrent(MEM64(this + 0x38));
            if (MEM64(this + 0x38) == 0) {
                x0 = t5;
                goto L_209E2F4;
            }
            t6 = INDIRECT_CALL(MEM64(MEM64(MEM64(this + 0x38)) + 0x1B8))(MEM64(this + 0x38), MEM64(MEM64(MEM64(this + 0x38)) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (this.SellCargoObjective == 0) {
                x0 = t6;
                goto L_209E2F4;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.TradeSearchOperation) + 0xE0) != 0) {
                f10 = f1;
                f11 = f2;
                f12 = MEM32(this.SellCargoObjective + 0x68);
                f8 = t4;
                f9 = f0;
                x19 = this.sellCargoClass;
                x20 = t2;
                x21 = t3;
                x22 = MEM64(this + 0x30);
                x23 = MEM64(MEM64(this + 0x38) + 0x148);
                x24 = t5;
                x25 = MEM64(MEM64(this + 0x38) + 0x20);
                x26 = MEM64(MEM64(this + 0x38) + 0xB0);
                x8 = this.SellCargoObjective;
                x9 = MEM32(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.TradeSearchOperation) + 0xE0);
                goto L_209E274;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.TradeSearchOperation));
            f10 = f1;
            f11 = f2;
            f12 = MEM32(this.SellCargoObjective + 0x68);
            f8 = t4;
            f9 = f0;
            x19 = this.sellCargoClass;
            x20 = t2;
            x21 = t3;
            x22 = MEM64(this + 0x30);
            x23 = MEM64(MEM64(this + 0x38) + 0x148);
            x24 = t5;
            x25 = MEM64(MEM64(this + 0x38) + 0x20);
            x26 = MEM64(MEM64(this + 0x38) + 0xB0);
            L_209E274:
            local_10 = 0;
            local_8 = 0;
            local_28 = (sp + 0x44);
            local_30 = 0;
            local_18 = (sp + 0x4c);
            local_20 = (sp + 0x48);
            local_0 = x26;
            t7 = Pixelfactor.IP.Engine.AI.ActiveOrders.TradeSearchOperation.GetBestSellLocation(x22, x23, x24, x25, x20, x19, x21, 0);
            x0 = t7;
            L_209E2CC:
            return x0;
            L_209E2F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x209E7E8 Offset: 0x209E7E8
        public double get_SellExpireTime()
        {
            return this;
        }

        // RVA: 0x209E7F0 Offset: 0x209E7F0
        public void set_SellExpireTime(double value)
        {
            this.sellExpireTime = f0;
            return;
        }

        // RVA: 0x209E7F8 Offset: 0x209E7F8
        public CargoTrader get_TraderTarget()
        {
            return this.curTraderTarget;
        }

        // RVA: 0x209E800 Offset: 0x209E800
        public void set_TraderTarget(CargoTrader value)
        {
            this.curTraderTarget = value;
            IL2CPP_WRITE_BARRIER((this + 0x58), value); // tail call
            return;
        }

        // RVA: 0x209E808 Offset: 0x209E808
        public override DockedPreference GetPreferToDockWhenIdle()
        {
            return 2;
        }

        // RVA: 0x209E810 Offset: 0x209E810
        public override void OnNpcUnableToDockAtNavpoint(NpcPilot controller, Unit unit, UnableToDockReason unableToDockReason)
        {
            if ((*(0x3B0B8E1) & 1) != 0) {
                x1 = controller;
                x19 = this;
                x2 = unit;
                x20 = unableToDockReason;
                x3 = unableToDockReason;
                goto L_209E858;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT("Fleet {0} refused permission to dock. Invalidating state of ${1}" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Fleet {0} unable to dock as bays full. Invalidating state of ${1}" /* string literal */);
            *(0x3B0B8E1) = 1;
            L_209E858:
            if (this.state == 0) goto L_209E8A0;
            if (unableToDockReason == 2) {
                x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_209E8D0;
            }
            if (unableToDockReason != 1) goto L_209E8A0;
            if (MEM32(typeof(Pixelfactor.IP.LogWrapper) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_209E888;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.LogWrapper));
            x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_209E888:
            t1 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t1 & 1) == 0) goto L_209E934;
            x8 = &slot("Fleet {0} refused permission to dock. Invalidating state of ${1}" /* string literal */);
            goto L_209E8F4;
            L_209E8A0:
            if (MEM8(this + 0x28) != 1) goto L_209E8B8;
            return;
            L_209E8B8:
            MEM8(this + 0x28) = 1;
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.ResetTimeoutTime(this); // tail call
            return;
            L_209E8D0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_209E8E0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_209E8E0:
            t2 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t2 & 1) == 0) goto L_209E934;
            x8 = &slot("Fleet {0} unable to dock as bays full. Invalidating state of ${1}" /* string literal */);
            L_209E8F4:
            t3 = System.String.Format(MEM64(x8), MEM64(this + 0x38), this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t3;
                goto L_209E920;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t3;
            L_209E920:
            Pixelfactor.IP.LogWrapper.Log(x20, this, 1);
            L_209E934:
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveSellCargoOrder.set_State(this, 0); // tail call
            return;
        }

        // RVA: 0x209E948 Offset: 0x209E948
        public override bool RequestUndock(NpcPilot npcPilot)
        {
            return (this.state != 2 ? 1 : 0);
        }

        // RVA: 0x209E958 Offset: 0x209E958
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
