// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1201
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class UnitCompassItem : MonoBehaviour
    {
        // ---- Fields ----
        public Image SpeechImage; // 0x18
        public Image UnitTypeImage; // 0x20
        public Image WaypointTypeImage; // 0x28
        public Image SelectedImage; // 0x30
        public Image MissileLockImage; // 0x38

        // ---- Methods ----

        // RVA: 0x1F4E664 Offset: 0x1F4E664
        public void Init()
        {
        }

        // RVA: 0x1F4E668 Offset: 0x1F4E668
        public void Deactivate()
        {
            if (this.SpeechImage == 0) {
                x0 = this.SpeechImage;
                goto L_1F4E6D8;
            }
            UnityEngine.Behaviour.set_enabled(this.SpeechImage, 0);
            if (this.UnitTypeImage == 0) {
                x0 = this.UnitTypeImage;
                goto L_1F4E6D8;
            }
            UnityEngine.Behaviour.set_enabled(this.UnitTypeImage, 0);
            if (this.WaypointTypeImage == 0) {
                x0 = this.WaypointTypeImage;
                goto L_1F4E6D8;
            }
            UnityEngine.Behaviour.set_enabled(this.WaypointTypeImage, 0);
            if (this.SelectedImage == 0) {
                x0 = this.SelectedImage;
                goto L_1F4E6D8;
            }
            UnityEngine.Behaviour.set_enabled(this.SelectedImage, 0);
            if (this.MissileLockImage == 0) {
                x0 = this.MissileLockImage;
                goto L_1F4E6D8;
            }
            UnityEngine.Behaviour.set_enabled(this.MissileLockImage, 0); // tail call
            return;
            L_1F4E6D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F4EA50 Offset: 0x1F4EA50
        private void Update()
        {
            if ((*(0x3B0AD77) & 1) != 0) {
                x19 = this;
                goto L_1F4EA7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0AD77) = 1;
            L_1F4EA7C:
            if (this.MissileLockImage == 0) {
                x0 = this.MissileLockImage;
                goto L_1F4EB54;
            }
            t1 = UnityEngine.Behaviour.get_enabled(this.MissileLockImage);
            if ((t1 & 1) == 0) goto L_1F4EB48;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.EngineASX);
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F4EAAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x0 = typeof(Pixelfactor.IP.Engine.EngineASX);
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F4EAAC:
            if (MEM8(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F4EB48;
            if (MEM32(x0 + 0xE0) != 0) {
                x19 = this.MissileLockImage;
                goto L_1F4EAC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x19 = this.MissileLockImage;
            L_1F4EAC8:
            if (*(0x3B067FB) != 0) goto L_1F4EAE8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F4EAE8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F4EAFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F4EAFC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F4EB54;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_1F4EB54;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0xE8) == 0) goto L_1F4EB54;
            if (MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0xE8) + 0x18) == 0) {
                x0 = MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0xE8) + 0x18);
                goto L_1F4EB54;
            }
            t2 = Pixelfactor.IP.UI.SpriteSineColor.GetColor(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0xE8) + 0x18));
            if (x19 == 0) {
                x0 = t2;
                goto L_1F4EB54;
            }
            goto MEM64(MEM64(x19) + 0x2A8); // indirect jump / switch
            L_1F4EB48:
            return;
            L_1F4EB54:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F4EB58 Offset: 0x1F4EB58
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
