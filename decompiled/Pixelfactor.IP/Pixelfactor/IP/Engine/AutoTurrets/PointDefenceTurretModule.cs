// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.AutoTurrets
// TypeDefIndex: 2292
// ============================================================================
namespace Pixelfactor.IP.Engine.AutoTurrets
{
    public class PointDefenceTurretModule
    {
        // ---- Fields ----
        private Nullable<float> <FireCooldownTime>k__BackingField; // 0x10
        private readonly UnitComponentHolder unitComponents; // 0x18
        private List<Projectile> hostileTargets; // 0x20
        private float nextSearchTime; // 0x28
        private bool isSearchingForTargets; // 0x2C
        public const float SearchFrequency = 1.25;

        // ---- Methods ----

        // RVA: 0x214CB38 Offset: 0x214CB38
        public Nullable<float> get_FireCooldownTime()
        {
            return this.<FireCooldownTime>k__BackingField;
        }

        // RVA: 0x214CB40 Offset: 0x214CB40
        public void set_FireCooldownTime(Nullable<float> value)
        {
            this.<FireCooldownTime>k__BackingField = value;
            return;
        }

        // RVA: 0x214CB48 Offset: 0x214CB48
        public void .ctor(UnitComponentHolder unitComponents)
        {
            if ((*(0x3B0BF49) & 1) != 0) {
                x1 = unitComponents;
                x19 = this;
                x20 = unitComponents;
                x22 = &slot(typeof(System.Collections.Generic.List<Projectile>));
                goto L_214CB94;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Projectile>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Projectile>));
            *(0x3B0BF49) = 1;
            x22 = &slot(typeof(System.Collections.Generic.List<Projectile>));
            L_214CB94:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_214CC1C;
            System.Collections.Generic.List<object>.ctor(x0, 4);
            this.hostileTargets = x0;
            IL2CPP_WRITE_BARRIER((this + 0x20), x0);
            System.Object.ctor(this);
            this.unitComponents = unitComponents;
            IL2CPP_WRITE_BARRIER((this + 0x18), unitComponents);
            t1 = UnityEngine.Time.get_time();
            t2 = UnityEngine.Random.get_value();
            MEM32((this + 0x18) + 0x10) = (t1 + (t2 * ?));
            return;
            L_214CC1C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x214CC20 Offset: 0x214CC20
        public void Update(float elapsedTime)
        {
            if (this.isSearchingForTargets != 0) goto L_214CC6C;
            t1 = UnityEngine.Time.get_time();
            if (t1 <= this.nextSearchTime) goto L_214CC6C;
            t2 = Pixelfactor.IP.Engine.AutoTurrets.PointDefenceTurretModule.CanStartSearch(this);
            if ((t2 & 1) == 0) goto L_214CC6C;
            Pixelfactor.IP.Engine.AutoTurrets.PointDefenceTurretModule.StartTargetSearch(this);
            t3 = UnityEngine.Time.get_time();
            this.nextSearchTime = (t3 + ?);
            L_214CC6C:
            return;
        }

        // RVA: 0x214CD58 Offset: 0x214CD58
        private void StartTargetSearch()
        {
            if ((*(0x3B0BF4A) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_214CDD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Projectile>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Projectile>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Projectile>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BF4A) = 1;
            L_214CDD8:
            if (this.hostileTargets == 0) goto L_214D068;
            MEM32(this.hostileTargets + 0x18) = 0;
            MEM32(this.hostileTargets + 0x1C) = (MEM32(this.hostileTargets + 0x1C) + 1);
            if (MEM32(this.hostileTargets + 0x18) < 1) {
                x2 = MEM32(this.hostileTargets + 0x18);
                goto L_214CE04;
            }
            System.Array.Clear(MEM64(this.hostileTargets + 0x10), 0, MEM32(this.hostileTargets + 0x18));
            L_214CE04:
            if (this.unitComponents == 0) {
                x0 = this.unitComponents;
                goto L_214D068;
            }
            t1 = UnityEngine.Component.get_transform(this.unitComponents);
            if (t1 == 0) {
                x0 = t1;
                goto L_214D068;
            }
            t2 = UnityEngine.Transform.get_position(t1);
            if (this.unitComponents == 0) {
                x0 = t2;
                goto L_214D068;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                f10 = f2;
                f11 = MEM32(this.unitComponents + 0x84);
                f8 = f0;
                f9 = f1;
                x0 = typeof(Pixelfactor.IP.Engine.EngineASX);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x25 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_214CE5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            f10 = f2;
            f11 = MEM32(this.unitComponents + 0x84);
            f8 = f0;
            f9 = f1;
            x0 = typeof(Pixelfactor.IP.Engine.EngineASX);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            x25 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_214CE5C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8));
                goto L_214CE78;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(x0 + 0xB8));
            L_214CE78:
            if (*(0x3B07B16) != 0) goto L_214CE98;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_214CE98:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_214CEAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_214CEAC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_214D068;
            t3 = UnityEngine.LayerMask.op_Implicit(MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2B0));
            t4 = UnityEngine.Physics.OverlapSphereNonAlloc(x20, t3, 2, 0, x4);
            if (this.unitComponents == 0) {
                x0 = t4;
                goto L_214D068;
            }
            if (MEM64(this.unitComponents + 0x188) == 0) {
                x0 = t4;
                goto L_214D068;
            }
            if (t4 < 1) goto L_214D044;
            f8 = ?;
            x20 = t4;
            x21 = MEM64(MEM64(this.unitComponents + 0x188) + 0xA8);
            x26 = 0;
            x27 = &slot(methodof(UnityEngine.Component.GetComponent<Projectile>()));
            x28 = &slot(typeof(UnityEngine.Object));
            L_214CF30:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_214CF44;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_214CF44:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_214D068;
            if (x26 >= MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18)) goto L_214D06C;
            if (MEM64((MEM64(MEM64(x0 + 0xB8)) + x26) + 0x20) == 0) {
                x0 = MEM64((MEM64(MEM64(x0 + 0xB8)) + x26) + 0x20);
                goto L_214D068;
            }
            t5 = UnityEngine.Component.GetComponent<object>(MEM64((MEM64(MEM64(x0 + 0xB8)) + x26) + 0x20));
            if (t5 == 0) {
                x0 = t5;
                goto L_214D068;
            }
            if (MEM64(t5 + 0x70) == 0) {
                x0 = t5;
                goto L_214D068;
            }
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x22 = t5;
                x23 = MEM64(t5 + 0x70);
                x24 = MEM64(MEM64(t5 + 0x70) + 0xA8);
                goto L_214CF94;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x22 = t5;
            x23 = MEM64(t5 + 0x70);
            x24 = MEM64(MEM64(t5 + 0x70) + 0xA8);
            L_214CF94:
            t6 = UnityEngine.Object.op_Inequality(x24, x21);
            if ((t6 & 1) == 0) goto L_214D038;
            if (x21 == 0) {
                x0 = t6;
                goto L_214D068;
            }
            t7 = Pixelfactor.IP.Engine.Factions.Faction.IsHostileTo(x21, x23);
            if ((t7 & 1) == 0) goto L_214D038;
            t8 = Pixelfactor.IP.Engine.Unit.get_SecondsSinceInit(x23);
            if (t8 <= f8) goto L_214D038;
            if (this.hostileTargets == 0) {
                x0 = this.hostileTargets;
                goto L_214D068;
            }
            MEM32(this.hostileTargets + 0x1C) = (MEM32(this.hostileTargets + 0x1C) + 1);
            if (MEM64(this.hostileTargets + 0x10) == 0) {
                x0 = this.hostileTargets;
                goto L_214D068;
            }
            if (MEM64(this.hostileTargets + 0x18) >= MEM32(MEM64(this.hostileTargets + 0x10) + 0x18)) {
                x0 = this.hostileTargets;
                x9 = local_b0;
                goto L_214D024;
            }
            MEM32(this.hostileTargets + 0x18) = (MEM64(this.hostileTargets + 0x18) + 1);
            MEM64((MEM64(this.hostileTargets + 0x10) + MEM64(this.hostileTargets + 0x18)) + 0x20) = x22;
            IL2CPP_WRITE_BARRIER(((MEM64(this.hostileTargets + 0x10) + MEM64(this.hostileTargets + 0x18)) + 0x20), x22);
            goto L_214D038;
            L_214D024:
            System.Collections.Generic.List<object>.AddWithResize(x0, x22);
            L_214D038:
            if (x20 != (x26 + 1)) {
                x26 = (x26 + 1);
                goto L_214CF30;
            }
            L_214D044:
            return;
            L_214D068:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_214D06C:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x214CC74 Offset: 0x214CC74
        private bool CanStartSearch()
        {
            if ((*(0x3B0BF4B) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_214CCA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BF4B) = 1;
            L_214CCA0:
            if (this.unitComponents == 0) goto L_214CD54;
            if (MEM64(this.unitComponents + 0x188) == 0) goto L_214CD54;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this.unitComponents + 0x188) + 0xA8);
                goto L_214CCCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(this.unitComponents + 0x188) + 0xA8);
            L_214CCCC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_214CD44;
            if (this.unitComponents == 0) {
                x0 = t1;
                goto L_214CD54;
            }
            if (MEM64(this.unitComponents + 0x188) == 0) {
                x0 = t1;
                goto L_214CD54;
            }
            if (MEM64(MEM64(this.unitComponents + 0x188) + 0x20) == 0) {
                x0 = MEM64(MEM64(this.unitComponents + 0x188) + 0x20);
                goto L_214CD54;
            }
            t2 = Pixelfactor.IP.Engine.Sector.GetCountOfUnitType(MEM64(MEM64(this.unitComponents + 0x188) + 0x20), 0x80);
            if (t2 < 1) goto L_214CD44;
            if (this.unitComponents == 0) {
                x0 = t2;
                goto L_214CD54;
            }
            if (MEM64(this.unitComponents + 0x188) == 0) {
                x0 = t2;
                goto L_214CD54;
            }
            if (MEM64(MEM64(this.unitComponents + 0x188) + 0xA8) == 0) {
                x0 = t2;
                goto L_214CD54;
            }
            if (MEM64(MEM64(MEM64(this.unitComponents + 0x188) + 0xA8) + 0xA0) == 0) {
                x0 = MEM64(MEM64(MEM64(this.unitComponents + 0x188) + 0xA8) + 0xA0);
                goto L_214CD54;
            }
            return Pixelfactor.IP.Engine.Factions.FactionIntel.SectorHasRecentHostiles(MEM64(MEM64(MEM64(this.unitComponents + 0x188) + 0xA8) + 0xA0), MEM64(MEM64(this.unitComponents + 0x188) + 0x20), 0); // tail call
            L_214CD44:
            return 0;
            L_214CD54:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x214D070 Offset: 0x214D070
        public void ClearTargets()
        {
            if ((*(0x3B0BF4C) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_214D09C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Projectile>.Clear()));
            *(0x3B0BF4C) = 1;
            L_214D09C:
            this.isSearchingForTargets = 0;
            if (this.hostileTargets == 0) goto L_214D0E0;
            MEM32(this.hostileTargets + 0x18) = 0;
            MEM32(this.hostileTargets + 0x1C) = (MEM32(this.hostileTargets + 0x1C) + 1);
            if (MEM32(this.hostileTargets + 0x18) < 1) goto L_214D0D4;
            System.Array.Clear(MEM64(this.hostileTargets + 0x10), 0, MEM32(this.hostileTargets + 0x18)); // tail call
            return;
            L_214D0D4:
            return;
            L_214D0E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x214D0E4 Offset: 0x214D0E4
        public List<Projectile> get_HostileTargets()
        {
            return this.hostileTargets;
        }

        // RVA: 0x214BC8C Offset: 0x214BC8C
        public bool get_HasHostileTargets()
        {
            if ((*(0x3B0BF4D) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_214BCB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Projectile>.get_Count()));
            *(0x3B0BF4D) = 1;
            L_214BCB8:
            if (this.hostileTargets == 0) goto L_214BCD8;
            return (MEM32(this.hostileTargets + 0x18) > 0 ? 1 : 0);
            L_214BCD8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
