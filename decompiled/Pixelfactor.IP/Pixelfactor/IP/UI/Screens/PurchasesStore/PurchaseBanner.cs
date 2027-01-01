// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.PurchasesStore
// TypeDefIndex: 543
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.PurchasesStore
{
    public class PurchaseBanner : MonoBehaviour
    {
        // ---- Fields ----
        public IPProduct Product; // 0x18
        public Button BuyButton; // 0x20
        public GameObject PurchasedIndicator; // 0x28
        public Text PurchasePriceText; // 0x30
        private bool hasSetPrice; // 0x38
        private Nullable<bool> isPurchased; // 0x39

        // ---- Methods ----

        // RVA: 0x21C500C Offset: 0x21C500C
        private void Awake()
        {
            if ((*(0x3B0C3EF) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21C5044;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.PurchasesStore.PurchaseBanner.BuyProduct()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0C3EF) = 1;
            L_21C5044:
            if (this.BuyButton == 0) goto L_21C509C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21C509C;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.PurchasesStore.PurchaseBanner.BuyProduct()));
            if (MEM64(this.BuyButton + 0xF8) == 0) goto L_21C509C;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.BuyButton + 0xF8), x0); // tail call
            return;
            L_21C509C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C50A0 Offset: 0x21C50A0
        private void BuyProduct()
        {
            if ((*(0x3B0C3F0) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Debug));
                goto L_21C50EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.billing.IPurchaser));
            *(0x3B0C3F0) = 1;
            x21 = &slot(typeof(UnityEngine.Debug));
            L_21C50EC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_21C50FC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_21C50FC:
            t1 = UnityEngine.Debug.get_isDebugBuild();
            if ((t1 & 1) == 0) goto L_21C5138;
            if (this.Product == 0) {
                x0 = t1;
                goto L_21C521C;
            }
            Pixelfactor.IP.billing.Products.SetHasProduct(MEM64(this.Product + 0x18), 1);
            Pixelfactor.IP.UI.Screens.PurchasesStore.PurchaseBanner.RefreshIsPurchased(this);
            Pixelfactor.IP.UI.Screens.PurchasesStore.PurchaseBanner.RefreshInfo(this); // tail call
            return;
            L_21C5138:
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_21C5150;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_21C5150:
            if (*(0x3B07B16) != 0) goto L_21C5170;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_21C5170:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21C5184;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21C5184:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21C521C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) == 0) goto L_21C521C;
            if (this.Product == 0) goto L_21C521C;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x18) == 0) goto L_21C521C;
            if (MEM16(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x18)) + 0x12A) == 0) {
                x1 = typeof(Pixelfactor.IP.billing.IPurchaser);
                x19 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x18);
                x20 = MEM64(this.Product + 0x18);
                goto L_21C51E4;
            }
            x1 = typeof(Pixelfactor.IP.billing.IPurchaser);
            x10 = (MEM64(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x18)) + 0xB0) + 8);
            x19 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x18);
            x20 = MEM64(this.Product + 0x18);
            x8 = MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x18));
            x9 = MEM16(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x18)) + 0x12A);
            L_21C51CC:
            if (MEM64(x10 - 0x8) == x1) goto L_21C51F4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21C51CC;
            }
            L_21C51E4:
            il2cpp_helper_0xB00148(x19);
            goto L_21C5204;
            L_21C51F4:
            x0 = ((x8 + (MEM32(x10) + 1)) + 0x138);
            L_21C5204:
            goto MEM64(x0); // indirect jump / switch
            L_21C521C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C5238 Offset: 0x21C5238
        private void Update()
        {
            if ((*(0x3B0C3F1) & 1) != 0) {
                x19 = this;
                goto L_21C5264;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<bool>.get_HasValue()));
            *(0x3B0C3F1) = 1;
            L_21C5264:
            if (this.isPurchased != 0) goto L_21C5274;
            Pixelfactor.IP.UI.Screens.PurchasesStore.PurchaseBanner.RefreshIsPurchased(this);
            L_21C5274:
            Pixelfactor.IP.UI.Screens.PurchasesStore.PurchaseBanner.RefreshInfo(this); // tail call
            return;
        }

        // RVA: 0x21C5220 Offset: 0x21C5220
        public void Refresh()
        {
            Pixelfactor.IP.UI.Screens.PurchasesStore.PurchaseBanner.RefreshIsPurchased(this);
            Pixelfactor.IP.UI.Screens.PurchasesStore.PurchaseBanner.RefreshInfo(this); // tail call
            return;
        }

        // RVA: 0x21C52F4 Offset: 0x21C52F4
        private void RefreshInfo()
        {
            if ((*(0x3B0C3F2) & 1) != 0) {
                x19 = this;
                x20 = 0x3b0c000;
                x23 = &slot(methodof(System.Nullable<bool>.get_Value()));
                goto L_21C5348;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.billing.IPurchaser));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<bool>.get_Value()));
            *(0x3B0C3F2) = 1;
            x20 = 0x3b0c000;
            x23 = &slot(methodof(System.Nullable<bool>.get_Value()));
            L_21C5348:
            t1 = System.Nullable<bool>.get_Value((this + 0x39));
            if ((t1 & 1) != 0) {
                x20 = (this + 0x39);
                goto L_21C54B4;
            }
            if (this.hasSetPrice != 0) {
                x20 = (this + 0x39);
                x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_21C5374;
            }
            Pixelfactor.IP.UI.Screens.PurchasesStore.PurchaseBanner.TrySetPriceText(this);
            x20 = (this + 0x39);
            x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_21C5374:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.BuyButton;
                goto L_21C5388;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.BuyButton;
            L_21C5388:
            if (*(0x3B07B16) != 0) {
                x24 = 0x3b07000;
                goto L_21C53A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x24 = 0x3b07000;
            L_21C53A8:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_21C53BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_21C53BC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21C5520;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) == 0) goto L_21C5520;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x18) == 0) goto L_21C5478;
            if (MEM32(x0 + 0xE0) != 0) goto L_21C53E4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_21C53E4:
            if (MEM8(x24 + 0xB16) != 0) goto L_21C5400;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x24 + 0xB16) = 1;
            L_21C5400:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_21C5414;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_21C5414:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21C5520;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) == 0) goto L_21C5520;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x18) == 0) goto L_21C5520;
            if (MEM16(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x18)) + 0x12A) == 0) {
                x1 = typeof(Pixelfactor.IP.billing.IPurchaser);
                x22 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x18);
                goto L_21C5468;
            }
            x1 = typeof(Pixelfactor.IP.billing.IPurchaser);
            x10 = (MEM64(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x18)) + 0xB0) + 8);
            x22 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x18);
            x8 = MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x18));
            x9 = MEM16(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x18)) + 0x12A);
            L_21C5450:
            if (MEM64(x10 - 0x8) == x1) goto L_21C5484;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21C5450;
            }
            L_21C5468:
            il2cpp_helper_0xB00148(x22);
            goto L_21C5494;
            L_21C5478:
            if (x21 != 0) {
                x0 = 0;
                goto L_21C54A4;
            }
            x0 = 0;
            goto L_21C5520;
            L_21C5484:
            x0 = ((x8 + (MEM32(x10) + 4)) + 0x138);
            L_21C5494:
            t2 = INDIRECT_CALL(MEM64(x0))(x22, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (x21 == 0) {
                x0 = t2;
                goto L_21C5520;
            }
            x0 = t2;
            L_21C54A4:
            UnityEngine.UI.Selectable.set_interactable(x21, (x0 & 1));
            L_21C54B4:
            if (this.BuyButton == 0) {
                x0 = this.BuyButton;
                goto L_21C5520;
            }
            t3 = UnityEngine.Component.get_gameObject(this.BuyButton);
            t4 = System.Nullable<bool>.get_Value(x20);
            if (t3 == 0) {
                x0 = t4;
                goto L_21C5520;
            }
            UnityEngine.GameObject.SetActive(t3, ((-t4) & 1));
            t5 = System.Nullable<bool>.get_Value(x20);
            if (this.PurchasedIndicator == 0) {
                x0 = t5;
                goto L_21C5520;
            }
            UnityEngine.GameObject.SetActive(this.PurchasedIndicator, (t5 & 1)); // tail call
            return;
            L_21C5520:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C5284 Offset: 0x21C5284
        private void RefreshIsPurchased()
        {
            if ((*(0x3B0C3F3) & 1) != 0) {
                x19 = this;
                x20 = &slot(methodof(System.Nullable<bool>..ctor()));
                goto L_21C52BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<bool>..ctor()));
            *(0x3B0C3F3) = 1;
            x20 = &slot(methodof(System.Nullable<bool>..ctor()));
            L_21C52BC:
            t1 = Pixelfactor.IP.billing.Products.HasProduct(this.Product);
            local_c = 0;
            System.Nullable<bool>.ctor((sp + 12), (t1 & 1));
            this.isPurchased = 0;
            return;
        }

        // RVA: 0x21C5524 Offset: 0x21C5524
        private void TrySetPriceText()
        {
            if ((*(0x3B0C3F4) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x21 = &slot(typeof(string));
                goto L_21C557C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.billing.IPurchaser));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string));
            *(0x3B0C3F4) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            x21 = &slot(typeof(string));
            L_21C557C:
            local_8 = 0;
            local_8 = MEM64(MEM64(MEM64(x21) + 0xB8));
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_21C55A0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_21C55A0:
            if (*(0x3B07B16) != 0) goto L_21C55C0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_21C55C0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21C55D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21C55D4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21C569C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) == 0) goto L_21C569C;
            if (this.Product == 0) goto L_21C569C;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x18) == 0) goto L_21C569C;
            if (MEM16(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x18)) + 0x12A) == 0) {
                x1 = typeof(Pixelfactor.IP.billing.IPurchaser);
                x20 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x18);
                x21 = MEM64(this.Product + 0x18);
                goto L_21C5634;
            }
            x1 = typeof(Pixelfactor.IP.billing.IPurchaser);
            x10 = (MEM64(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x18)) + 0xB0) + 8);
            x20 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x18);
            x21 = MEM64(this.Product + 0x18);
            x8 = MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x18));
            x9 = MEM16(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x18)) + 0x12A);
            L_21C561C:
            if (MEM64(x10 - 0x8) == x1) goto L_21C5644;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21C561C;
            }
            L_21C5634:
            il2cpp_helper_0xB00148(x20);
            goto L_21C5650;
            L_21C5644:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21C5650:
            t1 = INDIRECT_CALL(MEM64(x0))(x20, x21, (sp + 8), MEM64(x0 + 0x8), x4, x5, x6, x7);
            if ((t1 & 1) == 0) goto L_21C568C;
            this.hasSetPrice = 1;
            if (this.PurchasePriceText == 0) {
                x0 = this.PurchasePriceText;
                goto L_21C569C;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this.PurchasePriceText) + 0x5E8))(this.PurchasePriceText, MEM64(MEM64(MEM64(x21) + 0xB8)), MEM64(MEM64(this.PurchasePriceText) + 0x5F0), x3, x4, x5, x6, x7);
            L_21C568C:
            return;
            L_21C569C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C56A0 Offset: 0x21C56A0
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
