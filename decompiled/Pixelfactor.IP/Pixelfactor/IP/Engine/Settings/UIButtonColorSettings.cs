// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Settings
// TypeDefIndex: 1675
// ============================================================================
namespace Pixelfactor.IP.Engine.Settings
{
    public class UIButtonColorSettings : MonoBehaviour
    {
        // ---- Fields ----
        public ColorBlock ButtonColors; // 0x18
        public Color ToggleGraphicColor; // 0x70
        public Color NoItemsTextColor; // 0x80
        public Color DefaultTextColor; // 0x90

        // ---- Methods ----

        // RVA: 0x2026368 Offset: 0x2026368
        public void .ctor()
        {
            this.DefaultTextColor = ?;
            this.ToggleGraphicColor = *(0x2B43CC0);
            MEM64(this + 0x78) = *(0x2B42000);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
