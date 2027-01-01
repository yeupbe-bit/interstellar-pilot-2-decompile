// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
// TypeDefIndex: 1461
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
{
    public class CreateGasCloudsSeederSettings : MonoBehaviour
    {
        // ---- Fields ----
        public List<Unit> UnitGasCloudPrefabs; // 0x18
        public float Probability; // 0x20
        public bool CreateInPlanetSectors; // 0x24
        public bool CreateInAsteroidSectors; // 0x25
        public float MinGateDistanceMultiplier; // 0x28
        public float MaxGateDistanceMultiplier; // 0x2C
        public float MinRadius; // 0x30
        public float MaxRadius; // 0x34

        // ---- Methods ----

        // RVA: 0x1FF0AB0 Offset: 0x1FF0AB0
        public void .ctor()
        {
            if ((*(0x3B0B3A8) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<Unit>));
                goto L_1FF0AF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Unit>));
            *(0x3B0B3A8) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<Unit>));
            L_1FF0AF0:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1FF0B58;
            System.Collections.Generic.List<object>.ctor(x0);
            this.UnitGasCloudPrefabs = x0;
            IL2CPP_WRITE_BARRIER((this + 0x18), x0);
            this.Probability = 0x3ecc;
            this.MaxGateDistanceMultiplier = *(0x2B43628);
            this.MaxRadius = 0x451c;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_1FF0B58:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
