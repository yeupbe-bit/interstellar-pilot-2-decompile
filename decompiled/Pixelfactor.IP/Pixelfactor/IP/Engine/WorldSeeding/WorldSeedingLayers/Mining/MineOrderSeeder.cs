// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.Mining
// TypeDefIndex: 1536
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.Mining
{
    public class MineOrderSeeder : MonoBehaviour
    {
        // ---- Fields ----
        public MineOrderSeederSettings MineOrderSeederSettings; // 0x18

        // ---- Methods ----

        // RVA: 0x200A8E8 Offset: 0x200A8E8
        public void SeedLayer(WorldBase world)
        {
            if ((*(0x3B0B444) & 1) != 0) {
                x1 = world;
                x19 = this;
                x20 = world;
                x22 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_200A9B8;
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
            IL2CPP_RUNTIME_CLASS_INIT("Randomizing miners..." /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Completed spawning fleet cargo" /* string literal */);
            *(0x3B0B444) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_200A9B8:
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_200A9D8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_200A9D8:
            t1 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_200AA10;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = &slot("Randomizing miners..." /* string literal */);
                goto L_200A9FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = &slot("Randomizing miners..." /* string literal */);
            L_200A9FC:
            Pixelfactor.IP.LogWrapper.Log(MEM64(x21), this, 1);
            L_200AA10:
            if (world == 0) goto L_200ACE4;
            if (MEM64(world + 0x70) == 0) goto L_200ACE4;
            if (MEM64(MEM64(world + 0x70) + 0x18) == 0) goto L_200ACE4;
            this.MineOrderSeederSettings = MEM64(MEM64(MEM64(world + 0x70) + 0x18) + 0x40);
            IL2CPP_WRITE_BARRIER((this + 0x18), MEM64(MEM64(MEM64(world + 0x70) + 0x18) + 0x40));
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_200AA4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_200AA4C:
            if (*(0x3B067FB) != 0) {
                x25 = 0x3b06000;
                goto L_200AA6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x25 = 0x3b06000;
            L_200AA6C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_200AA80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_200AA80:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_200ACE4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458);
                goto L_200ACE4;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458));
            local_40 = local_8;
            local_50 = local_18;
            x0 = t2;
            x23 = 1;
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<Fleet>.Dispose()));
            x27 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            x28 = &slot(methodof(System.Collections.Generic.List<Fleet>.GetEnumerator()));
            L_200AADC:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_200AC18;
            }
            if (x21 == 0) {
                x0 = t3;
                goto L_200ACD4;
            }
            t4 = Pixelfactor.IP.Engine.Factions.Faction.get_IsAIFactionType(x21);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_200AADC;
            }
            if (MEM64(x21 + 0x1A8) == 0) {
                x0 = MEM64(x21 + 0x1A8);
                goto L_200ACD8;
            }
            t5 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(x21 + 0x1A8));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t5;
            L_200AB28:
            t6 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_200ABA4;
            }
            if (x21 == 0) {
                x0 = t6;
                goto L_200ABCC;
            }
            if (MEM8(x21 + 0xB8) != 0) {
                x0 = t6;
                goto L_200AB28;
            }
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_200AB58;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_200AB58:
            if (MEM8(x25 + 0x7FB) != 0) goto L_200AB6C;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x25 + 0x7FB) = x23;
            L_200AB6C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_200AB80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_200AB80:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_200ABD4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x440) == 0) goto L_200ABDC;
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.Mining.MineOrderSeeder.TrySpawnFleetWithRandomCargoOnNewGame(this, x21, x2);
            goto L_200AB28;
            L_200ABA4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (0 != 0) {
                x21 = 0;
                goto L_200ACDC;
            }
            if (3 == 3) goto L_200AADC;
            if (3 == 0) goto L_200AADC;
            goto L_200AC78;
            L_200ABCC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_200ACD4;
            L_200ABD4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_200ACD4;
            L_200ABDC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_200ACD4;
            L_200AC18:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            L_200AC2C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_200AC3C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_200AC3C:
            t7 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t7 & 1) == 0) goto L_200AC8C;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_200AC58;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_200AC58:
            Pixelfactor.IP.LogWrapper.Log("Completed spawning fleet cargo" /* string literal */, this, 1);
            goto L_200AC8C;
            L_200AC78:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            L_200AC8C:
            return;
            L_200ACD4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_200ACD8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_200ACDC:
            il2cpp_helper_0xAF5570(x21);
            L_200ACE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_200AD0C;
            L_200AD0C:
            if (x1 != 1) {
                x20 = x0;
                goto L_200AD48;
            }
            t8 = __cxa_begin_catch(x0);
            t9 = __cxa_end_catch(t8);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t8) == 0) goto L_200AC2C;
            il2cpp_helper_0xAF5570(MEM64(t8));
            x20 = x0;
            L_200AD48:
            x21 = 0;
            goto L_200AD54;
            L_200AD54:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x21 != 0) goto L_200AD74;
            _Unwind_Resume(x20);
            L_200AD74:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x200AD80 Offset: 0x200AD80
        public void TrySpawnFleetWithRandomCargoOnNewGame(Fleet fleet, float probabilityOfCargo)
        {
            if ((*(0x3B0B445) & 1) != 0) {
                x0 = this;
                x1 = fleet;
                x19 = fleet;
                x2 = probabilityOfCargo;
                x20 = this;
                goto L_200ADD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveMineOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.ActiveOrders.MineSearchOperation));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B445) = 1;
            L_200ADD8:
            if (fleet == 0) goto L_200AFB0;
            if (MEM64(fleet + 0x110) == 0) goto L_200AF6C;
            if (MEM8(MEM64(MEM64(fleet + 0x110)) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveMineOrder) + 0x12C)) goto L_200AF6C;
            if (MEM64((MEM64(MEM64(MEM64(fleet + 0x110)) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveMineOrder) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveMineOrder)) goto L_200AF6C;
            if ((MEM64((MEM64(MEM64(MEM64(fleet + 0x110)) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveMineOrder) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveMineOrder) ? MEM64(fleet + 0x110) : 0) == 0) goto L_200AFB0;
            if (MEM64((MEM64((MEM64(MEM64(MEM64(fleet + 0x110)) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveMineOrder) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveMineOrder) ? MEM64(fleet + 0x110) : 0) + 0x58) == 0) goto L_200AFB0;
            t1 = Pixelfactor.IP.Engine.Fleets.ActiveObjectives.CollectCargoHelper.CheckFullCargoBay(fleet, 0);
            if ((t1 & 1) != 0) goto L_200AF6C;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.Fleets.ActiveOrders.MineSearchOperation));
            if (x0 == 0) goto L_200AFB0;
            Pixelfactor.IP.Engine.Fleets.ActiveOrders.MineSearchOperation.ctor(x0);
            t2 = INDIRECT_CALL(MEM64(MEM64(fleet) + 0x1B8))(fleet, MEM64(MEM64(fleet) + 0x1C0), x2, x3, x4, x5, x6, x7);
            t3 = Pixelfactor.IP.Engine.Fleet.get_IsHomeBaseValid(fleet);
            if ((t3 & 1) == 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                x21 = (MEM64((MEM64(MEM64(MEM64(fleet + 0x110)) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveMineOrder) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveMineOrder) ? MEM64(fleet + 0x110) : 0);
                x22 = x0;
                x23 = MEM64(fleet + 0x20);
                x25 = &slot(typeof(UnityEngine.Object));
                goto L_200AEBC;
            }
            t4 = Pixelfactor.IP.Engine.Fleet.get_HomeSector(fleet);
            Pixelfactor.IP.Engine.Fleet.get_HomeSectorPosition(fleet);
            f10 = f2;
            f8 = f0;
            f9 = f1;
            x21 = (MEM64((MEM64(MEM64(MEM64(fleet + 0x110)) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveMineOrder) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveMineOrder) ? MEM64(fleet + 0x110) : 0);
            x22 = x0;
            x23 = t4;
            x25 = &slot(typeof(UnityEngine.Object));
            L_200AEBC:
            t5 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.GetActualMaxJumpDist(x21);
            Pixelfactor.IP.Engine.Fleets.ActiveOrders.MineSearchOperation.InitialiseAndStartSearch(x22, x23, MEM64(fleet + 0x148), t5, 0);
            Pixelfactor.IP.Engine.Fleets.ActiveOrders.MineSearchOperation.ProcessUntilCompletion(x22);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x23 = MEM64(x22 + 0x20);
                goto L_200AF10;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x23 = MEM64(x22 + 0x20);
            L_200AF10:
            t6 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t6 & 1) == 0) goto L_200AF6C;
            t7 = UnityEngine.Random.get_value();
            if (this.MineOrderSeederSettings == 0) goto L_200AFB0;
            if (t7 >= 0) {
                x3 = MEM64(x22 + 0x20);
                goto L_200AF88;
            }
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.Mining.MineOrderSeeder.SpawnFleetWithMinedCargo(this, x21, fleet, MEM64(x22 + 0x20)); // tail call
            return;
            L_200AF6C:
            return;
            L_200AF88:
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveMineOrder.ChangeMineTarget(x21, x3); // tail call
            return;
            L_200AFB0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x200B72C Offset: 0x200B72C
        private void SpawnFleetTargettingAsteroid(ActiveMineOrder activeMineOrder, Fleet fleet, Unit asteroid)
        {
            if (activeMineOrder == 0) {
                x0 = this;
                x1 = activeMineOrder;
                x2 = fleet;
                x3 = asteroid;
                goto L_200B740;
            }
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveMineOrder.ChangeMineTarget(activeMineOrder, asteroid); // tail call
            return;
            L_200B740:
            local_-10 = x30;
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x200AFB4 Offset: 0x200AFB4
        private void SpawnFleetWithMinedCargo(ActiveMineOrder activeMineOrder, Fleet fleet, Unit asteroid)
        {
            local_18 = activeMineOrder;
            if ((*(0x3B0B446) & 1) != 0) {
                x0 = this;
                x1 = activeMineOrder;
                x2 = fleet;
                x21 = asteroid;
                x22 = this;
                x26 = fleet;
                x3 = asteroid;
                goto L_200B0D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Sum<AsteroidYieldItem>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<AsteroidYieldItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<AsteroidYieldItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<AsteroidYieldItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<AsteroidYieldItem, float>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AsteroidYieldItem>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FleetOrder>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AsteroidYieldItem>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FleetOrder>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.SellCargoOrder));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.Mining.MineOrderSeeder.<>c.<SpawnFleetWithMinedCargo>b__4_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.Mining.MineOrderSeeder.<>c));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0B446) = 1;
            L_200B0D8:
            local_68 = 0;
            local_70 = 0;
            local_60 = 0;
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            if (asteroid == 0) goto L_200B5B0;
            if (MEM64(asteroid + 0x78) == 0) goto L_200B5B0;
            if (MEM64(MEM64(asteroid + 0x78) + 0x20) == 0) goto L_200B5B0;
            if (MEM64(MEM64(MEM64(asteroid + 0x78) + 0x20) + 0x48) == 0) {
                x23 = MEM64(MEM64(MEM64(asteroid + 0x78) + 0x20) + 0x48);
                goto L_200B5B0;
            }
            if (MEM32(MEM64(MEM64(MEM64(asteroid + 0x78) + 0x20) + 0x48) + 0x18) == 0) goto L_200B550;
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.Mining.MineOrderSeeder.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.Mining.MineOrderSeeder.<>c);
                x19 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.Mining.MineOrderSeeder.<>c));
                x23 = MEM64(MEM64(MEM64(asteroid + 0x78) + 0x20) + 0x48);
                goto L_200B128;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.Mining.MineOrderSeeder.<>c));
            x0 = typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.Mining.MineOrderSeeder.<>c);
            x19 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.Mining.MineOrderSeeder.<>c));
            x23 = MEM64(MEM64(MEM64(asteroid + 0x78) + 0x20) + 0x48);
            L_200B128:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x24 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_200B190;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x20 = &slot(typeof(System.Func<AsteroidYieldItem, float>));
                goto L_200B14C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x19);
            x20 = &slot(typeof(System.Func<AsteroidYieldItem, float>));
            L_200B14C:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_200B5B0;
            System.Func<object, float>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.Mining.MineOrderSeeder.<>c.<SpawnFleetWithMinedCargo>b__4_0()));
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0x8), x0);
            x24 = x0;
            L_200B190:
            t1 = System.Linq.Enumerable.Sum<object>(x23, x24);
            if (fleet == 0) goto L_200B5B0;
            local_20 = fleet;
            if (MEM64(fleet + 0x128) == 0) {
                x0 = MEM64(fleet + 0x128);
                goto L_200B5B0;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(fleet + 0x128));
            local_60 = local_28;
            local_70 = local_38;
            f10 = ?;
            f8 = t1;
            x0 = t2;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<AsteroidYieldItem>.MoveNext()));
            x24 = &slot(methodof(System.Collections.Generic.List<AsteroidYieldItem>.GetEnumerator()));
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<AsteroidYieldItem>.Dispose()));
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.MoveNext()));
            x27 = -0x80000000;
            x28 = 0x7f800000;
            L_200B214:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x60));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_200B370;
            }
            if (x19 == 0) {
                x0 = t3;
                goto L_200B5A4;
            }
            if (MEM32(local_b0 + 0xE0) != 0) {
                x23 = MEM64(x19 + 0xC8);
                goto L_200B240;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            x23 = MEM64(x19 + 0xC8);
            L_200B240:
            t4 = UnityEngine.Object.op_Equality(x23, 0);
            if ((t4 & 1) != 0) {
                x0 = t4;
                goto L_200B214;
            }
            if (this.MineOrderSeederSettings == 0) {
                x0 = t4;
                goto L_200B5AC;
            }
            t5 = UnityEngine.Random.Range(0, x1);
            if (MEM64(x19 + 0xC8) == 0) {
                x0 = MEM64(x19 + 0xC8);
                goto L_200B5A8;
            }
            t6 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.get_FreeSpace(MEM64(x19 + 0xC8));
            if ((t5 * t6) < 0) goto L_200B214;
            if (MEM64(asteroid + 0x78) == 0) goto L_200B5B4;
            if (MEM64(MEM64(asteroid + 0x78) + 0x20) == 0) goto L_200B5BC;
            if (MEM64(MEM64(MEM64(asteroid + 0x78) + 0x20) + 0x48) == 0) {
                x0 = MEM64(MEM64(MEM64(asteroid + 0x78) + 0x20) + 0x48);
                goto L_200B5B8;
            }
            t7 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(asteroid + 0x78) + 0x20) + 0x48));
            local_40 = local_28;
            local_50 = local_38;
            f9 = (t5 * t6);
            x0 = t7;
            L_200B2BC:
            t8 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_200B318;
            }
            if (local_38 == 0) {
                x0 = t8;
                goto L_200B330;
            }
            if (MEM64(local_38 + 0x10) == 0) {
                x0 = t8;
                x1 = MEM64(local_38 + 0x10);
                goto L_200B338;
            }
            if (MEM64(x19 + 0xC8) == 0) {
                x0 = MEM64(x19 + 0xC8);
                x1 = MEM64(local_38 + 0x10);
                goto L_200B340;
            }
            t9 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.AddToCargo(MEM64(x19 + 0xC8), MEM64(local_38 + 0x10), (((f9 * (MEM32(local_38 + 0x18) / f8)) / MEM32(MEM64(local_38 + 0x10) + 0x64)) == x28 ? x27 : ((int)(((f9 * (MEM32(local_38 + 0x18) / f8)) / MEM32(MEM64(local_38 + 0x10) + 0x64))))), 1);
            x0 = t9;
            goto L_200B2BC;
            L_200B318:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (0 == 0) {
                x23 = 0;
                goto L_200B214;
            }
            x23 = 0;
            goto L_200B5C0;
            L_200B330:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_200B5A4;
            L_200B338:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_200B5A4;
            L_200B340:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_200B5A4;
            L_200B370:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x60));
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.Dispose()));
            L_200B384:
            if (MEM64(x19 + 0x180) == 0) goto L_200B5B0;
            if (MEM32(MEM64(x19 + 0x180) + 0x18) <= 0) goto L_200B550;
            t10 = System.Collections.Generic.List<object>.get_Item(MEM64(x19 + 0x180), 0);
            if (t10 == 0) goto L_200B550;
            if (MEM8(MEM64(t10) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.SellCargoOrder) + 0x12C)) goto L_200B550;
            if (MEM64((MEM64(MEM64(t10) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.SellCargoOrder) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.SellCargoOrder)) goto L_200B550;
            if (MEM64(x19 + 0x128) == 0) {
                x0 = MEM64(x19 + 0x128);
                goto L_200B5B0;
            }
            t11 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(x19 + 0x128));
            local_60 = local_28;
            local_70 = local_38;
            x0 = t11;
            x25 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_200B420:
            t12 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x60));
            if ((t12 & 1) == 0) {
                x0 = t12;
                goto L_200B51C;
            }
            if (this == 0) {
                x0 = t12;
                goto L_200B5C8;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x23 = MEM64(this + 0x188);
                goto L_200B44C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x23 = MEM64(this + 0x188);
            L_200B44C:
            Pixelfactor.IP.Engine.UnitExtensions.UndockIfDocked(x23);
            if (MEM64(this + 0x188) == 0) {
                x0 = MEM64(this + 0x188);
                goto L_200B5CC;
            }
            Pixelfactor.IP.Engine.SectorObject.set_Sector(MEM64(this + 0x188), MEM64(asteroid + 0x20));
            if (MEM64(this + 0x188) == 0) {
                x0 = MEM64(this + 0x188);
                goto L_200B5D0;
            }
            t13 = UnityEngine.Component.get_transform(MEM64(this + 0x188));
            t14 = INDIRECT_CALL(MEM64(MEM64(asteroid) + 0x1B8))(asteroid, MEM64(MEM64(asteroid) + 0x1C0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.Geometry.RandomXZUnitVector();
            t15 = UnityEngine.Random.Range(0x64, 0x12c);
            t16 = Pixelfactor.IP.Engine.UnitComponentHolder.get_PilotNpc(this);
            t17 = Pixelfactor.IP.Engine.Fleet.GetLocalFormationPositionForPilot(x19, t16);
            if (t13 == 0) {
                x0 = t17;
                x23 = t13;
                goto L_200B5D4;
            }
            UnityEngine.Transform.set_localPosition(t13, 0);
            x23 = t13;
            goto L_200B420;
            L_200B51C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x60));
            L_200B528:
            if (activeMineOrder == 0) {
                x0 = activeMineOrder;
                goto L_200B5B0;
            }
            t18 = INDIRECT_CALL(MEM64(MEM64(activeMineOrder) + 0x258))(activeMineOrder, 1, MEM64(MEM64(activeMineOrder) + 0x260), x3, x4, x5, x6, x7);
            Pixelfactor.IP.Engine.Fleet.AssignNextOrderIfNoCurrentOrder(x19);
            L_200B550:
            return;
            L_200B5A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_200B5A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_200B5AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_200B5B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_200B5B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_200B5B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_200B5BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_200B5C0:
            il2cpp_helper_0xAF5570(x23);
            L_200B5C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_200B5CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_200B5D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_200B5D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_200B634;
            L_200B634:
            if (x1 != 1) {
                x22 = x0;
                goto L_200B674;
            }
            t19 = __cxa_begin_catch(x0);
            t20 = __cxa_end_catch(t19);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x60));
            if (MEM64(t19) == 0) goto L_200B528;
            il2cpp_helper_0xAF5570(MEM64(t19));
            x22 = x0;
            L_200B674:
            x21 = 0;
            goto L_200B680;
            L_200B680:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x60));
            if (x21 == 0) goto L_200B718;
            il2cpp_helper_0xAF5570(x21);
            goto L_200B6B8;
            L_200B6B8:
            if (x1 != 1) {
                x22 = x0;
                goto L_200B6F4;
            }
            t21 = __cxa_begin_catch(x0);
            t22 = __cxa_end_catch(t21);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x60));
            if (MEM64(t21) == 0) {
                x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.Dispose()));
                x23 = MEM64(t21);
                goto L_200B384;
            }
            il2cpp_helper_0xAF5570(MEM64(t21));
            x22 = x0;
            L_200B6F4:
            x23 = 0;
            goto L_200B700;
            L_200B700:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x60));
            if (x23 != 0) goto L_200B720;
            L_200B718:
            _Unwind_Resume(x22);
            L_200B720:
            il2cpp_helper_0xAF5570(x23);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x200B748 Offset: 0x200B748
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
