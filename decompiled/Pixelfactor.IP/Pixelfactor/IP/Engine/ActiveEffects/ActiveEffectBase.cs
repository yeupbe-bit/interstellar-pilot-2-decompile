// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.ActiveEffects
// TypeDefIndex: 2302
// ============================================================================
namespace Pixelfactor.IP.Engine.ActiveEffects
{
    public class ActiveEffectBase : MonoBehaviour
    {
        // ---- Fields ----
        public string Name; // 0x18

        // ---- Methods ----

        // RVA: 0x2150244 Offset: 0x2150244
        public virtual void ApplyToUnit(Unit unit, Faction sourceFaction)
        {
            return;
        }

        // RVA: 0x2150248 Offset: 0x2150248
        public virtual Nullable<LayerMask> get_TargetMask()
        {
            return 0;
        }

        // RVA: 0x2150250 Offset: 0x2150250
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
