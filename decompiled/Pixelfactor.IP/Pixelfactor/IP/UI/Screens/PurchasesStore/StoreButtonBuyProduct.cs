// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.PurchasesStore
// TypeDefIndex: 544
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.PurchasesStore
{
    public class StoreButtonBuyProduct : MonoBehaviour
    {
        // ---- Fields ----
        public IPProduct Product; // 0x18

        // ---- Methods ----

        // RVA: 0x21C56A8 Offset: 0x21C56A8
        private void OnClick()
        {
            if ((*(0x3B0C3F5) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_21C56E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.billing.IPurchaser));
            *(0x3B0C3F5) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_21C56E8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_21C56F8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_21C56F8:
            if (*(0x3B07B16) != 0) goto L_21C5718;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_21C5718:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21C572C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21C572C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21C57C4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) == 0) goto L_21C57C4;
            if (this.Product == 0) goto L_21C57C4;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x18) == 0) goto L_21C57C4;
            if (MEM16(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x18)) + 0x12A) == 0) {
                x1 = typeof(Pixelfactor.IP.billing.IPurchaser);
                x19 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x18);
                x20 = MEM64(this.Product + 0x18);
                goto L_21C578C;
            }
            x1 = typeof(Pixelfactor.IP.billing.IPurchaser);
            x10 = (MEM64(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x18)) + 0xB0) + 8);
            x19 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x18);
            x20 = MEM64(this.Product + 0x18);
            x8 = MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x18));
            x9 = MEM16(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x18)) + 0x12A);
            L_21C5774:
            if (MEM64(x10 - 0x8) == x1) goto L_21C579C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21C5774;
            }
            L_21C578C:
            il2cpp_helper_0xB00148(x19);
            goto L_21C57AC;
            L_21C579C:
            x0 = ((x8 + (MEM32(x10) + 1)) + 0x138);
            L_21C57AC:
            goto MEM64(x0); // indirect jump / switch
            L_21C57C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C57C8 Offset: 0x21C57C8
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
