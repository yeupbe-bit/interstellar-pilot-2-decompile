// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Triggers
// TypeDefIndex: 1607
// ============================================================================
namespace Pixelfactor.IP.Engine.Triggers
{
    public class Trigger_Dialog_MessageConfirmed : TriggerBase
    {
        // ---- Fields ----
        public DialogMessage Message; // 0x28
        private int numTimesConfirmed; // 0x30

        // ---- Methods ----

        // RVA: 0x2022674 Offset: 0x2022674
        public override TriggerType get_Type()
        {
            return 0xc350;
        }

        // RVA: 0x202267C Offset: 0x202267C
        protected override bool evaluate(EngineASX engine)
        {
            if (this.Message == 0) {
                x0 = this;
                x1 = engine;
                goto L_20226B0;
            }
            if (MEM32(this.Message + 0x28) <= this.numTimesConfirmed) goto L_20226A4;
            this.numTimesConfirmed = MEM32(this.Message + 0x28);
            x0 = 1;
            goto L_20226A8;
            L_20226A4:
            x0 = 0;
            L_20226A8:
            return x0;
            L_20226B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20226B4 Offset: 0x20226B4
        private void OnEnable()
        {
            if (this.Message == 0) {
                x0 = this;
                goto L_20226D0;
            }
            this.numTimesConfirmed = MEM32(this.Message + 0x28);
            return;
            L_20226D0:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x20226D4 Offset: 0x20226D4
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
