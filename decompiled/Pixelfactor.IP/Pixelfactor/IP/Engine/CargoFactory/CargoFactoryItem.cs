// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.CargoFactory
// TypeDefIndex: 2266
// ============================================================================
namespace Pixelfactor.IP.Engine.CargoFactory
{
    public class CargoFactoryItem
    {
        // ---- Fields ----
        private CargoFactoryProfileItem profile; // 0x10
        private float productionElapsed; // 0x18
        private CargoFactoryItemState state; // 0x1C
        private UnitCargoFactory cargoFactory; // 0x20
        private float cargoVolumeForInputs; // 0x28
        private float cargoVolumeForOuputs; // 0x2C
        private float nextUpdateTime; // 0x30
        private const float updateFrequency = 2;

        // ---- Methods ----

        // RVA: 0x21443FC Offset: 0x21443FC
        public bool get_IsConverter()
        {
            if (this.profile == 0) {
                x0 = this.profile;
                goto L_2144410;
            }
            return Pixelfactor.IP.Engine.CargoFactory.CargoFactoryProfileItem.get_IsConverter(this.profile); // tail call
            L_2144410:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2144414 Offset: 0x2144414
        public override string ToString()
        {
            if ((*(0x3B0BEF2) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2144440;
            }
            IL2CPP_RUNTIME_CLASS_INIT("[CargoFactoryItem Unit: {0}]" /* string literal */);
            *(0x3B0BEF2) = 1;
            L_2144440:
            if (this.cargoFactory == 0) goto L_2144470;
            if (MEM64(this.cargoFactory + 0x20) == 0) goto L_2144470;
            return System.String.Format("[CargoFactoryItem Unit: {0}]" /* string literal */, MEM64(MEM64(this.cargoFactory + 0x20) + 0x188)); // tail call
            L_2144470:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2144490 Offset: 0x2144490
        public void Init(UnitCargoFactory cargoFactory)
        {
            this.cargoFactory = cargoFactory;
            IL2CPP_WRITE_BARRIER((this + 0x20), cargoFactory);
            t1 = Pixelfactor.IP.Engine.CargoFactory.CargoFactoryItem.GetCargoVolumeForOutputs(this);
            this.cargoVolumeForOuputs = t1;
            t2 = Pixelfactor.IP.Engine.CargoFactory.CargoFactoryItem.GetCargoVolumeForInputs(this);
            this.cargoVolumeForInputs = t2;
            return;
        }

        // RVA: 0x21446D0 Offset: 0x21446D0
        public void Update(float elapsedTime)
        {
            t1 = UnityEngine.Time.get_time();
            if (t1 <= this.nextUpdateTime) goto L_2144758;
            if (this.state == 2) {
                f9 = ?;
                x19 = this;
                goto L_2144740;
            }
            if (this.state == 1) {
                f8 = f0;
                f9 = ?;
                goto L_214471C;
            }
            if (this.state != 0) {
                f9 = ?;
                goto L_2144748;
            }
            Pixelfactor.IP.Engine.CargoFactory.CargoFactoryItem.UpdateIdle(this);
            f9 = ?;
            goto L_2144748;
            L_214471C:
            this.productionElapsed = (max(f8, f9) + this.productionElapsed);
            if (this.profile == 0) goto L_2144764;
            if ((max(f8, f9) + this.productionElapsed) <= MEM32(this.profile + 0x10)) goto L_2144748;
            L_2144740:
            Pixelfactor.IP.Engine.CargoFactory.CargoFactoryItem.TryProduce(this);
            L_2144748:
            t2 = UnityEngine.Time.get_time();
            this.nextUpdateTime = (t2 + f9);
            L_2144758:
            return;
            L_2144764:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2144800 Offset: 0x2144800
        public void ProcessInputs()
        {
            if ((*(0x3B0BEF3) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_214484C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoFactoryProfileItemInput>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoFactoryProfileItemInput>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BEF3) = 1;
            L_214484C:
            if (this.profile == 0) goto L_2144960;
            x20 = 0;
            x23 = &slot(methodof(System.Collections.Generic.List<CargoFactoryProfileItemInput>.get_Item()));
            x24 = &slot(typeof(UnityEngine.Object));
            x8 = this.profile;
            L_2144868:
            if (MEM64(x8 + 0x18) == 0) {
                x0 = MEM64(x8 + 0x18);
                goto L_2144960;
            }
            if (x20 >= MEM32(MEM64(x8 + 0x18) + 0x18)) goto L_2144964;
            t1 = System.Collections.Generic.List<object>.get_Item(MEM64(x8 + 0x18), x20);
            if (t1 == 0) {
                x0 = t1;
                goto L_2144954;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = t1;
                x22 = MEM64(t1 + 0x10);
                goto L_21448A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = t1;
            x22 = MEM64(t1 + 0x10);
            L_21448A4:
            t2 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2144954;
            }
            if (MEM32(x21 + 0x18) < 1) {
                x0 = t2;
                goto L_2144954;
            }
            t3 = Pixelfactor.IP.Engine.CargoFactory.CargoFactoryItem.get_CargoBay(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_2144960;
            }
            t4 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.GetCountOf(t3, MEM64(x21 + 0x10));
            t5 = Pixelfactor.IP.Engine.CargoFactory.CargoFactoryItem.get_CargoBay(this);
            if (t5 == 0) {
                x0 = t5;
                goto L_2144960;
            }
            t6 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.HasCargo(t5, MEM64(x21 + 0x10), (MEM32(x21 + 0x18) < t4 ? MEM32(x21 + 0x18) : t4));
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_2144954;
            }
            t7 = Pixelfactor.IP.Engine.CargoFactory.CargoFactoryItem.get_Engine(t6);
            if (this.cargoFactory == 0) {
                x0 = t7;
                goto L_2144960;
            }
            if (MEM64(this.cargoFactory + 0x20) == 0) {
                x0 = t7;
                goto L_2144960;
            }
            if (MEM64(MEM64(this.cargoFactory + 0x20) + 0x188) == 0) {
                x0 = t7;
                goto L_2144960;
            }
            if (t7 == 0) {
                x0 = t7;
                goto L_2144960;
            }
            Pixelfactor.IP.Engine.EngineASX.OnCargoConsumed(t7, MEM64(MEM64(MEM64(this.cargoFactory + 0x20) + 0x188) + 0xA8), MEM64(x21 + 0x10), (MEM32(x21 + 0x18) < t4 ? MEM32(x21 + 0x18) : t4));
            t8 = Pixelfactor.IP.Engine.CargoFactory.CargoFactoryItem.get_CargoBay(this);
            if (t8 == 0) {
                x0 = t8;
                goto L_2144960;
            }
            t9 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.AddToCargoIfFits(t8, MEM64(x21 + 0x10), (-(MEM32(x21 + 0x18) < t4 ? MEM32(x21 + 0x18) : t4)));
            x0 = t9;
            L_2144954:
            if (this.profile != 0) {
                x20 = (x20 + 1);
                x8 = this.profile;
                goto L_2144868;
            }
            L_2144960:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2144964:
            return;
        }

        // RVA: 0x2144A24 Offset: 0x2144A24
        public bool HasEnoughInput()
        {
            if ((*(0x3B0BEF4) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2144A70;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoFactoryProfileItemInput>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoFactoryProfileItemInput>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BEF4) = 1;
            L_2144A70:
            if (this.profile == 0) goto L_2144B08;
            x20 = 0;
            x23 = &slot(methodof(System.Collections.Generic.List<CargoFactoryProfileItemInput>.get_Item()));
            x24 = &slot(typeof(UnityEngine.Object));
            x8 = this.profile;
            L_2144A8C:
            if (MEM64(x8 + 0x18) == 0) {
                x0 = MEM64(x8 + 0x18);
                goto L_2144B08;
            }
            if (x20 >= MEM32(MEM64(x8 + 0x18) + 0x18)) goto L_2144B0C;
            t1 = System.Collections.Generic.List<object>.get_Item(MEM64(x8 + 0x18), x20);
            if (t1 == 0) {
                x0 = t1;
                goto L_2144AFC;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = t1;
                x22 = MEM64(t1 + 0x10);
                goto L_2144AC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = t1;
            x22 = MEM64(t1 + 0x10);
            L_2144AC8:
            t2 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2144AFC;
            }
            t3 = Pixelfactor.IP.Engine.CargoFactory.CargoFactoryItem.get_CargoBay(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_2144B08;
            }
            t4 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.HasCargo(t3, MEM64(x21 + 0x10), MEM32(x21 + 0x18));
            if ((t4 & 1) == 0) goto L_2144B14;
            x0 = t4;
            L_2144AFC:
            if (this.profile != 0) {
                x20 = (x20 + 1);
                x8 = this.profile;
                goto L_2144A8C;
            }
            L_2144B08:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2144B0C:
            x0 = 1;
            goto L_2144B18;
            L_2144B14:
            x0 = 0;
            L_2144B18:
            return x0;
        }

        // RVA: 0x21445C8 Offset: 0x21445C8
        public float GetCargoVolumeForInputs()
        {
            if ((*(0x3B0BEF5) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2144618;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoFactoryProfileItemInput>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoFactoryProfileItemInput>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BEF5) = 1;
            L_2144618:
            if (this.profile == 0) goto L_21446B0;
            f8 = 0;
            x20 = 0;
            x23 = &slot(methodof(System.Collections.Generic.List<CargoFactoryProfileItemInput>.get_Item()));
            x24 = &slot(typeof(UnityEngine.Object));
            x8 = this.profile;
            L_2144638:
            if (MEM64(x8 + 0x18) == 0) {
                x0 = MEM64(x8 + 0x18);
                goto L_21446B0;
            }
            if (x20 >= MEM32(MEM64(x8 + 0x18) + 0x18)) {
                x0 = MEM64(x8 + 0x18);
                goto L_21446B4;
            }
            t1 = System.Collections.Generic.List<object>.get_Item(MEM64(x8 + 0x18), x20);
            if (t1 == 0) {
                x0 = t1;
                goto L_21446A4;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = t1;
                x22 = MEM64(t1 + 0x10);
                goto L_2144674;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = t1;
            x22 = MEM64(t1 + 0x10);
            L_2144674:
            t2 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_21446A4;
            }
            if (MEM64(x21 + 0x10) == 0) {
                x0 = t2;
                goto L_21446B0;
            }
            f8 = (f8 + (MEM32(MEM64(x21 + 0x10) + 0x64) * (float)(MEM32(x21 + 0x18))));
            x0 = t2;
            L_21446A4:
            if (this.profile != 0) {
                x20 = (x20 + 1);
                x8 = this.profile;
                goto L_2144638;
            }
            L_21446B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21446B4:
            return x0;
        }

        // RVA: 0x21444C0 Offset: 0x21444C0
        public float GetCargoVolumeForOutputs()
        {
            if ((*(0x3B0BEF6) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2144510;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoFactoryProfileItemOutput>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoFactoryProfileItemOutput>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BEF6) = 1;
            L_2144510:
            if (this.profile == 0) goto L_21445A8;
            f8 = 0;
            x20 = 0;
            x23 = &slot(methodof(System.Collections.Generic.List<CargoFactoryProfileItemOutput>.get_Item()));
            x24 = &slot(typeof(UnityEngine.Object));
            x8 = this.profile;
            L_2144530:
            if (MEM64(x8 + 0x20) == 0) {
                x0 = MEM64(x8 + 0x20);
                goto L_21445A8;
            }
            if (x20 >= MEM32(MEM64(x8 + 0x20) + 0x18)) {
                x0 = MEM64(x8 + 0x20);
                goto L_21445AC;
            }
            t1 = System.Collections.Generic.List<object>.get_Item(MEM64(x8 + 0x20), x20);
            if (t1 == 0) {
                x0 = t1;
                goto L_214459C;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = t1;
                x22 = MEM64(t1 + 0x10);
                goto L_214456C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = t1;
            x22 = MEM64(t1 + 0x10);
            L_214456C:
            t2 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_214459C;
            }
            if (MEM64(x21 + 0x10) == 0) {
                x0 = t2;
                goto L_21445A8;
            }
            f8 = (f8 + (MEM32(MEM64(x21 + 0x10) + 0x64) * (float)(MEM32(x21 + 0x18))));
            x0 = t2;
            L_214459C:
            if (this.profile != 0) {
                x20 = (x20 + 1);
                x8 = this.profile;
                goto L_2144530;
            }
            L_21445A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21445AC:
            return x0;
        }

        // RVA: 0x2144B2C Offset: 0x2144B2C
        public bool EnoughSpaceForOutputs()
        {
            if (this.cargoVolumeForOuputs <= 0) goto L_2144B60;
            t1 = Pixelfactor.IP.Engine.CargoFactory.CargoFactoryItem.get_CargoBay(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_2144B6C;
            }
            t2 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.get_FreeSpace(t1);
            x0 = (t2 >= this.cargoVolumeForOuputs ? 1 : 0);
            goto L_2144B64;
            L_2144B60:
            x0 = 1;
            L_2144B64:
            return x0;
            L_2144B6C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2144B70 Offset: 0x2144B70
        public void Produce()
        {
            Pixelfactor.IP.Engine.CargoFactory.CargoFactoryItem.ProvideConsumerRevenue(this);
            Pixelfactor.IP.Engine.CargoFactory.CargoFactoryItem.ProduceOutputs(this); // tail call
            return;
        }

        // RVA: 0x2144E4C Offset: 0x2144E4C
        private void ProduceOutputs()
        {
            if ((*(0x3B0BEF7) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2144EB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemOutput>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemOutput>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemOutput>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoFactoryProfileItemOutput>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BEF7) = 1;
            L_2144EB4:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.profile == 0) goto L_2144F98;
            if (MEM64(this.profile + 0x20) == 0) {
                x0 = MEM64(this.profile + 0x20);
                goto L_2144F98;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.profile + 0x20));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemOutput>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemOutput>.MoveNext()));
            x23 = &slot(typeof(UnityEngine.Object));
            L_2144F08:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2144F70;
            }
            if (x24 == 0) {
                x0 = t2;
                goto L_2144F08;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(x24 + 0x10);
                goto L_2144F34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(x24 + 0x10);
            L_2144F34:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_2144F08;
            }
            t4 = Pixelfactor.IP.Engine.CargoFactory.CargoFactoryItem.get_CargoBay(this);
            if (t4 == 0) {
                x0 = t4;
                goto L_2144F94;
            }
            t5 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.AddToCargo(t4, MEM64(x24 + 0x10), MEM32(x24 + 0x18), 1);
            x0 = t5;
            goto L_2144F08;
            L_2144F70:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_2144F7C:
            return;
            L_2144F94:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2144F98:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2144FB0;
            L_2144FB0:
            if (x1 != 1) {
                x19 = x0;
                goto L_2144FE4;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t6) == 0) goto L_2144F7C;
            il2cpp_helper_0xAF5570(MEM64(t6));
            x19 = x0;
            L_2144FE4:
            x20 = 0;
            goto L_2144FF0;
            L_2144FF0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_2145008;
            _Unwind_Resume(x19);
            L_2145008:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2144B88 Offset: 0x2144B88
        private void ProvideConsumerRevenue()
        {
            if ((*(0x3B0BEF8) & 1) != 0) {
                x19 = this;
                goto L_2144C04;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemInput>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemInput>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemInput>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoFactoryProfileItemInput>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BEF8) = 1;
            L_2144C04:
            local_38 = 0;
            local_40 = 0;
            local_30 = 0;
            if (this.profile == 0) {
                x0 = this.profile;
                goto L_2144DA4;
            }
            t1 = Pixelfactor.IP.Engine.CargoFactory.CargoFactoryProfileItem.get_IsConsumer(this.profile);
            if ((t1 & 1) == 0) goto L_2144D84;
            if (this.cargoFactory == 0) {
                x0 = t1;
                goto L_2144DA4;
            }
            if (MEM64(this.cargoFactory + 0x20) == 0) {
                x0 = t1;
                goto L_2144DA4;
            }
            if (MEM64(MEM64(this.cargoFactory + 0x20) + 0x188) == 0) {
                x0 = t1;
                goto L_2144DA4;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(this.cargoFactory + 0x20) + 0x188) + 0xA8);
                x26 = &slot(typeof(UnityEngine.Object));
                goto L_2144C50;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(MEM64(this.cargoFactory + 0x20) + 0x188) + 0xA8);
            x26 = &slot(typeof(UnityEngine.Object));
            L_2144C50:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_2144D84;
            if (this.profile == 0) {
                x0 = t2;
                goto L_2144DA4;
            }
            if (MEM64(this.profile + 0x18) == 0) {
                x0 = MEM64(this.profile + 0x18);
                goto L_2144DA4;
            }
            t3 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.profile + 0x18));
            local_30 = local_18;
            local_40 = local_28;
            x0 = t3;
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemInput>.Dispose()));
            x27 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemInput>.MoveNext()));
            x28 = &slot(methodof(System.Nullable<int>..ctor()));
            L_2144CB0:
            t4 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x30));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_2144D78;
            }
            if (x21 == 0) {
                x0 = t4;
                goto L_2144CB0;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x22 = MEM64(x21 + 0x10);
                goto L_2144CDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x22 = MEM64(x21 + 0x10);
            L_2144CDC:
            t5 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_2144CB0;
            }
            t6 = Pixelfactor.IP.Engine.CargoFactory.CargoFactoryItem.get_Engine(t5);
            if (t6 == 0) {
                x0 = t6;
                goto L_2144DA8;
            }
            if (this.profile == 0) {
                x0 = t6;
                goto L_2144DAC;
            }
            t7 = Pixelfactor.IP.Engine.CargoFactory.CargoFactoryProfileItemInput.CalculateConsumerRevenue(x21, MEM64(t6 + 0x440), x2);
            if (this.cargoFactory == 0) {
                x0 = t7;
                goto L_2144DB0;
            }
            if (MEM64(this.cargoFactory + 0x20) == 0) {
                x0 = t7;
                goto L_2144DB4;
            }
            local_18 = 0;
            System.Nullable<int>.ctor((sp + 0x18), MEM32(x21 + 0x18));
            if (x20 == 0) goto L_2144DB8;
            local_8 = 0;
            local_10 = 0;
            local_0 = 0;
            Pixelfactor.IP.Engine.Factions.Faction.ApplyTransaction(x20, t7, 4, 0, MEM64(MEM64(this.cargoFactory + 0x20) + 0x188), MEM64(x21 + 0x10), 0, 0);
            goto L_2144CB0;
            L_2144D78:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            L_2144D84:
            return;
            L_2144DA4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2144DA8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2144DAC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2144DB0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2144DB4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2144DB8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2144DE4;
            L_2144DE4:
            if (x1 != 1) {
                x19 = x0;
                goto L_2144E1C;
            }
            t8 = __cxa_begin_catch(x0);
            t9 = __cxa_end_catch(t8);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            if (MEM64(t8) == 0) goto L_2144D84;
            il2cpp_helper_0xAF5570(MEM64(t8));
            x19 = x0;
            L_2144E1C:
            x20 = 0;
            goto L_2144E28;
            L_2144E28:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            if (x20 != 0) goto L_2144E40;
            _Unwind_Resume(x19);
            L_2144E40:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x214517C Offset: 0x214517C
        public bool HasInputs()
        {
            if ((*(0x3B0BEF9) & 1) != 0) {
                x0 = this;
                x19 = this;
                x20 = 0x3b0b000;
                goto L_21451E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemInput>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemInput>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemInput>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoFactoryProfileItemInput>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BEF9) = 1;
            x20 = 0x3b0b000;
            L_21451E0:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.profile == 0) goto L_21452B0;
            if (MEM64(this.profile + 0x18) == 0) {
                x0 = MEM64(this.profile + 0x18);
                goto L_21452B0;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.profile + 0x18));
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemInput>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemInput>.MoveNext()));
            x22 = &slot(typeof(UnityEngine.Object));
            L_2145224:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_214527C;
            }
            if (x23 == 0) {
                x0 = t2;
                goto L_2145224;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = MEM64(x23 + 0x10);
                goto L_2145250;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = MEM64(x23 + 0x10);
            L_2145250:
            t3 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_2145224;
            }
            if (MEM32(x23 + 0x18) <= 0) {
                x0 = t3;
                goto L_2145224;
            }
            x0 = t3;
            x19 = 1;
            x21 = 4;
            goto L_2145284;
            L_214527C:
            x19 = 0;
            x21 = 5;
            L_2145284:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_2145290:
            return ((x21 == 4 ? 1 : 0) & x19);
            L_21452B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_21452BC;
            L_21452BC:
            if (x1 != 1) {
                x19 = x0;
                x21 = x20;
                goto L_21452F8;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) != 0) {
                x20 = MEM64(t4);
                x21 = x20;
                goto L_2145300;
            }
            x19 = 0;
            x21 = 0;
            goto L_2145290;
            L_21452F8:
            x20 = 0;
            goto L_214530C;
            L_2145300:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_214530C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_2145324;
            _Unwind_Resume(x19);
            L_2145324:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2145330 Offset: 0x2145330
        public bool HasItems()
        {
            t1 = Pixelfactor.IP.Engine.CargoFactory.CargoFactoryItem.HasInputs(this);
            if ((t1 & 1) == 0) {
                x19 = this;
                goto L_214534C;
            }
            return 1;
            L_214534C:
        }

        // RVA: 0x2145358 Offset: 0x2145358
        public bool HasOutputs()
        {
            if ((*(0x3B0BEFA) & 1) != 0) {
                x0 = this;
                x19 = this;
                x20 = 0x3b0b000;
                goto L_21453BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemOutput>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemOutput>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemOutput>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoFactoryProfileItemOutput>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BEFA) = 1;
            x20 = 0x3b0b000;
            L_21453BC:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.profile == 0) goto L_214548C;
            if (MEM64(this.profile + 0x20) == 0) {
                x0 = MEM64(this.profile + 0x20);
                goto L_214548C;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.profile + 0x20));
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemOutput>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemOutput>.MoveNext()));
            x22 = &slot(typeof(UnityEngine.Object));
            L_2145400:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2145458;
            }
            if (x23 == 0) {
                x0 = t2;
                goto L_2145400;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = MEM64(x23 + 0x10);
                goto L_214542C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = MEM64(x23 + 0x10);
            L_214542C:
            t3 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_2145400;
            }
            if (MEM32(x23 + 0x18) <= 0) {
                x0 = t3;
                goto L_2145400;
            }
            x0 = t3;
            x19 = 1;
            x21 = 4;
            goto L_2145460;
            L_2145458:
            x19 = 0;
            x21 = 5;
            L_2145460:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_214546C:
            return ((x21 == 4 ? 1 : 0) & x19);
            L_214548C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2145498;
            L_2145498:
            if (x1 != 1) {
                x19 = x0;
                x21 = x20;
                goto L_21454D4;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) != 0) {
                x20 = MEM64(t4);
                x21 = x20;
                goto L_21454DC;
            }
            x19 = 0;
            x21 = 0;
            goto L_214546C;
            L_21454D4:
            x20 = 0;
            goto L_21454E8;
            L_21454DC:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_21454E8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_2145500;
            _Unwind_Resume(x19);
            L_2145500:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2145014 Offset: 0x2145014
        public bool get_IsConsumer()
        {
            if (this.profile == 0) {
                x0 = this.profile;
                goto L_2145028;
            }
            return Pixelfactor.IP.Engine.CargoFactory.CargoFactoryProfileItem.get_IsConsumer(this.profile); // tail call
            L_2145028:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21447A8 Offset: 0x21447A8
        private void TryProduce()
        {
            t1 = Pixelfactor.IP.Engine.CargoFactory.CargoFactoryItem.EnoughSpaceForOutputs(this);
            if ((t1 & 1) == 0) {
                x19 = this;
                goto L_21447E4;
            }
            Pixelfactor.IP.Engine.CargoFactory.CargoFactoryItem.ProvideConsumerRevenue(this);
            Pixelfactor.IP.Engine.CargoFactory.CargoFactoryItem.ProduceOutputs(this);
            this.productionElapsed = 0;
            if (this.state == 0) goto L_21447D8;
            this.state = 0;
            L_21447D8:
            Pixelfactor.IP.Engine.CargoFactory.CargoFactoryItem.UpdateIdle(this); // tail call
            return;
            L_21447E4:
            if (this.state == 2) goto L_21447F8;
            this.state = 2;
            L_21447F8:
            return;
        }

        // RVA: 0x2144768 Offset: 0x2144768
        private void UpdateIdle()
        {
            t1 = Pixelfactor.IP.Engine.CargoFactory.CargoFactoryItem.HasEnoughInput(this);
            if ((t1 & 1) == 0) goto L_21447A0;
            if (this.state == 1) {
                x19 = this;
                goto L_214478C;
            }
            this.state = 1;
            L_214478C:
            Pixelfactor.IP.Engine.CargoFactory.CargoFactoryItem.ProcessInputs(this);
            Pixelfactor.IP.Engine.CargoFactory.CargoFactoryItem.TrimCargoWhenNeeded(this); // tail call
            return;
            L_21447A0:
            return;
        }

        // RVA: 0x2145520 Offset: 0x2145520
        private void TrimCargoWhenNeeded()
        {
            if ((*(0x3B0BEFB) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2145558;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BEFB) = 1;
            L_2145558:
            t1 = Pixelfactor.IP.Engine.CargoFactory.CargoFactoryItem.get_Engine(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_214568C;
            }
            if (MEM64(t1 + 0x440) == 0) {
                x0 = t1;
                goto L_214568C;
            }
            if (MEM8(MEM64(t1 + 0x440) + 0xCC) == 0) goto L_2145680;
            if (this.cargoFactory == 0) {
                x0 = t1;
                goto L_214568C;
            }
            if (MEM64(this.cargoFactory + 0x20) == 0) {
                x0 = t1;
                goto L_214568C;
            }
            if (MEM64(MEM64(this.cargoFactory + 0x20) + 0x188) == 0) {
                x0 = t1;
                goto L_214568C;
            }
            if (MEM64(MEM64(MEM64(this.cargoFactory + 0x20) + 0x188) + 0x88) == 0) {
                x0 = t1;
                goto L_214568C;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(MEM64(this.cargoFactory + 0x20) + 0x188) + 0x88) + 0x198);
                goto L_21455AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(MEM64(MEM64(this.cargoFactory + 0x20) + 0x188) + 0x88) + 0x198);
            L_21455AC:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_2145680;
            if (this.cargoFactory == 0) {
                x0 = t2;
                goto L_214568C;
            }
            if (MEM64(this.cargoFactory + 0x20) == 0) {
                x0 = t2;
                goto L_214568C;
            }
            if (MEM64(MEM64(this.cargoFactory + 0x20) + 0x188) == 0) {
                x0 = MEM64(MEM64(this.cargoFactory + 0x20) + 0x188);
                goto L_214568C;
            }
            t3 = Pixelfactor.IP.Engine.Unit.get_IsOwnedByPlayer(MEM64(MEM64(this.cargoFactory + 0x20) + 0x188));
            if ((t3 & 1) != 0) goto L_2145680;
            if (this.cargoFactory == 0) {
                x0 = t3;
                goto L_214568C;
            }
            if (MEM64(this.cargoFactory + 0x20) == 0) {
                x0 = t3;
                goto L_214568C;
            }
            if (MEM64(MEM64(this.cargoFactory + 0x20) + 0x188) == 0) {
                x0 = t3;
                goto L_214568C;
            }
            if (MEM64(MEM64(MEM64(this.cargoFactory + 0x20) + 0x188) + 0x88) == 0) {
                x0 = t3;
                goto L_214568C;
            }
            t4 = Pixelfactor.IP.Engine.TraderCargoTrimmer.Trim(MEM64(MEM64(MEM64(MEM64(this.cargoFactory + 0x20) + 0x188) + 0x88) + 0x198));
            if ((t4 & 1) == 0) goto L_2145680;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_214562C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_214562C:
            if (*(0x3B067FB) != 0) goto L_214564C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_214564C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_2145660;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_2145660:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_214568C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) == 0) goto L_214568C;
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0xC4) = (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0xC4) + 1);
            L_2145680:
            return;
            L_214568C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2145690 Offset: 0x2145690
        public CargoFactoryItemState get_State()
        {
            return this.state;
        }

        // RVA: 0x214550C Offset: 0x214550C
        public void set_State(CargoFactoryItemState value)
        {
            if (this.state == value) goto L_214551C;
            this.state = value;
            L_214551C:
            return;
        }

        // RVA: 0x2144978 Offset: 0x2144978
        public CargoBayComponent get_CargoBay()
        {
            if (this.cargoFactory == 0) {
                x0 = this;
                goto L_2144998;
            }
            if (MEM64(this.cargoFactory + 0x20) == 0) goto L_2144998;
            return MEM64(MEM64(this.cargoFactory + 0x20) + 0xC8);
            L_2144998:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2145698 Offset: 0x2145698
        public float get_ProductionTimeRemaining()
        {
            if (this.profile == 0) {
                x0 = this;
                goto L_21456B8;
            }
            return this;
            L_21456B8:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x21456BC Offset: 0x21456BC
        public float get_ProductionElapsed()
        {
            return this;
        }

        // RVA: 0x21456C4 Offset: 0x21456C4
        public void set_ProductionElapsed(float value)
        {
            this.productionElapsed = f0;
            return;
        }

        // RVA: 0x214499C Offset: 0x214499C
        public EngineASX get_Engine()
        {
            if ((*(0x3B0BEFC) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21449CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0BEFC) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21449CC:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_21449DC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_21449DC:
            if (*(0x3B067FB) != 0) goto L_21449FC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21449FC:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_2144A10;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_2144A10:
            return MEM64(MEM64(x0 + 0xB8) + 0x10);
        }

        // RVA: 0x21456CC Offset: 0x21456CC
        public CargoFactoryProfileItem get_Profile()
        {
            return this.profile;
        }

        // RVA: 0x21456D4 Offset: 0x21456D4
        public void set_Profile(CargoFactoryProfileItem value)
        {
            this.profile = value;
            IL2CPP_WRITE_BARRIER((this + 0x10), value); // tail call
            return;
        }

        // RVA: 0x21456DC Offset: 0x21456DC
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
