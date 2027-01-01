// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP
// TypeDefIndex: 11
// ============================================================================
namespace Pixelfactor.IP
{
    public class BitMaskAttribute : PropertyAttribute
    {
        // ---- Fields ----
        public Type propType; // 0x10

        // ---- Methods ----

        // RVA: 0x1D688A8 Offset: 0x1D688A8
        public void .ctor(Type aType)
        {
            UnityEngine.PropertyAttribute.ctor(this);
            this.propType = aType;
            IL2CPP_WRITE_BARRIER((this + 0x10), aType); // tail call
            return;
        }
    }
}
