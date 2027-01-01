// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1232
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class UnitShipTraderProfile : MonoBehaviour
    {
        // ---- Fields ----
        public List<UnitShipTraderItem> ShipTradeItems; // 0x18

        // ---- Methods ----

        // RVA: 0x1F65ACC Offset: 0x1F65ACC
        public void .ctor()
        {
            if ((*(0x3B0AE85) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<UnitShipTraderItem>));
                goto L_1F65B0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitShipTraderItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<UnitShipTraderItem>));
            *(0x3B0AE85) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<UnitShipTraderItem>));
            L_1F65B0C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F65B50;
            System.Collections.Generic.List<object>.ctor(x0);
            this.ShipTradeItems = x0;
            IL2CPP_WRITE_BARRIER((this + 0x18), x0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_1F65B50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
