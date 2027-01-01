// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens
// TypeDefIndex: 323
// ============================================================================
namespace Pixelfactor.IP.UI.Screens
{
    public class DamageFlashOnOffController : DamageFlashControllerBase
    {
        // ---- Fields ----
        private float startTime; // 0x18
        public Graphic TargetGraphic; // 0x20
        private bool hasStarted; // 0x28

        // ---- Methods ----

        // RVA: 0x2158270 Offset: 0x2158270
        private void Awake()
        {
            if (this.TargetGraphic == 0) {
                x0 = this.TargetGraphic;
                goto L_215828C;
            }
            UnityEngine.Behaviour.set_enabled(this.TargetGraphic, 0); // tail call
            return;
            L_215828C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2158290 Offset: 0x2158290
        public override void StartFlash()
        {
            t1 = UnityEngine.Time.get_time();
            this.startTime = t1;
            this.hasStarted = 1;
            t2 = Pixelfactor.IP.UI.Screens.DamageFlashOnOffController.get_DamageFlashSettings(x0);
            if (t2 == 0) {
                x0 = t2;
                goto L_21582E4;
            }
            if (this.TargetGraphic == 0) {
                x0 = t2;
                goto L_21582E4;
            }
            goto MEM64(MEM64(this.TargetGraphic) + 0x2A8); // indirect jump / switch
            L_21582E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2158384 Offset: 0x2158384
        public override void StopFlash()
        {
            this.hasStarted = 0;
            if (this.TargetGraphic == 0) {
                x0 = this.TargetGraphic;
                goto L_21583A8;
            }
            UnityEngine.Behaviour.set_enabled(this.TargetGraphic, 0); // tail call
            return;
            L_21583A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21582E8 Offset: 0x21582E8
        public DamageFlashSettings get_DamageFlashSettings()
        {
            if ((*(0x3B0BFD2) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_2158318;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0BFD2) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_2158318:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_2158328;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_2158328:
            if (*(0x3B07B16) != 0) goto L_2158348;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_2158348:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_215835C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_215835C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2158380;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_2158380;
            return MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xD8);
            L_2158380:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21583AC Offset: 0x21583AC
        public override bool get_HasStarted()
        {
            return this.hasStarted;
        }

        // RVA: 0x21583B4 Offset: 0x21583B4
        private void LateUpdate()
        {
            if (this.hasStarted == 0) goto L_2158418;
            t1 = UnityEngine.Time.get_time();
            t2 = Pixelfactor.IP.UI.Screens.DamageFlashOnOffController.get_DamageFlashSettings(x0);
            if (t2 == 0) {
                x0 = t2;
                goto L_21584A0;
            }
            if ((t1 - this.startTime) <= MEM32(t2 + 0x18)) {
                x19 = this;
                goto L_215842C;
            }
            goto MEM64(MEM64(this) + 0x188); // indirect jump / switch
            L_2158418:
            return;
            L_215842C:
            t3 = UnityEngine.Time.get_time();
            t4 = Pixelfactor.IP.UI.Screens.DamageFlashOnOffController.get_DamageFlashSettings(x0);
            if (t4 == 0) {
                x0 = t4;
                goto L_21584A0;
            }
            t5 = Pixelfactor.IP.UI.Screens.DamageFlashOnOffController.get_DamageFlashSettings(t4);
            if (t5 == 0) {
                x0 = t5;
                goto L_21584A0;
            }
            if (this.TargetGraphic == 0) {
                x0 = t5;
                goto L_21584A0;
            }
            t6 = sinf(((t3 - this.startTime) * MEM32(t4 + 0x1C)));
            if (t6 <= MEM32(t5 + 0x20)) {
                x19 = this.TargetGraphic;
                goto L_2158480;
            }
            goto L_2158488;
            L_2158480:
            L_2158488:
            UnityEngine.Behaviour.set_enabled(x19, 0); // tail call
            return;
            L_21584A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21584A4 Offset: 0x21584A4
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
