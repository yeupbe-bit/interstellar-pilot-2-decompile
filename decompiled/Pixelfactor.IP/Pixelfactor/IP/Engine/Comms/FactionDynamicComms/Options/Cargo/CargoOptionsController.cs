// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Cargo
// TypeDefIndex: 2250
// ============================================================================
namespace Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Cargo
{
    public static class CargoOptionsController
    {
        // ---- Methods ----

        // RVA: 0x2138DD8 Offset: 0x2138DD8
        public static void PopulateOptions(DynamicCommsHandler commsHandler, List<ICommsStageOption> stageOptionCache)
        {
            if ((*(0x3B0BEB5) & 1) != 0) {
                x1 = stageOptionCache;
                x19 = stageOptionCache;
                x23 = commsHandler;
                goto L_2138E84;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Cargo.CargoTradeOption));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.CommsStageOptionGroup));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsStage));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ICommsStageOption>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CommsTradeCargoItem>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Sell Cargo..." /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Cargo..." /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Buy Cargo..." /* string literal */);
            *(0x3B0BEB5) = 1;
            L_2138E84:
            t1 = Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Cargo.CargoOptionsController.GetTargetCargoBay(commsHandler);
            t2 = Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Cargo.CargoOptionsController.GetLocalCargoBay(t1);
            if (commsHandler == 0) {
                x0 = t2;
                goto L_2139258;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = t2;
                x22 = MEM64(commsHandler + 0x20);
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_2138EB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = t2;
            x22 = MEM64(commsHandler + 0x20);
            x24 = &slot(typeof(UnityEngine.Object));
            L_2138EB8:
            t3 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t3 & 1) == 0) goto L_2138EDC;
            if (MEM64(commsHandler + 0x20) == 0) {
                x0 = t3;
                goto L_2139258;
            }
            x22 = MEM64(MEM64(commsHandler + 0x20) + 0x1A0);
            goto L_2138EE0;
            L_2138EDC:
            x22 = 0;
            L_2138EE0:
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_2138EF0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_2138EF0:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_213920C;
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_2138F14;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_2138F14:
            t5 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t5 & 1) == 0) goto L_213920C;
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_2138F38;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_2138F38:
            t6 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t6 & 1) == 0) goto L_213920C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2138F64;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2138F64:
            if (*(0x3B067FB) != 0) goto L_2138F84;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2138F84:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_2138F98;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_2138F98:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2139258;
            }
            t7 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (x22 == 0) {
                x0 = t7;
                goto L_2139258;
            }
            t8 = Pixelfactor.IP.Engine.Factions.FactionAIBase.WillTradeWith(x22, t7);
            if ((t8 & 1) == 0) goto L_213920C;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsStage));
            if (x0 == 0) goto L_2139258;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = commsHandler;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), commsHandler);
            MEM64(x0 + 0x18) = 0;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), 0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.Comms.CommsStageOptionGroup));
            if (x0 == 0) goto L_2139258;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = "Cargo..." /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), "Cargo..." /* string literal */);
            t9 = Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Cargo.CargoOptionsController.GetCargoItemsToSellToTarget(x21, x20, x22);
            if (t9 == 0) {
                x0 = t9;
                goto L_2139258;
            }
            if (MEM32(t9 + 0x18) < 1) {
                x23 = x0;
                x26 = &slot(methodof(System.Collections.Generic.List<ICommsStageOption>.Add()));
                x27 = &slot(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Cargo.CargoTradeOption));
                goto L_213912C;
            }
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Cargo.CargoTradeOption));
            if (x0 == 0) goto L_2139258;
            MEM32(x0 + 0x30) = x29;
            System.Object.ctor(x0);
            MEM64(x0 + 0x20) = "Sell Cargo..." /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), "Sell Cargo..." /* string literal */);
            MEM64(x0 + 0x18) = x0;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), x0);
            MEM64(x0 + 0x38) = t9;
            IL2CPP_WRITE_BARRIER((x0 + 0x38), t9);
            MEM32(x0 + 0x30) = x29;
            if (stageOptionCache == 0) goto L_2139258;
            MEM32(stageOptionCache + 0x1C) = (MEM32(stageOptionCache + 0x1C) + 1);
            if (MEM64(stageOptionCache + 0x10) == 0) goto L_2139258;
            if (MEM64(stageOptionCache + 0x18) >= MEM32(MEM64(stageOptionCache + 0x10) + 0x18)) {
                x23 = x0;
                x24 = x0;
                x26 = &slot(methodof(System.Collections.Generic.List<ICommsStageOption>.Add()));
                x27 = &slot(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Cargo.CargoTradeOption));
                x9 = methodof(System.Collections.Generic.List<ICommsStageOption>.Add());
                goto L_2139114;
            }
            MEM32(stageOptionCache + 0x18) = (MEM64(stageOptionCache + 0x18) + 1);
            MEM64((MEM64(stageOptionCache + 0x10) + MEM64(stageOptionCache + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(stageOptionCache + 0x10) + MEM64(stageOptionCache + 0x18)) + 0x20), x0);
            x23 = x0;
            x26 = &slot(methodof(System.Collections.Generic.List<ICommsStageOption>.Add()));
            x27 = &slot(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Cargo.CargoTradeOption));
            goto L_213912C;
            L_2139114:
            System.Collections.Generic.List<object>.AddWithResize(stageOptionCache, x24);
            L_213912C:
            t10 = Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Cargo.CargoOptionsController.GetCargoItemsToBuyFromTarget(x21, x20, x22);
            if (t10 == 0) {
                x0 = t10;
                goto L_2139258;
            }
            if (MEM32(t10 + 0x18) < 1) goto L_213920C;
            il2cpp_helper_0xB0EBB0(MEM64(x27));
            if (x0 == 0) goto L_2139258;
            MEM32(x0 + 0x30) = 1;
            System.Object.ctor(x0);
            MEM64(x0 + 0x20) = "Buy Cargo..." /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), "Buy Cargo..." /* string literal */);
            MEM64(x0 + 0x18) = x23;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), x23);
            MEM64(x0 + 0x38) = t10;
            IL2CPP_WRITE_BARRIER((x0 + 0x38), t10);
            MEM32(x0 + 0x30) = -1;
            if (stageOptionCache == 0) goto L_2139258;
            MEM32(stageOptionCache + 0x1C) = (MEM32(stageOptionCache + 0x1C) + 1);
            if (MEM64(stageOptionCache + 0x10) == 0) goto L_2139258;
            if (MEM64(stageOptionCache + 0x18) >= MEM32(MEM64(stageOptionCache + 0x10) + 0x18)) {
                x20 = x0;
                x9 = MEM64(x26);
                goto L_2139228;
            }
            MEM32(stageOptionCache + 0x18) = (MEM64(stageOptionCache + 0x18) + 1);
            MEM64((MEM64(stageOptionCache + 0x10) + MEM64(stageOptionCache + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(stageOptionCache + 0x10) + MEM64(stageOptionCache + 0x18)) + 0x20), x0); // tail call
            return;
            L_213920C:
            return;
            L_2139228:
            System.Collections.Generic.List<object>.AddWithResize(stageOptionCache, x20); // tail call
            return;
            L_2139258:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x213DB7C Offset: 0x213DB7C
        private static CargoBayComponent GetTargetCargoBay(DynamicCommsHandler commsHandler)
        {
            if ((*(0x3B0BEB6) & 1) != 0) {
                x0 = commsHandler;
                x20 = commsHandler;
                goto L_213DBAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BEB6) = 1;
            L_213DBAC:
            if (commsHandler == 0) goto L_213DD00;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = MEM64(commsHandler + 0x28);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_213DBCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = MEM64(commsHandler + 0x28);
            x22 = &slot(typeof(UnityEngine.Object));
            L_213DBCC:
            t1 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t1 & 1) == 0) {
                x0 = 0;
                goto L_213DCF0;
            }
            if (MEM64(commsHandler + 0x28) == 0) {
                x0 = MEM64(commsHandler + 0x28);
                goto L_213DD00;
            }
            t2 = Pixelfactor.IP.Engine.Person.get_IsPilot(MEM64(commsHandler + 0x28));
            if ((t2 & 1) == 0) {
                x0 = 0;
                goto L_213DCF0;
            }
            if (MEM64(commsHandler + 0x28) == 0) {
                x0 = 0;
                goto L_213DD00;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = MEM64(MEM64(commsHandler + 0x28) + 0x68);
                goto L_213DC20;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = MEM64(MEM64(commsHandler + 0x28) + 0x68);
            L_213DC20:
            t3 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t3 & 1) == 0) {
                x0 = 0;
                goto L_213DCF0;
            }
            if (x19 == 0) {
                x0 = 0;
                goto L_213DD00;
            }
            if (MEM64(commsHandler + 0x28) == 0) {
                x0 = 0;
                goto L_213DD00;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(x19 + 0xA8);
                x21 = MEM64(MEM64(commsHandler + 0x28) + 0x88);
                goto L_213DC60;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(x19 + 0xA8);
            x21 = MEM64(MEM64(commsHandler + 0x28) + 0x88);
            L_213DC60:
            t4 = UnityEngine.Object.op_Equality(x20, x21);
            if ((t4 & 1) == 0) {
                x0 = 0;
                goto L_213DCF0;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(x19 + 0x88);
                goto L_213DC90;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(x19 + 0x88);
            L_213DC90:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) {
                x0 = 0;
                goto L_213DCF0;
            }
            if (MEM64(x19 + 0x88) == 0) {
                x0 = 0;
                goto L_213DD00;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x19 + 0x88) + 0xC8);
                goto L_213DCC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(MEM64(x19 + 0x88) + 0xC8);
            L_213DCC8:
            t6 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t6 & 1) == 0) {
                x0 = 0;
                goto L_213DCF0;
            }
            if (MEM64(x19 + 0x88) == 0) {
                x0 = 0;
                goto L_213DD00;
            }
            x0 = MEM64(MEM64(x19 + 0x88) + 0xC8);
            L_213DCF0:
            return x0;
            L_213DD00:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x213DD04 Offset: 0x213DD04
        private static CargoBayComponent GetLocalCargoBay(DynamicCommsHandler commsHandler)
        {
            if ((*(0x3B0BEB7) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_213DD4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0BEB7) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_213DD4C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_213DD5C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_213DD5C:
            if (*(0x3B067FB) != 0) goto L_213DD7C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_213DD7C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_213DD90;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_213DD90:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_213DE28;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t1;
                goto L_213DDC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t1;
            L_213DDC4:
            t2 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t2 & 1) == 0) goto L_213DE18;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) goto L_213DDF0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_213DDF0:
            t3 = Pixelfactor.IP.Engine.UnitExtensions.IsPilottedByPlayer(x19);
            if ((t3 & 1) == 0) goto L_213DE18;
            if (x19 == 0) {
                x0 = t3;
                goto L_213DE28;
            }
            return Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(x19); // tail call
            L_213DE18:
            return 0;
            L_213DE28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x213EC70 Offset: 0x213EC70
        private static bool CanTradeCargoClass(CargoClass cargoClass)
        {
            if (cargoClass == 0) {
                x0 = cargoClass;
                goto L_213EC8C;
            }
            return (MEM8(cargoClass + 0x25) == 0 ? 1 : 0);
            L_213EC8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x213DE2C Offset: 0x213DE2C
        private static List<CommsTradeCargoItem> GetCargoItemsToSellToTarget(CargoBayComponent localCargoBay, CargoBayComponent targetCargoBay, FactionAIBase targetFactionAI)
        {
            if ((*(0x3B0BEB8) & 1) != 0) {
                x1 = targetCargoBay;
                x19 = &slot(typeof(System.Collections.Generic.List<CommsTradeCargoItem>));
                x2 = targetFactionAI;
                x21 = targetFactionAI;
                x22 = targetCargoBay;
                x23 = localCargoBay;
                goto L_213DF10;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Cargo.CommsTradeCargoItem));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<CargoClass>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<CargoClass>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int[]));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CommsTradeCargoItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CommsTradeCargoItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<CommsTradeCargoItem>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_Value()));
            *(0x3B0BEB8) = 1;
            x19 = &slot(typeof(System.Collections.Generic.List<CommsTradeCargoItem>));
            L_213DF10:
            local_18 = 0;
            local_14 = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x19));
            if (x0 == 0) goto L_213E460;
            System.Collections.Generic.List<object>.ctor(x0);
            if (localCargoBay == 0) goto L_213E460;
            t1 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.get_CargoClasses(localCargoBay);
            if (t1 == 0) {
                x0 = t1;
                goto L_213E460;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<CargoClass>);
                x19 = x0;
                x20 = t1;
                goto L_213DF88;
            }
            x0 = t1;
            x1 = typeof(System.Collections.Generic.IEnumerable<CargoClass>);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x19 = x0;
            x20 = t1;
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_213DF70:
            if (MEM64(x10 - 0x8) == x1) goto L_213DF98;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_213DF70;
            }
            L_213DF88:
            il2cpp_helper_0xB00148(x20);
            goto L_213DFA4;
            L_213DF98:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_213DFA4:
            t2 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            local_0 = x19;
            local_8 = t2;
            if (t2 == 0) {
                x0 = t2;
                goto L_213E464;
            }
            f8 = *(0x2B4363C);
            x0 = t2;
            x20 = t2;
            x24 = &slot(methodof(System.Nullable<int>..ctor()));
            x25 = &slot(typeof(System.Collections.Generic.IEnumerator<CargoClass>));
            L_213DFDC:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = local_b0;
                goto L_213E00C;
            }
            x1 = local_b0;
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_213DFF4:
            if (MEM64(x10 - 0x8) == x1) goto L_213E01C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_213DFF4;
            }
            L_213E00C:
            il2cpp_helper_0xB00148(x20);
            goto L_213E028;
            L_213E01C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_213E028:
            t3 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_213E3A0;
            }
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x25);
                goto L_213E068;
            }
            x0 = t3;
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_213E050:
            if (MEM64(x10 - 0x8) == x1) goto L_213E078;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_213E050;
            }
            L_213E068:
            il2cpp_helper_0xB00148(x20);
            goto L_213E084;
            L_213E078:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_213E084:
            t4 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t4 == 0) {
                x0 = t4;
                goto L_213E434;
            }
            if (MEM8(t4 + 0x25) != 0) {
                x0 = t4;
                goto L_213DFDC;
            }
            t5 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.GetCountOf(localCargoBay, t4);
            System.Nullable<int>.ctor((sp + 0x18), 0);
            local_14 = 0;
            if (targetCargoBay == 0) goto L_213E438;
            t6 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.get_Unit(targetCargoBay);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x26 = t4;
                x27 = t5;
                x28 = t6;
                goto L_213E0F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x26 = t4;
            x27 = t5;
            x28 = t6;
            L_213E0F4:
            if (*(0x3B067FB) != 0) goto L_213E118;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_213E118:
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.EngineASX);
                goto L_213E13C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x0 = typeof(Pixelfactor.IP.Engine.EngineASX);
            L_213E13C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_213E43C;
            }
            t7 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            t8 = Pixelfactor.IP.Engine.Factions.FactionAICargoBuySellCheck.FactionWillBuyItem(targetFactionAI, x28, x26, x27, t7, (sp + 0x14), (sp + 0x18));
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_213DFDC;
            }
            if (MEM8(x26 + 0x48) == 0) {
                x0 = t8;
                x20 = targetCargoBay;
                x22 = targetFactionAI;
                goto L_213E1F0;
            }
            if (*(0x3B0729D) != 0) goto L_213E1B0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0729D) = 1;
            L_213E1B0:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                x0 = typeof(System.Math);
                goto L_213E1C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            L_213E1C8:
            local_14 = (((int)(((float)(f9) * f8))) == 0x7f800000 ? -0x80000000 : x8);
            L_213E1F0:
            if (targetFactionAI == 0) goto L_213E440;
            if (MEM64(targetFactionAI + 0xA8) == 0) goto L_213E444;
            il2cpp_helper_0xB0E9F0(typeof(int[]));
            t9 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.GetFreeSpaceFor(targetCargoBay, x26);
            if (x0 == 0) {
                x0 = t9;
                goto L_213E448;
            }
            if (MEM32(x0 + 0x18) == 0) {
                x0 = t9;
                goto L_213E44C;
            }
            MEM32(x0 + 0x20) = t9;
            t10 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.GetCountOf(localCargoBay, x26);
            if (MEM64(x0 + 0x18) <= 1) {
                x0 = t10;
                goto L_213E450;
            }
            MEM32(x0 + 0x24) = t10;
            if (MEM64(x0 + 0x18) == 2) {
                x0 = t10;
                goto L_213E454;
            }
            MEM32(x0 + 0x28) = (MEM32(MEM64(targetFactionAI + 0xA8) + 0x160) / x25);
            if (MEM64(x0 + 0x18) < 2) {
                x0 = t10;
                x19 = MEM32(MEM64(targetFactionAI + 0xA8) + 0x160);
                x21 = targetFactionAI;
                x22 = targetCargoBay;
                x25 = x29;
                x28 = MEM32(x0 + 0x20);
                goto L_213E2CC;
            }
            if (t10 == MEM32(x0 + 0x20)) {
                x0 = t10;
                x19 = MEM32(MEM64(targetFactionAI + 0xA8) + 0x160);
                x25 = x29;
                x28 = (t10 < MEM32(x0 + 0x20) ? t10 : MEM32(x0 + 0x20));
                goto L_213E2CC;
            }
            x0 = t10;
            x19 = MEM32(MEM64(targetFactionAI + 0xA8) + 0x160);
            x25 = x29;
            x28 = (t10 < MEM32(x0 + 0x20) ? t10 : MEM32(x0 + 0x20));
            x8 = ((MEM64(x0 + 0x18) & 0xffffffff) - 2);
            x9 = (x0 + 0x28);
            L_213E2B8:
            if (x10 != x28) {
                x28 = (x10 < x28 ? x10 : x28);
                x8 = (x8 - 1);
                goto L_213E2B8;
            }
            x28 = (x10 < x28 ? x10 : x28);
            L_213E2CC:
            if (0 == 0) goto L_213E2F0;
            t11 = System.Nullable<int>.get_Value((sp + 0x18));
            x0 = t11;
            x28 = (t11 < x28 ? t11 : x28);
            L_213E2F0:
            if (x28 < 1) goto L_213DFDC;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Cargo.CommsTradeCargoItem));
            if (x0 == 0) goto L_213E458;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = x26;
            MEM32((x0 + 0x10) + 0xC) = x28;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), x26);
            MEM32(x0 + 0x18) = (((int)(((float)(f9) * f8))) == 0x7f800000 ? -0x80000000 : x8);
            MEM32(x19 + 0x1C) = (MEM32(x19 + 0x1C) + 1);
            if (MEM64(x19 + 0x10) == 0) goto L_213E45C;
            if (MEM64(x19 + 0x18) >= MEM32(MEM64(x19 + 0x10) + 0x18)) {
                x27 = x0;
                x9 = methodof(System.Collections.Generic.List<CommsTradeCargoItem>.Add());
                goto L_213E384;
            }
            MEM32(x19 + 0x18) = (MEM64(x19 + 0x18) + 1);
            MEM64((MEM64(x19 + 0x10) + MEM64(x19 + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(x19 + 0x10) + MEM64(x19 + 0x18)) + 0x20), x0);
            goto L_213DFDC;
            L_213E384:
            System.Collections.Generic.List<object>.AddWithResize(x19, x27);
            goto L_213DFDC;
            L_213E3A0:
            x22 = 0;
            L_213E3A4:
            if (targetCargoBay == 0) goto L_213E408;
            if (MEM16(MEM64(targetCargoBay) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_213E3E0;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(targetCargoBay) + 0xB0) + 8);
            x8 = MEM64(targetCargoBay);
            x9 = MEM16(MEM64(targetCargoBay) + 0x12A);
            L_213E3C8:
            if (MEM64(x10 - 0x8) == x1) goto L_213E3F0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_213E3C8;
            }
            L_213E3E0:
            il2cpp_helper_0xB00148(targetCargoBay);
            goto L_213E3FC;
            L_213E3F0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_213E3FC:
            t12 = INDIRECT_CALL(MEM64(x0))(targetCargoBay, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_213E408:
            if (x22 != 0) goto L_213E468;
            return x19;
            L_213E434:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_213E438:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_213E43C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_213E440:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_213E444:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_213E448:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_213E44C:
            il2cpp_helper_0xB0EBC8(x0);
            L_213E450:
            il2cpp_helper_0xB0EBC8(x0);
            L_213E454:
            il2cpp_helper_0xB0EBC8(x0);
            L_213E458:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_213E45C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_213E460:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_213E464:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_213E468:
            il2cpp_helper_0xAF5570(x22);
            goto L_213E4C0;
            L_213E4C0:
            goto L_213E4E0;
            L_213E4E0:
            if (x1 != 1) {
                x21 = x0;
                goto L_213E500;
            }
            t13 = __cxa_begin_catch(x0);
            t14 = __cxa_end_catch(t13);
            x0 = t14;
            x22 = MEM64(t13);
            goto L_213E3A4;
            L_213E500:
            if (targetCargoBay == 0) {
                x22 = 0;
                goto L_213E568;
            }
            x22 = 0;
            L_213E508:
            if (MEM16(MEM64(targetCargoBay) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_213E540;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(targetCargoBay) + 0xB0) + 8);
            x8 = MEM64(targetCargoBay);
            x9 = MEM16(MEM64(targetCargoBay) + 0x12A);
            L_213E528:
            if (MEM64(x10 - 0x8) == x1) goto L_213E550;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_213E528;
            }
            L_213E540:
            il2cpp_helper_0xB00148(targetCargoBay);
            goto L_213E55C;
            L_213E550:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_213E55C:
            t15 = INDIRECT_CALL(MEM64(x0))(targetCargoBay, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_213E568:
            if (x22 != 0) goto L_213E574;
            _Unwind_Resume(x21);
            L_213E574:
            il2cpp_helper_0xAF5570(x22);
            if (targetCargoBay != 0) {
                x21 = x0;
                goto L_213E508;
            }
            x21 = x0;
            goto L_213E568;
        }

        // RVA: 0x213E59C Offset: 0x213E59C
        private static List<CommsTradeCargoItem> GetCargoItemsToBuyFromTarget(CargoBayComponent localCargoBay, CargoBayComponent targetCargoBay, FactionAIBase targetFactionAI)
        {
            local_0 = localCargoBay;
            if ((*(0x3B0BEB9) & 1) != 0) {
                x1 = targetCargoBay;
                x19 = &slot(typeof(System.Collections.Generic.List<CommsTradeCargoItem>));
                x2 = targetFactionAI;
                x20 = 0x3b0b000;
                x21 = targetFactionAI;
                x22 = targetCargoBay;
                goto L_213E67C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Cargo.CommsTradeCargoItem));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<CargoClass>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<CargoClass>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int[]));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CommsTradeCargoItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CommsTradeCargoItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<CommsTradeCargoItem>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_Value()));
            *(0x3B0BEB9) = 1;
            x19 = &slot(typeof(System.Collections.Generic.List<CommsTradeCargoItem>));
            x20 = 0x3b0b000;
            L_213E67C:
            local_18 = 0;
            local_14 = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x19));
            if (x0 == 0) goto L_213EB44;
            System.Collections.Generic.List<object>.ctor(x0);
            if (targetCargoBay == 0) goto L_213EB44;
            t1 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.get_CargoClasses(targetCargoBay);
            if (t1 == 0) {
                x0 = t1;
                goto L_213EB44;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<CargoClass>);
                x20 = t1;
                x23 = x0;
                goto L_213E6F4;
            }
            x0 = t1;
            x1 = typeof(System.Collections.Generic.IEnumerable<CargoClass>);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x20 = t1;
            x23 = x0;
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_213E6DC:
            if (MEM64(x10 - 0x8) == x1) goto L_213E704;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_213E6DC;
            }
            L_213E6F4:
            il2cpp_helper_0xB00148(x20);
            goto L_213E710;
            L_213E704:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_213E710:
            t2 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            local_8 = x23;
            if (t2 == 0) {
                x0 = t2;
                x20 = t2;
                goto L_213EB48;
            }
            x0 = t2;
            x20 = t2;
            x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x27 = 0x3b06000;
            x28 = &slot(typeof(System.Collections.Generic.IEnumerator<CargoClass>));
            L_213E73C:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = typeof(System.Collections.IEnumerator);
                goto L_213E774;
            }
            x1 = typeof(System.Collections.IEnumerator);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_213E75C:
            if (MEM64(x10 - 0x8) == x1) goto L_213E784;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_213E75C;
            }
            L_213E774:
            il2cpp_helper_0xB00148(x20);
            goto L_213E790;
            L_213E784:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_213E790:
            t3 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_213EA88;
            }
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x28);
                goto L_213E7D0;
            }
            x0 = t3;
            x1 = MEM64(x28);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_213E7B8:
            if (MEM64(x10 - 0x8) == x1) goto L_213E7E0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_213E7B8;
            }
            L_213E7D0:
            il2cpp_helper_0xB00148(x20);
            goto L_213E7EC;
            L_213E7E0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_213E7EC:
            t4 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t4 == 0) {
                x0 = t4;
                goto L_213EB18;
            }
            if (MEM8(t4 + 0x25) != 0) {
                x0 = t4;
                goto L_213E73C;
            }
            System.Nullable<int>.ctor((sp + 0x18), 0);
            local_14 = 0;
            t5 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.get_Unit(targetCargoBay);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x25 = t4;
                x26 = t5;
                goto L_213E844;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x25 = t4;
            x26 = t5;
            L_213E844:
            if (MEM8(x27 + 0x7FB) != 0) goto L_213E85C;
            IL2CPP_RUNTIME_CLASS_INIT(x24);
            MEM8(x27 + 0x7FB) = 1;
            L_213E85C:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_213E870;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_213E870:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_213EB1C;
            }
            t6 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            t7 = Pixelfactor.IP.Engine.Factions.FactionAICargoBuySellCheck.FactionWillSellItem(targetFactionAI, x26, x25, t6, (sp + 0x14), (sp + 0x18));
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_213E73C;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_213E8B8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_213E8B8:
            if (MEM8(x27 + 0x7FB) != 0) goto L_213E8D0;
            IL2CPP_RUNTIME_CLASS_INIT(x24);
            MEM8(x27 + 0x7FB) = 1;
            L_213E8D0:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_213E8E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_213E8E4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_213EB20;
            }
            t8 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t8 == 0) {
                x0 = t8;
                goto L_213EB24;
            }
            il2cpp_helper_0xB0E9F0(typeof(int[]));
            if (localCargoBay == 0) {
                x0 = localCargoBay;
                goto L_213EB28;
            }
            t9 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.GetFreeSpaceFor(localCargoBay, x25);
            if (x0 == 0) {
                x0 = t9;
                goto L_213EB2C;
            }
            if (MEM32(x0 + 0x18) == 0) {
                x0 = t9;
                goto L_213EB30;
            }
            MEM32(x0 + 0x20) = t9;
            t10 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.GetCountOf(targetCargoBay, x25);
            if (MEM64(x0 + 0x18) <= 1) {
                x0 = t10;
                goto L_213EB34;
            }
            MEM32(x0 + 0x24) = t10;
            if (MEM64(x0 + 0x18) == 2) {
                x0 = t10;
                goto L_213EB38;
            }
            MEM32(x0 + 0x28) = (MEM32(t8 + 0x160) / x23);
            if (MEM64(x0 + 0x18) < 2) {
                x0 = t10;
                x19 = MEM32(x0 + 0x20);
                x21 = x29;
                goto L_213E9B4;
            }
            if (t10 == MEM32(x0 + 0x20)) {
                x0 = t10;
                x19 = (t10 < MEM32(x0 + 0x20) ? t10 : MEM32(x0 + 0x20));
                x21 = x29;
                goto L_213E9B4;
            }
            x0 = t10;
            x19 = (t10 < MEM32(x0 + 0x20) ? t10 : MEM32(x0 + 0x20));
            x21 = x29;
            x8 = ((MEM64(x0 + 0x18) & 0xffffffff) - 2);
            x9 = (x0 + 0x28);
            L_213E9A0:
            if (x10 != x19) {
                x19 = (x10 < x19 ? x10 : x19);
                x8 = (x8 - 1);
                goto L_213E9A0;
            }
            x19 = (x10 < x19 ? x10 : x19);
            L_213E9B4:
            if (0 == 0) goto L_213E9D8;
            t11 = System.Nullable<int>.get_Value((sp + 0x18));
            x0 = t11;
            x19 = (t11 < x19 ? t11 : x19);
            L_213E9D8:
            if (x19 < 1) goto L_213E73C;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.Options.Cargo.CommsTradeCargoItem));
            if (x0 == 0) goto L_213EB3C;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = x25;
            MEM32((x0 + 0x10) + 0xC) = x19;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), x25);
            MEM32(x0 + 0x18) = 0;
            MEM32(x23 + 0x1C) = (MEM32(x23 + 0x1C) + 1);
            if (MEM64(x23 + 0x10) == 0) goto L_213EB40;
            if (MEM64(x23 + 0x18) >= MEM32(MEM64(x23 + 0x10) + 0x18)) {
                x26 = x0;
                x9 = methodof(System.Collections.Generic.List<CommsTradeCargoItem>.Add());
                goto L_213EA6C;
            }
            MEM32(x23 + 0x18) = (MEM64(x23 + 0x18) + 1);
            MEM64((MEM64(x23 + 0x10) + MEM64(x23 + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(x23 + 0x10) + MEM64(x23 + 0x18)) + 0x20), x0);
            goto L_213E73C;
            L_213EA6C:
            System.Collections.Generic.List<object>.AddWithResize(x23, x26);
            goto L_213E73C;
            L_213EA88:
            x22 = 0;
            L_213EA8C:
            if (x20 == 0) goto L_213EAF0;
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_213EAC8;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_213EAB0:
            if (MEM64(x10 - 0x8) == x1) goto L_213EAD8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_213EAB0;
            }
            L_213EAC8:
            il2cpp_helper_0xB00148(x20);
            goto L_213EAE4;
            L_213EAD8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_213EAE4:
            t12 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_213EAF0:
            if (x22 != 0) goto L_213EB4C;
            return x23;
            L_213EB18:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_213EB1C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_213EB20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_213EB24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_213EB28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_213EB2C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_213EB30:
            il2cpp_helper_0xB0EBC8(x0);
            L_213EB34:
            il2cpp_helper_0xB0EBC8(x0);
            L_213EB38:
            il2cpp_helper_0xB0EBC8(x0);
            L_213EB3C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_213EB40:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_213EB44:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_213EB48:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_213EB4C:
            il2cpp_helper_0xAF5570(x22);
            goto L_213EBA4;
            L_213EBA4:
            goto L_213EBC4;
            L_213EBC4:
            if (x1 != 1) {
                x21 = x0;
                goto L_213EBE4;
            }
            t13 = __cxa_begin_catch(x0);
            t14 = __cxa_end_catch(t13);
            x0 = t14;
            x22 = MEM64(t13);
            goto L_213EA8C;
            L_213EBE4:
            if (x20 == 0) {
                x22 = 0;
                goto L_213EC4C;
            }
            x22 = 0;
            L_213EBEC:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_213EC24;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_213EC0C:
            if (MEM64(x10 - 0x8) == x1) goto L_213EC34;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_213EC0C;
            }
            L_213EC24:
            il2cpp_helper_0xB00148(x20);
            goto L_213EC40;
            L_213EC34:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_213EC40:
            t15 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_213EC4C:
            if (x22 != 0) goto L_213EC58;
            _Unwind_Resume(x21);
            L_213EC58:
            il2cpp_helper_0xAF5570(x22);
            if (x20 != 0) {
                x21 = x0;
                goto L_213EBEC;
            }
            x21 = x0;
            goto L_213EC4C;
        }
    }
}
