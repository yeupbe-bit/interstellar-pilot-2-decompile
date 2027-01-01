// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP
// TypeDefIndex: 6
// ============================================================================
namespace Pixelfactor.IP
{
    public class AddUnitProjectileAmmo : MonoBehaviour
    {
        // ---- Fields ----
        public bool AutoApply; // 0x18
        public float CountMultiplier; // 0x1C
        public bool IgnoreBayCapacity; // 0x20
        private UnitComponentHolder unitComponents; // 0x28

        // ---- Methods ----

        // RVA: 0x1D68260 Offset: 0x1D68260
        private void Awake()
        {
            if ((*(0x3B09CB2) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(UnityEngine.Component.GetComponent<UnitComponentHolder>()));
                goto L_1D68294;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<UnitComponentHolder>()));
            *(0x3B09CB2) = 1;
            x21 = &slot(methodof(UnityEngine.Component.GetComponent<UnitComponentHolder>()));
            L_1D68294:
            t1 = UnityEngine.Component.GetComponent<object>(this);
            this.unitComponents = t1;
            IL2CPP_WRITE_BARRIER((this + 0x28), t1); // tail call
            return;
        }

        // RVA: 0x1D682B8 Offset: 0x1D682B8
        private void Update()
        {
            if ((*(0x3B09CB3) & 1) != 0) {
                x19 = this;
                goto L_1D682E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B09CB3) = 1;
            L_1D682E4:
            if (this.AutoApply == 0) goto L_1D68360;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.unitComponents;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1D68308;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.unitComponents;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1D68308:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1D68360;
            if (this.unitComponents == 0) {
                x0 = this.unitComponents;
                goto L_1D6836C;
            }
            if (MEM8(this.unitComponents + 0x118) == 0) goto L_1D68360;
            Pixelfactor.IP.Engine.UnitComponentHolder.AddDefaultProjectileAmmo(this.unitComponents, this.IgnoreBayCapacity, 0);
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1D6834C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1D6834C:
            UnityEngine.Object.Destroy(this); // tail call
            return;
            L_1D68360:
            return;
            L_1D6836C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D68370 Offset: 0x1D68370
        public void .ctor()
        {
            this.CountMultiplier = 0x3f800000;
            this.IgnoreBayCapacity = 1;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
