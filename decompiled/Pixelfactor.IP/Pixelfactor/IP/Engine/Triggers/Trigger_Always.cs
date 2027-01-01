// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Triggers
// TypeDefIndex: 1606
// ============================================================================
namespace Pixelfactor.IP.Engine.Triggers
{
    public class Trigger_Always : TriggerBase
    {
        // ---- Methods ----

        // RVA: 0x202265C Offset: 0x202265C
        public override TriggerType get_Type()
        {
            return 0;
        }

        // RVA: 0x2022664 Offset: 0x2022664
        protected override bool evaluate(EngineASX engine)
        {
            return 1;
        }

        // RVA: 0x202266C Offset: 0x202266C
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
