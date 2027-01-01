// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Factions
// TypeDefIndex: 1944
// ============================================================================
namespace Pixelfactor.IP.Engine.Factions
{
    public static class FactionAIRepairer
    {
        // ---- Methods ----

        // RVA: 0x20E7A78 Offset: 0x20E7A78
        public static bool EvaluateFleetNeedsRepair(Faction faction, Fleet fleet)
        {
            if ((*(0x3B0BBA7) & 1) != 0) {
                x0 = faction;
                x1 = fleet;
                x19 = faction;
                x20 = fleet;
                x21 = 0x3b0b000;
                goto L_20E7AF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BBA7) = 1;
            x21 = 0x3b0b000;
            L_20E7AF8:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (fleet == 0) goto L_20E7DE8;
            t1 = Pixelfactor.IP.Engine.Fleet.get_IsHomeBaseValid(fleet);
            if ((t1 & 1) == 0) goto L_20E7C60;
            t2 = Pixelfactor.IP.Engine.Fleet.get_HomeSector(fleet);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(fleet + 0x20);
                x22 = t2;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_20E7B44;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(fleet + 0x20);
            x22 = t2;
            x23 = &slot(typeof(UnityEngine.Object));
            L_20E7B44:
            t3 = UnityEngine.Object.op_Equality(x21, x22);
            if ((t3 & 1) == 0) goto L_20E7BF8;
            t4 = INDIRECT_CALL(MEM64(MEM64(fleet) + 0x1B8))(fleet, MEM64(MEM64(fleet) + 0x1C0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.Engine.Fleet.get_HomeSectorPosition(fleet);
            if (*(0x3B06710) != 0) {
                f10 = f2;
                f11 = f0;
                f12 = f1;
                f13 = f2;
                f8 = f0;
                f9 = f1;
                goto L_20E7BAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06710) = 1;
            f10 = f2;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            f8 = f0;
            f9 = f1;
            L_20E7BAC:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f11 = (f8 - f11);
                f8 = (f10 - f13);
                f9 = (f9 - f12);
                goto L_20E7BD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f11 = (f8 - f11);
            f8 = (f10 - f13);
            f9 = (f9 - f12);
            L_20E7BD0:
            if (sqrt(((f8 * f8) + ((f11 * f11) + (f9 * f9)))) < 0) goto L_20E7C60;
            L_20E7BF8:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(fleet + 0x110);
                goto L_20E7C0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(fleet + 0x110);
            L_20E7C0C:
            t5 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t5 & 1) == 0) {
                f8 = 0;
                x0 = t5;
                goto L_20E7C44;
            }
            if (MEM64(fleet + 0x110) == 0) {
                x0 = t5;
                goto L_20E7DE8;
            }
            if (MEM64(MEM64(fleet + 0x110) + 0x40) == 0) {
                x0 = t5;
                goto L_20E7DE8;
            }
            f8 = (MEM32(MEM64(MEM64(fleet + 0x110) + 0x40) + 0x24) * *(0x2B421D8));
            x0 = t5;
            L_20E7C44:
            if (faction == 0) goto L_20E7DE8;
            if (MEM64(faction + 0x1A0) == 0) {
                x0 = MEM64(faction + 0x1A0);
                goto L_20E7DE8;
            }
            t6 = Pixelfactor.IP.Engine.Factions.FactionAIBase.DoesFleetHaveRepairOrder(MEM64(faction + 0x1A0), fleet);
            if ((t6 & 1) == 0) goto L_20E7C84;
            L_20E7C60:
            x0 = 0;
            L_20E7C64:
            return x0;
            L_20E7C84:
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_20E7C9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_20E7C9C:
            if (*(0x3B07B16) != 0) goto L_20E7CBC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_20E7CBC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_20E7CD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_20E7CD0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20E7DE8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_20E7DE8;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) == 0) goto L_20E7DE8;
            if (MEM64(faction + 0x110) == 0) goto L_20E7DE8;
            if (MEM64(fleet + 0x120) == 0) {
                x0 = MEM64(fleet + 0x120);
                goto L_20E7DE8;
            }
            t7 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(fleet + 0x120));
            local_20 = local_8;
            local_30 = local_18;
            f8 = (f8 + ((MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) + 0x90) + (MEM32(faction + 0x14C) * *(0x2ADDD84))) + (MEM32(MEM64(faction + 0x110) + 0x58) * *(0x2ADDD84))));
            x0 = t7;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            L_20E7D58:
            t8 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_20E7DC0;
            }
            if (local_18 == 0) {
                x0 = t8;
                goto L_20E7DE4;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x19 = MEM64(local_18 + 0x18);
                goto L_20E7D84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x19 = MEM64(local_18 + 0x18);
            L_20E7D84:
            t9 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t9 & 1) == 0) {
                x0 = t9;
                goto L_20E7D58;
            }
            if (x19 == 0) {
                x0 = t9;
                goto L_20E7DEC;
            }
            if (MEM8(x19 + 0x30) == 0) {
                x0 = t9;
                goto L_20E7D58;
            }
            t10 = Pixelfactor.IP.Engine.Factions.FactionAIRepairer.GetTotalNormalizedUnitDamage(x19);
            if (t10 <= f8) goto L_20E7D58;
            x19 = 1;
            x20 = 8;
            goto L_20E7DC8;
            L_20E7DC0:
            x19 = 0;
            x20 = 5;
            L_20E7DC8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_20E7DD4:
            x0 = ((x20 == 8 ? 1 : 0) & x19);
            goto L_20E7C64;
            L_20E7DE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20E7DE8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20E7DEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20E7E04;
            L_20E7E04:
            if (x1 != 1) {
                x19 = x0;
                goto L_20E7E38;
            }
            t11 = __cxa_begin_catch(x0);
            t12 = __cxa_end_catch(t11);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t11) != 0) {
                x20 = MEM64(t11);
                goto L_20E7E40;
            }
            x19 = 0;
            x20 = MEM64(t11);
            goto L_20E7DD4;
            L_20E7E38:
            x20 = 0;
            goto L_20E7E4C;
            L_20E7E40:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_20E7E4C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_20E7E64;
            _Unwind_Resume(x19);
            L_20E7E64:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20EB4A0 Offset: 0x20EB4A0
        public static float GetTotalNormalizedUnitDamage(Unit unit)
        {
            if ((*(0x3B0BBA8) & 1) != 0) {
                x0 = unit;
                x19 = unit;
                goto L_20EB4D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BBA8) = 1;
            L_20EB4D0:
            if (unit == 0) goto L_20EB584;
            if (MEM64(unit + 0x88) == 0) goto L_20EB584;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(unit + 0x88) + 0x158);
                goto L_20EB4F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(unit + 0x88) + 0x158);
            L_20EB4F8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_20EB568;
            if (MEM64(unit + 0x88) == 0) {
                x0 = t1;
                goto L_20EB584;
            }
            if (MEM64(MEM64(unit + 0x88) + 0x158) == 0) {
                x0 = MEM64(MEM64(unit + 0x88) + 0x158);
                goto L_20EB584;
            }
            t2 = Pixelfactor.IP.Engine.UnitComponents.ShieldComponent.GetNormalizedShieldCharge(MEM64(MEM64(unit + 0x88) + 0x158));
            if (MEM64(unit + 0x90) == 0) {
                x0 = MEM64(unit + 0x90);
                goto L_20EB584;
            }
            t3 = Pixelfactor.IP.Engine.DestructableUnit.get_NormalizedDamage(MEM64(unit + 0x90));
            return x0;
            L_20EB568:
            if (MEM64(unit + 0x90) == 0) {
                x0 = MEM64(unit + 0x90);
                goto L_20EB584;
            }
            return Pixelfactor.IP.Engine.DestructableUnit.get_NormalizedDamage(MEM64(unit + 0x90)); // tail call
            L_20EB584:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20E7E70 Offset: 0x20E7E70
        public static bool RepairFleet(Fleet fleet, FactionAIBase factionAI, bool forceWaitForRepair = False)
        {
            if ((*(0x3B0BBA9) & 1) != 0) {
                x0 = fleet;
                x1 = factionAI;
                x19 = factionAI;
                x2 = forceWaitForRepair;
                x20 = fleet;
                x21 = forceWaitForRepair;
                goto L_20E7EA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0BBA9) = 1;
            L_20E7EA8:
            if (fleet == 0) goto L_20E8010;
            t1 = Pixelfactor.IP.Engine.Fleet.get_IsHomeBaseValid(fleet);
            if ((t1 & 1) == 0) goto L_20E7F68;
            Pixelfactor.IP.Engine.Fleet.ClearOrders(fleet);
            Pixelfactor.IP.Engine.Factions.FactionAIRepairer.OrderReturnToBase(fleet);
            if ((forceWaitForRepair & 1) != 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20E7F70;
            }
            if (factionAI == 0) goto L_20E8010;
            t2 = Pixelfactor.IP.Engine.Factions.FactionAIRepairer.HasEnoughCreditsToAttemptRepairs(MEM64(factionAI + 0xA8));
            if ((t2 & 1) == 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20E7F70;
            }
            Pixelfactor.IP.Engine.Factions.FactionAIRepairer.OrderRepair(fleet);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20E7F04;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20E7F04:
            if (*(0x3B067FB) != 0) goto L_20E7F24;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20E7F24:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_20E7F38;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_20E7F38:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20E8010;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) == 0) goto L_20E8010;
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x90) = (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x90) + 1);
            Pixelfactor.IP.Engine.Fleet.AssignNextOrder(fleet);
            goto L_20E7FEC;
            L_20E7F68:
            x0 = 0;
            goto L_20E8000;
            L_20E7F70:
            Pixelfactor.IP.Engine.Factions.FactionAIRepairer.OrderWaitForAutoRepair(fleet);
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_20E7F88;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_20E7F88:
            if (*(0x3B067FB) != 0) goto L_20E7FA8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20E7FA8:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_20E7FBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_20E7FBC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20E8010;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) == 0) goto L_20E8010;
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x94) = (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x94) + 1);
            Pixelfactor.IP.Engine.Fleet.AssignNextOrder(fleet);
            if (factionAI == 0) goto L_20E8010;
            L_20E7FEC:
            Pixelfactor.IP.Engine.Factions.FactionAIBase.OnFleetOrdered(factionAI, fleet);
            x0 = 1;
            L_20E8000:
            return x0;
            L_20E8010:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20EB648 Offset: 0x20EB648
        private static void OrderRepair(Fleet fleet)
        {
            if ((*(0x3B0BBAA) & 1) != 0) {
                x19 = fleet;
                x21 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<RepairAtNearestStationOrder>()));
                goto L_20EB694;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<RepairAtNearestStationOrder>()));
            *(0x3B0BBAA) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<RepairAtNearestStationOrder>()));
            L_20EB694:
            t1 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>();
            if (fleet == 0) {
                x0 = t1;
                goto L_20EB778;
            }
            if (MEM64(fleet + 0x148) == 0) {
                x0 = t1;
                goto L_20EB778;
            }
            if (MEM64(MEM64(fleet + 0x148) + 0x1F8) == 0) {
                x0 = t1;
                goto L_20EB778;
            }
            if (t1 == 0) {
                x0 = t1;
                x1 = t1;
                goto L_20EB778;
            }
            MEM8(t1 + 0x34) = 0;
            MEM32(t1 + 0x4C) = 3;
            MEM8(t1 + 0x28) = 1;
            MEM32(t1 + 0x30) = 0x44480000;
            MEM32(t1 + 0x54) = (MEM32(MEM64(MEM64(fleet + 0x148) + 0x1F8) + 0x20) == 1 ? 1 : 0);
            MEM32(t1 + 0x24) = 0x3f4c;
            Pixelfactor.IP.Engine.Fleet.EnqueueOrder(fleet, t1, 1);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20EB718;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20EB718:
            if (*(0x3B067FB) != 0) goto L_20EB738;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20EB738:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20EB74C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20EB74C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20EB778;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) == 0) goto L_20EB778;
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x90) = (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x90) + 1);
            return;
            L_20EB778:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20EB604 Offset: 0x20EB604
        public static bool HasEnoughCreditsToAttemptRepairs(Faction faction)
        {
            if (faction == 0) {
                x0 = faction;
                goto L_20EB644;
            }
            t1 = Pixelfactor.IP.Engine.Factions.Faction.get_CreditsReserve(faction);
            if (MEM64(faction + 0x110) == 0) {
                x0 = t1;
                goto L_20EB644;
            }
            return ((MEM32(faction + 0x160) - t1) >= MEM32(MEM64(faction + 0x110) + 0x38) ? 1 : 0);
            L_20EB644:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20EB77C Offset: 0x20EB77C
        public static void OrderWaitForAutoRepair(Fleet fleet)
        {
            if ((*(0x3B0BBAB) & 1) != 0) {
                x19 = fleet;
                x21 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<WaitForAutoRepairOrder>()));
                goto L_20EB7B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<WaitForAutoRepairOrder>()));
            *(0x3B0BBAB) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<WaitForAutoRepairOrder>()));
            L_20EB7B0:
            t1 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>();
            if (t1 == 0) {
                x0 = t1;
                goto L_20EB834;
            }
            MEM8(t1 + 0x34) = 1;
            MEM32(t1 + 0x4C) = 3;
            MEM32(t1 + 0x24) = 0x3f4c;
            if (fleet == 0) {
                x0 = t1;
                x1 = t1;
                goto L_20EB834;
            }
            if (MEM64(fleet + 0x148) == 0) {
                x0 = t1;
                x1 = t1;
                goto L_20EB834;
            }
            if (MEM64(MEM64(fleet + 0x148) + 0x1A0) == 0) {
                x0 = t1;
                x1 = t1;
                goto L_20EB834;
            }
            if (MEM64(MEM64(MEM64(fleet + 0x148) + 0x1A0) + 0xE0) == 0) {
                x0 = t1;
                x1 = t1;
                goto L_20EB834;
            }
            MEM32(t1 + 0x5C) = ((*(0x2B446F0) * MEM32(MEM64(MEM64(MEM64(fleet + 0x148) + 0x1A0) + 0xE0) + 0x58)) + *(0x2B446F8));
            MEM64(t1 + 0x54) = ((*(0x2B446F0) * MEM32(MEM64(MEM64(MEM64(fleet + 0x148) + 0x1A0) + 0xE0) + 0x58)) + *(0x2B446F8));
            Pixelfactor.IP.Engine.Fleet.EnqueueOrder(fleet, t1, 1); // tail call
            return;
            L_20EB834:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20EB588 Offset: 0x20EB588
        public static void OrderReturnToBase(Fleet fleet)
        {
            if ((*(0x3B0BBAC) & 1) != 0) {
                x19 = fleet;
                x21 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<ReturnToBaseOrder>()));
                goto L_20EB5BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<ReturnToBaseOrder>()));
            *(0x3B0BBAC) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<ReturnToBaseOrder>()));
            L_20EB5BC:
            t1 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>();
            if (t1 == 0) {
                x0 = t1;
                goto L_20EB600;
            }
            MEM8(t1 + 0x34) = 0;
            MEM32(t1 + 0x4C) = 3;
            MEM32(t1 + 0x24) = 0x3f59;
            if (fleet == 0) {
                x0 = t1;
                x1 = t1;
                goto L_20EB600;
            }
            Pixelfactor.IP.Engine.Fleet.EnqueueOrder(fleet, t1, 1); // tail call
            return;
            L_20EB600:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
