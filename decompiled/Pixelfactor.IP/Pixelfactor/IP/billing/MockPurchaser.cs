// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.billing
// TypeDefIndex: 2309
// ============================================================================
namespace Pixelfactor.IP.billing
{
    public class MockPurchaser : MonoBehaviour, IPurchaser
    {
        // ---- Fields ----
        private IPProduct[] <Products>k__BackingField; // 0x18
        private PurchaseMadeHandler PurchaseMade; // 0x20
        private PurchaserInitialisedHandler Initialised; // 0x28
        private PurchasesRestoredHandler PurchasesRestored; // 0x30
        private PurchaserInitialisationFailedHandler InitialisationFailed; // 0x38
        private Nullable<int> <InitializationFailureResult>k__BackingField; // 0x40

        // ---- Methods ----

        // RVA: 0x2150AF8 Offset: 0x2150AF8
        public IPProduct[] get_Products()
        {
            return this.<Products>k__BackingField;
        }

        // RVA: 0x2150B00 Offset: 0x2150B00
        public void set_Products(IPProduct[] value)
        {
            this.<Products>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
            return;
        }

        // RVA: 0x2150B08 Offset: 0x2150B08
        public void add_PurchaseMade(PurchaseMadeHandler value)
        {
            if ((*(0x3B0BF74) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_2150B3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.billing.PurchaseMadeHandler));
            *(0x3B0BF74) = 1;
            L_2150B3C:
            x20 = (this + 0x20);
            x21 = this.PurchaseMade;
            x22 = &slot(typeof(Pixelfactor.IP.billing.PurchaseMadeHandler));
            L_2150B48:
            t1 = System.Delegate.Combine(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_2150B70;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_2150B9C;
            }
            x8 = t1;
            L_2150B70:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_2150B48;
            }
            return;
            L_2150B9C:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x2150BA4 Offset: 0x2150BA4
        public void remove_PurchaseMade(PurchaseMadeHandler value)
        {
            if ((*(0x3B0BF75) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_2150BD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.billing.PurchaseMadeHandler));
            *(0x3B0BF75) = 1;
            L_2150BD8:
            x20 = (this + 0x20);
            x21 = this.PurchaseMade;
            x22 = &slot(typeof(Pixelfactor.IP.billing.PurchaseMadeHandler));
            L_2150BE4:
            t1 = System.Delegate.Remove(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_2150C0C;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_2150C38;
            }
            x8 = t1;
            L_2150C0C:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_2150BE4;
            }
            return;
            L_2150C38:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x2150C40 Offset: 0x2150C40
        public void add_Initialised(PurchaserInitialisedHandler value)
        {
            if ((*(0x3B0BF76) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_2150C74;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.billing.PurchaserInitialisedHandler));
            *(0x3B0BF76) = 1;
            L_2150C74:
            x20 = (this + 0x28);
            x21 = this.Initialised;
            x22 = &slot(typeof(Pixelfactor.IP.billing.PurchaserInitialisedHandler));
            L_2150C80:
            t1 = System.Delegate.Combine(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_2150CA8;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_2150CD4;
            }
            x8 = t1;
            L_2150CA8:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_2150C80;
            }
            return;
            L_2150CD4:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x2150CDC Offset: 0x2150CDC
        public void remove_Initialised(PurchaserInitialisedHandler value)
        {
            if ((*(0x3B0BF77) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_2150D10;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.billing.PurchaserInitialisedHandler));
            *(0x3B0BF77) = 1;
            L_2150D10:
            x20 = (this + 0x28);
            x21 = this.Initialised;
            x22 = &slot(typeof(Pixelfactor.IP.billing.PurchaserInitialisedHandler));
            L_2150D1C:
            t1 = System.Delegate.Remove(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_2150D44;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_2150D70;
            }
            x8 = t1;
            L_2150D44:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_2150D1C;
            }
            return;
            L_2150D70:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x2150D78 Offset: 0x2150D78
        public void add_PurchasesRestored(PurchasesRestoredHandler value)
        {
            if ((*(0x3B0BF78) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_2150DAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.billing.PurchasesRestoredHandler));
            *(0x3B0BF78) = 1;
            L_2150DAC:
            x20 = (this + 0x30);
            x21 = this.PurchasesRestored;
            x22 = &slot(typeof(Pixelfactor.IP.billing.PurchasesRestoredHandler));
            L_2150DB8:
            t1 = System.Delegate.Combine(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_2150DE0;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_2150E0C;
            }
            x8 = t1;
            L_2150DE0:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_2150DB8;
            }
            return;
            L_2150E0C:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x2150E14 Offset: 0x2150E14
        public void remove_PurchasesRestored(PurchasesRestoredHandler value)
        {
            if ((*(0x3B0BF79) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_2150E48;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.billing.PurchasesRestoredHandler));
            *(0x3B0BF79) = 1;
            L_2150E48:
            x20 = (this + 0x30);
            x21 = this.PurchasesRestored;
            x22 = &slot(typeof(Pixelfactor.IP.billing.PurchasesRestoredHandler));
            L_2150E54:
            t1 = System.Delegate.Remove(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_2150E7C;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_2150EA8;
            }
            x8 = t1;
            L_2150E7C:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_2150E54;
            }
            return;
            L_2150EA8:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x2150EB0 Offset: 0x2150EB0
        public void add_InitialisationFailed(PurchaserInitialisationFailedHandler value)
        {
            if ((*(0x3B0BF7A) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_2150EE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.billing.PurchaserInitialisationFailedHandler));
            *(0x3B0BF7A) = 1;
            L_2150EE4:
            x20 = (this + 0x38);
            x21 = this.InitialisationFailed;
            x22 = &slot(typeof(Pixelfactor.IP.billing.PurchaserInitialisationFailedHandler));
            L_2150EF0:
            t1 = System.Delegate.Combine(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_2150F18;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_2150F44;
            }
            x8 = t1;
            L_2150F18:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_2150EF0;
            }
            return;
            L_2150F44:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x2150F4C Offset: 0x2150F4C
        public void remove_InitialisationFailed(PurchaserInitialisationFailedHandler value)
        {
            if ((*(0x3B0BF7B) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_2150F80;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.billing.PurchaserInitialisationFailedHandler));
            *(0x3B0BF7B) = 1;
            L_2150F80:
            x20 = (this + 0x38);
            x21 = this.InitialisationFailed;
            x22 = &slot(typeof(Pixelfactor.IP.billing.PurchaserInitialisationFailedHandler));
            L_2150F8C:
            t1 = System.Delegate.Remove(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_2150FB4;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_2150FE0;
            }
            x8 = t1;
            L_2150FB4:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_2150F8C;
            }
            return;
            L_2150FE0:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x2150FE8 Offset: 0x2150FE8
        public void Init()
        {
            return;
        }

        // RVA: 0x2150FEC Offset: 0x2150FEC
        public void RestorePurchases()
        {
            if (this.PurchasesRestored == 0) goto L_215100C;
            goto MEM64(this.PurchasesRestored + 0x18); // indirect jump / switch
            L_215100C:
            return;
        }

        // RVA: 0x2151010 Offset: 0x2151010
        public bool get_IsInitialised()
        {
            return 1;
        }

        // RVA: 0x2151018 Offset: 0x2151018
        public void BuyProductID(string productId)
        {
            Pixelfactor.IP.billing.Products.SetHasProduct(productId, 1);
            if (this.PurchaseMade == 0) goto L_215105C;
            goto MEM64(this.PurchaseMade + 0x18); // indirect jump / switch
            L_215105C:
            return;
        }

        // RVA: 0x21510D4 Offset: 0x21510D4
        public bool TryGetPriceText(string productId, out string price)
        {
            if ((*(0x3B0BF7C) & 1) != 0) {
                x19 = price;
                x2 = price;
                x20 = &slot("Buy (Free)" /* string literal */);
                goto L_2151108;
            }
            IL2CPP_RUNTIME_CLASS_INIT("Buy (Free)" /* string literal */);
            *(0x3B0BF7C) = 1;
            x20 = &slot("Buy (Free)" /* string literal */);
            L_2151108:
            MEM64(price) = MEM64(x20);
            IL2CPP_WRITE_BARRIER(price, MEM64(x20));
            return 1;
        }

        // RVA: 0x215112C Offset: 0x215112C
        public void Dispose()
        {
            if ((*(0x3B0BF7D) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2151160;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BF7D) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_2151160:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_2151170;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_2151170:
            UnityEngine.Object.Destroy(this); // tail call
            return;
        }

        // RVA: 0x2151184 Offset: 0x2151184
        public Nullable<int> get_InitializationFailureResult()
        {
            return this.<InitializationFailureResult>k__BackingField;
        }

        // RVA: 0x215118C Offset: 0x215118C
        public void set_InitializationFailureResult(Nullable<int> value)
        {
            this.<InitializationFailureResult>k__BackingField = value;
            return;
        }

        // RVA: 0x2151194 Offset: 0x2151194
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
