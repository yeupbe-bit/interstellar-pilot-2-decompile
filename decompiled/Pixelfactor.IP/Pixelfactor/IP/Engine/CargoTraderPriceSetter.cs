// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1391
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class CargoTraderPriceSetter : MonoBehaviour
    {
        // ---- Fields ----
        public bool SetAllEquipmentPrices; // 0x18
        public bool SetAllDeployablePrices; // 0x19
        public bool SetAllPrices; // 0x1A
        public CargoClass[] SetSpecificPrices; // 0x20

        // ---- Methods ----

        // RVA: 0x1FDAF64 Offset: 0x1FDAF64
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
