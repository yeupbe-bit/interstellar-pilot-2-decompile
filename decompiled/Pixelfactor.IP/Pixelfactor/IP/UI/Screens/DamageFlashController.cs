// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens
// TypeDefIndex: 322
// ============================================================================
namespace Pixelfactor.IP.UI.Screens
{
    public class DamageFlashController : DamageFlashControllerBase
    {
        // ---- Fields ----
        private float startTime; // 0x18
        public bool RememberOriginalColor; // 0x1C
        private Nullable<Color> originalColor; // 0x20
        public Graphic TargetGraphic; // 0x38
        private bool hasStarted; // 0x40

        // ---- Methods ----

        // RVA: 0x2157EF8 Offset: 0x2157EF8
        public override void StartFlash()
        {
            if ((*(0x3B0BFCE) & 1) != 0) {
                x19 = this;
                goto L_2157F34;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Color>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BFCE) = 1;
            L_2157F34:
            if (this.RememberOriginalColor == 0) goto L_2157FB0;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.TargetGraphic;
                goto L_2157F58;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.TargetGraphic;
            L_2157F58:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2157FB0;
            if (this.TargetGraphic == 0) {
                x0 = this.TargetGraphic;
                goto L_2157FD4;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this.TargetGraphic) + 0x298))(this.TargetGraphic, MEM64(MEM64(this.TargetGraphic) + 0x2A0), x2, x3, x4, x5, x6, x7);
            local_8 = 0;
            local_10 = 0;
            local_18 = 0;
            System.Nullable<Color>.ctor((sp + 8), methodof(System.Nullable<Color>..ctor()));
            MEM32(this + 0x30) = 0;
            this.originalColor = 0;
            L_2157FB0:
            t3 = UnityEngine.Time.get_time();
            this.startTime = t3;
            this.hasStarted = 1;
            return;
            L_2157FD4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2157FD8 Offset: 0x2157FD8
        public override void StopFlash()
        {
            if ((*(0x3B0BFCF) & 1) != 0) {
                x19 = this;
                goto L_2158010;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Color>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Color>.get_Value()));
            *(0x3B0BFCF) = 1;
            L_2158010:
            this.hasStarted = 0;
            if (this.RememberOriginalColor == 0) goto L_215805C;
            if (this.originalColor == 0) goto L_215805C;
            t1 = System.Nullable<Color>.get_Value((this + 0x20));
            if (this.TargetGraphic == 0) {
                x0 = t1;
                goto L_2158068;
            }
            goto MEM64(MEM64(this.TargetGraphic) + 0x2A8); // indirect jump / switch
            L_215805C:
            return;
            L_2158068:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x215806C Offset: 0x215806C
        public DamageFlashSettings get_DamageFlashSettings()
        {
            if ((*(0x3B0BFD0) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_215809C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0BFD0) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_215809C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_21580AC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_21580AC:
            if (*(0x3B07B16) != 0) goto L_21580CC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_21580CC:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_21580E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_21580E0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2158104;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_2158104;
            return MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xD8);
            L_2158104:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2158108 Offset: 0x2158108
        public override bool get_HasStarted()
        {
            return this.hasStarted;
        }

        // RVA: 0x2158110 Offset: 0x2158110
        private void LateUpdate()
        {
            if ((*(0x3B0BFD1) & 1) != 0) {
                x19 = this;
                goto L_2158150;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Color>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Color>.get_Value()));
            *(0x3B0BFD1) = 1;
            L_2158150:
            if (this.hasStarted == 0) goto L_2158250;
            t1 = UnityEngine.Time.get_time();
            t2 = Pixelfactor.IP.UI.Screens.DamageFlashController.get_DamageFlashSettings(x0);
            if (t2 == 0) {
                x0 = t2;
                goto L_2158264;
            }
            if ((t1 - this.startTime) <= MEM32(t2 + 0x18)) goto L_21581A0;
            goto MEM64(MEM64(this) + 0x188); // indirect jump / switch
            L_21581A0:
            t3 = UnityEngine.Time.get_time();
            t4 = Pixelfactor.IP.UI.Screens.DamageFlashController.get_DamageFlashSettings(x0);
            if (t4 == 0) {
                x0 = t4;
                goto L_2158264;
            }
            t5 = Pixelfactor.IP.UI.Screens.DamageFlashController.get_DamageFlashSettings(t4);
            if (t5 == 0) {
                x0 = t5;
                goto L_2158264;
            }
            t6 = sinf(((t3 - this.startTime) * MEM32(t4 + 0x1C)));
            if (t6 <= MEM32(t5 + 0x20)) goto L_2158200;
            t7 = Pixelfactor.IP.UI.Screens.DamageFlashController.get_DamageFlashSettings(x0);
            if (t7 == 0) {
                x0 = t7;
                goto L_2158264;
            }
            if (this.TargetGraphic == 0) {
                x0 = t7;
                goto L_2158264;
            }
            x19 = this.TargetGraphic;
            x8 = MEM64(this.TargetGraphic);
            goto L_2158230;
            L_2158200:
            if (MEM8(x19 + 0x1C) == 0) goto L_2158250;
            if (MEM8(x19 + 0x20) == 0) goto L_2158250;
            t8 = System.Nullable<Color>.get_Value((x19 + 0x20));
            if (MEM64(x19 + 0x38) == 0) {
                x0 = t8;
                goto L_2158264;
            }
            x19 = MEM64(x19 + 0x38);
            x8 = MEM64(MEM64(x19 + 0x38));
            L_2158230:
            goto MEM64(x8 + 0x2A8); // indirect jump / switch
            L_2158250:
            return;
            L_2158264:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2158268 Offset: 0x2158268
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
