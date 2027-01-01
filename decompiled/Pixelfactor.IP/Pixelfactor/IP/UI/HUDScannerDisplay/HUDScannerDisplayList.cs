// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.HUDScannerDisplay
// TypeDefIndex: 893
// ============================================================================
namespace Pixelfactor.IP.UI.HUDScannerDisplay
{
    public class HUDScannerDisplayList : ScrollList<HUDScannerItem>
    {
        // ---- Methods ----

        // RVA: 0x1EB4C78 Offset: 0x1EB4C78
        protected override void OnLostActiveItem()
        {
            return;
        }

        // RVA: 0x1EB4C7C Offset: 0x1EB4C7C
        public override void ResetScrollPosition()
        {
            if (MEM64(this + 0xB0) == 0) {
                x0 = this;
                goto L_1EB4CA0;
            }
            if (MEM64(MEM64(this + 0xB0) + 0x48) == 0) {
                x0 = MEM64(MEM64(this + 0xB0) + 0x48);
                goto L_1EB4CA0;
            }
            UnityEngine.UI.Scrollbar.set_value(MEM64(MEM64(this + 0xB0) + 0x48), 0); // tail call
            return;
            L_1EB4CA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB4CA4 Offset: 0x1EB4CA4
        public void .ctor()
        {
            if ((*(0x3B0A793) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<HUDScannerItem>));
                goto L_1EB4CE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<HUDScannerItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList<HUDScannerItem>));
            *(0x3B0A793) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<HUDScannerItem>));
            L_1EB4CE4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<HUDScannerItem>..ctor()));
                goto L_1EB4CFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<HUDScannerItem>..ctor()));
            L_1EB4CFC:
            Pixelfactor.IP.UI.ScrollList<object>.ctor(this); // tail call
            return;
        }
    }
}
