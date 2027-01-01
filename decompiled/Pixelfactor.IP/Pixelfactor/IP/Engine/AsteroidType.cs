// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1163
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class AsteroidType : MonoBehaviour
    {
        // ---- Fields ----
        public AsteroidFieldPrefabSettings AsteroidFieldPrefabSettings; // 0x18
        public Sprite AsteroidTypeSprite; // 0x20
        public Sprite UniverseMapSectorTypeSprite; // 0x28
        public List<Asteroid> AsteroidUnitPrefabs; // 0x30
        public List<AsteroidCluster> AsteroidClusterPrefabs; // 0x38
        public float PreferredWeighting; // 0x40
        public List<Unit> GasCloudPrefabs; // 0x48

        // ---- Methods ----

        // RVA: 0x1F36EA4 Offset: 0x1F36EA4
        public void .ctor()
        {
            if ((*(0x3B0AC91) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<Asteroid>));
                goto L_1F36F18;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AsteroidCluster>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Asteroid>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<AsteroidCluster>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Asteroid>));
            *(0x3B0AC91) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<Asteroid>));
            L_1F36F18:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F36FDC;
            System.Collections.Generic.List<object>.ctor(x0);
            this.AsteroidUnitPrefabs = x0;
            IL2CPP_WRITE_BARRIER((this + 0x30), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<AsteroidCluster>));
            if (x0 == 0) goto L_1F36FDC;
            System.Collections.Generic.List<object>.ctor(x0);
            this.AsteroidClusterPrefabs = x0;
            IL2CPP_WRITE_BARRIER((this + 0x38), x0);
            MEM32((this + 0x38) + 0x8) = 0x3f800000;
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<Unit>));
            if (x0 == 0) goto L_1F36FDC;
            System.Collections.Generic.List<object>.ctor(x0);
            this.GasCloudPrefabs = x0;
            IL2CPP_WRITE_BARRIER((this + 0x48), x0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_1F36FDC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
