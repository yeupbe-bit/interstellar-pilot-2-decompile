// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Triggers
// TypeDefIndex: 1626
// ============================================================================
namespace Pixelfactor.IP.Engine.Triggers
{
    public class Trigger_Scenario_AllowDialog : TriggerBase
    {
        // ---- Methods ----

        // RVA: 0x20240CC Offset: 0x20240CC
        public override TriggerType get_Type()
        {
            return 0x12c;
        }

        // RVA: 0x20240D4 Offset: 0x20240D4
        protected override bool evaluate(EngineASX engine)
        {
            if (engine == 0) {
                x0 = this;
                x1 = engine;
                goto L_20240E4;
            }
            return Pixelfactor.IP.Engine.EngineASX.CanShowDialog(engine); // tail call
            L_20240E4:
            local_-10 = x30;
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20240EC Offset: 0x20240EC
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
