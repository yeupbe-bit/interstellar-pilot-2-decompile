// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 179
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class MissileLockAudioController : MonoBehaviour
    {
        // ---- Fields ----
        private float nextMissileLockPlay; // 0x18
        private float lastMissileLockPlay; // 0x1C
        public AudioClip missileLockAudioClip; // 0x20
        public float MissileLockSoundMaxRepeatTime; // 0x28
        public float MissileLockSoundMinRepeatTime; // 0x2C
        public float MissileLockSoundRefDist; // 0x30

        // ---- Methods ----

        // RVA: 0x1F8E274 Offset: 0x1F8E274
        private void Update()
        {
            if ((*(0x3B0B024) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F8E2C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B024) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F8E2C4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F8E2D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F8E2D8:
            if (MEM8(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F8E4EC;
            if (MEM32(x0 + 0xE0) != 0) goto L_1F8E2F0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_1F8E2F0:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_1F8E310;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_1F8E310:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F8E324;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F8E324:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F8E4FC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) goto L_1F8E4FC;
            if (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x114) != 1) goto L_1F8E4EC;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F8E35C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F8E35C:
            if (*(0x3B07B16) != 0) goto L_1F8E37C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F8E37C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1F8E390;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1F8E390:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F8E4FC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) == 0) goto L_1F8E4FC;
            if (MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) + 0x2B) == 0) goto L_1F8E4EC;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F8E3BC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F8E3BC:
            if (MEM8(x21 + 0x7FB) != 0) goto L_1F8E3D8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_1F8E3D8:
            if (MEM32(MEM64(x20) + 0xE0) == 0) {
                x0 = MEM64(x20);
                goto L_1F8E3F0;
            }
            x0 = MEM64(x20);
            x22 = MEM64(MEM64(MEM64(x20) + 0xB8) + 0x10);
            goto L_1F8E41C;
            L_1F8E3F0:
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            if (MEM8(x21 + 0x7FB) != 0) {
                x0 = MEM64(x20);
                x22 = MEM64(MEM64(MEM64(x20) + 0xB8) + 0x10);
                goto L_1F8E41C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x21 + 0x7FB) = 1;
            x0 = MEM64(x20);
            x22 = MEM64(MEM64(MEM64(x20) + 0xB8) + 0x10);
            L_1F8E41C:
            if (MEM32(x0 + 0xE0) != 0) goto L_1F8E42C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x20);
            L_1F8E42C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F8E4FC;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F8E460;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F8E460:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F8E4EC;
            if (x20 == 0) {
                x0 = t2;
                goto L_1F8E4FC;
            }
            if (MEM8(x20 + 0xB1) == 0) goto L_1F8E4EC;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = MEM64(x20 + 0x70);
                goto L_1F8E494;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = MEM64(x20 + 0x70);
            L_1F8E494:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_1F8E4EC;
            t4 = Pixelfactor.IP.Engine.Unit.get_IsOwnedByPlayer(x20);
            if ((t4 & 1) == 0) goto L_1F8E4EC;
            if (x22 == 0) {
                x0 = t4;
                goto L_1F8E4FC;
            }
            if (MEM64(x22 + 0x6F8) == 0) {
                x0 = MEM64(x22 + 0x6F8);
                goto L_1F8E4FC;
            }
            t5 = Pixelfactor.IP.Engine.MissileLockController.HasMissileLock(MEM64(x22 + 0x6F8), x20);
            if ((t5 & 1) == 0) goto L_1F8E4EC;
            Pixelfactor.IP.UI.MissileLockAudioController.UpdateMissileLockCue(this, x20); // tail call
            return;
            L_1F8E4EC:
            return;
            L_1F8E4FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F8E500 Offset: 0x1F8E500
        private void UpdateMissileLockCue(Unit unit)
        {
            t1 = Pixelfactor.IP.UI.MissileLockAudioController.CalculateMissileRepeatTime(this, unit);
            this.nextMissileLockPlay = (this.lastMissileLockPlay + t1);
            t2 = UnityEngine.Time.get_time();
            if (t2 <= this.nextMissileLockPlay) goto L_1F8E54C;
            Pixelfactor.IP.AudioHelper.PlaySound(this.missileLockAudioClip, 0);
            t3 = UnityEngine.Time.get_time();
            this.lastMissileLockPlay = t3;
            L_1F8E54C:
            return;
        }

        // RVA: 0x1F8E558 Offset: 0x1F8E558
        private float CalculateMissileRepeatTime(Unit unit)
        {
            if ((*(0x3B0B025) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = this;
                x20 = unit;
                goto L_1F8E58C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B025) = 1;
            L_1F8E58C:
            local_c = 0;
            if (unit == 0) goto L_1F8E61C;
            t1 = Pixelfactor.IP.Engine.Unit.GetNearestMissileLock(unit, (sp + 12));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                goto L_1F8E5C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            L_1F8E5C4:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F8E608;
            }
            if (0 <= this.MissileLockSoundRefDist) {
                f0 = this.MissileLockSoundRefDist;
                f1 = 0;
                x0 = t2;
                goto L_1F8E5F0;
            }
            local_c = this.MissileLockSoundRefDist;
            f0 = this.MissileLockSoundRefDist;
            f1 = this.MissileLockSoundRefDist;
            x0 = t2;
            L_1F8E5F0:
            goto L_1F8E60C;
            L_1F8E608:
            L_1F8E60C:
            return x0;
            L_1F8E61C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F8E620 Offset: 0x1F8E620
        public void .ctor()
        {
            this.MissileLockSoundRefDist = 0x44fa0000;
            this.MissileLockSoundMaxRepeatTime = *(0x2B42D60);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
