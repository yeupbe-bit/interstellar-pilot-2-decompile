// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Core.Units
// TypeDefIndex: 2193
// ============================================================================
namespace Pixelfactor.IP.Engine.Core.Units
{
    public class UnitThrusterParticleSystem
    {
        // ---- Fields ----
        public float MinEmissionRate; // 0x10
        public ParticleSystem ParticleSystemPrefab; // 0x18
        public float DrawDistanceMultiplier; // 0x20

        // ---- Methods ----

        // RVA: 0x2133208 Offset: 0x2133208
        public void .ctor()
        {
            this.DrawDistanceMultiplier = 0x3f800000;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
