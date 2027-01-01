// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.ActiveUnitFx
// TypeDefIndex: 2300
// ============================================================================
namespace Pixelfactor.IP.Engine.ActiveUnitFx
{
    public class ActiveUnitThrusterAudio : MonoBehaviour
    {
        // ---- Fields ----
        private ActiveUnit activeUnit; // 0x18
        private AudioSource audiosource; // 0x20

        // ---- Methods ----

        // RVA: 0x214F548 Offset: 0x214F548
        public void Init(ActiveUnit activeUnit)
        {
            if ((*(0x3B0BF65) & 1) != 0) {
                x19 = this;
                x20 = activeUnit;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_214F5B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<AudioSource>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Expecting active unit parent" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Expecting audio source" /* string literal */);
            *(0x3B0BF65) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_214F5B4:
            this.activeUnit = activeUnit;
            IL2CPP_WRITE_BARRIER((this + 0x18), activeUnit);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64((this + 0x18));
                goto L_214F5DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64((this + 0x18));
            L_214F5DC:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) {
                x21 = &slot(typeof(UnityEngine.Debug));
                x23 = &slot(methodof(UnityEngine.Component.GetComponent<AudioSource>()));
                goto L_214F628;
            }
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = &slot("Expecting active unit parent" /* string literal */);
                x21 = &slot(typeof(UnityEngine.Debug));
                x23 = &slot(methodof(UnityEngine.Component.GetComponent<AudioSource>()));
                goto L_214F618;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = &slot("Expecting active unit parent" /* string literal */);
            x21 = &slot(typeof(UnityEngine.Debug));
            x23 = &slot(methodof(UnityEngine.Component.GetComponent<AudioSource>()));
            L_214F618:
            UnityEngine.Debug.LogError(MEM64(x20), this);
            L_214F628:
            t2 = UnityEngine.Component.GetComponent<object>(this);
            this.audiosource = t2;
            IL2CPP_WRITE_BARRIER((this + 0x20), t2);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64((this + 0x20));
                goto L_214F65C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64((this + 0x20));
            L_214F65C:
            t3 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t3 & 1) == 0) goto L_214F6A4;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = &slot("Expecting audio source" /* string literal */);
                goto L_214F688;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = &slot("Expecting audio source" /* string literal */);
            L_214F688:
            UnityEngine.Debug.LogError(MEM64(x20), this); // tail call
            return;
            L_214F6A4:
            return;
        }

        // RVA: 0x214F6B4 Offset: 0x214F6B4
        private void Update()
        {
            if ((*(0x3B0BF66) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_214F6F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BF66) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_214F6F8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.activeUnit;
                goto L_214F70C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.activeUnit;
            L_214F70C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_214F850;
            if (this.activeUnit == 0) {
                x0 = t1;
                goto L_214F880;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this.activeUnit + 0x70);
                goto L_214F73C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this.activeUnit + 0x70);
            L_214F73C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_214F850;
            if (this.activeUnit == 0) {
                x0 = t2;
                goto L_214F880;
            }
            if (MEM64(this.activeUnit + 0x70) == 0) {
                x0 = t2;
                goto L_214F880;
            }
            if (MEM8(MEM64(this.activeUnit + 0x70) + 0x30) == 0) goto L_214F850;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this.activeUnit + 0x70) + 0x88);
                goto L_214F77C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(this.activeUnit + 0x70) + 0x88);
            L_214F77C:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_214F850;
            if (this.activeUnit == 0) {
                x0 = t3;
                goto L_214F880;
            }
            if (MEM8(this.activeUnit + 0x61) == 0) goto L_214F860;
            Pixelfactor.IP.Engine.ActiveUnitFx.ActiveUnitThrusterAudio.GetEngineThrottleValue(this);
            t4 = Pixelfactor.IP.Engine.ActiveUnitFx.ActiveUnitThrusterAudio.CalculateVolumeFromEngineThrottle(x0, x1);
            if (this.activeUnit == 0) goto L_214F880;
            if (MEM64(this.activeUnit + 0x70) == 0) {
                x0 = MEM64(this.activeUnit + 0x70);
                goto L_214F880;
            }
            t5 = Pixelfactor.IP.Engine.Unit.get_IsSameRootUnitAsPlayer(MEM64(this.activeUnit + 0x70));
            if ((t5 & 1) == 0) {
                f8 = t4;
                goto L_214F840;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                f8 = t4;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_214F7E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            f8 = t4;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_214F7E4:
            if (*(0x3B067FB) != 0) goto L_214F804;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_214F804:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_214F818;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_214F818:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_214F880;
            }
            t6 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t6 == 0) {
                x0 = t6;
                goto L_214F880;
            }
            if (MEM64(t6 + 0x208) == 0) {
                x0 = t6;
                goto L_214F880;
            }
            f8 = (f8 * MEM32(MEM64(t6 + 0x208) + 0x1C));
            L_214F840:
            if (this.audiosource == 0) {
                x0 = this.audiosource;
                goto L_214F880;
            }
            goto L_214F86C;
            L_214F850:
            return;
            L_214F860:
            if (this.audiosource == 0) {
                x0 = this.audiosource;
                goto L_214F880;
            }
            L_214F86C:
            UnityEngine.AudioSource.set_volume(this.audiosource, 0); // tail call
            return;
            L_214F880:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x214F8B0 Offset: 0x214F8B0
        private float CalculateVolumeFromEngineThrottle(float engineThrottle)
        {
            if ((*(0x3B0BF67) & 1) != 0) {
                f8 = f0;
                x1 = engineThrottle;
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_214F8E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0BF67) = 1;
            f8 = f0;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_214F8E8:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_214F8F8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_214F8F8:
            if (*(0x3B067FB) != 0) goto L_214F918;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_214F918:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_214F92C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_214F92C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_214F970;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t1 == 0) {
                x0 = t1;
                goto L_214F970;
            }
            if (MEM64(t1 + 0x208) == 0) {
                x0 = t1;
                goto L_214F970;
            }
            return t1;
            L_214F970:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x214F884 Offset: 0x214F884
        private float GetEngineThrottleValue()
        {
            if (this.activeUnit == 0) {
                x0 = this;
                goto L_214F8AC;
            }
            if (MEM64(this.activeUnit + 0x70) == 0) goto L_214F8AC;
            if (MEM64(MEM64(this.activeUnit + 0x70) + 0x88) == 0) {
                x0 = MEM64(MEM64(this.activeUnit + 0x70) + 0x88);
                goto L_214F8AC;
            }
            return Pixelfactor.IP.Engine.UnitComponentHolder.get_EngineThrottle(MEM64(MEM64(this.activeUnit + 0x70) + 0x88)); // tail call
            L_214F8AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x214F974 Offset: 0x214F974
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
