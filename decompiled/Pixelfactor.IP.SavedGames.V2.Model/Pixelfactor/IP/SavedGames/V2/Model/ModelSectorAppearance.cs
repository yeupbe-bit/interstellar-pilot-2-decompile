// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model
// TypeDefIndex: 9912
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model
{
    public class ModelSectorAppearance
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

        // RVA: 0x1E5C088 Offset: 0x1E5C088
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
