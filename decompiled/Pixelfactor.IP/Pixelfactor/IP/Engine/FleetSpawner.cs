// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1298
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class FleetSpawner : MonoBehaviour
    {
        // ---- Fields ----
        private const float spawnCheckFreq = 2;
        public bool AllowRespawnInActiveScene; // 0x18
        private EngineASX engine; // 0x20
        public Faction Faction; // 0x28
        public Unit HomeBaseUnit; // 0x30
        public Sector HomeSector; // 0x38
        public Fleet Prefab; // 0x40
        private bool hasInit; // 0x48
        public float InitialSpawnTimeRandomness; // 0x4C
        public int MaxUnitCount; // 0x50
        public float MaxTimeBeforeSpawn; // 0x54
        public int MinUnitCount; // 0x58
        public float MinTimeBeforeSpawn; // 0x5C
        public string NamePrefix; // 0x60
        private double nextSpawnCheck; // 0x68
        public double NextSpawnTime; // 0x70
        private List<FleetOrder> orders; // 0x78
        public List<Person> PilotPrefabs; // 0x80
        public bool RespawnWhenNoObjectives; // 0x88
        public bool RespawnWhenNoPilots; // 0x89
        private Sector sector; // 0x90
        public string ShipDesignation; // 0x98
        public string ShipName; // 0xA0
        public int SpawnCounter; // 0xA8
        public Unit SpawnDock; // 0xB0
        private Fleet spawnedGroup; // 0xB8
        public float SpawnTimeRandomness; // 0xC0
        public List<UnitClass> UnitClasses; // 0xC8

        // ---- Methods ----

        // RVA: 0x1FA56EC Offset: 0x1FA56EC
        public Fleet get_SpawnedGroup()
        {
            return this.spawnedGroup;
        }

        // RVA: 0x1FA56F4 Offset: 0x1FA56F4
        public void set_SpawnedGroup(Fleet value)
        {
            if ((*(0x3B0B134) & 1) != 0) {
                x1 = value;
                x19 = this;
                x20 = value;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1FA5730;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B134) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1FA5730:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = (this + 0xB8);
                x22 = this.spawnedGroup;
                goto L_1FA5748;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = (this + 0xB8);
            x22 = this.spawnedGroup;
            L_1FA5748:
            t1 = UnityEngine.Object.op_Inequality(x22, value);
            if ((t1 & 1) == 0) goto L_1FA5788;
            this.spawnedGroup = value;
            IL2CPP_WRITE_BARRIER(x21, value);
            Pixelfactor.IP.Engine.FleetSpawner.OnSpawnGroupChanged(this, this.spawnedGroup); // tail call
            return;
            L_1FA5788:
            return;
        }

        // RVA: 0x1FA599C Offset: 0x1FA599C
        public Sector get_Sector()
        {
            return this.sector;
        }

        // RVA: 0x1FA59A4 Offset: 0x1FA59A4
        public void set_Sector(Sector value)
        {
            this.sector = value;
            IL2CPP_WRITE_BARRIER((this + 0x90), value); // tail call
            return;
        }

        // RVA: 0x1FA59AC Offset: 0x1FA59AC
        public List<FleetOrder> get_Objectives()
        {
            return this.orders;
        }

        // RVA: 0x1FA59B4 Offset: 0x1FA59B4
        public void Init()
        {
            if ((*(0x3B0B135) & 1) != 0) {
                x19 = this;
                goto L_1FA59FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FleetSpawner>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B135) = 1;
            L_1FA59FC:
            if (this.hasInit != 0) goto L_1FA5B74;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FA5A1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FA5A1C:
            if (*(0x3B067FB) != 0) goto L_1FA5A3C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1FA5A3C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FA5A50;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FA5A50:
            this.engine = MEM64(MEM64(x0 + 0xB8) + 0x10);
            IL2CPP_WRITE_BARRIER((this + 0x20), MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM64((this + 0x20)) == 0) goto L_1FA5B84;
            if (MEM64(MEM64((this + 0x20)) + 0x468) == 0) {
                x0 = MEM64(MEM64((this + 0x20)) + 0x468);
                goto L_1FA5B84;
            }
            MEM32(MEM64(MEM64((this + 0x20)) + 0x468) + 0x1C) = (MEM32(MEM64(MEM64((this + 0x20)) + 0x468) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64((this + 0x20)) + 0x468) + 0x10) == 0) {
                x0 = MEM64(MEM64((this + 0x20)) + 0x468);
                goto L_1FA5B84;
            }
            if (MEM64(MEM64(MEM64((this + 0x20)) + 0x468) + 0x18) >= MEM32(MEM64(MEM64(MEM64((this + 0x20)) + 0x468) + 0x10) + 0x18)) {
                x0 = MEM64(MEM64((this + 0x20)) + 0x468);
                x9 = methodof(System.Collections.Generic.List<FleetSpawner>.Add());
                goto L_1FA5AC8;
            }
            MEM32(MEM64(MEM64((this + 0x20)) + 0x468) + 0x18) = (MEM64(MEM64(MEM64((this + 0x20)) + 0x468) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64((this + 0x20)) + 0x468) + 0x10) + MEM64(MEM64(MEM64((this + 0x20)) + 0x468) + 0x18)) + 0x20) = this;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64((this + 0x20)) + 0x468) + 0x10) + MEM64(MEM64(MEM64((this + 0x20)) + 0x468) + 0x18)) + 0x20), this);
            goto L_1FA5ADC;
            L_1FA5AC8:
            System.Collections.Generic.List<object>.AddWithResize(x0, this);
            L_1FA5ADC:
            this.hasInit = 1;
            Pixelfactor.IP.Engine.FleetSpawner.FindScene(this);
            Pixelfactor.IP.Engine.FleetSpawner.FindSpawnDock(this);
            Pixelfactor.IP.Engine.FleetSpawner.UpdateObjectives(this);
            if (this.engine == 0) goto L_1FA5B84;
            t1 = UnityEngine.Random.get_value();
            this.NextSpawnTime = (this.NextSpawnTime + (MEM64(this.engine + 0x600) + ((int)((t1 * this.InitialSpawnTimeRandomness)))));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.spawnedGroup;
                goto L_1FA5B48;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.spawnedGroup;
            L_1FA5B48:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1FA5B74;
            Pixelfactor.IP.Engine.FleetSpawner.OnSpawnGroupChanged(this, 0); // tail call
            return;
            L_1FA5B74:
            return;
            L_1FA5B84:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA5C48 Offset: 0x1FA5C48
        public void UpdateObjectives()
        {
            if ((*(0x3B0B136) & 1) != 0) {
                x20 = this;
                x21 = &slot(methodof(UnityEngine.Component.GetComponentsInChildren<FleetOrder>()));
                x23 = &slot(typeof(Pixelfactor.IP.Engine.FleetSpawner.<>c));
                goto L_1FA5CC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentsInChildren<FleetOrder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderBy<FleetOrder, string>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<FleetOrder, string>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FleetOrder>.AddRange()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.FleetSpawner.<>c.<UpdateObjectives>b__37_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.FleetSpawner.<>c));
            *(0x3B0B136) = 1;
            x21 = &slot(methodof(UnityEngine.Component.GetComponentsInChildren<FleetOrder>()));
            x23 = &slot(typeof(Pixelfactor.IP.Engine.FleetSpawner.<>c));
            L_1FA5CC4:
            t1 = UnityEngine.Component.GetComponentsInChildren<object>(this, 1);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x19 = this.orders;
                x20 = t1;
                x8 = MEM64(x23);
                goto L_1FA5CF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x19 = this.orders;
            x20 = t1;
            x8 = MEM64(x23);
            L_1FA5CF4:
            if (MEM64(MEM64(x8 + 0xB8) + 0x8) != 0) {
                x21 = MEM64(MEM64(x8 + 0xB8) + 0x8);
                goto L_1FA5D60;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<FleetOrder, string>));
                goto L_1FA5D1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x21 = &slot(typeof(System.Func<FleetOrder, string>));
            x8 = MEM64(x23);
            L_1FA5D1C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1FA5DA0;
            System.Func<object, object>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.Engine.FleetSpawner.<>c.<UpdateObjectives>b__37_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x8), x0);
            x21 = x0;
            L_1FA5D60:
            t2 = System.Linq.Enumerable.OrderBy<object, object>(x20, x21);
            if (x19 == 0) {
                x0 = t2;
                goto L_1FA5DA0;
            }
            System.Collections.Generic.List<object>.AddRange(x19, t2); // tail call
            return;
            L_1FA5DA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA5B88 Offset: 0x1FA5B88
        public void FindScene()
        {
            if ((*(0x3B0B137) & 1) != 0) {
                x19 = this;
                x20 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<Sector>()));
                goto L_1FA5BBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<Sector>()));
            *(0x3B0B137) = 1;
            x20 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<Sector>()));
            L_1FA5BBC:
            t1 = UnityEngine.Component.get_gameObject(this);
            t2 = Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<object>(t1);
            this.sector = t2;
            IL2CPP_WRITE_BARRIER((this + 0x90), t2); // tail call
            return;
        }

        // RVA: 0x1FA5BE8 Offset: 0x1FA5BE8
        public void FindSpawnDock()
        {
            if ((*(0x3B0B138) & 1) != 0) {
                x19 = this;
                x20 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<Unit>()));
                goto L_1FA5C1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<Unit>()));
            *(0x3B0B138) = 1;
            x20 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<Unit>()));
            L_1FA5C1C:
            t1 = UnityEngine.Component.get_gameObject(this);
            t2 = Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<object>(t1);
            this.SpawnDock = t2;
            IL2CPP_WRITE_BARRIER((this + 0xB0), t2); // tail call
            return;
        }

        // RVA: 0x1FA5DA4 Offset: 0x1FA5DA4
        public void Update()
        {
            if ((*(0x3B0B139) & 1) != 0) {
                x19 = this;
                goto L_1FA5DD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B139) = 1;
            L_1FA5DD0:
            if (this.hasInit == 0) goto L_1FA5E2C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.sector;
                goto L_1FA5DF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.sector;
            L_1FA5DF4:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1FA5E2C;
            if (this.sector == 0) {
                x0 = this.sector;
                goto L_1FA5E38;
            }
            t2 = Pixelfactor.IP.Engine.Sector.get_IsActive(this.sector);
            if ((t2 & 1) == 0) goto L_1FA5E2C;
            Pixelfactor.IP.Engine.FleetSpawner.Tick(this); // tail call
            return;
            L_1FA5E2C:
            return;
            L_1FA5E38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA5E3C Offset: 0x1FA5E3C
        public void Tick()
        {
            if ((*(0x3B0B13A) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FA5E7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B13A) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FA5E7C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FA5E90;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FA5E90:
            if (MEM8(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FA5FA4;
            if (this.hasInit == 0) goto L_1FA5FA4;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.sector;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1FA5EC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.sector;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1FA5EC0:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1FA5FA4;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.spawnedGroup;
                goto L_1FA5EE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.spawnedGroup;
            L_1FA5EE8:
            t2 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t2 & 1) == 0) goto L_1FA5FA4;
            t3 = UnityEngine.Time.get_time();
            if (this.nextSpawnCheck >= 0) goto L_1FA5FA4;
            t4 = UnityEngine.Time.get_time();
            this.nextSpawnCheck = ((int)((t4 + ?)));
            if (this.engine == 0) goto L_1FA5FB0;
            if (MEM64(this.engine + 0x600) <= this.NextSpawnTime) goto L_1FA5FA4;
            t5 = Pixelfactor.IP.Engine.FleetSpawner.CanSpawn(this);
            if ((t5 & 1) == 0) goto L_1FA5FA4;
            t6 = Pixelfactor.IP.Engine.FleetSpawner.SpawnGroup(this);
            Pixelfactor.IP.Engine.FleetSpawner.set_SpawnedGroup(this, t6);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.spawnedGroup;
                goto L_1FA5F78;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.spawnedGroup;
            L_1FA5F78:
            t7 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t7 & 1) == 0) goto L_1FA5FA4;
            Pixelfactor.IP.Engine.FleetSpawner.AddOrdersToFleet(this, this.spawnedGroup);
            this.SpawnCounter = (this.SpawnCounter + 1);
            L_1FA5FA4:
            return;
            L_1FA5FB0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA6380 Offset: 0x1FA6380
        private bool CanSpawnAtSpawnDock()
        {
            if (this.SpawnDock == 0) {
                x0 = this.SpawnDock;
                goto L_1FA6398;
            }
            return Pixelfactor.IP.Engine.Unit.get_IsDockable(this.SpawnDock); // tail call
            L_1FA6398:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA5FB4 Offset: 0x1FA5FB4
        public bool CanSpawn()
        {
            if ((*(0x3B0B13B) & 1) != 0) {
                x19 = this;
                goto L_1FA5FEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B13B) = 1;
            L_1FA5FEC:
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1FA61A0;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(this.engine);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FA61A0;
            }
            if (MEM8(t1 + 0x398) == 0) goto L_1FA60AC;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.SpawnDock;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1FA6024;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.SpawnDock;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1FA6024:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1FA604C;
            if (this.SpawnDock == 0) {
                x0 = this.SpawnDock;
                goto L_1FA61A0;
            }
            t3 = Pixelfactor.IP.Engine.Unit.get_IsDockable(this.SpawnDock);
            if ((t3 & 1) != 0) goto L_1FA60A4;
            L_1FA604C:
            if (this.sector == 0) {
                x0 = this.sector;
                goto L_1FA61A0;
            }
            t4 = Pixelfactor.IP.Engine.Sector.get_IsActive(this.sector);
            if ((t4 & 1) == 0) goto L_1FA60A4;
            if (this.AllowRespawnInActiveScene != 0) goto L_1FA60A4;
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1FA61A0;
            }
            t5 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(this.engine);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t5;
                goto L_1FA6090;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t5;
            L_1FA6090:
            t6 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t6 & 1) == 0) goto L_1FA60C8;
            L_1FA60A4:
            x0 = 1;
            goto L_1FA60B0;
            L_1FA60AC:
            x0 = 0;
            L_1FA60B0:
            return x0;
            L_1FA60C8:
            t7 = UnityEngine.Component.get_transform(this);
            if (t7 == 0) {
                x0 = t7;
                goto L_1FA61A0;
            }
            UnityEngine.Transform.get_position(t7);
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1FA61A0;
            }
            t8 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(this.engine);
            if (t8 == 0) {
                x0 = t8;
                goto L_1FA61A0;
            }
            t9 = UnityEngine.Component.get_transform(t8);
            if (t9 == 0) {
                x0 = t9;
                goto L_1FA61A0;
            }
            UnityEngine.Transform.get_position(t9);
            if (*(0x3B06710) != 0) {
                f10 = f2;
                f11 = f0;
                f12 = f1;
                f13 = f2;
                f8 = f0;
                f9 = f1;
                goto L_1FA6140;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06710) = 1;
            f10 = f2;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            f8 = f0;
            f9 = f1;
            L_1FA6140:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) goto L_1FA6158;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            L_1FA6158:
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1FA61A0;
            }
            t10 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(this.engine);
            if (t10 == 0) {
                x0 = t10;
                goto L_1FA61A0;
            }
            x0 = (sqrt((((f10 - f13) * (f10 - f13)) + (((f8 - f11) * (f8 - f11)) + ((f9 - f12) * (f9 - f12))))) > MEM32(t10 + 0x358) ? 1 : 0);
            goto L_1FA60B0;
            L_1FA61A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA61A4 Offset: 0x1FA61A4
        public Fleet SpawnGroup()
        {
            t1 = Pixelfactor.IP.Engine.FleetSpawner.CreateSpawnParams(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FA61B8;
            }
            return Pixelfactor.IP.Engine.FleetSpawn.SpawnGroupFromParams(t1); // tail call
            L_1FA61B8:
            return x0;
        }

        // RVA: 0x1FA61C0 Offset: 0x1FA61C0
        public void AddOrdersToFleet(Fleet group)
        {
            if ((*(0x3B0B13C) & 1) != 0) {
                x1 = group;
                x19 = group;
                x20 = this;
                goto L_1FA6230;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.GetComponent<FleetOrder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FleetOrder>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FleetOrder>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Object.Instantiate<GameObject>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B13C) = 1;
            L_1FA6230:
            if (this.orders == 0) {
                x0 = this.orders;
                goto L_1FA6360;
            }
            x0 = this.orders;
            x21 = 0;
            x22 = &slot(typeof(UnityEngine.Vector3));
            x25 = &slot(methodof(System.Collections.Generic.List<FleetOrder>.get_Item()));
            x26 = &slot(typeof(UnityEngine.Object));
            x27 = &slot(methodof(UnityEngine.Object.Instantiate<GameObject>()));
            x28 = &slot(methodof(UnityEngine.GameObject.GetComponent<FleetOrder>()));
            L_1FA6268:
            if (x21 >= MEM32(x0 + 0x18)) goto L_1FA6364;
            t1 = System.Collections.Generic.List<object>.get_Item(x0, x21);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FA6360;
            }
            t2 = UnityEngine.Component.get_gameObject(t1);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x23 = t2;
                goto L_1FA62A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x23 = t2;
            L_1FA62A4:
            t3 = UnityEngine.Object.Instantiate<object>(x23);
            if (t3 == 0) {
                x0 = t3;
                goto L_1FA6360;
            }
            t4 = UnityEngine.GameObject.get_transform(t3);
            if (group == 0) {
                x0 = t4;
                goto L_1FA6360;
            }
            t5 = UnityEngine.Component.get_transform(group);
            if (t4 == 0) {
                x0 = t5;
                goto L_1FA6360;
            }
            UnityEngine.Transform.SetParent(t4, t5);
            t6 = UnityEngine.GameObject.GetComponent<object>(t3);
            if (t6 == 0) {
                x0 = t6;
                goto L_1FA6360;
            }
            t7 = UnityEngine.Component.get_transform(t6);
            if (local_b66f != 0) {
                x0 = t7;
                x23 = t6;
                x24 = t7;
                goto L_1FA6320;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x22);
            local_b66f = 1;
            x23 = t6;
            x24 = t7;
            L_1FA6320:
            if (x24 == 0) goto L_1FA6360;
            UnityEngine.Transform.set_localPosition(x24, 0);
            Pixelfactor.IP.Engine.Fleet.EnqueueOrder(group, x23, 1);
            if (this.orders != 0) {
                x0 = this.orders;
                x21 = (x21 + 1);
                goto L_1FA6268;
            }
            x0 = this.orders;
            L_1FA6360:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FA6364:
            return;
        }

        // RVA: 0x1FA6728 Offset: 0x1FA6728
        public void SetNextSpawnTime()
        {
            if (this.engine == 0) {
                x0 = this;
                goto L_1FA6788;
            }
            t1 = UnityEngine.Random.get_value();
            t2 = UnityEngine.Random.Range(0, x1);
            this.NextSpawnTime = (MEM64(this.engine + 0x600) + ((int)(t2)));
            return;
            L_1FA6788:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA678C Offset: 0x1FA678C
        public void DestroySpawnedGroup()
        {
            if ((*(0x3B0B13D) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1FA67C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B13D) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1FA67C0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.spawnedGroup;
                goto L_1FA67D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.spawnedGroup;
            L_1FA67D4:
            t1 = UnityEngine.Object.op_Implicit(x20);
            if ((t1 & 1) == 0) goto L_1FA6838;
            Pixelfactor.IP.Engine.FleetSpawner.set_SpawnedGroup(this, 0);
            if (x20 == 0) goto L_1FA6844;
            Pixelfactor.IP.Engine.Fleet.DestroyPilotsAndShips(x20);
            t2 = UnityEngine.Component.get_gameObject(x20);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = t2;
                goto L_1FA6824;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = t2;
            L_1FA6824:
            UnityEngine.Object.Destroy(x19); // tail call
            return;
            L_1FA6838:
            return;
            L_1FA6844:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA6848 Offset: 0x1FA6848
        private void OnDestroy()
        {
            if ((*(0x3B0B13E) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1FA6888;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FleetSpawner>.Remove()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B13E) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1FA6888:
            Pixelfactor.IP.Engine.FleetSpawner.set_SpawnedGroup(this, 0);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.engine;
                goto L_1FA68A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.engine;
            L_1FA68A8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1FA68E8;
            if (this.engine == 0) {
                x0 = t1;
                goto L_1FA68F4;
            }
            if (MEM64(this.engine + 0x468) == 0) {
                x0 = MEM64(this.engine + 0x468);
                goto L_1FA68F4;
            }
            return System.Collections.Generic.List<object>.Remove(MEM64(this.engine + 0x468), this); // tail call
            L_1FA68E8:
            return;
            L_1FA68F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA639C Offset: 0x1FA639C
        private FleetSpawnParams CreateSpawnParams()
        {
            if ((*(0x3B0B13F) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1FA6470;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<Person>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<UnitClass>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.FleetSpawnParams));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.FleetSpawnShipParams));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FleetSpawnShipParams>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FleetSpawnShipParams>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitClass>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<FleetSpawnShipParams>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("{0}: AIGroupSpawner has unit zero count" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("{0}: AIGroupSpawner has no group prefab set" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("{0}: AIGroupSpawner has no unit prefabs set" /* string literal */);
            *(0x3B0B13F) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1FA6470:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.Prefab;
                goto L_1FA6484;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.Prefab;
            L_1FA6484:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x21 = &slot(typeof(UnityEngine.Debug));
                goto L_1FA66A8;
            }
            if (this.UnitClasses == 0) {
                x0 = t1;
                goto L_1FA6724;
            }
            if (MEM32(this.UnitClasses + 0x18) < 1) {
                x21 = &slot(typeof(UnityEngine.Debug));
                goto L_1FA66B4;
            }
            t2 = UnityEngine.Random.Range(this.MinUnitCount, (this.MaxUnitCount + 1));
            if (t2 < 1) {
                x21 = &slot(typeof(UnityEngine.Debug));
                goto L_1FA66C0;
            }
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.FleetSpawnParams));
            if (x0 == 0) goto L_1FA6724;
            Pixelfactor.IP.Engine.FleetSpawnParams.ctor(x0);
            MEM64(x0 + 0x58) = this.sector;
            IL2CPP_WRITE_BARRIER((x0 + 0x58), this.sector);
            t3 = UnityEngine.Component.get_transform(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_1FA6724;
            }
            t4 = UnityEngine.Transform.get_position(t3);
            if (this.sector == 0) {
                x0 = t4;
                goto L_1FA6724;
            }
            Pixelfactor.IP.Engine.Sector.ToLocalPosition(this.sector, 0);
            MEM64(x0 + 0x48) = f0;
            MEM64(x0 + 0x50) = f1;
            MEM32(x0 + 0x50) = f2;
            MEM64(x0 + 0x18) = this.Prefab;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), this.Prefab);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<FleetSpawnShipParams>));
            if (x0 == 0) goto L_1FA6724;
            System.Collections.Generic.List<object>.ctor(x0);
            MEM64(x0 + 0x38) = x0;
            IL2CPP_WRITE_BARRIER((x0 + 0x38), x0);
            MEM64(x0 + 0x20) = this.HomeBaseUnit;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), this.HomeBaseUnit);
            MEM64(x0 + 0x28) = this.HomeSector;
            IL2CPP_WRITE_BARRIER((x0 + 0x28), this.HomeSector);
            MEM64(x0 + 0x10) = this.Faction;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), this.Faction);
            MEM64(x0 + 0x40) = this.SpawnDock;
            IL2CPP_WRITE_BARRIER((x0 + 0x40), this.SpawnDock);
            x20 = t2;
            x21 = x0;
            x22 = (x0 + 0x38);
            x24 = &slot(typeof(Pixelfactor.IP.Engine.FleetSpawnShipParams));
            x25 = &slot(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<Person>()));
            x26 = &slot(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<UnitClass>()));
            x27 = &slot(methodof(System.Collections.Generic.List<FleetSpawnShipParams>.Add()));
            x28 = 1;
            L_1FA65E4:
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_1FA6724;
            MEM8(x0 + 0x28) = x28;
            System.Object.ctor(x0);
            t5 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(this.PilotPrefabs);
            MEM64(x0 + 0x10) = t5;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t5);
            t6 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(this.UnitClasses);
            MEM64(x0 + 0x20) = t6;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), t6);
            if (MEM64(x22) == 0) {
                x0 = MEM64(x22);
                goto L_1FA6724;
            }
            MEM32(MEM64(x22) + 0x1C) = (MEM32(MEM64(x22) + 0x1C) + 1);
            if (MEM64(MEM64(x22) + 0x10) == 0) {
                x0 = MEM64(x22);
                goto L_1FA6724;
            }
            if (MEM64(MEM64(x22) + 0x18) >= MEM32(MEM64(MEM64(x22) + 0x10) + 0x18)) {
                x0 = MEM64(x22);
                x23 = x0;
                x9 = MEM64(x27);
                goto L_1FA6688;
            }
            MEM32(MEM64(x22) + 0x18) = (MEM64(MEM64(x22) + 0x18) + 1);
            MEM64((MEM64(MEM64(x22) + 0x10) + MEM64(MEM64(x22) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x22) + 0x10) + MEM64(MEM64(x22) + 0x18)) + 0x20), x0);
            goto L_1FA669C;
            L_1FA6688:
            System.Collections.Generic.List<object>.AddWithResize(x0, x23);
            L_1FA669C:
            if (MEM64(MEM64(x22) + 0x18) != MEM32(MEM64(MEM64(x22) + 0x10) + 0x18)) {
                x20 = (x20 - 1);
                goto L_1FA65E4;
            }
            goto L_1FA6704;
            L_1FA66A8:
            x8 = &slot("{0}: AIGroupSpawner has no group prefab set" /* string literal */);
            goto L_1FA66C8;
            L_1FA66B4:
            x8 = &slot("{0}: AIGroupSpawner has no unit prefabs set" /* string literal */);
            goto L_1FA66C8;
            L_1FA66C0:
            x8 = &slot("{0}: AIGroupSpawner has unit zero count" /* string literal */);
            L_1FA66C8:
            t7 = System.String.Format(MEM64(x8), this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t7;
                goto L_1FA66F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t7;
            L_1FA66F0:
            UnityEngine.Debug.LogWarning(x20, this);
            x21 = 0;
            L_1FA6704:
            return x21;
            L_1FA6724:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA5798 Offset: 0x1FA5798
        private void OnSpawnGroupChanged(Fleet oldGroup)
        {
            if ((*(0x3B0B140) & 1) != 0) {
                x1 = oldGroup;
                x19 = this;
                x20 = oldGroup;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1FA580C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleet.AllObjectivesRemovedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleet.AllPilotsRemovedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.FleetSpawner.spawnedGroup_AllObjectivesRemoved()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.FleetSpawner.spawnedGroup_AllPilotsRemoved()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B140) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1FA580C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1FA581C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1FA581C:
            t1 = UnityEngine.Object.op_Inequality(oldGroup, 0);
            if ((t1 & 1) == 0) {
                x23 = &slot(methodof(Pixelfactor.IP.Engine.FleetSpawner.spawnedGroup_AllPilotsRemoved()));
                x24 = &slot(typeof(Pixelfactor.IP.Engine.Fleet.AllPilotsRemovedHandler));
                x25 = &slot(methodof(Pixelfactor.IP.Engine.FleetSpawner.spawnedGroup_AllObjectivesRemoved()));
                x26 = &slot(typeof(Pixelfactor.IP.Engine.Fleet.AllObjectivesRemovedHandler));
                goto L_1FA58AC;
            }
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.Fleet.AllObjectivesRemovedHandler));
            if (x0 == 0) goto L_1FA5998;
            Pixelfactor.IP.Engine.Fleet.AllObjectivesRemovedHandler.ctor(x0, this, methodof(Pixelfactor.IP.Engine.FleetSpawner.spawnedGroup_AllObjectivesRemoved()));
            if (oldGroup == 0) goto L_1FA5998;
            Pixelfactor.IP.Engine.Fleet.remove_AllObjectivesRemoved(oldGroup, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.Fleet.AllPilotsRemovedHandler));
            if (x0 == 0) goto L_1FA5998;
            Pixelfactor.IP.Engine.Fleet.AllPilotsRemovedHandler.ctor(x0, this, methodof(Pixelfactor.IP.Engine.FleetSpawner.spawnedGroup_AllPilotsRemoved()));
            Pixelfactor.IP.Engine.Fleet.remove_AllPilotsRemoved(oldGroup, x0);
            x23 = &slot(methodof(Pixelfactor.IP.Engine.FleetSpawner.spawnedGroup_AllPilotsRemoved()));
            x24 = &slot(typeof(Pixelfactor.IP.Engine.Fleet.AllPilotsRemovedHandler));
            x25 = &slot(methodof(Pixelfactor.IP.Engine.FleetSpawner.spawnedGroup_AllObjectivesRemoved()));
            x26 = &slot(typeof(Pixelfactor.IP.Engine.Fleet.AllObjectivesRemovedHandler));
            L_1FA58AC:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.spawnedGroup;
                goto L_1FA58C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.spawnedGroup;
            L_1FA58C0:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1FA593C;
            il2cpp_helper_0xB0EBB0(MEM64(x26));
            if (x0 == 0) goto L_1FA5998;
            Pixelfactor.IP.Engine.Fleet.AllObjectivesRemovedHandler.ctor(x0, this, MEM64(x25));
            if (this.spawnedGroup == 0) goto L_1FA5998;
            Pixelfactor.IP.Engine.Fleet.add_AllObjectivesRemoved(this.spawnedGroup, x0);
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_1FA5998;
            Pixelfactor.IP.Engine.Fleet.AllPilotsRemovedHandler.ctor(x0, this, MEM64(x23));
            if (this.spawnedGroup == 0) goto L_1FA5998;
            Pixelfactor.IP.Engine.Fleet.add_AllPilotsRemoved(this.spawnedGroup, x0);
            L_1FA593C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.spawnedGroup;
                goto L_1FA5950;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.spawnedGroup;
            L_1FA5950:
            t3 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t3 & 1) == 0) goto L_1FA5980;
            Pixelfactor.IP.Engine.FleetSpawner.SetNextSpawnTime(this); // tail call
            return;
            L_1FA5980:
            return;
            L_1FA5998:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA69D0 Offset: 0x1FA69D0
        private void spawnedGroup_AllPilotsRemoved(Fleet sender)
        {
            if ((*(0x3B0B141) & 1) != 0) {
                x19 = this;
                goto L_1FA6A08;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT("Destroying group \"{0}\" because no pilots left" /* string literal */);
            *(0x3B0B141) = 1;
            L_1FA6A08:
            if (this.RespawnWhenNoPilots == 0) goto L_1FA6A68;
            t1 = System.String.Format("Destroying group \"{0}\" because no pilots left" /* string literal */, this.spawnedGroup);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = t1;
                goto L_1FA6A48;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = t1;
            L_1FA6A48:
            UnityEngine.Debug.LogWarning(x20, this);
            Pixelfactor.IP.Engine.FleetSpawner.DestroySpawnedGroup(this); // tail call
            return;
            L_1FA6A68:
            return;
        }

        // RVA: 0x1FA6A74 Offset: 0x1FA6A74
        private void spawnedGroup_AllObjectivesRemoved(Fleet sender)
        {
            if ((*(0x3B0B142) & 1) != 0) {
                x19 = this;
                goto L_1FA6AAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT("Destroying group \"{0}\" because no objectives left" /* string literal */);
            *(0x3B0B142) = 1;
            L_1FA6AAC:
            if (this.RespawnWhenNoObjectives == 0) goto L_1FA6B0C;
            t1 = System.String.Format("Destroying group \"{0}\" because no objectives left" /* string literal */, this.spawnedGroup);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = t1;
                goto L_1FA6AEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = t1;
            L_1FA6AEC:
            UnityEngine.Debug.LogWarning(x20, this);
            Pixelfactor.IP.Engine.FleetSpawner.DestroySpawnedGroup(this); // tail call
            return;
            L_1FA6B0C:
            return;
        }

        // RVA: 0x1FA6B18 Offset: 0x1FA6B18
        public void .ctor()
        {
            if ((*(0x3B0B143) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(System.Collections.Generic.List<FleetOrder>));
                goto L_1FA6B8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Person>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitClass>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FleetOrder>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<FleetOrder>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Person>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<UnitClass>));
            *(0x3B0B143) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<FleetOrder>));
            L_1FA6B8C:
            this.MaxUnitCount = 0x42f0;
            this.MinUnitCount = 0x4270;
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1FA6C74;
            System.Collections.Generic.List<object>.ctor(x0, 4);
            this.orders = x0;
            IL2CPP_WRITE_BARRIER((this + 0x78), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<Person>));
            if (x0 == 0) goto L_1FA6C74;
            System.Collections.Generic.List<object>.ctor(x0);
            this.PilotPrefabs = x0;
            IL2CPP_WRITE_BARRIER((this + 0x80), x0);
            MEM16((this + 0x80) + 0x8) = 0x101;
            MEM32((this + 0x80) + 0x40) = 0x42f00000;
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<UnitClass>));
            if (x0 == 0) goto L_1FA6C74;
            System.Collections.Generic.List<object>.ctor(x0, 3);
            this.UnitClasses = x0;
            IL2CPP_WRITE_BARRIER((this + 0xC8), x0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_1FA6C74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
