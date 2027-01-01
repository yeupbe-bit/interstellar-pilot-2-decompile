// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.CargoTransfer
// TypeDefIndex: 810
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.CargoTransfer
{
    public class CargoTransferData
    {
        // ---- Fields ----
        private int <TransferUnits>k__BackingField; // 0x10
        private CargoBayItem <Item>k__BackingField; // 0x18

        // ---- Methods ----

        // RVA: 0x1E99664 Offset: 0x1E99664
        public int get_TransferUnits()
        {
            return this.<TransferUnits>k__BackingField;
        }

        // RVA: 0x1E9966C Offset: 0x1E9966C
        public void set_TransferUnits(int value)
        {
            this.<TransferUnits>k__BackingField = value;
            return;
        }

        // RVA: 0x1E99674 Offset: 0x1E99674
        public CargoBayItem get_Item()
        {
            return this.<Item>k__BackingField;
        }

        // RVA: 0x1E9967C Offset: 0x1E9967C
        public void set_Item(CargoBayItem value)
        {
            this.<Item>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
            return;
        }

        // RVA: 0x1E99684 Offset: 0x1E99684
        public float GetTransferVolume()
        {
            if (this.<Item>k__BackingField == 0) {
                x0 = this;
                goto L_1E996B0;
            }
            if (MEM64(this.<Item>k__BackingField + 0x10) == 0) goto L_1E996B0;
            return this;
            L_1E996B0:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x1E996B4 Offset: 0x1E996B4
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
