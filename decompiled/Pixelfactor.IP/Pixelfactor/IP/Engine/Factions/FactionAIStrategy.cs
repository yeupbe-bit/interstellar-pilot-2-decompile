// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Factions
// TypeDefIndex: 1950
// ============================================================================
namespace Pixelfactor.IP.Engine.Factions
{
    public class FactionAIStrategy
    {
        // ---- Fields ----
        private FactionStrategy primaryStrategy; // 0x10
        private Dictionary<FactionStrategy, FactionAIStrategyItem> actionableStrategies; // 0x18
        private float totalWeight; // 0x20
        private FactionStrategy strategyFlags; // 0x24
        private FactionStrategy actionableStrategyFlags; // 0x28
        private List<FactionAIStrategyItem> strategies; // 0x30

        // ---- Methods ----

        // RVA: 0x20EBD50 Offset: 0x20EBD50
        public FactionStrategy get_PrimaryStrategy()
        {
            return this.primaryStrategy;
        }

        // RVA: 0x20EBD58 Offset: 0x20EBD58
        public List<FactionAIStrategyItem> get_Strategies()
        {
            return this.strategies;
        }

        // RVA: 0x20EBD60 Offset: 0x20EBD60
        public float get_TotalWeight()
        {
            return this;
        }

        // RVA: 0x20EBD68 Offset: 0x20EBD68
        public FactionStrategy get_StrategyFlags()
        {
            return this.strategyFlags;
        }

        // RVA: 0x20EBD70 Offset: 0x20EBD70
        public FactionStrategy get_ActionableStrategyFlags()
        {
            return this.actionableStrategyFlags;
        }

        // RVA: 0x20EBD78 Offset: 0x20EBD78
        public void Compile()
        {
            if ((*(0x3B0BBB4) & 1) != 0) {
                x19 = this;
                goto L_20EBDFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<FactionStrategy, FactionAIStrategyItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<FactionStrategy, FactionAIStrategyItem>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<FactionStrategy, FactionAIStrategyItem>.ContainsKey()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionAIStrategyItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionAIStrategyItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionAIStrategyItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionAIStrategyItem>.GetEnumerator()));
            *(0x3B0BBB4) = 1;
            L_20EBDFC:
            local_20 = f0;
            local_28 = f0;
            this.primaryStrategy = 0;
            this.actionableStrategyFlags = 0;
            this.totalWeight = 0;
            if (this.actionableStrategies == 0) {
                x0 = this.actionableStrategies;
                goto L_20EBF3C;
            }
            System.Collections.Generic.Dictionary<Int32Enum, FactionAIStrategyItem>.Clear(this.actionableStrategies);
            if (this.strategies == 0) {
                x0 = this.strategies;
                goto L_20EBF3C;
            }
            t1 = System.Collections.Generic.List<FactionAIStrategyItem>.GetEnumerator(this.strategies);
            local_20 = local_0;
            local_28 = local_8;
            f8 = 0;
            x0 = t1;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<FactionAIStrategyItem>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<FactionAIStrategyItem>.MoveNext()));
            x24 = &slot(methodof(System.Collections.Generic.Dictionary<FactionStrategy, FactionAIStrategyItem>.ContainsKey()));
            x25 = &slot(methodof(System.Collections.Generic.Dictionary<FactionStrategy, FactionAIStrategyItem>.Add()));
            L_20EBE70:
            t2 = System.Collections.Generic.List.Enumerator<FactionAIStrategyItem>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20EBF14;
            }
            if (0 <= 0) {
                x0 = t2;
                goto L_20EBE70;
            }
            this.totalWeight = (this.totalWeight + 0);
            this.strategyFlags = (this.strategyFlags | 0x3b0b000);
            if (f8 < 0) {
                f0 = 0;
                x0 = t2;
                x20 = 0x3b0b000;
                goto L_20EBEC0;
            }
            if (this.primaryStrategy != 0) {
                x0 = t2;
                x20 = 0x3b0b000;
                goto L_20EBEC8;
            }
            f0 = 0;
            x0 = t2;
            x20 = 0x3b0b000;
            L_20EBEC0:
            this.primaryStrategy = x20;
            f8 = f0;
            L_20EBEC8:
            if ((x21 & 0xff) == 0) goto L_20EBE70;
            this.actionableStrategyFlags = (this.actionableStrategyFlags | x20);
            if (this.actionableStrategies == 0) {
                x0 = this.actionableStrategies;
                goto L_20EBF40;
            }
            t3 = System.Collections.Generic.Dictionary<Int32Enum, FactionAIStrategyItem>.ContainsKey(this.actionableStrategies, x20);
            if ((t3 & 1) != 0) {
                x0 = t3;
                goto L_20EBE70;
            }
            if (this.actionableStrategies == 0) {
                x0 = this.actionableStrategies;
                goto L_20EBF44;
            }
            System.Collections.Generic.Dictionary<Int32Enum, FactionAIStrategyItem>.Add(this.actionableStrategies, x20, x20);
            goto L_20EBE70;
            L_20EBF14:
            System.Collections.Generic.List.Enumerator<FactionAIStrategyItem>.Dispose((sp + 0x20));
            L_20EBF20:
            return;
            L_20EBF3C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20EBF40:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20EBF44:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20EBF58;
            L_20EBF58:
            if (x1 != 1) {
                x19 = x0;
                goto L_20EBF8C;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<FactionAIStrategyItem>.Dispose((sp + 0x20));
            if (MEM64(t4) == 0) goto L_20EBF20;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x19 = x0;
            L_20EBF8C:
            x20 = 0;
            goto L_20EBF98;
            L_20EBF98:
            System.Collections.Generic.List.Enumerator<FactionAIStrategyItem>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_20EBFB0;
            _Unwind_Resume(x19);
            L_20EBFB0:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20EBFBC Offset: 0x20EBFBC
        public bool IsStrategyActionable(FactionStrategy strategy)
        {
            if ((*(0x3B0BBB5) & 1) != 0) {
                x1 = strategy;
                x19 = strategy;
                x20 = this;
                x21 = 0x3b0b000;
                goto L_20EC014;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionAIStrategyItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionAIStrategyItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionAIStrategyItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionAIStrategyItem>.GetEnumerator()));
            *(0x3B0BBB5) = 1;
            x21 = 0x3b0b000;
            L_20EC014:
            local_20 = f0;
            local_28 = f0;
            if (this.strategies == 0) {
                x0 = this.strategies;
                goto L_20EC0B4;
            }
            t1 = System.Collections.Generic.List<FactionAIStrategyItem>.GetEnumerator(this.strategies);
            local_20 = local_0;
            local_28 = local_8;
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<FactionAIStrategyItem>.MoveNext()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<FactionAIStrategyItem>.Dispose()));
            L_20EC050:
            t2 = System.Collections.Generic.List.Enumerator<FactionAIStrategyItem>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20EC084;
            }
            if (local_30 != strategy) {
                x0 = t2;
                goto L_20EC050;
            }
            if ((local_38 & 0xff) == 0) {
                x0 = t2;
                goto L_20EC050;
            }
            x0 = t2;
            x19 = 1;
            x20 = 4;
            goto L_20EC08C;
            L_20EC084:
            x19 = 0;
            x20 = 5;
            L_20EC08C:
            System.Collections.Generic.List.Enumerator<FactionAIStrategyItem>.Dispose((sp + 0x20));
            L_20EC098:
            return (x19 & (x20 == 4 ? 1 : 0));
            L_20EC0B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            if (x1 != 1) {
                x20 = x0;
                goto L_20EC0EC;
            }
            t3 = __cxa_begin_catch(x0);
            t4 = __cxa_end_catch(t3);
            System.Collections.Generic.List.Enumerator<FactionAIStrategyItem>.Dispose((sp + 0x20));
            if (MEM64(t3) != 0) {
                x19 = MEM64(t3);
                goto L_20EC0F4;
            }
            x19 = MEM64(t3);
            x20 = 0;
            goto L_20EC098;
            L_20EC0EC:
            x19 = 0;
            goto L_20EC100;
            L_20EC0F4:
            il2cpp_helper_0xAF5570(x19);
            x20 = x0;
            L_20EC100:
            System.Collections.Generic.List.Enumerator<FactionAIStrategyItem>.Dispose((sp + 0x20));
            if (x19 != 0) goto L_20EC118;
            _Unwind_Resume(x20);
            L_20EC118:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20EC124 Offset: 0x20EC124
        public Nullable<FactionAIStrategyItem> GetActionableStrategyItem(FactionStrategy strategy)
        {
            if ((*(0x3B0BBB6) & 1) != 0) {
                x1 = strategy;
                x19 = strategy;
                x20 = this;
                x21 = 0x3b0b000;
                goto L_20EC18C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionAIStrategyItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionAIStrategyItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionAIStrategyItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionAIStrategyItem>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<FactionAIStrategyItem>..ctor()));
            *(0x3B0BBB6) = 1;
            x21 = 0x3b0b000;
            L_20EC18C:
            local_20 = f0;
            local_28 = f0;
            if (this.strategies == 0) {
                x0 = this.strategies;
                goto L_20EC240;
            }
            t1 = System.Collections.Generic.List<FactionAIStrategyItem>.GetEnumerator(this.strategies);
            local_20 = local_0;
            local_28 = local_8;
            x0 = t1;
            x20 = &slot(methodof(System.Nullable<FactionAIStrategyItem>..ctor()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<FactionAIStrategyItem>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<FactionAIStrategyItem>.MoveNext()));
            L_20EC1D0:
            t2 = System.Collections.Generic.List.Enumerator<FactionAIStrategyItem>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20EC210;
            }
            if (local_30 != strategy) {
                x0 = t2;
                goto L_20EC1D0;
            }
            if ((local_38 & 0xff) == 0) {
                x0 = t2;
                x2 = local_38;
                goto L_20EC1D0;
            }
            local_0 = 0;
            local_8 = 0;
            System.Nullable<FactionAIStrategyItem>.ctor(sp, local_30);
            goto L_20EC218;
            L_20EC210:
            x19 = 0;
            x20 = 0;
            L_20EC218:
            System.Collections.Generic.List.Enumerator<FactionAIStrategyItem>.Dispose((sp + 0x20));
            L_20EC224:
            return x19;
            L_20EC240:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20EC248:
            if (x1 != 1) {
                x20 = x0;
                goto L_20EC27C;
            }
            t3 = __cxa_begin_catch(x0);
            t4 = __cxa_end_catch(t3);
            System.Collections.Generic.List.Enumerator<FactionAIStrategyItem>.Dispose((sp + 0x20));
            if (MEM64(t3) != 0) {
                x19 = MEM64(t3);
                goto L_20EC284;
            }
            x19 = MEM64(t3);
            x20 = 0;
            goto L_20EC224;
            L_20EC27C:
            x19 = 0;
            goto L_20EC290;
            L_20EC284:
            il2cpp_helper_0xAF5570(x19);
            x20 = x0;
            L_20EC290:
            System.Collections.Generic.List.Enumerator<FactionAIStrategyItem>.Dispose((sp + 0x20));
            if (x19 != 0) goto L_20EC2A8;
            _Unwind_Resume(x20);
            L_20EC2A8:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20EC2B4 Offset: 0x20EC2B4
        public Dictionary<FactionStrategy, FactionAIStrategyItem> get_ActionableStrategies()
        {
            return this.actionableStrategies;
        }

        // RVA: 0x20EC2BC Offset: 0x20EC2BC
        public void .ctor()
        {
            if ((*(0x3B0BBB7) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.Dictionary<FactionStrategy, FactionAIStrategyItem>));
                goto L_20EC314;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<FactionStrategy, FactionAIStrategyItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<FactionStrategy, FactionAIStrategyItem>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionAIStrategyItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<FactionAIStrategyItem>));
            *(0x3B0BBB7) = 1;
            x21 = &slot(typeof(System.Collections.Generic.Dictionary<FactionStrategy, FactionAIStrategyItem>));
            L_20EC314:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_20EC398;
            System.Collections.Generic.Dictionary<Int32Enum, FactionAIStrategyItem>.ctor(x0, 8);
            this.actionableStrategies = x0;
            IL2CPP_WRITE_BARRIER((this + 0x18), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<FactionAIStrategyItem>));
            if (x0 == 0) goto L_20EC398;
            System.Collections.Generic.List<FactionAIStrategyItem>.ctor(x0, 4);
            this.strategies = x0;
            IL2CPP_WRITE_BARRIER((this + 0x30), x0);
            System.Object.ctor(this); // tail call
            return;
            L_20EC398:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
