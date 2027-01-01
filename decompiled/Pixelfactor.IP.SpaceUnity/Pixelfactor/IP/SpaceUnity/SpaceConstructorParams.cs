// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SpaceUnity.dll
// Namespace: Pixelfactor.IP.SpaceUnity
// TypeDefIndex: 11663
// ============================================================================
namespace Pixelfactor.IP.SpaceUnity
{
    public class SpaceConstructorParams
    {
        // ---- Fields ----
        public NebulaBrightness NebulaBrightness; // 0x10
        public NebulaColour NebulaColors; // 0x14
        public NebulaStyle NebulaStyles; // 0x18
        public float NebulaComplexity; // 0x1C
        public int NebulaCount; // 0x20
        public int NebulaTextureCount; // 0x24
        public float StarsIntensity; // 0x28
        public StarsCount StarsCount; // 0x2C

        // ---- Methods ----

        // RVA: 0x1E61C94 Offset: 0x1E61C94
        public void .ctor()
        {
            this.NebulaStyles = 0x3f19;
            this.NebulaBrightness = *(0x2B41F00);
            this.NebulaCount = *(0x2B41F08);
            this.StarsIntensity = 0x3f800006;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
