// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.IAP
// TypeDefIndex: 890
// ============================================================================
namespace Pixelfactor.IP.UI.IAP
{
    public class RequiredProductItem : MonoBehaviour
    {
        // ---- Fields ----
        public Text DescriptionText; // 0x18
        public Image StoreIcon; // 0x20
        public List<IPProduct> RequiredProducts; // 0x28

        // ---- Methods ----

        // RVA: 0x1EB4410 Offset: 0x1EB4410
        public void Refresh()
        {
            if ((*(0x3B0A78C) & 1) != 0) {
                x19 = this;
                x20 = 0x3b0a000;
                goto L_1EB443C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.TrimNulls<IPProduct>()));
            *(0x3B0A78C) = 1;
            x20 = 0x3b0a000;
            L_1EB443C:
            if (this.RequiredProducts == 0) goto L_1EB4480;
            Pixelfactor.Unity.Utils.CollectionExtensions.TrimNulls<object>(this.RequiredProducts);
            t1 = Pixelfactor.IP.UI.IAP.RequiredProductItem.AllProductsPurchased(this);
            Pixelfactor.IP.UI.IAP.RequiredProductItem.RefreshDescriptionText(this, (t1 & 1));
            Pixelfactor.IP.UI.IAP.RequiredProductItem.RefreshStoreImageColor(this, (t1 & 1)); // tail call
            return;
            L_1EB4480:
            return;
        }

        // RVA: 0x1EB4644 Offset: 0x1EB4644
        private void RefreshDescriptionText(bool allProductsPurchased)
        {
            if ((*(0x3B0A78D) & 1) != 0) {
                x0 = this;
                x1 = allProductsPurchased;
                x20 = allProductsPurchased;
                x21 = this;
                goto L_1EB4674;
            }
            IL2CPP_RUNTIME_CLASS_INIT("Unlocked" /* string literal */);
            *(0x3B0A78D) = 1;
            L_1EB4674:
            if ((allProductsPurchased & 1) == 0) {
                x19 = this.DescriptionText;
                goto L_1EB4694;
            }
            if (this.DescriptionText == 0) goto L_1EB46C0;
            x19 = this.DescriptionText;
            x8 = MEM64(this.DescriptionText);
            goto L_1EB46A8;
            L_1EB4694:
            t1 = Pixelfactor.IP.UI.IAP.RequiredProductItem.GetDescriptionText(this);
            if (x19 == 0) {
                x0 = t1;
                goto L_1EB46C0;
            }
            x8 = MEM64(x19);
            L_1EB46A8:
            goto MEM64(x8 + 0x5E8); // indirect jump / switch
            L_1EB46C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB47B8 Offset: 0x1EB47B8
        private string GetDescriptionText()
        {
            if ((*(0x3B0A78E) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1EB4854;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<IPProduct, string>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToArray<string>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<IPProduct, string>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<IPProduct>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<IPProduct>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.IAP.RequiredProductItem.<>c.<GetDescriptionText>b__5_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.IAP.RequiredProductItem.<>c));
            IL2CPP_RUNTIME_CLASS_INIT("Requires {0} packs" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(", " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Requires {0} pack" /* string literal */);
            *(0x3B0A78E) = 1;
            L_1EB4854:
            if (this.RequiredProducts == 0) goto L_1EB4988;
            if (MEM32(this.RequiredProducts + 0x18) >= 2) {
                x19 = this.RequiredProducts;
                goto L_1EB4898;
            }
            t1 = System.Collections.Generic.List<object>.get_Item(this.RequiredProducts, 0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1EB4988;
            }
            goto L_1EB4974;
            L_1EB4898:
            if (MEM32(typeof(Pixelfactor.IP.UI.IAP.RequiredProductItem.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.IAP.RequiredProductItem.<>c);
                x20 = &slot(", " /* string literal */);
                x23 = &slot(typeof(Pixelfactor.IP.UI.IAP.RequiredProductItem.<>c));
                goto L_1EB48BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.IAP.RequiredProductItem.<>c));
            x0 = typeof(Pixelfactor.IP.UI.IAP.RequiredProductItem.<>c);
            x20 = &slot(", " /* string literal */);
            x23 = &slot(typeof(Pixelfactor.IP.UI.IAP.RequiredProductItem.<>c));
            L_1EB48BC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x20 = MEM64(x20);
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1EB4928;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x20 = MEM64(x20);
                x21 = &slot(typeof(System.Func<IPProduct, string>));
                goto L_1EB48E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x20 = MEM64(x20);
            x21 = &slot(typeof(System.Func<IPProduct, string>));
            L_1EB48E4:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1EB4988;
            System.Func<object, object>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.IAP.RequiredProductItem.<>c.<GetDescriptionText>b__5_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x8), x0);
            x21 = x0;
            L_1EB4928:
            t2 = System.Linq.Enumerable.Select<object, object>(x19, x21);
            t3 = System.Linq.Enumerable.ToArray<object>(t2);
            t4 = System.String.Join(x20, t3);
            L_1EB4974:
            return System.String.Format("Requires {0} packs" /* string literal */, t4); // tail call
            L_1EB4988:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB448C Offset: 0x1EB448C
        public bool AllProductsPurchased()
        {
            if ((*(0x3B0A78F) & 1) != 0) {
                x19 = this;
                goto L_1EB44F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<IPProduct>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<IPProduct>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<IPProduct>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<IPProduct>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A78F) = 1;
            L_1EB44F0:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.RequiredProducts == 0) goto L_1EB459C;
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.RequiredProducts);
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<IPProduct>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<IPProduct>.MoveNext()));
            x22 = &slot(typeof(UnityEngine.Object));
            L_1EB452C:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1EB4580;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1EB4550;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1EB4550:
            t3 = UnityEngine.Object.op_Inequality(this, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1EB452C;
            }
            if (this == 0) {
                x0 = t3;
                goto L_1EB45B4;
            }
            t4 = Pixelfactor.IP.billing.IPProduct.get_IsPurchased(this);
            if ((t4 & 1) != 0) {
                x0 = t4;
                goto L_1EB452C;
            }
            x0 = t4;
            x19 = 5;
            goto L_1EB4584;
            L_1EB4580:
            x19 = 2;
            L_1EB4584:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1EB4590:
            x0 = (x19 != 5 ? 1 : 0);
            goto L_1EB45A0;
            L_1EB459C:
            x0 = 1;
            L_1EB45A0:
            return x0;
            L_1EB45B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1EB45C8;
            L_1EB45C8:
            if (x1 != 1) {
                x19 = x0;
                goto L_1EB4604;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t5) != 0) {
                x20 = MEM64(t5);
                goto L_1EB460C;
            }
            x19 = 0;
            goto L_1EB4590;
            L_1EB4604:
            x20 = 0;
            goto L_1EB4618;
            L_1EB460C:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_1EB4618:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1EB4638;
            _Unwind_Resume(x19);
            L_1EB4638:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1EB46C4 Offset: 0x1EB46C4
        private void RefreshStoreImageColor(bool purchased)
        {
            if ((*(0x3B0A790) & 1) != 0) {
                x1 = purchased;
                x19 = this;
                x20 = purchased;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1EB4700;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0A790) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1EB4700:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = this.StoreIcon;
                goto L_1EB4714;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = this.StoreIcon;
            L_1EB4714:
            if (*(0x3B07B16) != 0) goto L_1EB4734;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1EB4734:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1EB4748;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1EB4748:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1EB47B4;
            if ((purchased & 1) == 0) {
                x11 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                x8 = MEM64(x0 + 0xB8);
                goto L_1EB4770;
            }
            if (x19 != 0) {
                x10 = (MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1a8);
                x11 = (MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1ac);
                x8 = (MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1a0);
                x9 = (MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1a4);
                goto L_1EB4784;
            }
            goto L_1EB47B4;
            L_1EB4770:
            if (x19 == 0) goto L_1EB47B4;
            x10 = (x11 + 0x198);
            x11 = (x11 + 0x19c);
            x8 = (x11 + 0x190);
            x9 = (x11 + 0x194);
            L_1EB4784:
            goto MEM64(MEM64(x19) + 0x2A8); // indirect jump / switch
            L_1EB47B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB498C Offset: 0x1EB498C
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
