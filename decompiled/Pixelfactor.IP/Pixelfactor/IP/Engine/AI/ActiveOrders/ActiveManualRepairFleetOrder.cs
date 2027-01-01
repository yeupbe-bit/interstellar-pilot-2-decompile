// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.AI.ActiveOrders
// TypeDefIndex: 1890
// ============================================================================
namespace Pixelfactor.IP.Engine.AI.ActiveOrders
{
    public class ActiveManualRepairFleetOrder : ActiveRepairFleetOrder
    {
        // ---- Fields ----
        public ManualRepairFleetOrder ManualRepairGroupObjective; // 0x68

        // ---- Methods ----

        // RVA: 0x2097850 Offset: 0x2097850
        protected override void onInit()
        {
            if ((*(0x3B0B899) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_2097884;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B899) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_2097884:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = MEM64(this + 0x50);
                goto L_2097898;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = MEM64(this + 0x50);
            L_2097898:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) goto L_20978C8;
            if (this.ManualRepairGroupObjective == 0) {
                x0 = t1;
                goto L_20978D4;
            }
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveRepairFleetOrder.set_CurrentRepairLocation(this, MEM64(this.ManualRepairGroupObjective + 0x58)); // tail call
            return;
            L_20978C8:
            return;
            L_20978D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20979A4 Offset: 0x20979A4
        protected override void OnRepairLocationNullOrInvalid()
        {
            if ((*(0x3B0B89A) & 1) != 0) {
                x19 = this;
                x20 = &slot("Repair location not valid" /* string literal */);
                goto L_20979D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT("Repair location not valid" /* string literal */);
            *(0x3B0B89A) = 1;
            x20 = &slot("Repair location not valid" /* string literal */);
            L_20979D8:
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveRepairFleetOrder.OnRepairLocationNullOrInvalid(this);
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.OnInvalid(this, MEM64(x20)); // tail call
            return;
        }

        // RVA: 0x2097A24 Offset: 0x2097A24
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
