// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 297
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class UIActiveSceneLoader : MonoBehaviour
    {
        // ---- Fields ----
        private ActiveSectorData loadedSceneData; // 0x18
        public bool LoadOnAwake; // 0x20
        public bool RandomCameraRot; // 0x21
        public string[] SceneResourceNames; // 0x28

        // ---- Methods ----

        // RVA: 0x20B7CE4 Offset: 0x20B7CE4
        public ActiveSectorData get_LoadedSceneData()
        {
            return this.loadedSceneData;
        }

        // RVA: 0x20B7CEC Offset: 0x20B7CEC
        public void Awake()
        {
            if ((*(0x3B0B9DF) & 1) != 0) {
                x19 = this;
                goto L_20B7D18;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0B9DF) = 1;
            L_20B7D18:
            if (this.LoadOnAwake == 0) goto L_20B7DBC;
            Pixelfactor.IP.UI.UIActiveSceneLoader.LoadBg(this);
            if (this.RandomCameraRot == 0) goto L_20B7DBC;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_20B7D48;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_20B7D48:
            if (*(0x3B07B16) != 0) goto L_20B7D68;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_20B7D68:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_20B7D7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_20B7D7C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20B7DC8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0);
                goto L_20B7DC8;
            }
            t1 = UnityEngine.Component.get_transform(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0));
            t2 = UnityEngine.Random.get_rotation();
            if (t1 == 0) {
                x0 = t2;
                goto L_20B7DC8;
            }
            UnityEngine.Transform.set_rotation(t1, 0); // tail call
            return;
            L_20B7DBC:
            return;
            L_20B7DC8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20B7DCC Offset: 0x20B7DCC
        public void LoadBg()
        {
            if ((*(0x3B0B9E0) & 1) != 0) {
                x19 = this;
                goto L_20B7E20;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<string>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT("UIActiveSceneLoader: Loading active scene resource: " /* string literal */);
            *(0x3B0B9E0) = 1;
            L_20B7E20:
            if (this.SceneResourceNames == 0) goto L_20B7EC4;
            t1 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(this.SceneResourceNames);
            t2 = System.String.Concat("UIActiveSceneLoader: Loading active scene resource: " /* string literal */, t1);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = t1;
                x21 = t2;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20B7E80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = t1;
            x21 = t2;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20B7E80:
            UnityEngine.Debug.Log(x21);
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_20B7E9C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_20B7E9C:
            t3 = Pixelfactor.IP.Engine.EngineASX.LoadAndCreateActiveScene(x20);
            this.loadedSceneData = t3;
            IL2CPP_WRITE_BARRIER((this + 0x18), t3); // tail call
            return;
            L_20B7EC4:
            return;
        }

        // RVA: 0x20B7ED4 Offset: 0x20B7ED4
        public void .ctor()
        {
            this.LoadOnAwake = 1;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
