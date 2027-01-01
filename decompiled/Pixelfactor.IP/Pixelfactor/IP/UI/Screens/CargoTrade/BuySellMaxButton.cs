// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.CargoTrade
// TypeDefIndex: 813
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.CargoTrade
{
    public class BuySellMaxButton : MonoBehaviour
    {
        // ---- Fields ----
        public TradeType PlayerTradeType; // 0x18
        public CargoClass CargoClass; // 0x20
        public Unit DockUnit; // 0x28
        public Unit PlayerUnit; // 0x30
        private Button button; // 0x38

        // ---- Methods ----

        // RVA: 0x1E9AB1C Offset: 0x1E9AB1C
        public void Awake()
        {
            if ((*(0x3B0A668) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(UnityEngine.Component.GetComponent<Button>()));
                goto L_1E9AB50;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Button>()));
            *(0x3B0A668) = 1;
            x21 = &slot(methodof(UnityEngine.Component.GetComponent<Button>()));
            L_1E9AB50:
            t1 = UnityEngine.Component.GetComponent<object>(this);
            this.button = t1;
            IL2CPP_WRITE_BARRIER((this + 0x38), t1); // tail call
            return;
        }

        // RVA: 0x1E9AB74 Offset: 0x1E9AB74
        public void Update()
        {
            t1 = Pixelfactor.IP.UI.Screens.CargoTrade.BuySellMaxButton.ShouldBeInteractable(this);
            if (this.button == 0) {
                x0 = t1;
                goto L_1E9AB98;
            }
            UnityEngine.UI.Selectable.set_interactable(this.button, (t1 & 1)); // tail call
            return;
            L_1E9AB98:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E9AC9C Offset: 0x1E9AC9C
        public void BuySellMax()
        {
            if ((*(0x3B0A669) & 1) != 0) {
                x19 = this;
                goto L_1E9ACC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A669) = 1;
            L_1E9ACC8:
            t1 = Pixelfactor.IP.UI.Screens.CargoTrade.BuySellMaxButton.ShouldBeInteractable(this);
            if ((t1 & 1) == 0) goto L_1E9AD54;
            if (this.PlayerTradeType == 1) {
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1E9AD04;
            }
            if (this.PlayerTradeType != 1) goto L_1E9AD54;
            Pixelfactor.IP.UI.CargoTradeHelper.BuyMax(this.PlayerUnit, this.DockUnit, this.CargoClass);
            x20 = &slot(typeof(UnityEngine.Object));
            goto L_1E9AD14;
            L_1E9AD04:
            Pixelfactor.IP.UI.CargoTradeHelper.SellMax(this.PlayerUnit, this.DockUnit, this.CargoClass);
            L_1E9AD14:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.PlayerUnit;
                goto L_1E9AD28;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.PlayerUnit;
            L_1E9AD28:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1E9AD54;
            if (this.PlayerUnit == 0) {
                x0 = this.PlayerUnit;
                goto L_1E9AD60;
            }
            Pixelfactor.IP.Engine.Unit.TryPlayCargoDoorAudio(this.PlayerUnit); // tail call
            return;
            L_1E9AD54:
            return;
            L_1E9AD60:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E9AB9C Offset: 0x1E9AB9C
        private bool ShouldBeInteractable()
        {
            if ((*(0x3B0A66A) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1E9ABD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A66A) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1E9ABD0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.CargoClass;
                goto L_1E9ABE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.CargoClass;
            L_1E9ABE4:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1E9AC70;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.DockUnit;
                goto L_1E9AC0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.DockUnit;
            L_1E9AC0C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1E9AC70;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.PlayerUnit;
                goto L_1E9AC34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.PlayerUnit;
            L_1E9AC34:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1E9AC70;
            if (this.PlayerTradeType == 1) goto L_1E9AC80;
            if (this.PlayerTradeType != 1) goto L_1E9AC70;
            t4 = Pixelfactor.IP.UI.CargoTradeHelper.GetMaxBuyable(this.PlayerUnit, this.DockUnit, this.CargoClass);
            x0 = t4;
            goto L_1E9AC90;
            L_1E9AC70:
            x0 = 0;
            L_1E9AC74:
            return x0;
            L_1E9AC80:
            t5 = Pixelfactor.IP.UI.CargoTradeHelper.GetMaxSellable(this.PlayerUnit, this.DockUnit, this.CargoClass);
            x0 = t5;
            L_1E9AC90:
            x0 = (x0 > 0 ? 1 : 0);
            goto L_1E9AC74;
        }

        // RVA: 0x1E9AD64 Offset: 0x1E9AD64
        public void .ctor()
        {
            this.PlayerTradeType = 1;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
