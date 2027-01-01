// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
// TypeDefIndex: 1459
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
{
    public class CreateFleetsSeeder : MonoBehaviour
    {
        // ---- Methods ----

        // RVA: 0x1FEFC58 Offset: 0x1FEFC58
        public void SeedLayer(WorldBase world)
        {
            if ((*(0x3B0B3A5) & 1) != 0) {
                x1 = world;
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_1FEFCD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT("Creating fleets..." /* string literal */);
            *(0x3B0B3A5) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_1FEFCD8:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1FEFCF0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1FEFCF0:
            t1 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t1 & 1) == 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FEFD30;
            }
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot("Creating fleets..." /* string literal */);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FEFD1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot("Creating fleets..." /* string literal */);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FEFD1C:
            Pixelfactor.IP.LogWrapper.Log(MEM64(x20), this, 1);
            L_1FEFD30:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1FEFD40;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1FEFD40:
            if (*(0x3B067FB) != 0) goto L_1FEFD60;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1FEFD60:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1FEFD74;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1FEFD74:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FEFE00;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458);
                goto L_1FEFE00;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458));
            x0 = t2;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            L_1FEFDAC:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1FEFDE0;
            }
            if (0x3b06000 == 0) {
                x0 = t3;
                goto L_1FEFDFC;
            }
            t4 = Pixelfactor.IP.Engine.Factions.Faction.get_IsAIFactionType(0x3b06000);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1FEFDAC;
            }
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateFleetsSeeder.CreatePilotsAndFleets(t4, 0x3b06000);
            goto L_1FEFDAC;
            L_1FEFDE0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1FEFDEC:
            return;
            L_1FEFDFC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FEFE00:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FEFE10;
            L_1FEFE10:
            if (x1 != 1) {
                x19 = x0;
                goto L_1FEFE4C;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t5) == 0) goto L_1FEFDEC;
            il2cpp_helper_0xAF5570(MEM64(t5));
            x19 = x0;
            L_1FEFE4C:
            x20 = 0;
            goto L_1FEFE58;
            L_1FEFE58:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1FEFE78;
            _Unwind_Resume(x19);
            L_1FEFE78:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FEFE84 Offset: 0x1FEFE84
        public void CreatePilotsAndFleets(Faction faction)
        {
            if ((*(0x3B0B3A6) & 1) != 0) {
                x0 = this;
                x1 = faction;
                x19 = faction;
                goto L_1FEFF84;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FleetHomeBaseFinder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueueItem<Unit, float>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<Unit, float>.Dequeue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<Unit, float>.get_Count()));
            *(0x3B0B3A6) = 1;
            L_1FEFF84:
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (faction == 0) goto L_1FF05F4;
            if (MEM64(faction + 0x1A0) == 0) goto L_1FF05F4;
            t1 = Pixelfactor.IP.Engine.Factions.FactionAIBase.GetFleetPrefab(MEM64(faction + 0x1A0));
            if (MEM64(faction + 0x1A0) == 0) {
                x0 = t1;
                goto L_1FF05F4;
            }
            t2 = Pixelfactor.IP.Engine.Factions.FactionAIBase.GetPilotPrefab(MEM64(faction + 0x1A0));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(faction + 0x1A0);
                x21 = t1;
                x22 = t2;
                x28 = &slot(typeof(UnityEngine.Object));
                goto L_1FEFFE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(faction + 0x1A0);
            x21 = t1;
            x22 = t2;
            x28 = &slot(typeof(UnityEngine.Object));
            L_1FEFFE4:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_1FF016C;
            if (MEM32(MEM64(x28) + 0xE0) != 0) goto L_1FF0008;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            L_1FF0008:
            t4 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t4 & 1) == 0) goto L_1FF016C;
            Pixelfactor.IP.Engine.Factions.FactionAIBase.CreatePilotsAndHandleSurplusShips(x20, 1);
            Pixelfactor.IP.Engine.Factions.FactionAIBase.PopulatePilottedUnitsWithoutAFleet(x20);
            x23 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            x26 = &slot(methodof(Pixelfactor.IP.PriorityQueue<Unit, float>.Dequeue()));
            x27 = 1;
            L_1FF0050:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1FF0060;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1FF0060:
            if (local_b421 != 0) goto L_1FF0074;
            IL2CPP_RUNTIME_CLASS_INIT(x23);
            local_b421 = x27;
            L_1FF0074:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1FF0088;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1FF0088:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FF05F4;
            if (MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x28) <= 0) goto L_1FF016C;
            if (MEM32(x0 + 0xE0) != 0) goto L_1FF00AC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_1FF00AC:
            if (x27 != 0) goto L_1FF00C0;
            IL2CPP_RUNTIME_CLASS_INIT(x23);
            local_b421 = x27;
            L_1FF00C0:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1FF00D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1FF00D4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1FF05F4;
            }
            t5 = Pixelfactor.IP.PriorityQueue<object, float>.Dequeue(MEM64(MEM64(x0 + 0xB8) + 0x8));
            t6 = Pixelfactor.IP.Engine.Factions.FactionAIBase.GetBestFleetForUnit(x20, t5);
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x24 = t5;
                x25 = t6;
                goto L_1FF0114;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x24 = t5;
            x25 = t6;
            L_1FF0114:
            t7 = UnityEngine.Object.op_Inequality(x25, 0);
            if ((t7 & 1) == 0) goto L_1FF0150;
            t8 = Pixelfactor.IP.Engine.Factions.FactionAIBase.FindOrCreateNpcPilotForUnit(x20, x22, x24);
            if (t8 == 0) {
                x0 = t8;
                goto L_1FF05F4;
            }
            Pixelfactor.IP.Engine.NpcPilot.set_Fleet(t8, x25);
            goto L_1FF0050;
            L_1FF0150:
            Pixelfactor.IP.Engine.Factions.FactionAIBase.CreateFleetAndNpcForUnitAndAssignStrategy(x20, x21, x22, x24);
            goto L_1FF0050;
            L_1FF016C:
            if (MEM64(faction + 0x1A8) == 0) {
                x0 = MEM64(faction + 0x1A8);
                goto L_1FF05F4;
            }
            t9 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(faction + 0x1A8));
            local_40 = local_8;
            local_50 = local_18;
            x0 = t9;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            x21 = 0x437a0000;
            x22 = &slot(methodof(System.Collections.Generic.List<NpcPilot>.GetEnumerator()));
            x27 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            L_1FF01C0:
            t10 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t10 & 1) == 0) {
                x0 = t10;
                goto L_1FF0588;
            }
            if (x23 == 0) {
                x0 = t10;
                goto L_1FF05F8;
            }
            if (MEM8(x23 + 0xB8) != 0) {
                x0 = t10;
                goto L_1FF01C0;
            }
            t11 = UnityEngine.Component.get_transform(x23);
            t12 = Pixelfactor.IP.Geometry.RandomYRotation();
            if (t11 == 0) {
                x0 = t12;
                goto L_1FF0604;
            }
            UnityEngine.Transform.set_localRotation(t11, 0);
            t13 = Pixelfactor.IP.Engine.Fleet.get_HasHomeBase(x23);
            if ((t13 & 1) != 0) goto L_1FF0264;
            if (MEM64(x23 + 0xC8) == 0) {
                x0 = t13;
                goto L_1FF061C;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.Factions.FleetHomeBaseFinder) + 0xE0) != 0) {
                x24 = MEM64(x23 + 0x20);
                x25 = MEM32(MEM64(x23 + 0xC8) + 0x34);
                goto L_1FF0240;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Factions.FleetHomeBaseFinder));
            x24 = MEM64(x23 + 0x20);
            x25 = MEM32(MEM64(x23 + 0xC8) + 0x34);
            L_1FF0240:
            t14 = Pixelfactor.IP.Engine.Factions.FleetHomeBaseFinder.FindBestHomeBaseForNpcFleetSlow(x23, x24, x25);
            MEM64(x23 + 0x158) = t14;
            IL2CPP_WRITE_BARRIER((x23 + 0x158), t14);
            L_1FF0264:
            t15 = Pixelfactor.IP.Engine.Fleet.get_HomeBaseUnit(x23);
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x24 = t15;
                goto L_1FF0284;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x24 = t15;
            L_1FF0284:
            t16 = UnityEngine.Object.op_Inequality(x24, 0);
            if ((t16 & 1) == 0) goto L_1FF0328;
            t17 = Pixelfactor.IP.Engine.Fleet.get_HomeBaseUnit(x23);
            if (t17 == 0) {
                x0 = t17;
                goto L_1FF0614;
            }
            Pixelfactor.IP.Engine.SectorObject.set_Sector(x23, MEM64(t17 + 0x20));
            t18 = Pixelfactor.IP.Engine.Fleet.get_HomeBaseUnit(x23);
            if (t18 == 0) {
                x0 = t18;
                goto L_1FF0618;
            }
            t19 = INDIRECT_CALL(MEM64(MEM64(t18) + 0x1B8))(t18, MEM64(MEM64(t18) + 0x1C0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.Geometry.RandomXZUnitVector();
            t20 = UnityEngine.Random.Range(0, x1);
            f10 = (f2 + (f2 * t20));
            f8 = (f0 + (f0 * t20));
            f9 = (f1 + (f1 * t20));
            goto L_1FF0344;
            L_1FF0328:
            t21 = INDIRECT_CALL(MEM64(MEM64(x23) + 0x1B8))(x23, MEM64(MEM64(x23) + 0x1C0), x2, x3, x4, x5, x6, x7);
            f10 = f2;
            f8 = f0;
            f9 = f1;
            L_1FF0344:
            t22 = UnityEngine.Component.get_transform(x23);
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x24 = t22;
                x25 = MEM64(x23 + 0x20);
                goto L_1FF0368;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x24 = t22;
            x25 = MEM64(x23 + 0x20);
            L_1FF0368:
            if (local_bb16 != 0) goto L_1FF0380;
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            local_bb16 = 1;
            L_1FF0380:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1FF0394;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1FF0394:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FF0608;
            if (MEM32(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder) + 0xE0) != 0) {
                x26 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2C4);
                goto L_1FF03BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
            x26 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2C4);
            L_1FF03BC:
            t23 = Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder.FindSectorPosition(x25, x26, 4, 0, x4);
            if (x24 == 0) {
                x0 = t23;
                goto L_1FF060C;
            }
            UnityEngine.Transform.set_localPosition(x24, 0);
            if (MEM64(x23 + 0x120) == 0) {
                x0 = MEM64(x23 + 0x120);
                goto L_1FF0610;
            }
            t24 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(x23 + 0x120));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t24;
            L_1FF0414:
            t25 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t25 & 1) == 0) {
                x0 = t25;
                goto L_1FF048C;
            }
            if (x24 == 0) {
                x0 = t25;
                goto L_1FF04E4;
            }
            if (MEM64(x24 + 0x18) == 0) {
                x0 = MEM64(x24 + 0x18);
                goto L_1FF04EC;
            }
            t26 = Pixelfactor.IP.Engine.Unit.get_IsDocked(MEM64(x24 + 0x18));
            if ((t26 & 1) != 0) goto L_1FF04BC;
            if (MEM64(x24 + 0x18) == 0) {
                x0 = MEM64(x24 + 0x18);
                goto L_1FF04F4;
            }
            Pixelfactor.IP.Engine.SectorObject.set_Sector(MEM64(x24 + 0x18), MEM64(x23 + 0x20));
            if (MEM64(x24 + 0x18) == 0) {
                x0 = MEM64(x24 + 0x18);
                goto L_1FF04DC;
            }
            t27 = UnityEngine.Component.get_transform(MEM64(x24 + 0x18));
            t28 = Pixelfactor.IP.Engine.Fleet.GetPilotFleetFormationSectorPosition(x23, x24);
            if (t27 == 0) {
                x0 = t28;
                goto L_1FF04FC;
            }
            UnityEngine.Transform.set_localPosition(t27, 0);
            goto L_1FF0414;
            L_1FF048C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (0 != 0) {
                x24 = 0;
                goto L_1FF05FC;
            }
            if (6 == 6) {
                x24 = 0;
                goto L_1FF01C0;
            }
            if (6 == 0) {
                x24 = 0;
                goto L_1FF01C0;
            }
            goto L_1FF0588;
            L_1FF04BC:
            il2cpp_helper_0xB0E95C(typeof(System.Exception));
            il2cpp_helper_0xB0EBB0(x0);
            if (x0 != 0) {
                x23 = x0;
                goto L_1FF0504;
            }
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FF05F4;
            L_1FF04DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FF05F4;
            L_1FF04E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FF05F4;
            L_1FF04EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FF05F4;
            L_1FF04F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FF05F4;
            L_1FF04FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FF05F4;
            L_1FF0504:
            il2cpp_helper_0xB0E95C("Not expecting unit to be docked" /* string literal */);
            System.Exception.ctor(x23, x0);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateFleetsSeeder.CreatePilotsAndFleets()));
            il2cpp_helper_0xB0EA70(x23);
            goto L_1FF05F4;
            L_1FF0588:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            L_1FF059C:
            return;
            L_1FF05F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF05F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF05FC:
            il2cpp_helper_0xAF5570(x24);
            L_1FF0604:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF0608:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF060C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF0610:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF0614:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF0618:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF061C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FF06AC;
            L_1FF06AC:
            if (x1 != 1) goto L_1FF06E4;
            t29 = __cxa_begin_catch(x0);
            t30 = __cxa_end_catch(t29);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t29) == 0) goto L_1FF059C;
            il2cpp_helper_0xAF5570(MEM64(t29));
            L_1FF06E4:
            x19 = 0;
            x20 = x0;
            goto L_1FF06F4;
            L_1FF06F4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x19 != 0) goto L_1FF0714;
            _Unwind_Resume(x20);
            L_1FF0714:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FF0720 Offset: 0x1FF0720
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
