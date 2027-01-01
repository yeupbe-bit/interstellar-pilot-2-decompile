// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.AutoTurrets
// TypeDefIndex: 2293
// ============================================================================
namespace Pixelfactor.IP.Engine.AutoTurrets
{
    public class UnitAutoTurretModule
    {
        // ---- Fields ----
        public AutoTurretFireMode FireMode; // 0x10
        public const AutoTurretFireMode DefaultFireMode = 2;
        private readonly UnitComponentHolder unitComponents; // 0x18
        public Unit PreferredTurretTarget; // 0x20
        public float PreferredTurretTargetScore; // 0x28
        private List<Unit> hostileTargets; // 0x30
        private List<Unit> hostileMissiles; // 0x38
        private float nextSearchTime; // 0x40
        private bool isSearchingForTargets; // 0x44
        public const float SearchFrequency = 2;

        // ---- Methods ----

        // RVA: 0x214D0EC Offset: 0x214D0EC
        public void .ctor(UnitComponentHolder unitComponents)
        {
            if ((*(0x3B0BF4E) & 1) != 0) {
                x1 = unitComponents;
                x19 = this;
                x20 = unitComponents;
                x22 = &slot(typeof(System.Collections.Generic.List<Unit>));
                goto L_214D138;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Unit>));
            *(0x3B0BF4E) = 1;
            x22 = &slot(typeof(System.Collections.Generic.List<Unit>));
            L_214D138:
            this.FireMode = 2;
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_214D1F0;
            System.Collections.Generic.List<object>.ctor(x0, 4);
            this.hostileTargets = x0;
            IL2CPP_WRITE_BARRIER((this + 0x30), x0);
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_214D1F0;
            System.Collections.Generic.List<object>.ctor(x0, 4);
            this.hostileMissiles = x0;
            IL2CPP_WRITE_BARRIER((this + 0x38), x0);
            System.Object.ctor(this);
            this.unitComponents = unitComponents;
            IL2CPP_WRITE_BARRIER((this + 0x18), unitComponents);
            t1 = UnityEngine.Time.get_time();
            t2 = UnityEngine.Random.get_value();
            MEM32((this + 0x18) + 0x28) = (t1 + (t2 + t2));
            return;
            L_214D1F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x214D1F4 Offset: 0x214D1F4
        public void Update(float elapsedTime)
        {
            if (this.isSearchingForTargets != 0) goto L_214D240;
            t1 = UnityEngine.Time.get_time();
            if (t1 <= this.nextSearchTime) goto L_214D240;
            t2 = Pixelfactor.IP.Engine.AutoTurrets.UnitAutoTurretModule.CanStartSearch(this);
            if ((t2 & 1) == 0) goto L_214D240;
            Pixelfactor.IP.Engine.AutoTurrets.UnitAutoTurretModule.StartTargetSearch(this);
            t3 = UnityEngine.Time.get_time();
            this.nextSearchTime = (t3 + ?);
            L_214D240:
            return;
        }

        // RVA: 0x214D300 Offset: 0x214D300
        private void StartTargetSearch()
        {
            if ((*(0x3B0BF4F) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_214D380;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BF4F) = 1;
            L_214D380:
            if (this.hostileTargets == 0) goto L_214D664;
            MEM32(this.hostileTargets + 0x18) = 0;
            MEM32(this.hostileTargets + 0x1C) = (MEM32(this.hostileTargets + 0x1C) + 1);
            if (MEM32(this.hostileTargets + 0x18) < 1) {
                x2 = MEM32(this.hostileTargets + 0x18);
                goto L_214D3AC;
            }
            System.Array.Clear(MEM64(this.hostileTargets + 0x10), 0, MEM32(this.hostileTargets + 0x18));
            L_214D3AC:
            if (this.hostileMissiles == 0) goto L_214D664;
            MEM32(this.hostileMissiles + 0x18) = 0;
            MEM32(this.hostileMissiles + 0x1C) = (MEM32(this.hostileMissiles + 0x1C) + 1);
            if (MEM32(this.hostileMissiles + 0x18) < 1) {
                x2 = MEM32(this.hostileMissiles + 0x18);
                goto L_214D3D8;
            }
            System.Array.Clear(MEM64(this.hostileMissiles + 0x10), 0, MEM32(this.hostileMissiles + 0x18));
            L_214D3D8:
            if (this.unitComponents == 0) {
                x0 = this.unitComponents;
                goto L_214D664;
            }
            t1 = UnityEngine.Component.get_transform(this.unitComponents);
            if (t1 == 0) {
                x0 = t1;
                goto L_214D664;
            }
            t2 = UnityEngine.Transform.get_position(t1);
            if (this.unitComponents == 0) {
                x0 = t2;
                goto L_214D664;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                f10 = f2;
                f11 = MEM32(this.unitComponents + 0x80);
                f8 = f0;
                f9 = f1;
                x0 = typeof(Pixelfactor.IP.Engine.EngineASX);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_214D430;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            f10 = f2;
            f11 = MEM32(this.unitComponents + 0x80);
            f8 = f0;
            f9 = f1;
            x0 = typeof(Pixelfactor.IP.Engine.EngineASX);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_214D430:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8));
                goto L_214D44C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(x0 + 0xB8));
            L_214D44C:
            if (*(0x3B07B16) != 0) goto L_214D46C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_214D46C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_214D480;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_214D480:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_214D664;
            t3 = UnityEngine.LayerMask.op_Implicit(MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2C0));
            t4 = UnityEngine.Physics.OverlapSphereNonAlloc(x20, t3, 2, 0, x4);
            if (this.unitComponents == 0) {
                x0 = t4;
                goto L_214D664;
            }
            if (MEM64(this.unitComponents + 0x188) == 0) {
                x0 = t4;
                goto L_214D664;
            }
            if (t4 < 1) goto L_214D640;
            x20 = t4;
            x21 = MEM64(MEM64(this.unitComponents + 0x188) + 0xA8);
            x25 = 0;
            x26 = &slot(methodof(UnityEngine.Component.GetComponent<Unit>()));
            x27 = &slot(typeof(UnityEngine.Object));
            x28 = &slot(methodof(System.Collections.Generic.List<Unit>.Add()));
            L_214D4F8:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_214D50C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_214D50C:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_214D664;
            if (x25 >= MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18)) goto L_214D668;
            if (MEM64((MEM64(MEM64(x0 + 0xB8)) + x25) + 0x20) == 0) {
                x0 = MEM64((MEM64(MEM64(x0 + 0xB8)) + x25) + 0x20);
                goto L_214D664;
            }
            t5 = UnityEngine.Component.GetComponent<object>(MEM64((MEM64(MEM64(x0 + 0xB8)) + x25) + 0x20));
            if (t5 == 0) {
                x0 = t5;
                goto L_214D664;
            }
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x22 = t5;
                x23 = MEM64(t5 + 0xA8);
                goto L_214D554;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x22 = t5;
            x23 = MEM64(t5 + 0xA8);
            L_214D554:
            t6 = UnityEngine.Object.op_Inequality(x23, x21);
            if ((t6 & 1) == 0) goto L_214D634;
            if (x21 == 0) {
                x0 = t6;
                goto L_214D664;
            }
            t7 = Pixelfactor.IP.Engine.Factions.Faction.IsHostileTo(x21, x22);
            if ((t7 & 1) == 0) goto L_214D634;
            t8 = Pixelfactor.IP.Engine.Unit.get_UnitType(x22);
            if (t8 == 0x80) goto L_214D5B0;
            if (MEM64(x21 + 0xA0) == 0) {
                x0 = MEM64(x21 + 0xA0);
                goto L_214D664;
            }
            t9 = Pixelfactor.IP.Engine.Factions.FactionIntel.IsUnitDiscovered(MEM64(x21 + 0xA0), x22, 0);
            if ((t9 & 1) == 0) goto L_214D634;
            L_214D5B0:
            t10 = Pixelfactor.IP.Engine.Unit.get_UnitType(x22);
            if (t10 != 0x80) goto L_214D5D0;
            if (this.hostileMissiles != 0) {
                x0 = this.hostileMissiles;
                goto L_214D5D8;
            }
            x0 = this.hostileMissiles;
            goto L_214D664;
            L_214D5D0:
            if (this.hostileTargets == 0) {
                x0 = this.hostileTargets;
                goto L_214D664;
            }
            x0 = this.hostileTargets;
            L_214D5D8:
            MEM32(x0 + 0x1C) = (MEM32(x0 + 0x1C) + 1);
            if (MEM64(x0 + 0x10) == 0) goto L_214D664;
            if (MEM64(x0 + 0x18) >= MEM32(MEM64(x0 + 0x10) + 0x18)) {
                x9 = MEM64(x28);
                goto L_214D620;
            }
            MEM32(x0 + 0x18) = (MEM64(x0 + 0x18) + 1);
            MEM64((MEM64(x0 + 0x10) + MEM64(x0 + 0x18)) + 0x20) = x22;
            IL2CPP_WRITE_BARRIER(((MEM64(x0 + 0x10) + MEM64(x0 + 0x18)) + 0x20), x22);
            goto L_214D634;
            L_214D620:
            System.Collections.Generic.List<object>.AddWithResize(x0, x22);
            L_214D634:
            if (x20 != (x25 + 1)) {
                x25 = (x25 + 1);
                goto L_214D4F8;
            }
            L_214D640:
            return;
            L_214D664:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_214D668:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x214D248 Offset: 0x214D248
        private bool CanStartSearch()
        {
            if ((*(0x3B0BF50) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_214D274;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BF50) = 1;
            L_214D274:
            if (this.unitComponents == 0) goto L_214D2FC;
            if (MEM64(this.unitComponents + 0x188) == 0) goto L_214D2FC;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this.unitComponents + 0x188) + 0xA8);
                goto L_214D2A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(this.unitComponents + 0x188) + 0xA8);
            L_214D2A0:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_214D2EC;
            if (this.unitComponents == 0) {
                x0 = t1;
                goto L_214D2FC;
            }
            if (MEM64(this.unitComponents + 0x188) == 0) {
                x0 = t1;
                goto L_214D2FC;
            }
            if (MEM64(MEM64(this.unitComponents + 0x188) + 0xA8) == 0) {
                x0 = t1;
                goto L_214D2FC;
            }
            if (MEM64(MEM64(MEM64(this.unitComponents + 0x188) + 0xA8) + 0xA0) == 0) {
                x0 = MEM64(MEM64(MEM64(this.unitComponents + 0x188) + 0xA8) + 0xA0);
                goto L_214D2FC;
            }
            return Pixelfactor.IP.Engine.Factions.FactionIntel.SectorHasRecentHostiles(MEM64(MEM64(MEM64(this.unitComponents + 0x188) + 0xA8) + 0xA0), MEM64(MEM64(this.unitComponents + 0x188) + 0x20), 0); // tail call
            L_214D2EC:
            return 0;
            L_214D2FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x214D66C Offset: 0x214D66C
        public void ClearTargets()
        {
            if ((*(0x3B0BF51) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_214D698;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.Clear()));
            *(0x3B0BF51) = 1;
            L_214D698:
            this.isSearchingForTargets = 0;
            if (this.hostileTargets == 0) goto L_214D6DC;
            MEM32(this.hostileTargets + 0x18) = 0;
            MEM32(this.hostileTargets + 0x1C) = (MEM32(this.hostileTargets + 0x1C) + 1);
            if (MEM32(this.hostileTargets + 0x18) < 1) goto L_214D6D0;
            System.Array.Clear(MEM64(this.hostileTargets + 0x10), 0, MEM32(this.hostileTargets + 0x18)); // tail call
            return;
            L_214D6D0:
            return;
            L_214D6DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x214D6E0 Offset: 0x214D6E0
        public List<Unit> get_HostileMissiles()
        {
            return this.hostileMissiles;
        }

        // RVA: 0x214D6E8 Offset: 0x214D6E8
        public List<Unit> get_HostileTargets()
        {
            return this.hostileTargets;
        }

        // RVA: 0x214D6F0 Offset: 0x214D6F0
        public bool get_HasHostileMissileTargets()
        {
            if ((*(0x3B0BF52) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_214D71C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.get_Count()));
            *(0x3B0BF52) = 1;
            L_214D71C:
            if (this.hostileMissiles == 0) goto L_214D73C;
            return (MEM32(this.hostileMissiles + 0x18) > 0 ? 1 : 0);
            L_214D73C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x214D740 Offset: 0x214D740
        public bool get_HasHostileTargets()
        {
            if ((*(0x3B0BF53) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_214D76C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.get_Count()));
            *(0x3B0BF53) = 1;
            L_214D76C:
            if (this.hostileTargets == 0) goto L_214D78C;
            return (MEM32(this.hostileTargets + 0x18) > 0 ? 1 : 0);
            L_214D78C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
