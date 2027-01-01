// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Triggers
// TypeDefIndex: 1604
// ============================================================================
namespace Pixelfactor.IP.Engine.Triggers
{
    public class TriggerBase : MonoBehaviour
    {
        // ---- Fields ----
        public bool Invert; // 0x18
        protected TriggerGroup triggerGroup; // 0x20

        // ---- Methods ----

        // RVA: 0x2021B48 Offset: 0x2021B48
        public virtual TriggerType get_Type()
        {
            return -1;
        }

        // RVA: 0x2021B50 Offset: 0x2021B50
        public bool Evaluate(EngineASX engine)
        {
            t1 = INDIRECT_CALL(MEM64(MEM64(this) + 0x1A8))(this, engine, MEM64(MEM64(this) + 0x1B0), x3, x4, x5, x6, x7);
            return (((this.Invert != 0 ? 1 : 0) ^ t1) & 1);
        }

        // RVA: 0x2021B7C Offset: 0x2021B7C
        public virtual void WriteBinary(BinaryWriter writer, EngineASX engine)
        {
            return;
        }

        // RVA: 0x2021B80 Offset: 0x2021B80
        public virtual void ReadBinary(BinaryReader reader, EngineASX engine)
        {
            return;
        }

        // RVA: 0x2021B84 Offset: 0x2021B84
        protected virtual bool evaluate(EngineASX engine)
        {
            return 0;
        }

        // RVA: 0x2021B8C Offset: 0x2021B8C
        public void Init()
        {
            if ((*(0x3B0B4E0) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(UnityEngine.Component.GetComponent<TriggerGroup>()));
                goto L_2021BC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<TriggerGroup>()));
            *(0x3B0B4E0) = 1;
            x21 = &slot(methodof(UnityEngine.Component.GetComponent<TriggerGroup>()));
            L_2021BC0:
            t1 = UnityEngine.Component.GetComponent<object>(this);
            this.triggerGroup = t1;
            IL2CPP_WRITE_BARRIER((this + 0x20), t1);
            goto MEM64(MEM64(this) + 0x1B8); // indirect jump / switch
        }

        // RVA: 0x2021BF4 Offset: 0x2021BF4
        protected virtual void OnInit()
        {
            return;
        }

        // RVA: 0x2021BF8 Offset: 0x2021BF8
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
