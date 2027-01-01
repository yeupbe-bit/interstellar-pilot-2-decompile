// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens
// TypeDefIndex: 345
// ============================================================================
namespace Pixelfactor.IP.UI.Screens
{
    public class StoreScreen : ScreenBase
    {
        // ---- Fields ----
        public ScrollRect BannersScrollRect; // 0xA8
        private IPProduct requestedProduct; // 0xB0
        public Button RestorePurchasesButton; // 0xB8
        public GameObject LoadingWidget; // 0xC0
        public Button GooglePlayHelpButton; // 0xC8
        private bool hasShownInitializationFailureMessage; // 0xD0

        // ---- Methods ----

        // RVA: 0x216CE0C Offset: 0x216CE0C
        protected override void awake()
        {
            if ((*(0x3B0C08B) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_216CEB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.billing.IPurchaser));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.billing.PurchaseMadeHandler));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.billing.PurchaserInitialisationFailedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.billing.PurchaserInitialisedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.billing.PurchasesRestoredHandler));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.StoreScreen.Purchaser_InitialisationFailed()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.StoreScreen.Purchaser_Initialised()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.StoreScreen.Purchaser_PurchaseMade()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.StoreScreen.Purchaser_PurchasesRestored()));
            *(0x3B0C08B) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_216CEB4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_216CEC4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_216CEC4:
            if (*(0x3B07B16) != 0) {
                x23 = 0x3b07000;
                goto L_216CEE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x23 = 0x3b07000;
            L_216CEE4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_216CEF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_216CEF8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_216D31C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) == 0) goto L_216D31C;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x18) != 0) goto L_216CF70;
            if (MEM32(x0 + 0xE0) != 0) goto L_216CF20;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_216CF20:
            if (MEM8(x23 + 0xB16) != 0) goto L_216CF3C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x23 + 0xB16) = 1;
            L_216CF3C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_216CF50;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_216CF50:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_216D31C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188);
                goto L_216D31C;
            }
            Pixelfactor.IP.billing.PurchaserBridge.InitialisePurchaser(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188));
            x0 = MEM64(x22);
            L_216CF70:
            if (MEM32(x0 + 0xE0) != 0) goto L_216CF7C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_216CF7C:
            if (MEM8(x23 + 0xB16) != 0) goto L_216CF98;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x23 + 0xB16) = 1;
            L_216CF98:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_216CFAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_216CFAC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_216D31C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) == 0) goto L_216D31C;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.billing.PurchaseMadeHandler));
            if (x0 == 0) goto L_216D31C;
            Pixelfactor.IP.billing.PurchaseMadeHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.StoreScreen.Purchaser_PurchaseMade()));
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x18) == 0) goto L_216D31C;
            il2cpp_helper_0x2174ED8(x0); // tail call
            return;
            L_216D31C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x216D5B8 Offset: 0x216D5B8
        protected override void start()
        {
            if ((*(0x3B0C08C) & 1) != 0) {
                x19 = this;
                goto L_216D5FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.billing.IPurchaser));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_HasValue()));
            *(0x3B0C08C) = 1;
            L_216D5FC:
            if (this.hasShownInitializationFailureMessage == 0) goto L_216D610;
            L_216D604:
            return;
            L_216D610:
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_216D628;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_216D628:
            if (*(0x3B07B16) != 0) goto L_216D648;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_216D648:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_216D65C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_216D65C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_216D6F4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) == 0) goto L_216D6F4;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x18) == 0) goto L_216D6F4;
            if (MEM16(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x18)) + 0x12A) == 0) {
                x1 = typeof(Pixelfactor.IP.billing.IPurchaser);
                x20 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x18);
                goto L_216D6B0;
            }
            x1 = typeof(Pixelfactor.IP.billing.IPurchaser);
            x10 = (MEM64(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x18)) + 0xB0) + 8);
            x20 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x18);
            x8 = MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x18));
            x9 = MEM16(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x18)) + 0x12A);
            L_216D698:
            if (MEM64(x10 - 0x8) == x1) goto L_216D6C0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_216D698;
            }
            L_216D6B0:
            il2cpp_helper_0xB00148(x20);
            goto L_216D6D0;
            L_216D6C0:
            x0 = ((x8 + (MEM32(x10) + 0x10)) + 0x138);
            L_216D6D0:
            t1 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t1 & 0xff) == 0) goto L_216D604;
            Pixelfactor.IP.UI.Screens.StoreScreen.ShowPurchaserInitializationFailedMessage(this); // tail call
            return;
            L_216D6F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x216D920 Offset: 0x216D920
        private void Purchaser_PurchasesRestored(IPurchaser sender, bool result)
        {
            if ((*(0x3B0C08D) & 1) != 0) {
                x1 = sender;
                x19 = this;
                x2 = result;
                x20 = result;
                goto L_216D95C;
            }
            IL2CPP_RUNTIME_CLASS_INIT("An unknown error occured while attempting to restore purchases" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Purchases were restored successfully" /* string literal */);
            *(0x3B0C08D) = 1;
            L_216D95C:
            if ((result & 1) == 0) goto L_216D9C0;
            t1 = INDIRECT_CALL(MEM64(MEM64(this) + 0x208))(this, MEM64(MEM64(this) + 0x210), x2, x3, x4, x5, x6, x7);
            if (*(0x3B067FC) != 0) goto L_216D994;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_216D994:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_216DA28;
            }
            x8 = &slot("Purchases were restored successfully" /* string literal */);
            goto L_216DA08;
            L_216D9C0:
            if (*(0x3B067FC) != 0) goto L_216D9E0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_216D9E0:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_216DA28;
            }
            x8 = &slot("An unknown error occured while attempting to restore purchases" /* string literal */);
            L_216DA08:
            Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), MEM64(x8), 1, 0, 2, 0, 0x202); // tail call
            return;
            L_216DA28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x216D320 Offset: 0x216D320
        private void SetupLoadingWidget()
        {
            if ((*(0x3B0C08E) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_216D354;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C08E) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_216D354:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.LoadingWidget;
                goto L_216D368;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.LoadingWidget;
            L_216D368:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_216D3B0;
            if (this.LoadingWidget == 0) {
                x0 = this.LoadingWidget;
                goto L_216D3BC;
            }
            t2 = UnityEngine.GameObject.get_gameObject(this.LoadingWidget);
            t3 = Pixelfactor.IP.UI.Screens.StoreScreen.ShouldShowLoadingWidget();
            if (t2 == 0) {
                x0 = t3;
                goto L_216D3BC;
            }
            UnityEngine.GameObject.SetActive(t2, (t3 & 1)); // tail call
            return;
            L_216D3B0:
            return;
            L_216D3BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x216DA2C Offset: 0x216DA2C
        private static bool ShouldShowLoadingWidget()
        {
            if ((*(0x3B0C08F) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_216DA5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0C08F) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_216DA5C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_216DA6C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_216DA6C:
            if (*(0x3B07B16) != 0) goto L_216DA8C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_216DA8C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_216DAA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_216DAA0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_216DAC4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188);
                goto L_216DAC4;
            }
            return Pixelfactor.IP.billing.PurchaserBridge.AnyProductsUnpurchased(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188)); // tail call
            L_216DAC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x216D4BC Offset: 0x216D4BC
        private void SetupRestorePurchasesButton()
        {
            if ((*(0x3B0C090) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_216D508;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.StoreScreen.RestorePurchases()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0C090) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_216D508:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.RestorePurchasesButton;
                goto L_216D51C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.RestorePurchasesButton;
            L_216D51C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_216D5A8;
            if (this.RestorePurchasesButton == 0) {
                x0 = this.RestorePurchasesButton;
                goto L_216D5B4;
            }
            t2 = UnityEngine.Component.get_gameObject(this.RestorePurchasesButton);
            if (t2 == 0) {
                x0 = t2;
                goto L_216D5B4;
            }
            UnityEngine.GameObject.SetActive(t2, 0);
            if (this.RestorePurchasesButton == 0) goto L_216D5B4;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_216D5B4;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.StoreScreen.RestorePurchases()));
            if (MEM64(this.RestorePurchasesButton + 0xF8) == 0) goto L_216D5B4;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.RestorePurchasesButton + 0xF8), x0); // tail call
            return;
            L_216D5A8:
            return;
            L_216D5B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x216DAC8 Offset: 0x216DAC8
        private void RestorePurchases()
        {
            if ((*(0x3B0C091) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_216DB04;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.billing.IPurchaser));
            *(0x3B0C091) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_216DB04:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_216DB14;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_216DB14:
            if (*(0x3B07B16) != 0) goto L_216DB34;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_216DB34:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_216DB48;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_216DB48:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_216DBD0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) == 0) goto L_216DBD0;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x18) == 0) goto L_216DBD0;
            if (MEM16(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x18)) + 0x12A) == 0) {
                x1 = typeof(Pixelfactor.IP.billing.IPurchaser);
                x19 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x18);
                goto L_216DB9C;
            }
            x1 = typeof(Pixelfactor.IP.billing.IPurchaser);
            x10 = (MEM64(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x18)) + 0xB0) + 8);
            x19 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x18);
            x8 = MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x18));
            x9 = MEM16(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x18)) + 0x12A);
            L_216DB84:
            if (MEM64(x10 - 0x8) == x1) goto L_216DBAC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_216DB84;
            }
            L_216DB9C:
            il2cpp_helper_0xB00148(x19);
            goto L_216DBBC;
            L_216DBAC:
            x0 = ((x8 + (MEM32(x10) + 15)) + 0x138);
            L_216DBBC:
            goto MEM64(x0); // indirect jump / switch
            L_216DBD0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x216D3C0 Offset: 0x216D3C0
        private void SetupGooglePlayHelpButton()
        {
            if ((*(0x3B0C092) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_216D40C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.StoreScreen.GooglePlayHelpButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0C092) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_216D40C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.GooglePlayHelpButton;
                goto L_216D420;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.GooglePlayHelpButton;
            L_216D420:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_216D4AC;
            if (this.GooglePlayHelpButton == 0) {
                x0 = this.GooglePlayHelpButton;
                goto L_216D4B8;
            }
            t2 = UnityEngine.Component.get_gameObject(this.GooglePlayHelpButton);
            if (t2 == 0) {
                x0 = t2;
                goto L_216D4B8;
            }
            UnityEngine.GameObject.SetActive(t2, 1);
            if (this.GooglePlayHelpButton == 0) goto L_216D4B8;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_216D4B8;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.StoreScreen.GooglePlayHelpButtonClick()));
            if (MEM64(this.GooglePlayHelpButton + 0xF8) == 0) goto L_216D4B8;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.GooglePlayHelpButton + 0xF8), x0); // tail call
            return;
            L_216D4AC:
            return;
            L_216D4B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x216DBD4 Offset: 0x216DBD4
        private void GooglePlayHelpButtonClick()
        {
            if ((*(0x3B0C093) & 1) != 0) {
                x19 = &slot("Where did my purchase go?\n\nPlease relaunch the Game from the Google Play Store while connected to the internet to sync previous purchases.\nEmail support@pixelfactor.com for further assistance." /* string literal */);
                goto L_216DC04;
            }
            IL2CPP_RUNTIME_CLASS_INIT("Where did my purchase go?\n\nPlease relaunch the Game from the Google Play Store while connected to the internet to sync previous purchases.\nEmail support@pixelfactor.com for further assistance." /* string literal */);
            *(0x3B0C093) = 1;
            x19 = &slot("Where did my purchase go?\n\nPlease relaunch the Game from the Google Play Store while connected to the internet to sync previous purchases.\nEmail support@pixelfactor.com for further assistance." /* string literal */);
            L_216DC04:
            if (*(0x3B067FC) != 0) {
                x19 = MEM64(x19);
                goto L_216DC28;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x19 = MEM64(x19);
            L_216DC28:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_216DC68;
            }
            Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), x19, 1, 0, 5, 0, 0x202); // tail call
            return;
            L_216DC68:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x216DC6C Offset: 0x216DC6C
        private void Purchaser_Initialised(IPurchaser sender)
        {
            goto MEM64(MEM64(this) + 0x208); // indirect jump / switch
        }

        // RVA: 0x216DC7C Offset: 0x216DC7C
        private void Purchaser_InitialisationFailed(IPurchaser sender)
        {
            if (this.hasShownInitializationFailureMessage == 0) goto L_216DC88;
            return;
            L_216DC88:
            Pixelfactor.IP.UI.Screens.StoreScreen.ShowPurchaserInitializationFailedMessage(this); // tail call
            return;
        }

        // RVA: 0x216D6FC Offset: 0x216D6FC
        private void ShowPurchaserInitializationFailedMessage()
        {
            if ((*(0x3B0C094) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x21 = &slot("Failed to initialize the store - ensure that you are signed into the Google Play Store and contact support for further help." /* string literal */);
                goto L_216D788;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.billing.IPurchaser));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT("Failed to initialize the store. Please contact support" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("\nError code: " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Failed to initialize the store - ensure that you are signed into the Google Play Store and contact support for further help." /* string literal */);
            *(0x3B0C094) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            x21 = &slot("Failed to initialize the store - ensure that you are signed into the Google Play Store and contact support for further help." /* string literal */);
            L_216D788:
            local_18 = 0;
            local_c = 0;
            this.hasShownInitializationFailureMessage = 1;
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = MEM64(x21);
                goto L_216D7AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = MEM64(x21);
            L_216D7AC:
            if (*(0x3B07B16) != 0) goto L_216D7CC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_216D7CC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_216D7E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_216D7E0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_216D91C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) == 0) goto L_216D91C;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x18) == 0) goto L_216D91C;
            if (MEM16(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x18)) + 0x12A) == 0) {
                x1 = typeof(Pixelfactor.IP.billing.IPurchaser);
                x20 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x18);
                goto L_216D834;
            }
            x1 = typeof(Pixelfactor.IP.billing.IPurchaser);
            x10 = (MEM64(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x18)) + 0xB0) + 8);
            x20 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x18);
            x8 = MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x18));
            x9 = MEM16(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x18)) + 0x12A);
            L_216D81C:
            if (MEM64(x10 - 0x8) == x1) goto L_216D844;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_216D81C;
            }
            L_216D834:
            il2cpp_helper_0xB00148(x20);
            goto L_216D854;
            L_216D844:
            x0 = ((x8 + (MEM32(x10) + 0x10)) + 0x138);
            L_216D854:
            t1 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            local_18 = t1;
            if ((t1 & 0xff) == 0) goto L_216D8B0;
            t2 = System.Nullable<int>.get_Value((sp + 0x18));
            local_c = t2;
            t3 = System.Int32.ToString((sp + 12));
            t4 = System.String.Concat(x19, "\nError code: " /* string literal */, t3);
            x19 = t4;
            L_216D8B0:
            if (*(0x3B067FC) != 0) goto L_216D8D0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_216D8D0:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_216D91C;
            }
            Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), x19, 1, 0, 2, 0, 0x202);
            return;
            L_216D91C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x216DC8C Offset: 0x216DC8C
        private void Purchaser_PurchaseMade(IPurchaser sender, string productId)
        {
            goto MEM64(MEM64(this) + 0x208); // indirect jump / switch
        }

        // RVA: 0x216DC9C Offset: 0x216DC9C
        protected override void update()
        {
            if ((*(0x3B0C095) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_216DCD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C095) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_216DCD0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.LoadingWidget;
                goto L_216DCE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.LoadingWidget;
            L_216DCE4:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_216DD08;
            Pixelfactor.IP.UI.Screens.StoreScreen.RefreshLoadingWidget(this); // tail call
            return;
            L_216DD08:
            return;
        }

        // RVA: 0x216DD14 Offset: 0x216DD14
        private void RefreshLoadingWidget()
        {
            if ((*(0x3B0C096) & 1) != 0) {
                x19 = this;
                goto L_216DD58;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.billing.IPurchaser));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_HasValue()));
            *(0x3B0C096) = 1;
            L_216DD58:
            if (this.LoadingWidget == 0) {
                x0 = this.LoadingWidget;
                goto L_216DEE4;
            }
            t1 = UnityEngine.GameObject.get_gameObject(this.LoadingWidget);
            if (t1 == 0) {
                x0 = t1;
                goto L_216DEE4;
            }
            t2 = UnityEngine.GameObject.get_activeSelf(t1);
            if ((t2 & 1) == 0) goto L_216DE28;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_216DD90;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_216DD90:
            if (*(0x3B07B16) != 0) goto L_216DDB0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_216DDB0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_216DDC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_216DDC4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_216DEE4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) == 0) goto L_216DEE4;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x18) == 0) goto L_216DEE4;
            if (MEM16(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x18)) + 0x12A) == 0) {
                x1 = typeof(Pixelfactor.IP.billing.IPurchaser);
                x20 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x18);
                x21 = &slot(typeof(Pixelfactor.IP.billing.IPurchaser));
                goto L_216DE18;
            }
            x1 = typeof(Pixelfactor.IP.billing.IPurchaser);
            x10 = (MEM64(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x18)) + 0xB0) + 8);
            x20 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x18);
            x21 = &slot(typeof(Pixelfactor.IP.billing.IPurchaser));
            x8 = MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x18));
            x9 = MEM16(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x18)) + 0x12A);
            L_216DE00:
            if (MEM64(x10 - 0x8) == x1) goto L_216DE34;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_216DE00;
            }
            L_216DE18:
            il2cpp_helper_0xB00148(x20);
            goto L_216DE44;
            L_216DE28:
            return;
            L_216DE34:
            x0 = ((x8 + (MEM32(x10) + 4)) + 0x138);
            L_216DE44:
            t3 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                x19 = this.LoadingWidget;
                goto L_216DE64;
            }
            if (this.LoadingWidget != 0) {
                x19 = this.LoadingWidget;
                goto L_216DED0;
            }
            x0 = t3;
            x1 = 0;
            goto L_216DEE4;
            L_216DE64:
            if (x20 == 0) goto L_216DEE4;
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x21);
                goto L_216DE98;
            }
            x1 = MEM64(x21);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_216DE80:
            if (MEM64(x10 - 0x8) == x1) goto L_216DEA8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_216DE80;
            }
            L_216DE98:
            il2cpp_helper_0xB00148(x20);
            goto L_216DEB8;
            L_216DEA8:
            x0 = ((x8 + (MEM32(x10) + 0x10)) + 0x138);
            L_216DEB8:
            t4 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (x19 == 0) {
                x0 = t4;
                x1 = ((t4 & 0xff) == 0 ? 1 : 0);
                goto L_216DEE4;
            }
            L_216DED0:
            UnityEngine.GameObject.SetActive(x19, ((t4 & 0xff) == 0 ? 1 : 0)); // tail call
            return;
            L_216DEE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x216DEE8 Offset: 0x216DEE8
        protected override void onDestroy()
        {
            if ((*(0x3B0C097) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_216DF9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.billing.IPurchaser));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.billing.PurchaseMadeHandler));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.billing.PurchaserInitialisationFailedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.billing.PurchaserInitialisedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.billing.PurchasesRestoredHandler));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.StoreScreen.Purchaser_InitialisationFailed()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.StoreScreen.Purchaser_Initialised()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.StoreScreen.Purchaser_PurchaseMade()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.StoreScreen.Purchaser_PurchasesRestored()));
            *(0x3B0C097) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_216DF9C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_216DFAC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_216DFAC:
            if (*(0x3B07B16) != 0) {
                x23 = 0x3b07000;
                goto L_216DFCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x23 = 0x3b07000;
            L_216DFCC:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_216DFE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            x21 = &slot(typeof(UnityEngine.Object));
            L_216DFE8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_216E004;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
            L_216E004:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_216E160;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_216E028;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_216E028:
            if (MEM8(x23 + 0xB16) != 0) goto L_216E044;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x23 + 0xB16) = 1;
            L_216E044:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_216E058;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_216E058:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_216E438;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188);
                goto L_216E078;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188);
            L_216E078:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_216E160;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_216E09C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_216E09C:
            if (MEM8(x23 + 0xB16) != 0) goto L_216E0B8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x23 + 0xB16) = 1;
            L_216E0B8:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_216E0CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_216E0CC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_216E438;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) == 0) goto L_216E438;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.billing.PurchaseMadeHandler));
            if (x0 == 0) goto L_216E438;
            Pixelfactor.IP.billing.PurchaseMadeHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.StoreScreen.Purchaser_PurchaseMade()));
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x18) == 0) goto L_216E438;
            if (MEM16(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x18)) + 0x12A) == 0) {
                x1 = typeof(Pixelfactor.IP.billing.IPurchaser);
                x20 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x18);
                x21 = x0;
                x24 = &slot(typeof(Pixelfactor.IP.billing.IPurchaser));
                goto L_216E150;
            }
            x1 = typeof(Pixelfactor.IP.billing.IPurchaser);
            x10 = (MEM64(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x18)) + 0xB0) + 8);
            x20 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x18);
            x21 = x0;
            x24 = &slot(typeof(Pixelfactor.IP.billing.IPurchaser));
            x8 = MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x18));
            x9 = MEM16(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x18)) + 0x12A);
            L_216E138:
            if (MEM64(x10 - 0x8) == x1) goto L_216E174;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_216E138;
            }
            L_216E150:
            il2cpp_helper_0xB00148(x20);
            goto L_216E184;
            L_216E160:
            return;
            L_216E174:
            x0 = ((x8 + (MEM32(x10) + 8)) + 0x138);
            L_216E184:
            t3 = INDIRECT_CALL(MEM64(x0))(x20, x21, MEM64(x0 + 0x8), x3, x4, x5, x6, x7);
            if (MEM8(x23 + 0xB16) != 0) goto L_216E1B0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x23 + 0xB16) = 1;
            L_216E1B0:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_216E1C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_216E1C4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_216E438;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) == 0) goto L_216E438;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.billing.PurchaserInitialisedHandler));
            if (x0 == 0) goto L_216E438;
            Pixelfactor.IP.billing.PurchaserInitialisedHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.StoreScreen.Purchaser_Initialised()));
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x18) == 0) goto L_216E438;
            if (MEM16(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x18)) + 0x12A) == 0) {
                x1 = MEM64(x24);
                x20 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x18);
                x21 = x0;
                goto L_216E240;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x18)) + 0xB0) + 8);
            x20 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x18);
            x21 = x0;
            x8 = MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x18));
            x9 = MEM16(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x18)) + 0x12A);
            L_216E228:
            if (MEM64(x10 - 0x8) == x1) goto L_216E250;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_216E228;
            }
            L_216E240:
            il2cpp_helper_0xB00148(x20);
            goto L_216E260;
            L_216E250:
            x0 = ((x8 + (MEM32(x10) + 10)) + 0x138);
            L_216E260:
            t4 = INDIRECT_CALL(MEM64(x0))(x20, x21, MEM64(x0 + 0x8), x3, x4, x5, x6, x7);
            if (MEM8(x23 + 0xB16) != 0) goto L_216E28C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x23 + 0xB16) = 1;
            L_216E28C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_216E2A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_216E2A0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_216E438;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) == 0) goto L_216E438;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.billing.PurchasesRestoredHandler));
            if (x0 == 0) goto L_216E438;
            Pixelfactor.IP.billing.PurchasesRestoredHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.StoreScreen.Purchaser_PurchasesRestored()));
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x18) == 0) goto L_216E438;
            if (MEM16(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x18)) + 0x12A) == 0) {
                x1 = MEM64(x24);
                x20 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x18);
                x21 = x0;
                goto L_216E31C;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x18)) + 0xB0) + 8);
            x20 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x18);
            x21 = x0;
            x8 = MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x18));
            x9 = MEM16(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x18)) + 0x12A);
            L_216E304:
            if (MEM64(x10 - 0x8) == x1) goto L_216E32C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_216E304;
            }
            L_216E31C:
            il2cpp_helper_0xB00148(x20);
            goto L_216E33C;
            L_216E32C:
            x0 = ((x8 + (MEM32(x10) + 12)) + 0x138);
            L_216E33C:
            t5 = INDIRECT_CALL(MEM64(x0))(x20, x21, MEM64(x0 + 0x8), x3, x4, x5, x6, x7);
            if (MEM8(x23 + 0xB16) != 0) goto L_216E368;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x23 + 0xB16) = 1;
            L_216E368:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_216E37C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_216E37C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_216E438;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) == 0) goto L_216E438;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.billing.PurchaserInitialisationFailedHandler));
            if (x0 == 0) goto L_216E438;
            Pixelfactor.IP.billing.PurchaserInitialisationFailedHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.StoreScreen.Purchaser_InitialisationFailed()));
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x18) == 0) goto L_216E438;
            if (MEM16(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x18)) + 0x12A) == 0) {
                x1 = MEM64(x24);
                x20 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x18);
                x21 = x0;
                goto L_216E3F8;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x18)) + 0xB0) + 8);
            x20 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x18);
            x21 = x0;
            x8 = MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x18));
            x9 = MEM16(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x18)) + 0x12A);
            L_216E3E0:
            if (MEM64(x10 - 0x8) == x1) goto L_216E408;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_216E3E0;
            }
            L_216E3F8:
            il2cpp_helper_0xB00148(x20);
            goto L_216E418;
            L_216E408:
            x0 = ((x8 + (MEM32(x10) + 6)) + 0x138);
            L_216E418:
            goto MEM64(x0); // indirect jump / switch
            L_216E438:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x216E440 Offset: 0x216E440
        protected override void refresh()
        {
            if ((*(0x3B0C098) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(UnityEngine.Component.GetComponentsInChildren<PurchaseBanner>()));
                goto L_216E484;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentsInChildren<PurchaseBanner>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C098) = 1;
            x21 = &slot(methodof(UnityEngine.Component.GetComponentsInChildren<PurchaseBanner>()));
            L_216E484:
            t1 = UnityEngine.Component.GetComponentsInChildren<object>(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_216E544;
            }
            if (MEM32(t1 + 0x18) < 1) {
                x20 = t1;
                goto L_216E4D4;
            }
            x0 = t1;
            x20 = t1;
            x21 = 0;
            x8 = MEM32(t1 + 0x18);
            L_216E4A8:
            if (x21 >= x8) goto L_216E540;
            if (MEM64((x20 + x21) + 0x20) == 0) {
                x0 = MEM64((x20 + x21) + 0x20);
                goto L_216E544;
            }
            Pixelfactor.IP.UI.Screens.PurchasesStore.PurchaseBanner.Refresh(MEM64((x20 + x21) + 0x20));
            if ((x21 + 1) < MEM32(x20 + 0x18)) {
                x21 = (x21 + 1);
                x8 = MEM32(x20 + 0x18);
                goto L_216E4A8;
            }
            L_216E4D4:
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = (this + 0xB0);
                x22 = this.requestedProduct;
                goto L_216E4F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = (this + 0xB0);
            x22 = this.requestedProduct;
            L_216E4F4:
            t2 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t2 & 1) == 0) goto L_216E530;
            Pixelfactor.IP.UI.Screens.StoreScreen.TryScrollToRequestedProduct(this, x20);
            this.requestedProduct = 0;
            IL2CPP_WRITE_BARRIER(x21, 0); // tail call
            return;
            L_216E530:
            return;
            L_216E540:
            il2cpp_helper_0xB0EBC8(x0);
            L_216E544:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x216E548 Offset: 0x216E548
        private void TryScrollToRequestedProduct(PurchaseBanner[] banners)
        {
            if ((*(0x3B0C099) & 1) != 0) {
                x1 = banners;
                x19 = this;
                x20 = banners;
                x22 = &slot(typeof(System.Func<PurchaseBanner, bool>));
                goto L_216E5B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.IndexOf<PurchaseBanner>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.FirstOrDefault<PurchaseBanner>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<PurchaseBanner, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.StoreScreen.<TryScrollToRequestedProduct>b__23_0()));
            *(0x3B0C099) = 1;
            x22 = &slot(typeof(System.Func<PurchaseBanner, bool>));
            L_216E5B4:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_216E680;
            System.Func<object, bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.StoreScreen.<TryScrollToRequestedProduct>b__23_0()));
            t1 = System.Linq.Enumerable.FirstOrDefault<object>(banners, x0);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = t1;
                goto L_216E614;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = t1;
            L_216E614:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_216E670;
            t3 = Pixelfactor.Unity.Utils.CollectionExtensions.IndexOf<object>(banners, x21);
            if (banners == 0) {
                x0 = t3;
                goto L_216E680;
            }
            Pixelfactor.IP.UI.Extensions.ScrollRectExtensions.ScrollToPosition(this.BannersScrollRect, 0); // tail call
            return;
            L_216E670:
            return;
            L_216E680:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x216E684 Offset: 0x216E684
        public IPProduct get_RequestedProduct()
        {
            return this.requestedProduct;
        }

        // RVA: 0x216E68C Offset: 0x216E68C
        public void set_RequestedProduct(IPProduct value)
        {
            this.requestedProduct = value;
            IL2CPP_WRITE_BARRIER((this + 0xB0), value); // tail call
            return;
        }

        // RVA: 0x216E694 Offset: 0x216E694
        public void .ctor()
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.ctor(this); // tail call
            return;
        }

        // RVA: 0x216E698 Offset: 0x216E698
        private bool <TryScrollToRequestedProduct>b__23_0(PurchaseBanner e)
        {
            if ((*(0x3B0C09A) & 1) != 0) {
                x0 = this;
                x1 = e;
                x19 = e;
                x20 = this;
                goto L_216E6C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C09A) = 1;
            L_216E6C8:
            if (e == 0) goto L_216E704;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = MEM64(e + 0x18);
                x20 = this.requestedProduct;
                goto L_216E6EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = MEM64(e + 0x18);
            x20 = this.requestedProduct;
            L_216E6EC:
            return UnityEngine.Object.op_Equality(x19, x20); // tail call
            L_216E704:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
