// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ShipCargo
// TypeDefIndex: 1518
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ShipCargo
{
    public class TraderCargoSeeder : MonoBehaviour
    {
        // ---- Fields ----
        public TraderCargoSeederSettings ShipCargoSeederSettings; // 0x18

        // ---- Methods ----

        // RVA: 0x20068C4 Offset: 0x20068C4
        public void SeedLayer(WorldBase world)
        {
            if ((*(0x3B0B42C) & 1) != 0) {
                x1 = world;
                x19 = this;
                x20 = world;
                x22 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_2006994;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT("Spawning fleet cargo..." /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Completed spawning fleet cargo" /* string literal */);
            *(0x3B0B42C) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_2006994:
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_20069B4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_20069B4:
            t1 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_20069EC;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = &slot("Spawning fleet cargo..." /* string literal */);
                goto L_20069D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = &slot("Spawning fleet cargo..." /* string literal */);
            L_20069D8:
            Pixelfactor.IP.LogWrapper.Log(MEM64(x21), this, 1);
            L_20069EC:
            if (world == 0) goto L_2006CC4;
            if (MEM64(world + 0x70) == 0) goto L_2006CC4;
            if (MEM64(MEM64(world + 0x70) + 0x18) == 0) goto L_2006CC4;
            this.ShipCargoSeederSettings = MEM64(MEM64(MEM64(world + 0x70) + 0x18) + 0x110);
            IL2CPP_WRITE_BARRIER((this + 0x18), MEM64(MEM64(MEM64(world + 0x70) + 0x18) + 0x110));
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2006A28;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2006A28:
            if (*(0x3B067FB) != 0) {
                x25 = 0x3b06000;
                goto L_2006A48;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x25 = 0x3b06000;
            L_2006A48:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_2006A5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_2006A5C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2006CC4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458);
                goto L_2006CC4;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458));
            local_40 = local_8;
            local_50 = local_18;
            x0 = t2;
            x23 = 1;
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<Fleet>.Dispose()));
            x27 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            x28 = &slot(methodof(System.Collections.Generic.List<Fleet>.GetEnumerator()));
            L_2006AB8:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_2006BF8;
            }
            if (x21 == 0) {
                x0 = t3;
                goto L_2006CB4;
            }
            t4 = Pixelfactor.IP.Engine.Factions.Faction.get_IsAIFactionType(x21);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_2006AB8;
            }
            if (MEM64(x21 + 0x1A8) == 0) {
                x0 = MEM64(x21 + 0x1A8);
                goto L_2006CB8;
            }
            t5 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(x21 + 0x1A8));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t5;
            L_2006B04:
            t6 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_2006B84;
            }
            if (x21 == 0) {
                x0 = t6;
                goto L_2006BAC;
            }
            if (MEM8(x21 + 0xB8) != 0) {
                x0 = t6;
                goto L_2006B04;
            }
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_2006B34;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_2006B34:
            if (MEM8(x25 + 0x7FB) != 0) goto L_2006B48;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x25 + 0x7FB) = x23;
            L_2006B48:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_2006B5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_2006B5C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2006BB4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x440) == 0) goto L_2006BBC;
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ShipCargo.TraderCargoSeeder.TrySpawnFleetWithRandomCargoOnNewGame(this, x21, x2);
            goto L_2006B04;
            L_2006B84:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (0 != 0) {
                x21 = 0;
                goto L_2006CBC;
            }
            if (3 == 3) goto L_2006AB8;
            if (3 == 0) goto L_2006AB8;
            goto L_2006C58;
            L_2006BAC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2006CB4;
            L_2006BB4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2006CB4;
            L_2006BBC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2006CB4;
            L_2006BF8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            L_2006C0C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_2006C1C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_2006C1C:
            t7 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t7 & 1) == 0) goto L_2006C6C;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_2006C38;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_2006C38:
            Pixelfactor.IP.LogWrapper.Log("Completed spawning fleet cargo" /* string literal */, this, 1);
            goto L_2006C6C;
            L_2006C58:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            L_2006C6C:
            return;
            L_2006CB4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2006CB8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2006CBC:
            il2cpp_helper_0xAF5570(x21);
            L_2006CC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2006CEC;
            L_2006CEC:
            if (x1 != 1) {
                x20 = x0;
                goto L_2006D28;
            }
            t8 = __cxa_begin_catch(x0);
            t9 = __cxa_end_catch(t8);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t8) == 0) goto L_2006C0C;
            il2cpp_helper_0xAF5570(MEM64(t8));
            x20 = x0;
            L_2006D28:
            x21 = 0;
            goto L_2006D34;
            L_2006D34:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x21 != 0) goto L_2006D54;
            _Unwind_Resume(x20);
            L_2006D54:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2006D60 Offset: 0x2006D60
        public void TrySpawnFleetWithRandomCargoOnNewGame(Fleet fleet, float probabilityOfCargo)
        {
            if ((*(0x3B0B42D) & 1) != 0) {
                f8 = f0;
                x0 = this;
                x1 = fleet;
                x19 = this;
                x2 = probabilityOfCargo;
                x20 = 0x3b0b000;
                x21 = fleet;
                goto L_2006E00;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveAutonomousTradeOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.ActiveOrders.CompositeTradeSearchOperation));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.TradeSearchOperation));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.ActiveOrders.TradeSearchOptions));
            *(0x3B0B42D) = 1;
            f8 = f0;
            x20 = 0x3b0b000;
            L_2006E00:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (fleet == 0) goto L_20071E8;
            if (MEM64(fleet + 0x110) == 0) goto L_20071C4;
            if (MEM8(MEM64(MEM64(fleet + 0x110)) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveAutonomousTradeOrder) + 0x12C)) goto L_20071C4;
            if (MEM64((MEM64(MEM64(MEM64(fleet + 0x110)) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveAutonomousTradeOrder) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveAutonomousTradeOrder)) goto L_20071C4;
            if ((MEM64((MEM64(MEM64(MEM64(fleet + 0x110)) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveAutonomousTradeOrder) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveAutonomousTradeOrder) ? MEM64(fleet + 0x110) : 0) == 0) {
                x20 = (MEM64((MEM64(MEM64(MEM64(fleet + 0x110)) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveAutonomousTradeOrder) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveAutonomousTradeOrder) ? MEM64(fleet + 0x110) : 0);
                goto L_20071E8;
            }
            if (MEM64((MEM64((MEM64(MEM64(MEM64(fleet + 0x110)) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveAutonomousTradeOrder) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveAutonomousTradeOrder) ? MEM64(fleet + 0x110) : 0) + 0x68) != 0) {
                x20 = (MEM64((MEM64(MEM64(MEM64(fleet + 0x110)) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveAutonomousTradeOrder) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveAutonomousTradeOrder) ? MEM64(fleet + 0x110) : 0);
                goto L_2006EE4;
            }
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.Fleets.ActiveOrders.CompositeTradeSearchOperation));
            if (x0 == 0) {
                x20 = (MEM64((MEM64(MEM64(MEM64(fleet + 0x110)) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveAutonomousTradeOrder) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveAutonomousTradeOrder) ? MEM64(fleet + 0x110) : 0);
                goto L_20071E8;
            }
            Pixelfactor.IP.Engine.Fleets.ActiveOrders.CompositeTradeSearchOperation.ctor(x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.Fleets.ActiveOrders.TradeSearchOptions));
            if (x0 == 0) {
                x20 = (MEM64((MEM64(MEM64(MEM64(fleet + 0x110)) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveAutonomousTradeOrder) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveAutonomousTradeOrder) ? MEM64(fleet + 0x110) : 0);
                x23 = &slot(typeof(Pixelfactor.IP.Engine.Fleets.ActiveOrders.TradeSearchOptions));
                goto L_20071E8;
            }
            Pixelfactor.IP.Engine.Fleets.ActiveOrders.TradeSearchOptions.ctor(x0);
            MEM16(x0 + 0x10) = 1;
            MEM64(x0 + 0x38) = x0;
            IL2CPP_WRITE_BARRIER((x0 + 0x38), x0);
            Pixelfactor.IP.Engine.Fleets.ActiveOrders.CompositeTradeSearchOperation.Initialise(x0, (MEM64((MEM64(MEM64(MEM64(fleet + 0x110)) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveAutonomousTradeOrder) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveAutonomousTradeOrder) ? MEM64(fleet + 0x110) : 0));
            Pixelfactor.IP.Engine.Fleets.ActiveOrders.CompositeTradeSearchOperation.ProcessUntilCompletion(x0);
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTradeOrder.set_TradeRoute((MEM64((MEM64(MEM64(MEM64(fleet + 0x110)) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveAutonomousTradeOrder) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveAutonomousTradeOrder) ? MEM64(fleet + 0x110) : 0), MEM64(x0 + 0x18));
            if (MEM64((MEM64((MEM64(MEM64(MEM64(fleet + 0x110)) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveAutonomousTradeOrder) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveAutonomousTradeOrder) ? MEM64(fleet + 0x110) : 0) + 0x68) == 0) goto L_20071C4;
            x20 = (MEM64((MEM64(MEM64(MEM64(fleet + 0x110)) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveAutonomousTradeOrder) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveAutonomousTradeOrder) ? MEM64(fleet + 0x110) : 0);
            x23 = x0;
            L_2006EE4:
            t1 = UnityEngine.Random.get_value();
            if (t1 >= 0) goto L_20071C4;
            if (MEM64(x20 + 0x68) == 0) goto L_20071E8;
            if (MEM64(MEM64(x20 + 0x68) + 0x10) == 0) {
                x0 = MEM64(MEM64(x20 + 0x68) + 0x10);
                goto L_20071E8;
            }
            t2 = Pixelfactor.IP.Engine.CargoTrader.get_Unit(MEM64(MEM64(x20 + 0x68) + 0x10));
            if (t2 == 0) {
                x0 = t2;
                goto L_20071E8;
            }
            t3 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(t2);
            t4 = Pixelfactor.IP.Engine.Fleet.GetFreeCargoSpace(fleet);
            if (MEM64(x20 + 0x68) == 0) goto L_20071E8;
            if (t3 == 0) goto L_20071E8;
            t5 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.GetCountOf(t3, MEM64(MEM64(x20 + 0x68) + 0x20));
            if (MEM64(x20 + 0x68) == 0) {
                x0 = t5;
                goto L_20071E8;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.TradeSearchOperation) + 0xE0) != 0) {
                f8 = t4;
                x22 = t5;
                x23 = MEM64(MEM64(x20 + 0x68) + 0x20);
                goto L_2006F70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.TradeSearchOperation));
            f8 = t4;
            x22 = t5;
            x23 = MEM64(MEM64(x20 + 0x68) + 0x20);
            L_2006F70:
            t6 = Pixelfactor.IP.Engine.AI.ActiveOrders.TradeSearchOperation.GetMaxPurchasable(x23, x22, 0);
            if (MEM64(fleet + 0x138) == 0) {
                x0 = t6;
                goto L_20071E8;
            }
            if (MEM64(MEM64(fleet + 0x138) + 0x440) == 0) {
                x0 = t6;
                goto L_20071E8;
            }
            t7 = UnityEngine.Random.get_value();
            if (*(0x3B06C10) != 0) {
                f10 = (float)(t6);
                f9 = (MEM32(MEM64(MEM64(fleet + 0x138) + 0x440) + 0xBC) + ((MEM32(MEM64(MEM64(fleet + 0x138) + 0x440) + 0xB8) - MEM32(MEM64(MEM64(fleet + 0x138) + 0x440) + 0xBC)) * (t7 >= 0 ? min(t7, ?) : 0)));
                goto L_2006FE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06C10) = 1;
            f10 = (float)(t6);
            f9 = (MEM32(MEM64(MEM64(fleet + 0x138) + 0x440) + 0xBC) + ((MEM32(MEM64(MEM64(fleet + 0x138) + 0x440) + 0xB8) - MEM32(MEM64(MEM64(fleet + 0x138) + 0x440) + 0xBC)) * (t7 >= 0 ? min(t7, ?) : 0)));
            L_2006FE8:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f10 = (f9 * f10);
                x0 = typeof(System.Math);
                goto L_2007004;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f10 = (f9 * f10);
            L_2007004:
            modf((sp + 8));
            if (f10 >= 0) {
                f9 = ((int)(f10));
                goto L_2007034;
            }
            if (f0 != ?) {
                f1 = ?;
                f9 = ((int)(f10));
                goto L_200705C;
            }
            f0 = local_8;
            f1 = ?;
            goto L_2007048;
            L_2007034:
            if (f0 != ?) {
                f1 = ?;
                goto L_2007068;
            }
            f0 = local_8;
            f1 = ?;
            L_2007048:
            f0 = ((((int)(f0)) & 1) == 0 ? f0 : (f0 + f1));
            goto L_2007070;
            L_200705C:
            f0 = ((int)((f9 + f1)));
            goto L_2007070;
            L_2007068:
            f0 = ((int)((f9 + f1)));
            L_2007070:
            if ((f0 == 0x7ff0000000000000 ? -0x80000000 : ((int)(f0))) < 1) goto L_20071C4;
            if (MEM64(fleet + 0x120) == 0) {
                x0 = MEM64(fleet + 0x120);
                x23 = (f0 == 0x7ff0000000000000 ? -0x80000000 : ((int)(f0)));
                goto L_20071E8;
            }
            t8 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(fleet + 0x120));
            local_20 = local_8;
            local_30 = local_18;
            f9 = (float)((f0 == 0x7ff0000000000000 ? -0x80000000 : ((int)(f0))));
            x0 = t8;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            x23 = (f0 == 0x7ff0000000000000 ? -0x80000000 : ((int)(f0)));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            x25 = 0x7f800000;
            x26 = -0x80000000;
            L_20070D8:
            t9 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t9 & 1) == 0) {
                x0 = t9;
                goto L_2007154;
            }
            if (fleet == 0) {
                x0 = t9;
                goto L_20071F4;
            }
            if (MEM64(fleet + 0x18) == 0) {
                x0 = MEM64(fleet + 0x18);
                goto L_20071F8;
            }
            t10 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(MEM64(fleet + 0x18));
            if (t10 == 0) {
                x0 = t10;
                goto L_20071EC;
            }
            t11 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.get_FreeSpace(t10);
            if (MEM64(fleet + 0x18) == 0) {
                x0 = MEM64(fleet + 0x18);
                goto L_20071FC;
            }
            t12 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(MEM64(fleet + 0x18));
            if (MEM64(x20 + 0x68) == 0) {
                x0 = t12;
                goto L_20071F0;
            }
            if (t12 == 0) {
                x0 = t12;
                goto L_2007200;
            }
            t13 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.AddToCargoIfFits(t12, MEM64(MEM64(x20 + 0x68) + 0x20), (((t11 / f8) * f9) == x25 ? x26 : ((int)(((t11 / f8) * f9)))));
            x0 = t13;
            goto L_20070D8;
            L_2007154:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_2007160:
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTradeOrder.set_CurrentState(x20, 3);
            if (this.ShipCargoSeederSettings == 0) goto L_20071E8;
            if (MEM8(this.ShipCargoSeederSettings + 0x18) == 0) goto L_20071C4;
            if (MEM64(x20 + 0x68) == 0) goto L_20071E8;
            if (MEM64(MEM64(x20 + 0x68) + 0x10) == 0) {
                x0 = MEM64(MEM64(x20 + 0x68) + 0x10);
                goto L_20071E8;
            }
            t14 = Pixelfactor.IP.Engine.CargoTrader.get_Unit(MEM64(MEM64(x20 + 0x68) + 0x10));
            if (t14 == 0) {
                x0 = t14;
                goto L_20071E8;
            }
            t15 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(t14);
            if (MEM64(x20 + 0x68) == 0) {
                x0 = t15;
                goto L_20071E8;
            }
            if (t15 == 0) {
                x0 = t15;
                goto L_20071E8;
            }
            Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.AddToCargo(t15, MEM64(MEM64(x20 + 0x68) + 0x20), (-x23), 0);
            L_20071C4:
            return;
            L_20071E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20071EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20071F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20071F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20071F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20071FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2007200:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_200722C;
            L_200722C:
            if (x1 != 1) {
                x21 = x0;
                goto L_2007268;
            }
            t16 = __cxa_begin_catch(x0);
            t17 = __cxa_end_catch(t16);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t16) == 0) goto L_2007160;
            il2cpp_helper_0xAF5570(MEM64(t16));
            x21 = x0;
            L_2007268:
            x22 = 0;
            goto L_2007274;
            L_2007274:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x22 != 0) goto L_2007294;
            _Unwind_Resume(x21);
            L_2007294:
            il2cpp_helper_0xAF5570(x22);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20072A0 Offset: 0x20072A0
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
