// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP
// TypeDefIndex: 50
// ============================================================================
namespace Pixelfactor.IP
{
    public class StarParameters
    {
        // ---- Fields ----
        public double alphaBias; // 0x10
        public double colorBias; // 0x18
        public float maxAlpha; // 0x20
        public Color maxColor; // 0x24
        public int maxSize; // 0x34
        public float minAlpha; // 0x38
        public Color minColor; // 0x3C
        public int minSize; // 0x4C
        public int minSpacing; // 0x50
        public double placementProbability; // 0x58
        public double sizeBias; // 0x60

        // ---- Methods ----

        // RVA: 0x1D6E968 Offset: 0x1D6E968
        public void .ctor()
        {
            this.alphaBias = *(0x2B417E0);
            this.colorBias = *(0x2B417F0);
            MEM64(this + 0x30) = 0x3f800004;
            this.minAlpha = *(0x2B41800);
            MEM32(this + 0x48) = 0x3f800000;
            this.minSize = *(0x2B3F160);
            this.placementProbability = 0x3fef;
            this.sizeBias = 0x4040000000000000;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
