// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.CargoFactory
// TypeDefIndex: 2272
// ============================================================================
namespace Pixelfactor.IP.Engine.CargoFactory
{
    public class UnitCargoFactory : MonoBehaviour
    {
        // ---- Fields ----
        private bool hasInit; // 0x18
        private UnitComponentHolder unitComponents; // 0x20
        public CargoFactoryProfile CargoFactoryProfile; // 0x28
        private Dictionary<int, int> inputQuantityCache; // 0x30
        private Dictionary<int, int> outputQuantityCache; // 0x38
        private float totalInputVolume; // 0x40
        private float totalOutputVolume; // 0x44
        private List<CargoFactoryItem> items; // 0x48

        // ---- Methods ----

        // RVA: 0x2145F94 Offset: 0x2145F94
        public UnitComponentHolder get_UnitComponents()
        {
            return this.unitComponents;
        }

        // RVA: 0x2144474 Offset: 0x2144474
        public Unit get_Unit()
        {
            if (this.unitComponents == 0) {
                x0 = this;
                goto L_214448C;
            }
            return MEM64(this.unitComponents + 0x188);
            L_214448C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2145F9C Offset: 0x2145F9C
        public void Init()
        {
            if ((*(0x3B0BF06) & 1) != 0) {
                x19 = this;
                goto L_2145FC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<UnitComponentHolder>()));
            *(0x3B0BF06) = 1;
            L_2145FC8:
            if (this.hasInit != 0) goto L_2146038;
            t1 = UnityEngine.Component.GetComponent<object>(this);
            this.unitComponents = t1;
            IL2CPP_WRITE_BARRIER((this + 0x20), t1);
            if (MEM64((this + 0x20)) == 0) goto L_2146044;
            MEM64(MEM64((this + 0x20)) + 0x108) = this;
            IL2CPP_WRITE_BARRIER((MEM64((this + 0x20)) + 0x108), this);
            Pixelfactor.IP.Engine.CargoFactory.UnitCargoFactory.CreateItems(this);
            t2 = Pixelfactor.IP.Engine.CargoFactory.UnitCargoFactory.GetTotalInputVolume(this);
            this.totalInputVolume = t2;
            t3 = Pixelfactor.IP.Engine.CargoFactory.UnitCargoFactory.GetTotalOutputVolume(this);
            this.totalOutputVolume = t3;
            this.hasInit = 1;
            L_2146038:
            return;
            L_2146044:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2146048 Offset: 0x2146048
        private void CreateItems()
        {
            if ((*(0x3B0BF07) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21460A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CargoFactory.CargoFactoryItem));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoFactoryItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoFactoryProfileItem>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoFactoryProfileItem>.get_Item()));
            *(0x3B0BF07) = 1;
            L_21460A0:
            if (this.CargoFactoryProfile == 0) goto L_21461A8;
            x20 = 0;
            x22 = &slot(methodof(System.Collections.Generic.List<CargoFactoryProfileItem>.get_Item()));
            x23 = &slot(typeof(Pixelfactor.IP.Engine.CargoFactory.CargoFactoryItem));
            x24 = &slot(methodof(System.Collections.Generic.List<CargoFactoryItem>.Add()));
            x8 = this.CargoFactoryProfile;
            L_21460C4:
            if (MEM64(x8 + 0x18) == 0) {
                x0 = MEM64(x8 + 0x18);
                goto L_21461A8;
            }
            if (x20 >= MEM32(MEM64(x8 + 0x18) + 0x18)) goto L_21461AC;
            t1 = System.Collections.Generic.List<object>.get_Item(MEM64(x8 + 0x18), x20);
            if (t1 == 0) {
                x0 = t1;
                goto L_214619C;
            }
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_21461A8;
            System.Object.ctor(x0);
            if (this.CargoFactoryProfile == 0) goto L_21461A8;
            if (MEM64(this.CargoFactoryProfile + 0x18) == 0) {
                x0 = MEM64(this.CargoFactoryProfile + 0x18);
                goto L_21461A8;
            }
            t2 = System.Collections.Generic.List<object>.get_Item(MEM64(this.CargoFactoryProfile + 0x18), x20);
            MEM64(x0 + 0x10) = t2;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t2);
            if (this.items == 0) {
                x0 = this.items;
                goto L_21461A8;
            }
            MEM32(this.items + 0x1C) = (MEM32(this.items + 0x1C) + 1);
            if (MEM64(this.items + 0x10) == 0) {
                x0 = this.items;
                goto L_21461A8;
            }
            if (MEM64(this.items + 0x18) >= MEM32(MEM64(this.items + 0x10) + 0x18)) {
                x0 = this.items;
                x21 = x0;
                x9 = MEM64(x24);
                goto L_214617C;
            }
            MEM32(this.items + 0x18) = (MEM64(this.items + 0x18) + 1);
            MEM64((MEM64(this.items + 0x10) + MEM64(this.items + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(this.items + 0x10) + MEM64(this.items + 0x18)) + 0x20), x0);
            x21 = x0;
            goto L_2146190;
            L_214617C:
            System.Collections.Generic.List<object>.AddWithResize(x0, x21);
            L_2146190:
            Pixelfactor.IP.Engine.CargoFactory.CargoFactoryItem.Init(x21, this);
            L_214619C:
            if (this.CargoFactoryProfile != 0) {
                x20 = (x20 + 1);
                x8 = this.CargoFactoryProfile;
                goto L_21460C4;
            }
            L_21461A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21461AC:
            return;
        }

        // RVA: 0x2146710 Offset: 0x2146710
        public void Tick(float elapsedTime)
        {
            if ((*(0x3B0BF08) & 1) != 0) {
                f8 = f0;
                x1 = elapsedTime;
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2146764;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoFactoryItem>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoFactoryItem>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BF08) = 1;
            f8 = f0;
            x21 = &slot(typeof(UnityEngine.Object));
            L_2146764:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.unitComponents;
                goto L_2146778;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.unitComponents;
            L_2146778:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2146804;
            if (this.unitComponents == 0) {
                x0 = t1;
                goto L_2146800;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this.unitComponents + 0xC8);
                goto L_21467A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this.unitComponents + 0xC8);
            L_21467A8:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_2146804;
            if (this.items == 0) {
                x0 = this.items;
                goto L_2146800;
            }
            x0 = this.items;
            x20 = 0;
            x21 = &slot(methodof(System.Collections.Generic.List<CargoFactoryItem>.get_Item()));
            L_21467D0:
            if (x20 >= MEM32(x0 + 0x18)) goto L_2146804;
            t3 = System.Collections.Generic.List<object>.get_Item(x0, x20);
            if (t3 == 0) goto L_21467F4;
            Pixelfactor.IP.Engine.CargoFactory.CargoFactoryItem.Update(t3, x1);
            L_21467F4:
            if (this.items != 0) {
                x0 = this.items;
                x20 = (x20 + 1);
                goto L_21467D0;
            }
            x0 = this.items;
            L_2146800:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2146804:
            return;
        }

        // RVA: 0x2146814 Offset: 0x2146814
        private void TrimInvalidUnits()
        {
            if ((*(0x3B0BF09) & 1) != 0) {
                x19 = this;
                goto L_214685C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoFactoryItem>.RemoveAt()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoFactoryItem>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoFactoryItem>.get_Item()));
            *(0x3B0BF09) = 1;
            L_214685C:
            if (this.items == 0) {
                x0 = this.items;
                goto L_21468E8;
            }
            x0 = this.items;
            x20 = 0;
            x22 = &slot(methodof(System.Collections.Generic.List<CargoFactoryItem>.get_Item()));
            x23 = &slot(methodof(System.Collections.Generic.List<CargoFactoryItem>.RemoveAt()));
            L_2146878:
            if (x20 >= MEM32(x0 + 0x18)) goto L_21468EC;
            t1 = System.Collections.Generic.List<object>.get_Item(x0, x20);
            if (t1 == 0) goto L_21468C4;
            if (this.items == 0) {
                x0 = this.items;
                goto L_21468E8;
            }
            t2 = System.Collections.Generic.List<object>.get_Item(this.items, x20);
            if (t2 == 0) {
                x0 = t2;
                goto L_21468E8;
            }
            t3 = Pixelfactor.IP.Engine.CargoFactory.CargoFactoryItem.HasInputs(t2);
            if ((t3 & 1) != 0) goto L_21468DC;
            t4 = Pixelfactor.IP.Engine.CargoFactory.CargoFactoryItem.HasOutputs(t2);
            if ((t4 & 1) != 0) goto L_21468DC;
            L_21468C4:
            if (this.items == 0) {
                x0 = this.items;
                goto L_21468E8;
            }
            System.Collections.Generic.List<object>.RemoveAt(this.items, x20);
            x20 = (x20 - 1);
            L_21468DC:
            if (this.items != 0) {
                x0 = this.items;
                x20 = (x20 + 1);
                goto L_2146878;
            }
            x0 = this.items;
            L_21468E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21468EC:
            return;
        }

        // RVA: 0x21461C0 Offset: 0x21461C0
        private float GetTotalInputVolume()
        {
            if ((*(0x3B0BF0A) & 1) != 0) {
                x19 = this;
                x20 = 0x3b0b000;
                goto L_2146250;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemInput>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemInput>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemInput>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoFactoryItem>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoFactoryProfileItemInput>.GetEnumerator()));
            *(0x3B0BF0A) = 1;
            x20 = 0x3b0b000;
            L_2146250:
            local_58 = 0;
            local_60 = 0;
            local_50 = 0;
            local_38 = 0;
            local_40 = 0;
            local_30 = 0;
            if (this.items == 0) {
                x0 = this.items;
                goto L_21463E0;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.items);
            local_50 = local_18;
            local_60 = local_28;
            f8 = 0;
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryItem>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemInput>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryItem>.MoveNext()));
            x23 = &slot(methodof(System.Collections.Generic.List<CargoFactoryProfileItemInput>.GetEnumerator()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemInput>.MoveNext()));
            L_21462B8:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x50));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_214637C;
            }
            if (local_28 == 0) {
                x0 = t2;
                goto L_21463CC;
            }
            if (MEM64(local_28 + 0x10) == 0) {
                x0 = t2;
                goto L_21463D0;
            }
            if (MEM64(MEM64(local_28 + 0x10) + 0x18) == 0) {
                x0 = MEM64(MEM64(local_28 + 0x10) + 0x18);
                goto L_21463D4;
            }
            t3 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(local_28 + 0x10) + 0x18));
            local_30 = local_18;
            local_40 = local_28;
            x0 = t3;
            L_21462FC:
            t4 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x30));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_2146334;
            }
            if (local_28 == 0) {
                x0 = t4;
                goto L_214634C;
            }
            if (MEM64(local_28 + 0x10) == 0) {
                x0 = t4;
                goto L_2146354;
            }
            f8 = (f8 + (MEM32(MEM64(local_28 + 0x10) + 0x64) * (float)(MEM32(local_28 + 0x18))));
            x0 = t4;
            goto L_21462FC;
            L_2146334:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            if (0 == 0) {
                x19 = 0;
                goto L_21462B8;
            }
            x19 = 0;
            goto L_21463D8;
            L_214634C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_21463CC;
            L_2146354:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_21463CC;
            L_214637C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            L_2146388:
            return x0;
            L_21463CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21463D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21463D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21463D8:
            il2cpp_helper_0xAF5570(x19);
            L_21463E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2146404;
            L_2146404:
            local_10 = x0;
            if (x1 != 1) goto L_2146438;
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            if (MEM64(t5) == 0) goto L_2146388;
            il2cpp_helper_0xAF5570(MEM64(t5));
            L_2146438:
            x19 = 0;
            goto L_2146444;
            L_2146444:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            if (x19 != 0) goto L_214645C;
            _Unwind_Resume(x0);
            L_214645C:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2146468 Offset: 0x2146468
        private float GetTotalOutputVolume()
        {
            if ((*(0x3B0BF0B) & 1) != 0) {
                x19 = this;
                x20 = 0x3b0b000;
                goto L_21464F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemOutput>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemOutput>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemOutput>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoFactoryItem>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoFactoryProfileItemOutput>.GetEnumerator()));
            *(0x3B0BF0B) = 1;
            x20 = 0x3b0b000;
            L_21464F8:
            local_58 = 0;
            local_60 = 0;
            local_50 = 0;
            local_38 = 0;
            local_40 = 0;
            local_30 = 0;
            if (this.items == 0) {
                x0 = this.items;
                goto L_2146688;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.items);
            local_50 = local_18;
            local_60 = local_28;
            f8 = 0;
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryItem>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemOutput>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryItem>.MoveNext()));
            x23 = &slot(methodof(System.Collections.Generic.List<CargoFactoryProfileItemOutput>.GetEnumerator()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemOutput>.MoveNext()));
            L_2146560:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x50));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2146624;
            }
            if (local_28 == 0) {
                x0 = t2;
                goto L_2146674;
            }
            if (MEM64(local_28 + 0x10) == 0) {
                x0 = t2;
                goto L_2146678;
            }
            if (MEM64(MEM64(local_28 + 0x10) + 0x20) == 0) {
                x0 = MEM64(MEM64(local_28 + 0x10) + 0x20);
                goto L_214667C;
            }
            t3 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(local_28 + 0x10) + 0x20));
            local_30 = local_18;
            local_40 = local_28;
            x0 = t3;
            L_21465A4:
            t4 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x30));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_21465DC;
            }
            if (local_28 == 0) {
                x0 = t4;
                goto L_21465F4;
            }
            if (MEM64(local_28 + 0x10) == 0) {
                x0 = t4;
                goto L_21465FC;
            }
            f8 = (f8 + (MEM32(MEM64(local_28 + 0x10) + 0x64) * (float)(MEM32(local_28 + 0x18))));
            x0 = t4;
            goto L_21465A4;
            L_21465DC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            if (0 == 0) {
                x19 = 0;
                goto L_2146560;
            }
            x19 = 0;
            goto L_2146680;
            L_21465F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2146674;
            L_21465FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2146674;
            L_2146624:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            L_2146630:
            return x0;
            L_2146674:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2146678:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_214667C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2146680:
            il2cpp_helper_0xAF5570(x19);
            L_2146688:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_21466AC;
            L_21466AC:
            local_10 = x0;
            if (x1 != 1) goto L_21466E0;
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            if (MEM64(t5) == 0) goto L_2146630;
            il2cpp_helper_0xAF5570(MEM64(t5));
            L_21466E0:
            x19 = 0;
            goto L_21466EC;
            L_21466EC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            if (x19 != 0) goto L_2146704;
            _Unwind_Resume(x0);
            L_2146704:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x21468FC Offset: 0x21468FC
        public float GetInputVolume(CargoClass cargoClass)
        {
            t1 = Pixelfactor.IP.Engine.CargoFactory.UnitCargoFactory.GetInputQuantity(this, cargoClass);
            if (cargoClass == 0) {
                x0 = t1;
                goto L_2146920;
            }
            return t1;
            L_2146920:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21469D8 Offset: 0x21469D8
        public float GetOutputVolume(CargoClass cargoClass)
        {
            t1 = Pixelfactor.IP.Engine.CargoFactory.UnitCargoFactory.GetOutputQuantity(this, cargoClass);
            if (cargoClass == 0) {
                x0 = t1;
                goto L_21469FC;
            }
            return t1;
            L_21469FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2146924 Offset: 0x2146924
        public int GetInputQuantity(CargoClass cargoClass)
        {
            if ((*(0x3B0BF0C) & 1) != 0) {
                x0 = this;
                x1 = cargoClass;
                x19 = cargoClass;
                x20 = this;
                goto L_2146964;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, int>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, int>.set_Item()));
            *(0x3B0BF0C) = 1;
            L_2146964:
            local_c = 0;
            if (cargoClass == 0) goto L_21469D4;
            if (this.inputQuantityCache == 0) {
                x0 = this.inputQuantityCache;
                goto L_21469D4;
            }
            t1 = System.Collections.Generic.Dictionary<int, int>.TryGetValue(this.inputQuantityCache, MEM32(cargoClass + 0x60), (sp + 12));
            if ((t1 & 1) != 0) goto L_21469C0;
            t2 = Pixelfactor.IP.Engine.CargoFactory.UnitCargoFactory.GetInputQuantityInternal(this, cargoClass);
            local_c = t2;
            if (this.inputQuantityCache == 0) {
                x0 = this.inputQuantityCache;
                x2 = t2;
                goto L_21469D4;
            }
            System.Collections.Generic.Dictionary<int, int>.set_Item(this.inputQuantityCache, MEM32(cargoClass + 0x60), t2);
            L_21469C0:
            return t2;
            L_21469D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2146A00 Offset: 0x2146A00
        public int GetOutputQuantity(CargoClass cargoClass)
        {
            if ((*(0x3B0BF0D) & 1) != 0) {
                x0 = this;
                x1 = cargoClass;
                x19 = cargoClass;
                x20 = this;
                goto L_2146A40;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, int>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, int>.set_Item()));
            *(0x3B0BF0D) = 1;
            L_2146A40:
            local_c = 0;
            if (cargoClass == 0) goto L_2146AB0;
            if (this.outputQuantityCache == 0) {
                x0 = this.outputQuantityCache;
                goto L_2146AB0;
            }
            t1 = System.Collections.Generic.Dictionary<int, int>.TryGetValue(this.outputQuantityCache, MEM32(cargoClass + 0x60), (sp + 12));
            if ((t1 & 1) != 0) goto L_2146A9C;
            t2 = Pixelfactor.IP.Engine.CargoFactory.UnitCargoFactory.GetOutputQuantityInternal(this, cargoClass);
            local_c = t2;
            if (this.outputQuantityCache == 0) {
                x0 = this.outputQuantityCache;
                x2 = t2;
                goto L_2146AB0;
            }
            System.Collections.Generic.Dictionary<int, int>.set_Item(this.outputQuantityCache, MEM32(cargoClass + 0x60), t2);
            L_2146A9C:
            return t2;
            L_2146AB0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2146AB4 Offset: 0x2146AB4
        private int GetInputQuantityInternal(CargoClass cargoClass)
        {
            if ((*(0x3B0BF0E) & 1) != 0) {
                x1 = cargoClass;
                x19 = this;
                x20 = cargoClass;
                x21 = 0x3b0b000;
                goto L_2146B58;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemInput>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemInput>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemInput>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoFactoryItem>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoFactoryProfileItemInput>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BF0E) = 1;
            x21 = 0x3b0b000;
            L_2146B58:
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.items == 0) {
                x0 = this.items;
                goto L_2146D0C;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.items);
            local_40 = local_8;
            local_50 = local_18;
            x0 = t1;
            x19 = 0;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryItem>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemInput>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryItem>.MoveNext()));
            x25 = &slot(methodof(System.Collections.Generic.List<CargoFactoryProfileItemInput>.GetEnumerator()));
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemInput>.MoveNext()));
            x27 = &slot(typeof(UnityEngine.Object));
            L_2146BC8:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2146C9C;
            }
            if (local_18 == 0) {
                x0 = t2;
                goto L_2146CF8;
            }
            if (MEM64(local_18 + 0x10) == 0) {
                x0 = t2;
                goto L_2146CFC;
            }
            if (MEM64(MEM64(local_18 + 0x10) + 0x18) == 0) {
                x0 = MEM64(MEM64(local_18 + 0x10) + 0x18);
                goto L_2146D00;
            }
            t3 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(local_18 + 0x10) + 0x18));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t3;
            L_2146C0C:
            t4 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_2146C58;
            }
            if (x28 == 0) {
                x0 = t4;
                goto L_2146C70;
            }
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x21 = MEM64(x28 + 0x10);
                goto L_2146C38;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x21 = MEM64(x28 + 0x10);
            L_2146C38:
            t5 = UnityEngine.Object.op_Equality(x21, cargoClass);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_2146C0C;
            }
            x0 = t5;
            x19 = (MEM32(x28 + 0x18) + x19);
            goto L_2146C0C;
            L_2146C58:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (0 == 0) {
                x21 = 0;
                goto L_2146BC8;
            }
            x21 = 0;
            goto L_2146D04;
            L_2146C70:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2146CF8;
            L_2146C9C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            L_2146CA8:
            return x19;
            L_2146CF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2146CFC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2146D00:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2146D04:
            il2cpp_helper_0xAF5570(x21);
            L_2146D0C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2146D34;
            L_2146D34:
            if (x1 != 1) goto L_2146D60;
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t6) == 0) goto L_2146CA8;
            il2cpp_helper_0xAF5570(MEM64(t6));
            L_2146D60:
            x19 = x0;
            x20 = 0;
            goto L_2146D70;
            L_2146D70:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x20 != 0) goto L_2146D88;
            _Unwind_Resume(x19);
            L_2146D88:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2146D94 Offset: 0x2146D94
        private int GetOutputQuantityInternal(CargoClass cargoClass)
        {
            if ((*(0x3B0BF0F) & 1) != 0) {
                x1 = cargoClass;
                x19 = this;
                x20 = cargoClass;
                x21 = 0x3b0b000;
                goto L_2146E38;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemOutput>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemOutput>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemOutput>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoFactoryItem>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoFactoryProfileItemOutput>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BF0F) = 1;
            x21 = 0x3b0b000;
            L_2146E38:
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.items == 0) {
                x0 = this.items;
                goto L_2146FEC;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.items);
            local_40 = local_8;
            local_50 = local_18;
            x0 = t1;
            x19 = 0;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryItem>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemOutput>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryItem>.MoveNext()));
            x25 = &slot(methodof(System.Collections.Generic.List<CargoFactoryProfileItemOutput>.GetEnumerator()));
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemOutput>.MoveNext()));
            x27 = &slot(typeof(UnityEngine.Object));
            L_2146EA8:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2146F7C;
            }
            if (local_18 == 0) {
                x0 = t2;
                goto L_2146FD8;
            }
            if (MEM64(local_18 + 0x10) == 0) {
                x0 = t2;
                goto L_2146FDC;
            }
            if (MEM64(MEM64(local_18 + 0x10) + 0x20) == 0) {
                x0 = MEM64(MEM64(local_18 + 0x10) + 0x20);
                goto L_2146FE0;
            }
            t3 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(local_18 + 0x10) + 0x20));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t3;
            L_2146EEC:
            t4 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_2146F38;
            }
            if (x28 == 0) {
                x0 = t4;
                goto L_2146F50;
            }
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x21 = MEM64(x28 + 0x10);
                goto L_2146F18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x21 = MEM64(x28 + 0x10);
            L_2146F18:
            t5 = UnityEngine.Object.op_Equality(x21, cargoClass);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_2146EEC;
            }
            x0 = t5;
            x19 = (MEM32(x28 + 0x18) + x19);
            goto L_2146EEC;
            L_2146F38:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (0 == 0) {
                x21 = 0;
                goto L_2146EA8;
            }
            x21 = 0;
            goto L_2146FE4;
            L_2146F50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2146FD8;
            L_2146F7C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            L_2146F88:
            return x19;
            L_2146FD8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2146FDC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2146FE0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2146FE4:
            il2cpp_helper_0xAF5570(x21);
            L_2146FEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2147014;
            L_2147014:
            if (x1 != 1) goto L_2147040;
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t6) == 0) goto L_2146F88;
            il2cpp_helper_0xAF5570(MEM64(t6));
            L_2147040:
            x19 = x0;
            x20 = 0;
            goto L_2147050;
            L_2147050:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x20 != 0) goto L_2147068;
            _Unwind_Resume(x19);
            L_2147068:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2147074 Offset: 0x2147074
        private void OnDestroy()
        {
            if ((*(0x3B0BF10) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_21470A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BF10) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_21470A8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.unitComponents;
                goto L_21470BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.unitComponents;
            L_21470BC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2147120;
            if (this.unitComponents == 0) {
                x0 = t1;
                goto L_214712C;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this.unitComponents + 0x108);
                goto L_21470EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this.unitComponents + 0x108);
            L_21470EC:
            t2 = UnityEngine.Object.op_Equality(x20, this);
            if ((t2 & 1) == 0) goto L_2147120;
            if (this.unitComponents == 0) {
                x0 = t2;
                goto L_214712C;
            }
            MEM64(this.unitComponents + 0x108) = 0;
            IL2CPP_WRITE_BARRIER((this.unitComponents + 0x108), 0); // tail call
            return;
            L_2147120:
            return;
            L_214712C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2147130 Offset: 0x2147130
        public float get_TotalOutputVolume()
        {
            return this;
        }

        // RVA: 0x2147138 Offset: 0x2147138
        public float get_TotalInputVolume()
        {
            return this;
        }

        // RVA: 0x2147140 Offset: 0x2147140
        public bool get_IsConsumer()
        {
            if ((*(0x3B0BF11) & 1) != 0) {
                x19 = this;
                goto L_2147194;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoFactoryItem>.GetEnumerator()));
            *(0x3B0BF11) = 1;
            L_2147194:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            t1 = Pixelfactor.IP.Engine.CargoFactory.UnitCargoFactory.GetTotalInputVolume(this);
            if (t1 <= 0) goto L_2147200;
            if (this.items == 0) {
                x0 = this.items;
                goto L_2147234;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(this.items);
            x0 = t2;
            x19 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryItem>.Dispose()));
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryItem>.MoveNext()));
            L_21471D8:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_2147208;
            }
            if (0 == 0) {
                x0 = 0;
                goto L_2147230;
            }
            t4 = Pixelfactor.IP.Engine.CargoFactory.CargoFactoryItem.HasOutputs(0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_21471D8;
            }
            x0 = t4;
            x20 = 5;
            goto L_214720C;
            L_2147200:
            x0 = 0;
            goto L_2147220;
            L_2147208:
            x20 = 6;
            L_214720C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_2147218:
            x0 = (x20 != 5 ? 1 : 0);
            L_2147220:
            return x0;
            L_2147230:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2147234:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2147240;
            L_2147240:
            if (x1 != 1) {
                x19 = x0;
                goto L_214727C;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t5) == 0) {
                x20 = MEM64(t5);
                goto L_2147218;
            }
            il2cpp_helper_0xAF5570(MEM64(t5));
            x19 = x0;
            L_214727C:
            x20 = 0;
            goto L_2147288;
            L_2147288:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_21472A8;
            _Unwind_Resume(x19);
            L_21472A8:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x21472B4 Offset: 0x21472B4
        public List<CargoFactoryItem> get_Items()
        {
            return this.items;
        }

        // RVA: 0x21472BC Offset: 0x21472BC
        public void .ctor()
        {
            if ((*(0x3B0BF12) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.Dictionary<int, int>));
                goto L_2147318;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<int, int>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoFactoryItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<CargoFactoryItem>));
            *(0x3B0BF12) = 1;
            x21 = &slot(typeof(System.Collections.Generic.Dictionary<int, int>));
            L_2147318:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21473C0;
            System.Collections.Generic.Dictionary<int, int>.ctor(x0);
            this.inputQuantityCache = x0;
            IL2CPP_WRITE_BARRIER((this + 0x30), x0);
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21473C0;
            System.Collections.Generic.Dictionary<int, int>.ctor(x0);
            this.outputQuantityCache = x0;
            IL2CPP_WRITE_BARRIER((this + 0x38), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<CargoFactoryItem>));
            if (x0 == 0) goto L_21473C0;
            System.Collections.Generic.List<object>.ctor(x0);
            this.items = x0;
            IL2CPP_WRITE_BARRIER((this + 0x48), x0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_21473C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
