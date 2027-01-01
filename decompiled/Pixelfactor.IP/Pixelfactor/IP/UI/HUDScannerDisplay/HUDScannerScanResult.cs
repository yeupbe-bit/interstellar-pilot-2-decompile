// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.HUDScannerDisplay
// TypeDefIndex: 901
// ============================================================================
namespace Pixelfactor.IP.UI.HUDScannerDisplay
{
    public struct HUDScannerScanResult
    {
        // ---- Fields ----
        private HUDScannerScanFilterResult <FilterResult>k__BackingField; // 0x0
        private IEnumerable<HUDScannerItem> <Items>k__BackingField; // 0x8

        // ---- Methods ----

        // RVA: 0x1EB6A10 Offset: 0x1EB6A10
        public HUDScannerScanFilterResult get_FilterResult()
        {
            return this.<FilterResult>k__BackingField;
        }

        // RVA: 0x1EB6A20 Offset: 0x1EB6A20
        public void set_FilterResult(HUDScannerScanFilterResult value)
        {
            this.<FilterResult>k__BackingField = value;
            MEM16(this + 0x4) = (value >> 32);
            return;
        }

        // RVA: 0x1EB6A30 Offset: 0x1EB6A30
        public IEnumerable<HUDScannerItem> get_Items()
        {
            return this.<Items>k__BackingField;
        }

        // RVA: 0x1EB6A38 Offset: 0x1EB6A38
        public void set_Items(IEnumerable<HUDScannerItem> value)
        {
            this.<Items>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x8), value); // tail call
            return;
        }
    }
}
