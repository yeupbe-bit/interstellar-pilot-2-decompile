// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.CargoFactory
// TypeDefIndex: 843
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.CargoFactory
{
    public class CargoFactoryProfileItemUI : MonoBehaviour
    {
        // ---- Fields ----
        public CargoFactoryProfileItemComponentUI ComponentPrefab; // 0x18
        public CargoFactoryProfileItemCreditsUI ConsumerRevenuePrefab; // 0x20
        public Transform SumRoot; // 0x28
        public Text TextPrefab; // 0x30

        // ---- Methods ----

        // RVA: 0x1EA0D4C Offset: 0x1EA0D4C
        public void Refresh(CargoFactoryProfileItem profile)
        {
            if (this.SumRoot == 0) {
                x0 = this.SumRoot;
                x1 = profile;
                goto L_1EA0DC8;
            }
            t1 = UnityEngine.Component.get_gameObject(this.SumRoot);
            Pixelfactor.IP.UnityObjectHelper.DestroyChildren(t1, 1);
            Pixelfactor.IP.UI.Screens.CargoFactory.CargoFactoryProfileItemUI.AddInputs(this, profile);
            Pixelfactor.IP.UI.Screens.CargoFactory.CargoFactoryProfileItemUI.AddEqualsSymbol(this);
            if (profile == 0) goto L_1EA0DC8;
            t2 = Pixelfactor.IP.Engine.CargoFactory.CargoFactoryProfileItem.get_IsConsumer(profile);
            if ((t2 & 1) == 0) {
                x19 = profile;
                x20 = this;
                goto L_1EA0DB4;
            }
            Pixelfactor.IP.UI.Screens.CargoFactory.CargoFactoryProfileItemUI.AddConsumerRevenue(this, profile); // tail call
            return;
            L_1EA0DB4:
            Pixelfactor.IP.UI.Screens.CargoFactory.CargoFactoryProfileItemUI.AddOutputs(this, profile); // tail call
            return;
            L_1EA0DC8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA1820 Offset: 0x1EA1820
        private void AddConsumerRevenue(CargoFactoryProfileItem item)
        {
            if ((*(0x3B0A6C4) & 1) != 0) {
                x1 = item;
                x19 = this;
                x20 = item;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1EA1868;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Object.Instantiate<CargoFactoryProfileItemCreditsUI>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A6C4) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1EA1868:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = this.ConsumerRevenuePrefab;
                x22 = &slot(methodof(UnityEngine.Object.Instantiate<CargoFactoryProfileItemCreditsUI>()));
                goto L_1EA1884;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = this.ConsumerRevenuePrefab;
            x22 = &slot(methodof(UnityEngine.Object.Instantiate<CargoFactoryProfileItemCreditsUI>()));
            L_1EA1884:
            t1 = UnityEngine.Object.Instantiate<object>(x21);
            if (t1 == 0) {
                x0 = t1;
                goto L_1EA18D8;
            }
            MEM64(t1 + 0x20) = item;
            IL2CPP_WRITE_BARRIER((t1 + 0x20), item);
            t2 = UnityEngine.Component.get_transform(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_1EA18D8;
            }
            UnityEngine.Transform.SetParent(t2, this.SumRoot, 0);
            Pixelfactor.IP.UI.Screens.CargoFactory.CargoFactoryProfileItemCreditsUI.Refresh(t1); // tail call
            return;
            L_1EA18D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA18DC Offset: 0x1EA18DC
        private void AddOutputs(CargoFactoryProfileItem profileItem)
        {
            if ((*(0x3B0A6C5) & 1) != 0) {
                x0 = this;
                x1 = profileItem;
                x19 = this;
                x20 = profileItem;
                x21 = 0x3b0a000;
                goto L_1EA1938;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemOutput>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemOutput>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemOutput>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoFactoryProfileItemOutput>.GetEnumerator()));
            *(0x3B0A6C5) = 1;
            x21 = 0x3b0a000;
            L_1EA1938:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (profileItem == 0) goto L_1EA19CC;
            if (MEM64(profileItem + 0x20) == 0) {
                x0 = MEM64(profileItem + 0x20);
                goto L_1EA19CC;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(profileItem + 0x20));
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemOutput>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemOutput>.MoveNext()));
            x23 = 0;
            L_1EA1974:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1EA19AC;
            }
            if (x23 < 1) goto L_1EA1998;
            Pixelfactor.IP.UI.Screens.CargoFactory.CargoFactoryProfileItemUI.AddPlusSymbol(this);
            L_1EA1998:
            Pixelfactor.IP.UI.Screens.CargoFactory.CargoFactoryProfileItemUI.AddFactoryComponent(this, profileItem);
            x23 = (x23 + 1);
            goto L_1EA1974;
            L_1EA19AC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1EA19B8:
            return;
            L_1EA19CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1EA19D8;
            L_1EA19D8:
            if (x1 != 1) {
                x19 = x0;
                goto L_1EA1A0C;
            }
            t3 = __cxa_begin_catch(x0);
            t4 = __cxa_end_catch(t3);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t3) == 0) goto L_1EA19B8;
            il2cpp_helper_0xAF5570(MEM64(t3));
            x19 = x0;
            L_1EA1A0C:
            x20 = 0;
            goto L_1EA1A18;
            L_1EA1A18:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1EA1A30;
            _Unwind_Resume(x19);
            L_1EA1A30:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1EA15FC Offset: 0x1EA15FC
        private void AddInputs(CargoFactoryProfileItem profileItem)
        {
            if ((*(0x3B0A6C6) & 1) != 0) {
                x0 = this;
                x1 = profileItem;
                x19 = this;
                x20 = profileItem;
                x21 = 0x3b0a000;
                goto L_1EA1658;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemInput>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemInput>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemInput>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoFactoryProfileItemInput>.GetEnumerator()));
            *(0x3B0A6C6) = 1;
            x21 = 0x3b0a000;
            L_1EA1658:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (profileItem == 0) goto L_1EA16EC;
            if (MEM64(profileItem + 0x18) == 0) {
                x0 = MEM64(profileItem + 0x18);
                goto L_1EA16EC;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(profileItem + 0x18));
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemInput>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemInput>.MoveNext()));
            x23 = 0;
            L_1EA1694:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1EA16CC;
            }
            if (x23 < 1) goto L_1EA16B8;
            Pixelfactor.IP.UI.Screens.CargoFactory.CargoFactoryProfileItemUI.AddPlusSymbol(this);
            L_1EA16B8:
            Pixelfactor.IP.UI.Screens.CargoFactory.CargoFactoryProfileItemUI.AddFactoryComponent(this, profileItem);
            x23 = (x23 + 1);
            goto L_1EA1694;
            L_1EA16CC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1EA16D8:
            return;
            L_1EA16EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1EA16F8;
            L_1EA16F8:
            if (x1 != 1) {
                x19 = x0;
                goto L_1EA172C;
            }
            t3 = __cxa_begin_catch(x0);
            t4 = __cxa_end_catch(t3);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t3) == 0) goto L_1EA16D8;
            il2cpp_helper_0xAF5570(MEM64(t3));
            x19 = x0;
            L_1EA172C:
            x20 = 0;
            goto L_1EA1738;
            L_1EA1738:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1EA1750;
            _Unwind_Resume(x19);
            L_1EA1750:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1EA175C Offset: 0x1EA175C
        private void AddEqualsSymbol()
        {
            if ((*(0x3B0A6C7) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1EA17A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Object.Instantiate<Text>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("=" /* string literal */);
            *(0x3B0A6C7) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1EA17A8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.TextPrefab;
                x21 = &slot(methodof(UnityEngine.Object.Instantiate<Text>()));
                goto L_1EA17C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.TextPrefab;
            x21 = &slot(methodof(UnityEngine.Object.Instantiate<Text>()));
            L_1EA17C4:
            t1 = UnityEngine.Object.Instantiate<object>(x20);
            if (t1 == 0) {
                x0 = t1;
                goto L_1EA181C;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(t1) + 0x5E8))(t1, "=" /* string literal */, MEM64(MEM64(t1) + 0x5F0), x3, x4, x5, x6, x7);
            t3 = UnityEngine.Component.get_transform(t1);
            if (t3 == 0) {
                x0 = t3;
                goto L_1EA181C;
            }
            UnityEngine.Transform.SetParent(t3, this.SumRoot, 0); // tail call
            return;
            L_1EA181C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA1B00 Offset: 0x1EA1B00
        private void AddFactoryComponent(CargoFactoryProfileItemComponent input)
        {
            if ((*(0x3B0A6C8) & 1) != 0) {
                x1 = input;
                x19 = this;
                x20 = input;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1EA1B48;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Object.Instantiate<CargoFactoryProfileItemComponentUI>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A6C8) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1EA1B48:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = this.ComponentPrefab;
                x22 = &slot(methodof(UnityEngine.Object.Instantiate<CargoFactoryProfileItemComponentUI>()));
                goto L_1EA1B64;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = this.ComponentPrefab;
            x22 = &slot(methodof(UnityEngine.Object.Instantiate<CargoFactoryProfileItemComponentUI>()));
            L_1EA1B64:
            t1 = UnityEngine.Object.Instantiate<object>(x21);
            if (t1 == 0) {
                x0 = t1;
                goto L_1EA1BB8;
            }
            MEM64(t1 + 0x28) = input;
            IL2CPP_WRITE_BARRIER((t1 + 0x28), input);
            t2 = UnityEngine.Component.get_transform(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_1EA1BB8;
            }
            UnityEngine.Transform.SetParent(t2, this.SumRoot, 0);
            Pixelfactor.IP.UI.Screens.CargoFactory.CargoFactoryProfileItemComponentUI.Refresh(t1); // tail call
            return;
            L_1EA1BB8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA1A3C Offset: 0x1EA1A3C
        private void AddPlusSymbol()
        {
            if ((*(0x3B0A6C9) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1EA1A88;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Object.Instantiate<Text>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("+" /* string literal */);
            *(0x3B0A6C9) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1EA1A88:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.TextPrefab;
                x21 = &slot(methodof(UnityEngine.Object.Instantiate<Text>()));
                goto L_1EA1AA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.TextPrefab;
            x21 = &slot(methodof(UnityEngine.Object.Instantiate<Text>()));
            L_1EA1AA4:
            t1 = UnityEngine.Object.Instantiate<object>(x20);
            if (t1 == 0) {
                x0 = t1;
                goto L_1EA1AFC;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(t1) + 0x5E8))(t1, "+" /* string literal */, MEM64(MEM64(t1) + 0x5F0), x3, x4, x5, x6, x7);
            t3 = UnityEngine.Component.get_transform(t1);
            if (t3 == 0) {
                x0 = t3;
                goto L_1EA1AFC;
            }
            UnityEngine.Transform.SetParent(t3, this.SumRoot, 0); // tail call
            return;
            L_1EA1AFC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA1BBC Offset: 0x1EA1BBC
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
