// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.HUDScannerDisplay
// TypeDefIndex: 892
// ============================================================================
namespace Pixelfactor.IP.UI.HUDScannerDisplay
{
    public class HUDScannerDisplayFilterToggles : MonoBehaviour
    {
        // ---- Fields ----
        public HUDScannerFilterToggle AsteroidsToggle; // 0x18
        public HUDScannerFilterToggle CargoToggle; // 0x20
        public HUDScannerFilterToggle ShipsToggle; // 0x28
        public HUDScannerFilterToggle StationsToggle; // 0x30
        public HUDScannerFilterToggle WormholesToggle; // 0x38
        public HUDScannerFilterToggle HostilesToggle; // 0x40

        // ---- Methods ----

        // RVA: 0x1EB4AE4 Offset: 0x1EB4AE4
        public bool IsShowingAll()
        {
            if (this.AsteroidsToggle == 0) {
                x0 = this;
                goto L_1EB4B8C;
            }
            if (MEM64(this.AsteroidsToggle + 0x20) == 0) goto L_1EB4B8C;
            if (MEM8(MEM64(this.AsteroidsToggle + 0x20) + 0x118) != 0) goto L_1EB4B60;
            if (this.CargoToggle == 0) goto L_1EB4B8C;
            if (MEM64(this.CargoToggle + 0x20) == 0) goto L_1EB4B8C;
            if (MEM8(MEM64(this.CargoToggle + 0x20) + 0x118) != 0) goto L_1EB4B60;
            if (this.ShipsToggle == 0) goto L_1EB4B8C;
            if (MEM64(this.ShipsToggle + 0x20) == 0) goto L_1EB4B8C;
            if (MEM8(MEM64(this.ShipsToggle + 0x20) + 0x118) != 0) goto L_1EB4B60;
            if (this.StationsToggle == 0) goto L_1EB4B8C;
            if (MEM64(this.StationsToggle + 0x20) == 0) goto L_1EB4B8C;
            if (MEM8(MEM64(this.StationsToggle + 0x20) + 0x118) != 0) goto L_1EB4B60;
            if (this.WormholesToggle == 0) goto L_1EB4B8C;
            if (MEM64(this.WormholesToggle + 0x20) == 0) goto L_1EB4B8C;
            if (MEM8(MEM64(this.WormholesToggle + 0x20) + 0x118) == 0) goto L_1EB4B6C;
            L_1EB4B60:
            x0 = 0;
            L_1EB4B64:
            return x0;
            L_1EB4B6C:
            if (MEM64(x0 + 0x40) == 0) goto L_1EB4B8C;
            if (MEM64(MEM64(x0 + 0x40) + 0x20) == 0) goto L_1EB4B8C;
            x0 = (MEM8(MEM64(MEM64(x0 + 0x40) + 0x20) + 0x118) == 0 ? 1 : 0);
            goto L_1EB4B64;
            L_1EB4B8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB4B90 Offset: 0x1EB4B90
        public void RefreshToggles(HUDScannerScanFilterResult filterResult)
        {
            if (this.AsteroidsToggle == 0) {
                x0 = this;
                x1 = filterResult;
                goto L_1EB4C6C;
            }
            if (MEM64(this.AsteroidsToggle + 0x28) == 0) {
                x0 = MEM64(this.AsteroidsToggle + 0x28);
                goto L_1EB4C6C;
            }
            UnityEngine.GameObject.SetActive(MEM64(this.AsteroidsToggle + 0x28), ((filterResult & 0xff00000000) != 0 ? 1 : 0));
            if (this.StationsToggle == 0) goto L_1EB4C6C;
            if (MEM64(this.StationsToggle + 0x28) == 0) {
                x0 = MEM64(this.StationsToggle + 0x28);
                goto L_1EB4C6C;
            }
            UnityEngine.GameObject.SetActive(MEM64(this.StationsToggle + 0x28), ((filterResult & 0xff) != 0 ? 1 : 0));
            if (this.CargoToggle == 0) goto L_1EB4C6C;
            if (MEM64(this.CargoToggle + 0x28) == 0) {
                x0 = MEM64(this.CargoToggle + 0x28);
                goto L_1EB4C6C;
            }
            UnityEngine.GameObject.SetActive(MEM64(this.CargoToggle + 0x28), ((filterResult & 0xff0000) != 0 ? 1 : 0));
            if (this.WormholesToggle == 0) goto L_1EB4C6C;
            if (MEM64(this.WormholesToggle + 0x28) == 0) {
                x0 = MEM64(this.WormholesToggle + 0x28);
                goto L_1EB4C6C;
            }
            UnityEngine.GameObject.SetActive(MEM64(this.WormholesToggle + 0x28), (((filterResult >> 40) & 0xFF) != 0 ? 1 : 0));
            if (this.HostilesToggle == 0) goto L_1EB4C6C;
            if (MEM64(this.HostilesToggle + 0x28) == 0) {
                x0 = MEM64(this.HostilesToggle + 0x28);
                goto L_1EB4C6C;
            }
            UnityEngine.GameObject.SetActive(MEM64(this.HostilesToggle + 0x28), ((filterResult & 0xff000000) != 0 ? 1 : 0));
            if (this.ShipsToggle == 0) goto L_1EB4C6C;
            if (MEM64(this.ShipsToggle + 0x28) == 0) {
                x0 = MEM64(this.ShipsToggle + 0x28);
                goto L_1EB4C6C;
            }
            UnityEngine.GameObject.SetActive(MEM64(this.ShipsToggle + 0x28), ((filterResult & 0xff00) != 0 ? 1 : 0)); // tail call
            return;
            L_1EB4C6C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB4C70 Offset: 0x1EB4C70
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
