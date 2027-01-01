// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1066
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class Countermeasure : MonoBehaviour
    {
        // ---- Fields ----
        private Vector3 velocity; // 0x18
        private const float projectileCheckFreq = 0.3;
        public CountermeasureClass CountermeasureClass; // 0x28
        private float effectiveness; // 0x30
        private bool expended; // 0x34
        private float nextCheck; // 0x38
        private Projectile projectile; // 0x40
        public List<ParticleSystem> ParticleSystems; // 0x48

        // ---- Methods ----

        // RVA: 0x1F0DF0C Offset: 0x1F0DF0C
        public Projectile get_Projectile()
        {
            return this.projectile;
        }

        // RVA: 0x1F0DF14 Offset: 0x1F0DF14
        public float get_Effectiveness()
        {
            return this;
        }

        // RVA: 0x1F0DF1C Offset: 0x1F0DF1C
        public void set_Effectiveness(float value)
        {
            this.effectiveness = f0;
            return;
        }

        // RVA: 0x1F0DF24 Offset: 0x1F0DF24
        public bool get_Expended()
        {
            return this.expended;
        }

        // RVA: 0x1F0DF2C Offset: 0x1F0DF2C
        public void set_Expended(bool value)
        {
            this.expended = (value & 1);
            return;
        }

        // RVA: 0x1F0DF38 Offset: 0x1F0DF38
        public void Init()
        {
            if ((*(0x3B0AAFB) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F0DFA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ParticleSystem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ParticleSystem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ParticleSystem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ParticleSystem>.GetEnumerator()));
            *(0x3B0AAFB) = 1;
            L_1F0DFA8:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.CountermeasureClass == 0) goto L_1F0E228;
            this.nextCheck = 0;
            this.expended = 0;
            this.effectiveness = MEM32(this.CountermeasureClass + 0x18);
            if (this.projectile == 0) {
                x0 = this.projectile;
                goto L_1F0E228;
            }
            t1 = UnityEngine.Component.get_transform(this.projectile);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F0E228;
            }
            UnityEngine.Transform.get_position(t1);
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F0E008;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            f10 = f2;
            f8 = f0;
            f9 = f1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F0E008:
            if (*(0x3B07B16) != 0) {
                x21 = 0x3b07000;
                goto L_1F0E028;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x21 = 0x3b07000;
            L_1F0E028:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F0E03C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F0E03C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F0E228;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0);
                goto L_1F0E228;
            }
            t2 = UnityEngine.Component.get_transform(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0));
            if (t2 == 0) {
                x0 = t2;
                goto L_1F0E228;
            }
            UnityEngine.Transform.get_position(t2);
            if (*(0x3B06710) != 0) {
                f11 = f0;
                f12 = f1;
                f13 = f2;
                goto L_1F0E090;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06710) = 1;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            L_1F0E090:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) goto L_1F0E0A8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            L_1F0E0A8:
            if (MEM8(x21 + 0xB16) != 0) goto L_1F0E0C4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x21 + 0xB16) = 1;
            L_1F0E0C4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F0E0D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F0E0D8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F0E228;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F0E228;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x200) == 0) goto L_1F0E228;
            if (this.ParticleSystems == 0) {
                x0 = this.ParticleSystems;
                goto L_1F0E228;
            }
            t3 = System.Collections.Generic.List<object>.GetEnumerator(this.ParticleSystems);
            local_20 = local_8;
            local_30 = local_18;
            f8 = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x200) + 0xAC);
            f9 = sqrt((((f10 - f13) * (f10 - f13)) + (((f8 - f11) * (f8 - f11)) + ((f9 - f12) * (f9 - f12)))));
            x0 = t3;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ParticleSystem>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ParticleSystem>.MoveNext()));
            L_1F0E158:
            t4 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1F0E1B4;
            }
            if (x20 == 0) {
                x0 = t4;
                goto L_1F0E220;
            }
            t5 = UnityEngine.Component.get_gameObject(x20);
            if (t5 == 0) {
                x0 = t5;
                goto L_1F0E224;
            }
            UnityEngine.GameObject.SetActive(t5, (f9 < 0 ? 1 : 0));
            if (f9 >= 0) goto L_1F0E158;
            UnityEngine.ParticleSystem.Clear(x20);
            UnityEngine.ParticleSystem.Play(x20);
            goto L_1F0E158;
            L_1F0E1B4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1F0E1C0:
            if (*(0x3B0666F) != 0) goto L_1F0E1E0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            L_1F0E1E0:
            this.velocity = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            MEM32(this + 0x20) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            return;
            L_1F0E220:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F0E224:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F0E228:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F0E244;
            L_1F0E244:
            if (x1 != 1) {
                x20 = x0;
                goto L_1F0E280;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t6) == 0) goto L_1F0E1C0;
            il2cpp_helper_0xAF5570(MEM64(t6));
            x20 = x0;
            L_1F0E280:
            x21 = 0;
            goto L_1F0E28C;
            L_1F0E28C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_1F0E2AC;
            _Unwind_Resume(x20);
            L_1F0E2AC:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F0E2B8 Offset: 0x1F0E2B8
        public Missile GetDisruptedMissile()
        {
            if ((*(0x3B0AAFC) & 1) != 0) {
                x19 = this;
                goto L_1F0E328;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Missile>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.Faction));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AAFC) = 1;
            L_1F0E328:
            if (this.projectile == 0) {
                x0 = this.projectile;
                goto L_1F0E65C;
            }
            t1 = Pixelfactor.IP.Engine.Projectile.get_SourceFaction(this.projectile);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                goto L_1F0E358;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            L_1F0E358:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) {
                x24 = 0;
                goto L_1F0E62C;
            }
            if (this.projectile == 0) {
                x0 = t2;
                goto L_1F0E65C;
            }
            if (MEM64(this.projectile + 0x28) == 0) {
                x0 = t2;
                goto L_1F0E65C;
            }
            if (this.CountermeasureClass == 0) {
                x0 = t2;
                goto L_1F0E65C;
            }
            if ((MEM64(MEM64(this.projectile + 0x28) + 0x600) - MEM64(this.projectile + 0x30)) <= ((int)(MEM32(this.CountermeasureClass + 0x24)))) goto L_1F0E628;
            t3 = UnityEngine.Component.get_transform(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F0E65C;
            }
            t4 = UnityEngine.Transform.get_position(t3);
            if (this.CountermeasureClass == 0) {
                x0 = t4;
                goto L_1F0E65C;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                f10 = f2;
                f11 = MEM32(this.CountermeasureClass + 0x20);
                f8 = f0;
                f9 = f1;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F0E3EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            f10 = f2;
            f11 = MEM32(this.CountermeasureClass + 0x20);
            f8 = f0;
            f9 = f1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F0E3EC:
            if (*(0x3B07B16) != 0) goto L_1F0E40C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F0E40C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F0E420;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F0E420:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F0E65C;
            t5 = UnityEngine.LayerMask.op_Implicit(MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2B0));
            t6 = UnityEngine.Physics.OverlapSphere(t5, 0, x2);
            if (t6 == 0) {
                x0 = t6;
                goto L_1F0E65C;
            }
            if (MEM32(t6 + 0x18) < 1) goto L_1F0E628;
            f14 = *(0x2ADDC54);
            x0 = t6;
            x21 = t6;
            x22 = &slot(typeof(System.Math));
            x23 = &slot(typeof(UnityEngine.Vector3));
            x26 = 0;
            x27 = &slot(methodof(UnityEngine.Component.GetComponent<Missile>()));
            x28 = &slot(typeof(Pixelfactor.IP.Engine.Factions.Faction));
            x8 = MEM32(t6 + 0x18);
            L_1F0E494:
            if (x26 >= x8) goto L_1F0E660;
            if (MEM64((x21 + x26) + 0x20) == 0) {
                x0 = MEM64((x21 + x26) + 0x20);
                goto L_1F0E65C;
            }
            t7 = UnityEngine.Component.GetComponent<object>(MEM64((x21 + x26) + 0x20));
            if (t7 == 0) {
                x0 = t7;
                goto L_1F0E65C;
            }
            if (MEM8(t7 + 0x18) != 0) {
                x0 = t7;
                goto L_1F0E618;
            }
            if (MEM64(t7 + 0x40) == 0) {
                x0 = t7;
                goto L_1F0E65C;
            }
            if (MEM64(MEM64(t7 + 0x40) + 0x70) == 0) {
                x0 = t7;
                goto L_1F0E65C;
            }
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x24 = t7;
                x25 = MEM64(MEM64(MEM64(t7 + 0x40) + 0x70) + 0xA8);
                goto L_1F0E4E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x24 = t7;
            x25 = MEM64(MEM64(MEM64(t7 + 0x40) + 0x70) + 0xA8);
            L_1F0E4E4:
            t8 = Pixelfactor.IP.Engine.Factions.Faction.IsFactionHostileTo(x25, x20);
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_1F0E618;
            }
            t9 = UnityEngine.Component.get_transform(this);
            if (t9 == 0) {
                x0 = t9;
                goto L_1F0E65C;
            }
            UnityEngine.Transform.get_position(t9);
            t10 = UnityEngine.Component.get_transform(x24);
            if (t10 == 0) {
                x0 = t10;
                goto L_1F0E65C;
            }
            UnityEngine.Transform.get_position(t10);
            if (local_b70f != 0) {
                f10 = f2;
                f11 = f0;
                f12 = f1;
                f13 = f2;
                f8 = f0;
                f9 = f1;
                goto L_1F0E558;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x22);
            local_b70f = 1;
            f10 = f2;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            f8 = f0;
            f9 = f1;
            L_1F0E558:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                f11 = (f9 - f12);
                f15 = (f8 - f11);
                f8 = (f10 - f13);
                goto L_1F0E574;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            f11 = (f9 - f12);
            f15 = (f8 - f11);
            f8 = (f10 - f13);
            L_1F0E574:
            if (sqrt(((f8 * f8) + ((f15 * f15) + (f11 * f11)))) <= f14) goto L_1F0E5A4;
            f10 = (f11 / sqrt(((f8 * f8) + ((f15 * f15) + (f11 * f11)))));
            f8 = (f8 / sqrt(((f8 * f8) + ((f15 * f15) + (f11 * f11)))));
            f9 = (f15 / sqrt(((f8 * f8) + ((f15 * f15) + (f11 * f11)))));
            goto L_1F0E5D4;
            L_1F0E5A4:
            if (*(0x3B0666F) != 0) goto L_1F0E5C4;
            IL2CPP_RUNTIME_CLASS_INIT(x23);
            *(0x3B0666F) = 1;
            L_1F0E5C4:
            f10 = MEM32(MEM64(MEM64(x23) + 0xB8) + 0x4);
            f8 = MEM32(MEM64(MEM64(x23) + 0xB8) + 0x8);
            f9 = MEM32(MEM64(MEM64(x23) + 0xB8));
            L_1F0E5D4:
            t11 = UnityEngine.Component.get_transform(x24);
            if (t11 == 0) {
                x0 = t11;
                goto L_1F0E65C;
            }
            UnityEngine.Transform.get_forward(t11);
            t12 = UnityEngine.Random.get_value();
            if (t12 < 0) goto L_1F0E62C;
            L_1F0E618:
            if ((x26 + 1) < MEM32(x21 + 0x18)) {
                x26 = (x26 + 1);
                x8 = MEM32(x21 + 0x18);
                goto L_1F0E494;
            }
            L_1F0E628:
            x24 = 0;
            L_1F0E62C:
            return x24;
            L_1F0E65C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F0E660:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x1F0E664 Offset: 0x1F0E664
        private void Awake()
        {
            if ((*(0x3B0AAFD) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(UnityEngine.Component.GetComponent<Projectile>()));
                goto L_1F0E698;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Projectile>()));
            *(0x3B0AAFD) = 1;
            x21 = &slot(methodof(UnityEngine.Component.GetComponent<Projectile>()));
            L_1F0E698:
            t1 = UnityEngine.Component.GetComponent<object>(this);
            this.projectile = t1;
            IL2CPP_WRITE_BARRIER((this + 0x40), t1); // tail call
            return;
        }

        // RVA: 0x1F0E6BC Offset: 0x1F0E6BC
        private void Update()
        {
            if ((*(0x3B0AAFE) & 1) != 0) {
                x19 = this;
                goto L_1F0E6E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0AAFE) = 1;
            L_1F0E6E8:
            if (this.expended != 0) goto L_1F0E79C;
            t1 = UnityEngine.Time.get_time();
            if (t1 <= this.nextCheck) goto L_1F0E79C;
            t2 = UnityEngine.Time.get_time();
            this.nextCheck = (t2 + *(0x2B421DC));
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F0E734;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F0E734:
            if (*(0x3B07B16) != 0) goto L_1F0E754;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F0E754:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F0E768;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F0E768:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F0E7A8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F0E7A8;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) == 0) goto L_1F0E7A8;
            if (MEM8(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) + 0x20) == 0) goto L_1F0E79C;
            Pixelfactor.IP.Engine.Countermeasure.PerformDisruptionCheck(this); // tail call
            return;
            L_1F0E79C:
            return;
            L_1F0E7A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F0E8F8 Offset: 0x1F0E8F8
        private void FixedUpdate()
        {
            if (*(0x3B0666F) != 0) {
                f10 = MEM32(this + 0x20);
                f9 = this.velocity;
                x0 = this;
                x19 = this;
                goto L_1F0E940;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            f10 = MEM32(this + 0x20);
            f9 = this.velocity;
            L_1F0E940:
            if (this.CountermeasureClass == 0) goto L_1F0EA7C;
            t1 = UnityEngine.Time.get_deltaTime();
            if (*(0x3B0AB54) != 0) {
                f11 = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
                f12 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
                f15 = MEM32(this.CountermeasureClass + 0x28);
                f8 = t1;
                goto L_1F0E990;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0AB54) = 1;
            f11 = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            f12 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            f15 = MEM32(this.CountermeasureClass + 0x28);
            f8 = t1;
            L_1F0E990:
            if ((((f12 - f10) * (f12 - f10)) + ((f11 - f9) * (f11 - f9))) == 0) goto L_1F0EA14;
            local_58 = f9;
            if ((f15 * f8) < 0) {
                f13 = (f11 - f9);
                f14 = (f12 - f10);
                f2 = (f15 * f8);
                f9 = (((f12 - f10) * (f12 - f10)) + ((f11 - f9) * (f11 - f9)));
                goto L_1F0E9D0;
            }
            if ((((f12 - f10) * (f12 - f10)) + ((f11 - f9) * (f11 - f9))) <= ((f15 * f8) * (f15 * f8))) goto L_1F0EA14;
            f13 = (f11 - f9);
            f14 = (f12 - f10);
            f2 = (f15 * f8);
            f9 = (((f12 - f10) * (f12 - f10)) + ((f11 - f9) * (f11 - f9)));
            L_1F0E9D0:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) goto L_1F0E9F0;
            local_0 = f2;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            L_1F0E9F0:
            f11 = (f9 + ((f13 / f1) * f2));
            f12 = (f10 + ((f14 / sqrt(f9)) * f2));
            L_1F0EA14:
            this.velocity = f11;
            MEM32(this + 0x20) = f12;
            t2 = UnityEngine.Component.get_transform(this);
            t3 = UnityEngine.Time.get_deltaTime();
            if (t2 == 0) goto L_1F0EA7C;
            UnityEngine.Transform.Translate(t2, 0, 0); // tail call
            return;
            L_1F0EA7C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F0E7AC Offset: 0x1F0E7AC
        private void PerformDisruptionCheck()
        {
            if ((*(0x3B0AAFF) & 1) != 0) {
                x19 = this;
                goto L_1F0E7EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AAFF) = 1;
            L_1F0E7EC:
            t1 = UnityEngine.Random.get_value();
            if (this.effectiveness <= t1) goto L_1F0E8E0;
            t2 = Pixelfactor.IP.Engine.Countermeasure.GetDisruptedMissile(this);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t2;
                goto L_1F0E828;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t2;
            L_1F0E828:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1F0E8E0;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F0E854;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F0E854:
            if (*(0x3B07B16) != 0) goto L_1F0E874;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F0E874:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F0E888;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F0E888:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F0E8F4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F0E8F4;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) == 0) goto L_1F0E8F4;
            if (MEM8(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) + 0x1F) == 0) goto L_1F0E8C8;
            if (this.projectile == 0) goto L_1F0E8F4;
            if (x20 == 0) goto L_1F0E8F4;
            Pixelfactor.IP.Engine.Missile.Disrupt(x20, MEM64(this.projectile + 0x70));
            L_1F0E8C8:
            if (this.CountermeasureClass == 0) goto L_1F0E8F4;
            if (MEM8(this.CountermeasureClass + 0x1C) == 0) goto L_1F0E8E0;
            this.expended = 1;
            L_1F0E8E0:
            return;
            L_1F0E8F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F0EA80 Offset: 0x1F0EA80
        public Vector3 get_Velocity()
        {
            return this;
        }

        // RVA: 0x1F0EA8C Offset: 0x1F0EA8C
        public void set_Velocity(Vector3 value)
        {
            this.velocity = f0;
            MEM64(this + 0x20) = f1;
            MEM32(this + 0x20) = f2;
            return;
        }

        // RVA: 0x1F0EA98 Offset: 0x1F0EA98
        public void .ctor()
        {
            if ((*(0x3B0AB00) & 1) != 0) {
                x19 = this;
                goto L_1F0EAD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ParticleSystem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ParticleSystem>));
            *(0x3B0AB00) = 1;
            L_1F0EAD0:
            if (*(0x3B0666F) != 0) {
                x20 = &slot(typeof(System.Collections.Generic.List<ParticleSystem>));
                goto L_1F0EAF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<ParticleSystem>));
            L_1F0EAF8:
            this.velocity = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            MEM32(this + 0x20) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1F0EB5C;
            System.Collections.Generic.List<object>.ctor(x0);
            this.ParticleSystems = x0;
            IL2CPP_WRITE_BARRIER((this + 0x48), x0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_1F0EB5C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
