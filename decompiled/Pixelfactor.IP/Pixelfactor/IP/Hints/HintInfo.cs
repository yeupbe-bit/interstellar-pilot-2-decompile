// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Hints
// TypeDefIndex: 1041
// ============================================================================
namespace Pixelfactor.IP.Hints
{
    public class HintInfo : MonoBehaviour
    {
        // ---- Fields ----
        public int UniqueId; // 0x18
        public Nullable<DateTime> LastShown; // 0x20
        public int TimesShown; // 0x30

        // ---- Methods ----

        // RVA: 0x1F05AB8 Offset: 0x1F05AB8
        public void .ctor()
        {
            this.UniqueId = -1;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
