// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.ActiveUnitFx
// TypeDefIndex: 2299
// ============================================================================
namespace Pixelfactor.IP.Engine.ActiveUnitFx
{
    public class ActiveUnitParticleController : MonoBehaviour
    {
        // ---- Fields ----
        private ActiveUnit activeUnit; // 0x18
        public float StopEmittingDistance; // 0x20
        public float StartEmittingDistance; // 0x24
        private ParticleSystem[] particleSystems; // 0x28

        // ---- Methods ----

        // RVA: 0x214F260 Offset: 0x214F260
        private void Awake()
        {
            if ((*(0x3B0BF63) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                x22 = &slot(methodof(UnityEngine.Component.GetComponentInParent<ActiveUnit>()));
                goto L_214F2DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentInParent<ActiveUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentsInChildren<ParticleSystem>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Require active unit" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("No particle systems" /* string literal */);
            *(0x3B0BF63) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            x22 = &slot(methodof(UnityEngine.Component.GetComponentInParent<ActiveUnit>()));
            L_214F2DC:
            t1 = UnityEngine.Component.GetComponentInParent<object>(this);
            this.activeUnit = t1;
            IL2CPP_WRITE_BARRIER((this + 0x18), t1);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64((this + 0x18));
                goto L_214F310;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64((this + 0x18));
            L_214F310:
            t2 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t2 & 1) == 0) {
                x21 = &slot(typeof(UnityEngine.Debug));
                x22 = &slot(methodof(UnityEngine.Component.GetComponentsInChildren<ParticleSystem>()));
                goto L_214F35C;
            }
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = &slot("Require active unit" /* string literal */);
                x21 = &slot(typeof(UnityEngine.Debug));
                x22 = &slot(methodof(UnityEngine.Component.GetComponentsInChildren<ParticleSystem>()));
                goto L_214F34C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = &slot("Require active unit" /* string literal */);
            x21 = &slot(typeof(UnityEngine.Debug));
            x22 = &slot(methodof(UnityEngine.Component.GetComponentsInChildren<ParticleSystem>()));
            L_214F34C:
            UnityEngine.Debug.LogError(MEM64(x20), this);
            L_214F35C:
            t3 = UnityEngine.Component.GetComponentsInChildren<object>(this);
            this.particleSystems = t3;
            IL2CPP_WRITE_BARRIER((this + 0x28), t3);
            if (MEM64((this + 0x28)) == 0) goto L_214F3D0;
            if (MEM64(MEM64((this + 0x28)) + 0x18) == 0) goto L_214F39C;
            return;
            L_214F39C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = &slot("No particle systems" /* string literal */);
                goto L_214F3B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = &slot("No particle systems" /* string literal */);
            L_214F3B4:
            UnityEngine.Debug.LogWarning(MEM64(x20), this); // tail call
            return;
            L_214F3D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x214F3D4 Offset: 0x214F3D4
        private void Update()
        {
            if ((*(0x3B0BF64) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_214F410;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BF64) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_214F410:
            local_18 = 0;
            local_0 = 0;
            local_8 = 0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.activeUnit;
                goto L_214F42C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.activeUnit;
            L_214F42C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_214F518;
            if (this.activeUnit == 0) {
                x0 = t1;
                goto L_214F52C;
            }
            if (MEM32(this.activeUnit + 0x64) >= 0) goto L_214F518;
            if (this.particleSystems == 0) {
                x0 = t1;
                goto L_214F52C;
            }
            if (MEM32(this.particleSystems + 0x18) < 1) goto L_214F518;
            x0 = t1;
            x21 = this.particleSystems;
            x22 = 0;
            x8 = MEM32(this.particleSystems + 0x18);
            L_214F474:
            if (x22 >= x8) goto L_214F530;
            if (MEM64((x21 + x22) + 0x20) == 0) goto L_214F52C;
            t2 = UnityEngine.ParticleSystem.get_emission(MEM64((x21 + x22) + 0x20));
            local_18 = t2;
            t3 = UnityEngine.ParticleSystem.EmissionModule.get_enabled((sp + 0x18));
            if (this.activeUnit == 0) {
                x0 = t3;
                goto L_214F52C;
            }
            if ((t3 & 1) == 0) {
                f0 = MEM32(this.activeUnit + 0x64);
                x0 = t3;
                x20 = MEM64((x21 + x22) + 0x20);
                goto L_214F4DC;
            }
            if (MEM32(this.activeUnit + 0x64) <= this.StopEmittingDistance) {
                x0 = t3;
                goto L_214F508;
            }
            t4 = UnityEngine.ParticleSystem.get_emission(MEM64((x21 + x22) + 0x20));
            local_0 = t4;
            x0 = sp;
            x1 = 0;
            goto L_214F500;
            L_214F4DC:
            if (f0 >= 0) goto L_214F508;
            t5 = UnityEngine.ParticleSystem.get_emission(x20);
            local_8 = t5;
            x0 = (sp + 8);
            x1 = 1;
            L_214F500:
            UnityEngine.ParticleSystem.EmissionModule.set_enabled(x0, x1);
            L_214F508:
            if ((x22 + 1) < MEM32(x21 + 0x18)) {
                x22 = (x22 + 1);
                x8 = MEM32(x21 + 0x18);
                goto L_214F474;
            }
            L_214F518:
            return;
            L_214F52C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_214F530:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x214F534 Offset: 0x214F534
        public void .ctor()
        {
            this.StopEmittingDistance = *(0x2B45250);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
