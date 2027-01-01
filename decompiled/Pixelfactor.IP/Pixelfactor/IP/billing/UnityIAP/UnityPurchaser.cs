// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.billing.UnityIAP
// TypeDefIndex: 2316
// ============================================================================
namespace Pixelfactor.IP.billing.UnityIAP
{
    public class UnityPurchaser : MonoBehaviour, IStoreListener, IPurchaser
    {
        // ---- Fields ----
        private Nullable<int> initializationFailureResult; // 0x18
        private static IStoreController storeController; // 0x0
        private static IExtensionProvider m_StoreExtensionProvider; // 0x8
        private PurchaseMadeHandler PurchaseMade; // 0x20
        private PurchaserInitialisedHandler Initialised; // 0x28
        private PurchasesRestoredHandler PurchasesRestored; // 0x30
        private PurchaserInitialisationFailedHandler InitialisationFailed; // 0x38
        private IPProduct[] <Products>k__BackingField; // 0x40

        // ---- Methods ----

        // RVA: 0x21519E0 Offset: 0x21519E0
        public void add_PurchaseMade(PurchaseMadeHandler value)
        {
            if ((*(0x3B0BF83) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_2151A14;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.billing.PurchaseMadeHandler));
            *(0x3B0BF83) = 1;
            L_2151A14:
            x20 = (this + 0x20);
            x21 = this.PurchaseMade;
            x22 = &slot(typeof(Pixelfactor.IP.billing.PurchaseMadeHandler));
            L_2151A20:
            t1 = System.Delegate.Combine(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_2151A48;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_2151A74;
            }
            x8 = t1;
            L_2151A48:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_2151A20;
            }
            return;
            L_2151A74:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x2151A7C Offset: 0x2151A7C
        public void remove_PurchaseMade(PurchaseMadeHandler value)
        {
            if ((*(0x3B0BF84) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_2151AB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.billing.PurchaseMadeHandler));
            *(0x3B0BF84) = 1;
            L_2151AB0:
            x20 = (this + 0x20);
            x21 = this.PurchaseMade;
            x22 = &slot(typeof(Pixelfactor.IP.billing.PurchaseMadeHandler));
            L_2151ABC:
            t1 = System.Delegate.Remove(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_2151AE4;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_2151B10;
            }
            x8 = t1;
            L_2151AE4:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_2151ABC;
            }
            return;
            L_2151B10:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x2151B18 Offset: 0x2151B18
        public void add_Initialised(PurchaserInitialisedHandler value)
        {
            if ((*(0x3B0BF85) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_2151B4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.billing.PurchaserInitialisedHandler));
            *(0x3B0BF85) = 1;
            L_2151B4C:
            x20 = (this + 0x28);
            x21 = this.Initialised;
            x22 = &slot(typeof(Pixelfactor.IP.billing.PurchaserInitialisedHandler));
            L_2151B58:
            t1 = System.Delegate.Combine(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_2151B80;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_2151BAC;
            }
            x8 = t1;
            L_2151B80:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_2151B58;
            }
            return;
            L_2151BAC:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x2151BB4 Offset: 0x2151BB4
        public void remove_Initialised(PurchaserInitialisedHandler value)
        {
            if ((*(0x3B0BF86) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_2151BE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.billing.PurchaserInitialisedHandler));
            *(0x3B0BF86) = 1;
            L_2151BE8:
            x20 = (this + 0x28);
            x21 = this.Initialised;
            x22 = &slot(typeof(Pixelfactor.IP.billing.PurchaserInitialisedHandler));
            L_2151BF4:
            t1 = System.Delegate.Remove(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_2151C1C;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_2151C48;
            }
            x8 = t1;
            L_2151C1C:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_2151BF4;
            }
            return;
            L_2151C48:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x2151C50 Offset: 0x2151C50
        public void add_PurchasesRestored(PurchasesRestoredHandler value)
        {
            if ((*(0x3B0BF87) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_2151C84;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.billing.PurchasesRestoredHandler));
            *(0x3B0BF87) = 1;
            L_2151C84:
            x20 = (this + 0x30);
            x21 = this.PurchasesRestored;
            x22 = &slot(typeof(Pixelfactor.IP.billing.PurchasesRestoredHandler));
            L_2151C90:
            t1 = System.Delegate.Combine(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_2151CB8;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_2151CE4;
            }
            x8 = t1;
            L_2151CB8:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_2151C90;
            }
            return;
            L_2151CE4:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x2151CEC Offset: 0x2151CEC
        public void remove_PurchasesRestored(PurchasesRestoredHandler value)
        {
            if ((*(0x3B0BF88) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_2151D20;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.billing.PurchasesRestoredHandler));
            *(0x3B0BF88) = 1;
            L_2151D20:
            x20 = (this + 0x30);
            x21 = this.PurchasesRestored;
            x22 = &slot(typeof(Pixelfactor.IP.billing.PurchasesRestoredHandler));
            L_2151D2C:
            t1 = System.Delegate.Remove(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_2151D54;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_2151D80;
            }
            x8 = t1;
            L_2151D54:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_2151D2C;
            }
            return;
            L_2151D80:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x2151D88 Offset: 0x2151D88
        public void add_InitialisationFailed(PurchaserInitialisationFailedHandler value)
        {
            if ((*(0x3B0BF89) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_2151DBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.billing.PurchaserInitialisationFailedHandler));
            *(0x3B0BF89) = 1;
            L_2151DBC:
            x20 = (this + 0x38);
            x21 = this.InitialisationFailed;
            x22 = &slot(typeof(Pixelfactor.IP.billing.PurchaserInitialisationFailedHandler));
            L_2151DC8:
            t1 = System.Delegate.Combine(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_2151DF0;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_2151E1C;
            }
            x8 = t1;
            L_2151DF0:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_2151DC8;
            }
            return;
            L_2151E1C:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x2151E24 Offset: 0x2151E24
        public void remove_InitialisationFailed(PurchaserInitialisationFailedHandler value)
        {
            if ((*(0x3B0BF8A) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_2151E58;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.billing.PurchaserInitialisationFailedHandler));
            *(0x3B0BF8A) = 1;
            L_2151E58:
            x20 = (this + 0x38);
            x21 = this.InitialisationFailed;
            x22 = &slot(typeof(Pixelfactor.IP.billing.PurchaserInitialisationFailedHandler));
            L_2151E64:
            t1 = System.Delegate.Remove(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_2151E8C;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_2151EB8;
            }
            x8 = t1;
            L_2151E8C:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_2151E64;
            }
            return;
            L_2151EB8:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x2151EC0 Offset: 0x2151EC0
        public void Init()
        {
            if ((*(0x3B0BF8B) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.billing.UnityIAP.UnityPurchaser));
                goto L_2151EF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.billing.UnityIAP.UnityPurchaser));
            *(0x3B0BF8B) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.billing.UnityIAP.UnityPurchaser));
            L_2151EF4:
            if (MEM64(MEM64(MEM64(x21) + 0xB8)) == 0) goto L_2151F10;
            return;
            L_2151F10:
        }

        // RVA: 0x215213C Offset: 0x215213C
        public Nullable<int> get_InitializationFailureResult()
        {
            return this.initializationFailureResult;
        }

        // RVA: 0x2152144 Offset: 0x2152144
        private void set_InitializationFailureResult(Nullable<int> value)
        {
            this.initializationFailureResult = value;
            return;
        }

        // RVA: 0x215214C Offset: 0x215214C
        public IPProduct[] get_Products()
        {
            return this.<Products>k__BackingField;
        }

        // RVA: 0x2152154 Offset: 0x2152154
        public void set_Products(IPProduct[] value)
        {
            this.<Products>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x40), value); // tail call
            return;
        }

        // RVA: 0x215215C Offset: 0x215215C
        public bool get_IsInitialised()
        {
            if ((*(0x3B0BF8E) & 1) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.billing.UnityIAP.UnityPurchaser));
                goto L_215218C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.billing.UnityIAP.UnityPurchaser));
            *(0x3B0BF8E) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.billing.UnityIAP.UnityPurchaser));
            L_215218C:
            if (MEM64(MEM64(MEM64(x20) + 0xB8)) == 0) goto L_21521AC;
            x0 = (MEM64(MEM64(MEM64(x20) + 0xB8) + 0x8) != 0 ? 1 : 0);
            goto L_21521B0;
            L_21521AC:
            x0 = 0;
            L_21521B0:
            return x0;
        }

        // RVA: 0x2151F20 Offset: 0x2151F20
        public void InitializePurchasing()
        {
            if ((*(0x3B0BF8C) & 1) != 0) {
                x19 = this;
                goto L_2151F80;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Array.Empty<IPurchasingModule>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Purchasing.StandardPurchasingModule));
            IL2CPP_RUNTIME_CLASS_INIT("Products have not been set" /* string literal */);
            *(0x3B0BF8C) = 1;
            L_2151F80:
            if (this.<Products>k__BackingField == 0) goto L_21520C4;
            if ((*(0x3B0BF8E) & 1) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.billing.UnityIAP.UnityPurchaser));
                goto L_2151FB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.billing.UnityIAP.UnityPurchaser));
            *(0x3B0BF8E) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.billing.UnityIAP.UnityPurchaser));
            L_2151FB0:
            if (MEM64(MEM64(MEM64(x21) + 0xB8)) == 0) goto L_2151FC8;
            if (MEM64(MEM64(MEM64(x21) + 0xB8) + 0x8) != 0) goto L_2152124;
            L_2151FC8:
            if (MEM32(typeof(UnityEngine.Purchasing.StandardPurchasingModule) + 0xE0) != 0) {
                x20 = &slot(methodof(System.Array.Empty<IPurchasingModule>()));
                goto L_2151FE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Purchasing.StandardPurchasingModule));
            x20 = &slot(methodof(System.Array.Empty<IPurchasingModule>()));
            L_2151FE8:
            t1 = UnityEngine.Purchasing.StandardPurchasingModule.Instance();
            if (MEM64(MEM64(x20) + 0x38) != 0) {
                x20 = t1;
                x21 = MEM64(x20);
                x8 = MEM64(MEM64(x20) + 0x38);
                goto L_215200C;
            }
            il2cpp_helper_0xAFFFA8(MEM64(x20));
            x20 = t1;
            x21 = MEM64(x20);
            x8 = MEM64(MEM64(x20) + 0x38);
            L_215200C:
            if ((MEM8(MEM64(x8 + 0x10) + 0x132) & 1) != 0) {
                x0 = MEM64(x8 + 0x10);
                goto L_215201C;
            }
            il2cpp_helper_0xAFFF4C(MEM64(x8 + 0x10));
            L_215201C:
            if (MEM32(x0 + 0xE0) != 0) goto L_2152028;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_2152028:
            if ((MEM8(MEM64(MEM64(x21 + 0x38) + 0x10) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(x21 + 0x38) + 0x10);
                goto L_215203C;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x21 + 0x38) + 0x10));
            L_215203C:
            t2 = UnityEngine.Purchasing.ConfigurationBuilder.Instance(x20, MEM64(MEM64(x0 + 0xB8)));
            if (this.<Products>k__BackingField == 0) {
                x0 = t2;
                goto L_2152134;
            }
            if (MEM32(this.<Products>k__BackingField + 0x18) < 1) {
                x20 = t2;
                goto L_21520A8;
            }
            x0 = t2;
            x20 = t2;
            x21 = this.<Products>k__BackingField;
            x22 = 0;
            x8 = MEM32(this.<Products>k__BackingField + 0x18);
            L_215206C:
            if (x22 >= x8) goto L_2152138;
            if (MEM64((x21 + x22) + 0x20) == 0) goto L_2152134;
            if (x20 == 0) goto L_2152134;
            t3 = UnityEngine.Purchasing.ConfigurationBuilder.AddProduct(x20, MEM64(MEM64((x21 + x22) + 0x20) + 0x18), 1);
            if ((x22 + 1) < MEM32(x21 + 0x18)) {
                x0 = t3;
                x22 = (x22 + 1);
                x8 = MEM32(x21 + 0x18);
                goto L_215206C;
            }
            L_21520A8:
            UnityEngine.Purchasing.UnityPurchasing.Initialize(this, x20); // tail call
            return;
            L_21520C4:
            if (MEM32(typeof(Pixelfactor.IP.LogWrapper) + 0xE0) != 0) goto L_21520DC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.LogWrapper));
            L_21520DC:
            t4 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t4 & 1) == 0) goto L_2152124;
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = &slot("Products have not been set" /* string literal */);
                goto L_2152108;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = &slot("Products have not been set" /* string literal */);
            L_2152108:
            UnityEngine.Debug.LogError(MEM64(x20), this); // tail call
            return;
            L_2152124:
            return;
            L_2152134:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2152138:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x215221C Offset: 0x215221C
        public bool TryGetPriceText(string productId, out string price)
        {
            if ((*(0x3B0BF8D) & 1) != 0) {
                x19 = productId;
                x2 = price;
                x20 = price;
                goto L_215228C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Purchasing.IStoreController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.billing.UnityIAP.UnityPurchaser));
            IL2CPP_RUNTIME_CLASS_INIT("$0.01" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Unknown product: " /* string literal */);
            *(0x3B0BF8D) = 1;
            L_215228C:
            MEM64(price) = 0;
            IL2CPP_WRITE_BARRIER(price, 0);
            if ((*(0x3B0BF8E) & 1) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.billing.UnityIAP.UnityPurchaser));
                goto L_21522C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.billing.UnityIAP.UnityPurchaser));
            *(0x3B0BF8E) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.billing.UnityIAP.UnityPurchaser));
            L_21522C4:
            if (MEM64(MEM64(MEM64(x21) + 0xB8)) == 0) goto L_21523F8;
            if (MEM64(MEM64(MEM64(x21) + 0xB8) + 0x8) == 0) goto L_21523F8;
            if (MEM16(MEM64(MEM64(MEM64(MEM64(x21) + 0xB8))) + 0x12A) == 0) {
                x1 = typeof(UnityEngine.Purchasing.IStoreController);
                x21 = MEM64(MEM64(MEM64(x21) + 0xB8));
                goto L_2152314;
            }
            x1 = typeof(UnityEngine.Purchasing.IStoreController);
            x10 = (MEM64(MEM64(MEM64(MEM64(MEM64(x21) + 0xB8))) + 0xB0) + 8);
            x21 = MEM64(MEM64(MEM64(x21) + 0xB8));
            x8 = MEM64(MEM64(MEM64(MEM64(x21) + 0xB8)));
            x9 = MEM16(MEM64(MEM64(MEM64(MEM64(x21) + 0xB8))) + 0x12A);
            L_21522FC:
            if (MEM64(x10 - 0x8) == x1) goto L_2152324;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21522FC;
            }
            L_2152314:
            il2cpp_helper_0xB00148(x21);
            goto L_2152330;
            L_2152324:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2152330:
            t1 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t1;
                goto L_215240C;
            }
            t2 = UnityEngine.Purchasing.ProductCollection.WithID(t1, productId);
            if (t2 == 0) goto L_2152390;
            if (MEM64(t2 + 0x18) == 0) {
                x0 = t2;
                goto L_215240C;
            }
            t3 = System.String.op_Inequality(MEM64(MEM64(t2 + 0x18) + 0x10), "$0.01" /* string literal */);
            if ((t3 & 1) == 0) goto L_21523F8;
            MEM64(price) = MEM64(MEM64(t2 + 0x18) + 0x10);
            IL2CPP_WRITE_BARRIER(price, MEM64(MEM64(t2 + 0x18) + 0x10));
            x0 = 1;
            goto L_21523FC;
            L_2152390:
            if (MEM32(typeof(Pixelfactor.IP.LogWrapper) + 0xE0) != 0) goto L_21523A8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.LogWrapper));
            L_21523A8:
            t4 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t4 & 1) == 0) goto L_21523F8;
            t5 = System.String.Concat("Unknown product: " /* string literal */, x19);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x19 = t5;
                goto L_21523EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x19 = t5;
            L_21523EC:
            UnityEngine.Debug.LogError(x19);
            L_21523F8:
            x0 = 0;
            L_21523FC:
            return x0;
            L_215240C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21521BC Offset: 0x21521BC
        private bool IsInitialized()
        {
            if ((*(0x3B0BF8E) & 1) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.billing.UnityIAP.UnityPurchaser));
                goto L_21521EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.billing.UnityIAP.UnityPurchaser));
            *(0x3B0BF8E) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.billing.UnityIAP.UnityPurchaser));
            L_21521EC:
            if (MEM64(MEM64(MEM64(x20) + 0xB8)) == 0) goto L_215220C;
            x0 = (MEM64(MEM64(MEM64(x20) + 0xB8) + 0x8) != 0 ? 1 : 0);
            goto L_2152210;
            L_215220C:
            x0 = 0;
            L_2152210:
            return x0;
        }

        // RVA: 0x2152410 Offset: 0x2152410
        public void BuyProductID(string productId)
        {
            if ((*(0x3B0BF8F) & 1) != 0) {
                x0 = this;
                x1 = productId;
                x19 = productId;
                x20 = this;
                goto L_2152490;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Purchasing.IStoreController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.billing.UnityIAP.UnityPurchaser));
            IL2CPP_RUNTIME_CLASS_INIT("Purchasing product asychronously: '{0}'" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("BuyProductID: FAIL. Not purchasing product, either is not found or is not available for purchase" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("BuyProductID FAIL. Not initialized." /* string literal */);
            *(0x3B0BF8F) = 1;
            L_2152490:
            if ((*(0x3B0BF8E) & 1) != 0) {
                x22 = &slot(typeof(Pixelfactor.IP.billing.UnityIAP.UnityPurchaser));
                goto L_21524B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.billing.UnityIAP.UnityPurchaser));
            *(0x3B0BF8E) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.billing.UnityIAP.UnityPurchaser));
            L_21524B8:
            if (MEM64(MEM64(MEM64(x22) + 0xB8)) == 0) {
                x23 = &slot(typeof(UnityEngine.Debug));
                x25 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_2152528;
            }
            if (MEM64(MEM64(MEM64(x22) + 0xB8) + 0x8) == 0) {
                x23 = &slot(typeof(UnityEngine.Debug));
                x25 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_2152528;
            }
            if (MEM16(MEM64(MEM64(MEM64(MEM64(x22) + 0xB8))) + 0x12A) == 0) {
                x1 = typeof(UnityEngine.Purchasing.IStoreController);
                x21 = MEM64(MEM64(MEM64(x22) + 0xB8));
                x23 = &slot(typeof(UnityEngine.Debug));
                x24 = &slot(typeof(UnityEngine.Purchasing.IStoreController));
                x25 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_2152518;
            }
            x1 = typeof(UnityEngine.Purchasing.IStoreController);
            x10 = (MEM64(MEM64(MEM64(MEM64(MEM64(x22) + 0xB8))) + 0xB0) + 8);
            x21 = MEM64(MEM64(MEM64(x22) + 0xB8));
            x23 = &slot(typeof(UnityEngine.Debug));
            x24 = &slot(typeof(UnityEngine.Purchasing.IStoreController));
            x25 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            x8 = MEM64(MEM64(MEM64(MEM64(x22) + 0xB8)));
            x9 = MEM16(MEM64(MEM64(MEM64(MEM64(x22) + 0xB8))) + 0x12A);
            L_2152500:
            if (MEM64(x10 - 0x8) == x1) goto L_2152578;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2152500;
            }
            L_2152518:
            il2cpp_helper_0xB00148(x21);
            goto L_2152584;
            L_2152528:
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_2152538;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_2152538:
            t1 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t1 & 1) == 0) goto L_21525D0;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x19 = &slot("BuyProductID FAIL. Not initialized." /* string literal */);
                goto L_215255C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x19 = &slot("BuyProductID FAIL. Not initialized." /* string literal */);
            L_215255C:
            UnityEngine.Debug.Log(MEM64(x19)); // tail call
            return;
            L_2152578:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2152584:
            t2 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t2;
                goto L_21526C4;
            }
            t3 = UnityEngine.Purchasing.ProductCollection.WithID(t2, x19);
            if (t3 == 0) goto L_21525D0;
            t4 = UnityEngine.Purchasing.Product.get_hasReceipt(t3);
            if ((t4 & 1) == 0) {
                x21 = t3;
                goto L_21525E4;
            }
            Pixelfactor.IP.billing.UnityIAP.UnityPurchaser.OnProcessedPurchase(this, x19); // tail call
            return;
            L_21525D0:
            return;
            L_21525E4:
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_21525F4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_21525F4:
            t5 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_2152644;
            }
            if (MEM64(x21 + 0x10) == 0) {
                x0 = t5;
                goto L_21526C4;
            }
            t6 = System.String.Format("Purchasing product asychronously: '{0}'" /* string literal */, MEM64(MEM64(x21 + 0x10) + 0x10));
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x19 = t6;
                goto L_2152638;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x19 = t6;
            L_2152638:
            UnityEngine.Debug.Log(x19);
            L_2152644:
            if (MEM64(MEM64(MEM64(x22) + 0xB8)) == 0) goto L_21526C4;
            if (MEM16(MEM64(MEM64(MEM64(MEM64(x22) + 0xB8))) + 0x12A) == 0) {
                x1 = MEM64(x24);
                x19 = MEM64(MEM64(MEM64(x22) + 0xB8));
                goto L_2152684;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(MEM64(MEM64(MEM64(x22) + 0xB8))) + 0xB0) + 8);
            x19 = MEM64(MEM64(MEM64(x22) + 0xB8));
            x8 = MEM64(MEM64(MEM64(MEM64(x22) + 0xB8)));
            x9 = MEM16(MEM64(MEM64(MEM64(MEM64(x22) + 0xB8))) + 0x12A);
            L_215266C:
            if (MEM64(x10 - 0x8) == x1) goto L_2152694;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_215266C;
            }
            L_2152684:
            il2cpp_helper_0xB00148(x19);
            goto L_21526A4;
            L_2152694:
            x0 = ((x8 + (MEM32(x10) + 3)) + 0x138);
            L_21526A4:
            goto MEM64(x0); // indirect jump / switch
            L_21526C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2152718 Offset: 0x2152718
        public void RestorePurchases()
        {
            if ((*(0x3B0BF90) & 1) != 0) {
                x19 = this;
                goto L_21527C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Purchasing.IAppleExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Purchasing.IExtensionProvider.GetExtension<IAppleExtensions>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.RuntimePlatform));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.billing.UnityIAP.UnityPurchaser.<RestorePurchases>b__29_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.billing.UnityIAP.UnityPurchaser));
            IL2CPP_RUNTIME_CLASS_INIT("RestorePurchases FAIL. Not supported on this platform. Current = " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("RestorePurchases started ..." /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("RestorePurchases FAIL. Not initialized." /* string literal */);
            *(0x3B0BF90) = 1;
            L_21527C4:
            if ((*(0x3B0BF8E) & 1) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.billing.UnityIAP.UnityPurchaser));
                goto L_21527EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.billing.UnityIAP.UnityPurchaser));
            *(0x3B0BF8E) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.billing.UnityIAP.UnityPurchaser));
            L_21527EC:
            if (MEM64(MEM64(MEM64(x21) + 0xB8)) == 0) {
                x20 = &slot(typeof(UnityEngine.Debug));
                x22 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_21528D8;
            }
            if (MEM64(MEM64(MEM64(x21) + 0xB8) + 0x8) == 0) {
                x20 = &slot(typeof(UnityEngine.Debug));
                x22 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_21528D8;
            }
            t1 = UnityEngine.Application.get_platform();
            if (t1 == 8) {
                x20 = &slot(typeof(UnityEngine.Debug));
                x22 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_2152834;
            }
            t2 = UnityEngine.Application.get_platform();
            if (t2 != 1) {
                x20 = &slot(typeof(UnityEngine.Debug));
                x22 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_2152928;
            }
            x20 = &slot(typeof(UnityEngine.Debug));
            x22 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_2152834:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_2152844;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_2152844:
            t3 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_2152874;
            }
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot("RestorePurchases started ..." /* string literal */);
                goto L_2152868;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot("RestorePurchases started ..." /* string literal */);
            L_2152868:
            UnityEngine.Debug.Log(MEM64(x20));
            L_2152874:
            if (MEM64(MEM64(MEM64(x21) + 0xB8) + 0x8) == 0) goto L_2152A9C;
            if (MEM16(MEM64(MEM64(MEM64(MEM64(x21) + 0xB8) + 0x8)) + 0x12A) == 0) {
                x1 = MEM64(methodof(UnityEngine.Purchasing.IExtensionProvider.GetExtension<IAppleExtensions>()) + 0x20);
                x2 = MEM16(methodof(UnityEngine.Purchasing.IExtensionProvider.GetExtension<IAppleExtensions>()) + 0x50);
                x20 = MEM64(MEM64(MEM64(x21) + 0xB8) + 0x8);
                x21 = methodof(UnityEngine.Purchasing.IExtensionProvider.GetExtension<IAppleExtensions>());
                x22 = &slot(typeof(System.Action<bool>));
                goto L_21528CC;
            }
            x1 = MEM64(methodof(UnityEngine.Purchasing.IExtensionProvider.GetExtension<IAppleExtensions>()) + 0x20);
            x10 = (MEM64(MEM64(MEM64(MEM64(MEM64(x21) + 0xB8) + 0x8)) + 0xB0) + 8);
            x2 = MEM16(methodof(UnityEngine.Purchasing.IExtensionProvider.GetExtension<IAppleExtensions>()) + 0x50);
            x20 = MEM64(MEM64(MEM64(x21) + 0xB8) + 0x8);
            x21 = methodof(UnityEngine.Purchasing.IExtensionProvider.GetExtension<IAppleExtensions>());
            x22 = &slot(typeof(System.Action<bool>));
            x8 = MEM64(MEM64(MEM64(MEM64(x21) + 0xB8) + 0x8));
            x9 = MEM16(MEM64(MEM64(MEM64(MEM64(x21) + 0xB8) + 0x8)) + 0x12A);
            L_21528B4:
            if (MEM64(x10 - 0x8) == x1) goto L_21529C4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21528B4;
            }
            L_21528CC:
            il2cpp_helper_0xB00148(x20);
            goto L_21529D4;
            L_21528D8:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_21528E8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_21528E8:
            t4 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t4 & 1) == 0) goto L_21529B0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = &slot("RestorePurchases FAIL. Not initialized." /* string literal */);
                goto L_215290C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = &slot("RestorePurchases FAIL. Not initialized." /* string literal */);
            L_215290C:
            UnityEngine.Debug.Log(MEM64(x19)); // tail call
            return;
            L_2152928:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_2152938;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_2152938:
            t5 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t5 & 1) == 0) goto L_21529B0;
            t6 = UnityEngine.Application.get_platform();
            local_18 = t6;
            local_8 = typeof(UnityEngine.RuntimePlatform);
            local_10 = -1;
            t7 = System.Enum.ToString((sp + 8));
            t8 = System.String.Concat("RestorePurchases FAIL. Not supported on this platform. Current = " /* string literal */, t7);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = t8;
                goto L_21529A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = t8;
            L_21529A4:
            UnityEngine.Debug.Log(x19);
            L_21529B0:
            return;
            L_21529C4:
            x0 = ((x8 + (MEM32(x10) + x2)) + 0x138);
            L_21529D4:
            il2cpp_helper_0xB0EA7C(MEM64(x0 + 0x8));
            t9 = INDIRECT_CALL(MEM64(x0 + 0x8))(x20, x0, x2, x3, x4, x5, x6, x7);
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_2152A9C;
            System.Action<bool>.ctor(x0, x19, methodof(Pixelfactor.IP.billing.UnityIAP.UnityPurchaser.<RestorePurchases>b__29_0()));
            if (t9 == 0) goto L_2152A9C;
            if (MEM16(MEM64(t9) + 0x12A) == 0) {
                x1 = typeof(UnityEngine.Purchasing.IAppleExtensions);
                x20 = t9;
                x21 = x0;
                goto L_2152A5C;
            }
            x1 = typeof(UnityEngine.Purchasing.IAppleExtensions);
            x10 = (MEM64(MEM64(t9) + 0xB0) + 8);
            x20 = t9;
            x21 = x0;
            x8 = MEM64(t9);
            x9 = MEM16(MEM64(t9) + 0x12A);
            L_2152A44:
            if (MEM64(x10 - 0x8) == x1) goto L_2152A6C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2152A44;
            }
            L_2152A5C:
            il2cpp_helper_0xB00148(x20);
            goto L_2152A7C;
            L_2152A6C:
            x0 = ((x8 + (MEM32(x10) + 2)) + 0x138);
            L_2152A7C:
            goto MEM64(x0); // indirect jump / switch
            L_2152A9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2152AA0 Offset: 0x2152AA0
        public void OnInitialized(IStoreController controller, IExtensionProvider extensions)
        {
            if ((*(0x3B0BF91) & 1) != 0) {
                x1 = controller;
                x19 = this;
                x2 = extensions;
                x20 = extensions;
                x21 = controller;
                x22 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_2152B14;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Purchasing.IStoreController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.billing.UnityIAP.UnityPurchaser));
            IL2CPP_RUNTIME_CLASS_INIT("OnInitialized: PASS" /* string literal */);
            *(0x3B0BF91) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_2152B14:
            this.initializationFailureResult = 0;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_2152B28;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_2152B28:
            t1 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t1 & 1) == 0) {
                x22 = &slot(typeof(Pixelfactor.IP.billing.UnityIAP.UnityPurchaser));
                goto L_2152B68;
            }
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x22 = &slot(typeof(Pixelfactor.IP.billing.UnityIAP.UnityPurchaser));
                x23 = &slot("OnInitialized: PASS" /* string literal */);
                goto L_2152B5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x22 = &slot(typeof(Pixelfactor.IP.billing.UnityIAP.UnityPurchaser));
            x23 = &slot("OnInitialized: PASS" /* string literal */);
            L_2152B5C:
            UnityEngine.Debug.Log(MEM64(x23));
            L_2152B68:
            MEM64(MEM64(MEM64(x22) + 0xB8)) = controller;
            IL2CPP_WRITE_BARRIER(MEM64(MEM64(x22) + 0xB8), controller);
            MEM64(MEM64(MEM64(x22) + 0xB8) + 0x8) = extensions;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x22) + 0xB8) + 0x8), extensions);
            if (this.<Products>k__BackingField == 0) goto L_2152CB0;
            if (MEM32(this.<Products>k__BackingField + 0x18) < 1) goto L_2152C70;
            x21 = this.<Products>k__BackingField;
            x23 = 0;
            x24 = &slot(typeof(UnityEngine.Purchasing.IStoreController));
            x8 = MEM32(this.<Products>k__BackingField + 0x18);
            L_2152BB8:
            if (x23 >= x8) goto L_2152CB4;
            if (MEM64(MEM64(MEM64(x22) + 0xB8)) == 0) goto L_2152CB0;
            if (MEM16(MEM64(MEM64(MEM64(MEM64(x22) + 0xB8))) + 0x12A) == 0) {
                x1 = MEM64(x24);
                x20 = MEM64(MEM64(MEM64(x22) + 0xB8));
                x25 = MEM64((x21 + x23) + 0x20);
                goto L_2152C08;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(MEM64(MEM64(MEM64(x22) + 0xB8))) + 0xB0) + 8);
            x20 = MEM64(MEM64(MEM64(x22) + 0xB8));
            x25 = MEM64((x21 + x23) + 0x20);
            x8 = MEM64(MEM64(MEM64(MEM64(x22) + 0xB8)));
            x9 = MEM16(MEM64(MEM64(MEM64(MEM64(x22) + 0xB8))) + 0x12A);
            L_2152BF0:
            if (MEM64(x10 - 0x8) == x1) goto L_2152C18;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2152BF0;
            }
            L_2152C08:
            il2cpp_helper_0xB00148(x20);
            goto L_2152C24;
            L_2152C18:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2152C24:
            t2 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (x25 == 0) {
                x0 = t2;
                goto L_2152CB0;
            }
            if (t2 == 0) {
                x0 = t2;
                goto L_2152CB0;
            }
            t3 = UnityEngine.Purchasing.ProductCollection.WithID(t2, MEM64(x25 + 0x18));
            if (t3 == 0) {
                x0 = t3;
                goto L_2152C60;
            }
            t4 = UnityEngine.Purchasing.Product.get_hasReceipt(t3);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_2152C60;
            }
            Pixelfactor.IP.billing.Products.SetHasProduct(MEM64(x25 + 0x18), 1);
            L_2152C60:
            if ((x23 + 1) < MEM32(x21 + 0x18)) {
                x23 = (x23 + 1);
                x8 = MEM32(x21 + 0x18);
                goto L_2152BB8;
            }
            L_2152C70:
            if (this.Initialised == 0) goto L_2152C9C;
            goto MEM64(this.Initialised + 0x18); // indirect jump / switch
            L_2152C9C:
            return;
            L_2152CB0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2152CB4:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x2152CB8 Offset: 0x2152CB8
        public void OnInitializeFailed(InitializationFailureReason error)
        {
            if ((*(0x3B0BF92) & 1) != 0) {
                x0 = this;
                x19 = this;
                x20 = error;
                x21 = &slot(typeof(UnityEngine.Debug));
                x22 = &slot("Purchase Initializaion Failure:  Reason:" /* string literal */);
                x23 = &slot(typeof(UnityEngine.Purchasing.InitializationFailureReason));
                goto L_2152D30;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Purchasing.InitializationFailureReason));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT("Purchase Initializaion Failure:  Reason:" /* string literal */);
            *(0x3B0BF92) = 1;
            x21 = &slot(typeof(UnityEngine.Debug));
            x22 = &slot("Purchase Initializaion Failure:  Reason:" /* string literal */);
            x23 = &slot(typeof(UnityEngine.Purchasing.InitializationFailureReason));
            L_2152D30:
            local_8 = MEM64(x23);
            local_10 = -1;
            local_18 = error;
            t1 = System.Enum.ToString((sp + 8));
            t2 = System.String.Concat(MEM64(x22), t1);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = t2;
                x23 = &slot(methodof(System.Nullable<int>..ctor()));
                goto L_2152D80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = t2;
            x23 = &slot(methodof(System.Nullable<int>..ctor()));
            L_2152D80:
            UnityEngine.Debug.LogError(x21);
            local_28 = 0;
            System.Nullable<int>.ctor((sp + 0x28), error);
            this.initializationFailureResult = 0;
            if (this.InitialisationFailed == 0) goto L_2152DC4;
            t3 = INDIRECT_CALL(MEM64(this.InitialisationFailed + 0x18))(MEM64(this.InitialisationFailed + 0x40), this, MEM64(this.InitialisationFailed + 0x28), x3, x4, x5, x6, x7);
            L_2152DC4:
            return;
        }

        // RVA: 0x2152DDC Offset: 0x2152DDC
        private bool IsValidProduct(string productId)
        {
            if (this.<Products>k__BackingField == 0) {
                x0 = this;
                x1 = productId;
                goto L_2152E58;
            }
            if (MEM32(this.<Products>k__BackingField + 0x18) < 1) goto L_2152E3C;
            x19 = productId;
            x20 = this.<Products>k__BackingField;
            x21 = 0;
            x8 = MEM32(this.<Products>k__BackingField + 0x18);
            L_2152E00:
            if (x21 >= x8) goto L_2152E54;
            if (MEM64((x20 + x21) + 0x20) == 0) goto L_2152E58;
            t1 = System.String.Equals(productId, MEM64(MEM64((x20 + x21) + 0x20) + 0x18), 4);
            if ((t1 & 1) != 0) goto L_2152E44;
            if ((x21 + 1) < MEM32(x20 + 0x18)) {
                x0 = t1;
                x21 = (x21 + 1);
                x8 = MEM32(x20 + 0x18);
                goto L_2152E00;
            }
            L_2152E3C:
            x0 = 0;
            goto L_2152E48;
            L_2152E44:
            x0 = 1;
            L_2152E48:
            return x0;
            L_2152E54:
            il2cpp_helper_0xB0EBC8(x0);
            L_2152E58:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2152E5C Offset: 0x2152E5C
        public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs args)
        {
            if ((*(0x3B0BF93) & 1) != 0) {
                x0 = this;
                x1 = args;
                x19 = this;
                x20 = args;
                goto L_2152EB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT("ProcessPurchase: PASS. Product: '{0}'" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("ProcessPurchase: FAIL. Unrecognized product: '{0}'" /* string literal */);
            *(0x3B0BF93) = 1;
            L_2152EB4:
            if (args == 0) goto L_2152FDC;
            if (MEM64(args + 0x10) == 0) goto L_2152FDC;
            if (MEM64(MEM64(args + 0x10) + 0x10) == 0) goto L_2152FDC;
            t1 = Pixelfactor.IP.billing.UnityIAP.UnityPurchaser.IsValidProduct(this, MEM64(MEM64(MEM64(args + 0x10) + 0x10) + 0x10));
            if (MEM32(typeof(Pixelfactor.IP.LogWrapper) + 0xE0) != 0) {
                x21 = t1;
                goto L_2152EF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.LogWrapper));
            x21 = t1;
            L_2152EF4:
            t2 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((x21 & 1) == 0) {
                x0 = t2;
                x22 = &slot(typeof(UnityEngine.Debug));
                goto L_2152F78;
            }
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2152F58;
            }
            if (MEM64(args + 0x10) == 0) {
                x0 = t2;
                goto L_2152FDC;
            }
            if (MEM64(MEM64(args + 0x10) + 0x10) == 0) {
                x0 = t2;
                goto L_2152FDC;
            }
            t3 = System.String.Format("ProcessPurchase: PASS. Product: '{0}'" /* string literal */, MEM64(MEM64(MEM64(args + 0x10) + 0x10) + 0x10));
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x21 = t3;
                goto L_2152F4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x21 = t3;
            L_2152F4C:
            UnityEngine.Debug.Log(x21);
            L_2152F58:
            if (MEM64(args + 0x10) == 0) goto L_2152FDC;
            if (MEM64(MEM64(args + 0x10) + 0x10) == 0) goto L_2152FDC;
            Pixelfactor.IP.billing.UnityIAP.UnityPurchaser.OnProcessedPurchase(this, MEM64(MEM64(MEM64(args + 0x10) + 0x10) + 0x10));
            goto L_2152FC8;
            L_2152F78:
            if ((x0 & 1) == 0) goto L_2152FC8;
            if (MEM64(args + 0x10) == 0) goto L_2152FDC;
            if (MEM64(MEM64(args + 0x10) + 0x10) == 0) goto L_2152FDC;
            t4 = System.String.Format("ProcessPurchase: FAIL. Unrecognized product: '{0}'" /* string literal */, MEM64(MEM64(MEM64(args + 0x10) + 0x10) + 0x10));
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = t4;
                goto L_2152FBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = t4;
            L_2152FBC:
            UnityEngine.Debug.Log(x19);
            L_2152FC8:
            return 0;
            L_2152FDC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21526C8 Offset: 0x21526C8
        private void OnProcessedPurchase(string productId)
        {
            Pixelfactor.IP.billing.Products.SetHasProduct(productId, 1);
            if (this.PurchaseMade == 0) goto L_215270C;
            goto MEM64(this.PurchaseMade + 0x18); // indirect jump / switch
            L_215270C:
            return;
        }

        // RVA: 0x2152FE0 Offset: 0x2152FE0
        private void NotifyPurchaseMade(string productId)
        {
            if (this.PurchaseMade == 0) goto L_2153004;
            goto MEM64(this.PurchaseMade + 0x18); // indirect jump / switch
            L_2153004:
            return;
        }

        // RVA: 0x2153008 Offset: 0x2153008
        public void OnPurchaseFailed(Product product, PurchaseFailureReason failureReason)
        {
            if ((*(0x3B0BF94) & 1) != 0) {
                x0 = this;
                x1 = product;
                x19 = failureReason;
                x2 = failureReason;
                x20 = product;
                goto L_2153060;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Purchasing.PurchaseFailureReason));
            IL2CPP_RUNTIME_CLASS_INIT("OnPurchaseFailed: FAIL. Product: '{0}', PurchaseFailureReason: {1}" /* string literal */);
            *(0x3B0BF94) = 1;
            L_2153060:
            if (failureReason != 7) {
                x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_2153074;
            }
            Pixelfactor.IP.billing.UnityIAP.UnityPurchaser.ShowUnableToProcessPurchase();
            x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_2153074:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_2153084;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_2153084:
            t1 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t1 & 1) == 0) goto L_2153104;
            if (product == 0) {
                x0 = t1;
                goto L_2153114;
            }
            if (MEM64(product + 0x10) == 0) {
                x0 = t1;
                goto L_2153114;
            }
            local_c = failureReason;
            il2cpp_helper_0xB0EA88(typeof(UnityEngine.Purchasing.PurchaseFailureReason));
            t2 = System.String.Format("OnPurchaseFailed: FAIL. Product: '{0}', PurchaseFailureReason: {1}" /* string literal */, MEM64(MEM64(product + 0x10) + 0x18), x0);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x19 = t2;
                goto L_21530F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x19 = t2;
            L_21530F8:
            UnityEngine.Debug.Log(x19);
            L_2153104:
            return;
            L_2153114:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2153118 Offset: 0x2153118
        private static void ShowUnableToProcessPurchase()
        {
            if ((*(0x3B0BF95) & 1) != 0) {
                x20 = &slot("Unable to process purchase" /* string literal */);
                x21 = &slot("\nIf you have already made this purchase, please relaunch the app from Google Play and/or clear the Google Play data cache." /* string literal */);
                goto L_215315C;
            }
            IL2CPP_RUNTIME_CLASS_INIT("\nIf you have already made this purchase, please relaunch the app from Google Play and/or clear the Google Play data cache." /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Unable to process purchase" /* string literal */);
            *(0x3B0BF95) = 1;
            x20 = &slot("Unable to process purchase" /* string literal */);
            x21 = &slot("\nIf you have already made this purchase, please relaunch the app from Google Play and/or clear the Google Play data cache." /* string literal */);
            L_215315C:
            t1 = System.String.Concat(MEM64(x20), MEM64(x21));
            if (*(0x3B067FC) != 0) {
                x19 = t1;
                goto L_2153190;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x19 = t1;
            L_2153190:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_21531D0;
            }
            Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), x19, 1, 0, 2, 0, 0x202); // tail call
            return;
            L_21531D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21531D4 Offset: 0x21531D4
        public void Dispose()
        {
            if ((*(0x3B0BF96) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2153208;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BF96) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_2153208:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_2153218;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_2153218:
            UnityEngine.Object.Destroy(this); // tail call
            return;
        }

        // RVA: 0x215322C Offset: 0x215322C
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }

        // RVA: 0x2153234 Offset: 0x2153234
        private void <RestorePurchases>b__29_0(bool result)
        {
            local_c = (result & 1);
            if ((*(0x3B0BF97) & 1) != 0) {
                x1 = result;
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_2153298;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT("RestorePurchases continuing: " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(". If no further messages, no purchases available to restore." /* string literal */);
            *(0x3B0BF97) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_2153298:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_21532A8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_21532A8:
            t1 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t1 & 1) == 0) goto L_2153314;
            t2 = System.Boolean.ToString((sp + 12));
            t3 = System.String.Concat("RestorePurchases continuing: " /* string literal */, t2, ". If no further messages, no purchases available to restore." /* string literal */);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = t3;
                goto L_2153308;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = t3;
            L_2153308:
            UnityEngine.Debug.Log(x20);
            L_2153314:
            if (this.PurchasesRestored == 0) goto L_2153334;
            t4 = INDIRECT_CALL(MEM64(this.PurchasesRestored + 0x18))(MEM64(this.PurchasesRestored + 0x40), this, (result & 1), MEM64(this.PurchasesRestored + 0x28), x4, x5, x6, x7);
            L_2153334:
            return;
        }
    }
}
