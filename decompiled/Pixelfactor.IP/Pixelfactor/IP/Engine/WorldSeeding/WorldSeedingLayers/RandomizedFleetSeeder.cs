// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
// TypeDefIndex: 1495
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
{
    public class RandomizedFleetSeeder : MonoBehaviour
    {
        // ---- Fields ----
        public RandomizedFleetSeederSettings RandomFleetSeederSettings; // 0x18
        public List<FactionType> SpecificFactionTypes; // 0x20
        public List<FactionType> ExcludeSpecificFactionTypes; // 0x28

        // ---- Methods ----

        // RVA: 0x1FF92C4 Offset: 0x1FF92C4
        public void SeedLayer(WorldBase world)
        {
            if ((*(0x3B0B3F4) & 1) != 0) {
                x1 = world;
                x19 = world;
                x20 = this;
                x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_1FF936C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Any<FactionType>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionType>.Contains()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Seeding fleet randomness..." /* string literal */);
            *(0x3B0B3F4) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_1FF936C:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1FF9384;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1FF9384:
            t1 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1FF93BC;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = &slot("Seeding fleet randomness..." /* string literal */);
                goto L_1FF93A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = &slot("Seeding fleet randomness..." /* string literal */);
            L_1FF93A8:
            Pixelfactor.IP.LogWrapper.Log(MEM64(x21), this, 1);
            L_1FF93BC:
            if (world == 0) goto L_1FF951C;
            if (MEM64(world + 0x70) == 0) goto L_1FF951C;
            if (MEM64(MEM64(world + 0x70) + 0x18) == 0) goto L_1FF951C;
            this.RandomFleetSeederSettings = MEM64(MEM64(MEM64(world + 0x70) + 0x18) + 0xB0);
            IL2CPP_WRITE_BARRIER((this + 0x18), MEM64(MEM64(MEM64(world + 0x70) + 0x18) + 0xB0));
            if (MEM64(world + 0xE0) == 0) goto L_1FF951C;
            if (MEM64(MEM64(world + 0xE0) + 0x458) == 0) {
                x0 = MEM64(MEM64(world + 0xE0) + 0x458);
                goto L_1FF951C;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(world + 0xE0) + 0x458));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t2;
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            x25 = &slot(typeof(UnityEngine.Object));
            x26 = &slot(methodof(System.Linq.Enumerable.Any<FactionType>()));
            x27 = &slot(methodof(System.Collections.Generic.List<FactionType>.Contains()));
            L_1FF943C:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1FF94F0;
            }
            if (x21 == 0) {
                x0 = t3;
                goto L_1FF9518;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x22 = MEM64(x21 + 0x1A0);
                goto L_1FF9468;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x22 = MEM64(x21 + 0x1A0);
            L_1FF9468:
            t4 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1FF943C;
            }
            t5 = Pixelfactor.IP.Engine.Factions.Faction.get_IsPlayerFaction(x21);
            if ((t5 & 1) != 0) {
                x0 = t5;
                goto L_1FF943C;
            }
            t6 = System.Linq.Enumerable.Any<Int32Enum>(this.SpecificFactionTypes);
            if ((t6 & 1) == 0) goto L_1FF94B4;
            if (this.SpecificFactionTypes == 0) {
                x0 = this.SpecificFactionTypes;
                goto L_1FF9520;
            }
            t7 = System.Collections.Generic.List<Int32Enum>.Contains(this.SpecificFactionTypes, MEM32(x21 + 0x1B4));
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_1FF943C;
            }
            L_1FF94B4:
            t8 = System.Linq.Enumerable.Any<Int32Enum>(this.ExcludeSpecificFactionTypes);
            if ((t8 & 1) == 0) goto L_1FF94DC;
            if (this.ExcludeSpecificFactionTypes == 0) {
                x0 = this.ExcludeSpecificFactionTypes;
                goto L_1FF9524;
            }
            t9 = System.Collections.Generic.List<Int32Enum>.Contains(this.ExcludeSpecificFactionTypes, MEM32(x21 + 0x1B4));
            if ((t9 & 1) != 0) {
                x0 = t9;
                goto L_1FF943C;
            }
            L_1FF94DC:
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.RandomizedFleetSeeder.RandomizeFactionFleets(this, x1, x21, MEM64(world + 0x150));
            goto L_1FF943C;
            L_1FF94F0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1FF94FC:
            return;
            L_1FF9518:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF951C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF9520:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF9524:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FF9554;
            L_1FF9554:
            if (x1 != 1) {
                x19 = x0;
                goto L_1FF9588;
            }
            t10 = __cxa_begin_catch(x0);
            t11 = __cxa_end_catch(t10);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t10) == 0) goto L_1FF94FC;
            il2cpp_helper_0xAF5570(MEM64(t10));
            x19 = x0;
            L_1FF9588:
            x20 = 0;
            goto L_1FF9594;
            L_1FF9594:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1FF95AC;
            _Unwind_Resume(x19);
            L_1FF95AC:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FFD918 Offset: 0x1FFD918
        private void RandomizeFactionFleets(WorldBase world, Faction faction, HashSet<int> fleetIdsToIgnore)
        {
            if ((*(0x3B0B3F5) & 1) != 0) {
                x0 = this;
                x1 = world;
                x19 = fleetIdsToIgnore;
                x2 = faction;
                x20 = this;
                x21 = faction;
                x3 = fleetIdsToIgnore;
                goto L_1FFD9A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveBountyHunterOrder));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Contains()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B3F5) = 1;
            L_1FFD9A8:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (faction == 0) goto L_1FFDB58;
            if (MEM64(faction + 0x1A0) == 0) {
                x0 = MEM64(faction + 0x1A0);
                goto L_1FFDB58;
            }
            t1 = Pixelfactor.IP.Engine.Factions.FactionAIBase.get_FactionTypeInfo(MEM64(faction + 0x1A0));
            if (t1 == 0) {
                x0 = t1;
                goto L_1FFDB58;
            }
            if (MEM64(faction + 0x1A8) == 0) {
                x0 = MEM64(faction + 0x1A8);
                goto L_1FFDB58;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(faction + 0x1A8));
            local_20 = local_8;
            local_30 = local_18;
            f8 = MEM32(t1 + 0x24);
            x0 = t2;
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Fleet>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            x25 = &slot(methodof(System.Collections.Generic.HashSet<int>.Contains()));
            x26 = &slot(typeof(UnityEngine.Object));
            x27 = &slot(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveBountyHunterOrder));
            L_1FFDA24:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1FFDB1C;
            }
            if (faction == 0) {
                x0 = t3;
                goto L_1FFDB48;
            }
            if (fleetIdsToIgnore == 0) {
                x0 = t3;
                goto L_1FFDB4C;
            }
            t4 = System.Collections.Generic.HashSet<int>.Contains(fleetIdsToIgnore, MEM32(faction + 0x198));
            if ((t4 & 1) != 0) {
                x0 = t4;
                goto L_1FFDA24;
            }
            Pixelfactor.IP.Engine.Fleet.AssignNextOrderIfNoCurrentOrder(faction);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x22 = MEM64(faction + 0x110);
                goto L_1FFDA74;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x22 = MEM64(faction + 0x110);
            L_1FFDA74:
            t5 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t5 & 1) == 0) goto L_1FFDAC4;
            if (MEM64(faction + 0x110) == 0) goto L_1FFDAC4;
            if (MEM8(MEM64(MEM64(faction + 0x110)) + 0x12C) < MEM8(MEM64(x27) + 0x12C)) goto L_1FFDAC4;
            if (MEM64((MEM64(MEM64(MEM64(faction + 0x110)) + 0xC8) + MEM8(MEM64(x27) + 0x12C)) - 0x8) != MEM64(x27)) goto L_1FFDAC4;
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveBountyHunterOrder.SearchForTargetImmediate(MEM64(faction + 0x110));
            L_1FFDAC4:
            t6 = UnityEngine.Random.get_value();
            if (this.RandomFleetSeederSettings == 0) goto L_1FFDB50;
            if (t6 > (f8 * MEM32(this.RandomFleetSeederSettings + 0x18))) goto L_1FFDAEC;
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.RandomizedFleetSeeder.RandomizeFleet(faction);
            L_1FFDAEC:
            if (MEM64(faction + 0xC8) == 0) goto L_1FFDB54;
            if (MEM8(MEM64(faction + 0xC8) + 0x2C) == 0) goto L_1FFDA24;
            t7 = Pixelfactor.IP.Engine.Core.FleetExtensions.CanAllUnitsCloak(faction);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_1FFDA24;
            }
            Pixelfactor.IP.Engine.Core.FleetExtensions.CloakAllUnitsImmediate(faction);
            goto L_1FFDA24;
            L_1FFDB1C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1FFDB28:
            return;
            L_1FFDB48:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FFDB4C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FFDB50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FFDB54:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FFDB58:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FFDB90;
            L_1FFDB90:
            if (x1 != 1) {
                x19 = x0;
                goto L_1FFDBC4;
            }
            t8 = __cxa_begin_catch(x0);
            t9 = __cxa_end_catch(t8);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t8) == 0) goto L_1FFDB28;
            il2cpp_helper_0xAF5570(MEM64(t8));
            x19 = x0;
            L_1FFDBC4:
            x20 = 0;
            goto L_1FFDBD0;
            L_1FFDBD0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1FFDBE8;
            _Unwind_Resume(x19);
            L_1FFDBE8:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FFDBF4 Offset: 0x1FFDBF4
        public static void RandomizeFleet(Fleet fleet)
        {
            if ((*(0x3B0B3F6) & 1) != 0) {
                x0 = fleet;
                x19 = fleet;
                goto L_1FFDC44;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.IPatrolPathNode));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.PatrolOrderBase));
            *(0x3B0B3F6) = 1;
            L_1FFDC44:
            if (fleet == 0) goto L_1FFDFF0;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(fleet + 0x110);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1FFDC64;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(fleet + 0x110);
            x21 = &slot(typeof(UnityEngine.Object));
            L_1FFDC64:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1FFDCBC;
            if (MEM64(fleet + 0x110) == 0) {
                x0 = t1;
                goto L_1FFDFF0;
            }
            if (MEM64(MEM64(fleet + 0x110) + 0x40) == 0) goto L_1FFDCBC;
            if (MEM8(MEM64(MEM64(MEM64(fleet + 0x110) + 0x40)) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.PatrolOrderBase) + 0x12C)) goto L_1FFDCBC;
            if (MEM64((MEM64(MEM64(MEM64(MEM64(fleet + 0x110) + 0x40)) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.PatrolOrderBase) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.PatrolOrderBase)) {
                x20 = MEM64(MEM64(fleet + 0x110) + 0x40);
                x8 = MEM64(MEM64(MEM64(fleet + 0x110) + 0x40));
                goto L_1FFDDAC;
            }
            L_1FFDCBC:
            if (MEM64(fleet + 0x190) == 0) goto L_1FFDD24;
            if (MEM8(MEM64(fleet + 0x190) + 0x28) == 0) goto L_1FFDD24;
            t2 = Pixelfactor.IP.Engine.Fleet.FindPathToTargetWrapper(fleet);
            if ((t2 & 1) == 0) goto L_1FFDE5C;
            if (MEM64(fleet + 0x190) == 0) {
                x0 = MEM64(fleet + 0x190);
                goto L_1FFDFF0;
            }
            t3 = Pixelfactor.IP.Engine.Fleets.FleetOrders.AIObjectiveTarget.GetTargetSector(MEM64(fleet + 0x190));
            if (MEM64(fleet + 0x190) == 0) {
                x0 = t3;
                goto L_1FFDFF0;
            }
            Pixelfactor.IP.Engine.Fleets.FleetOrders.AIObjectiveTarget.GetTargetSectorPosition(MEM64(fleet + 0x190));
            return Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.RandomizedFleetSeeder.TryLerpFleet(fleet, t3, x2); // tail call
            L_1FFDD24:
            t4 = Pixelfactor.IP.Engine.Fleet.get_HomeBaseUnit(fleet);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t4;
                goto L_1FFDD48;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t4;
            L_1FFDD48:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) goto L_1FFDE5C;
            t6 = Pixelfactor.IP.Engine.Fleet.get_HomeBaseUnit(fleet);
            t7 = Pixelfactor.IP.Engine.Fleet.CanDockAllAtUnit(fleet, t6);
            if ((t7 & 1) == 0) goto L_1FFDE5C;
            t8 = Pixelfactor.IP.Engine.Fleet.get_HomeBaseUnit(fleet);
            Pixelfactor.IP.Engine.Fleet.DockAll(fleet, t8); // tail call
            return;
            L_1FFDDAC:
            t9 = INDIRECT_CALL(MEM64(x8 + 0x238))(x20, MEM64(x8 + 0x240), x2, x3, x4, x5, x6, x7);
            if (t9 < 2) goto L_1FFDE5C;
            t10 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x248))(x20, 0, MEM64(MEM64(x20) + 0x250), x3, x4, x5, x6, x7);
            t11 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x238))(x20, MEM64(MEM64(x20) + 0x240), x2, x3, x4, x5, x6, x7);
            t12 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x248))(x20, (t11 - 1), MEM64(MEM64(x20) + 0x250), x3, x4, x5, x6, x7);
            if (t10 == 0) {
                x0 = t12;
                goto L_1FFDFF0;
            }
            if (MEM16(MEM64(t10) + 0x12A) == 0) {
                x1 = typeof(Pixelfactor.IP.Engine.IPatrolPathNode);
                x20 = t12;
                x22 = t10;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.IPatrolPathNode));
                goto L_1FFDE4C;
            }
            x0 = t12;
            x1 = typeof(Pixelfactor.IP.Engine.IPatrolPathNode);
            x10 = (MEM64(MEM64(t10) + 0xB0) + 8);
            x20 = t12;
            x22 = t10;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.IPatrolPathNode));
            x8 = MEM64(t10);
            x9 = MEM16(MEM64(t10) + 0x12A);
            L_1FFDE34:
            if (MEM64(x10 - 0x8) == x1) goto L_1FFDE74;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1FFDE34;
            }
            L_1FFDE4C:
            il2cpp_helper_0xB00148(x22);
            goto L_1FFDE84;
            L_1FFDE5C:
            return;
            L_1FFDE74:
            x0 = ((x8 + (MEM32(x10) + 2)) + 0x138);
            L_1FFDE84:
            t13 = INDIRECT_CALL(MEM64(x0))(x22, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM16(MEM64(x22) + 0x12A) == 0) {
                x1 = MEM64(x23);
                x21 = t13;
                goto L_1FFDEC4;
            }
            x0 = t13;
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x22) + 0xB0) + 8);
            x21 = t13;
            x8 = MEM64(x22);
            x9 = MEM16(MEM64(x22) + 0x12A);
            L_1FFDEAC:
            if (MEM64(x10 - 0x8) == x1) goto L_1FFDED4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1FFDEAC;
            }
            L_1FFDEC4:
            il2cpp_helper_0xB00148(x22);
            goto L_1FFDEE0;
            L_1FFDED4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1FFDEE0:
            t14 = INDIRECT_CALL(MEM64(x0))(x22, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (x20 == 0) {
                x0 = t14;
                goto L_1FFDFF0;
            }
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                x1 = MEM64(x23);
                goto L_1FFDF2C;
            }
            f10 = f2;
            f8 = f0;
            f9 = f1;
            x0 = t14;
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_1FFDF14:
            if (MEM64(x10 - 0x8) == x1) goto L_1FFDF3C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1FFDF14;
            }
            L_1FFDF2C:
            il2cpp_helper_0xB00148(x20);
            goto L_1FFDF4C;
            L_1FFDF3C:
            x0 = ((x8 + (MEM32(x10) + 2)) + 0x138);
            L_1FFDF4C:
            t15 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x23);
                x22 = t15;
                goto L_1FFDF8C;
            }
            x0 = t15;
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x22 = t15;
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_1FFDF74:
            if (MEM64(x10 - 0x8) == x1) goto L_1FFDF9C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1FFDF74;
            }
            L_1FFDF8C:
            il2cpp_helper_0xB00148(x20);
            goto L_1FFDFA8;
            L_1FFDF9C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1FFDFA8:
            t16 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            return Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.RandomizedFleetSeeder.TryLerpFleet(fleet, x21, x22, x3, x4); // tail call
            L_1FFDFF0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FFE39C Offset: 0x1FFE39C
        private static bool TryLerpFleet(Fleet fleet, Sector targetSector, Vector3 targetSectorPosition)
        {
            if (fleet == 0) {
                x0 = fleet;
                x1 = targetSector;
                x2 = targetSectorPosition;
                goto L_1FFE400;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(fleet) + 0x1B8))(fleet, MEM64(MEM64(fleet) + 0x1C0), targetSectorPosition, x3, x4, x5, x6, x7);
            return Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.RandomizedFleetSeeder.TryLerpFleet(fleet, MEM64(fleet + 0x20), targetSector, x3, x4); // tail call
            L_1FFE400:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FFDFF4 Offset: 0x1FFDFF4
        private static bool TryLerpFleet(Fleet fleet, Sector startSector, Vector3 startSectorPosition, Sector targetSector, Vector3 targetSectorPosition)
        {
            if ((*(0x3B0B3F7) & 1) != 0) {
                f10 = f3;
                f11 = f2;
                f12 = f1;
                f13 = f0;
                f8 = f5;
                f9 = f4;
                x0 = fleet;
                x1 = startSector;
                x19 = fleet;
                x2 = startSectorPosition;
                x20 = startSectorPosition;
                x21 = startSector;
                x3 = targetSector;
                x4 = targetSectorPosition;
                goto L_1FFE0A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldHelper));
            IL2CPP_RUNTIME_CLASS_INIT("Could not lerp fleet {0} to target" /* string literal */);
            *(0x3B0B3F7) = 1;
            f10 = f3;
            f11 = f2;
            f12 = f1;
            f13 = f0;
            f8 = f5;
            f9 = f4;
            L_1FFE0A0:
            local_48 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            local_58 = 0;
            if (*(0x3B0666F) != 0) {
                x22 = 0x3b06000;
                goto L_1FFE0D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            x22 = 0x3b06000;
            L_1FFE0D4:
            local_40 = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            local_48 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            if (fleet == 0) goto L_1FFE308;
            t1 = UnityEngine.Random.get_value();
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldHelper) + 0xE0) != 0) {
                f14 = t1;
                x22 = MEM64(fleet + 0x148);
                goto L_1FFE120;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldHelper));
            f14 = t1;
            x22 = MEM64(fleet + 0x148);
            L_1FFE120:
            t2 = Pixelfactor.IP.Engine.WorldHelper.Lerp(startSector, startSectorPosition, x22, 0, (sp + 0x58), (sp + 0x40), 0, x7);
            if ((t2 & 1) == 0) goto L_1FFE260;
            Pixelfactor.IP.Engine.SectorObject.set_Sector(fleet, 0);
            t3 = UnityEngine.Component.get_transform(fleet);
            if (t3 == 0) {
                x0 = t3;
                goto L_1FFE308;
            }
            UnityEngine.Transform.set_localPosition(t3, 0);
            if (MEM64(fleet + 0x120) == 0) {
                x0 = MEM64(fleet + 0x120);
                goto L_1FFE308;
            }
            t4 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(fleet + 0x120));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t4;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            L_1FFE1E0:
            t5 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1FFE2B0;
            }
            if (startSectorPosition == 0) {
                x0 = t5;
                goto L_1FFE2F8;
            }
            if (MEM64(startSectorPosition + 0x18) == 0) {
                x0 = t5;
                goto L_1FFE2FC;
            }
            if (MEM64(MEM64(startSectorPosition + 0x18) + 0x88) == 0) {
                x0 = MEM64(MEM64(startSectorPosition + 0x18) + 0x88);
                goto L_1FFE2F0;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.set_DockedInHangarBay(MEM64(MEM64(startSectorPosition + 0x18) + 0x88), 0);
            if (MEM64(startSectorPosition + 0x18) == 0) {
                x0 = MEM64(startSectorPosition + 0x18);
                goto L_1FFE300;
            }
            Pixelfactor.IP.Engine.SectorObject.set_Sector(MEM64(startSectorPosition + 0x18), MEM64(fleet + 0x20));
            if (MEM64(startSectorPosition + 0x18) == 0) {
                x0 = MEM64(startSectorPosition + 0x18);
                goto L_1FFE2F4;
            }
            t6 = UnityEngine.Component.get_transform(MEM64(startSectorPosition + 0x18));
            t7 = Pixelfactor.IP.Engine.Fleet.GetPilotFleetFormationSectorPosition(fleet, startSectorPosition);
            if (t6 == 0) {
                x0 = t7;
                goto L_1FFE304;
            }
            UnityEngine.Transform.set_localPosition(t6, 0);
            goto L_1FFE1E0;
            L_1FFE260:
            t8 = System.String.Format("Could not lerp fleet {0} to target" /* string literal */, fleet);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = t8;
                goto L_1FFE298;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = t8;
            L_1FFE298:
            UnityEngine.Debug.LogError(x20, fleet);
            x0 = 0;
            goto L_1FFE2CC;
            L_1FFE2B0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1FFE2BC:
            Pixelfactor.IP.Engine.Fleet.FindPathToTargetWrapper(fleet);
            x0 = 1;
            L_1FFE2CC:
            return x0;
            L_1FFE2F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FFE2F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FFE2F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FFE2FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FFE300:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FFE304:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FFE308:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FFE338;
            L_1FFE338:
            if (x1 != 1) {
                x20 = x0;
                goto L_1FFE36C;
            }
            t9 = __cxa_begin_catch(x0);
            t10 = __cxa_end_catch(t9);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t9) == 0) goto L_1FFE2BC;
            il2cpp_helper_0xAF5570(MEM64(t9));
            x20 = x0;
            L_1FFE36C:
            x21 = 0;
            goto L_1FFE378;
            L_1FFE378:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_1FFE390;
            _Unwind_Resume(x20);
            L_1FFE390:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FFE404 Offset: 0x1FFE404
        public void .ctor()
        {
            if ((*(0x3B0B3F8) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<FactionType>));
                goto L_1FFE448;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionType>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<FactionType>));
            *(0x3B0B3F8) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<FactionType>));
            L_1FFE448:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1FFE4B8;
            System.Collections.Generic.List<Int32Enum>.ctor(x0);
            this.SpecificFactionTypes = x0;
            IL2CPP_WRITE_BARRIER((this + 0x20), x0);
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1FFE4B8;
            System.Collections.Generic.List<Int32Enum>.ctor(x0);
            this.ExcludeSpecificFactionTypes = x0;
            IL2CPP_WRITE_BARRIER((this + 0x28), x0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_1FFE4B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
