// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Assets.Scripts.UI
// TypeDefIndex: 1047
// ============================================================================
namespace Pixelfactor.IP.Assets.Scripts.UI
{
    public class FixedSizeOnStandalone : MonoBehaviour
    {
        // ---- Fields ----
        private RectTransform rectTransform; // 0x18
        public Vector2 Size; // 0x20
        public bool Enabled; // 0x28

        // ---- Methods ----

        // RVA: 0x1F0625C Offset: 0x1F0625C
        private void Awake()
        {
            return;
        }

        // RVA: 0x1F06260 Offset: 0x1F06260
        public void .ctor()
        {
            this.Size = *(0x2B424A8);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
