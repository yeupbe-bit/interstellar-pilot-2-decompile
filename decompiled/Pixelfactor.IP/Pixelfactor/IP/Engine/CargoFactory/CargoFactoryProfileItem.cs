// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.CargoFactory
// TypeDefIndex: 2268
// ============================================================================
namespace Pixelfactor.IP.Engine.CargoFactory
{
    public class CargoFactoryProfileItem
    {
        // ---- Fields ----
        private float productionTime; // 0x10
        public List<CargoFactoryProfileItemInput> Inputs; // 0x18
        public List<CargoFactoryProfileItemOutput> Outputs; // 0x20
        public float ProfitPerCycle; // 0x28
        public float ProfitPerMinute; // 0x2C
        public float RevenueMultiplier; // 0x30
        public float ProductionTimeMultiplier; // 0x34
        public float ProductionVolumeMultiplier; // 0x38

        // ---- Methods ----

        // RVA: 0x2145774 Offset: 0x2145774
        public float get_ProductionTime()
        {
            return this;
        }

        // RVA: 0x214577C Offset: 0x214577C
        public void set_ProductionTime(float value)
        {
            this.productionTime = f0;
            return;
        }

        // RVA: 0x2144384 Offset: 0x2144384
        public bool get_IsConverter()
        {
            if ((*(0x3B0BEFE) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21443BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoFactoryProfileItemOutput>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoFactoryProfileItemInput>.get_Count()));
            *(0x3B0BEFE) = 1;
            L_21443BC:
            if (this.Inputs == 0) goto L_21443F8;
            if (MEM32(this.Inputs + 0x18) < 1) goto L_21443E8;
            if (this.Outputs == 0) goto L_21443F8;
            x0 = (MEM32(this.Outputs + 0x18) > 0 ? 1 : 0);
            goto L_21443EC;
            L_21443E8:
            x0 = 0;
            L_21443EC:
            return x0;
            L_21443F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2144310 Offset: 0x2144310
        public bool get_IsConsumer()
        {
            if ((*(0x3B0BEFF) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2144348;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoFactoryProfileItemOutput>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoFactoryProfileItemInput>.get_Count()));
            *(0x3B0BEFF) = 1;
            L_2144348:
            if (this.Outputs == 0) goto L_2144380;
            if (MEM32(this.Outputs + 0x18) == 0) goto L_2144360;
            x0 = 0;
            goto L_2144374;
            L_2144360:
            if (this.Inputs == 0) goto L_2144380;
            x0 = (MEM32(this.Inputs + 0x18) > 0 ? 1 : 0);
            L_2144374:
            return x0;
            L_2144380:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2145784 Offset: 0x2145784
        public int GetBaseCostOfInputs()
        {
            if ((*(0x3B0BF00) & 1) != 0) {
                x19 = this;
                goto L_21457D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemInput>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemInput>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemInput>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoFactoryProfileItemInput>.GetEnumerator()));
            *(0x3B0BF00) = 1;
            L_21457D8:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.Inputs == 0) {
                x0 = this.Inputs;
                goto L_2145864;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.Inputs);
            x0 = t1;
            x19 = 0;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemInput>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemInput>.MoveNext()));
            L_2145810:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_214583C;
            }
            if (0 == 0) {
                x0 = t2;
                goto L_214585C;
            }
            if (*(0x10) == 0) {
                x0 = t2;
                goto L_2145860;
            }
            x0 = t2;
            x19 = (MEM32(*(0x10) + 0x28) + x19);
            goto L_2145810;
            L_214583C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_2145848:
            return x19;
            L_214585C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2145860:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2145864:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2145870;
            L_2145870:
            if (x1 != 1) {
                x20 = x0;
                goto L_21458AC;
            }
            t3 = __cxa_begin_catch(x0);
            t4 = __cxa_end_catch(t3);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t3) == 0) goto L_2145848;
            il2cpp_helper_0xAF5570(MEM64(t3));
            x20 = x0;
            L_21458AC:
            x21 = 0;
            goto L_21458B8;
            L_21458B8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x21 != 0) goto L_21458D8;
            _Unwind_Resume(x20);
            L_21458D8:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x21458E4 Offset: 0x21458E4
        public int GetBaseCostOfOutputs()
        {
            if ((*(0x3B0BF01) & 1) != 0) {
                x19 = this;
                goto L_2145938;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemOutput>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemOutput>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemOutput>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoFactoryProfileItemOutput>.GetEnumerator()));
            *(0x3B0BF01) = 1;
            L_2145938:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.Outputs == 0) {
                x0 = this.Outputs;
                goto L_21459C4;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.Outputs);
            x0 = t1;
            x19 = 0;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemOutput>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemOutput>.MoveNext()));
            L_2145970:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_214599C;
            }
            if (0 == 0) {
                x0 = t2;
                goto L_21459BC;
            }
            if (*(0x10) == 0) {
                x0 = t2;
                goto L_21459C0;
            }
            x0 = t2;
            x19 = (MEM32(*(0x10) + 0x28) + x19);
            goto L_2145970;
            L_214599C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_21459A8:
            return x19;
            L_21459BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21459C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21459C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_21459D0;
            L_21459D0:
            if (x1 != 1) {
                x20 = x0;
                goto L_2145A0C;
            }
            t3 = __cxa_begin_catch(x0);
            t4 = __cxa_end_catch(t3);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t3) == 0) goto L_21459A8;
            il2cpp_helper_0xAF5570(MEM64(t3));
            x20 = x0;
            L_2145A0C:
            x21 = 0;
            goto L_2145A18;
            L_2145A18:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x21 != 0) goto L_2145A38;
            _Unwind_Resume(x20);
            L_2145A38:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2145A44 Offset: 0x2145A44
        public float CalculateMinProfitPerCycle(EngineEconomySettings ec)
        {
            if ((*(0x3B0BF02) & 1) != 0) {
                x1 = ec;
                x19 = ec;
                x20 = this;
                x21 = 0x3b0b000;
                goto L_2145AD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemInput>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemOutput>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemOutput>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemInput>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemOutput>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemInput>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoFactoryProfileItemOutput>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoFactoryProfileItemInput>.GetEnumerator()));
            *(0x3B0BF02) = 1;
            x21 = 0x3b0b000;
            L_2145AD8:
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            t1 = Pixelfactor.IP.Engine.CargoFactory.CargoFactoryProfileItem.get_IsConsumer(this);
            if ((t1 & 1) == 0) {
                f8 = 0;
                x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemInput>.MoveNext()));
                x24 = &slot(methodof(System.Collections.Generic.List<CargoFactoryProfileItemInput>.GetEnumerator()));
                goto L_2145BE4;
            }
            if (this.Inputs == 0) {
                f8 = 0;
                x0 = this.Inputs;
                x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemInput>.MoveNext()));
                x24 = &slot(methodof(System.Collections.Generic.List<CargoFactoryProfileItemInput>.GetEnumerator()));
                goto L_2145D00;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(this.Inputs);
            local_40 = local_8;
            local_50 = local_18;
            f8 = 0;
            x0 = t2;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemInput>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemInput>.MoveNext()));
            x24 = &slot(methodof(System.Collections.Generic.List<CargoFactoryProfileItemInput>.GetEnumerator()));
            L_2145B38:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_2145B88;
            }
            if (local_18 == 0) {
                x0 = t3;
                goto L_2145B94;
            }
            if (MEM64(local_18 + 0x10) == 0) {
                x0 = t3;
                goto L_2145B98;
            }
            if (ec == 0) {
                x0 = t3;
                goto L_2145B90;
            }
            f8 = (f8 + (((MEM32(ec + 0xA4) * (float)(MEM32(MEM64(local_18 + 0x10) + 0x28))) * this.RevenueMultiplier) * (float)(MEM32(local_18 + 0x18))));
            x0 = t3;
            goto L_2145B38;
            L_2145B88:
            x0 = (sp + 0x40);
            goto L_2145C5C;
            L_2145B90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2145B94:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2145B98:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2145BB0;
            L_2145BB0:
            if (x1 != 1) {
                x21 = x0;
                goto L_2145D04;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t4) != 0) {
                x21 = x0;
                x22 = MEM64(t4);
                goto L_2145D70;
            }
            x21 = x0;
            L_2145BE4:
            if (this.Outputs == 0) {
                x0 = this.Outputs;
                goto L_2145D00;
            }
            t6 = System.Collections.Generic.List<object>.GetEnumerator(this.Outputs);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t6;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemOutput>.Dispose()));
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemOutput>.MoveNext()));
            L_2145C20:
            t7 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_2145C58;
            }
            t8 = Pixelfactor.IP.Engine.CargoFactory.CargoFactoryProfileItem.CalculateItemMinOutputRevenue(t7, ec, x21);
            if (x21 == 0) goto L_2145CFC;
            f8 = (f8 + (t8 * (float)(MEM32(x21 + 0x18))));
            goto L_2145C20;
            L_2145C58:
            x0 = (sp + 0x20);
            L_2145C5C:
            System.Collections.Generic.List.Enumerator<object>.Dispose(x0);
            L_2145C64:
            if (this.Inputs == 0) {
                x0 = this.Inputs;
                goto L_2145D00;
            }
            t9 = System.Collections.Generic.List<object>.GetEnumerator(this.Inputs);
            local_40 = local_8;
            local_50 = local_18;
            f9 = 0;
            x0 = t9;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemInput>.Dispose()));
            L_2145C94:
            t10 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t10 & 1) == 0) {
                x0 = t10;
                goto L_2145CCC;
            }
            t11 = Pixelfactor.IP.Engine.CargoFactory.CargoFactoryProfileItem.CalculateItemMaxInputCost(t10, ec, this);
            if (this == 0) goto L_2145CF8;
            f9 = (f9 + (t11 * (float)(this.Inputs)));
            goto L_2145C94;
            L_2145CCC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            L_2145CD8:
            return x0;
            L_2145CF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2145CFC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2145D00:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2145D04:
            x22 = 0;
            goto L_2145D18;
            L_2145D18:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x22 == 0) goto L_2145DF8;
            il2cpp_helper_0xAF5570(x22);
            L_2145D3C:
            if (x1 != 1) {
                x21 = x0;
                goto L_2145D78;
            }
            t12 = __cxa_begin_catch(x0);
            t13 = __cxa_end_catch(t12);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t12) == 0) {
                x21 = x0;
                goto L_2145C64;
            }
            x21 = x0;
            x22 = MEM64(t12);
            L_2145D70:
            il2cpp_helper_0xAF5570(x22);
            L_2145D78:
            x22 = 0;
            goto L_2145D84;
            L_2145D84:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x22 == 0) goto L_2145DF8;
            il2cpp_helper_0xAF5570(x22);
            L_2145DA8:
            if (x1 != 1) {
                x21 = x0;
                goto L_2145DDC;
            }
            t14 = __cxa_begin_catch(x0);
            t15 = __cxa_end_catch(t14);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t14) == 0) goto L_2145CD8;
            il2cpp_helper_0xAF5570(MEM64(t14));
            x21 = x0;
            L_2145DDC:
            x19 = 0;
            goto L_2145DE8;
            L_2145DE8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x19 != 0) goto L_2145E00;
            L_2145DF8:
            _Unwind_Resume(x21);
            L_2145E00:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2144080 Offset: 0x2144080
        public float CalculateMaxCostOfInputs(EngineEconomySettings ec)
        {
            if ((*(0x3B0BF03) & 1) != 0) {
                x1 = ec;
                x19 = ec;
                x20 = this;
                x21 = 0x3b0b000;
                goto L_21440DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemInput>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemInput>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemInput>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoFactoryProfileItemInput>.GetEnumerator()));
            *(0x3B0BF03) = 1;
            x21 = 0x3b0b000;
            L_21440DC:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.Inputs == 0) {
                x0 = this.Inputs;
                goto L_214415C;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.Inputs);
            f8 = 0;
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemInput>.MoveNext()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemInput>.Dispose()));
            L_2144114:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2144138;
            }
            t3 = Pixelfactor.IP.Engine.CargoFactory.CargoFactoryProfileItem.CalculateItemMaxInputCost(t2, ec, 0);
            f8 = (f8 + t3);
            goto L_2144114;
            L_2144138:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_2144144:
            return x0;
            L_214415C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2144164:
            if (x1 != 1) {
                x20 = x0;
                goto L_2144198;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) == 0) goto L_2144144;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x20 = x0;
            L_2144198:
            x19 = 0;
            goto L_21441A4;
            L_21441A4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x19 != 0) goto L_21441BC;
            _Unwind_Resume(x20);
            L_21441BC:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x21441C8 Offset: 0x21441C8
        public float CalculateMinOutputRevenue(EngineEconomySettings ec)
        {
            if ((*(0x3B0BF04) & 1) != 0) {
                x1 = ec;
                x19 = ec;
                x20 = this;
                x21 = 0x3b0b000;
                goto L_2144224;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemOutput>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemOutput>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemOutput>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoFactoryProfileItemOutput>.GetEnumerator()));
            *(0x3B0BF04) = 1;
            x21 = 0x3b0b000;
            L_2144224:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.Outputs == 0) {
                x0 = this.Outputs;
                goto L_21442A4;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.Outputs);
            f8 = 0;
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemOutput>.MoveNext()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemOutput>.Dispose()));
            L_214425C:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2144280;
            }
            t3 = Pixelfactor.IP.Engine.CargoFactory.CargoFactoryProfileItem.CalculateItemMinOutputRevenue(t2, ec, 0);
            f8 = (f8 + t3);
            goto L_214425C;
            L_2144280:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_214428C:
            return x0;
            L_21442A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21442AC:
            if (x1 != 1) {
                x20 = x0;
                goto L_21442E0;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) == 0) goto L_214428C;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x20 = x0;
            L_21442E0:
            x19 = 0;
            goto L_21442EC;
            L_21442EC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x19 != 0) goto L_2144304;
            _Unwind_Resume(x20);
            L_2144304:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2145E0C Offset: 0x2145E0C
        private float CalculateItemMinOutputRevenue(EngineEconomySettings ec, CargoFactoryProfileItemOutput output)
        {
            if (output == 0) {
                x0 = this;
                x1 = ec;
                x2 = output;
                goto L_2145E38;
            }
            if (MEM64(output + 0x10) == 0) goto L_2145E38;
            if (ec == 0) goto L_2145E38;
            return this;
            L_2145E38:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x2145E3C Offset: 0x2145E3C
        private float CalculateItemMaxInputCost(EngineEconomySettings ec, CargoFactoryProfileItemInput input)
        {
            if (input == 0) {
                x0 = this;
                x1 = ec;
                x2 = input;
                goto L_2145E68;
            }
            if (MEM64(input + 0x10) == 0) goto L_2145E68;
            if (ec == 0) goto L_2145E68;
            return this;
            L_2145E68:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x2145E6C Offset: 0x2145E6C
        public void .ctor()
        {
            if ((*(0x3B0BF05) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<CargoFactoryProfileItemInput>));
                goto L_2145EC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoFactoryProfileItemInput>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoFactoryProfileItemOutput>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<CargoFactoryProfileItemInput>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<CargoFactoryProfileItemOutput>));
            *(0x3B0BF05) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<CargoFactoryProfileItemInput>));
            L_2145EC4:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2145F54;
            System.Collections.Generic.List<object>.ctor(x0);
            this.Inputs = x0;
            IL2CPP_WRITE_BARRIER((this + 0x18), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<CargoFactoryProfileItemOutput>));
            if (x0 == 0) goto L_2145F54;
            System.Collections.Generic.List<object>.ctor(x0);
            this.Outputs = x0;
            IL2CPP_WRITE_BARRIER((this + 0x20), x0);
            this.ProductionVolumeMultiplier = 0x3f800000;
            this.ProfitPerCycle = *(0x2B45070);
            System.Object.ctor(this); // tail call
            return;
            L_2145F54:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
