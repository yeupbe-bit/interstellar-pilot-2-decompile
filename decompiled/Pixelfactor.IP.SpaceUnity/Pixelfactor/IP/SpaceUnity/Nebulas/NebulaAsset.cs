// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SpaceUnity.dll
// Namespace: Pixelfactor.IP.SpaceUnity.Nebulas
// TypeDefIndex: 11667
// ============================================================================
namespace Pixelfactor.IP.SpaceUnity.Nebulas
{
    public class NebulaAsset : MonoBehaviour
    {
        // ---- Fields ----
        public bool Enabled; // 0x18
        public string Group; // 0x20
        public int TypeId; // 0x28
        public int VariantId; // 0x2C
        public NebulaBrightness Brightness; // 0x30
        public NebulaStyle Style; // 0x34
        public NebulaColour Colour; // 0x38

        // ---- Methods ----

        // RVA: 0x1E61DAC Offset: 0x1E61DAC
        public void .ctor()
        {
            this.Enabled = 1;
            this.TypeId = *(0x2B41FF0);
            this.Colour = 1;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
