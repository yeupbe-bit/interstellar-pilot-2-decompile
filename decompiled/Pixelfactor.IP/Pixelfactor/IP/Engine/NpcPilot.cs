// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1329
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class NpcPilot : UnitController
    {
        // ---- Fields ----
        private const float automationThresholdDistance = 800;
        private Unit currentUnit; // 0x18
        private UnitComponentHolder currentUnitComponents; // 0x20
        private float nearestHostileTargetDistance; // 0x28
        private NpcPilotTargetter targetter; // 0x30
        private NpcTargetScanner targetScanner; // 0x38
        private float nextAvoidMineCheckTime; // 0x40
        public bool DestroyWhenNotPilotting; // 0x44
        public bool DestroyWhenNoUnit; // 0x45
        public EngineASX Engine; // 0x48
        private bool hasInit; // 0x50
        private float lastTimeBetweenUpdates; // 0x54
        private Person person; // 0x58
        private float lastCombatNavpointDistanceCheck; // 0x60
        private bool hasStaticUnit; // 0x64
        private int nextTurretAutoLoadIndex; // 0x68
        private const float MoveThrottleRate = 0.5;
        private AICombatNavigator combatNavigator; // 0x70
        private HashSet<int> compatibleAmmoTypes; // 0x78
        private float lastCachedCompatibleAmmoTypes; // 0x80
        private const float maxAgeOfCachedCompatibleAmmoTypes = 20;
        private NpcCargoCollector cargoCollector; // 0x88
        private float componentUseCooldownTime; // 0x90
        private const float pointDefenseDeployMinCooldown = 0.5;
        private const float pointDefenseDeployMaxCooldown = 1;
        private const float LowCapacitorThreshold = 0.15;
        private const float LowCapacitorMinRecharge = 0.25;
        private const float LowCapacitorMaxRecharge = 0.5;
        public const float DragMultiplier = 6;
        private const float minTimeBeforeSelectTarget = 3;
        private const float minMissileAvoidCheckInterval = 0.25;
        private const float maxMissileAvoidCheckInterval = 2;
        private Fleet fleet; // 0x98
        public bool AllowUseCloak; // 0xA0
        private bool angularArrive; // 0xA1
        private float avoidDistance; // 0xA4
        private GameObject avoidTarget; // 0xA8
        private float avoidTimeout; // 0xB0
        private NpcPilot.AIAvoidType avoidType; // 0xB4
        private NpcPilot.AIControllerCombatMode combatMode; // 0xB8
        private Unit combatTarget; // 0xC0
        private Faction combatTargetFaction; // 0xC8
        private bool combatTargetIsPriority; // 0xD0
        private Rigidbody combatTargetRigidBody; // 0xD8
        private NpcPilotSettings pilotSettings; // 0xE0
        private float countermeasureDeployNextCheckTime; // 0xE8
        private float desiredAngleY; // 0xEC
        private float desiredBearing; // 0xF0
        private float dockCoolDownTime; // 0xF4
        private float lowCapacitorCooldownCharge; // 0xF8
        public Vector3 FormationPosition; // 0xFC
        private float lastCombatTargetDistance; // 0x108
        private Vector3 lastKnownCombatTargetSectorPosition; // 0x10C
        private float lowCapacitorCooldownTime; // 0x118
        private float lastNavPointDistance; // 0x11C
        private bool lowCapacitorCooldownActive; // 0x120
        private List<ProjectileTurretComponent> mineDropperTurrets; // 0x128
        private bool movingToFormation; // 0x130
        private NpcPilotNavpoint targetNavpoint; // 0x134
        private NpcPilotNavpointType targetNavpointType; // 0x14C
        private float lastPathfindTime; // 0x150
        private bool isNavpointFromPathfind; // 0x154
        private List<Vector3> pathfindResult; // 0x158
        private float nearestNonHostileTargetDistance; // 0x160
        private float newDesiredTurn; // 0x164
        private float nextAutoLoadTurretTime; // 0x168
        private float nextMissileAvoidUpdate; // 0x16C
        private float nextMineSolutionCalc; // 0x170
        private float nextCombatTargetSearch; // 0x174
        private float pointDefenseDeployNextCheck; // 0x178
        private Missile avoidingMissile; // 0x180
        private int combatFiringCurrentCheckIndex; // 0x188
        private float nextCheckTurretTime; // 0x18C

        // ---- Methods ----

        // RVA: 0x1FAE890 Offset: 0x1FAE890
        internal void OnPilotStatusChanged(bool isPilot)
        {
            if ((isPilot & 1) == 0) goto L_1FAE898;
            Pixelfactor.IP.Engine.NpcPilot.SetupUnitForNpcPilotting(this); // tail call
            return;
            L_1FAE898:
            return;
        }

        // RVA: 0x1FAEA70 Offset: 0x1FAEA70
        internal void OnPilotStatusChanging(UnitComponentHolder ship)
        {
            if ((*(0x3B0B18D) & 1) != 0) {
                x1 = ship;
                x19 = ship;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1FAEAA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B18D) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1FAEAA4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1FAEAB4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1FAEAB4:
            t1 = UnityEngine.Object.op_Inequality(ship, 0);
            if ((t1 & 1) == 0) goto L_1FAEAF4;
            if (ship == 0) {
                x0 = t1;
                goto L_1FAEB00;
            }
            if (MEM64(ship + 0x1A0) == 0) goto L_1FAEADC;
            MEM32(MEM64(ship + 0x1A0) + 0x10) = 2;
            L_1FAEADC:
            Pixelfactor.IP.Engine.UnitComponentHolder.SetConventionalTurretsAutoFire(ship, 0); // tail call
            return;
            L_1FAEAF4:
            return;
            L_1FAEB00:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA53A8 Offset: 0x1FA53A8
        public void Init()
        {
            if ((*(0x3B0B18E) & 1) != 0) {
                x19 = this;
                goto L_1FA53FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Person>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Npcs.NpcPilotTargetter));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B18E) = 1;
            L_1FA53FC:
            if (this.hasInit == 0) goto L_1FA5414;
            return;
            L_1FA5414:
            this.hasInit = 1;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.Npcs.NpcPilotTargetter));
            if (x0 == 0) goto L_1FA5528;
            Pixelfactor.IP.Engine.Npcs.NpcPilotTargetter.ctor(x0, this);
            this.targetter = x0;
            IL2CPP_WRITE_BARRIER((this + 0x30), x0);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64((this + 0x30) + 0x28);
                goto L_1FA5470;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64((this + 0x30) + 0x28);
            L_1FA5470:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FA54AC;
            }
            t2 = UnityEngine.Component.GetComponent<object>(this);
            Pixelfactor.IP.Engine.NpcPilot.set_Person(this, t2);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FA54AC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1FA54BC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1FA54BC:
            if (*(0x3B067FB) != 0) goto L_1FA54DC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1FA54DC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1FA54F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1FA54F0:
            this.Engine = MEM64(MEM64(x0 + 0xB8) + 0x10);
            IL2CPP_WRITE_BARRIER((this + 0x48), MEM64(MEM64(x0 + 0xB8) + 0x10));
            Pixelfactor.IP.Engine.NpcPilot.FindOrCreateControllerProfile(this);
            Pixelfactor.IP.Engine.NpcPilot.FindUnit(this);
            Pixelfactor.IP.Engine.NpcPilot.onInit(this); // tail call
            return;
            L_1FA5528:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FAEE14 Offset: 0x1FAEE14
        private void controlledUnit_SceneChanged(Unit sender, Sector oldScene)
        {
        }

        // RVA: 0x1FAEE58 Offset: 0x1FAEE58
        public Unit get_CurrentUnit()
        {
            return this.currentUnit;
        }

        // RVA: 0x1FAEE60 Offset: 0x1FAEE60
        public void set_CurrentUnit(Unit value)
        {
            if ((*(0x3B0B18F) & 1) != 0) {
                x1 = value;
                x19 = this;
                x20 = value;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1FAEE9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B18F) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1FAEE9C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.currentUnit;
                goto L_1FAEEB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.currentUnit;
            L_1FAEEB0:
            t1 = UnityEngine.Object.op_Inequality(value, x21);
            if ((t1 & 1) == 0) goto L_1FAEF70;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1FAEED4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1FAEED4:
            t2 = UnityEngine.Object.op_Inequality(value, 0);
            if ((t2 & 1) == 0) goto L_1FAEF0C;
            if (value == 0) {
                x0 = t2;
                goto L_1FAEF80;
            }
            if (MEM64(value + 0x88) == 0) {
                x0 = MEM64(value + 0x88);
                goto L_1FAEF80;
            }
            L_1FAEEF8:
            Pixelfactor.IP.Engine.UnitComponentHolder.set_PilotPerson(MEM64(value + 0x88), this.person); // tail call
            return;
            L_1FAEF0C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.currentUnitComponents;
                goto L_1FAEF20;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.currentUnitComponents;
            L_1FAEF20:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1FAEF70;
            if (x20 == 0) {
                x0 = t3;
                goto L_1FAEF80;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = this.person;
                x21 = MEM64(x20 + 0x140);
                goto L_1FAEF50;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = this.person;
            x21 = MEM64(x20 + 0x140);
            L_1FAEF50:
            t4 = UnityEngine.Object.op_Equality(x21, x19);
            if ((t4 & 1) == 0) goto L_1FAEF70;
            goto L_1FAEEF8;
            L_1FAEF70:
            return;
            L_1FAEF80:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FAEF84 Offset: 0x1FAEF84
        public float get_LastTimeBetweenUpates()
        {
            return this;
        }

        // RVA: 0x1FAEF8C Offset: 0x1FAEF8C
        public Fleet get_Fleet()
        {
            return this.fleet;
        }

        // RVA: 0x1FA55C8 Offset: 0x1FA55C8
        public void set_Fleet(Fleet value)
        {
            if ((*(0x3B0B190) & 1) != 0) {
                x1 = value;
                x19 = value;
                x20 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1FA5604;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B190) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1FA5604:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = this.fleet;
                goto L_1FA5618;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = this.fleet;
            L_1FA5618:
            t1 = UnityEngine.Object.op_Inequality(x21, value);
            if ((t1 & 1) == 0) goto L_1FA5644;
            Pixelfactor.IP.Engine.NpcPilot.SetFleet(this, value); // tail call
            return;
            L_1FA5644:
            return;
        }

        // RVA: 0x1FAF0F0 Offset: 0x1FAF0F0
        public bool get_IsFleetLeader()
        {
            if ((*(0x3B0B191) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1FAF124;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B191) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1FAF124:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.fleet;
                goto L_1FAF138;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.fleet;
            L_1FAF138:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1FAF180;
            if (this.fleet == 0) {
                x0 = t1;
                goto L_1FAF190;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this.fleet + 0x168);
                goto L_1FAF168;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this.fleet + 0x168);
            L_1FAF168:
            return UnityEngine.Object.op_Equality(this, x20); // tail call
            L_1FAF180:
            return 0;
            L_1FAF190:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FAF194 Offset: 0x1FAF194
        public bool get_HasCombatTargetOrGroupInCombat()
        {
            if ((*(0x3B0B192) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1FAF1C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B192) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1FAF1C8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.combatTarget;
                goto L_1FAF1DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.combatTarget;
            L_1FAF1DC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1FAF1F8;
            x0 = 1;
            goto L_1FAF23C;
            L_1FAF1F8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.fleet;
                goto L_1FAF20C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.fleet;
            L_1FAF20C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1FAF238;
            if (this.fleet == 0) {
                x0 = t2;
                goto L_1FAF248;
            }
            x0 = (MEM8(this.fleet + 0x160) != 0 ? 1 : 0);
            goto L_1FAF23C;
            L_1FAF238:
            x0 = 0;
            L_1FAF23C:
            return x0;
            L_1FAF248:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FAF24C Offset: 0x1FAF24C
        public float get_LastCombatTargetDistance()
        {
            return this;
        }

        // RVA: 0x1FAF254 Offset: 0x1FAF254
        public Vector3 get_LastKnownCombatTargetSectorPosition()
        {
            return this;
        }

        // RVA: 0x1FAF264 Offset: 0x1FAF264
        public Unit get_CombatTarget()
        {
            return this.combatTarget;
        }

        // RVA: 0x1FAF26C Offset: 0x1FAF26C
        private void set_CombatTarget(Unit value)
        {
            if ((*(0x3B0B193) & 1) != 0) {
                x1 = value;
                x19 = this;
                x23 = value;
                x25 = &slot(typeof(UnityEngine.Object));
                goto L_1FAF2EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.DestructableUnit.DamagedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.NpcPilot.CombatTargetDamaged()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("NULL" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("{0}: Changed combat target from {1} to {2}" /* string literal */);
            *(0x3B0B193) = 1;
            x25 = &slot(typeof(UnityEngine.Object));
            L_1FAF2EC:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x20 = (this + 0xC0);
                x21 = this.combatTarget;
                goto L_1FAF304;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x20 = (this + 0xC0);
            x21 = this.combatTarget;
            L_1FAF304:
            t1 = UnityEngine.Object.op_Inequality(x21, value);
            if ((t1 & 1) == 0) goto L_1FAF5F0;
            this.combatTargetRigidBody = 0;
            IL2CPP_WRITE_BARRIER((this + 0xD8), 0);
            MEM64((this + 0xD8) - 0x18) = value;
            IL2CPP_WRITE_BARRIER(x20, value);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = MEM64((this + 0xD8) - 0x18);
                x22 = (this + 0xD8);
                goto L_1FAF350;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = MEM64((this + 0xD8) - 0x18);
            x22 = (this + 0xD8);
            L_1FAF350:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) {
                x26 = &slot(methodof(Pixelfactor.IP.Engine.NpcPilot.CombatTargetDamaged()));
                x27 = &slot(typeof(Pixelfactor.IP.Engine.DestructableUnit.DamagedHandler));
                goto L_1FAF3D8;
            }
            if (x21 == 0) {
                x0 = t2;
                goto L_1FAF6A4;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x23 = MEM64(x21 + 0x90);
                x26 = &slot(methodof(Pixelfactor.IP.Engine.NpcPilot.CombatTargetDamaged()));
                x27 = &slot(typeof(Pixelfactor.IP.Engine.DestructableUnit.DamagedHandler));
                goto L_1FAF38C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x23 = MEM64(x21 + 0x90);
            x26 = &slot(methodof(Pixelfactor.IP.Engine.NpcPilot.CombatTargetDamaged()));
            x27 = &slot(typeof(Pixelfactor.IP.Engine.DestructableUnit.DamagedHandler));
            L_1FAF38C:
            t3 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t3 & 1) == 0) goto L_1FAF3D8;
            il2cpp_helper_0xB0EBB0(MEM64(x27));
            if (x0 == 0) goto L_1FAF6A4;
            Pixelfactor.IP.Engine.DestructableUnit.DamagedHandler.ctor(x0, this, MEM64(x26));
            if (MEM64(x21 + 0x90) == 0) goto L_1FAF6A4;
            Pixelfactor.IP.Engine.DestructableUnit.remove_Damaged(MEM64(x21 + 0x90), x0);
            L_1FAF3D8:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x23 = this.currentUnit;
                goto L_1FAF3EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x23 = this.currentUnit;
            L_1FAF3EC:
            t4 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t4 & 1) == 0) goto L_1FAF408;
            Pixelfactor.IP.Engine.NpcPilot.SetRestrictedWeaponsFireTime(this);
            L_1FAF408:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x23 = MEM64(x20);
                goto L_1FAF41C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x23 = MEM64(x20);
            L_1FAF41C:
            t5 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t5 & 1) == 0) goto L_1FAF56C;
            if (MEM64(x20) == 0) {
                x0 = t5;
                goto L_1FAF6A4;
            }
            this.combatTargetFaction = MEM64(MEM64(x20) + 0xA8);
            IL2CPP_WRITE_BARRIER((this + 0xC8), MEM64(MEM64(x20) + 0xA8));
            if (MEM64((this + 0xC8) - 0x8) == 0) goto L_1FAF6A4;
            il2cpp_helper_0xB0EBB0(MEM64(x27));
            if (x0 == 0) goto L_1FAF6A4;
            Pixelfactor.IP.Engine.DestructableUnit.DamagedHandler.ctor(x0, this, MEM64(x26));
            if (MEM64(MEM64((this + 0xC8) - 0x8) + 0x90) == 0) goto L_1FAF6A4;
            Pixelfactor.IP.Engine.DestructableUnit.add_Damaged(MEM64(MEM64((this + 0xC8) - 0x8) + 0x90), x0);
            Pixelfactor.IP.Engine.NpcPilot.UpdateCombatTargetDist(this);
            if (this.combatTarget == 0) goto L_1FAF6A4;
            this.combatTargetRigidBody = MEM64(this.combatTarget + 0xC0);
            IL2CPP_WRITE_BARRIER(x22, MEM64(this.combatTarget + 0xC0));
            Pixelfactor.IP.Engine.NpcPilot.UpdateLastKnownCombatTargetPosition(this);
            Pixelfactor.IP.Engine.NpcPilot.CreateCombatNavigatorIfNull(this);
            if (this.combatNavigator == 0) goto L_1FAF6A4;
            t6 = UnityEngine.Time.get_time();
            MEM32(this.combatNavigator + 0x1C) = t6;
            Pixelfactor.IP.Engine.AICombatNavigator.CompileTurretStats(this.combatNavigator);
            if (this.Engine == 0) goto L_1FAF6A4;
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x22 = MEM64(this.Engine + 0x4B0);
                goto L_1FAF4F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x22 = MEM64(this.Engine + 0x4B0);
            L_1FAF4F4:
            t7 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t7 & 1) == 0) goto L_1FAF57C;
            if (this.Engine == 0) {
                x0 = this.Engine;
                goto L_1FAF6A4;
            }
            t8 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(this.Engine);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x22 = this.combatTarget;
                x23 = t8;
                goto L_1FAF534;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x22 = this.combatTarget;
            x23 = t8;
            L_1FAF534:
            t9 = UnityEngine.Object.op_Equality(x22, x23);
            if ((t9 & 1) == 0) goto L_1FAF57C;
            if (this.Engine == 0) {
                x0 = t9;
                goto L_1FAF6A4;
            }
            if (MEM64(this.Engine + 0x4B0) == 0) {
                x0 = t9;
                goto L_1FAF6A4;
            }
            if (MEM64(MEM64(this.Engine + 0x4B0) + 0x48) == 0) {
                x0 = MEM64(MEM64(this.Engine + 0x4B0) + 0x48);
                goto L_1FAF6A4;
            }
            Pixelfactor.IP.Engine.Person.get_IsPilot(MEM64(MEM64(this.Engine + 0x4B0) + 0x48));
            goto L_1FAF57C;
            L_1FAF56C:
            this.combatTargetFaction = 0;
            IL2CPP_WRITE_BARRIER((this + 0xC8), 0);
            L_1FAF57C:
            if (MEM32(typeof(Pixelfactor.IP.LogWrapper) + 0xE0) != 0) {
                x24 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_1FAF594;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.LogWrapper));
            x24 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_1FAF594:
            t10 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t10 & 1) == 0) goto L_1FAF5F0;
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x22 = &slot("{0}: Changed combat target from {1} to {2}" /* string literal */);
                goto L_1FAF5B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x22 = &slot("{0}: Changed combat target from {1} to {2}" /* string literal */);
            L_1FAF5B8:
            t11 = UnityEngine.Object.op_Implicit(x21);
            if ((t11 & 1) == 0) {
                x22 = MEM64(x22);
                x26 = &slot("NULL" /* string literal */);
                goto L_1FAF608;
            }
            if (x21 == 0) {
                x0 = t11;
                goto L_1FAF6A4;
            }
            t12 = INDIRECT_CALL(MEM64(MEM64(x21) + 0x168))(x21, MEM64(MEM64(x21) + 0x170), x2, x3, x4, x5, x6, x7);
            x21 = t12;
            x22 = MEM64(x22);
            x26 = &slot("NULL" /* string literal */);
            goto L_1FAF60C;
            L_1FAF5F0:
            return;
            L_1FAF608:
            x21 = MEM64(x26);
            L_1FAF60C:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x23 = MEM64(x20);
                goto L_1FAF620;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x23 = MEM64(x20);
            L_1FAF620:
            t13 = UnityEngine.Object.op_Implicit(x23);
            if ((t13 & 1) == 0) goto L_1FAF64C;
            if (MEM64(x20) == 0) {
                x0 = MEM64(x20);
                goto L_1FAF6A4;
            }
            t14 = INDIRECT_CALL(MEM64(MEM64(MEM64(x20)) + 0x168))(MEM64(x20), MEM64(MEM64(MEM64(x20)) + 0x170), x2, x3, x4, x5, x6, x7);
            x3 = t14;
            goto L_1FAF650;
            L_1FAF64C:
            x3 = MEM64(x26);
            L_1FAF650:
            t15 = System.String.Format(x22, this, x21, x3);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = t15;
                goto L_1FAF67C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = t15;
            L_1FAF67C:
            Pixelfactor.IP.LogWrapper.Log(x20, this, 2); // tail call
            return;
            L_1FAF6A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FAFA24 Offset: 0x1FAFA24
        private void CombatTargetDamaged(DestructableUnit sender, Unit inflictor, Faction inflictorFaction, float damage)
        {
            if ((*(0x3B0B194) & 1) != 0) {
                f8 = f0;
                x1 = sender;
                x19 = inflictorFaction;
                x2 = inflictor;
                x20 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                x3 = inflictorFaction;
                x4 = damage;
                goto L_1FAFA74;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B194) = 1;
            f8 = f0;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1FAFA74:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1FAFA84;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1FAFA84:
            t1 = UnityEngine.Object.op_Inequality(inflictorFaction, 0);
            if ((t1 & 1) == 0) goto L_1FAFB30;
            t2 = Pixelfactor.IP.Engine.NpcPilot.get_Faction(this);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = t2;
                goto L_1FAFAB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = t2;
            L_1FAFAB8:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_1FAFB30;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1FAFADC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1FAFADC:
            t4 = UnityEngine.Object.op_Inequality(inflictorFaction, x21);
            if ((t4 & 1) == 0) goto L_1FAFB30;
            if (x21 == 0) {
                x0 = t4;
                goto L_1FAFBF0;
            }
            t5 = Pixelfactor.IP.Engine.Factions.Faction.IsHostileTo(x21, inflictorFaction);
            if ((t5 & 1) != 0) goto L_1FAFB30;
            t6 = Pixelfactor.IP.Engine.Factions.Faction.GetAttitude(x21, inflictorFaction);
            if (t6 == 0) goto L_1FAFB44;
            if (MEM32(t6 + 0x1C) < 0) {
                x20 = t6;
                goto L_1FAFB58;
            }
            L_1FAFB30:
            return;
            L_1FAFB44:
            t7 = Pixelfactor.IP.Engine.Factions.Faction.GetOrCreateAttitude(x21, inflictorFaction);
            x20 = t7;
            L_1FAFB58:
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1FAFB70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1FAFB70:
            if (*(0x3B07B16) != 0) goto L_1FAFB90;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1FAFB90:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1FAFBA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1FAFBA4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FAFBF0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1FAFBF0;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x2D0) == 0) goto L_1FAFBF0;
            if (x20 == 0) goto L_1FAFBF0;
            Pixelfactor.IP.Engine.Factions.FactionAttitude.set_Opinion(x20, 0); // tail call
            return;
            L_1FAFBF0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FAF910 Offset: 0x1FAF910
        private void UpdateLastKnownCombatTargetPosition()
        {
            if (this.combatTarget == 0) {
                x0 = this.combatTarget;
                goto L_1FAF940;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this.combatTarget) + 0x1B8))(this.combatTarget, MEM64(MEM64(this.combatTarget) + 0x1C0), x2, x3, x4, x5, x6, x7);
            this.lastKnownCombatTargetSectorPosition = f0;
            MEM32(this + 0x110) = f1;
            MEM32(this + 0x114) = f2;
            return;
            L_1FAF940:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FAFC70 Offset: 0x1FAFC70
        public NpcPilotSettings get_Settings()
        {
            return this.pilotSettings;
        }

        // RVA: 0x1FAFC78 Offset: 0x1FAFC78
        public NpcPilot.AIControllerCombatMode get_CombatMode()
        {
            return this.combatMode;
        }

        // RVA: 0x1FAFC80 Offset: 0x1FAFC80
        public void set_CombatMode(NpcPilot.AIControllerCombatMode value)
        {
            if (this.combatMode == value) goto L_1FAFC90;
            this.combatMode = value;
            L_1FAFC90:
            return;
        }

        // RVA: 0x1FAFC94 Offset: 0x1FAFC94
        public static float ApplyDesiredBearing(float desiredBearing, float spd, float acceleration, float maxSpd, float turnAggression)
        {
            if (f1 != 0) {
                f9 = f0;
                x0 = desiredBearing;
                x1 = spd;
                x2 = acceleration;
                x3 = maxSpd;
                x4 = turnAggression;
                goto L_1FAFCBC;
            }
            goto L_1FAFCF8;
            L_1FAFCBC:
            if ((f0 >= 0 ? ? : ?) != (f9 >= 0 ? ? : ?)) goto L_1FAFCF8;
            t1 = Pixelfactor.Maths.CalculateStoppingDistance(0, spd);
            L_1FAFCF8:
            return x0;
        }

        // RVA: 0x1FAFD04 Offset: 0x1FAFD04
        public override string ToString()
        {
            if ((*(0x3B0B195) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1FAFD48;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("[AIU: {0}]" /* string literal */);
            *(0x3B0B195) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1FAFD48:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1FAFD58;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1FAFD58:
            t1 = UnityEngine.Object.op_Inequality(this, 0);
            if ((t1 & 1) == 0) goto L_1FAFE08;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.currentUnitComponents;
                x22 = &slot("[AIU: {0}]" /* string literal */);
                goto L_1FAFD88;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.currentUnitComponents;
            x22 = &slot("[AIU: {0}]" /* string literal */);
            L_1FAFD88:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) {
                x20 = MEM64(x22);
                goto L_1FAFDE0;
            }
            if (this.currentUnitComponents == 0) {
                x0 = t2;
                goto L_1FAFE1C;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(x22);
                x21 = MEM64(this.currentUnitComponents + 0x188);
                goto L_1FAFDBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(x22);
            x21 = MEM64(this.currentUnitComponents + 0x188);
            L_1FAFDBC:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_1FAFDE0;
            if (this.currentUnitComponents == 0) {
                x0 = t3;
                goto L_1FAFE1C;
            }
            if (MEM64(this.currentUnitComponents + 0x188) == 0) {
                x0 = t3;
                goto L_1FAFE1C;
            }
            x19 = MEM64(this.currentUnitComponents + 0x188);
            L_1FAFDE0:
            t4 = UnityEngine.Object.get_name(x19);
            return System.String.Format(x20, t4); // tail call
            L_1FAFE08:
            return 0;
            L_1FAFE1C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FAFE20 Offset: 0x1FAFE20
        private bool UnitIsCurrentGroupWaypoint(Unit unit)
        {
            if ((*(0x3B0B196) & 1) != 0) {
                x1 = unit;
                x19 = unit;
                x20 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1FAFE78;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<WorldNavpoint>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<WorldNavpoint>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B196) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1FAFE78:
            local_40 = f0;
            local_48 = f0;
            local_30 = f0;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.fleet;
                goto L_1FAFE98;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.fleet;
            L_1FAFE98:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_1FAFF18;
            if (this.fleet == 0) {
                x0 = this.fleet;
                goto L_1FAFF34;
            }
            t2 = Pixelfactor.IP.Engine.Fleet.GetCurrentWaypoint(this.fleet);
            local_30 = local_0;
            local_38 = local_8;
            local_50 = local_20;
            if (local_0 == 0) goto L_1FAFF18;
            System.Nullable<WorldNavpoint>.get_Value((sp + 0x30));
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1FAFF04;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1FAFF04:
            t3 = UnityEngine.Object.op_Equality(this, unit);
            x0 = t3;
            goto L_1FAFF1C;
            L_1FAFF18:
            x0 = 0;
            L_1FAFF1C:
            return (x0 & 1);
            L_1FAFF34:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FAFF38 Offset: 0x1FAFF38
        private bool UnitOverlapsGroupWaypoint(Unit unit)
        {
            if ((*(0x3B0B197) & 1) != 0) {
                x1 = unit;
                x19 = unit;
                x20 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1FAFF90;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<WorldNavpoint>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<WorldNavpoint>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B197) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1FAFF90:
            local_40 = f0;
            local_48 = f0;
            local_30 = f0;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.fleet;
                goto L_1FAFFB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.fleet;
            L_1FAFFB0:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_1FB00A4;
            if (this.fleet == 0) {
                x0 = this.fleet;
                goto L_1FB00BC;
            }
            t2 = Pixelfactor.IP.Engine.Fleet.GetCurrentWaypoint(this.fleet);
            local_30 = local_0;
            local_38 = local_8;
            local_50 = local_20;
            if (local_0 == 0) goto L_1FB00A4;
            System.Nullable<WorldNavpoint>.get_Value((sp + 0x30));
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x23 = &slot(methodof(System.Nullable<WorldNavpoint>.get_Value()));
                goto L_1FB001C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x23 = &slot(methodof(System.Nullable<WorldNavpoint>.get_Value()));
            L_1FB001C:
            t3 = UnityEngine.Object.op_Equality(this, 0);
            if ((t3 & 1) == 0) goto L_1FB00A4;
            t4 = System.Nullable<WorldNavpoint>.get_Value((sp + 0x30));
            if (unit == 0) {
                x0 = t4;
                goto L_1FB00BC;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(unit + 0x20);
                goto L_1FB005C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(unit + 0x20);
            L_1FB005C:
            t5 = UnityEngine.Object.op_Equality(this, x21);
            if ((t5 & 1) == 0) goto L_1FB00A4;
            System.Nullable<WorldNavpoint>.get_Value((sp + 0x30));
            t6 = Pixelfactor.IP.Engine.Unit.OverlapsSectorPosition(unit, 0, x2);
            if ((t6 & 1) == 0) goto L_1FB00A4;
            x0 = 1;
            goto L_1FB00A8;
            L_1FB00A4:
            x0 = 0;
            L_1FB00A8:
            return x0;
            L_1FB00BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FB00C0 Offset: 0x1FB00C0
        public void RequestAvoidUnit(Unit requestingUnit, float minDistance, float maxDistance)
        {
            if ((*(0x3B0B198) & 1) != 0) {
                f8 = f1;
                x1 = requestingUnit;
                x19 = this;
                x2 = minDistance;
                x20 = requestingUnit;
                x3 = maxDistance;
                goto L_1FB0108;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B198) = 1;
            f8 = f1;
            L_1FB0108:
            t1 = Pixelfactor.IP.Engine.NpcPilot.get_IsFleetLeader(this);
            if ((t1 & 1) == 0) goto L_1FB0124;
            t2 = Pixelfactor.IP.Engine.NpcPilot.UnitIsInFleet(this, requestingUnit);
            if ((t2 & 1) != 0) goto L_1FB02B8;
            L_1FB0124:
            t3 = UnityEngine.Behaviour.get_enabled(this);
            if ((t3 & 1) == 0) goto L_1FB02B8;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = this.avoidTarget;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1FB0150;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = this.avoidTarget;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1FB0150:
            t4 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t4 & 1) == 0) goto L_1FB02B8;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.currentUnit;
                goto L_1FB0178;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.currentUnit;
            L_1FB0178:
            t5 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t5 & 1) == 0) goto L_1FB02B8;
            if (this.currentUnit == 0) {
                x0 = t5;
                goto L_1FB02CC;
            }
            if (MEM8(this.currentUnit + 0xB1) == 0) goto L_1FB02B8;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FB01B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FB01B4:
            if (*(0x3B067FB) != 0) goto L_1FB01D4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1FB01D4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1FB01E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1FB01E8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1FB02CC;
            }
            t6 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t6 == 0) {
                x0 = t6;
                goto L_1FB02CC;
            }
            if (MEM64(t6 + 0x128) == 0) {
                x0 = t6;
                goto L_1FB02CC;
            }
            if (MEM8(MEM64(t6 + 0x128) + 0x18) == 0) goto L_1FB02B8;
            if (requestingUnit == 0) {
                x0 = t6;
                goto L_1FB02CC;
            }
            t7 = UnityEngine.Component.get_gameObject(requestingUnit);
            t8 = Pixelfactor.IP.Engine.NpcPilot.TargetBearingRequiresAvoid(this, t7, x2);
            if ((t8 & 1) == 0) goto L_1FB02B8;
            if (this.currentUnit == 0) {
                x0 = t8;
                goto L_1FB02CC;
            }
            if (MEM64(this.currentUnit + 0x88) == 0) {
                x0 = t8;
                goto L_1FB02CC;
            }
            t9 = UnityEngine.Component.get_gameObject(requestingUnit);
            if (this.currentUnit == 0) {
                x0 = t9;
                goto L_1FB02CC;
            }
            if (MEM64(this.currentUnit + 0xE0) == 0) {
                x0 = MEM64(this.currentUnit + 0xE0);
                goto L_1FB02CC;
            }
            t10 = Pixelfactor.IP.Engine.UnitClass.get_ShieldRingRadius(MEM64(this.currentUnit + 0xE0));
            Pixelfactor.IP.Engine.NpcPilot.StartAvoidTarget(this, t9, 1, x3, x4); // tail call
            return;
            L_1FB02B8:
            return;
            L_1FB02CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FB02D0 Offset: 0x1FB02D0
        private bool UnitIsInFleet(Unit requestingUnit)
        {
            if ((*(0x3B0B199) & 1) != 0) {
                x1 = requestingUnit;
                x19 = this;
                x20 = requestingUnit;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_1FB0318;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0B199) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_1FB0318:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1FB0330;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = &slot(typeof(UnityEngine.Object));
            L_1FB0330:
            t1 = Pixelfactor.IP.Engine.UnitExtensions.GetFleet(requestingUnit);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = this.fleet;
                x20 = t1;
                goto L_1FB0358;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = this.fleet;
            x20 = t1;
            L_1FB0358:
            return UnityEngine.Object.op_Equality(x20, x19); // tail call
        }

        // RVA: 0x1FB04D8 Offset: 0x1FB04D8
        public void UpdateTurretAutoLoad()
        {
            if ((*(0x3B0B19A) & 1) != 0) {
                x19 = this;
                goto L_1FB0528;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TurretComponent>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TurretComponent>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent));
            *(0x3B0B19A) = 1;
            L_1FB0528:
            t1 = UnityEngine.Time.get_time();
            if (t1 <= this.nextAutoLoadTurretTime) goto L_1FB060C;
            if (this.currentUnitComponents == 0) goto L_1FB0618;
            if (MEM64(this.currentUnitComponents + 0x178) == 0) {
                x0 = MEM64(this.currentUnitComponents + 0x178);
                goto L_1FB0618;
            }
            if (MEM32(MEM64(this.currentUnitComponents + 0x178) + 0x18) < 1) goto L_1FB05F4;
            this.nextTurretAutoLoadIndex = ((this.nextTurretAutoLoadIndex + 1) >= MEM32(MEM64(this.currentUnitComponents + 0x178) + 0x18) ? 0 : (this.nextTurretAutoLoadIndex + 1));
            t2 = System.Collections.Generic.List<object>.get_Item(MEM64(this.currentUnitComponents + 0x178), ((this.nextTurretAutoLoadIndex + 1) >= MEM32(MEM64(this.currentUnitComponents + 0x178) + 0x18) ? 0 : (this.nextTurretAutoLoadIndex + 1)));
            if (t2 == 0) {
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1FB05A8;
            }
            if (MEM8(MEM64(t2) + 0x12C) >= MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent) + 0x12C)) {
                x0 = t2;
                x10 = MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent) + 0x12C);
                x21 = &slot(typeof(UnityEngine.Object));
                x8 = typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent);
                x9 = MEM64(t2);
                goto L_1FB05B0;
            }
            x21 = &slot(typeof(UnityEngine.Object));
            L_1FB05A8:
            x20 = 0;
            goto L_1FB05C4;
            L_1FB05B0:
            x20 = (MEM64((MEM64(x9 + 0xC8) + x10) - 0x8) == x8 ? x0 : 0);
            L_1FB05C4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1FB05D4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1FB05D4:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1FB05F4;
            Pixelfactor.IP.Engine.NpcPilot.AutoLoadTurret(this, x20);
            L_1FB05F4:
            t4 = UnityEngine.Time.get_time();
            this.nextAutoLoadTurretTime = (t4 + *(0x2ADDD84));
            L_1FB060C:
            return;
            L_1FB0618:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FB0798 Offset: 0x1FB0798
        public void AutoLoadAllTurrets()
        {
            if ((*(0x3B0B19B) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1FB080C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TurretComponent>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent));
            *(0x3B0B19B) = 1;
            L_1FB080C:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.currentUnitComponents == 0) goto L_1FB08FC;
            if (MEM64(this.currentUnitComponents + 0x178) == 0) {
                x0 = MEM64(this.currentUnitComponents + 0x178);
                goto L_1FB08FC;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.currentUnitComponents + 0x178));
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.MoveNext()));
            x23 = &slot(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent));
            x24 = &slot(typeof(UnityEngine.Object));
            L_1FB0858:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FB08D8;
            }
            if (0 == 0) goto L_1FB0888;
            if (MEM8(*(0x0) + 0x12C) >= MEM8(MEM64(x23) + 0x12C)) {
                x10 = *(0x0);
                x11 = MEM8(MEM64(x23) + 0x12C);
                x8 = 0;
                x9 = MEM64(x23);
                goto L_1FB0890;
            }
            L_1FB0888:
            x20 = 0;
            goto L_1FB08A4;
            L_1FB0890:
            x20 = (MEM64((MEM64(x10 + 0xC8) + x11) - 0x8) == x9 ? x8 : 0);
            L_1FB08A4:
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_1FB08B4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_1FB08B4:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1FB0858;
            }
            Pixelfactor.IP.Engine.NpcPilot.AutoLoadTurret(this, x20);
            goto L_1FB0858;
            L_1FB08D8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1FB08E4:
            return;
            L_1FB08FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FB090C;
            L_1FB090C:
            if (x1 != 1) {
                x19 = x0;
                goto L_1FB0940;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) == 0) goto L_1FB08E4;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x19 = x0;
            L_1FB0940:
            x20 = 0;
            goto L_1FB094C;
            L_1FB094C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1FB0964;
            _Unwind_Resume(x19);
            L_1FB0964:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FB061C Offset: 0x1FB061C
        private void AutoLoadTurret(ProjectileTurretComponent projectileTurret)
        {
            if ((*(0x3B0B19C) & 1) != 0) {
                x0 = this;
                x1 = projectileTurret;
                x19 = projectileTurret;
                x20 = this;
                goto L_1FB065C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B19C) = 1;
            L_1FB065C:
            local_8 = 0;
            if (projectileTurret == 0) goto L_1FB0794;
            t1 = Pixelfactor.IP.Engine.UnitComponents.TurretComponent.get_AutoFireActive(projectileTurret);
            if ((t1 & 1) != 0) goto L_1FB0784;
            t2 = INDIRECT_CALL(MEM64(MEM64(projectileTurret) + 0x288))(projectileTurret, MEM64(MEM64(projectileTurret) + 0x290), x2, x3, x4, x5, x6, x7);
            t3 = Pixelfactor.IP.Engine.NpcPilot.TurretRequiresChangeOfAmmo(projectileTurret, (t2 & 1), this.combatTarget, x3);
            if ((t3 & 1) == 0) goto L_1FB0784;
            local_8 = 0;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = t2;
                x22 = this.combatTarget;
                goto L_1FB06C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = t2;
            x22 = this.combatTarget;
            L_1FB06C4:
            t4 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1FB0718;
            }
            if (this.combatTarget == 0) {
                x0 = this.combatTarget;
                goto L_1FB0794;
            }
            t5 = INDIRECT_CALL(MEM64(MEM64(this.combatTarget) + 0x178))(this.combatTarget, MEM64(MEM64(this.combatTarget) + 0x180), x2, x3, x4, x5, x6, x7);
            if ((t5 & 1) != 0) {
                x0 = t5;
                goto L_1FB0718;
            }
            if (this.lastCombatTargetDistance >= 0) {
                x0 = t5;
                goto L_1FB0718;
            }
            System.Nullable<float>.ctor((sp + 8), methodof(System.Nullable<float>..ctor()));
            L_1FB0718:
            if (this.pilotSettings == 0) goto L_1FB0794;
            if (MEM8(this.pilotSettings + 0x25) == 0) {
                x2 = 0;
                goto L_1FB0774;
            }
            t6 = Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent.TrySelectRandomConventionalProjectileClass(projectileTurret, 1, 0);
            if (((x21 & t6) & 1) == 0) goto L_1FB0784;
            if (this.currentUnit == 0) {
                x0 = this.currentUnit;
                goto L_1FB0794;
            }
            t7 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(this.currentUnit);
            if (MEM64(projectileTurret + 0x80) == 0) {
                x0 = t7;
                goto L_1FB0794;
            }
            if (t7 == 0) {
                x0 = t7;
                goto L_1FB0794;
            }
            Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.GiveMinCargo(t7, MEM64(MEM64(projectileTurret + 0x80) + 0x38), 3);
            goto L_1FB0784;
            L_1FB0774:
            Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent.TrySelectRandomConventionalProjectileClass(projectileTurret, 0, x2);
            L_1FB0784:
            return;
            L_1FB0794:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FB0970 Offset: 0x1FB0970
        public static bool TurretRequiresChangeOfAmmo(ProjectileTurretComponent projectileTurret, bool usesAmmo, Unit combatTarget, float combatTargetDistance)
        {
            if ((*(0x3B0B19D) & 1) != 0) {
                f8 = f0;
                x0 = projectileTurret;
                x1 = usesAmmo;
                x19 = projectileTurret;
                x2 = combatTarget;
                x20 = combatTarget;
                x21 = usesAmmo;
                x3 = combatTargetDistance;
                goto L_1FB09BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ProjectileClass>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B19D) = 1;
            f8 = f0;
            L_1FB09BC:
            if (projectileTurret == 0) goto L_1FB0AB4;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = MEM64(projectileTurret + 0x80);
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1FB09DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = MEM64(projectileTurret + 0x80);
            x23 = &slot(typeof(UnityEngine.Object));
            L_1FB09DC:
            t1 = UnityEngine.Object.op_Equality(x22, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1FB09F8;
            }
            L_1FB09F0:
            x0 = 1;
            goto L_1FB0A18;
            L_1FB09F8:
            if (MEM64(projectileTurret + 0x88) == 0) goto L_1FB0AB4;
            if (MEM64(MEM64(projectileTurret + 0x88) + 0x108) == 0) goto L_1FB0AB4;
            if (MEM32(MEM64(MEM64(projectileTurret + 0x88) + 0x108) + 0x18) != 1) goto L_1FB0A2C;
            x0 = 0;
            L_1FB0A18:
            return x0;
            L_1FB0A2C:
            if ((usesAmmo & 1) == 0) goto L_1FB0A48;
            t2 = INDIRECT_CALL(MEM64(MEM64(projectileTurret) + 0x2A8))(projectileTurret, MEM64(MEM64(projectileTurret) + 0x2B0), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) goto L_1FB09F0;
            L_1FB0A48:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1FB0A58;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1FB0A58:
            t3 = UnityEngine.Object.op_Inequality(combatTarget, 0);
            if (f8 >= 0) {
                x0 = 0;
                goto L_1FB0A18;
            }
            if ((t3 & 1) == 0) {
                x0 = 0;
                goto L_1FB0A18;
            }
            if (combatTarget == 0) {
                x0 = 0;
                goto L_1FB0AB4;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(combatTarget) + 0x178))(combatTarget, MEM64(MEM64(combatTarget) + 0x180), x2, x3, x4, x5, x6, x7);
            if ((t4 & 1) != 0) goto L_1FB09F0;
            if (MEM64(projectileTurret + 0x80) == 0) {
                x0 = t4;
                goto L_1FB0AB4;
            }
            x0 = (MEM32(MEM64(projectileTurret + 0x80) + 0x1C) < 0 ? 1 : 0);
            goto L_1FB0A18;
            L_1FB0AB4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FB0AB8 Offset: 0x1FB0AB8
        private bool SetNavpointToFormationPositionWhenIdle()
        {
            if ((*(0x3B0B19E) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1FB0AE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>.get_Count()));
            *(0x3B0B19E) = 1;
            L_1FB0AE4:
            if (this.fleet == 0) goto L_1FB0B20;
            if (MEM64(this.fleet + 0x128) == 0) goto L_1FB0B20;
            if (MEM32(MEM64(this.fleet + 0x128) + 0x18) != 1) goto L_1FB0B10;
            return 0;
            L_1FB0B10:
            return Pixelfactor.IP.Engine.NpcPilot.SetNavpointToFormationPosition(this); // tail call
            L_1FB0B20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FB0B24 Offset: 0x1FB0B24
        private bool SetNavpointToFormationPosition()
        {
            if ((*(0x3B0B19F) & 1) != 0) {
                x19 = this;
                goto L_1FB0B50;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B19F) = 1;
            L_1FB0B50:
            t1 = Pixelfactor.IP.Engine.NpcPilot.get_Sector(this);
            if (this.fleet == 0) {
                x0 = t1;
                goto L_1FB0BF0;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = MEM64(this.fleet + 0x20);
                goto L_1FB0B80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = MEM64(this.fleet + 0x20);
            L_1FB0B80:
            t2 = UnityEngine.Object.op_Equality(x20, x21);
            if ((t2 & 1) == 0) goto L_1FB0BE0;
            Pixelfactor.IP.Engine.NpcPilot.GetFormationSectorPosition(this);
            this.targetNavpoint = f0;
            MEM32(this + 0x138) = f1;
            MEM32(this + 0x13C) = f2;
            MEM8(this + 0x140) = 1;
            Pixelfactor.IP.Engine.NpcPilot.ResetNavpointArrivalDefaults(this, (this + 0x134));
            if (this.fleet == 0) {
                x0 = this.fleet;
                goto L_1FB0BF0;
            }
            t3 = Pixelfactor.IP.Engine.Fleet.get_HasHostileTargets(this.fleet);
            if ((t3 & 1) != 0) goto L_1FB0BD8;
            Pixelfactor.IP.Engine.NpcPilot.ResetNavpointSlowArrivalDefaults(this);
            L_1FB0BD8:
            x0 = 1;
            goto L_1FB0BE4;
            L_1FB0BE0:
            x0 = 0;
            L_1FB0BE4:
            return x0;
            L_1FB0BF0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FB0BF4 Offset: 0x1FB0BF4
        private Vector3 GetFormationSectorPosition()
        {
            if (this.fleet == 0) {
                x0 = this.fleet;
                x1 = this;
                goto L_1FB0C10;
            }
            return Pixelfactor.IP.Engine.Fleet.GetPilotFleetFormationSectorPosition(this.fleet, this); // tail call
            L_1FB0C10:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FB0C14 Offset: 0x1FB0C14
        private void SetNavpointToArriveAtSectorPosition(Vector3 sectorPosition)
        {
            this.targetNavpoint = f0;
            MEM32(this + 0x138) = f1;
            MEM32(this + 0x13C) = f2;
            MEM8(this + 0x140) = 1;
            Pixelfactor.IP.Engine.NpcPilot.ResetNavpointArrivalDefaults(this, (this + 0x134)); // tail call
            return;
        }

        // RVA: 0x1FB0DBC Offset: 0x1FB0DBC
        public void HandleGroupPilotNavigated()
        {
            if ((*(0x3B0B1A0) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1FB0DF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B1A0) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1FB0DF0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.fleet;
                goto L_1FB0E04;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.fleet;
            L_1FB0E04:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1FB0E2C;
            }
            if (this.fleet == 0) {
                x0 = this.fleet;
                goto L_1FB0E80;
            }
            Pixelfactor.IP.Engine.Fleet.HandleControllerReachedGroupNavpoint(this.fleet, this);
            L_1FB0E2C:
            if (*(0x3B0666F) != 0) {
                x19 = this.currentUnitComponents;
                goto L_1FB0E50;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            x19 = this.currentUnitComponents;
            L_1FB0E50:
            if (x19 == 0) goto L_1FB0E80;
            MEM64(x19 + 0x2C) = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            MEM32(x19 + 0x34) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            return;
            L_1FB0E80:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FB0E84 Offset: 0x1FB0E84
        public Unit GetNearestNonHostileDist(out float nearestDistance)
        {
            local_8 = nearestDistance;
            if ((*(0x3B0B1A1) & 1) != 0) {
                x0 = this;
                x1 = nearestDistance;
                x20 = this;
                goto L_1FB0EF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B1A1) = 1;
            L_1FB0EF8:
            MEM32(nearestDistance) = 0x7f7fffff;
            if (this.currentUnit == 0) goto L_1FB1224;
            t1 = UnityEngine.Component.get_transform(this.currentUnit);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FB1224;
            }
            UnityEngine.Transform.get_position(t1);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                x0 = typeof(Pixelfactor.IP.Engine.EngineASX);
                x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x21 = this.currentUnit;
                x28 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FB0F54;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            f10 = f2;
            f8 = f0;
            f9 = f1;
            x0 = typeof(Pixelfactor.IP.Engine.EngineASX);
            x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            x21 = this.currentUnit;
            x28 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FB0F54:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x22 = MEM64(MEM64(x0 + 0xB8));
                goto L_1FB0F70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x22 = MEM64(MEM64(x0 + 0xB8));
            L_1FB0F70:
            if (*(0x3B07B16) != 0) goto L_1FB0F90;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1FB0F90:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1FB0FA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1FB0FA4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FB1224;
            t2 = UnityEngine.LayerMask.op_Implicit(MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2BC));
            t3 = UnityEngine.Physics.OverlapSphereNonAlloc(x22, t2, 2, 0, x4);
            if (t3 < 1) goto L_1FB11F0;
            x19 = &slot(typeof(UnityEngine.Object));
            x22 = t3;
            x23 = 0;
            x24 = &slot(methodof(UnityEngine.Component.GetComponent<Unit>()));
            L_1FB1008:
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x0 = MEM64(x28);
                goto L_1FB101C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x0 = MEM64(x28);
            L_1FB101C:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_1FB1224;
            if (x29 >= MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18)) goto L_1FB1228;
            if (MEM64((MEM64(MEM64(x0 + 0xB8)) + x29) + 0x20) == 0) {
                x0 = MEM64((MEM64(MEM64(x0 + 0xB8)) + x29) + 0x20);
                goto L_1FB1224;
            }
            t4 = UnityEngine.Component.GetComponent<object>(MEM64((MEM64(MEM64(x0 + 0xB8)) + x29) + 0x20));
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x25 = t4;
                goto L_1FB1060;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x25 = t4;
            L_1FB1060:
            t5 = UnityEngine.Object.op_Inequality(x25, 0);
            if ((t5 & 1) == 0) goto L_1FB11E0;
            if (x25 == 0) {
                x0 = t5;
                goto L_1FB1224;
            }
            if (MEM8(x25 + 0x30) == 0) goto L_1FB11E0;
            t6 = Pixelfactor.IP.Engine.NpcPilot.get_Sector(this);
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x26 = MEM64(x25 + 0x20);
                x27 = t6;
                goto L_1FB10A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x26 = MEM64(x25 + 0x20);
            x27 = t6;
            L_1FB10A4:
            t7 = UnityEngine.Object.op_Equality(x26, x27);
            if ((t7 & 1) == 0) goto L_1FB11E0;
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1FB10C8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1FB10C8:
            t8 = UnityEngine.Object.op_Inequality(x25, x21);
            if ((t8 & 1) == 0) goto L_1FB11E0;
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x26 = MEM64(x21 + 0xA8);
                goto L_1FB10F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x26 = MEM64(x21 + 0xA8);
            L_1FB10F0:
            t9 = UnityEngine.Object.op_Equality(x26, 0);
            if ((t9 & 1) != 0) goto L_1FB111C;
            if (MEM64(x21 + 0xA8) == 0) {
                x0 = MEM64(x21 + 0xA8);
                goto L_1FB1224;
            }
            t10 = Pixelfactor.IP.Engine.Factions.Faction.IsHostileTo(MEM64(x21 + 0xA8), x25);
            if ((t10 & 1) != 0) goto L_1FB11E0;
            L_1FB111C:
            t11 = UnityEngine.Component.get_transform(this);
            if (t11 == 0) {
                x0 = t11;
                goto L_1FB1224;
            }
            UnityEngine.Transform.get_position(t11);
            t12 = UnityEngine.Component.get_transform(x25);
            if (t12 == 0) {
                x0 = t12;
                goto L_1FB1224;
            }
            UnityEngine.Transform.get_position(t12);
            if (*(0x3B06710) != 0) {
                f10 = f2;
                f11 = f0;
                f12 = f1;
                f13 = f2;
                f8 = f0;
                f9 = f1;
                goto L_1FB1188;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06710) = 1;
            f10 = f2;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            f8 = f0;
            f9 = f1;
            L_1FB1188:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f11 = (f8 - f11);
                f8 = (f10 - f13);
                f9 = (f9 - f12);
                goto L_1FB11AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f11 = (f8 - f11);
            f8 = (f10 - f13);
            f9 = (f9 - f12);
            L_1FB11AC:
            if (sqrt(((f8 * f8) + ((f11 * f11) + (f9 * f9)))) >= 0) goto L_1FB11E0;
            MEM32(nearestDistance) = sqrt(((f8 * f8) + ((f11 * f11) + (f9 * f9))));
            x23 = x25;
            L_1FB11E0:
            if (x22 != x29) goto L_1FB1008;
            goto L_1FB11F4;
            L_1FB11F0:
            x23 = 0;
            L_1FB11F4:
            return x23;
            L_1FB1224:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FB1228:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x1FB122C Offset: 0x1FB122C
        public void NotifyFleetOutOfCombatInteceptionState()
        {
            if (this.fleet == 0) {
                x0 = this;
                goto L_1FB1260;
            }
            if (MEM8(this.fleet + 0x160) != 0) goto L_1FB1258;
            Pixelfactor.IP.Engine.NpcPilot.set_CombatTarget(this, 0);
            if (this.combatMode == 0) goto L_1FB1258;
            this.combatMode = 0;
            L_1FB1258:
            return;
            L_1FB1260:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FB1264 Offset: 0x1FB1264
        public void SetDesiredBearingFromTargetSectorPosition(Vector3 targetSectorPosition)
        {
            if (this.currentUnit == 0) {
                x0 = this.currentUnit;
                x1 = targetSectorPosition;
                goto L_1FB12E0;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this.currentUnit) + 0x1B8))(this.currentUnit, MEM64(MEM64(this.currentUnit) + 0x1C0), x2, x3, x4, x5, x6, x7);
            t2 = Pixelfactor.IP.Engine.Unit.GetYBearing(0);
            this.desiredAngleY = t2;
            Pixelfactor.IP.Engine.NpcPilot.UpdateDesiredBearing(this);
            if (abs(this.desiredBearing) <= *(0x2ADDD84)) goto L_1FB12D0;
            this.angularArrive = 0;
            L_1FB12D0:
            return;
            L_1FB12E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FB1304 Offset: 0x1FB1304
        public void SetDesiredBearing(float bearing)
        {
            this.desiredAngleY = f0;
            Pixelfactor.IP.Engine.NpcPilot.UpdateDesiredBearing(this);
            if (abs(this.desiredBearing) <= *(0x2ADDD84)) goto L_1FB1330;
            this.angularArrive = 0;
            L_1FB1330:
            return;
        }

        // RVA: 0x1FB13B0 Offset: 0x1FB13B0
        public void ClearDesiredBearing()
        {
            if (this.currentUnit == 0) {
                x0 = this.currentUnit;
                goto L_1FB13EC;
            }
            t1 = UnityEngine.Component.get_transform(this.currentUnit);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FB13EC;
            }
            UnityEngine.Transform.get_forward(t1);
            t2 = Pixelfactor.IP.Engine.Unit.GetYBearing(0);
            this.desiredAngleY = t2;
            Pixelfactor.IP.Engine.NpcPilot.AngularArrive(this); // tail call
            return;
            L_1FB13EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FB1500 Offset: 0x1FB1500
        public void UpdateMineDropperTurretsRefs()
        {
            if ((*(0x3B0B1A2) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1FB1570;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ProjectileTurretComponent>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ProjectileTurretComponent>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TurretComponent>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TurretComponent>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent));
            *(0x3B0B1A2) = 1;
            L_1FB1570:
            if (this.mineDropperTurrets == 0) goto L_1FB16FC;
            MEM32(this.mineDropperTurrets + 0x18) = 0;
            MEM32(this.mineDropperTurrets + 0x1C) = (MEM32(this.mineDropperTurrets + 0x1C) + 1);
            if (MEM32(this.mineDropperTurrets + 0x18) < 1) {
                x2 = MEM32(this.mineDropperTurrets + 0x18);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1FB15A4;
            }
            System.Array.Clear(MEM64(this.mineDropperTurrets + 0x10), 0, MEM32(this.mineDropperTurrets + 0x18));
            x22 = &slot(typeof(UnityEngine.Object));
            L_1FB15A4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.currentUnit;
                goto L_1FB15B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.currentUnit;
            L_1FB15B8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1FB1700;
            if (this.currentUnit == 0) {
                x0 = t1;
                goto L_1FB16FC;
            }
            x0 = t1;
            x20 = 0;
            x23 = &slot(methodof(System.Collections.Generic.List<TurretComponent>.get_Item()));
            x24 = &slot(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent));
            x25 = &slot(methodof(System.Collections.Generic.List<ProjectileTurretComponent>.Add()));
            x8 = this.currentUnit;
            L_1FB15F0:
            if (MEM64(x8 + 0x88) == 0) goto L_1FB16FC;
            if (MEM64(MEM64(x8 + 0x88) + 0x178) == 0) {
                x0 = MEM64(MEM64(x8 + 0x88) + 0x178);
                goto L_1FB16FC;
            }
            if (x20 >= MEM32(MEM64(MEM64(x8 + 0x88) + 0x178) + 0x18)) goto L_1FB1700;
            t2 = System.Collections.Generic.List<object>.get_Item(MEM64(MEM64(x8 + 0x88) + 0x178), x20);
            if (t2 == 0) goto L_1FB1634;
            if (MEM8(MEM64(t2) + 0x12C) >= MEM8(MEM64(x24) + 0x12C)) {
                x0 = t2;
                x10 = MEM8(MEM64(x24) + 0x12C);
                x8 = MEM64(x24);
                x9 = MEM64(t2);
                goto L_1FB163C;
            }
            L_1FB1634:
            x21 = 0;
            goto L_1FB1650;
            L_1FB163C:
            x21 = (MEM64((MEM64(x9 + 0xC8) + x10) - 0x8) == x8 ? x0 : 0);
            L_1FB1650:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1FB1660;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1FB1660:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1FB16F0;
            }
            if (x21 == 0) {
                x0 = t3;
                goto L_1FB16FC;
            }
            if (MEM64(x21 + 0x88) == 0) {
                x0 = t3;
                goto L_1FB16FC;
            }
            if (MEM32(MEM64(x21 + 0x88) + 0x110) != 1) {
                x0 = t3;
                goto L_1FB16F0;
            }
            if (this.mineDropperTurrets == 0) {
                x0 = this.mineDropperTurrets;
                goto L_1FB16FC;
            }
            MEM32(this.mineDropperTurrets + 0x1C) = (MEM32(this.mineDropperTurrets + 0x1C) + 1);
            if (MEM64(this.mineDropperTurrets + 0x10) == 0) {
                x0 = this.mineDropperTurrets;
                goto L_1FB16FC;
            }
            if (MEM64(this.mineDropperTurrets + 0x18) >= MEM32(MEM64(this.mineDropperTurrets + 0x10) + 0x18)) {
                x0 = this.mineDropperTurrets;
                x9 = MEM64(x25);
                goto L_1FB16DC;
            }
            MEM32(this.mineDropperTurrets + 0x18) = (MEM64(this.mineDropperTurrets + 0x18) + 1);
            MEM64((MEM64(this.mineDropperTurrets + 0x10) + MEM64(this.mineDropperTurrets + 0x18)) + 0x20) = x21;
            IL2CPP_WRITE_BARRIER(((MEM64(this.mineDropperTurrets + 0x10) + MEM64(this.mineDropperTurrets + 0x18)) + 0x20), x21);
            goto L_1FB16F0;
            L_1FB16DC:
            System.Collections.Generic.List<object>.AddWithResize(x0, x21);
            L_1FB16F0:
            if (this.currentUnit != 0) {
                x20 = (x20 + 1);
                x8 = this.currentUnit;
                goto L_1FB15F0;
            }
            L_1FB16FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FB1700:
            return;
        }

        // RVA: 0x1FB1714 Offset: 0x1FB1714
        public GameObject get_AvoidTarget()
        {
            return this.avoidTarget;
        }

        // RVA: 0x1FB171C Offset: 0x1FB171C
        public void set_AvoidTarget(GameObject value)
        {
            if ((*(0x3B0B1A3) & 1) != 0) {
                x1 = value;
                x19 = value;
                x20 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1FB1758;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B1A3) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1FB1758:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = (this + 0xA8);
                x21 = this.avoidTarget;
                goto L_1FB176C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = (this + 0xA8);
            x21 = this.avoidTarget;
            L_1FB176C:
            t1 = UnityEngine.Object.op_Inequality(x21, value);
            if ((t1 & 1) == 0) goto L_1FB179C;
            MEM64(x20) = value;
            IL2CPP_WRITE_BARRIER(x20, value); // tail call
            return;
            L_1FB179C:
            return;
        }

        // RVA: 0x1FB03CC Offset: 0x1FB03CC
        public void StartAvoidTarget(GameObject gameObject, float distance, float duration, NpcPilot.AIAvoidType avoidType)
        {
            if ((*(0x3B0B1A4) & 1) != 0) {
                f8 = f1;
                f9 = f0;
                x19 = this;
                x2 = distance;
                x20 = gameObject;
                x21 = distance;
                x23 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                x3 = duration;
                x4 = avoidType;
                goto L_1FB0424;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT("{0}: Avoiding: {1}" /* string literal */);
            *(0x3B0B1A4) = 1;
            f8 = f1;
            f9 = f0;
            x23 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_1FB0424:
            this.avoidTarget = gameObject;
            IL2CPP_WRITE_BARRIER((this + 0xA8), gameObject);
            MEM32((this + 0xA8) - 0x4) = f9;
            t1 = UnityEngine.Time.get_time();
            MEM32((this + 0xA8) + 0x8) = (t1 + f8);
            MEM32((this + 0xA8) + 0xC) = distance;
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1FB0460;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1FB0460:
            t2 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t2 & 1) == 0) goto L_1FB04C4;
            t3 = System.String.Format("{0}: Avoiding: {1}" /* string literal */, this, gameObject);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t3;
                goto L_1FB04A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t3;
            L_1FB04A0:
            Pixelfactor.IP.LogWrapper.Log(x20, this, 3); // tail call
            return;
            L_1FB04C4:
            return;
        }

        // RVA: 0x1FB17AC Offset: 0x1FB17AC
        public void StartAvoidMissile(Missile missile)
        {
            if ((*(0x3B0B1A5) & 1) != 0) {
                x0 = this;
                x19 = this;
                x20 = missile;
                goto L_1FB17E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT("{0}: Avoiding: {1}" /* string literal */);
            *(0x3B0B1A5) = 1;
            L_1FB17E8:
            this.avoidingMissile = missile;
            IL2CPP_WRITE_BARRIER((this + 0x180), missile);
            if (missile == 0) goto L_1FB18D4;
            t1 = UnityEngine.Component.get_gameObject(missile);
            this.avoidTarget = t1;
            IL2CPP_WRITE_BARRIER((this + 0xA8), t1);
            MEM32((this + 0xA8) - 0x4) = 0x455a;
            t2 = UnityEngine.Time.get_time();
            MEM32((this + 0xA8) + 0x8) = (t2 + ?);
            MEM32((this + 0xA8) + 0xC) = 3;
            if (MEM32(typeof(Pixelfactor.IP.LogWrapper) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_1FB185C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.LogWrapper));
            x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_1FB185C:
            t3 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t3 & 1) == 0) goto L_1FB18C8;
            t4 = UnityEngine.Component.get_gameObject(this);
            t5 = System.String.Format("{0}: Avoiding: {1}" /* string literal */, this, t4);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t5;
                goto L_1FB18AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t5;
            L_1FB18AC:
            Pixelfactor.IP.LogWrapper.Log(x20, this, 3); // tail call
            return;
            L_1FB18C8:
            return;
            L_1FB18D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FB18D8 Offset: 0x1FB18D8
        private static float GetDistance2D(Vector3 ourPosition, Vector3 targetPosition)
        {
            if (*(0x3B067AE) != 0) {
                f10 = f2;
                f11 = f0;
                f8 = f5;
                f9 = f3;
                x1 = targetPosition;
                goto L_1FB1914;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B067AE) = 1;
            f10 = f2;
            f11 = f0;
            f8 = f5;
            f9 = f3;
            L_1FB1914:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f8 = (f10 - f8);
                f9 = (f11 - f9);
                x0 = typeof(System.Math);
                goto L_1FB1934;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f8 = (f10 - f8);
            f9 = (f11 - f9);
            L_1FB1934:
            return x0;
        }

        // RVA: 0x1FB1954 Offset: 0x1FB1954
        private static float GetDistance2D(ref Vector3 ourPosition, ref Vector3 targetPosition)
        {
            if (*(0x3B067AE) != 0) {
                f10 = MEM32(targetPosition);
                f11 = MEM32(targetPosition + 0x8);
                f8 = MEM32(ourPosition);
                f9 = MEM32(ourPosition + 0x8);
                x1 = targetPosition;
                goto L_1FB1990;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B067AE) = 1;
            f10 = MEM32(targetPosition);
            f11 = MEM32(targetPosition + 0x8);
            f8 = MEM32(ourPosition);
            f9 = MEM32(ourPosition + 0x8);
            L_1FB1990:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f10 = (f8 - f10);
                f8 = (f9 - f11);
                x0 = typeof(System.Math);
                goto L_1FB19B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f10 = (f8 - f10);
            f8 = (f9 - f11);
            L_1FB19B0:
            return x0;
        }

        // RVA: 0x1FB19D0 Offset: 0x1FB19D0
        public void SetDockCooldownTime()
        {
            if (this.currentUnitComponents == 0) {
                x0 = this;
                goto L_1FB1A48;
            }
            if (MEM64(this.currentUnitComponents + 0x188) == 0) {
                x0 = MEM64(this.currentUnitComponents + 0x188);
                goto L_1FB1A48;
            }
            t1 = Pixelfactor.IP.Engine.Unit.get_IsOwnedByPlayer(MEM64(this.currentUnitComponents + 0x188));
            t2 = UnityEngine.Time.get_time();
            if (this.Engine == 0) {
                x0 = this.Engine;
                goto L_1FB1A48;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(this.Engine);
            if (t3 == 0) {
                x0 = t3;
                goto L_1FB1A48;
            }
            this.dockCoolDownTime = (t2 + MEM32(t3[((t1 & 1) != 0 ? 0x344 : 0x340)]));
            return;
            L_1FB1A48:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FB1A4C Offset: 0x1FB1A4C
        public bool get_MovingToFormation()
        {
            return this.movingToFormation;
        }

        // RVA: 0x1FB1A54 Offset: 0x1FB1A54
        public void set_MovingToFormation(bool value)
        {
            this.movingToFormation = (value & 1);
            return;
        }

        // RVA: 0x1FAEE18 Offset: 0x1FAEE18
        protected void OnUnitSectorChanged(Sector oldScene)
        {
            this.targetNavpointType = 0;
            this.avoidTarget = 0;
            IL2CPP_WRITE_BARRIER((this + 0xA8), 0);
            this.avoidingMissile = 0;
            IL2CPP_WRITE_BARRIER((this + 0x180), 0);
            this.avoidType = 0;
            Pixelfactor.IP.Engine.NpcPilot.ClearDesiredBearing(this);
            Pixelfactor.IP.Engine.NpcPilot.ClearPathfindingData(this); // tail call
            return;
        }

        // RVA: 0x1FAECF4 Offset: 0x1FAECF4
        protected void onInit()
        {
            if ((*(0x3B0B1A6) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.Npcs.NpcCargoCollector));
                goto L_1FAED38;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Npcs.NpcCargoCollector));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B1A6) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.Npcs.NpcCargoCollector));
            L_1FAED38:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1FAEE10;
            Pixelfactor.IP.Engine.Npcs.NpcCargoCollector.ctor(x0);
            MEM64(x0 + 0x20) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), this);
            this.cargoCollector = x0;
            IL2CPP_WRITE_BARRIER((this + 0x88), x0);
            t1 = UnityEngine.Time.get_time();
            MEM32((this + 0x88) + 0xEC) = (t1 + ?);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64((this + 0x88) + 0x10);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1FAEDA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64((this + 0x88) + 0x10);
            x22 = &slot(typeof(UnityEngine.Object));
            L_1FAEDA4:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1FAEDC4;
            Pixelfactor.IP.Engine.NpcPilot.SetFleet(this, this.fleet);
            L_1FAEDC4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.currentUnit;
                goto L_1FAEDD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.currentUnit;
            L_1FAEDD8:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1FAEE00;
            Pixelfactor.IP.Engine.NpcPilot.UpdateMineDropperTurretsRefs(this); // tail call
            return;
            L_1FAEE00:
            return;
            L_1FAEE10:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FB1AF8 Offset: 0x1FB1AF8
        public float get_NextCombatTargetSearch()
        {
            return this;
        }

        // RVA: 0x1FB1B00 Offset: 0x1FB1B00
        public void set_NextCombatTargetSearch(float value)
        {
            this.nextCombatTargetSearch = f0;
            return;
        }

        // RVA: 0x1FAEBD0 Offset: 0x1FAEBD0
        public void FindOrCreateControllerProfile()
        {
            if ((*(0x3B0B1A7) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1FAEC14;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.AddComponent<NpcPilotSettings>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B1A7) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1FAEC14:
            Pixelfactor.IP.Engine.NpcPilot.FindControllerProfileIfNull(this);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = (this + 0xE0);
                x21 = this.pilotSettings;
                goto L_1FAEC34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = (this + 0xE0);
            x21 = this.pilotSettings;
            L_1FAEC34:
            t1 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t1 & 1) == 0) goto L_1FAEC84;
            t2 = UnityEngine.Component.get_gameObject(this);
            if (t2 == 0) {
                x0 = t2;
                goto L_1FAEC94;
            }
            t3 = UnityEngine.GameObject.AddComponent<object>(t2);
            MEM64(x20) = t3;
            IL2CPP_WRITE_BARRIER(x20, t3); // tail call
            return;
            L_1FAEC84:
            return;
            L_1FAEC94:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FB1B08 Offset: 0x1FB1B08
        private void FindControllerProfileIfNull()
        {
            if ((*(0x3B0B1A8) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1FB1B4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<NpcPilotSettings>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B1A8) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1FB1B4C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = (this + 0xE0);
                x21 = this.pilotSettings;
                goto L_1FB1B64;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = (this + 0xE0);
            x21 = this.pilotSettings;
            L_1FB1B64:
            t1 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t1 & 1) == 0) goto L_1FB1BA8;
            t2 = UnityEngine.Component.GetComponent<object>(this);
            this.pilotSettings = t2;
            IL2CPP_WRITE_BARRIER(x20, t2); // tail call
            return;
            L_1FB1BA8:
            return;
        }

        // RVA: 0x1FB1AF4 Offset: 0x1FB1AF4
        private void EvaluateComponents()
        {
            Pixelfactor.IP.Engine.NpcPilot.UpdateMineDropperTurretsRefs(this); // tail call
            return;
        }

        // RVA: 0x1FB1BB8 Offset: 0x1FB1BB8
        protected void UpdateWhenInActiveSector()
        {
            if ((*(0x3B0B1A9) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1FB1C00;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B1A9) = 1;
            L_1FB1C00:
            local_8 = 0;
            if (this.currentUnitComponents == 0) goto L_1FB1EE0;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.currentUnitComponents;
                x21 = MEM64(this.currentUnitComponents + 0x140);
                x22 = this.person;
                x23 = &slot(typeof(UnityEngine.Object));
                x24 = MEM64(this.currentUnitComponents + 0x188);
                goto L_1FB1C30;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.currentUnitComponents;
            x21 = MEM64(this.currentUnitComponents + 0x140);
            x22 = this.person;
            x23 = &slot(typeof(UnityEngine.Object));
            x24 = MEM64(this.currentUnitComponents + 0x188);
            L_1FB1C30:
            t1 = UnityEngine.Object.op_Equality(x21, x22);
            if ((t1 & 1) == 0) goto L_1FB1EC4;
            UnityEngine.Time.get_deltaTime();
            Pixelfactor.IP.Engine.NpcPilot.UpdateCommon(this, x1);
            if (this.hasStaticUnit != 0) goto L_1FB1EC4;
            this.targetNavpointType = 0;
            t2 = Pixelfactor.IP.Engine.UnitComponentHolder.get_IsDocked(x20);
            if ((t2 & 1) == 0) goto L_1FB1C80;
            Pixelfactor.IP.Engine.NpcPilot.SyncFleetPositionWithDock(this, x20);
            goto L_1FB1E34;
            L_1FB1C80:
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FB1C98;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FB1C98:
            if (*(0x3B067FB) != 0) goto L_1FB1CB8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1FB1CB8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1FB1CCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1FB1CCC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1FB1EE0;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t3 == 0) {
                x0 = t3;
                goto L_1FB1EE0;
            }
            if (MEM64(t3 + 0x1F8) == 0) {
                x0 = t3;
                goto L_1FB1EE0;
            }
            if (MEM8(MEM64(t3 + 0x1F8) + 0x34) == 0) goto L_1FB1CFC;
            Pixelfactor.IP.Engine.NpcPilot.UpdateMissileAvoidance(this);
            L_1FB1CFC:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = this.avoidingMissile;
                goto L_1FB1D10;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = this.avoidingMissile;
            L_1FB1D10:
            t4 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t4 & 1) == 0) goto L_1FB1E2C;
            if (this.avoidType != 0) goto L_1FB1E2C;
            t5 = Pixelfactor.IP.Engine.NpcPilot.get_Sector(this);
            if (t5 == 0) {
                x0 = t5;
                goto L_1FB1EE0;
            }
            t6 = Pixelfactor.IP.Engine.Sector.get_HasRecentMineDeployment(t5);
            if ((t6 & 1) == 0) goto L_1FB1E2C;
            t7 = UnityEngine.Time.get_time();
            if (t7 <= this.nextAvoidMineCheckTime) goto L_1FB1E2C;
            t8 = Pixelfactor.IP.Engine.NpcPilot.GetAvoidMine(this, (sp + 12));
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = t8;
                goto L_1FB1D7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = t8;
            L_1FB1D7C:
            t9 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t9 & 1) == 0) goto L_1FB1DD4;
            if (x21 == 0) {
                x0 = t9;
                goto L_1FB1EE0;
            }
            t10 = UnityEngine.Component.get_gameObject(x21);
            if (MEM64(x21 + 0x40) == 0) {
                x0 = t10;
                goto L_1FB1EE0;
            }
            if (MEM64(MEM64(x21 + 0x40) + 0x68) == 0) {
                x0 = t10;
                goto L_1FB1EE0;
            }
            Pixelfactor.IP.Engine.NpcPilot.GetMineAvoidDist(this, x1);
            Pixelfactor.IP.Engine.NpcPilot.StartAvoidTarget(this, t10, 2, x3, x4);
            L_1FB1DD4:
            t11 = UnityEngine.Time.get_time();
            t12 = UnityEngine.Random.Range(0, x1);
            if (this.pilotSettings == 0) goto L_1FB1EE0;
            this.nextAvoidMineCheckTime = ((t11 + t12) + (MEM32(this.pilotSettings + 0x18) >= 0 ? ((min(MEM32(this.pilotSettings + 0x18), ?) * *(0x2B42998)) + ?) : ?));
            L_1FB1E2C:
            Pixelfactor.IP.Engine.NpcPilot.UpdateAvoidTarget(this);
            L_1FB1E34:
            if (this.targetNavpointType != 0) goto L_1FB1E44;
            Pixelfactor.IP.Engine.NpcPilot.TrySetNavpoint(this);
            L_1FB1E44:
            t13 = Pixelfactor.IP.Engine.UnitComponentHolder.get_IsDocked(x20);
            if ((t13 & 1) != 0) goto L_1FB1EC4;
            if (x24 == 0) {
                x0 = t13;
                goto L_1FB1EE0;
            }
            if (MEM8(x24 + 0xB1) == 0) goto L_1FB1EC4;
            local_8 = 0;
            if (this.targetNavpointType == 0) goto L_1FB1E80;
            Pixelfactor.IP.Engine.NpcPilot.MoveToNavpointInActiveSector(this, (sp + 8));
            goto L_1FB1E8C;
            L_1FB1E80:
            Pixelfactor.IP.Engine.NpcPilot.ClearPathfindingData(this);
            L_1FB1E8C:
            Pixelfactor.IP.Engine.NpcPilot.UpdateThrottle(this, x20, x2);
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1FB1EA8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1FB1EA8:
            t14 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t14 & 1) == 0) goto L_1FB1EC4;
            Pixelfactor.IP.Engine.NpcPilot.UpdateTurn(this);
            L_1FB1EC4:
            return;
            L_1FB1EE0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FB2BA4 Offset: 0x1FB2BA4
        private void SyncFleetPositionWithDock(UnitComponentHolder pilottedUnitComponents)
        {
            t1 = Pixelfactor.IP.Engine.NpcPilot.get_IsFleetLeader(this);
            if ((t1 & 1) == 0) goto L_1FB2BE0;
            if (pilottedUnitComponents == 0) {
                x0 = t1;
                goto L_1FB2C34;
            }
            t2 = Pixelfactor.IP.Engine.UnitComponentHolder.get_DockUnit(pilottedUnitComponents);
            if (t2 == 0) {
                x0 = t2;
                goto L_1FB2C34;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(t2) + 0x178))(t2, MEM64(MEM64(t2) + 0x180), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x19 = pilottedUnitComponents;
                x20 = this;
                goto L_1FB2BEC;
            }
            L_1FB2BE0:
            return;
            L_1FB2BEC:
            if (this.fleet == 0) {
                x0 = this.fleet;
                goto L_1FB2C34;
            }
            t4 = UnityEngine.Component.get_transform(this.fleet);
            t5 = Pixelfactor.IP.Engine.UnitComponentHolder.get_DockUnit(pilottedUnitComponents);
            if (t5 == 0) {
                x0 = t5;
                goto L_1FB2C34;
            }
            t6 = INDIRECT_CALL(MEM64(MEM64(t5) + 0x1B8))(t5, MEM64(MEM64(t5) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (t4 == 0) {
                x0 = t6;
                goto L_1FB2C34;
            }
            UnityEngine.Transform.set_localPosition(t4, 0); // tail call
            return;
            L_1FB2C34:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FB3A00 Offset: 0x1FB3A00
        private void UpdateThrottle(UnitComponentHolder pilottedUnitComponents, float newDesiredThrottle)
        {
            if ((*(0x3B0B1AA) & 1) != 0) {
                f8 = f0;
                x0 = this;
                x1 = pilottedUnitComponents;
                x19 = pilottedUnitComponents;
                x2 = newDesiredThrottle;
                x20 = this;
                goto L_1FB3A3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B1AA) = 1;
            f8 = f0;
            L_1FB3A3C:
            if (pilottedUnitComponents == 0) goto L_1FB3B64;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = MEM64(pilottedUnitComponents + 0x100);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1FB3A5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = MEM64(pilottedUnitComponents + 0x100);
            x21 = &slot(typeof(UnityEngine.Object));
            L_1FB3A5C:
            t1 = UnityEngine.Object.op_Equality(x19, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1FB3A84;
            }
            return;
            L_1FB3A84:
            if (this.currentUnit == 0) goto L_1FB3B64;
            if (MEM8(this.currentUnit + 0x18) == 0) {
                f8 = (f8 >= 0 ? min(f8, ?) : 0);
                goto L_1FB3B40;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                f10 = ?;
                f8 = (f8 >= 0 ? min(f8, ?) : 0);
                x21 = MEM64(this.currentUnit + 0x70);
                goto L_1FB3ABC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            f10 = ?;
            f8 = (f8 >= 0 ? min(f8, ?) : 0);
            x21 = MEM64(this.currentUnit + 0x70);
            L_1FB3ABC:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FB3B40;
            }
            if (this.currentUnit == 0) {
                x0 = t2;
                goto L_1FB3B64;
            }
            if (MEM64(this.currentUnit + 0x70) == 0) {
                x0 = t2;
                goto L_1FB3B64;
            }
            if (MEM32(MEM64(this.currentUnit + 0x70) + 0x64) >= 0) {
                x0 = t2;
                goto L_1FB3B40;
            }
            if (x19 == 0) {
                x0 = t2;
                goto L_1FB3B64;
            }
            t3 = Pixelfactor.IP.Engine.UnitComponents.UnitEngineComponent.get_EngineThrottle(x19);
            t4 = UnityEngine.Time.get_deltaTime();
            if (? <= (t4 * ?)) goto L_1FB3B44;
            f8 = (t3 + ((t4 * ?) * ((f8 - t3) >= 0 ? f10 : ?)));
            goto L_1FB3B44;
            L_1FB3B40:
            if (x19 == 0) goto L_1FB3B64;
            L_1FB3B44:
            Pixelfactor.IP.Engine.UnitComponents.UnitEngineComponent.set_EngineThrottle(x19, 0); // tail call
            return;
            L_1FB3B64:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FB1A60 Offset: 0x1FB1A60
        private void ClearNavpoint()
        {
            this.targetNavpointType = 0;
            return;
        }

        // RVA: 0x1FB3BDC Offset: 0x1FB3BDC
        protected void tickInactive(float elapsedTime)
        {
            Pixelfactor.IP.Engine.NpcPilot.UpdateCommon(this, elapsedTime);
            if (this.hasStaticUnit == 0) {
                f8 = f0;
                x19 = this;
                goto L_1FB3C04;
            }
            return;
            L_1FB3C04:
            this.targetNavpointType = 0;
            t1 = Pixelfactor.IP.Engine.NpcPilot.TrySetNavpoint(this);
            if ((t1 & 1) == 0) goto L_1FB3C30;
            if (this.targetNavpointType == 0) goto L_1FB3C30;
            Pixelfactor.IP.Engine.NpcPilot.MoveToNavpointInactive(this, x1); // tail call
            return;
            L_1FB3C30:
            Pixelfactor.IP.Engine.NpcPilot.ClearThrottle(this);
            Pixelfactor.IP.Engine.NpcPilot.ClearDesiredBearing(this); // tail call
            return;
        }

        // RVA: 0x1FB429C Offset: 0x1FB429C
        private void ClearThrottleAndBearing()
        {
            Pixelfactor.IP.Engine.NpcPilot.ClearThrottle(this);
            Pixelfactor.IP.Engine.NpcPilot.ClearDesiredBearing(this); // tail call
            return;
        }

        // RVA: 0x1FB42B4 Offset: 0x1FB42B4
        private void ClearThrottle()
        {
            if (this.currentUnit == 0) {
                x0 = this;
                goto L_1FB42D8;
            }
            if (MEM64(this.currentUnit + 0x88) == 0) {
                x0 = MEM64(this.currentUnit + 0x88);
                goto L_1FB42D8;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.set_EngineThrottle(MEM64(this.currentUnit + 0x88), 0); // tail call
            return;
            L_1FB42D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FB42DC Offset: 0x1FB42DC
        protected void OnUnitChanging(Unit newUnit)
        {
            if ((*(0x3B0B1AB) & 1) != 0) {
                x1 = newUnit;
                x19 = newUnit;
                x20 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1FB4318;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B1AB) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1FB4318:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1FB4328;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1FB4328:
            t1 = UnityEngine.Object.op_Equality(newUnit, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1FB4384;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = this.fleet;
                goto L_1FB4350;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = this.fleet;
            L_1FB4350:
            t2 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t2 & 1) == 0) goto L_1FB4470;
            if (this.fleet == 0) {
                x0 = this.fleet;
                goto L_1FB4480;
            }
            Pixelfactor.IP.Engine.Fleet.RemoveNpc(this.fleet, this); // tail call
            return;
            L_1FB4384:
            if (x19 == 0) goto L_1FB4480;
            Pixelfactor.IP.Engine.Unit.Init(x19, 1);
            if (MEM64(x19 + 0x88) == 0) {
                x0 = MEM64(x19 + 0x88);
                goto L_1FB4480;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.SetComponentsPowered(MEM64(x19 + 0x88), 1);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.fleet;
                goto L_1FB43C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.fleet;
            L_1FB43C0:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_1FB4470;
            if (this.fleet == 0) {
                x0 = t3;
                goto L_1FB4480;
            }
            Pixelfactor.IP.Engine.Unit.set_Faction(x19, MEM64(this.fleet + 0x148));
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(x19 + 0xA8);
                goto L_1FB4400;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(x19 + 0xA8);
            L_1FB4400:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_1FB4470;
            if (MEM64(x19 + 0xA8) == 0) {
                x0 = t4;
                goto L_1FB4480;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x19 + 0xA8) + 0xA0);
                goto L_1FB4430;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(MEM64(x19 + 0xA8) + 0xA0);
            L_1FB4430:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) goto L_1FB4470;
            if (MEM64(x19 + 0xA8) == 0) {
                x0 = t5;
                goto L_1FB4480;
            }
            if (MEM64(MEM64(x19 + 0xA8) + 0xA0) == 0) {
                x0 = MEM64(MEM64(x19 + 0xA8) + 0xA0);
                goto L_1FB4480;
            }
            return Pixelfactor.IP.Engine.Factions.FactionIntel.DiscoverUnit(MEM64(MEM64(x19 + 0xA8) + 0xA0), x19, 1); // tail call
            L_1FB4470:
            return;
            L_1FB4480:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FA552C Offset: 0x1FA552C
        public void SetCombatEfficiencyFromFactionRange(Faction newFaction)
        {
            if ((*(0x3B0B1AC) & 1) != 0) {
                x1 = newFaction;
                x19 = newFaction;
                x20 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1FA5568;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B1AC) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1FA5568:
            Pixelfactor.IP.Engine.NpcPilot.FindOrCreateControllerProfile(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = this.pilotSettings;
                goto L_1FA5584;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = this.pilotSettings;
            L_1FA5584:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_1FA55B4;
            if (newFaction == 0) {
                x0 = t1;
                goto L_1FA55C4;
            }
            t2 = UnityEngine.Random.Range(0, x1);
            if (this.pilotSettings == 0) goto L_1FA55C4;
            MEM32(this.pilotSettings + 0x18) = t2;
            L_1FA55B4:
            return;
            L_1FA55C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FB4484 Offset: 0x1FB4484
        protected void OnUnitActive()
        {
            return;
        }

        // RVA: 0x1FB4488 Offset: 0x1FB4488
        protected void OnUnitInactive()
        {
            return;
        }

        // RVA: 0x1FB448C Offset: 0x1FB448C
        protected void notifyTurretAdded(ActiveTurret turret)
        {
            Pixelfactor.IP.Engine.NpcPilot.UpdateMineDropperTurretsRefs(this); // tail call
            return;
        }

        // RVA: 0x1FB4490 Offset: 0x1FB4490
        protected void notifyTurretRemoved(ActiveTurret turret)
        {
            Pixelfactor.IP.Engine.NpcPilot.UpdateMineDropperTurretsRefs(this); // tail call
            return;
        }

        // RVA: 0x1FB4494 Offset: 0x1FB4494
        protected void notifyMissileLocked(Missile missile, int missileLockCount)
        {
            if (missileLockCount != 1) goto L_1FB44D8;
            if (this.Engine == 0) {
                x0 = this;
                x1 = missile;
                x2 = missileLockCount;
                goto L_1FB44E0;
            }
            if (MEM64(this.Engine + 0x2B8) == 0) goto L_1FB44E0;
            if (this.person == 0) {
                x0 = this.person;
                goto L_1FB44E0;
            }
            Pixelfactor.IP.Engine.Person.RaiseDialogEventRandomly(this.person, MEM64(MEM64(this.Engine + 0x2B8) + 0x98), 0, 0, 0); // tail call
            return;
            L_1FB44D8:
            return;
            L_1FB44E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FAF6A8 Offset: 0x1FAF6A8
        private void SetRestrictedWeaponsFireTime()
        {
            if ((*(0x3B0B1AD) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1FAF6FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TurretComponent>.GetEnumerator()));
            *(0x3B0B1AD) = 1;
            L_1FAF6FC:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.currentUnit == 0) goto L_1FAF79C;
            if (MEM64(this.currentUnit + 0x88) == 0) goto L_1FAF79C;
            if (MEM64(MEM64(this.currentUnit + 0x88) + 0x178) == 0) {
                x0 = MEM64(MEM64(this.currentUnit + 0x88) + 0x178);
                goto L_1FAF79C;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(this.currentUnit + 0x88) + 0x178));
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.MoveNext()));
            L_1FAF740:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FAF778;
            }
            if (0 == 0) {
                x0 = t2;
                goto L_1FAF794;
            }
            if (*(0x78) == 0) {
                x0 = t2;
                goto L_1FAF798;
            }
            if (MEM8(*(0x78) + 0xF1) == 0) {
                x0 = t2;
                goto L_1FAF740;
            }
            Pixelfactor.IP.Engine.NpcPilot.SetTurretNextFireTime(this, 0);
            goto L_1FAF740;
            L_1FAF778:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1FAF784:
            return;
            L_1FAF794:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FAF798:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FAF79C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FAF7AC;
            L_1FAF7AC:
            if (x1 != 1) {
                x19 = x0;
                goto L_1FAF7E8;
            }
            t3 = __cxa_begin_catch(x0);
            t4 = __cxa_end_catch(t3);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t3) == 0) goto L_1FAF784;
            il2cpp_helper_0xAF5570(MEM64(t3));
            x19 = x0;
            L_1FAF7E8:
            x20 = 0;
            goto L_1FAF7F4;
            L_1FAF7F4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1FAF814;
            _Unwind_Resume(x19);
            L_1FAF814:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FB4530 Offset: 0x1FB4530
        private bool CheckIfSeparatedFromGroup()
        {
            if ((*(0x3B0B1AE) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1FB4570;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0B1AE) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1FB4570:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.fleet;
                goto L_1FB4584;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.fleet;
            L_1FB4584:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1FB4664;
            }
            if (this.fleet == 0) {
                x0 = t1;
                goto L_1FB4678;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this.fleet + 0x20);
                goto L_1FB45B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this.fleet + 0x20);
            L_1FB45B4:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FB4664;
            }
            if (this.fleet == 0) {
                x0 = t2;
                goto L_1FB4678;
            }
            if (MEM32(this.fleet + 0x130) == 3) {
                x0 = t2;
                goto L_1FB4664;
            }
            t3 = Pixelfactor.IP.Engine.NpcPilot.get_Sector(this);
            if (this.fleet == 0) {
                x0 = t3;
                goto L_1FB4678;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t3;
                x21 = MEM64(this.fleet + 0x20);
                goto L_1FB4604;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t3;
            x21 = MEM64(this.fleet + 0x20);
            L_1FB4604:
            t4 = UnityEngine.Object.op_Inequality(x20, x21);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1FB4664;
            }
            if (this.fleet == 0) {
                x0 = this.fleet;
                goto L_1FB4678;
            }
            t5 = Pixelfactor.IP.Engine.Fleet.get_LeaderUnit(this.fleet);
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x19 = this.currentUnit;
                x20 = t5;
                goto L_1FB464C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x19 = this.currentUnit;
            x20 = t5;
            L_1FB464C:
            t6 = Pixelfactor.IP.Engine.UnitExtensions.HasSameRootUnitAs(x19, x20);
            x0 = t6;
            x8 = (t6 ^ 1);
            goto L_1FB4668;
            L_1FB4664:
            x8 = 0;
            L_1FB4668:
            return (x8 & 1);
            L_1FB4678:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FB467C Offset: 0x1FB467C
        public void Tick(float elapsedTime)
        {
            if ((*(0x3B0B1AF) & 1) != 0) {
                f8 = f0;
                x1 = elapsedTime;
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FB46D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B1AF) = 1;
            f8 = f0;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FB46D0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FB46E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FB46E4:
            if (MEM8(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FB47AC;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1FB4708;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1FB4708:
            if (*(0x3B07B16) != 0) goto L_1FB4728;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1FB4728:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FB473C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FB473C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FB47F8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1FB47F8;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) == 0) goto L_1FB47F8;
            if (MEM8(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) + 0x2E) == 0) goto L_1FB47AC;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.currentUnitComponents;
                goto L_1FB477C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.currentUnitComponents;
            L_1FB477C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1FB47AC;
            if (this.currentUnit == 0) {
                x0 = this.currentUnit;
                goto L_1FB47F8;
            }
            if (MEM8(this.currentUnit + 0x30) == 0) goto L_1FB47AC;
            t2 = Pixelfactor.IP.Engine.Unit.get_IsUnderConstructionOrDismantling(this.currentUnit);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FB47BC;
            }
            L_1FB47AC:
            return;
            L_1FB47BC:
            if (this.currentUnit == 0) goto L_1FB47F8;
            if (MEM8(this.currentUnit + 0x18) == 0) goto L_1FB47E0;
            Pixelfactor.IP.Engine.NpcPilot.UpdateWhenInActiveSector(this); // tail call
            return;
            L_1FB47E0:
            Pixelfactor.IP.Engine.NpcPilot.tickInactive(this, x1); // tail call
            return;
            L_1FB47F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FB47FC Offset: 0x1FB47FC
        public bool DestroyWhenNotNeeded()
        {
            if ((*(0x3B0B1B0) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1FB4848;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("{0}: Destroying because no controlled unit or not pilotting" /* string literal */);
            *(0x3B0B1B0) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1FB4848:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.currentUnit;
                goto L_1FB485C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.currentUnit;
            L_1FB485C:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) != 0) goto L_1FB48E4;
            if (this.DestroyWhenNotPilotting == 0) goto L_1FB4964;
            if (this.currentUnit == 0) {
                x0 = t1;
                goto L_1FB4974;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this.currentUnit + 0x88);
                goto L_1FB4894;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this.currentUnit + 0x88);
            L_1FB4894:
            t2 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t2 & 1) != 0) goto L_1FB48E4;
            if (this.currentUnit == 0) {
                x0 = t2;
                goto L_1FB4974;
            }
            if (MEM64(this.currentUnit + 0x88) == 0) {
                x0 = t2;
                goto L_1FB4974;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this.currentUnit + 0x88) + 0x140);
                x21 = this.person;
                goto L_1FB48D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(this.currentUnit + 0x88) + 0x140);
            x21 = this.person;
            L_1FB48D0:
            t3 = UnityEngine.Object.op_Inequality(x20, x21);
            if ((t3 & 1) == 0) goto L_1FB4964;
            L_1FB48E4:
            if (this.DestroyWhenNoUnit == 0) goto L_1FB4964;
            if (MEM32(typeof(Pixelfactor.IP.LogWrapper) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_1FB4904;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.LogWrapper));
            x20 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_1FB4904:
            t4 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t4 & 1) == 0) goto L_1FB4954;
            t5 = System.String.Format("{0}: Destroying because no controlled unit or not pilotting" /* string literal */, this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = t5;
                goto L_1FB4940;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = t5;
            L_1FB4940:
            Pixelfactor.IP.LogWrapper.Log(x20, this, 2);
            L_1FB4954:
            Pixelfactor.IP.Engine.NpcPilot.SafeDestroy(this);
            x0 = 1;
            goto L_1FB4968;
            L_1FB4964:
            x0 = 0;
            L_1FB4968:
            return x0;
            L_1FB4974:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FB4978 Offset: 0x1FB4978
        public void SafeDestroy()
        {
            if ((*(0x3B0B1B1) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1FB49AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B1B1) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1FB49AC:
            Pixelfactor.IP.Engine.NpcPilot.set_Fleet(this, 0);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.currentUnitComponents;
                goto L_1FB49CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.currentUnitComponents;
            L_1FB49CC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1FB4A3C;
            if (this.currentUnitComponents == 0) {
                x0 = this.currentUnitComponents;
                goto L_1FB4A60;
            }
            t2 = Pixelfactor.IP.Engine.UnitComponentHolder.get_PilotNpc(this.currentUnitComponents);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t2;
                goto L_1FB4A08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t2;
            L_1FB4A08:
            t3 = UnityEngine.Object.op_Equality(x20, this);
            if ((t3 & 1) == 0) goto L_1FB4A30;
            if (this.currentUnitComponents == 0) {
                x0 = this.currentUnitComponents;
                goto L_1FB4A60;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.set_PilotNpc(this.currentUnitComponents, 0);
            L_1FB4A30:
            Pixelfactor.IP.Engine.NpcPilot.set_CurrentUnit(this, 0);
            L_1FB4A3C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1FB4A4C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1FB4A4C:
            UnityEngine.Object.Destroy(this); // tail call
            return;
            L_1FB4A60:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FB1EE4 Offset: 0x1FB1EE4
        private void UpdateCommon(float elapsedTime)
        {
            if ((*(0x3B0B1B2) & 1) != 0) {
                f8 = f0;
                x1 = elapsedTime;
                x19 = this;
                goto L_1FB1F40;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveMineOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Npcs.NpcTargetScanner));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B1B2) = 1;
            f8 = f0;
            L_1FB1F40:
            if (this.hasStaticUnit != 0) {
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1FB1F58;
            }
            Pixelfactor.IP.Engine.NpcPilot.CreateRegroupOrderWhenSeparated(this);
            x22 = &slot(typeof(UnityEngine.Object));
            L_1FB1F58:
            Pixelfactor.IP.Engine.NpcPilot.StandDownFromCombatWhenRequired(this);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.fleet;
                goto L_1FB1F74;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.fleet;
            L_1FB1F74:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) goto L_1FB1FDC;
            if (this.targetScanner != 0) {
                x0 = this.targetScanner;
                goto L_1FB1FD0;
            }
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.Npcs.NpcTargetScanner));
            if (x0 == 0) goto L_1FB2224;
            Pixelfactor.IP.Engine.Npcs.NpcTargetScanner.ctor(x0, this);
            this.targetScanner = x0;
            IL2CPP_WRITE_BARRIER((this + 0x38), x0);
            if (this.targetScanner == 0) {
                x0 = this.targetScanner;
                goto L_1FB2224;
            }
            x0 = this.targetScanner;
            L_1FB1FD0:
            Pixelfactor.IP.Engine.Npcs.NpcTargetScanner.Update(x0, 0);
            L_1FB1FDC:
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1FB1FF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1FB1FF4:
            if (*(0x3B07B16) != 0) goto L_1FB2014;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1FB2014:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FB2028;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FB2028:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FB2224;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1FB2224;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) == 0) goto L_1FB2224;
            if (MEM8(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) + 0x1B) == 0) goto L_1FB2058;
            Pixelfactor.IP.Engine.NpcPilot.UpdateCombatTargetting(this, x1);
            L_1FB2058:
            if (this.currentUnitComponents == 0) {
                x0 = this.currentUnitComponents;
                goto L_1FB2224;
            }
            t2 = Pixelfactor.IP.Engine.UnitComponentHolder.get_IsDocked(this.currentUnitComponents);
            if ((t2 & 1) == 0) goto L_1FB20CC;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.combatTarget;
                goto L_1FB2080;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.combatTarget;
            L_1FB2080:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1FB2210;
            if (this.combatMode != 1) goto L_1FB2210;
            t4 = Pixelfactor.IP.Engine.NpcPilot.CanUndock(this);
            if ((t4 & 1) == 0) goto L_1FB2210;
            if (this.currentUnitComponents == 0) {
                x0 = this.currentUnitComponents;
                goto L_1FB2224;
            }
            return Pixelfactor.IP.Engine.UnitComponentHolder.UndockIfDocked(this.currentUnitComponents); // tail call
            L_1FB20CC:
            if (this.hasStaticUnit != 0) goto L_1FB2198;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.fleet;
                goto L_1FB20E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.fleet;
            L_1FB20E8:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1FB2158;
            }
            if (this.fleet == 0) {
                x0 = t5;
                goto L_1FB2224;
            }
            if (MEM32(this.fleet + 0x130) > 1) {
                x0 = t5;
                goto L_1FB2158;
            }
            if (MEM64(this.fleet + 0x110) == 0) {
                x0 = t5;
                x1 = MEM64(this.fleet + 0x110);
                goto L_1FB2158;
            }
            if (MEM8(MEM64(MEM64(this.fleet + 0x110)) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveMineOrder) + 0x12C)) {
                x0 = t5;
                x1 = MEM64(this.fleet + 0x110);
                goto L_1FB2158;
            }
            if (MEM64((MEM64(MEM64(MEM64(this.fleet + 0x110)) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveMineOrder) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveMineOrder)) {
                x0 = t5;
                x1 = MEM64(this.fleet + 0x110);
                goto L_1FB2158;
            }
            Pixelfactor.IP.Engine.NpcPilot.UpdateMining(this, MEM64(this.fleet + 0x110), x2);
            L_1FB2158:
            if (this.currentUnitComponents == 0) goto L_1FB2224;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(this.currentUnitComponents + 0xC8);
                goto L_1FB2174;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(this.currentUnitComponents + 0xC8);
            L_1FB2174:
            t6 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t6 & 1) == 0) goto L_1FB2198;
            if (this.cargoCollector == 0) {
                x0 = this.cargoCollector;
                goto L_1FB2224;
            }
            Pixelfactor.IP.Engine.Npcs.NpcCargoCollector.Update(this.cargoCollector);
            L_1FB2198:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.combatTarget;
                goto L_1FB21AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.combatTarget;
            L_1FB21AC:
            t7 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t7 & 1) == 0) goto L_1FB21C8;
            Pixelfactor.IP.Engine.NpcPilot.UpdateTurretAutoLoad(this);
            L_1FB21C8:
            t8 = Pixelfactor.IP.Engine.NpcPilot.get_HasCombatTargetOrGroupInCombat(this);
            if ((t8 & 1) == 0) goto L_1FB21DC;
            Pixelfactor.IP.Engine.NpcPilot.UpdateCombat(this);
            L_1FB21DC:
            if (this.Engine == 0) {
                x0 = this.Engine;
                goto L_1FB2224;
            }
            t9 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(this.Engine);
            if (t9 == 0) {
                x0 = t9;
                goto L_1FB2224;
            }
            if (MEM8(t9 + 0x33C) == 0) goto L_1FB2210;
            Pixelfactor.IP.Engine.NpcPilot.UpdateCloaking(this); // tail call
            return;
            L_1FB2210:
            return;
            L_1FB2224:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FB5254 Offset: 0x1FB5254
        private bool CanUndock()
        {
            if ((*(0x3B0B1B3) & 1) != 0) {
                x19 = this;
                goto L_1FB5280;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B1B3) = 1;
            L_1FB5280:
            t1 = UnityEngine.Time.get_time();
            if (t1 > this.dockCoolDownTime) goto L_1FB529C;
            x0 = 0;
            goto L_1FB52EC;
            L_1FB529C:
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.fleet;
                goto L_1FB52B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.fleet;
            L_1FB52B8:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1FB52E8;
            if (this.fleet == 0) {
                x0 = this.fleet;
                goto L_1FB52F8;
            }
            return Pixelfactor.IP.Engine.Fleet.RequestUndock(this.fleet, this); // tail call
            L_1FB52E8:
            x0 = 1;
            L_1FB52EC:
            return x0;
            L_1FB52F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FB4EE0 Offset: 0x1FB4EE0
        private void UpdateMining(ActiveMineOrder mineOrder, float elapsedTime)
        {
            if ((*(0x3B0B1B4) & 1) != 0) {
                x0 = this;
                x1 = mineOrder;
                x19 = mineOrder;
                x2 = elapsedTime;
                x20 = this;
                goto L_1FB4F10;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B1B4) = 1;
            L_1FB4F10:
            if (mineOrder == 0) goto L_1FB4FA4;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(mineOrder + 0x60);
                goto L_1FB4F30;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(mineOrder + 0x60);
            L_1FB4F30:
            t1 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t1 & 1) != 0) goto L_1FB4F84;
            if (MEM64(mineOrder + 0x60) == 0) {
                x0 = t1;
                goto L_1FB4FA4;
            }
            if (MEM8(MEM64(mineOrder + 0x60) + 0x30) == 0) goto L_1FB4F84;
            if (MEM32(mineOrder + 0x70) != 2) goto L_1FB4F84;
            t2 = Pixelfactor.IP.Engine.NpcPilot.UseActiveMining(this);
            if ((t2 & 1) == 0) goto L_1FB4F90;
            Pixelfactor.IP.Engine.NpcPilot.UpdateMiningWhenActive(this, MEM64(mineOrder + 0x60), mineOrder, x3); // tail call
            return;
            L_1FB4F84:
            return;
            L_1FB4F90:
            Pixelfactor.IP.Engine.NpcPilot.UpdateMiningWhenInactive(this, MEM64(mineOrder + 0x60), mineOrder, x3); // tail call
            return;
            L_1FB4FA4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FB53C8 Offset: 0x1FB53C8
        private void UpdateMiningWhenActive(float elapsedTime, Unit mineTarget, ActiveMineOrder mineOrder)
        {
            if ((*(0x3B0B1B5) & 1) != 0) {
                x1 = elapsedTime;
                x19 = this;
                x2 = mineTarget;
                x20 = mineTarget;
                x21 = elapsedTime;
                x3 = mineOrder;
                goto L_1FB5438;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.LaserTurretComponent));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TurretComponent>.GetEnumerator()));
            *(0x3B0B1B5) = 1;
            L_1FB5438:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            t1 = UnityEngine.Time.get_time();
            if (t1 <= this.componentUseCooldownTime) goto L_1FB5548;
            if (this.currentUnitComponents == 0) goto L_1FB556C;
            if (MEM64(this.currentUnitComponents + 0x178) == 0) {
                x0 = MEM64(this.currentUnitComponents + 0x178);
                goto L_1FB556C;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.currentUnitComponents + 0x178));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t2;
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.MoveNext()));
            x25 = &slot(typeof(Pixelfactor.IP.Engine.UnitComponents.LaserTurretComponent));
            L_1FB54A0:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1FB553C;
            }
            if (0x3b0b000 == 0) {
                x0 = t3;
                x22 = 0x3b0b000;
                goto L_1FB5560;
            }
            t4 = Pixelfactor.IP.Engine.UnitComponents.TurretComponent.get_IsMiningLaser(0x3b0b000);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1FB54A0;
            }
            if (MEM8(*(0x3B0B000) + 0x12C) < MEM8(MEM64(x25) + 0x12C)) {
                x1 = MEM64(x25);
                x22 = 0x3b0b000;
                goto L_1FB5564;
            }
            if (MEM64((MEM64(*(0x3B0B000) + 0xC8) + MEM8(MEM64(x25) + 0x12C)) - 0x8) != MEM64(x25)) {
                x1 = MEM64(x25);
                x22 = 0x3b0b000;
                goto L_1FB5564;
            }
            t5 = INDIRECT_CALL(MEM64(*(0x3B0B000) + 0x2F8))(0x3b0b000, elapsedTime, 0, MEM64(*(0x3B0B000) + 0x300), x4, x5, x6, x7);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1FB54A0;
            }
            t6 = Pixelfactor.IP.Engine.UnitComponents.TurretComponent.Fire(0x3b0b000, elapsedTime);
            if (mineTarget == 0) {
                x0 = t6;
                goto L_1FB5570;
            }
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.set_IsIdle(mineTarget, 0);
            Pixelfactor.IP.Engine.NpcPilot.UpdateNextComponentUseCooldownTimeForWeaponsFire(this);
            L_1FB553C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1FB5548:
            return;
            L_1FB5560:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FB5564:
            il2cpp_helper_0xB0EE7C(x22);
            L_1FB556C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FB5570:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FB558C;
            L_1FB558C:
            if (x1 != 1) {
                x19 = x0;
                goto L_1FB55C0;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t7) == 0) goto L_1FB5548;
            il2cpp_helper_0xAF5570(MEM64(t7));
            x19 = x0;
            L_1FB55C0:
            x20 = 0;
            goto L_1FB55CC;
            L_1FB55CC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1FB55E4;
            _Unwind_Resume(x19);
            L_1FB55E4:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FB5D10 Offset: 0x1FB5D10
        public static float CalculateMineTurretDamage(LaserTurretComponent mineTurret, float chargedEnergy)
        {
            if (mineTurret == 0) {
                x0 = mineTurret;
                x1 = chargedEnergy;
                goto L_1FB5D44;
            }
            if (MEM64(mineTurret + 0x80) == 0) {
                x0 = MEM64(mineTurret + 0x80);
                goto L_1FB5D44;
            }
            t1 = Pixelfactor.IP.Engine.UnitComponents.TurretClass.GetRandomDamageFromEnergy(MEM64(mineTurret + 0x80), 0);
            if (MEM64(mineTurret + 0x80) == 0) goto L_1FB5D44;
            return x0;
            L_1FB5D44:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FB55F0 Offset: 0x1FB55F0
        private void UpdateMiningWhenInactive(float elapsedTime, Unit mineTarget, ActiveMineOrder mineOrder)
        {
            local_48 = mineTarget;
            if ((*(0x3B0B1B6) & 1) != 0) {
                x0 = this;
                x1 = elapsedTime;
                x2 = mineTarget;
                x20 = elapsedTime;
                x21 = this;
                x3 = mineOrder;
                goto L_1FB5694;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.LaserTurretComponent));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TurretComponent>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B1B6) = 1;
            L_1FB5694:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.currentUnitComponents == 0) goto L_1FB5A84;
            if (MEM64(this.currentUnitComponents + 0x178) == 0) {
                x0 = MEM64(this.currentUnitComponents + 0x178);
                goto L_1FB5A84;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.currentUnitComponents + 0x178));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x27 = &slot(typeof(UnityEngine.Object));
            x28 = &slot(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.MoveNext()));
            L_1FB56E8:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FB5A18;
            }
            if (x22 == 0) {
                x0 = t2;
                goto L_1FB5A54;
            }
            t3 = Pixelfactor.IP.Engine.UnitComponents.TurretComponent.get_IsMiningLaser(x22);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1FB56E8;
            }
            if (MEM8(MEM64(x22) + 0x12C) < MEM8(local_b0 + 0x12C)) {
                x1 = local_b0;
                goto L_1FB5A58;
            }
            if (MEM64((MEM64(MEM64(x22) + 0xC8) + MEM8(local_b0 + 0x12C)) - 0x8) != local_b0) {
                x1 = local_b0;
                goto L_1FB5A58;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(x22) + 0x2E8))(x22, MEM64(MEM64(x22) + 0x2F0), x2, x3, x4, x5, x6, x7);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1FB56E8;
            }
            if (elapsedTime == 0) {
                x0 = t4;
                goto L_1FB5A6C;
            }
            t5 = INDIRECT_CALL(MEM64(MEM64(elapsedTime) + 0x1B8))(elapsedTime, MEM64(MEM64(elapsedTime) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (this.currentUnit == 0) {
                x0 = this.currentUnit;
                goto L_1FB5A70;
            }
            t6 = INDIRECT_CALL(MEM64(MEM64(this.currentUnit) + 0x1B8))(this.currentUnit, MEM64(MEM64(this.currentUnit) + 0x1C0), x2, x3, x4, x5, x6, x7);
            t7 = Pixelfactor.Maths.GetDistanceIgnoreY(0, x1);
            t8 = Pixelfactor.IP.Engine.UnitComponents.TurretComponent.IsTargetInFiringRange(x22, 1, 0);
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_1FB56E8;
            }
            if (mineTarget == 0) {
                x0 = mineTarget;
                goto L_1FB5A74;
            }
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.set_IsIdle(mineTarget, 0);
            if (MEM64(x22 + 0x78) == 0) goto L_1FB5A78;
            if (MEM8(MEM64(x22 + 0x78) + 0x9D) == 0) goto L_1FB57F8;
            if (this.currentUnitComponents == 0) {
                x0 = this.currentUnitComponents;
                goto L_1FB5A88;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.RegisterWeaponsFire(this.currentUnitComponents);
            L_1FB57F8:
            Pixelfactor.IP.Engine.UnitComponents.ComponentBase.RemoveCharge(x22);
            Pixelfactor.IP.Engine.NpcPilot.CalculateMineTurretDamage(x22, x1);
            if (MEM64(elapsedTime + 0x78) == 0) goto L_1FB5A7C;
            t9 = Pixelfactor.IP.Engine.Asteroid.RegisterDamage(MEM64(elapsedTime + 0x78), 0);
            if ((t9 & 1) == 0) {
                x0 = t9;
                goto L_1FB56E8;
            }
            if (MEM64(elapsedTime + 0x78) == 0) {
                x0 = MEM64(elapsedTime + 0x78);
                goto L_1FB5A90;
            }
            t10 = Pixelfactor.IP.Engine.Asteroid.GetRandomCargoYieldType(MEM64(elapsedTime + 0x78));
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x22 = t10;
                goto L_1FB5850;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x22 = t10;
            L_1FB5850:
            t11 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t11 & 1) == 0) {
                x0 = t11;
                goto L_1FB56E8;
            }
            if (this.fleet == 0) {
                x0 = t11;
                goto L_1FB5A94;
            }
            if (MEM64(this.fleet + 0x168) == 0) {
                x0 = t11;
                goto L_1FB5A98;
            }
            if (MEM64(MEM64(this.fleet + 0x168) + 0x18) == 0) {
                x0 = MEM64(MEM64(this.fleet + 0x168) + 0x18);
                goto L_1FB5A9C;
            }
            t12 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(MEM64(MEM64(this.fleet + 0x168) + 0x18));
            if (MEM64(elapsedTime + 0x78) == 0) {
                x0 = MEM64(elapsedTime + 0x78);
                goto L_1FB5AA0;
            }
            t13 = Pixelfactor.IP.Engine.Asteroid.GetRandomYieldQuantity(MEM64(elapsedTime + 0x78));
            if (MEM64(elapsedTime + 0x78) == 0) {
                x0 = MEM64(elapsedTime + 0x78);
                goto L_1FB5AA4;
            }
            Pixelfactor.IP.Engine.Asteroid.DecreaseYieldAndDestroyIfDepleted(MEM64(elapsedTime + 0x78), t13);
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x23 = t13;
                x24 = t12;
                x25 = this.fleet;
                goto L_1FB58C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x23 = t13;
            x24 = t12;
            x25 = this.fleet;
            L_1FB58C4:
            t14 = UnityEngine.Object.op_Inequality(x25, 0);
            if ((t14 & 1) == 0) {
                x0 = t14;
                goto L_1FB59FC;
            }
            if (this.fleet == 0) {
                x0 = t14;
                goto L_1FB5A8C;
            }
            if (MEM64(this.fleet + 0x128) == 0) {
                x0 = t14;
                goto L_1FB5AA8;
            }
            t15 = UnityEngine.Random.Range(0, MEM32(MEM64(this.fleet + 0x128) + 0x18));
            if (this.fleet == 0) {
                x0 = t15;
                goto L_1FB5AAC;
            }
            if (MEM64(this.fleet + 0x128) == 0) {
                x0 = t15;
                goto L_1FB5AB0;
            }
            x0 = t15;
            x19 = 0;
            x24 = t15;
            x8 = MEM64(this.fleet + 0x128);
            L_1FB5910:
            if (x23 < 1) goto L_1FB56E8;
            if (x19 >= MEM32(x8 + 0x18)) goto L_1FB56E8;
            t16 = System.Collections.Generic.List<object>.get_Item(x8, x24);
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x25 = t16;
                goto L_1FB5950;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x25 = t16;
            L_1FB5950:
            t17 = UnityEngine.Object.op_Inequality(x25, 0);
            if ((t17 & 1) == 0) {
                x0 = t17;
                goto L_1FB59D4;
            }
            if (x25 == 0) {
                x0 = t17;
                goto L_1FB5A68;
            }
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x26 = MEM64(x25 + 0xC8);
                goto L_1FB597C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x26 = MEM64(x25 + 0xC8);
            L_1FB597C:
            t18 = UnityEngine.Object.op_Inequality(x26, 0);
            if ((t18 & 1) == 0) {
                x0 = t18;
                goto L_1FB59D4;
            }
            if (MEM64(x25 + 0xC8) == 0) {
                x0 = MEM64(x25 + 0xC8);
                goto L_1FB5A80;
            }
            t19 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.GetFreeSpaceFor(MEM64(x25 + 0xC8), x22);
            if ((x23 < t19 ? x23 : t19) < 1) {
                x0 = t19;
                goto L_1FB59D4;
            }
            if (MEM64(x25 + 0xC8) == 0) {
                x0 = MEM64(x25 + 0xC8);
                goto L_1FB5AB4;
            }
            t20 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.AddToCargo(MEM64(x25 + 0xC8), x22, (x23 < t19 ? x23 : t19), 1);
            x0 = t20;
            x23 = (x23 - (x23 < t19 ? x23 : t19));
            L_1FB59D4:
            if (this.fleet == 0) goto L_1FB5A60;
            if (MEM64(this.fleet + 0x128) == 0) goto L_1FB5A64;
            x19 = (x19 + 1);
            x24 = ((x24 + 1) < MEM32(MEM64(this.fleet + 0x128) + 0x18) ? (x24 + 1) : 0);
            x8 = MEM64(this.fleet + 0x128);
            goto L_1FB5910;
            L_1FB59FC:
            if (x24 == 0) goto L_1FB5AB8;
            t21 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.AddToCargoIfFits(x24, x22, x23);
            x0 = t21;
            goto L_1FB56E8;
            L_1FB5A18:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1FB5A2C:
            return;
            L_1FB5A54:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FB5A58:
            il2cpp_helper_0xB0EE7C(x22);
            L_1FB5A60:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FB5A64:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FB5A68:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FB5A6C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FB5A70:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FB5A74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FB5A78:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FB5A7C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FB5A80:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FB5A84:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FB5A88:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FB5A8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FB5A90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FB5A94:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FB5A98:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FB5A9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FB5AA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FB5AA4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FB5AA8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FB5AAC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FB5AB0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FB5AB4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FB5AB8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FB5B8C;
            L_1FB5B8C:
            if (x1 != 1) {
                x19 = x0;
                goto L_1FB5BC8;
            }
            t22 = __cxa_begin_catch(x0);
            t23 = __cxa_end_catch(t22);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t22) == 0) goto L_1FB5A2C;
            il2cpp_helper_0xAF5570(MEM64(t22));
            x19 = x0;
            L_1FB5BC8:
            x20 = 0;
            goto L_1FB5BD4;
            L_1FB5BD4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1FB5BF4;
            _Unwind_Resume(x19);
            L_1FB5BF4:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FB5320 Offset: 0x1FB5320
        private bool UseActiveMining()
        {
            if ((*(0x3B0B1B7) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1FB534C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B1B7) = 1;
            L_1FB534C:
            if (this.currentUnit == 0) goto L_1FB53C4;
            if (MEM8(this.currentUnit + 0x18) == 0) goto L_1FB53B4;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = MEM64(this.currentUnit + 0x70);
                x20 = this.currentUnit;
                goto L_1FB5378;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = MEM64(this.currentUnit + 0x70);
            x20 = this.currentUnit;
            L_1FB5378:
            t1 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t1 & 1) == 0) goto L_1FB53B4;
            if (MEM64(x20 + 0x70) == 0) {
                x0 = t1;
                goto L_1FB53C4;
            }
            if (MEM32(MEM64(x20 + 0x70) + 0x64) == 0) {
                x0 = 1;
                goto L_1FB53B8;
            }
            if (MEM32(MEM64(x20 + 0x70) + 0x64) < 0) {
                x0 = 1;
                goto L_1FB53B8;
            }
            L_1FB53B4:
            x0 = 0;
            L_1FB53B8:
            return x0;
            L_1FB53C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FB4A64 Offset: 0x1FB4A64
        private void CreateRegroupOrderWhenSeparated()
        {
            if ((*(0x3B0B1B8) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1FB4ACC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<Fleet>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<JoinFleetOrder>()));
            IL2CPP_RUNTIME_CLASS_INIT("Separated from my fleet. Sector: {0} FleetSector: {1}. Joining..." /* string literal */);
            *(0x3B0B1B8) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1FB4ACC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.fleet;
                goto L_1FB4AE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.fleet;
            L_1FB4AE0:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1FB4C9C;
            t2 = Pixelfactor.IP.Engine.NpcPilot.get_IsFleetLeader(this);
            if ((t2 & 1) != 0) goto L_1FB4C9C;
            t3 = Pixelfactor.IP.Engine.NpcPilot.CheckIfSeparatedFromGroup(this);
            if ((t3 & 1) == 0) goto L_1FB4C9C;
            t4 = Pixelfactor.IP.Engine.NpcPilot.get_Sector(this);
            if (this.fleet == 0) {
                x0 = t4;
                goto L_1FB4CAC;
            }
            t5 = System.String.Format("Separated from my fleet. Sector: {0} FleetSector: {1}. Joining..." /* string literal */, t4, MEM64(this.fleet + 0x20));
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = t5;
                x21 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<Fleet>()));
                goto L_1FB4B60;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = t5;
            x21 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<Fleet>()));
            L_1FB4B60:
            UnityEngine.Debug.LogWarning(x20, this);
            t6 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>();
            if (this.currentUnit == 0) {
                x0 = t6;
                goto L_1FB4CAC;
            }
            if (t6 == 0) {
                x0 = t6;
                goto L_1FB4CAC;
            }
            Pixelfactor.IP.Engine.SectorObject.set_Sector(t6, MEM64(this.currentUnit + 0x20));
            Pixelfactor.IP.Engine.Fleet.Init(t6);
            if (this.fleet == 0) goto L_1FB4CAC;
            Pixelfactor.IP.Engine.Fleet.set_Faction(t6, MEM64(this.fleet + 0x148));
            t7 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>();
            if (t7 == 0) {
                x0 = t7;
                goto L_1FB4CAC;
            }
            MEM64(t7 + 0x58) = this.fleet;
            IL2CPP_WRITE_BARRIER((t7 + 0x58), this.fleet);
            t8 = UnityEngine.Component.get_transform(t7);
            t9 = UnityEngine.Component.get_transform(t6);
            if (t8 == 0) {
                x0 = t9;
                goto L_1FB4CAC;
            }
            UnityEngine.Transform.SetParent(t8, t9);
            t10 = UnityEngine.Component.get_transform(t7);
            if (*(0x3B0666F) != 0) {
                x0 = t10;
                x20 = t6;
                x21 = t7;
                x22 = t10;
                goto L_1FB4C40;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            x20 = t6;
            x21 = t7;
            x22 = t10;
            L_1FB4C40:
            if (x22 == 0) goto L_1FB4CAC;
            UnityEngine.Transform.set_localPosition(x22, 0);
            MEM32(x21 + 0x38) = 1;
            Pixelfactor.IP.Engine.NpcPilot.set_Fleet(this, x20);
            Pixelfactor.IP.Engine.Fleet.EnqueueOrder(x20, x21, 1); // tail call
            return;
            L_1FB4C9C:
            return;
            L_1FB4CAC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FB4CB0 Offset: 0x1FB4CB0
        private void StandDownFromCombatWhenRequired()
        {
            if ((*(0x3B0B1B9) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1FB4CE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B1B9) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1FB4CE4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.fleet;
                goto L_1FB4CF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.fleet;
            L_1FB4CF8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1FB4D6C;
            if (this.combatMode != 1) goto L_1FB4D30;
            if (this.fleet == 0) {
                x0 = t1;
                goto L_1FB4D8C;
            }
            if (MEM32(this.fleet + 0x130) == 5) goto L_1FB4D30;
            this.combatMode = 0;
            L_1FB4D30:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.combatTarget;
                goto L_1FB4D44;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.combatTarget;
            L_1FB4D44:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1FB4D6C;
            if (this.fleet == 0) {
                x0 = this.fleet;
                goto L_1FB4D8C;
            }
            t3 = Pixelfactor.IP.Engine.Fleet.AllowAttack(this.fleet);
            if ((t3 & 1) == 0) goto L_1FB4D78;
            L_1FB4D6C:
            return;
            L_1FB4D78:
            Pixelfactor.IP.Engine.NpcPilot.set_CombatTarget(this, 0); // tail call
            return;
            L_1FB4D8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FB3B68 Offset: 0x1FB3B68
        private void UpdateTurn()
        {
            if (this.currentUnit == 0) {
                x0 = this;
                goto L_1FB3BD8;
            }
            if (MEM8(this.currentUnit + 0xB1) == 0) goto L_1FB3BCC;
            if (MEM64(this.currentUnit + 0x70) == 0) goto L_1FB3BD8;
            Pixelfactor.IP.Engine.NpcPilot.ControlUnitTurn(this, MEM64(MEM64(this.currentUnit + 0x70) + 0xC8));
            if (MEM64(MEM64(this.currentUnit + 0x70) + 0xC8) == 0) goto L_1FB3BD8;
            if (MEM32(MEM64(MEM64(this.currentUnit + 0x70) + 0xC8) + 0x1C) == this.newDesiredTurn) goto L_1FB3BCC;
            Pixelfactor.IP.Engine.NpcPilot.GetShipNewDesiredTurn(this, MEM64(MEM64(this.currentUnit + 0x70) + 0xC8));
            Pixelfactor.IP.Engine.ActiveUnitShip.set_DesiredTurn(MEM64(MEM64(this.currentUnit + 0x70) + 0xC8), 0); // tail call
            return;
            L_1FB3BCC:
            return;
            L_1FB3BD8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FB5E1C Offset: 0x1FB5E1C
        private float GetShipNewDesiredTurn(ActiveUnitShip activeUnitShip)
        {
            if (activeUnitShip == 0) {
                x0 = this;
                x1 = activeUnitShip;
                goto L_1FB5E98;
            }
            if (this.Engine == 0) goto L_1FB5E98;
            t1 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(this.Engine);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FB5E98;
            }
            t2 = UnityEngine.Time.get_deltaTime();
            if (f1 <= (MEM32(t1 + 0x338) * t2)) {
                f8 = this.newDesiredTurn;
                goto L_1FB5E84;
            }
            f8 = (MEM32(activeUnitShip + 0x1C) + (((this.newDesiredTurn - MEM32(activeUnitShip + 0x1C)) >= 0 ? ? : ?) * (MEM32(t1 + 0x338) * t2)));
            L_1FB5E84:
            return x0;
            L_1FB5E98:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FB4FA8 Offset: 0x1FB4FA8
        private void UpdateCombat()
        {
            if ((*(0x3B0B1BA) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1FB4FDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B1BA) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1FB4FDC:
            Pixelfactor.IP.Engine.NpcPilot.CreateCombatNavigatorIfNull(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.combatTarget;
                goto L_1FB4FF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.combatTarget;
            L_1FB4FF8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1FB50A0;
            Pixelfactor.IP.Engine.NpcPilot.UpdateLastKnownCombatTargetPosition(this);
            t2 = Pixelfactor.IP.Engine.NpcPilot.IsTargetValid(this, this.combatTarget);
            if ((t2 & 1) == 0) goto L_1FB5078;
            if (this.combatTarget == 0) {
                x0 = t2;
                goto L_1FB50C8;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this.combatTarget + 0xA8);
                x21 = this.combatTargetFaction;
                goto L_1FB5044;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this.combatTarget + 0xA8);
            x21 = this.combatTargetFaction;
            L_1FB5044:
            t3 = UnityEngine.Object.op_Inequality(x20, x21);
            if ((t3 & 1) != 0) goto L_1FB5078;
            if (this.person == 0) {
                x0 = this.person;
                goto L_1FB50C8;
            }
            t4 = Pixelfactor.IP.Engine.Person.get_IsInActiveSector(this.person);
            if ((t4 & 1) == 0) goto L_1FB5084;
            t5 = Pixelfactor.IP.Engine.NpcPilot.IsCombatTargetOutOfDetectionRange(this);
            if ((t5 & 1) == 0) goto L_1FB5084;
            L_1FB5078:
            Pixelfactor.IP.Engine.NpcPilot.set_CombatTarget(this, 0);
            L_1FB5084:
            if (this.currentUnit == 0) {
                x0 = this.currentUnit;
                goto L_1FB50C8;
            }
            t6 = Pixelfactor.IP.Engine.Unit.get_IsFullyDecloaked(this.currentUnit);
            if ((t6 & 1) == 0) goto L_1FB50A0;
            Pixelfactor.IP.Engine.NpcPilot.ControlWeaponsInCombat(this);
            L_1FB50A0:
            if (this.hasStaticUnit == 0) goto L_1FB50B4;
            return;
            L_1FB50B4:
            if (this.combatNavigator == 0) {
                x0 = this.combatNavigator;
                goto L_1FB50C8;
            }
            Pixelfactor.IP.Engine.AICombatNavigator.Tick(this.combatNavigator); // tail call
            return;
            L_1FB50C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FB5F80 Offset: 0x1FB5F80
        private bool IsCombatTargetOutOfDetectionRange()
        {
            if ((*(0x3B0B1BB) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1FB5FC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            *(0x3B0B1BB) = 1;
            L_1FB5FC0:
            if (this.currentUnit == 0) goto L_1FB61B8;
            if (MEM64(this.currentUnit + 0xA8) == 0) goto L_1FB61B8;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this.currentUnit + 0xA8) + 0xA0);
                x21 = this.combatTarget;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1FB5FF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = MEM64(MEM64(this.currentUnit + 0xA8) + 0xA0);
            x21 = this.combatTarget;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1FB5FF0:
            if (*(0x3B07B16) != 0) {
                x23 = 0x3b07000;
                goto L_1FB6010;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x23 = 0x3b07000;
            L_1FB6010:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1FB6024;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1FB6024:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FB61B8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1FB61B8;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x120) == 0) goto L_1FB61B8;
            local_8 = 0;
            System.Nullable<float>.ctor((sp + 8), methodof(System.Nullable<float>..ctor()));
            if (x20 == 0) goto L_1FB61B8;
            t1 = Pixelfactor.IP.Engine.Factions.FactionIntel.IsUnitDiscoveredOrOwned(x20, x21, 0);
            if ((t1 & 1) == 0) goto L_1FB6198;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1FB6088;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1FB6088:
            if (MEM8(x23 + 0xB16) != 0) goto L_1FB60A4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x23 + 0xB16) = 1;
            L_1FB60A4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1FB60B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1FB60B8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FB61B8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1FB61B8;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) == 0) goto L_1FB61B8;
            if (MEM8(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) + 0xD9) == 0) goto L_1FB61A0;
            t2 = Pixelfactor.IP.Engine.Factions.FactionIntel.IsStaticOrTreatAsStatic(this.combatTarget);
            if ((t2 & 1) != 0) goto L_1FB61A0;
            t3 = Pixelfactor.IP.Engine.Factions.FactionIntelProcessor.IsTargetOutOfDetectionRange(this.currentUnit, this.combatTarget, 0);
            if ((t3 & 1) == 0) goto L_1FB61A0;
            if (this.currentUnit == 0) {
                x0 = t3;
                goto L_1FB61B8;
            }
            if (MEM64(this.currentUnit + 0xA8) == 0) {
                x0 = t3;
                goto L_1FB61B8;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = this.combatTarget;
                x20 = MEM64(MEM64(this.currentUnit + 0xA8) + 0xA0);
                goto L_1FB612C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = this.combatTarget;
            x20 = MEM64(MEM64(this.currentUnit + 0xA8) + 0xA0);
            L_1FB612C:
            if (MEM8(x23 + 0xB16) != 0) goto L_1FB6148;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x23 + 0xB16) = 1;
            L_1FB6148:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1FB615C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1FB615C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FB61B8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1FB61B8;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x120) == 0) goto L_1FB61B8;
            if (x20 == 0) goto L_1FB61B8;
            Pixelfactor.IP.Engine.Factions.FactionIntel.ChangeTimeOfDiscovery(x20, x19, 0);
            L_1FB6198:
            x0 = 1;
            goto L_1FB61A4;
            L_1FB61A0:
            x0 = 0;
            L_1FB61A4:
            return x0;
            L_1FB61B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FB61BC Offset: 0x1FB61BC
        private void ControlWeaponsInCombat()
        {
            if ((*(0x3B0B1BC) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1FB6200;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TurretComponent>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B1BC) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1FB6200:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.combatTarget;
                goto L_1FB6214;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.combatTarget;
            L_1FB6214:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1FB637C;
            }
            if (this.currentUnitComponents == 0) {
                x0 = t1;
                goto L_1FB6428;
            }
            if (this.lastCombatTargetDistance >= 0) {
                x0 = t1;
                goto L_1FB637C;
            }
            if (this.Engine == 0) {
                x0 = this.Engine;
                goto L_1FB6428;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(this.Engine);
            if (t2 == 0) {
                x0 = t2;
                goto L_1FB6428;
            }
            if (MEM8(t2 + 0x350) == 0) {
                x0 = t2;
                goto L_1FB6324;
            }
            if (this.currentUnitComponents == 0) {
                x0 = t2;
                goto L_1FB6428;
            }
            if (MEM64(this.currentUnitComponents + 0x178) == 0) {
                x0 = t2;
                goto L_1FB6428;
            }
            if (MEM32(MEM64(this.currentUnitComponents + 0x178) + 0x18) == 0) goto L_1FB6418;
            if (this.lowCapacitorCooldownActive == 0) {
                x0 = t2;
                goto L_1FB62CC;
            }
            t3 = UnityEngine.Time.get_time();
            if (t3 > this.lowCapacitorCooldownTime) goto L_1FB62BC;
            if (this.currentUnit == 0) goto L_1FB6428;
            if (MEM64(this.currentUnit + 0x88) == 0) goto L_1FB6428;
            if (MEM64(MEM64(this.currentUnit + 0x88) + 0xC0) == 0) {
                x0 = MEM64(MEM64(this.currentUnit + 0x88) + 0xC0);
                goto L_1FB6428;
            }
            t4 = Pixelfactor.IP.Engine.UnitComponents.CapacitorComponent.get_ChargeNormalized(MEM64(MEM64(this.currentUnit + 0x88) + 0xC0));
            if (t4 <= this.lowCapacitorCooldownCharge) goto L_1FB6324;
            L_1FB62BC:
            if (this.lowCapacitorCooldownActive == 0) goto L_1FB6324;
            this.lowCapacitorCooldownActive = 0;
            goto L_1FB6324;
            L_1FB62CC:
            if (this.currentUnit == 0) goto L_1FB6428;
            if (MEM8(this.currentUnit + 0x18) == 0) goto L_1FB62E8;
            Pixelfactor.IP.Engine.NpcPilot.UpdateCombatFiringWhenActive(this);
            goto L_1FB62F0;
            L_1FB62E8:
            Pixelfactor.IP.Engine.NpcPilot.UpdateCombatFiringWhenInactive(this);
            L_1FB62F0:
            if (this.currentUnitComponents == 0) goto L_1FB6428;
            if (MEM64(this.currentUnitComponents + 0xC0) == 0) {
                x0 = MEM64(this.currentUnitComponents + 0xC0);
                goto L_1FB6428;
            }
            t5 = Pixelfactor.IP.Engine.UnitComponents.CapacitorComponent.get_ChargeNormalized(MEM64(this.currentUnitComponents + 0xC0));
            if (t5 >= 0) goto L_1FB6324;
            Pixelfactor.IP.Engine.NpcPilot.set_LowCapacitorCooldownActive(this, 1);
            L_1FB6324:
            if (this.currentUnit == 0) goto L_1FB6428;
            if (MEM8(this.currentUnit + 0x18) == 0) goto L_1FB637C;
            t6 = UnityEngine.Time.get_time();
            if (t6 <= this.nextMineSolutionCalc) goto L_1FB637C;
            Pixelfactor.IP.Engine.NpcPilot.UpdateMineTurretFiring(this);
            t7 = UnityEngine.Time.get_time();
            if (this.Engine == 0) {
                x0 = this.Engine;
                goto L_1FB6428;
            }
            t8 = Pixelfactor.IP.Engine.EngineASX.get_PerformanceSettings(this.Engine);
            if (t8 == 0) {
                x0 = t8;
                goto L_1FB6428;
            }
            this.nextMineSolutionCalc = (t7 + MEM32(t8 + 0x5C));
            x0 = t8;
            L_1FB637C:
            if (this.currentUnit == 0) goto L_1FB6428;
            if (MEM8(this.currentUnit + 0x18) == 0) goto L_1FB6418;
            if (this.currentUnitComponents == 0) goto L_1FB6428;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this.currentUnitComponents + 0x180);
                goto L_1FB63A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this.currentUnitComponents + 0x180);
            L_1FB63A8:
            t9 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t9 & 1) == 0) goto L_1FB6418;
            t10 = UnityEngine.Time.get_time();
            if (t10 <= this.componentUseCooldownTime) goto L_1FB6418;
            if (this.Engine == 0) {
                x0 = this.Engine;
                goto L_1FB6428;
            }
            t11 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(this.Engine);
            if (t11 == 0) {
                x0 = t11;
                goto L_1FB6428;
            }
            if (MEM64(t11 + 0x2B8) == 0) {
                x0 = t11;
                goto L_1FB6428;
            }
            if (MEM64(MEM64(t11 + 0x2B8) + 0x20) == 0) {
                x0 = t11;
                goto L_1FB6428;
            }
            if (MEM64(MEM64(MEM64(t11 + 0x2B8) + 0x20) + 0x18) == 0) {
                x0 = t11;
                x1 = MEM64(MEM64(MEM64(t11 + 0x2B8) + 0x20) + 0x18);
                goto L_1FB6428;
            }
            if (MEM8(MEM64(MEM64(MEM64(t11 + 0x2B8) + 0x20) + 0x18) + 0x40) == 0) goto L_1FB6418;
            Pixelfactor.IP.Engine.NpcPilot.UpdateCountermeasureDeployment(this, MEM64(MEM64(MEM64(t11 + 0x2B8) + 0x20) + 0x18)); // tail call
            return;
            L_1FB6418:
            return;
            L_1FB6428:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FB5F78 Offset: 0x1FB5F78
        private void OnInvalidCombatTarget()
        {
            Pixelfactor.IP.Engine.NpcPilot.set_CombatTarget(this, 0); // tail call
            return;
        }

        // RVA: 0x1FB7090 Offset: 0x1FB7090
        private void OnLostContactWithTargetDueToCloak(Unit oldTarget)
        {
            if ((*(0x3B0B1BD) & 1) != 0) {
                x1 = oldTarget;
                x19 = this;
                x20 = oldTarget;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1FB70CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B1BD) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1FB70CC:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.person;
                goto L_1FB70E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.person;
            L_1FB70E0:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_1FB7188;
            if (this.currentUnit == 0) {
                x0 = t1;
                goto L_1FB71F8;
            }
            if (MEM8(this.currentUnit + 0x18) == 0) goto L_1FB7188;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1FB7114;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1FB7114:
            t2 = UnityEngine.Object.op_Inequality(oldTarget, 0);
            if ((t2 & 1) == 0) goto L_1FB7188;
            if (oldTarget == 0) {
                x0 = t2;
                goto L_1FB71F8;
            }
            t3 = Pixelfactor.IP.Engine.Unit.get_IsDestroyed(oldTarget);
            if ((t3 & 1) != 0) goto L_1FB7188;
            if (this.currentUnit == 0) {
                x0 = this.currentUnit;
                goto L_1FB71F8;
            }
            t4 = Pixelfactor.IP.Engine.Unit.IsHostileTo(this.currentUnit, oldTarget);
            if ((t4 & 1) == 0) goto L_1FB7188;
            if (this.Engine == 0) {
                x0 = t4;
                goto L_1FB71F8;
            }
            if (MEM64(this.Engine + 0x2B8) == 0) {
                x0 = t4;
                goto L_1FB71F8;
            }
            if (this.person == 0) {
                x0 = this.person;
                goto L_1FB71F8;
            }
            Pixelfactor.IP.Engine.Person.RaiseDialogEventRandomly(this.person, MEM64(MEM64(this.Engine + 0x2B8) + 0x88), 0, 0, 0);
            L_1FB7188:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.fleet;
                goto L_1FB719C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.fleet;
            L_1FB719C:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) goto L_1FB71E8;
            if (this.Engine == 0) {
                x0 = this.Engine;
                goto L_1FB71F8;
            }
            t6 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(this.Engine);
            if (t6 == 0) {
                x0 = t6;
                goto L_1FB71F8;
            }
            if (this.fleet == 0) {
                x0 = t6;
                goto L_1FB71F8;
            }
            Pixelfactor.IP.Engine.Fleet.ExtendCombatInterceptionTime(this.fleet, 0); // tail call
            return;
            L_1FB71E8:
            return;
            L_1FB71F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FB71FC Offset: 0x1FB71FC
        private void OnLostContactWithTarget(Unit oldTarget)
        {
            if ((*(0x3B0B1BE) & 1) != 0) {
                x1 = oldTarget;
                x19 = this;
                x20 = oldTarget;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1FB7238;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B1BE) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1FB7238:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.person;
                goto L_1FB724C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.person;
            L_1FB724C:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_1FB72F4;
            if (this.currentUnit == 0) {
                x0 = t1;
                goto L_1FB7364;
            }
            if (MEM8(this.currentUnit + 0x18) == 0) goto L_1FB72F4;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1FB7280;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1FB7280:
            t2 = UnityEngine.Object.op_Inequality(oldTarget, 0);
            if ((t2 & 1) == 0) goto L_1FB72F4;
            if (oldTarget == 0) {
                x0 = t2;
                goto L_1FB7364;
            }
            t3 = Pixelfactor.IP.Engine.Unit.get_IsDestroyed(oldTarget);
            if ((t3 & 1) != 0) goto L_1FB72F4;
            if (this.currentUnit == 0) {
                x0 = this.currentUnit;
                goto L_1FB7364;
            }
            t4 = Pixelfactor.IP.Engine.Unit.IsHostileTo(this.currentUnit, oldTarget);
            if ((t4 & 1) == 0) goto L_1FB72F4;
            if (this.Engine == 0) {
                x0 = t4;
                goto L_1FB7364;
            }
            if (MEM64(this.Engine + 0x2B8) == 0) {
                x0 = t4;
                goto L_1FB7364;
            }
            if (this.person == 0) {
                x0 = this.person;
                goto L_1FB7364;
            }
            Pixelfactor.IP.Engine.Person.RaiseDialogEventRandomly(this.person, MEM64(MEM64(this.Engine + 0x2B8) + 0x80), 0, 0, 0);
            L_1FB72F4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.fleet;
                goto L_1FB7308;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.fleet;
            L_1FB7308:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) goto L_1FB7354;
            if (this.Engine == 0) {
                x0 = this.Engine;
                goto L_1FB7364;
            }
            t6 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(this.Engine);
            if (t6 == 0) {
                x0 = t6;
                goto L_1FB7364;
            }
            if (this.fleet == 0) {
                x0 = t6;
                goto L_1FB7364;
            }
            Pixelfactor.IP.Engine.Fleet.ExtendCombatInterceptionTime(this.fleet, 0); // tail call
            return;
            L_1FB7354:
            return;
            L_1FB7364:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FB642C Offset: 0x1FB642C
        private void UpdateCombatNavigation()
        {
            if (this.combatNavigator == 0) {
                x0 = this.combatNavigator;
                goto L_1FB6440;
            }
            Pixelfactor.IP.Engine.AICombatNavigator.Tick(this.combatNavigator); // tail call
            return;
            L_1FB6440:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FB7368 Offset: 0x1FB7368
        public AICombatNavigator get_CombatNavigator()
        {
            return this.combatNavigator;
        }

        // RVA: 0x1FAF944 Offset: 0x1FAF944
        public void CreateCombatNavigatorIfNull()
        {
            if ((*(0x3B0B1BF) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1FAF988;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.AddComponent<AICombatNavigator>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B1BF) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1FAF988:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = (this + 0x70);
                x21 = this.combatNavigator;
                goto L_1FAF9A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = (this + 0x70);
            x21 = this.combatNavigator;
            L_1FAF9A0:
            t1 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t1 & 1) == 0) goto L_1FAFA10;
            t2 = UnityEngine.Component.get_gameObject(this);
            if (t2 == 0) {
                x0 = t2;
                goto L_1FAFA20;
            }
            t3 = UnityEngine.GameObject.AddComponent<object>(t2);
            MEM64(x20) = t3;
            IL2CPP_WRITE_BARRIER(x20, t3);
            if (MEM64(x20) == 0) {
                x0 = MEM64(x20);
                goto L_1FAFA20;
            }
            MEM64(MEM64(x20) + 0x48) = this;
            IL2CPP_WRITE_BARRIER((MEM64(x20) + 0x48), this);
            if (this.combatNavigator == 0) {
                x0 = this.combatNavigator;
                goto L_1FAFA20;
            }
            Pixelfactor.IP.Engine.AICombatNavigator.Init(this.combatNavigator); // tail call
            return;
            L_1FAFA10:
            return;
            L_1FAFA20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FB28A0 Offset: 0x1FB28A0
        private void UpdateAvoidTarget()
        {
            if ((*(0x3B0B1C0) & 1) != 0) {
                x19 = this;
                goto L_1FB28DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B1C0) = 1;
            L_1FB28DC:
            if (this.currentUnit == 0) {
                x0 = this.currentUnit;
                goto L_1FB2BA0;
            }
            t1 = UnityEngine.Component.get_transform(this.currentUnit);
            if (this.avoidType == 0) goto L_1FB2A54;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = (this + 0xA8);
                x21 = t1;
                x22 = this.avoidTarget;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1FB2918;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = (this + 0xA8);
            x21 = t1;
            x22 = this.avoidTarget;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1FB2918:
            t2 = UnityEngine.Object.op_Equality(x22, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FB2938;
            }
            if (this.avoidType != 4) goto L_1FB2A30;
            x0 = t2;
            L_1FB2938:
            if (*(0x3B0666F) != 0) {
                x22 = 0x3b06000;
                goto L_1FB2958;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            x22 = 0x3b06000;
            L_1FB2958:
            if (x21 == 0) goto L_1FB2BA0;
            if (this.avoidType != 4) {
                x0 = x21;
                goto L_1FB2984;
            }
            UnityEngine.Transform.get_forward(x21);
            f10 = f1;
            f8 = f0;
            f9 = f2;
            goto L_1FB29C0;
            L_1FB2984:
            UnityEngine.Transform.get_position(x0);
            if (MEM64(x20) == 0) {
                x0 = MEM64(x20);
                goto L_1FB2BA0;
            }
            t3 = UnityEngine.GameObject.get_transform(MEM64(x20));
            if (t3 == 0) {
                x0 = t3;
                goto L_1FB2BA0;
            }
            UnityEngine.Transform.get_position(t3);
            f10 = (f1 - f1);
            f8 = (f0 - f0);
            f9 = (f2 - f2);
            L_1FB29C0:
            t4 = UnityEngine.Time.get_time();
            if (t4 > this.avoidTimeout) goto L_1FB2A30;
            if (*(0x3B067B8) != 0) goto L_1FB29F4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B067B8) = 1;
            L_1FB29F4:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                x21 = &slot(typeof(System.Math));
                goto L_1FB2A0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            x21 = &slot(typeof(System.Math));
            L_1FB2A0C:
            if (sqrt((((f8 * f8) + (f10 * f10)) + (f9 * f9))) <= this.avoidDistance) {
                f10 = sqrt((((f8 * f8) + (f10 * f10)) + (f9 * f9)));
                goto L_1FB2A70;
            }
            L_1FB2A30:
            this.avoidTarget = 0;
            IL2CPP_WRITE_BARRIER(x20, 0);
            this.avoidingMissile = 0;
            IL2CPP_WRITE_BARRIER((this + 0x180), 0);
            this.avoidType = 0;
            L_1FB2A54:
            return;
            L_1FB2A70:
            if (*(0x3B0670F) != 0) goto L_1FB2A90;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0670F) = 1;
            L_1FB2A90:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1FB2AA0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1FB2AA0:
            if (f10 <= *(0x2ADDC54)) goto L_1FB2ABC;
            f8 = (f8 / f10);
            f9 = (f9 / f10);
            goto L_1FB2AF0;
            L_1FB2ABC:
            if (MEM8(x22 + 0x66F) != 0) goto L_1FB2AD8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            MEM8(x22 + 0x66F) = 1;
            L_1FB2AD8:
            f8 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            f9 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            L_1FB2AF0:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(x20);
                goto L_1FB2B04;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(x20);
            L_1FB2B04:
            t5 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t5 & 1) == 0) goto L_1FB2B44;
            if (this.avoidType != 1) {
                x8 = this.avoidType;
                goto L_1FB2B48;
            }
            if (this.targetNavpointType == 0) goto L_1FB2B44;
            t6 = Pixelfactor.IP.Engine.NpcPilot.TargetBearingRequiresAvoid(this, this.avoidTarget, x2);
            if ((t6 & 1) == 0) goto L_1FB2A30;
            L_1FB2B44:
            x8 = this.avoidType;
            L_1FB2B48:
            if (x8 == 0) goto L_1FB2A54;
            this.targetNavpointType = 3;
            if (this.currentUnit == 0) {
                x0 = this.currentUnit;
                goto L_1FB2BA0;
            }
            t7 = INDIRECT_CALL(MEM64(MEM64(this.currentUnit) + 0x1B8))(this.currentUnit, MEM64(MEM64(this.currentUnit) + 0x1C0), x2, x3, x4, x5, x6, x7);
            MEM32(this + 0x138) = 0;
            MEM8(this + 0x140) = 0;
            this.targetNavpoint = ((f8 * 0x447a0000) + f0);
            MEM32(this + 0x13C) = ((f9 * 0x447a0000) + f2);
            MEM32(this + 0x144) = 0x3dcc;
            goto L_1FB2A54;
            L_1FB2BA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FB0374 Offset: 0x1FB0374
        private bool TargetBearingRequiresAvoid(GameObject target, float bearingThreshold = 35)
        {
            if (target == 0) {
                x0 = this;
                x1 = target;
                x2 = bearingThreshold;
                goto L_1FB03C8;
            }
            t1 = UnityEngine.GameObject.get_transform(target);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FB03C8;
            }
            t2 = UnityEngine.Transform.get_position(t1);
            if (this.currentUnit == 0) {
                x0 = t2;
                goto L_1FB03C8;
            }
            t3 = Pixelfactor.IP.Engine.Unit.GetLocalYBearingToWorldPosition(this.currentUnit, 0);
            return (abs(t3) < 0 ? 1 : 0);
            L_1FB03C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FB2C38 Offset: 0x1FB2C38
        private bool TrySetNavpoint()
        {
            if ((*(0x3B0B1C1) & 1) != 0) {
                x19 = this;
                x20 = 0x3b0b000;
                goto L_1FB2C80;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B1C1) = 1;
            x20 = 0x3b0b000;
            L_1FB2C80:
            if (this.currentUnit == 0) {
                x0 = this.currentUnit;
                goto L_1FB2F80;
            }
            t1 = Pixelfactor.IP.Engine.Unit.get_IsDocked(this.currentUnit);
            if ((t1 & 1) != 0) goto L_1FB2E24;
            t2 = Pixelfactor.IP.Engine.NpcPilot.get_HasCombatTargetOrGroupInCombat(this);
            if ((t2 & 1) == 0) goto L_1FB2E24;
            if (this.combatMode != 1) goto L_1FB2E24;
            this.targetNavpointType = this.combatMode;
            Pixelfactor.IP.Engine.NpcPilot.CreateCombatNavigatorIfNull(this);
            if (this.combatNavigator == 0) {
                x0 = this.combatNavigator;
                goto L_1FB2F80;
            }
            Pixelfactor.IP.Engine.AICombatNavigator.SetNavPointFromCombat(this.combatNavigator, (this + 0x134));
            t3 = UnityEngine.Time.get_time();
            if (t3 <= (this.lastCombatNavpointDistanceCheck + ?)) goto L_1FB2F78;
            if (*(0x3B067B8) != 0) {
                x20 = (this + 0x134);
                goto L_1FB2D08;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B067B8) = 1;
            x20 = (this + 0x134);
            L_1FB2D08:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f10 = this.targetNavpoint;
                f8 = MEM32(this + 0x13C);
                f9 = MEM32(this + 0x138);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x23 = &slot(typeof(System.Math));
                goto L_1FB2D34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f10 = this.targetNavpoint;
            f8 = MEM32(this + 0x13C);
            f9 = MEM32(this + 0x138);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            x23 = &slot(typeof(System.Math));
            L_1FB2D34:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1FB2D44;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1FB2D44:
            if (*(0x3B07B16) != 0) {
                x22 = 0x3b07000;
                goto L_1FB2D64;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x22 = 0x3b07000;
            L_1FB2D64:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1FB2D78;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1FB2D78:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FB2F80;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1FB2F80;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8) == 0) goto L_1FB2F80;
            if (sqrt((((f10 * f10) + (f9 * f9)) + (f8 * f8))) <= MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8) + 0x1C)) goto L_1FB2F6C;
            if (*(0x3B0670F) != 0) {
                f8 = MEM64(x20);
                f9 = MEM32(this + 0x13C);
                goto L_1FB2DE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0670F) = 1;
            f8 = MEM64(x20);
            f9 = MEM32(this + 0x13C);
            L_1FB2DE0:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1FB2DF0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1FB2DF0:
            if (sqrt(((f9 * f9) + (f8 * f8))) <= *(0x2ADDC54)) goto L_1FB2EA8;
            f8 = (f8 / *(0x2ADDC54));
            f9 = (f9 / sqrt(((f9 * f9) + (f8 * f8))));
            goto L_1FB2EE0;
            L_1FB2E24:
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.fleet;
                goto L_1FB2E40;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.fleet;
            L_1FB2E40:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_1FB2E88;
            t5 = Pixelfactor.IP.Engine.NpcPilot.UpdateNavpointFromFleet(this);
            if ((t5 & 1) == 0) goto L_1FB2E88;
            this.targetNavpointType = 2;
            return Pixelfactor.IP.Engine.NpcPilot.TryUndockForFleetNavpointWhenPossible(this); // tail call
            L_1FB2E88:
            x0 = 0;
            L_1FB2E8C:
            return x0;
            L_1FB2EA8:
            if (*(0x3B0666F) != 0) goto L_1FB2EC8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            L_1FB2EC8:
            f8 = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            f9 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            L_1FB2EE0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1FB2EF0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1FB2EF0:
            if (MEM8(x22 + 0xB16) != 0) goto L_1FB2F0C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            L_1FB2F0C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1FB2F20;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1FB2F20:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FB2F80;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1FB2F80;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8) == 0) goto L_1FB2F80;
            MEM64(x20) = ((f8 * MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8) + 0x1C)) * f1);
            MEM32(this + 0x13C) = ((f9 * MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8) + 0x1C)) * *(0x2ADE7A0));
            L_1FB2F6C:
            t6 = UnityEngine.Time.get_time();
            this.lastCombatNavpointDistanceCheck = t6;
            L_1FB2F78:
            x0 = 1;
            goto L_1FB2E8C;
            L_1FB2F80:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FB7370 Offset: 0x1FB7370
        public bool UpdateNavpointFromFleet()
        {
            if ((*(0x3B0B1C2) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1FB73DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<WorldNavpoint>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<WorldNavpoint>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Unit));
            *(0x3B0B1C2) = 1;
            L_1FB73DC:
            if (this.fleet == 0) goto L_1FB793C;
            if (MEM32(this.fleet + 0x130) > 3) goto L_1FB7918;
            goto (0x1fb7418 + MEM8(0x2b42e42[MEM32(this.fleet + 0x130)])); // indirect jump / switch
            L_1FB7918:
            return 0;
            L_1FB793C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FB7940 Offset: 0x1FB7940
        private bool TryUndockForFleetNavpointWhenPossible()
        {
            if ((*(0x3B0B1C3) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1FB796C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B1C3) = 1;
            L_1FB796C:
            if (this.currentUnit == 0) goto L_1FB7A14;
            if (MEM64(this.currentUnit + 0x88) == 0) {
                x0 = MEM64(this.currentUnit + 0x88);
                goto L_1FB7A14;
            }
            t1 = Pixelfactor.IP.Engine.UnitComponentHolder.get_IsDocked(MEM64(this.currentUnit + 0x88));
            if ((t1 & 1) == 0) goto L_1FB79FC;
            t2 = UnityEngine.Time.get_time();
            if (t2 <= this.dockCoolDownTime) goto L_1FB7A04;
            if (this.currentUnit == 0) goto L_1FB7A14;
            if (MEM64(this.currentUnit + 0x88) == 0) {
                x0 = MEM64(this.currentUnit + 0x88);
                goto L_1FB7A14;
            }
            t3 = Pixelfactor.IP.Engine.UnitComponentHolder.UndockIfDocked(MEM64(this.currentUnit + 0x88));
            if (this.fleet == 0) {
                x0 = t3;
                goto L_1FB7A14;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.fleet + 0x168);
                goto L_1FB79D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.fleet + 0x168);
            L_1FB79D8:
            t4 = UnityEngine.Object.op_Equality(this, x20);
            if ((t4 & 1) == 0) goto L_1FB79FC;
            if (this.fleet == 0) {
                x0 = this.fleet;
                goto L_1FB7A14;
            }
            Pixelfactor.IP.Engine.Fleet.SetPositionToLeaderShipPosition(this.fleet);
            L_1FB79FC:
            x0 = 1;
            goto L_1FB7A08;
            L_1FB7A04:
            x0 = 0;
            L_1FB7A08:
            return x0;
            L_1FB7A14:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FB52FC Offset: 0x1FB52FC
        public bool DockCooldownElapsed()
        {
            t1 = UnityEngine.Time.get_time();
            return (t1 > this.dockCoolDownTime ? 1 : 0);
        }

        // RVA: 0x1FB4D90 Offset: 0x1FB4D90
        private void UpdateCombatTargetting(float elapsedTime)
        {
            if ((*(0x3B0B1C4) & 1) != 0) {
                f8 = f0;
                x1 = elapsedTime;
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1FB4DCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B1C4) = 1;
            f8 = f0;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1FB4DCC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.fleet;
                goto L_1FB4DE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.fleet;
            L_1FB4DE0:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) != 0) goto L_1FB4E08;
            if (this.fleet == 0) {
                x0 = this.fleet;
                goto L_1FB4EDC;
            }
            t2 = Pixelfactor.IP.Engine.Fleet.AllowAttack(this.fleet);
            if ((t2 & 1) == 0) goto L_1FB4EAC;
            L_1FB4E08:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.combatTarget;
                goto L_1FB4E1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.combatTarget;
            L_1FB4E1C:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1FB4E38;
            Pixelfactor.IP.Engine.NpcPilot.UpdateCombatTargetDist(this);
            L_1FB4E38:
            if (this.targetter == 0) {
                x0 = this.targetter;
                goto L_1FB4EDC;
            }
            if (MEM8(this.targetter + 0x20) == 0) goto L_1FB4E7C;
            Pixelfactor.IP.Engine.Npcs.NpcPilotTargetter.ProcessSearch(this.targetter, 0);
            if (this.targetter == 0) goto L_1FB4EDC;
            if (MEM8(this.targetter + 0x20) != 0) goto L_1FB4ECC;
            Pixelfactor.IP.Engine.NpcPilot.OnTargetterFinishedCombatTargetSearch(this, MEM64(this.targetter + 0x28)); // tail call
            return;
            L_1FB4E7C:
            t4 = UnityEngine.Time.get_time();
            if (t4 <= this.nextCombatTargetSearch) goto L_1FB4ECC;
            if (this.targetter == 0) {
                x0 = this.targetter;
                goto L_1FB4EDC;
            }
            Pixelfactor.IP.Engine.Npcs.NpcPilotTargetter.StartNewSearch(this.targetter); // tail call
            return;
            L_1FB4EAC:
            Pixelfactor.IP.Engine.NpcPilot.set_CombatTarget(this, 0);
            if (this.currentUnitComponents == 0) goto L_1FB4EDC;
            if (MEM64(this.currentUnitComponents + 0x1A0) == 0) goto L_1FB4ECC;
            MEM32(MEM64(this.currentUnitComponents + 0x1A0) + 0x10) = 0;
            L_1FB4ECC:
            return;
            L_1FB4EDC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FB7A18 Offset: 0x1FB7A18
        private void OnTargetterFinishedCombatTargetSearch(Unit bestTarget)
        {
            if ((*(0x3B0B1C5) & 1) != 0) {
                x0 = this;
                x1 = bestTarget;
                x19 = this;
                x21 = bestTarget;
                goto L_1FB7B24;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleet));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ValueTuple<string, string>>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<DialogRequestArguments>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.ValueTuple<string, string>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT("TargetFaction" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("freelancer" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("turret" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("station" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("TargetUnit" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("TargetStationOrTurret" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("abandoned" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("{0}: Group has given me permission to intercept target - {1}" /* string literal */);
            *(0x3B0B1C5) = 1;
            L_1FB7B24:
            if (this.targetter == 0) goto L_1FB85D4;
            MEM32((this + 0xC0) - 0x98) = MEM32(this.targetter + 0x10);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.combatTarget;
                x24 = (this + 0xC0);
                x25 = &slot(typeof(UnityEngine.Object));
                goto L_1FB7B54;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.combatTarget;
            x24 = (this + 0xC0);
            x25 = &slot(typeof(UnityEngine.Object));
            L_1FB7B54:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x26 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_1FB7C08;
            }
            if (MEM64(x24) == 0) {
                x0 = MEM64(x24);
                goto L_1FB85D4;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_IsDestroyed(MEM64(x24));
            if ((t2 & 1) != 0) {
                x26 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_1FB7C08;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x20 = MEM64(x24);
                x26 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_1FB7B98;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x20 = MEM64(x24);
            x26 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_1FB7B98:
            t3 = Pixelfactor.IP.Engine.UnitExtensions.IsShip(x20);
            if ((t3 & 1) == 0) goto L_1FB7C08;
            if (MEM64(x24) == 0) {
                x0 = t3;
                goto L_1FB85D4;
            }
            t4 = Pixelfactor.IP.Engine.NpcPilot.get_Sector(this);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x24) + 0x20);
                x22 = t4;
                goto L_1FB7BD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x20 = MEM64(MEM64(x24) + 0x20);
            x22 = t4;
            L_1FB7BD4:
            t5 = UnityEngine.Object.op_Equality(x20, x22);
            if ((t5 & 1) == 0) goto L_1FB7C08;
            if (MEM64(x24) == 0) {
                x0 = MEM64(x24);
                goto L_1FB85D4;
            }
            t6 = Pixelfactor.IP.Engine.Unit.get_CloakState(MEM64(x24));
            if (t6 != 1) goto L_1FB8174;
            x8 = 1;
            goto L_1FB818C;
            L_1FB7C08:
            x22 = 0;
            L_1FB7C0C:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x20 = MEM64(x24);
                goto L_1FB7C20;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x20 = MEM64(x24);
            L_1FB7C20:
            t7 = UnityEngine.Object.op_Inequality(bestTarget, 0);
            if ((t7 & 1) == 0) goto L_1FB7D2C;
            if (bestTarget == 0) {
                x0 = t7;
                goto L_1FB85D4;
            }
            if (MEM8(bestTarget + 0x30) == 0) goto L_1FB7D2C;
            if (this.person == 0) {
                x0 = t7;
                goto L_1FB85D4;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                f8 = MEM32(this.person + 0x98);
                x23 = this.fleet;
                goto L_1FB7C60;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            f8 = MEM32(this.person + 0x98);
            x23 = this.fleet;
            L_1FB7C60:
            t8 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t8 & 1) == 0) goto L_1FB7C88;
            if (this.fleet == 0) {
                x0 = t8;
                goto L_1FB85D4;
            }
            if (MEM64(this.fleet + 0xC8) == 0) {
                x0 = t8;
                goto L_1FB85D4;
            }
            f8 = MEM32(MEM64(this.fleet + 0xC8) + 0x20);
            L_1FB7C88:
            if (MEM32(typeof(Pixelfactor.IP.Engine.Fleet) + 0xE0) != 0) {
                x27 = &slot(typeof(Pixelfactor.IP.Engine.Fleet));
                goto L_1FB7CA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Fleet));
            x27 = &slot(typeof(Pixelfactor.IP.Engine.Fleet));
            L_1FB7CA0:
            t9 = Pixelfactor.IP.Engine.Fleet.GetAttackTargetScoreThresholdFromAggression(0);
            if (this.person == 0) goto L_1FB85D4;
            if (MEM8(this.person + 0xC0) == 0) {
                f9 = t9;
                goto L_1FB7CF0;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                f9 = t9;
                x23 = this.fleet;
                goto L_1FB7CD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            f9 = t9;
            x23 = this.fleet;
            L_1FB7CD4:
            t10 = UnityEngine.Object.op_Equality(x23, 0);
            f9 = ((t10 & 1) != 0 ? 0 : f9);
            L_1FB7CF0:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x23 = this.fleet;
                goto L_1FB7D04;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x23 = this.fleet;
            L_1FB7D04:
            t11 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t11 & 1) != 0) goto L_1FB7E2C;
            if (this.targetter == 0) {
                x0 = t11;
                goto L_1FB85D4;
            }
            if (MEM32(this.targetter + 0x30) >= f9) goto L_1FB7E2C;
            L_1FB7D2C:
            Pixelfactor.IP.Engine.NpcPilot.OnCouldntFindNewCombatTarget(this, x22, x20);
            f10 = 0;
            L_1FB7D40:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x20 = MEM64(x24);
                goto L_1FB7D54;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x20 = MEM64(x24);
            L_1FB7D54:
            t12 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t12 & 1) == 0) goto L_1FB7D74;
            Pixelfactor.IP.Engine.NpcPilot.GetNearestNonHostileDist(this, (this + 0x160));
            L_1FB7D74:
            t13 = UnityEngine.Time.get_time();
            if (this.Engine == 0) {
                x0 = this.Engine;
                goto L_1FB85D4;
            }
            t14 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(this.Engine);
            if (t14 == 0) {
                x0 = t14;
                goto L_1FB85D4;
            }
            if (this.Engine == 0) {
                x0 = t14;
                goto L_1FB85D4;
            }
            t15 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(this.Engine);
            if (t15 == 0) {
                x0 = t15;
                goto L_1FB85D4;
            }
            t16 = UnityEngine.Random.Range(0, x1);
            this.nextCombatTargetSearch = ((f10 + t13) + t16);
            if (this.currentUnitComponents == 0) {
                x0 = this.currentUnitComponents;
                goto L_1FB85D4;
            }
            t17 = Pixelfactor.IP.Engine.UnitComponentHolder.get_IsDocked(this.currentUnitComponents);
            if ((t17 & 1) == 0) goto L_1FB7DF0;
            this.nextCombatTargetSearch = (this.nextCombatTargetSearch + ?);
            L_1FB7DF0:
            t18 = Pixelfactor.IP.Engine.NpcPilot.ShouldTurretsBeAutomatedForCombatTarget(this);
            Pixelfactor.IP.Engine.NpcPilot.AutomateTurrets(this, (t18 & 1));
            return;
            L_1FB7E2C:
            this.combatTargetIsPriority = 0;
            Pixelfactor.IP.Engine.NpcPilot.set_CombatTarget(this, bestTarget);
            if (this.targetter == 0) goto L_1FB85D4;
            this.combatTargetIsPriority = MEM8(this.targetter + 0x38);
            if (this.currentUnitComponents == 0) goto L_1FB85D4;
            if (MEM64(this.currentUnitComponents + 0x1A0) == 0) goto L_1FB7E68;
            MEM64(MEM64(this.currentUnitComponents + 0x1A0) + 0x20) = MEM64(x24);
            IL2CPP_WRITE_BARRIER((MEM64(this.currentUnitComponents + 0x1A0) + 0x20), MEM64(x24));
            L_1FB7E68:
            if (this.hasStaticUnit == 0) goto L_1FB80D0;
            L_1FB7E70:
            x23 = 0;
            L_1FB7E74:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = MEM64(x24);
                goto L_1FB7E88;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = MEM64(x24);
            L_1FB7E88:
            t19 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t19 & 1) == 0) {
                f10 = 0;
                goto L_1FB7F04;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                f10 = 0;
                x21 = MEM64(x24);
                goto L_1FB7EB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            f10 = 0;
            x21 = MEM64(x24);
            L_1FB7EB4:
            t20 = UnityEngine.Object.op_Inequality(x21, x20);
            if ((t20 & 1) == 0) goto L_1FB7F04;
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_1FB7ED8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_1FB7ED8:
            t21 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((x22 & t21) != 1) {
                f10 = ?;
                goto L_1FB7F04;
            }
            Pixelfactor.IP.Engine.NpcPilot.OnLostContactWithTargetDueToCloak(this, x20);
            f10 = ?;
            L_1FB7F04:
            if (this.combatMode == x23) goto L_1FB7F14;
            this.combatMode = x23;
            L_1FB7F14:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = MEM64(x24);
                goto L_1FB7F28;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = MEM64(x24);
            L_1FB7F28:
            t22 = UnityEngine.Object.op_Inequality(x21, x20);
            if ((t22 & 1) == 0) goto L_1FB7FB4;
            if (MEM64(x24) == 0) {
                x0 = MEM64(x24);
                goto L_1FB85D4;
            }
            t23 = Pixelfactor.IP.Engine.Unit.get_IsPlayerCurrentUnit(MEM64(x24));
            if ((t23 & 1) == 0) goto L_1FB7FB4;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FB7F68;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FB7F68:
            if (*(0x3B067FB) != 0) goto L_1FB7F88;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1FB7F88:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1FB7F9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1FB7F9C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1FB85D4;
            }
            Pixelfactor.IP.Engine.EngineASX.NotifyPlayerTargettedByHostileNpc(MEM64(MEM64(x0 + 0xB8) + 0x10), this.currentUnit);
            L_1FB7FB4:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = MEM64(x24);
                goto L_1FB7FC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = MEM64(x24);
            L_1FB7FC8:
            t24 = UnityEngine.Object.op_Inequality(x21, x20);
            if ((t24 & 1) == 0) goto L_1FB8558;
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x20 = MEM64(x24);
                goto L_1FB7FF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x20 = MEM64(x24);
            L_1FB7FF0:
            t25 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t25 & 1) == 0) goto L_1FB8558;
            if (MEM64(x24) == 0) {
                x0 = MEM64(x24);
                goto L_1FB85D4;
            }
            t26 = Pixelfactor.IP.Engine.Unit.get_UnitType(MEM64(x24));
            if (t26 == 1) goto L_1FB8034;
            if (MEM64(x24) == 0) {
                x0 = MEM64(x24);
                goto L_1FB85D4;
            }
            t27 = Pixelfactor.IP.Engine.Unit.get_UnitType(MEM64(x24));
            if (t27 != 2) goto L_1FB8558;
            L_1FB8034:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x20 = this.person;
                goto L_1FB8048;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x20 = this.person;
            L_1FB8048:
            t28 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t28 & 1) == 0) goto L_1FB8558;
            if (this.currentUnit == 0) {
                x0 = t28;
                goto L_1FB85D4;
            }
            if (MEM8(this.currentUnit + 0x18) == 0) goto L_1FB8558;
            if (this.combatMode != 1) {
                x0 = t28;
                goto L_1FB8198;
            }
            if (MEM64(x24) == 0) {
                x0 = t28;
                goto L_1FB85D4;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x24) + 0xA8);
                goto L_1FB8094;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x20 = MEM64(MEM64(x24) + 0xA8);
            L_1FB8094:
            t29 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t29 & 1) == 0) goto L_1FB81C4;
            if (MEM64(x24) == 0) {
                x0 = t29;
                goto L_1FB85D4;
            }
            if (MEM64(MEM64(x24) + 0xA8) == 0) {
                x0 = MEM64(MEM64(x24) + 0xA8);
                goto L_1FB85D4;
            }
            t30 = Pixelfactor.IP.Engine.Factions.Faction.get_IsFreelancer(MEM64(MEM64(x24) + 0xA8));
            if ((t30 & 1) == 0) {
                x0 = t30;
                goto L_1FB81D4;
            }
            x8 = &slot("freelancer" /* string literal */);
            goto L_1FB81CC;
            L_1FB80D0:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = this.combatMode;
                x23 = this.fleet;
                goto L_1FB80E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = this.combatMode;
            x23 = this.fleet;
            L_1FB80E8:
            t31 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t31 & 1) == 0) {
                x0 = t31;
                goto L_1FB813C;
            }
            if (this.targetter == 0) {
                x0 = t31;
                goto L_1FB85D4;
            }
            if (this.fleet == 0) {
                x0 = this.fleet;
                goto L_1FB85D4;
            }
            t32 = Pixelfactor.IP.Engine.Fleet.RequestInterception(this.fleet, this, this.combatTarget, MEM8(this.targetter + 0x38), 0, x5);
            if ((t32 & 1) == 0) goto L_1FB7E70;
            Pixelfactor.IP.Engine.NpcPilot.OnGrantedIntercept(this, x20, x21);
            goto L_1FB816C;
            L_1FB813C:
            if (this.targetter == 0) goto L_1FB85D4;
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                f9 = MEM32(this.targetter + 0x30);
                goto L_1FB8158;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            f9 = MEM32(this.targetter + 0x30);
            L_1FB8158:
            t33 = Pixelfactor.IP.Engine.Fleet.GetInterceptScoreThresholdFromAggression(0);
            if (f9 <= t33) goto L_1FB7E70;
            L_1FB816C:
            x23 = 1;
            goto L_1FB7E74;
            L_1FB8174:
            if (MEM64(x24) == 0) {
                x0 = MEM64(x24);
                goto L_1FB85D4;
            }
            t34 = Pixelfactor.IP.Engine.Unit.get_CloakState(MEM64(x24));
            x8 = (t34 == 2 ? 1 : 0);
            L_1FB818C:
            x22 = (x8 != 0 ? 1 : 0);
            goto L_1FB7C0C;
            L_1FB8198:
            if (this.Engine == 0) goto L_1FB85D4;
            if (MEM64(this.Engine + 0x2B8) == 0) goto L_1FB85D4;
            if (this.person == 0) {
                x0 = this.person;
                goto L_1FB85D4;
            }
            x0 = this.person;
            x1 = MEM64(MEM64(this.Engine + 0x2B8) + 0x60);
            x2 = 0;
            x3 = 0;
            goto L_1FB854C;
            L_1FB81C4:
            x8 = &slot("abandoned" /* string literal */);
            L_1FB81CC:
            x20 = MEM64(x8);
            goto L_1FB81F0;
            L_1FB81D4:
            if (MEM64(x24) == 0) goto L_1FB85D4;
            if (MEM64(MEM64(x24) + 0xA8) == 0) {
                x0 = MEM64(MEM64(x24) + 0xA8);
                goto L_1FB85D4;
            }
            t35 = Pixelfactor.IP.Engine.Factions.Faction.GetShortNameElseLong(MEM64(MEM64(x24) + 0xA8));
            x20 = t35;
            L_1FB81F0:
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x21 = MEM64(x24);
                goto L_1FB8204;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x21 = MEM64(x24);
            L_1FB8204:
            t36 = Pixelfactor.IP.Engine.UnitExtensions.IsShip(x21);
            if ((t36 & 1) == 0) goto L_1FB8300;
            if (MEM64(x24) == 0) {
                x0 = MEM64(x24);
                goto L_1FB85D4;
            }
            t37 = Pixelfactor.IP.Engine.Unit.GetClassAndSeriesName(MEM64(x24), 0);
            if (MEM64(x24) == 0) {
                x0 = t37;
                goto L_1FB85D4;
            }
            t38 = Pixelfactor.IP.Engine.Unit.GetShortDesignation(MEM64(x24));
            t39 = System.String.Concat(t37, " " /* string literal */, t38);
            t40 = Pixelfactor.IP.Engine.Dialog.DialogRequestArguments.Init();
            local_20 = 0;
            local_28 = 0;
            System.ValueTuple<object, object>.ctor((sp + 0x20), "TargetUnit" /* string literal */, t39);
            if (t40 == 0) goto L_1FB85D4;
            MEM32(t40 + 0x1C) = (MEM32(t40 + 0x1C) + 1);
            if (MEM64(t40 + 0x10) == 0) {
                x1 = 0;
                x2 = 0;
                goto L_1FB85D4;
            }
            if (MEM64(t40 + 0x18) >= MEM32(MEM64(t40 + 0x10) + 0x18)) {
                x1 = 0;
                x2 = 0;
                x21 = t40;
                x26 = &slot("TargetFaction" /* string literal */);
                x27 = &slot(methodof(System.Collections.Generic.List<ValueTuple<string, string>>.Add()));
                x28 = &slot(methodof(System.Nullable<DialogRequestArguments>..ctor()));
                x9 = methodof(System.Collections.Generic.List<ValueTuple<string, string>>.Add());
                goto L_1FB83CC;
            }
            MEM32(t40 + 0x18) = (MEM64(t40 + 0x18) + 1);
            MEM64((MEM64(t40 + 0x10) + MEM64(t40 + 0x18)) + 0x20) = 0;
            MEM64(((MEM64(t40 + 0x10) + MEM64(t40 + 0x18)) + 0x20) + 0x8) = 0;
            IL2CPP_WRITE_BARRIER(((MEM64(t40 + 0x10) + MEM64(t40 + 0x18)) + 0x20), 0);
            x21 = t40;
            x26 = &slot("TargetFaction" /* string literal */);
            x27 = &slot(methodof(System.Collections.Generic.List<ValueTuple<string, string>>.Add()));
            x28 = &slot(methodof(System.Nullable<DialogRequestArguments>..ctor()));
            goto L_1FB83E0;
            L_1FB8300:
            t41 = Pixelfactor.IP.Engine.Dialog.DialogRequestArguments.Init();
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x21 = t41;
                x22 = MEM64(x24);
                x23 = &slot("turret" /* string literal */);
                x27 = &slot("station" /* string literal */);
                x28 = x29;
                goto L_1FB8340;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x21 = t41;
            x22 = MEM64(x24);
            x23 = &slot("turret" /* string literal */);
            x27 = &slot("station" /* string literal */);
            x28 = x29;
            L_1FB8340:
            t42 = Pixelfactor.IP.Engine.UnitExtensions.IsTurret(x22);
            local_20 = 0;
            local_28 = 0;
            System.ValueTuple<object, object>.ctor((sp + 0x20), local_b0, MEM64(((t42 & 1) != 0 ? x23 : x27)));
            if (x21 == 0) goto L_1FB85D4;
            MEM32(x21 + 0x1C) = (MEM32(x21 + 0x1C) + 1);
            if (MEM64(x21 + 0x10) == 0) {
                x1 = 0;
                x2 = 0;
                goto L_1FB85D4;
            }
            if (MEM64(x21 + 0x18) >= MEM32(MEM64(x21 + 0x10) + 0x18)) {
                x1 = 0;
                x2 = 0;
                x22 = &slot(methodof(System.Collections.Generic.List<ValueTuple<string, string>>.Add()));
                x23 = &slot(methodof(System.Nullable<DialogRequestArguments>..ctor()));
                x9 = methodof(System.Collections.Generic.List<ValueTuple<string, string>>.Add());
                goto L_1FB8444;
            }
            MEM32(x21 + 0x18) = (MEM64(x21 + 0x18) + 1);
            MEM64((MEM64(x21 + 0x10) + MEM64(x21 + 0x18)) + 0x20) = 0;
            MEM64(((MEM64(x21 + 0x10) + MEM64(x21 + 0x18)) + 0x20) + 0x8) = 0;
            IL2CPP_WRITE_BARRIER(((MEM64(x21 + 0x10) + MEM64(x21 + 0x18)) + 0x20), 0);
            x22 = &slot(methodof(System.Collections.Generic.List<ValueTuple<string, string>>.Add()));
            x23 = &slot(methodof(System.Nullable<DialogRequestArguments>..ctor()));
            goto L_1FB8458;
            L_1FB83CC:
            System.Collections.Generic.List<ValueTuple<object, object>>.AddWithResize(x21, x1);
            L_1FB83E0:
            local_10 = 0;
            local_18 = 0;
            System.ValueTuple<object, object>.ctor((sp + 0x10), MEM64(x26), x20);
            MEM32(x21 + 0x1C) = (MEM32(x21 + 0x1C) + 1);
            if (MEM64(x21 + 0x10) == 0) {
                x1 = 0;
                x2 = 0;
                goto L_1FB85D4;
            }
            if (MEM64(x21 + 0x18) >= MEM32(MEM64(x21 + 0x10) + 0x18)) {
                x1 = 0;
                x2 = 0;
                x9 = MEM64(x27);
                goto L_1FB84C4;
            }
            MEM32(x21 + 0x18) = (MEM64(x21 + 0x18) + 1);
            MEM64((MEM64(x21 + 0x10) + MEM64(x21 + 0x18)) + 0x20) = 0;
            MEM64(((MEM64(x21 + 0x10) + MEM64(x21 + 0x18)) + 0x20) + 0x8) = 0;
            IL2CPP_WRITE_BARRIER(((MEM64(x21 + 0x10) + MEM64(x21 + 0x18)) + 0x20), 0);
            goto L_1FB84D8;
            L_1FB8444:
            System.Collections.Generic.List<ValueTuple<object, object>>.AddWithResize(x21, x1);
            L_1FB8458:
            local_10 = 0;
            local_18 = 0;
            System.ValueTuple<object, object>.ctor((sp + 0x10), "TargetFaction" /* string literal */, x20);
            MEM32(x21 + 0x1C) = (MEM32(x21 + 0x1C) + 1);
            if (MEM64(x21 + 0x10) == 0) {
                x1 = 0;
                x2 = 0;
                goto L_1FB85D4;
            }
            if (MEM64(x21 + 0x18) >= MEM32(MEM64(x21 + 0x10) + 0x18)) {
                x1 = 0;
                x2 = 0;
                x9 = MEM64(x22);
                goto L_1FB84F8;
            }
            MEM32(x21 + 0x18) = (MEM64(x21 + 0x18) + 1);
            MEM64((MEM64(x21 + 0x10) + MEM64(x21 + 0x18)) + 0x20) = 0;
            MEM64(((MEM64(x21 + 0x10) + MEM64(x21 + 0x18)) + 0x20) + 0x8) = 0;
            IL2CPP_WRITE_BARRIER(((MEM64(x21 + 0x10) + MEM64(x21 + 0x18)) + 0x20), 0);
            goto L_1FB850C;
            L_1FB84C4:
            System.Collections.Generic.List<ValueTuple<object, object>>.AddWithResize(x21, x1);
            L_1FB84D8:
            if (this.Engine == 0) goto L_1FB85D4;
            if (MEM64(this.Engine + 0x2B8) == 0) goto L_1FB85D4;
            x2 = MEM64(x28);
            x20 = this.person;
            x22 = MEM64(MEM64(this.Engine + 0x2B8) + 0x70);
            goto L_1FB8528;
            L_1FB84F8:
            System.Collections.Generic.List<ValueTuple<object, object>>.AddWithResize(x21, x1);
            L_1FB850C:
            if (this.Engine == 0) goto L_1FB85D4;
            if (MEM64(this.Engine + 0x2B8) == 0) goto L_1FB85D4;
            x2 = MEM64(x23);
            x20 = this.person;
            x22 = MEM64(MEM64(this.Engine + 0x2B8) + 0x78);
            L_1FB8528:
            local_0 = 0;
            local_8 = 0;
            System.Nullable<DialogRequestArguments>.ctor(sp, x21);
            if (x20 == 0) goto L_1FB85D4;
            x0 = x20;
            x1 = x22;
            x2 = 0;
            x3 = 0;
            L_1FB854C:
            Pixelfactor.IP.Engine.Person.RaiseDialogEventRandomly(x0, x1, x2, x3, 0);
            L_1FB8558:
            if (this.combatMode != 1) goto L_1FB7D40;
            if (MEM32(typeof(Pixelfactor.IP.LogWrapper) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_1FB857C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.LogWrapper));
            x20 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_1FB857C:
            t43 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t43 & 1) == 0) goto L_1FB7D40;
            t44 = System.String.Format("{0}: Group has given me permission to intercept target - {1}" /* string literal */, this, this.combatTarget);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = t44;
                goto L_1FB85BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = t44;
            L_1FB85BC:
            Pixelfactor.IP.LogWrapper.Log(x20, this, 2);
            goto L_1FB7D40;
            L_1FB85D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FB871C Offset: 0x1FB871C
        private bool ShouldTurretsBeAutomatedForCombatTarget()
        {
            if ((*(0x3B0B1C6) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1FB8750;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B1C6) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1FB8750:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.combatTarget;
                goto L_1FB8764;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.combatTarget;
            L_1FB8764:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) != 0) goto L_1FB87BC;
            if (this.combatMode == 0) goto L_1FB8800;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.combatTarget;
                goto L_1FB8794;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.combatTarget;
            L_1FB8794:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1FB87BC;
            if (this.lastCombatTargetDistance >= 0x44480000) goto L_1FB87C4;
            L_1FB87BC:
            x0 = 0;
            goto L_1FB8804;
            L_1FB87C4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.combatNavigator;
                goto L_1FB87D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.combatNavigator;
            L_1FB87D8:
            t3 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t3 & 1) != 0) goto L_1FB8800;
            if (this.combatNavigator == 0) {
                x0 = t3;
                goto L_1FB8810;
            }
            if (MEM32(this.combatNavigator + 0x18) == 3) goto L_1FB87BC;
            L_1FB8800:
            x0 = 1;
            L_1FB8804:
            return x0;
            L_1FB8810:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FB8670 Offset: 0x1FB8670
        private void OnCouldntFindNewCombatTarget(bool wasTargetCloakedOrCloaking, Unit oldCombatTarget)
        {
            if ((*(0x3B0B1C7) & 1) != 0) {
                x19 = oldCombatTarget;
                x2 = oldCombatTarget;
                x20 = this;
                x21 = wasTargetCloakedOrCloaking;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1FB86B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B1C7) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1FB86B0:
            Pixelfactor.IP.Engine.NpcPilot.set_CombatTarget(this, 0);
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1FB86CC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1FB86CC:
            t1 = UnityEngine.Object.op_Inequality(oldCombatTarget, 0);
            if ((t1 & 1) == 0) goto L_1FB86FC;
            if ((wasTargetCloakedOrCloaking & 1) == 0) goto L_1FB870C;
            Pixelfactor.IP.Engine.NpcPilot.OnLostContactWithTargetDueToCloak(this, oldCombatTarget); // tail call
            return;
            L_1FB86FC:
            return;
            L_1FB870C:
            Pixelfactor.IP.Engine.NpcPilot.OnLostContactWithTarget(this, oldCombatTarget); // tail call
            return;
        }

        // RVA: 0x1FB85D8 Offset: 0x1FB85D8
        private NpcPilot.AIControllerCombatMode OnGrantedIntercept(Unit oldCombatTarget, NpcPilot.AIControllerCombatMode oldCombatMode)
        {
            if ((*(0x3B0B1C8) & 1) != 0) {
                x1 = oldCombatTarget;
                x19 = this;
                x2 = oldCombatMode;
                x20 = oldCombatMode;
                x21 = oldCombatTarget;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1FB8618;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B1C8) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1FB8618:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x22 = this.combatTarget;
                goto L_1FB862C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x22 = this.combatTarget;
            L_1FB862C:
            t1 = UnityEngine.Object.op_Inequality(x22, oldCombatTarget);
            if (oldCombatMode != 1) goto L_1FB8648;
            if ((t1 & 1) == 0) goto L_1FB8658;
            L_1FB8648:
            if (this.combatTarget == 0) {
                x0 = this.combatTarget;
                goto L_1FB866C;
            }
            Pixelfactor.IP.Engine.Unit.get_IsPlayerCurrentUnit(this.combatTarget);
            L_1FB8658:
            return 1;
            L_1FB866C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FAF820 Offset: 0x1FAF820
        private void UpdateCombatTargetDist()
        {
            if ((*(0x3B0B1C9) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1FAF854;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B1C9) = 1;
            L_1FAF854:
            if (this.currentUnit == 0) goto L_1FAF90C;
            if (this.combatTarget == 0) goto L_1FAF90C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.currentUnit + 0x20);
                x21 = MEM64(this.combatTarget + 0x20);
                goto L_1FAF884;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.currentUnit + 0x20);
            x21 = MEM64(this.combatTarget + 0x20);
            L_1FAF884:
            t1 = UnityEngine.Object.op_Inequality(x20, x21);
            if ((t1 & 1) == 0) goto L_1FAF8A4;
            f0 = *(0x2B42E24);
            goto L_1FAF8F4;
            L_1FAF8A4:
            if (this.currentUnit == 0) {
                x0 = this.currentUnit;
                goto L_1FAF90C;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this.currentUnit) + 0x1B8))(this.currentUnit, MEM64(MEM64(this.currentUnit) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (this.combatTarget == 0) {
                x0 = this.combatTarget;
                goto L_1FAF90C;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(this.combatTarget) + 0x1B8))(this.combatTarget, MEM64(MEM64(this.combatTarget) + 0x1C0), x2, x3, x4, x5, x6, x7);
            t4 = Pixelfactor.IP.Engine.NpcPilot.GetDistance2D(t3, x1);
            f0 = t4;
            L_1FAF8F4:
            this.lastCombatTargetDistance = f0;
            return;
            L_1FAF90C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FB50CC Offset: 0x1FB50CC
        private void UpdateCloaking()
        {
            if ((*(0x3B0B1CA) & 1) != 0) {
                x0 = this;
                x20 = this;
                goto L_1FB50FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B1CA) = 1;
            L_1FB50FC:
            if (this.currentUnit == 0) goto L_1FB5250;
            if (MEM64(this.currentUnit + 0x88) == 0) goto L_1FB5250;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = MEM64(MEM64(this.currentUnit + 0x88) + 0xD8);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1FB5128;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = MEM64(MEM64(this.currentUnit + 0x88) + 0xD8);
            x22 = &slot(typeof(UnityEngine.Object));
            L_1FB5128:
            t1 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t1 & 1) == 0) goto L_1FB5240;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.fleet;
                goto L_1FB5150;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.fleet;
            L_1FB5150:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1FB51B8;
            if (this.fleet == 0) {
                x0 = t2;
                goto L_1FB5250;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(this.fleet + 0x110);
                goto L_1FB5180;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(this.fleet + 0x110);
            L_1FB5180:
            t3 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t3 & 1) == 0) goto L_1FB51B8;
            t4 = UnityEngine.Time.get_time();
            if (this.fleet == 0) goto L_1FB5250;
            if ((t4 - MEM32(this.fleet + 0x28)) < 0) goto L_1FB5240;
            L_1FB51B8:
            t5 = Pixelfactor.IP.Engine.NpcPilot.GetPreferredCloak(this);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1FB520C;
            }
            if (this.currentUnit == 0) {
                x0 = this.currentUnit;
                goto L_1FB5250;
            }
            t6 = Pixelfactor.IP.Engine.Unit.get_IsFullyDecloaked(this.currentUnit);
            if ((t6 & 1) == 0) goto L_1FB5240;
            if (x19 == 0) {
                x0 = t6;
                goto L_1FB5250;
            }
            t7 = INDIRECT_CALL(MEM64(MEM64(x19) + 0x2E8))(x19, MEM64(MEM64(x19) + 0x2F0), x2, x3, x4, x5, x6, x7);
            if ((t7 & 1) == 0) goto L_1FB5240;
            Pixelfactor.IP.Engine.UnitComponents.CloakComponent.StartCloak(x19); // tail call
            return;
            L_1FB520C:
            if (x19 == 0) goto L_1FB5250;
            t8 = INDIRECT_CALL(MEM64(MEM64(x19) + 0x308))(x19, MEM64(MEM64(x19) + 0x310), x2, x3, x4, x5, x6, x7);
            if ((t8 & 1) == 0) goto L_1FB5240;
            Pixelfactor.IP.Engine.UnitComponents.CloakComponent.StartDecloak(x19); // tail call
            return;
            L_1FB5240:
            return;
            L_1FB5250:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FB89D4 Offset: 0x1FB89D4
        public float GetTargetInterceptionLowerDistance()
        {
            if ((*(0x3B0B1CB) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1FB8A14;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B1CB) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1FB8A14:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.fleet;
                goto L_1FB8A28;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.fleet;
            L_1FB8A28:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1FB8A48;
            if (this.fleet != 0) {
                x0 = t1;
                x8 = this.fleet;
                goto L_1FB8AA8;
            }
            x0 = t1;
            goto L_1FB8AC0;
            L_1FB8A48:
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FB8A60;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FB8A60:
            if (*(0x3B067FB) != 0) goto L_1FB8A80;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1FB8A80:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1FB8A94;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1FB8A94:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FB8AC0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x270) == 0) goto L_1FB8AC0;
            x8 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x270);
            L_1FB8AA8:
            if (MEM64(x8 + 0xC8) == 0) goto L_1FB8AC0;
            return x0;
            L_1FB8AC0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FB8878 Offset: 0x1FB8878
        private bool GetPreferredCloak()
        {
            if ((*(0x3B0B1CC) & 1) != 0) {
                x19 = this;
                goto L_1FB88A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B1CC) = 1;
            L_1FB88A8:
            if (this.AllowUseCloak == 0) goto L_1FB89BC;
            if (this.combatMode == 0) {
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1FB8950;
            }
            if (this.combatMode != 1) {
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1FB8978;
            }
            t1 = Pixelfactor.IP.Engine.NpcPilot.get_HasCombatTargetOrGroupInCombat(this);
            if ((t1 & 1) == 0) {
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1FB8978;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.fleet;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1FB88E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.fleet;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1FB88E8:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1FB8910;
            if (this.fleet == 0) {
                x0 = this.fleet;
                goto L_1FB89D0;
            }
            t3 = Pixelfactor.IP.Engine.Fleet.get_IsUnderAttack(this.fleet);
            if ((t3 & 1) != 0) goto L_1FB89BC;
            L_1FB8910:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.combatTarget;
                goto L_1FB8924;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.combatTarget;
            L_1FB8924:
            t4 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t4 & 1) != 0) goto L_1FB89BC;
            t5 = Pixelfactor.IP.Engine.NpcPilot.GetTargetInterceptionLowerDistance(this);
            if (this.lastCombatTargetDistance >= 0) goto L_1FB8978;
            goto L_1FB89BC;
            L_1FB8950:
            if (this.currentUnitComponents == 0) {
                x0 = this.currentUnitComponents;
                goto L_1FB89D0;
            }
            t6 = Pixelfactor.IP.Engine.UnitComponentHolder.get_IsFullyDecloaked(this.currentUnitComponents);
            if ((t6 & 1) == 0) goto L_1FB8978;
            if (this.nearestHostileTargetDistance < 0) goto L_1FB89BC;
            L_1FB8978:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.fleet;
                goto L_1FB898C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.fleet;
            L_1FB898C:
            t7 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t7 & 1) == 0) goto L_1FB89BC;
            if (this.fleet == 0) {
                x0 = this.fleet;
                goto L_1FB89D0;
            }
            return Pixelfactor.IP.Engine.Fleet.GetPrefersCloak(this.fleet); // tail call
            L_1FB89BC:
            return 0;
            L_1FB89D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FB6444 Offset: 0x1FB6444
        private void UpdateCombatFiringWhenActive()
        {
            if ((*(0x3B0B1CD) & 1) != 0) {
                x19 = this;
                goto L_1FB647C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TurretComponent>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TurretComponent>.get_Item()));
            *(0x3B0B1CD) = 1;
            L_1FB647C:
            t1 = UnityEngine.Time.get_time();
            if (t1 <= this.componentUseCooldownTime) goto L_1FB65C0;
            this.combatFiringCurrentCheckIndex = (this.combatFiringCurrentCheckIndex + 1);
            if (this.currentUnitComponents == 0) {
                x1 = (this.combatFiringCurrentCheckIndex + 1);
                goto L_1FB65CC;
            }
            if (MEM64(this.currentUnitComponents + 0x178) == 0) {
                x0 = MEM64(this.currentUnitComponents + 0x178);
                x1 = (this.combatFiringCurrentCheckIndex + 1);
                goto L_1FB65CC;
            }
            if ((this.combatFiringCurrentCheckIndex + 1) < MEM32(MEM64(this.currentUnitComponents + 0x178) + 0x18)) {
                x0 = MEM64(this.currentUnitComponents + 0x178);
                x1 = (this.combatFiringCurrentCheckIndex + 1);
                x8 = &slot(methodof(System.Collections.Generic.List<TurretComponent>.get_Item()));
                goto L_1FB64C8;
            }
            this.combatFiringCurrentCheckIndex = 0;
            x0 = MEM64(this.currentUnitComponents + 0x178);
            x1 = 0;
            x8 = &slot(methodof(System.Collections.Generic.List<TurretComponent>.get_Item()));
            L_1FB64C8:
            t2 = System.Collections.Generic.List<object>.get_Item(x0, x1);
            t3 = UnityEngine.Time.get_time();
            if (t3 <= this.nextCheckTurretTime) goto L_1FB65C0;
            if (t2 == 0) goto L_1FB65CC;
            if (MEM64(t2 + 0x78) == 0) goto L_1FB65CC;
            if (MEM8(MEM64(t2 + 0x78) + 0xF1) == 0) {
                x20 = t2;
                x8 = MEM64(t2 + 0x78);
                goto L_1FB6518;
            }
            t4 = UnityEngine.Time.get_time();
            if (t4 <= MEM32(t2 + 0x68)) goto L_1FB6584;
            if (MEM64(t2 + 0x78) == 0) goto L_1FB65CC;
            x20 = t2;
            x8 = MEM64(t2 + 0x78);
            L_1FB6518:
            if (MEM8(x8 + 0x9D) == 0) goto L_1FB6584;
            t5 = Pixelfactor.IP.Engine.UnitComponents.TurretComponent.get_AutoFireActive(x20);
            if ((t5 & 1) != 0) goto L_1FB6584;
            t6 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x2F8))(x20, this.combatTarget, 0, MEM64(MEM64(x20) + 0x300), x4, x5, x6, x7);
            if ((t6 & 1) == 0) goto L_1FB6584;
            Pixelfactor.IP.Engine.UnitComponents.TurretComponent.Fire(x20, this.combatTarget);
            Pixelfactor.IP.Engine.NpcPilot.UpdateNextComponentUseCooldownTimeForWeaponsFire(this);
            if (MEM64(x20 + 0x78) == 0) goto L_1FB65CC;
            if (MEM8(MEM64(x20 + 0x78) + 0xF1) == 0) goto L_1FB6584;
            Pixelfactor.IP.Engine.NpcPilot.SetTurretNextFireTime(this, x20);
            L_1FB6584:
            t7 = UnityEngine.Time.get_time();
            if (this.pilotSettings == 0) goto L_1FB65CC;
            this.nextCheckTurretTime = (t7 + (MEM32(this.pilotSettings + 0x18) >= 0 ? (*(0x2ADDC50) - (min(MEM32(this.pilotSettings + 0x18), ?) * *(0x2ADDC50))) : *(0x2ADDC50)));
            L_1FB65C0:
            return;
            L_1FB65CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FB65D0 Offset: 0x1FB65D0
        private void UpdateCombatFiringWhenInactive()
        {
            if ((*(0x3B0B1CE) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1FB6628;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TurretComponent>.GetEnumerator()));
            *(0x3B0B1CE) = 1;
            L_1FB6628:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.currentUnitComponents == 0) goto L_1FB674C;
            if (MEM64(this.currentUnitComponents + 0x178) == 0) {
                x0 = MEM64(this.currentUnitComponents + 0x178);
                goto L_1FB674C;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.currentUnitComponents + 0x178));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.MoveNext()));
            L_1FB6674:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FB6720;
            }
            if (0x3b0b000 == 0) {
                x0 = t2;
                goto L_1FB6740;
            }
            if (*(0x3B0B078) == 0) {
                x0 = t2;
                goto L_1FB6744;
            }
            if (MEM8(*(0x3B0B078) + 0xF1) == 0) {
                x0 = t2;
                x20 = 0x3b0b000;
                x8 = *(0x3B0B078);
                goto L_1FB66B8;
            }
            t3 = UnityEngine.Time.get_time();
            if (t3 <= *(0x3B0B068)) goto L_1FB6674;
            if (*(0x3B0B078) == 0) goto L_1FB6748;
            x20 = 0x3b0b000;
            x8 = *(0x3B0B078);
            L_1FB66B8:
            if (MEM8(x8 + 0x9D) == 0) goto L_1FB6674;
            t4 = Pixelfactor.IP.Engine.UnitComponents.TurretComponent.get_AutoFireActive(x20);
            if ((t4 & 1) != 0) {
                x0 = t4;
                goto L_1FB6674;
            }
            t5 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x2F8))(x20, this.combatTarget, 1, MEM64(MEM64(x20) + 0x300), x4, x5, x6, x7);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1FB6674;
            }
            t6 = Pixelfactor.IP.Engine.UnitComponents.TurretComponent.Fire(x20, this.combatTarget);
            if (MEM64(x20 + 0x78) == 0) {
                x0 = t6;
                goto L_1FB6750;
            }
            if (MEM8(MEM64(x20 + 0x78) + 0xF1) == 0) {
                x0 = t6;
                goto L_1FB6674;
            }
            Pixelfactor.IP.Engine.NpcPilot.SetTurretNextFireTime(this, x20);
            goto L_1FB6674;
            L_1FB6720:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1FB672C:
            return;
            L_1FB6740:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FB6744:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FB6748:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FB674C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FB6750:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FB6778;
            L_1FB6778:
            if (x1 != 1) {
                x19 = x0;
                goto L_1FB67AC;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t7) == 0) goto L_1FB672C;
            il2cpp_helper_0xAF5570(MEM64(t7));
            x19 = x0;
            L_1FB67AC:
            x20 = 0;
            goto L_1FB67B8;
            L_1FB67B8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1FB67D0;
            _Unwind_Resume(x19);
            L_1FB67D0:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FB6F78 Offset: 0x1FB6F78
        private void UpdateCountermeasureDeployment(NpcPilotBehaviourCountermeasureSettings countermeasureSettings)
        {
            if ((*(0x3B0B1CF) & 1) != 0) {
                x1 = countermeasureSettings;
                x19 = countermeasureSettings;
                x20 = this;
                goto L_1FB6FAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B1CF) = 1;
            L_1FB6FAC:
            local_c = 0;
            t1 = UnityEngine.Time.get_time();
            if (t1 <= this.countermeasureDeployNextCheckTime) goto L_1FB707C;
            t2 = UnityEngine.Time.get_time();
            if (countermeasureSettings == 0) goto L_1FB708C;
            this.countermeasureDeployNextCheckTime = (t2 + MEM32(countermeasureSettings + 0x3C));
            if (this.pilotSettings == 0) goto L_1FB708C;
            t3 = UnityEngine.Random.get_value();
            if (t3 >= 0) goto L_1FB707C;
            local_c = 0;
            if (this.currentUnit == 0) {
                x0 = this.currentUnit;
                goto L_1FB708C;
            }
            t4 = Pixelfactor.IP.Engine.Unit.GetNearestMissileLock(this.currentUnit, (sp + 12));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = t4;
                goto L_1FB7054;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = t4;
            L_1FB7054:
            t5 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t5 & 1) == 0) goto L_1FB707C;
            Pixelfactor.IP.Engine.NpcPilot.DeployCountermeasuresForMissile(this, countermeasureSettings, x21, x3);
            L_1FB707C:
            return;
            L_1FB708C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FB8BA0 Offset: 0x1FB8BA0
        private bool MissileFiredWithinReactionTime(Missile missile, NpcPilotBehaviourCountermeasureSettings settings)
        {
            if (settings == 0) {
                x0 = this;
                x1 = missile;
                x2 = settings;
                goto L_1FB8C08;
            }
            if (this.pilotSettings == 0) goto L_1FB8C08;
            if (missile == 0) goto L_1FB8C08;
            if (MEM64(missile + 0x40) == 0) {
                x0 = MEM64(missile + 0x40);
                goto L_1FB8C08;
            }
            t1 = Pixelfactor.IP.Engine.Projectile.get_LifeTime(MEM64(missile + 0x40));
            return (t1 > ((int)((MEM32(settings + 0x1C) + ((MEM32(settings + 0x18) - MEM32(settings + 0x1C)) * (MEM32(this.pilotSettings + 0x18) >= 0 ? min(MEM32(this.pilotSettings + 0x18), ?) : 0))))) ? 1 : 0);
            L_1FB8C08:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FB8C0C Offset: 0x1FB8C0C
        private float GetCountermeasureMaxDeploymentRange(NpcPilotBehaviourCountermeasureSettings settings)
        {
            if (settings == 0) {
                x0 = this;
                x1 = settings;
                goto L_1FB8C4C;
            }
            if (this.pilotSettings == 0) goto L_1FB8C4C;
            return this;
            L_1FB8C4C:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x1FB8AC4 Offset: 0x1FB8AC4
        private void DeployCountermeasuresForMissile(NpcPilotBehaviourCountermeasureSettings countermeasureSettings, float missileDistance, Missile missile)
        {
            t1 = Pixelfactor.IP.Engine.NpcPilot.MissileFiredWithinReactionTime(this, missileDistance, countermeasureSettings);
            if ((t1 & 1) == 0) goto L_1FB8B8C;
            t2 = Pixelfactor.IP.Engine.NpcPilot.GetCountermeasureMaxDeploymentRange(this, countermeasureSettings);
            if (t2 <= f0) goto L_1FB8B8C;
            if (this.currentUnitComponents == 0) goto L_1FB8B9C;
            if (MEM64(this.currentUnitComponents + 0x180) == 0) {
                x0 = MEM64(this.currentUnitComponents + 0x180);
                goto L_1FB8B9C;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(MEM64(this.currentUnitComponents + 0x180)) + 0x2F8))(MEM64(this.currentUnitComponents + 0x180), 0, 0, MEM64(MEM64(MEM64(this.currentUnitComponents + 0x180)) + 0x300), x4, x5, x6, x7);
            if ((t3 & 1) == 0) goto L_1FB8B8C;
            if (countermeasureSettings == 0) {
                x0 = t3;
                goto L_1FB8B9C;
            }
            if (MEM8(countermeasureSettings + 0x20) == 0) goto L_1FB8B8C;
            if (this.currentUnitComponents == 0) {
                x0 = t3;
                goto L_1FB8B9C;
            }
            if (MEM64(this.currentUnitComponents + 0x180) == 0) {
                x0 = MEM64(this.currentUnitComponents + 0x180);
                goto L_1FB8B9C;
            }
            Pixelfactor.IP.Engine.UnitComponents.TurretComponent.Fire(MEM64(this.currentUnitComponents + 0x180), 0);
            t4 = UnityEngine.Time.get_time();
            t5 = UnityEngine.Random.Range(0, x1);
            this.countermeasureDeployNextCheckTime = (t4 + t5);
            Pixelfactor.IP.Engine.NpcPilot.UpdateNextComponentUseCooldownTimeForWeaponsFire(this); // tail call
            return;
            L_1FB8B8C:
            return;
            L_1FB8B9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FB6824 Offset: 0x1FB6824
        private void UpdateMineTurretFiring()
        {
            if ((*(0x3B0B1D0) & 1) != 0) {
                x19 = this;
                goto L_1FB68C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ProjectileTurretComponent>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ProjectileTurretComponent>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ProjectileTurretComponent>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ProjectileTurretComponent>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ProjectileTurretComponent>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B1D0) = 1;
            L_1FB68C4:
            local_68 = 0;
            local_70 = 0;
            local_60 = 0;
            local_58 = 0;
            local_50 = 0;
            local_48 = 0;
            local_40 = 0;
            local_38 = 0;
            local_30 = 0;
            t1 = UnityEngine.Time.get_time();
            if (t1 <= this.componentUseCooldownTime) goto L_1FB6E14;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.combatTarget;
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_1FB6914;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.combatTarget;
            x24 = &slot(typeof(UnityEngine.Object));
            L_1FB6914:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1FB6E14;
            if (this.mineDropperTurrets == 0) {
                x0 = t2;
                goto L_1FB6E44;
            }
            if (MEM32(this.mineDropperTurrets + 0x18) < 1) goto L_1FB6E14;
            if (this.currentUnit == 0) {
                x0 = t2;
                goto L_1FB6E44;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = this.currentUnit;
                x21 = MEM64(this.currentUnit + 0xC0);
                goto L_1FB6958;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = this.currentUnit;
            x21 = MEM64(this.currentUnit + 0xC0);
            L_1FB6958:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_1FB6E14;
            if (x21 == 0) {
                x0 = t3;
                goto L_1FB6E44;
            }
            UnityEngine.Rigidbody.get_velocity(x21);
            if (*(0x3B067B8) != 0) {
                f11 = f2;
                f12 = f0;
                f13 = f1;
                goto L_1FB69A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B067B8) = 1;
            f11 = f2;
            f12 = f0;
            f13 = f1;
            L_1FB69A8:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) goto L_1FB69C0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            L_1FB69C0:
            if (*(0x3B0666F) != 0) goto L_1FB69E0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            L_1FB69E0:
            local_14 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            local_10 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x4);
            local_c = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = this.combatTargetRigidBody;
                goto L_1FB6A1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = this.combatTargetRigidBody;
            L_1FB6A1C:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) goto L_1FB6A48;
            if (this.combatTargetRigidBody == 0) {
                x0 = this.combatTargetRigidBody;
                goto L_1FB6E44;
            }
            UnityEngine.Rigidbody.get_velocity(this.combatTargetRigidBody);
            local_10 = f1;
            local_18 = f0;
            local_c = f2;
            L_1FB6A48:
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1FB6A60;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1FB6A60:
            if (*(0x3B07B16) != 0) goto L_1FB6A80;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1FB6A80:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1FB6A94;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1FB6A94:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FB6E44;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1FB6E44;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x25 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x2C0);
                goto L_1FB6AC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x25 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x2C0);
            L_1FB6AC4:
            if (*(0x3B067FB) != 0) goto L_1FB6AE4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1FB6AE4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1FB6AF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1FB6AF8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1FB6E44;
            }
            t5 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t5 == 0) {
                x0 = t5;
                goto L_1FB6E44;
            }
            if (sqrt(((f11 * f11) + ((f12 * f12) + (f13 * f13)))) <= MEM32(t5 + 0x5A0)) goto L_1FB6E14;
            if (this.mineDropperTurrets == 0) {
                x0 = this.mineDropperTurrets;
                goto L_1FB6E44;
            }
            t6 = System.Collections.Generic.List<object>.GetEnumerator(this.mineDropperTurrets);
            local_60 = f0;
            local_70 = local_28;
            f15 = ?;
            f8 = 0;
            x0 = t6;
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<ProjectileTurretComponent>.Dispose()));
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<ProjectileTurretComponent>.MoveNext()));
            L_1FB6B78:
            t7 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x60));
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_1FB6E08;
            }
            if (x21 == 0) {
                x0 = t7;
                goto L_1FB6E40;
            }
            t8 = INDIRECT_CALL(MEM64(MEM64(x21) + 0x2F8))(x21, 0, 0, MEM64(MEM64(x21) + 0x300), x4, x5, x6, x7);
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_1FB6B78;
            }
            if (MEM64(x21 + 0x80) == 0) {
                x0 = t8;
                goto L_1FB6E48;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = MEM64(MEM64(x21 + 0x80) + 0x68);
                goto L_1FB6BCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = MEM64(MEM64(x21 + 0x80) + 0x68);
            L_1FB6BCC:
            t9 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t9 & 1) == 0) {
                x0 = t9;
                goto L_1FB6B78;
            }
            if (x25 == 0) {
                x0 = t9;
                goto L_1FB6E4C;
            }
            if (MEM8(x25 + 0x28) == 0) {
                x0 = t9;
                goto L_1FB6C00;
            }
            if (x22 == 0) {
                x0 = t9;
                goto L_1FB6E74;
            }
            if (this.nearestNonHostileTargetDistance <= MEM32(x22 + 0x44)) {
                x0 = t9;
                goto L_1FB6B78;
            }
            x0 = t9;
            L_1FB6C00:
            if (MEM64(x21 + 0x80) == 0) goto L_1FB6E50;
            if (this.currentUnit == 0) goto L_1FB6E54;
            if (MEM64(this.currentUnit + 0x88) == 0) {
                x0 = MEM64(this.currentUnit + 0x88);
                goto L_1FB6E58;
            }
            t10 = Pixelfactor.IP.Engine.UnitComponentHolder.get_CurrentMaxSpeed(MEM64(this.currentUnit + 0x88));
            t11 = UnityEngine.Component.get_transform(x20);
            if (t11 == 0) {
                x0 = t11;
                goto L_1FB6E5C;
            }
            UnityEngine.Transform.get_position(t11);
            t12 = UnityEngine.Component.get_transform(x20);
            if (t12 == 0) {
                x0 = t12;
                goto L_1FB6E60;
            }
            UnityEngine.Transform.get_forward(t12);
            local_50 = (f0 + ((MEM32(MEM64(x21 + 0x80) + 0x80) / MEM32(MEM64(x21 + 0x80) + 0x88)) * (t10 * f0)));
            local_58 = (f1 + ((MEM32(MEM64(x21 + 0x80) + 0x80) / MEM32(MEM64(x21 + 0x80) + 0x88)) * (t10 * f1)));
            local_58 = (f2 + ((MEM32(MEM64(x21 + 0x80) + 0x80) / MEM32(MEM64(x21 + 0x80) + 0x88)) * (t10 * f2)));
            t13 = UnityEngine.Component.get_transform(x21);
            if (t13 == 0) {
                x0 = t13;
                goto L_1FB6E64;
            }
            UnityEngine.Transform.get_position(t13);
            t14 = UnityEngine.Component.get_transform(x21);
            if (t14 == 0) {
                x0 = t14;
                goto L_1FB6E68;
            }
            t15 = UnityEngine.Transform.get_forward(t14);
            local_40 = (f0 + (MEM32(MEM64(x21 + 0x80) + 0x80) * f0));
            local_48 = (f1 + (MEM32(MEM64(x21 + 0x80) + 0x80) * f1));
            local_48 = (f2 + (MEM32(MEM64(x21 + 0x80) + 0x80) * f2));
            t16 = Pixelfactor.IP.Engine.NpcPilot.GetDistance2D((sp + 0x50), (sp + 0x40));
            if (this.pilotSettings == 0) goto L_1FB6E6C;
            if (x22 == 0) goto L_1FB6E70;
            if (t16 <= (MEM32(x22 + 0x44) * (MEM32(x25 + 0x20) + ((MEM32(this.pilotSettings + 0x18) >= 0 ? min(MEM32(this.pilotSettings + 0x18), f15) : f8) * (MEM32(x25 + 0x24) - MEM32(x25 + 0x20)))))) goto L_1FB6B78;
            if (this.combatTarget == 0) {
                x0 = this.combatTarget;
                goto L_1FB6E78;
            }
            t17 = UnityEngine.Component.get_transform(this.combatTarget);
            if (t17 == 0) {
                x0 = t17;
                goto L_1FB6E7C;
            }
            t18 = UnityEngine.Transform.get_position(t17);
            local_30 = ((MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8)) * (MEM32(MEM64(x21 + 0x80) + 0x80) / MEM32(MEM64(x21 + 0x80) + 0x88))) + f0);
            local_38 = ((f1 * (MEM32(MEM64(x21 + 0x80) + 0x80) / MEM32(MEM64(x21 + 0x80) + 0x88))) + f1);
            local_38 = ((f2 * (MEM32(MEM64(x21 + 0x80) + 0x80) / MEM32(MEM64(x21 + 0x80) + 0x88))) + f2);
            t19 = Pixelfactor.IP.Engine.NpcPilot.GetDistance2D((sp + 0x40), (sp + 0x30));
            if (this.pilotSettings == 0) goto L_1FB6E80;
            if (t19 >= 0) goto L_1FB6B78;
            Pixelfactor.IP.Engine.UnitComponents.TurretComponent.Fire(x21, this.combatTarget);
            t20 = Pixelfactor.IP.Engine.NpcPilot.get_Sector(this);
            if (t20 == 0) {
                x0 = t20;
                goto L_1FB6E84;
            }
            Pixelfactor.IP.Engine.Sector.RegisterMineDeployment(t20);
            Pixelfactor.IP.Engine.NpcPilot.StartAvoidTarget(this, 0, 4, x3, x4);
            Pixelfactor.IP.Engine.NpcPilot.UpdateNextComponentUseCooldownTimeForWeaponsFire(this);
            L_1FB6E08:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x60));
            L_1FB6E14:
            return;
            L_1FB6E40:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FB6E44:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FB6E48:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FB6E4C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FB6E50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FB6E54:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FB6E58:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FB6E5C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FB6E60:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FB6E64:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FB6E68:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FB6E6C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FB6E70:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FB6E74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FB6E78:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FB6E7C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FB6E80:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FB6E84:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FB6F14;
            L_1FB6F14:
            if (x1 != 1) {
                x19 = x0;
                goto L_1FB6F48;
            }
            t21 = __cxa_begin_catch(x0);
            t22 = __cxa_end_catch(t21);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x60));
            if (MEM64(t21) == 0) goto L_1FB6E14;
            il2cpp_helper_0xAF5570(MEM64(t21));
            x19 = x0;
            L_1FB6F48:
            x20 = 0;
            goto L_1FB6F54;
            L_1FB6F54:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x60));
            if (x20 != 0) goto L_1FB6F6C;
            _Unwind_Resume(x19);
            L_1FB6F6C:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FB8C6C Offset: 0x1FB8C6C
        public bool get_LowCapacitorCooldownActive()
        {
            return this.lowCapacitorCooldownActive;
        }

        // RVA: 0x1FB67DC Offset: 0x1FB67DC
        public void set_LowCapacitorCooldownActive(bool value)
        {
            if (this.lowCapacitorCooldownActive == (value & 1)) goto L_1FB681C;
            this.lowCapacitorCooldownActive = (value & 1);
            if ((value & 1) == 0) goto L_1FB681C;
            t1 = UnityEngine.Random.Range(0, value);
            this.lowCapacitorCooldownCharge = t1;
            t2 = UnityEngine.Time.get_time();
            this.lowCapacitorCooldownTime = t2;
            L_1FB681C:
            return;
        }

        // RVA: 0x1FB44E4 Offset: 0x1FB44E4
        private void SetTurretNextFireTime(TurretComponent t)
        {
            t1 = UnityEngine.Time.get_time();
            t2 = Pixelfactor.IP.Engine.NpcPilot.GetRestrictedWeaponFireDelayTime(this, t);
            if (t == 0) goto L_1FB452C;
            MEM32(t + 0x68) = (t1 + t2);
            return;
            L_1FB452C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FB8C74 Offset: 0x1FB8C74
        private float GetRestrictedWeaponFireDelayTime(TurretComponent t)
        {
            if (this.pilotSettings == 0) {
                x0 = this;
                x1 = t;
                goto L_1FB8CE8;
            }
            if (t == 0) goto L_1FB8CE8;
            if (MEM64(t + 0x78) == 0) goto L_1FB8CE8;
            t1 = powf(((MEM32(this.pilotSettings + 0x18) * *(0x2B42320)) + (MEM32(this.pilotSettings + 0x1C) * *(0x2B421D8))), MEM32(MEM64(t + 0x78) + 0xA0));
            return x0;
            L_1FB8CE8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FB0DB4 Offset: 0x1FB0DB4
        private void ResetNavpointArrivalDefaults()
        {
            Pixelfactor.IP.Engine.NpcPilot.ResetNavpointArrivalDefaults(this, (this + 0x134)); // tail call
            return;
        }

        // RVA: 0x1FB8CEC Offset: 0x1FB8CEC
        private void ResetNavpointArrivalDefaults(ref NpcPilotNavpoint navpoint)
        {
            if ((*(0x3B0B1D1) & 1) != 0) {
                x1 = navpoint;
                x19 = navpoint;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x21 = this;
                goto L_1FB8D2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0B1D1) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1FB8D2C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1FB8D3C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1FB8D3C:
            if (*(0x3B07B16) != 0) {
                x22 = 0x3b07000;
                goto L_1FB8D5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x22 = 0x3b07000;
            L_1FB8D5C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FB8D70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FB8D70:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FB8E70;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1FB8E70;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x78) == 0) goto L_1FB8E70;
            MEM32(navpoint + 0x10) = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x78) + 0x30);
            if (MEM8(x22 + 0xB16) != 0) goto L_1FB8DB0;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x22 + 0xB16) = 1;
            x0 = MEM64(x20);
            L_1FB8DB0:
            if (MEM32(x0 + 0xE0) != 0) goto L_1FB8DC0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x20);
            L_1FB8DC0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FB8E70;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1FB8E70;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x78) == 0) goto L_1FB8E70;
            if (this.currentUnit == 0) goto L_1FB8E70;
            if (MEM64(this.currentUnit + 0xE0) == 0) {
                x0 = MEM64(this.currentUnit + 0xE0);
                goto L_1FB8E70;
            }
            t1 = Pixelfactor.IP.Engine.UnitClass.get_ShieldRingRadius(MEM64(this.currentUnit + 0xE0));
            if (MEM8(x22 + 0xB16) != 0) {
                f8 = t1;
                f9 = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x78) + 0x28);
                goto L_1FB8E18;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            f8 = t1;
            f9 = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x78) + 0x28);
            L_1FB8E18:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FB8E2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FB8E2C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FB8E70;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1FB8E70;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x78) == 0) goto L_1FB8E70;
            MEM32(navpoint + 0x14) = (f9 > (f8 * MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x78) + 0x2C)) ? f9 : (f8 * MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x78) + 0x2C)));
            return;
            L_1FB8E70:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FB0C30 Offset: 0x1FB0C30
        private void ResetNavpointSlowArrivalDefaults()
        {
            if ((*(0x3B0B1D2) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1FB0C68;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0B1D2) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1FB0C68:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1FB0C78;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1FB0C78:
            if (*(0x3B07B16) != 0) {
                x21 = 0x3b07000;
                goto L_1FB0C98;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x21 = 0x3b07000;
            L_1FB0C98:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FB0CAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FB0CAC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FB0DB0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1FB0DB0;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x78) == 0) goto L_1FB0DB0;
            MEM32(this + 0x144) = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x78) + 0x34);
            if (MEM8(x21 + 0xB16) != 0) goto L_1FB0CEC;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x21 + 0xB16) = 1;
            x0 = MEM64(x20);
            L_1FB0CEC:
            if (MEM32(x0 + 0xE0) != 0) goto L_1FB0CFC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x20);
            L_1FB0CFC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FB0DB0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1FB0DB0;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x78) == 0) goto L_1FB0DB0;
            if (this.currentUnit == 0) goto L_1FB0DB0;
            if (MEM64(this.currentUnit + 0xE0) == 0) {
                x0 = MEM64(this.currentUnit + 0xE0);
                goto L_1FB0DB0;
            }
            t1 = Pixelfactor.IP.Engine.UnitClass.get_ShieldRingRadius(MEM64(this.currentUnit + 0xE0));
            if (MEM8(x21 + 0xB16) != 0) {
                f8 = t1;
                f9 = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x78) + 0x28);
                goto L_1FB0D54;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x21 + 0xB16) = 1;
            f8 = t1;
            f9 = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x78) + 0x28);
            L_1FB0D54:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FB0D68;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FB0D68:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FB0DB0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1FB0DB0;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x78) == 0) goto L_1FB0DB0;
            MEM32(this + 0x148) = ((f9 * ?) > (f8 * MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x78) + 0x2C)) ? (f9 * ?) : (f8 * MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x78) + 0x2C)));
            return;
            L_1FB0DB0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FAEF94 Offset: 0x1FAEF94
        private void SetFleet(Fleet value)
        {
            if ((*(0x3B0B1D3) & 1) != 0) {
                x19 = this;
                x22 = value;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1FAEFD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B1D3) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1FAEFD0:
            MEM64((this + 0x98)) = value;
            IL2CPP_WRITE_BARRIER((this + 0x98), value);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = (this + 0x98);
                x21 = this.fleet;
                goto L_1FAEFF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = (this + 0x98);
            x21 = this.fleet;
            L_1FAEFF8:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_1FAF020;
            if (x21 == 0) {
                x0 = t1;
                goto L_1FAF0EC;
            }
            Pixelfactor.IP.Engine.Fleet.RemoveNpc(x21, this);
            L_1FAF020:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(x20);
                goto L_1FAF034;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(x20);
            L_1FAF034:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1FAF0DC;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = this.currentUnit;
                goto L_1FAF05C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = this.currentUnit;
            L_1FAF05C:
            t3 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t3 & 1) == 0) goto L_1FAF078;
            Pixelfactor.IP.Engine.NpcPilot.FindUnit(this);
            L_1FAF078:
            if (MEM64(x20) == 0) {
                x0 = MEM64(x20);
                goto L_1FAF0EC;
            }
            Pixelfactor.IP.Engine.Fleet.AddNpc(MEM64(x20), this);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.currentUnit;
                goto L_1FAF0A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.currentUnit;
            L_1FAF0A0:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_1FAF0DC;
            if (this.fleet == 0) {
                x0 = t4;
                goto L_1FAF0EC;
            }
            if (this.currentUnit == 0) {
                x0 = this.currentUnit;
                goto L_1FAF0EC;
            }
            Pixelfactor.IP.Engine.Unit.set_Faction(this.currentUnit, MEM64(this.fleet + 0x148)); // tail call
            return;
            L_1FAF0DC:
            return;
            L_1FAF0EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FB8C50 Offset: 0x1FB8C50
        public Rigidbody get_UnitRigidBody()
        {
            if (this.currentUnit == 0) {
                x0 = this;
                goto L_1FB8C68;
            }
            return MEM64(this.currentUnit + 0xC0);
            L_1FB8C68:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FAFBF4 Offset: 0x1FAFBF4
        public Faction get_Faction()
        {
            if ((*(0x3B0B1D4) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1FAFC28;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B1D4) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1FAFC28:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = this.person;
                goto L_1FAFC3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = this.person;
            L_1FAFC3C:
            t1 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t1 & 1) == 0) {
                x0 = 0;
                goto L_1FAFC60;
            }
            if (x19 == 0) {
                x0 = 0;
                goto L_1FAFC6C;
            }
            x0 = MEM64(x19 + 0x88);
            L_1FAFC60:
            return x0;
            L_1FAFC6C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FB1394 Offset: 0x1FB1394
        private bool requireTurn()
        {
            return (abs(this.desiredBearing) > *(0x2ADDD84) ? 1 : 0);
        }

        // RVA: 0x1FB5D48 Offset: 0x1FB5D48
        private void ControlUnitTurn(ActiveUnitShip activeShip)
        {
            if (this.angularArrive != 0) goto L_1FB5E04;
            Pixelfactor.IP.Engine.NpcPilot.UpdateDesiredBearing(this);
            if (activeShip == 0) goto L_1FB5E18;
            t1 = UnityEngine.Time.get_deltaTime();
            if (abs((this.desiredBearing + (MEM32(activeShip + 0x18) * t1))) >= 0) {
                x19 = this;
                x20 = activeShip;
                goto L_1FB5DB4;
            }
            Pixelfactor.IP.Engine.NpcPilot.AngularArrive(this); // tail call
            return;
            L_1FB5DB4:
            if (this.currentUnitComponents == 0) {
                x0 = this.currentUnitComponents;
                goto L_1FB5E18;
            }
            t2 = Pixelfactor.IP.Engine.UnitComponentHolder.get_UnitClass(this.currentUnitComponents);
            if (this.currentUnitComponents == 0) {
                x0 = t2;
                goto L_1FB5E18;
            }
            if (this.Engine == 0) {
                x0 = this.Engine;
                goto L_1FB5E18;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(this.Engine);
            if (t3 == 0) {
                x0 = t3;
                goto L_1FB5E18;
            }
            t4 = Pixelfactor.IP.Engine.NpcPilot.ApplyDesiredBearing(t3, x1, x2, x3, x4);
            this.newDesiredTurn = t4;
            L_1FB5E04:
            return;
            L_1FB5E18:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FB1338 Offset: 0x1FB1338
        private void UpdateDesiredBearing()
        {
            if (this.currentUnit == 0) {
                x0 = this.currentUnit;
                goto L_1FB1390;
            }
            t1 = UnityEngine.Component.get_transform(this.currentUnit);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FB1390;
            }
            UnityEngine.Transform.get_localEulerAngles(t1);
            t2 = Pixelfactor.Maths.WrapValue(0, x1, x2);
            this.desiredBearing = t2;
            return;
            L_1FB1390:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FB13F0 Offset: 0x1FB13F0
        private void AngularArrive()
        {
            if ((*(0x3B0B1D5) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1FB1430;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0B1D5) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1FB1430:
            this.newDesiredTurn = 0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.currentUnit;
                goto L_1FB1448;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.currentUnit;
            L_1FB1448:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1FB14C4;
            if (x20 == 0) {
                x0 = t1;
                goto L_1FB14FC;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(x20 + 0x70);
                goto L_1FB1474;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(x20 + 0x70);
            L_1FB1474:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1FB14C4;
            if (x20 == 0) {
                x0 = t2;
                goto L_1FB14FC;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(x20 + 0xC8);
                goto L_1FB14A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(x20 + 0xC8);
            L_1FB14A0:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1FB14C4;
            if (x20 == 0) {
                x0 = t3;
                goto L_1FB14FC;
            }
            Pixelfactor.IP.Engine.ActiveUnitShip.RemoveForces(x20);
            L_1FB14C4:
            this.angularArrive = 1;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x19 = this.currentUnit;
                goto L_1FB14E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x19 = this.currentUnit;
            L_1FB14E8:
            Pixelfactor.IP.Engine.UnitExtensions.ClearZAndXRotation(x19); // tail call
            return;
            L_1FB14FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FB3C48 Offset: 0x1FB3C48
        private void MoveToNavpointInactive(float elapsedTime)
        {
            if ((*(0x3B0B1D6) & 1) != 0) {
                f11 = f0;
                x0 = this;
                x1 = elapsedTime;
                x19 = this;
                goto L_1FB3CA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B1D6) = 1;
            f11 = f0;
            L_1FB3CA0:
            if (f11 == 0) goto L_1FB3CE8;
            if (this.currentUnit == 0) goto L_1FB4298;
            if (MEM64(this.currentUnit + 0x88) == 0) goto L_1FB4298;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this.currentUnit + 0x88) + 0x100);
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_1FB3CD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(this.currentUnit + 0x88) + 0x100);
            x24 = &slot(typeof(UnityEngine.Object));
            L_1FB3CD4:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) goto L_1FB3D10;
            L_1FB3CE8:
            return;
            L_1FB3D10:
            if (this.currentUnit == 0) {
                x0 = this.currentUnit;
                goto L_1FB4298;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this.currentUnit) + 0x1B8))(this.currentUnit, MEM64(MEM64(this.currentUnit) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (*(0x3B067B8) != 0) {
                f10 = f1;
                f12 = f2;
                f13 = MEM32(this + 0x13C);
                f14 = MEM32(this + 0x138);
                f8 = f0;
                f9 = this.targetNavpoint;
                x21 = 0x3b06000;
                goto L_1FB3D5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B067B8) = 1;
            f10 = f1;
            f12 = f2;
            f13 = MEM32(this + 0x13C);
            f14 = MEM32(this + 0x138);
            f8 = f0;
            f9 = this.targetNavpoint;
            x21 = 0x3b06000;
            L_1FB3D5C:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f10 = (f14 - f10);
                f8 = (f13 - f12);
                f9 = (f9 - f8);
                x0 = typeof(System.Math);
                x22 = &slot(typeof(System.Math));
                goto L_1FB3D80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f10 = (f14 - f10);
            f8 = (f13 - f12);
            f9 = (f9 - f8);
            x22 = &slot(typeof(System.Math));
            L_1FB3D80:
            this.lastNavPointDistance = sqrt(((f8 * f8) + ((f9 * f9) + (f10 * f10))));
            if (this.targetNavpointType != 2) {
                f0 = sqrt(((f8 * f8) + ((f9 * f9) + (f10 * f10))));
                f14 = (f9 * f9);
                f15 = (f8 * f8);
                goto L_1FB3DC0;
            }
            if (this.fleet == 0) {
                x0 = this.fleet;
                goto L_1FB4298;
            }
            Pixelfactor.IP.Engine.Fleet.NotifyNpcPilotDistanceFromNavpoint(this.fleet, this, 0);
            f0 = this.lastNavPointDistance;
            f14 = (f9 * f9);
            f15 = (f8 * f8);
            L_1FB3DC0:
            if (f0 <= 0) {
                f12 = 0;
                goto L_1FB3E68;
            }
            Pixelfactor.IP.Engine.NpcPilot.getPreferredThrottle(this);
            if (x20 == 0) goto L_1FB4298;
            Pixelfactor.IP.Engine.UnitComponents.UnitEngineComponent.set_EngineThrottle(x20, 0);
            if (this.lastNavPointDistance >= 0) goto L_1FB3E24;
            if (this.currentUnitComponents == 0) {
                x0 = this.currentUnitComponents;
                goto L_1FB4298;
            }
            t3 = Pixelfactor.IP.Engine.UnitComponentHolder.get_CurrentMaxSpeed(this.currentUnitComponents);
            if (t3 <= 0) goto L_1FB3E24;
            if ((this.lastNavPointDistance / t3) >= 0) goto L_1FB3E24;
            f11 = (this.lastNavPointDistance / t3);
            L_1FB3E24:
            Pixelfactor.IP.Engine.UnitComponents.UnitEngineComponent.CalculateRelativeForceAndReduceCapacitor(x20, 1, 0, 0);
            if (this.currentUnit == 0) goto L_1FB4298;
            if (MEM64(this.currentUnit + 0xE0) == 0) goto L_1FB4298;
            t4 = Pixelfactor.IP.Engine.UnitComponents.UnitEngineClass.CalculateMaxSpeed(0, x1, x2);
            f0 = this.lastNavPointDistance;
            f10 = 0;
            f12 = t4;
            L_1FB3E68:
            if ((f0 - f12) <= MEM32(this + 0x148)) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x23 = &slot(typeof(UnityEngine.Vector3));
                x25 = 0x3b06000;
                goto L_1FB3EEC;
            }
            if (*(0x3B0670F) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x23 = &slot(typeof(UnityEngine.Vector3));
                x25 = 0x3b06000;
                goto L_1FB3EAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0670F) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x23 = &slot(typeof(UnityEngine.Vector3));
            x25 = 0x3b06000;
            L_1FB3EAC:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1FB3EBC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1FB3EBC:
            if (sqrt((f15 + (f14 + (f10 * f10)))) <= *(0x2ADDC54)) {
                f15 = sqrt((f15 + (f14 + (f10 * f10))));
                goto L_1FB40D4;
            }
            f0 = (f9 / sqrt((f15 + (f14 + (f10 * f10)))));
            f1 = (f10 / sqrt((f15 + (f14 + (f10 * f10)))));
            f15 = sqrt((f15 + (f14 + (f10 * f10))));
            f2 = (f8 / sqrt((f15 + (f14 + (f10 * f10)))));
            goto L_1FB4100;
            L_1FB3EEC:
            if (MEM8(x25 + 0x66F) != 0) {
                x26 = this.currentUnitComponents;
                goto L_1FB3F0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            MEM8(x25 + 0x66F) = 1;
            x26 = this.currentUnitComponents;
            L_1FB3F0C:
            if (x26 == 0) goto L_1FB4298;
            MEM64(x26 + 0x2C) = MEM64(MEM64(MEM64(x23) + 0xB8));
            MEM32(x26 + 0x34) = MEM32(MEM64(MEM64(x23) + 0xB8) + 0x8);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                f11 = MEM32(this + 0x138);
                f12 = MEM32(this + 0x13C);
                f13 = this.targetNavpoint;
                x20 = this.currentUnit;
                goto L_1FB3F48;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            f11 = MEM32(this + 0x138);
            f12 = MEM32(this + 0x13C);
            f13 = this.targetNavpoint;
            x20 = this.currentUnit;
            L_1FB3F48:
            Pixelfactor.IP.Engine.EngineASX.MoveShipToSectorPosition(x20, 0);
            Pixelfactor.IP.Engine.NpcPilot.ArrivedAtNavpoint(this, this.targetNavpointType);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = this.fleet;
                goto L_1FB3F80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = this.fleet;
            L_1FB3F80:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) goto L_1FB4018;
            if (this.fleet == 0) {
                x0 = this.fleet;
                goto L_1FB4298;
            }
            t6 = Pixelfactor.IP.Engine.Fleet.get_PilotCount(this.fleet);
            if (t6 > 1) goto L_1FB3FDC;
            if (this.fleet == 0) {
                x0 = t6;
                goto L_1FB4298;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = MEM64(this.fleet + 0x110);
                goto L_1FB3FC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = MEM64(this.fleet + 0x110);
            L_1FB3FC8:
            t7 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t7 & 1) == 0) goto L_1FB4018;
            L_1FB3FDC:
            if (this.currentUnit == 0) {
                x0 = this.currentUnit;
                goto L_1FB4298;
            }
            t8 = UnityEngine.Component.get_transform(this.currentUnit);
            if (this.fleet == 0) {
                x0 = t8;
                goto L_1FB4298;
            }
            t9 = UnityEngine.Component.get_transform(this.fleet);
            if (t9 == 0) {
                x0 = t9;
                goto L_1FB4298;
            }
            t10 = UnityEngine.Transform.get_localRotation(t9);
            if (t8 != 0) {
                x20 = t8;
                goto L_1FB4258;
            }
            x0 = t10;
            goto L_1FB4298;
            L_1FB4018:
            if (MEM8(x25 + 0x66F) != 0) goto L_1FB4034;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            MEM8(x25 + 0x66F) = 1;
            L_1FB4034:
            if ((((f8 - MEM32(MEM64(MEM64(x23) + 0xB8) + 0x8)) * (f8 - MEM32(MEM64(MEM64(x23) + 0xB8) + 0x8))) + (((f9 - MEM32(MEM64(MEM64(x23) + 0xB8))) * (f9 - MEM32(MEM64(MEM64(x23) + 0xB8)))) + ((f10 - MEM32(MEM64(MEM64(x23) + 0xB8) + 0x4)) * (f10 - MEM32(MEM64(MEM64(x23) + 0xB8) + 0x4))))) < 0) goto L_1FB4264;
            if (MEM8(x21 + 0x7B8) != 0) goto L_1FB4090;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            MEM8(x21 + 0x7B8) = 1;
            L_1FB4090:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1FB40A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1FB40A0:
            if (this.currentUnit == 0) goto L_1FB4298;
            if (MEM64(this.currentUnit + 0xE0) == 0) {
                x0 = MEM64(this.currentUnit + 0xE0);
                goto L_1FB4298;
            }
            t11 = Pixelfactor.IP.Engine.UnitClass.get_ShieldRingRadius(MEM64(this.currentUnit + 0xE0));
            if (sqrt((f15 + (f14 + (f10 * f10)))) > t11) goto L_1FB41FC;
            goto L_1FB4264;
            L_1FB40D4:
            if (MEM8(x25 + 0x66F) != 0) goto L_1FB40F0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            MEM8(x25 + 0x66F) = 1;
            L_1FB40F0:
            f0 = MEM32(MEM64(MEM64(x23) + 0xB8));
            f1 = MEM32(MEM64(MEM64(x23) + 0xB8) + 0x4);
            f2 = MEM32(MEM64(MEM64(x23) + 0xB8) + 0x8);
            L_1FB4100:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                f12 = (f12 * f2);
                f13 = (f12 * f1);
                f14 = (f12 * f0);
                x20 = this.currentUnit;
                goto L_1FB4120;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            f12 = (f12 * f2);
            f13 = (f12 * f1);
            f14 = (f12 * f0);
            x20 = this.currentUnit;
            L_1FB4120:
            Pixelfactor.IP.Engine.EngineASX.TranslateShip(x20, 0);
            if (this.currentUnitComponents == 0) goto L_1FB4298;
            MEM64(this.currentUnitComponents + 0x2C) = (f14 / f11);
            MEM64(this.currentUnitComponents + 0x34) = (f13 / f11);
            MEM32(this.currentUnitComponents + 0x34) = (f12 / f11);
            if (MEM8(x25 + 0x66F) != 0) goto L_1FB4170;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            MEM8(x25 + 0x66F) = 1;
            L_1FB4170:
            if ((((f8 - MEM32(MEM64(MEM64(x23) + 0xB8) + 0x8)) * (f8 - MEM32(MEM64(MEM64(x23) + 0xB8) + 0x8))) + (((f9 - MEM32(MEM64(MEM64(x23) + 0xB8))) * (f9 - MEM32(MEM64(MEM64(x23) + 0xB8)))) + ((f10 - MEM32(MEM64(MEM64(x23) + 0xB8) + 0x4)) * (f10 - MEM32(MEM64(MEM64(x23) + 0xB8) + 0x4))))) < 0) goto L_1FB4264;
            if (MEM8(x21 + 0x7B8) != 0) goto L_1FB41CC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            MEM8(x21 + 0x7B8) = 1;
            L_1FB41CC:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1FB41DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1FB41DC:
            if (this.currentUnit == 0) goto L_1FB4298;
            if (MEM64(this.currentUnit + 0xE0) == 0) {
                x0 = MEM64(this.currentUnit + 0xE0);
                goto L_1FB4298;
            }
            t12 = Pixelfactor.IP.Engine.UnitClass.get_ShieldRingRadius(MEM64(this.currentUnit + 0xE0));
            if (f15 <= t12) goto L_1FB4264;
            L_1FB41FC:
            if (this.currentUnit == 0) {
                x0 = this.currentUnit;
                goto L_1FB4298;
            }
            t13 = UnityEngine.Component.get_transform(this.currentUnit);
            if (*(0x3B06671) != 0) {
                x20 = t13;
                goto L_1FB4230;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B06671) = 1;
            x20 = t13;
            L_1FB4230:
            t14 = UnityEngine.Quaternion.LookRotation(0, x1);
            if (x20 == 0) {
                x0 = t14;
                goto L_1FB4298;
            }
            L_1FB4258:
            UnityEngine.Transform.set_localRotation(x20, 0);
            L_1FB4264:
            if (this.currentUnit == 0) {
                x0 = this.currentUnit;
                goto L_1FB4298;
            }
            Pixelfactor.IP.Engine.Unit.UpdateGasCloud(this.currentUnit); // tail call
            return;
            L_1FB4298:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FB2F84 Offset: 0x1FB2F84
        private void MoveToNavpointInActiveSector(ref float newDesiredThrottle)
        {
            if ((*(0x3B0B1D7) & 1) != 0) {
                x1 = newDesiredThrottle;
                x19 = this;
                x20 = newDesiredThrottle;
                x8 = *(0x3B0B1D7);
                goto L_1FB3050;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Vector3>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Vector3>.RemoveAt()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Vector3>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Vector3>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Vector3>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<WorldNavpoint>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Vector3>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B1D7) = 1;
            x8 = 1;
            L_1FB3050:
            local_f8 = 0;
            local_f0 = 0;
            local_e8 = 0;
            local_e0 = 0;
            local_d8 = 0;
            local_d0 = 0;
            local_16c = 0;
            local_bc = f0;
            local_a0 = f0;
            local_a8 = f0;
            local_110 = MEM64((this + 0x134) + 0x10);
            local_100 = MEM64((this + 0x134));
            if (this.currentUnit == 0) {
                x0 = this.currentUnit;
                goto L_1FB39FC;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this.currentUnit) + 0x1B8))(this.currentUnit, MEM64(MEM64(this.currentUnit) + 0x1C0), x2, x3, x4, x5, x6, x7);
            local_f0 = (this.targetNavpoint - f0);
            local_f8 = (MEM32(this + 0x138) - f1);
            local_f8 = (MEM32(this + 0x13C) - f2);
            if (*(0x3B067B8) != 0) {
                f10 = (MEM32(this + 0x138) - f1);
                f8 = (MEM32(this + 0x13C) - f2);
                f9 = (this.targetNavpoint - f0);
                x24 = 0x3b06000;
                goto L_1FB30E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B067B8) = 1;
            f10 = (MEM32(this + 0x138) - f1);
            f8 = (MEM32(this + 0x13C) - f2);
            f9 = (this.targetNavpoint - f0);
            x24 = 0x3b06000;
            L_1FB30E0:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                x25 = &slot(typeof(System.Math));
                goto L_1FB30F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            x25 = &slot(typeof(System.Math));
            L_1FB30F8:
            this.lastNavPointDistance = sqrt(((f8 * f8) + ((f9 * f9) + (f10 * f10))));
            if (this.targetNavpointType != 2) goto L_1FB3138;
            if (this.fleet == 0) {
                x0 = this.fleet;
                goto L_1FB39FC;
            }
            Pixelfactor.IP.Engine.Fleet.NotifyNpcPilotDistanceFromNavpoint(this.fleet, this, 0);
            L_1FB3138:
            t2 = Pixelfactor.IP.Engine.NpcPilot.CanPathfind(this, x1);
            if ((t2 & 1) == 0) goto L_1FB34F4;
            if (this.currentUnit == 0) {
                x0 = this.currentUnit;
                goto L_1FB39FC;
            }
            t3 = UnityEngine.Component.get_transform(this.currentUnit);
            if (t3 == 0) {
                x0 = t3;
                goto L_1FB39FC;
            }
            UnityEngine.Transform.get_forward(t3);
            local_168 = f2;
            if (this.currentUnit == 0) {
                x0 = this.currentUnit;
                goto L_1FB39FC;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(this.currentUnit) + 0x208))(this.currentUnit, MEM64(MEM64(this.currentUnit) + 0x210), x2, x3, x4, x5, x6, x7);
            local_e0 = f0;
            local_e8 = f1;
            local_e8 = f2;
            if (this.currentUnit == 0) {
                x0 = this.currentUnit;
                goto L_1FB39FC;
            }
            local_3c = f1;
            t5 = UnityEngine.Component.get_transform(this.currentUnit);
            if (t5 == 0) {
                x0 = t5;
                goto L_1FB39FC;
            }
            UnityEngine.Transform.get_position(t5);
            local_d0 = f0;
            local_d8 = f1;
            local_d8 = f2;
            if (this.targetNavpointType != 2) {
                f10 = f0;
                f11 = f0;
                f12 = f1;
                f13 = f2;
                f15 = f1;
                f8 = f0;
                f9 = f2;
                x21 = 0;
                x26 = &slot(typeof(UnityEngine.Object));
                goto L_1FB337C;
            }
            if (this.fleet == 0) {
                x0 = this.fleet;
                goto L_1FB39FC;
            }
            t6 = Pixelfactor.IP.Engine.Fleet.get_CurrentNavpointTargetUnit(this.fleet);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                f10 = f0;
                f11 = f0;
                f12 = f1;
                f13 = f2;
                f15 = f1;
                f8 = f0;
                f9 = f2;
                x21 = t6;
                x26 = &slot(typeof(UnityEngine.Object));
                goto L_1FB320C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            f10 = f0;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            f15 = f1;
            f8 = f0;
            f9 = f2;
            x21 = t6;
            x26 = &slot(typeof(UnityEngine.Object));
            L_1FB320C:
            t7 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t7 & 1) == 0) goto L_1FB337C;
            if (x21 == 0) {
                x0 = t7;
                goto L_1FB39FC;
            }
            t8 = Pixelfactor.IP.Engine.NpcPilot.get_Sector(this);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x22 = MEM64(x21 + 0x20);
                x23 = t8;
                goto L_1FB3248;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x22 = MEM64(x21 + 0x20);
            x23 = t8;
            L_1FB3248:
            t9 = UnityEngine.Object.op_Equality(x22, x23);
            if ((t9 & 1) == 0) goto L_1FB337C;
            if (this.fleet == 0) {
                x0 = t9;
                goto L_1FB39FC;
            }
            if (MEM64(this.fleet + 0x190) == 0) {
                x0 = t9;
                goto L_1FB39FC;
            }
            if (MEM64(MEM64(this.fleet + 0x190) + 0x70) == 0) {
                x0 = MEM64(MEM64(this.fleet + 0x190) + 0x70);
                goto L_1FB39FC;
            }
            System.Collections.Generic.List<WorldNavpoint>.get_Item(MEM64(MEM64(this.fleet + 0x190) + 0x70), 0);
            if (local_98 != 1) goto L_1FB337C;
            if (this.currentUnit == 0) {
                x0 = this.currentUnit;
                goto L_1FB39FC;
            }
            t10 = INDIRECT_CALL(MEM64(MEM64(this.currentUnit) + 0x1B8))(this.currentUnit, MEM64(MEM64(this.currentUnit) + 0x1C0), x2, x3, x4, x5, x6, x7);
            local_30 = f2;
            local_38 = f1;
            t11 = INDIRECT_CALL(MEM64(MEM64(x21) + 0x1B8))(x21, MEM64(MEM64(x21) + 0x1C0), x2, x3, x4, x5, x6, x7);
            local_28 = f1;
            local_30 = f0;
            local_24 = f2;
            if (*(0x3B06710) != 0) {
                f14 = f0;
                goto L_1FB32EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06710) = 1;
            f14 = f0;
            L_1FB32EC:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_1FB32FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_1FB32FC:
            if (this.currentUnit == 0) goto L_1FB39FC;
            if (MEM64(this.currentUnit + 0xE0) == 0) {
                x0 = MEM64(this.currentUnit + 0xE0);
                goto L_1FB39FC;
            }
            local_38 = f10;
            t12 = Pixelfactor.IP.Engine.UnitClass.get_ShieldRingRadius(MEM64(this.currentUnit + 0xE0));
            local_20 = t12;
            if (MEM64(x21 + 0xE0) == 0) {
                x0 = MEM64(x21 + 0xE0);
                goto L_1FB39FC;
            }
            t13 = Pixelfactor.IP.Engine.UnitClass.get_ShieldRingRadius(MEM64(x21 + 0xE0));
            if (sqrt((((f0 - f2) * (f0 - f2)) + (((f14 - local_2c) * (f14 - local_2c)) + ((local_34 - f1) * (local_34 - f1))))) < 0) goto L_1FB39E8;
            f10 = sqrt((((f0 - f2) * (f0 - f2)) + (((f14 - local_2c) * (f14 - local_2c)) + ((local_34 - f1) * (local_34 - f1)))));
            L_1FB337C:
            if (this.currentUnitComponents == 0) {
                x0 = this.currentUnitComponents;
                goto L_1FB39FC;
            }
            t14 = Pixelfactor.IP.Engine.UnitComponentHolder.get_Width(this.currentUnitComponents);
            local_80 = 0;
            local_88 = 0;
            local_78 = 0;
            UnityEngine.Ray.ctor((sp + 0x78), 0, x2);
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                f14 = t14;
                f8 = this.lastNavPointDistance;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1FB33DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            f14 = t14;
            f8 = this.lastNavPointDistance;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1FB33DC:
            if (*(0x3B07B16) != 0) {
                x23 = 0x3b07000;
                goto L_1FB33FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x23 = 0x3b07000;
            L_1FB33FC:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1FB3410;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1FB3410:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FB39FC;
            t15 = UnityEngine.LayerMask.op_Implicit(MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2C4));
            local_60 = 0;
            local_70 = 0;
            t16 = UnityEngine.Physics.SphereCast((sp + 0x60), (sp + 0xa0), t15, 1, 0, x5);
            if ((t16 & 1) == 0) goto L_1FB34FC;
            t17 = UnityEngine.RaycastHit.get_collider((sp + 0xa0));
            if (t17 == 0) {
                x0 = t17;
                goto L_1FB39FC;
            }
            t18 = UnityEngine.Component.GetComponent<object>(t17);
            if (t18 == 0) {
                x0 = t18;
                goto L_1FB39FC;
            }
            t19 = INDIRECT_CALL(MEM64(MEM64(t18) + 0x178))(t18, MEM64(MEM64(t18) + 0x180), x2, x3, x4, x5, x6, x7);
            if ((t19 & 1) == 0) goto L_1FB34FC;
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x22 = t18;
                x23 = this.currentUnit;
                goto L_1FB34B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x22 = t18;
            x23 = this.currentUnit;
            L_1FB34B8:
            t20 = UnityEngine.Object.op_Inequality(x22, x23);
            if ((t20 & 1) == 0) goto L_1FB34FC;
            if (MEM32(MEM64(x26) + 0xE0) != 0) goto L_1FB34DC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            L_1FB34DC:
            t21 = UnityEngine.Object.op_Inequality(x22, x21);
            x26 = (t21 & 1);
            goto L_1FB3500;
            L_1FB34F4:
            x22 = 0;
            goto L_1FB3884;
            L_1FB34FC:
            x26 = 0;
            L_1FB3500:
            t22 = Pixelfactor.IP.Engine.NpcPilot.RequiresNewPathfind(this);
            if ((t22 & 1) == 0) goto L_1FB3814;
            if (this.pathfindResult != 0) {
                x8 = this.pathfindResult;
                goto L_1FB355C;
            }
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<Vector3>));
            if (x0 == 0) goto L_1FB39FC;
            System.Collections.Generic.List<Vector3>.ctor(x0, 8);
            MEM64((this + 0x158)) = x0;
            IL2CPP_WRITE_BARRIER((this + 0x158), x0);
            if (MEM64((this + 0x158)) == 0) goto L_1FB39FC;
            x8 = MEM64((this + 0x158));
            L_1FB355C:
            MEM32(x8 + 0x18) = 0;
            MEM32(x8 + 0x1C) = (MEM32(x8 + 0x1C) + 1);
            local_16c = 0;
            if (x26 != 0) goto L_1FB3594;
            t23 = Pixelfactor.IP.Engine.NpcPilot.PathToNavpointIsBlocked(this, x21, (sp + 0xd0), (sp + 0xf0), (sp + 0xe0), (sp + 0x16c), x6);
            if ((t23 & 1) == 0) goto L_1FB36F8;
            L_1FB3594:
            if (this.currentUnit == 0) {
                x0 = this.currentUnit;
                goto L_1FB39FC;
            }
            t24 = INDIRECT_CALL(MEM64(MEM64(this.currentUnit) + 0x1B8))(this.currentUnit, MEM64(MEM64(this.currentUnit) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (this.currentUnit == 0) {
                x0 = t24;
                goto L_1FB39FC;
            }
            if (f9 <= 0) {
                f14 = (f2 + (f2 * MEM32(this.currentUnit + 0x60)));
                f15 = (f1 + (f15 * MEM32(this.currentUnit + 0x60)));
                f8 = (f0 + (f10 * MEM32(this.currentUnit + 0x60)));
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FB375C;
            }
            if (*(0x3B0666F) != 0) {
                f14 = (f2 + (f2 * MEM32(this.currentUnit + 0x60)));
                f15 = (f1 + (f15 * MEM32(this.currentUnit + 0x60)));
                f8 = (f0 + (f10 * MEM32(this.currentUnit + 0x60)));
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x22 = 0x3b06000;
                goto L_1FB3604;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            f14 = (f2 + (f2 * MEM32(this.currentUnit + 0x60)));
            f15 = (f1 + (f15 * MEM32(this.currentUnit + 0x60)));
            f8 = (f0 + (f10 * MEM32(this.currentUnit + 0x60)));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x22 = 0x3b06000;
            L_1FB3604:
            if ((((f13 - MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8)) * (f13 - MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8))) + (((f11 - MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8))) * (f11 - MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8)))) + ((f12 - MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x4)) * (f12 - MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x4))))) < 0) goto L_1FB375C;
            local_38 = f10;
            if (MEM8(x24 + 0x7B8) != 0) {
                x23 = &slot(typeof(UnityEngine.Vector3));
                goto L_1FB366C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            MEM8(x24 + 0x7B8) = 1;
            x23 = &slot(typeof(UnityEngine.Vector3));
            L_1FB366C:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                f10 = (f11 + f11);
                f11 = (f13 + f13);
                f12 = (f12 + f12);
                goto L_1FB3688;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            f10 = (f11 + f11);
            f11 = (f13 + f13);
            f12 = (f12 + f12);
            L_1FB3688:
            if (sqrt((((f10 * f10) + (f12 * f12)) + (f11 * f11))) <= f9) goto L_1FB374C;
            if (*(0x3B0670F) != 0) {
                f13 = sqrt((((f10 * f10) + (f12 * f12)) + (f11 * f11)));
                goto L_1FB36C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0670F) = 1;
            f13 = sqrt((((f10 * f10) + (f12 * f12)) + (f11 * f11)));
            L_1FB36C8:
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_1FB36D8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_1FB36D8:
            if (f13 <= *(0x2ADDC54)) goto L_1FB3704;
            f0 = (f10 / f13);
            f1 = (f12 / f13);
            f2 = (f11 / f13);
            goto L_1FB3730;
            L_1FB36F8:
            Pixelfactor.IP.Engine.NpcPilot.ClearPathfindingData(this);
            goto L_1FB3814;
            L_1FB3704:
            if (MEM8(x22 + 0x66F) != 0) goto L_1FB3720;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            MEM8(x22 + 0x66F) = 1;
            L_1FB3720:
            f0 = MEM32(MEM64(MEM64(x23) + 0xB8));
            f1 = MEM32(MEM64(MEM64(x23) + 0xB8) + 0x4);
            f2 = MEM32(MEM64(MEM64(x23) + 0xB8) + 0x8);
            L_1FB3730:
            f10 = ((f9 * f0) * ?);
            f11 = ((f9 * f2) * ?);
            f12 = ((f9 * f1) * ?);
            L_1FB374C:
            f14 = (f14 + f11);
            f15 = (f15 + f12);
            f8 = (f8 + f10);
            L_1FB375C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1FB376C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1FB376C:
            if (*(0x3B067FB) != 0) goto L_1FB378C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1FB378C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1FB37A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1FB37A0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FB39FC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108) == 0) goto L_1FB39FC;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108) + 0x30) == 0) {
                x0 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108) + 0x30);
                goto L_1FB39FC;
            }
            local_8 = f2;
            local_0 = f10;
            local_8 = f1;
            Pixelfactor.IP.Engine.NpcPathfinding.NpcPathfinder.GetPathSectorPositionsNonAlloc(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x108) + 0x30), this.currentUnit, this.fleet, this.pathfindResult, 0, x5, x6);
            t25 = UnityEngine.Time.get_time();
            this.lastPathfindTime = t25;
            if (this.pathfindResult == 0) goto L_1FB39FC;
            if (MEM32(this.pathfindResult + 0x18) == 0) goto L_1FB39E8;
            L_1FB3814:
            if (this.pathfindResult == 0) {
                x22 = (x26 != 0 ? 1 : 0);
                goto L_1FB3884;
            }
            if (MEM32(this.pathfindResult + 0x18) < 1) {
                x22 = (x26 != 0 ? 1 : 0);
                goto L_1FB3884;
            }
            Pixelfactor.IP.Engine.NpcPilot.ResetNavpointArrivalDefaults(this, (sp + 0x100));
            local_114 = (local_114 * *(0x2B42328));
            if (this.pathfindResult == 0) {
                x0 = this.pathfindResult;
                goto L_1FB39FC;
            }
            System.Collections.Generic.List<Vector3>.get_Item(this.pathfindResult, 0);
            local_100 = f0;
            local_108 = f2;
            local_104 = f1;
            local_10c = 1;
            x21 = 1;
            x22 = (x26 != 0 ? 1 : 0);
            goto L_1FB3888;
            L_1FB3884:
            x21 = 0;
            L_1FB3888:
            if (this.currentUnit == 0) {
                x0 = this.currentUnit;
                goto L_1FB39FC;
            }
            t26 = INDIRECT_CALL(MEM64(MEM64(this.currentUnit) + 0x1B8))(this.currentUnit, MEM64(MEM64(this.currentUnit) + 0x1C0), x2, x3, x4, x5, x6, x7);
            local_f0 = (f12 - f0);
            local_f8 = (f13 - f1);
            local_f8 = (f11 - f2);
            if (MEM8(x24 + 0x7B8) != 0) {
                f10 = (f11 - f2);
                f8 = (f12 - f0);
                f9 = (f13 - f1);
                goto L_1FB38D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            MEM8(x24 + 0x7B8) = 1;
            f10 = (f11 - f2);
            f8 = (f12 - f0);
            f9 = (f13 - f1);
            L_1FB38D8:
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_1FB38E8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_1FB38E8:
            this.lastNavPointDistance = sqrt(((f10 * f10) + ((f8 * f8) + (f9 * f9))));
            if (sqrt(((f10 * f10) + ((f8 * f8) + (f9 * f9)))) <= (local_114 * *(0x2B42328))) goto L_1FB3968;
            Pixelfactor.IP.Engine.NpcPilot.SetDesiredBearingFromTargetSectorPosition(this, x1);
            if ((x21 | (x22 ^ 1)) != 1) goto L_1FB39B4;
            local_40 = f0;
            local_50 = MEM64((this + 0x134) + 0x10);
            Pixelfactor.IP.Engine.NpcPilot.SetDesiredThrottle(this, (sp + 0x40), newDesiredThrottle, x3, x4);
            goto L_1FB39B4;
            L_1FB3968:
            if (x21 == 0) goto L_1FB39A4;
            if (this.pathfindResult == 0) {
                x0 = this.pathfindResult;
                goto L_1FB39FC;
            }
            if (MEM32(this.pathfindResult + 0x18) < 1) {
                x0 = this.pathfindResult;
                goto L_1FB399C;
            }
            System.Collections.Generic.List<Vector3>.RemoveAt(this.pathfindResult, 0);
            if (this.pathfindResult == 0) {
                x0 = this.pathfindResult;
                goto L_1FB39FC;
            }
            x0 = this.pathfindResult;
            L_1FB399C:
            if (MEM32(x0 + 0x18) != 0) goto L_1FB39B4;
            L_1FB39A4:
            MEM32(newDesiredThrottle) = 0;
            Pixelfactor.IP.Engine.NpcPilot.ArrivedAtNavpoint(this, this.targetNavpointType);
            L_1FB39B4:
            this.isNavpointFromPathfind = x21;
            L_1FB39B8:
            return;
            L_1FB39E8:
            MEM32(newDesiredThrottle) = 0;
            Pixelfactor.IP.Engine.NpcPilot.ArrivedAtNavpoint(this, this.targetNavpointType);
            goto L_1FB39B8;
            L_1FB39FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FB9288 Offset: 0x1FB9288
        private bool PathToNavpointIsBlocked(Unit fleetNavpointUnit, ref Vector3 startRayPosition, ref Vector3 navPointVector, ref Vector3 currentVelocity, float width, out float collisionDistance)
        {
            if ((*(0x3B0B1D8) & 1) != 0) {
                f8 = f0;
                x1 = fleetNavpointUnit;
                x19 = width;
                x2 = startRayPosition;
                x20 = this;
                x21 = fleetNavpointUnit;
                x22 = currentVelocity;
                x23 = navPointVector;
                x24 = startRayPosition;
                x3 = navPointVector;
                x4 = currentVelocity;
                x5 = width;
                x6 = collisionDistance;
                goto L_1FB9314;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0B1D8) = 1;
            f8 = f0;
            L_1FB9314:
            local_6c = f0;
            local_50 = f0;
            local_58 = f0;
            MEM32(width) = 0;
            if (*(0x3B0670F) != 0) {
                f10 = MEM32(navPointVector + 0x8);
                f11 = MEM32(navPointVector);
                f9 = MEM32(navPointVector + 0x4);
                x25 = 0x3b06000;
                goto L_1FB934C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0670F) = 1;
            f10 = MEM32(navPointVector + 0x8);
            f11 = MEM32(navPointVector);
            f9 = MEM32(navPointVector + 0x4);
            x25 = 0x3b06000;
            L_1FB934C:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                x28 = &slot(typeof(System.Math));
                goto L_1FB9364;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            x28 = &slot(typeof(System.Math));
            L_1FB9364:
            if (sqrt(((f10 * f10) + ((f11 * f11) + (f9 * f9)))) <= *(0x2ADDC54)) {
                f15 = *(0x2ADDC54);
                x26 = &slot(typeof(UnityEngine.Vector3));
                x27 = 0x3b06000;
                goto L_1FB93B0;
            }
            local_18 = (f11 / sqrt(((f10 * f10) + ((f11 * f11) + (f9 * f9)))));
            local_14 = (f9 / sqrt(((f10 * f10) + ((f11 * f11) + (f9 * f9)))));
            f0 = (f10 / sqrt(((f10 * f10) + ((f11 * f11) + (f9 * f9)))));
            f15 = *(0x2ADDC54);
            x26 = &slot(typeof(UnityEngine.Vector3));
            x27 = 0x3b06000;
            goto L_1FB93E8;
            L_1FB93B0:
            if (MEM8(x27 + 0x66F) != 0) goto L_1FB93CC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            MEM8(x27 + 0x66F) = 1;
            L_1FB93CC:
            local_18 = MEM32(MEM64(MEM64(x26) + 0xB8));
            local_14 = MEM32(MEM64(MEM64(x26) + 0xB8) + 0x4);
            f0 = MEM32(MEM64(MEM64(x26) + 0xB8) + 0x8);
            L_1FB93E8:
            local_1c = f0;
            if (MEM8(x25 + 0x70F) != 0) {
                f10 = MEM32(startRayPosition + 0x4);
                f11 = MEM32(startRayPosition + 0x8);
                f12 = MEM32(navPointVector);
                f13 = MEM32(navPointVector + 0x4);
                f14 = MEM32(navPointVector + 0x8);
                f9 = MEM32(startRayPosition);
                goto L_1FB9418;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            MEM8(x25 + 0x70F) = 1;
            f10 = MEM32(startRayPosition + 0x4);
            f11 = MEM32(startRayPosition + 0x8);
            f12 = MEM32(navPointVector);
            f13 = MEM32(navPointVector + 0x4);
            f14 = MEM32(navPointVector + 0x8);
            f9 = MEM32(startRayPosition);
            L_1FB9418:
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x0 = MEM64(x28);
                goto L_1FB9428;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            L_1FB9428:
            if (sqrt(((f14 * f14) + ((f12 * f12) + (f13 * f13)))) <= f15) {
                x23 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1FB9460;
            }
            x23 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            goto L_1FB948C;
            L_1FB9460:
            if (MEM8(x27 + 0x66F) != 0) goto L_1FB947C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            MEM8(x27 + 0x66F) = 1;
            L_1FB947C:
            L_1FB948C:
            local_40 = 0;
            local_48 = 0;
            local_38 = 0;
            UnityEngine.Ray.ctor((sp + 0x38), 0, x2);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                f9 = this.lastNavPointDistance;
                goto L_1FB94C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            f9 = this.lastNavPointDistance;
            L_1FB94C0:
            if (*(0x3B07B16) != 0) goto L_1FB94E0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1FB94E0:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1FB94F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1FB94F4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FB9884;
            t1 = UnityEngine.LayerMask.op_Implicit(MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2D4));
            local_20 = 0;
            local_30 = 0;
            t2 = UnityEngine.Physics.SphereCast((sp + 0x20), (sp + 0x50), t1, 1, 0, x5);
            if ((t2 & 1) == 0) goto L_1FB95E0;
            t3 = UnityEngine.RaycastHit.get_distance((sp + 0x50));
            MEM32(width) = t3;
            if (*(0x3B067B8) != 0) goto L_1FB9574;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B067B8) = 1;
            L_1FB9574:
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                f11 = MEM32(currentVelocity);
                f12 = MEM32(currentVelocity + 0x8);
                f13 = MEM32(currentVelocity + 0x4);
                x0 = MEM64(x28);
                goto L_1FB958C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            f11 = MEM32(currentVelocity);
            f12 = MEM32(currentVelocity + 0x8);
            f13 = MEM32(currentVelocity + 0x4);
            L_1FB958C:
            t4 = UnityEngine.RaycastHit.get_collider((sp + 0x50));
            if (t4 == 0) {
                x0 = t4;
                goto L_1FB9884;
            }
            t5 = UnityEngine.Component.GetComponent<object>(t4);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = t5;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1FB95CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = t5;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1FB95CC:
            t6 = UnityEngine.Object.op_Equality(x22, fleetNavpointUnit);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_1FB9614;
            }
            L_1FB95E0:
            x0 = 0;
            L_1FB95E4:
            return x0;
            L_1FB9614:
            if (this.combatMode != 1) goto L_1FB9648;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = this.combatTarget;
                goto L_1FB9634;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = this.combatTarget;
            L_1FB9634:
            t7 = UnityEngine.Object.op_Equality(x22, x21);
            if ((t7 & 1) != 0) goto L_1FB95E0;
            x0 = t7;
            L_1FB9648:
            if (x22 == 0) goto L_1FB9884;
            t8 = INDIRECT_CALL(MEM64(MEM64(x22) + 0x178))(x22, MEM64(MEM64(x22) + 0x180), x2, x3, x4, x5, x6, x7);
            if ((t8 & 1) != 0) goto L_1FB987C;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = this.fleet;
                goto L_1FB9674;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = this.fleet;
            L_1FB9674:
            t9 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t9 & 1) != 0) goto L_1FB96F4;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) goto L_1FB96A0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_1FB96A0:
            t10 = Pixelfactor.IP.Engine.UnitExtensions.GetFleet(x22);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = this.fleet;
                x23 = t10;
                goto L_1FB96C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = this.fleet;
            x23 = t10;
            L_1FB96C8:
            t11 = UnityEngine.Object.op_Inequality(x23, x21);
            if ((t11 & 1) != 0) goto L_1FB96F4;
            if (this.fleet == 0) {
                x0 = t11;
                goto L_1FB9884;
            }
            if (MEM32(this.fleet + 0x150) >= 0) goto L_1FB95E0;
            L_1FB96F4:
            t12 = INDIRECT_CALL(MEM64(MEM64(x22) + 0x208))(x22, MEM64(MEM64(x22) + 0x210), x2, x3, x4, x5, x6, x7);
            if (MEM8(x27 + 0x66F) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                goto L_1FB9730;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            MEM8(x27 + 0x66F) = 1;
            f10 = f2;
            f8 = f0;
            f9 = f1;
            L_1FB9730:
            if ((((f10 - MEM32(MEM64(MEM64(x26) + 0xB8) + 0x8)) * (f10 - MEM32(MEM64(MEM64(x26) + 0xB8) + 0x8))) + (((f8 - MEM32(MEM64(MEM64(x26) + 0xB8))) * (f8 - MEM32(MEM64(MEM64(x26) + 0xB8)))) + ((f9 - MEM32(MEM64(MEM64(x26) + 0xB8) + 0x4)) * (f9 - MEM32(MEM64(MEM64(x26) + 0xB8) + 0x4))))) < 0) goto L_1FB987C;
            t13 = INDIRECT_CALL(MEM64(MEM64(x22) + 0x208))(x22, MEM64(MEM64(x22) + 0x210), x2, x3, x4, x5, x6, x7);
            if (MEM8(x25 + 0x70F) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                goto L_1FB97AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            MEM8(x25 + 0x70F) = 1;
            f10 = f2;
            f8 = f0;
            f9 = f1;
            L_1FB97AC:
            if (MEM32(MEM64(x28) + 0xE0) != 0) goto L_1FB97BC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            L_1FB97BC:
            if (sqrt(((f10 * f10) + ((f8 * f8) + (f9 * f9)))) <= f15) goto L_1FB97EC;
            f0 = (f10 / sqrt(((f10 * f10) + ((f8 * f8) + (f9 * f9)))));
            f1 = (f8 / sqrt(((f10 * f10) + ((f8 * f8) + (f9 * f9)))));
            f2 = (f9 / sqrt(((f10 * f10) + ((f8 * f8) + (f9 * f9)))));
            goto L_1FB9818;
            L_1FB97EC:
            if (MEM8(x27 + 0x66F) != 0) goto L_1FB9808;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            MEM8(x27 + 0x66F) = 1;
            L_1FB9808:
            f0 = MEM32(MEM64(MEM64(x26) + 0xB8) + 0x8);
            f1 = MEM32(MEM64(MEM64(x26) + 0xB8));
            f2 = MEM32(MEM64(MEM64(x26) + 0xB8) + 0x4);
            L_1FB9818:
            if (abs(((f0 * f0) + ((MEM32(MEM64(MEM64(x26) + 0xB8)) * f1) + (MEM32(MEM64(MEM64(x26) + 0xB8) + 0x4) * f2)))) < 0) goto L_1FB95E0;
            if (((f0 * f0) + ((MEM32(MEM64(MEM64(x26) + 0xB8)) * f1) + (MEM32(MEM64(MEM64(x26) + 0xB8) + 0x4) * f2))) <= *(0x2B42320)) goto L_1FB987C;
            if (MEM32(width) > (sqrt((((f11 * f11) + (f13 * f13)) + (f12 * f12))) + sqrt((((f11 * f11) + (f13 * f13)) + (f12 * f12))))) goto L_1FB95E0;
            L_1FB987C:
            x0 = 1;
            goto L_1FB95E4;
            L_1FB9884:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FB8FD8 Offset: 0x1FB8FD8
        private bool CanPathfind(float targetDistance)
        {
            if ((*(0x3B0B1D9) & 1) != 0) {
                f8 = f0;
                x1 = targetDistance;
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1FB9024;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B1D9) = 1;
            f8 = f0;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1FB9024:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1FB9034;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1FB9034:
            if (*(0x3B07B16) != 0) {
                x22 = 0x3b07000;
                goto L_1FB9054;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x22 = 0x3b07000;
            L_1FB9054:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1FB9068;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1FB9068:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FB9174;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1FB9174;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) == 0) goto L_1FB9174;
            if (MEM8(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) + 0x2F) == 0) goto L_1FB90F0;
            if (this.currentUnitComponents == 0) goto L_1FB9174;
            if (MEM64(this.currentUnitComponents + 0x188) == 0) goto L_1FB9174;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this.currentUnitComponents + 0x188) + 0x50);
                goto L_1FB90B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(this.currentUnitComponents + 0x188) + 0x50);
            L_1FB90B8:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) != 0) goto L_1FB90F0;
            if (this.currentUnitComponents == 0) {
                x0 = t1;
                goto L_1FB9174;
            }
            if (MEM64(this.currentUnitComponents + 0x188) == 0) {
                x0 = t1;
                goto L_1FB9174;
            }
            if (MEM64(MEM64(this.currentUnitComponents + 0x188) + 0x50) == 0) {
                x0 = MEM64(MEM64(this.currentUnitComponents + 0x188) + 0x50);
                goto L_1FB9174;
            }
            t2 = UnityEngine.Collider.get_isTrigger(MEM64(MEM64(this.currentUnitComponents + 0x188) + 0x50));
            if ((t2 & 1) == 0) goto L_1FB9108;
            L_1FB90F0:
            x0 = 0;
            L_1FB90F4:
            return x0;
            L_1FB9108:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1FB9118;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1FB9118:
            if (MEM8(x22 + 0xB16) != 0) goto L_1FB9134;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            L_1FB9134:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1FB9148;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1FB9148:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FB9174;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1FB9174;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x2B8) == 0) goto L_1FB9174;
            x0 = (MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x2B8) + 0x38) <= f8 ? 1 : 0);
            goto L_1FB90F4;
            L_1FB9174:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FB9178 Offset: 0x1FB9178
        private bool RequiresNewPathfind()
        {
            if ((*(0x3B0B1DA) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1FB91BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Vector3>.get_Count()));
            *(0x3B0B1DA) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1FB91BC:
            t1 = UnityEngine.Time.get_time();
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                f8 = t1;
                f9 = this.lastPathfindTime;
                goto L_1FB91DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            f8 = t1;
            f9 = this.lastPathfindTime;
            L_1FB91DC:
            if (*(0x3B07B16) != 0) goto L_1FB91FC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1FB91FC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FB9210;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FB9210:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FB9284;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1FB9284;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x2B8) == 0) goto L_1FB9284;
            if ((f8 - f9) < 0) goto L_1FB9268;
            if ((f8 - f9) > ?) goto L_1FB9270;
            if (this.isNavpointFromPathfind == 0) goto L_1FB9270;
            if (this.pathfindResult == 0) goto L_1FB9270;
            x0 = (MEM32(this.pathfindResult + 0x18) == 0 ? 1 : 0);
            goto L_1FB9274;
            L_1FB9268:
            x0 = 0;
            goto L_1FB9274;
            L_1FB9270:
            x0 = 1;
            L_1FB9274:
            return x0;
            L_1FB9284:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FB8F7C Offset: 0x1FB8F7C
        private void ArrivedAtNavpoint(NpcPilotNavpointType navpointType)
        {
            Pixelfactor.IP.Engine.NpcPilot.ClearThrottle(this);
            if (navpointType == 1) {
                x19 = this;
                goto L_1FB8FAC;
            }
            if (navpointType != 2) goto L_1FB8FC4;
            Pixelfactor.IP.Engine.NpcPilot.OnArrivedAtGroupNavpoint(this);
            goto L_1FB8FC4;
            L_1FB8FAC:
            if (this.combatNavigator == 0) {
                x0 = this.combatNavigator;
                goto L_1FB8FD4;
            }
            if (MEM32(this.combatNavigator + 0x18) != 1) goto L_1FB8FC4;
            Pixelfactor.IP.Engine.AICombatNavigator.AssignNewMaintainDistanceVector(this.combatNavigator);
            L_1FB8FC4:
            Pixelfactor.IP.Engine.NpcPilot.ClearPathfindingData(this); // tail call
            return;
            L_1FB8FD4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FB1A9C Offset: 0x1FB1A9C
        private void ClearPathfindingData()
        {
            if ((*(0x3B0B1DB) & 1) != 0) {
                x19 = this;
                goto L_1FB1AC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Vector3>.Clear()));
            *(0x3B0B1DB) = 1;
            L_1FB1AC8:
            if (this.pathfindResult == 0) goto L_1FB1ADC;
            MEM32(this.pathfindResult + 0x18) = 0;
            MEM32(this.pathfindResult + 0x1C) = (MEM32(this.pathfindResult + 0x1C) + 1);
            L_1FB1ADC:
            this.isNavpointFromPathfind = 0;
            this.lastPathfindTime = -0x800001;
            return;
        }

        // RVA: 0x1FB9888 Offset: 0x1FB9888
        private void SetDesiredThrottle(NpcPilotNavpoint navpoint, Vector3 navPointVector, float navPointDistance, ref float newDesiredThrottle)
        {
            if (this.currentUnit == 0) {
                x0 = this.currentUnit;
                x1 = navpoint;
                x2 = navPointVector;
                x3 = navPointDistance;
                x4 = newDesiredThrottle;
                goto L_1FB9A0C;
            }
            t1 = UnityEngine.Component.get_transform(this.currentUnit);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FB9A0C;
            }
            UnityEngine.Transform.get_forward(t1);
            if (*(0x3B0670F) != 0) {
                f10 = f1;
                f11 = f2;
                f12 = f2;
                f13 = f1;
                f14 = f0;
                f8 = f3;
                f9 = f0;
                x19 = navPointVector;
                x20 = this;
                x21 = navpoint;
                goto L_1FB9908;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0670F) = 1;
            f10 = f1;
            f11 = f2;
            f12 = f2;
            f13 = f1;
            f14 = f0;
            f8 = f3;
            f9 = f0;
            L_1FB9908:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) goto L_1FB9920;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            L_1FB9920:
            if (sqrt(((f12 * f12) + ((f14 * f14) + (f13 * f13)))) <= *(0x2ADDC54)) goto L_1FB9958;
            f13 = (f13 / sqrt(((f12 * f12) + ((f14 * f14) + (f13 * f13)))));
            f14 = (f14 / sqrt(((f12 * f12) + ((f14 * f14) + (f13 * f13)))));
            f15 = (f12 / sqrt(((f12 * f12) + ((f14 * f14) + (f13 * f13)))));
            goto L_1FB9990;
            L_1FB9958:
            if (*(0x3B0666F) != 0) goto L_1FB9978;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            L_1FB9978:
            f13 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x4);
            f14 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            f15 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            L_1FB9990:
            t2 = Pixelfactor.IP.Engine.NpcPilot.getPreferredThrottle(this);
            MEM32(navPointVector) = 0;
            if ((MEM8(navpoint + 0xC) & 1) == 0) {
                f12 = t2;
                goto L_1FB99E8;
            }
            if (this.currentUnitComponents == 0) {
                x0 = this.currentUnitComponents;
                goto L_1FB9A0C;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.get_CurrentMaxSpeed(this.currentUnitComponents);
            t3 = Pixelfactor.IP.Engine.NpcPilot.Arrive(this, x1, x2, x3, x4, x5);
            f12 = t3;
            L_1FB99E8:
            MEM32(navPointVector) = f12;
            return;
            L_1FB9A0C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FB9A10 Offset: 0x1FB9A10
        private void OnArrivedAtGroupNavpoint()
        {
            if ((*(0x3B0B1DC) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1FB9A4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B1DC) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1FB9A4C:
            Pixelfactor.IP.Engine.NpcPilot.HandleGroupPilotNavigated(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.fleet;
                goto L_1FB9A68;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.fleet;
            L_1FB9A68:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1FB9B10;
            if (this.currentUnit == 0) {
                x0 = this.currentUnit;
                goto L_1FB9B24;
            }
            if (MEM8(this.currentUnit + 0xB1) == 0) goto L_1FB9AF8;
            t2 = UnityEngine.Component.get_transform(this.currentUnit);
            if (t2 == 0) {
                x0 = t2;
                goto L_1FB9B24;
            }
            UnityEngine.Transform.get_rotation(t2);
            if (this.fleet == 0) {
                x0 = this.fleet;
                goto L_1FB9B24;
            }
            t3 = UnityEngine.Component.get_transform(this.fleet);
            if (t3 == 0) {
                x0 = t3;
                goto L_1FB9B24;
            }
            UnityEngine.Transform.get_rotation(t3);
            if (((f3 * f3) + ((f2 * f2) + ((f0 * f0) + (f1 * f1)))) >= 0) goto L_1FB9B10;
            L_1FB9AF8:
            Pixelfactor.IP.Engine.NpcPilot.SetDesiredBearingToMatchFleet(this); // tail call
            return;
            L_1FB9B10:
            return;
            L_1FB9B24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FB9D10 Offset: 0x1FB9D10
        private void SetDesiredBearingToMatchFleet()
        {
            if ((*(0x3B0B1DD) & 1) != 0) {
                x19 = this;
                goto L_1FB9D4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B1DD) = 1;
            L_1FB9D4C:
            if (this.fleet == 0) {
                x0 = this.fleet;
                goto L_1FB9E80;
            }
            t1 = Pixelfactor.IP.Engine.Fleet.get_PilotCount(this.fleet);
            if (t1 > 1) goto L_1FB9D9C;
            if (this.fleet == 0) {
                x0 = t1;
                goto L_1FB9E80;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.fleet + 0x110);
                goto L_1FB9D88;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.fleet + 0x110);
            L_1FB9D88:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1FB9E64;
            L_1FB9D9C:
            if (this.currentUnit == 0) {
                x0 = this.currentUnit;
                goto L_1FB9E80;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(this.currentUnit) + 0x1B8))(this.currentUnit, MEM64(MEM64(this.currentUnit) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (this.fleet == 0) {
                x0 = this.fleet;
                goto L_1FB9E80;
            }
            t4 = UnityEngine.Component.get_transform(this.fleet);
            if (t4 == 0) {
                x0 = t4;
                goto L_1FB9E80;
            }
            UnityEngine.Transform.get_localRotation(t4);
            if (*(0x3B0666E) != 0) {
                f10 = f2;
                f11 = f0;
                f12 = f1;
                f13 = f2;
                f14 = f3;
                f8 = f0;
                f9 = f1;
                goto L_1FB9E08;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666E) = 1;
            f10 = f2;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            f14 = f3;
            f8 = f0;
            f9 = f1;
            L_1FB9E08:
            UnityEngine.Quaternion.op_Multiply(0, x1);
            Pixelfactor.IP.Engine.NpcPilot.SetDesiredBearingFromTargetSectorPosition(this, x1); // tail call
            return;
            L_1FB9E64:
            return;
            L_1FB9E80:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FB2228 Offset: 0x1FB2228
        private void UpdateMissileAvoidance()
        {
            if ((*(0x3B0B1DE) & 1) != 0) {
                x19 = this;
                goto L_1FB2264;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B1DE) = 1;
            L_1FB2264:
            local_c = 0;
            t1 = UnityEngine.Time.get_time();
            if (t1 <= this.nextMissileAvoidUpdate) goto L_1FB23F0;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.avoidingMissile;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1FB2298;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.avoidingMissile;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1FB2298:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1FB2364;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FB22C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FB22C4:
            if (*(0x3B067FB) != 0) goto L_1FB22E4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1FB22E4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FB22F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FB22F8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FB2400;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x6F8) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x6F8);
                goto L_1FB2400;
            }
            t3 = Pixelfactor.IP.Engine.MissileLockController.HasMissileLock(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x6F8), this.currentUnit);
            if ((t3 & 1) != 0) goto L_1FB2364;
            this.avoidingMissile = 0;
            IL2CPP_WRITE_BARRIER((this + 0x180), 0);
            if (this.avoidType != 3) goto L_1FB2364;
            this.avoidTarget = 0;
            IL2CPP_WRITE_BARRIER((this + 0xA8), 0);
            MEM64((this + 0xA8) + 0xD8) = 0;
            IL2CPP_WRITE_BARRIER((this + 0x180), 0);
            MEM32((this + 0xA8) + 0xC) = 0;
            L_1FB2364:
            t4 = UnityEngine.Time.get_time();
            if (this.pilotSettings == 0) goto L_1FB2400;
            this.nextMissileAvoidUpdate = (t4 + (MEM32(this.pilotSettings + 0x18) >= 0 ? ((min(MEM32(this.pilotSettings + 0x18), ?) * ?) + ?) : ?));
            local_c = 0;
            if (this.currentUnit == 0) {
                x0 = this.currentUnit;
                goto L_1FB2400;
            }
            t5 = Pixelfactor.IP.Engine.Unit.GetNearestMissileLock(this.currentUnit, (sp + 12));
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t5;
                goto L_1FB23D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t5;
            L_1FB23D0:
            t6 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t6 & 1) == 0) goto L_1FB23F0;
            Pixelfactor.IP.Engine.NpcPilot.StartAvoidMissile(this, x20);
            L_1FB23F0:
            return;
            L_1FB2400:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FB1A68 Offset: 0x1FB1A68
        private void ClearAvoidTarget()
        {
            this.avoidTarget = 0;
            IL2CPP_WRITE_BARRIER((this + 0xA8), 0);
            MEM64((this + 0xA8) + 0xD8) = 0;
            IL2CPP_WRITE_BARRIER(((this + 0xA8) + 0xd8), 0);
            MEM32((this + 0xA8) + 0xC) = 0;
            return;
        }

        // RVA: 0x1FB9E84 Offset: 0x1FB9E84
        private Missile GetAvoidMissile(out float nearestDist)
        {
            if (this.currentUnit == 0) {
                x0 = this.currentUnit;
                x1 = nearestDist;
                goto L_1FB9E9C;
            }
            return Pixelfactor.IP.Engine.Unit.GetNearestMissileLock(this.currentUnit, nearestDist); // tail call
            L_1FB9E9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FB2404 Offset: 0x1FB2404
        private Projectile GetAvoidMine(out float nearestDist)
        {
            if ((*(0x3B0B1DF) & 1) != 0) {
                x1 = nearestDist;
                x19 = nearestDist;
                x20 = this;
                goto L_1FB2478;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Projectile>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B1DF) = 1;
            L_1FB2478:
            MEM32(nearestDist) = 0x7f7fffff;
            if (this.person == 0) {
                x0 = this.person;
                goto L_1FB2834;
            }
            Pixelfactor.IP.Engine.Person.get_Sector(this.person);
            t1 = UnityEngine.Component.get_transform(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FB2834;
            }
            UnityEngine.Transform.get_position(t1);
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1FB24CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            f10 = f2;
            f8 = f0;
            f9 = f1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1FB24CC:
            if (*(0x3B07B16) != 0) {
                x23 = 0x3b07000;
                goto L_1FB24EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x23 = 0x3b07000;
            L_1FB24EC:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1FB2500;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1FB2500:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FB2834;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1FB2834;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                f11 = MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1C0);
                x0 = typeof(Pixelfactor.IP.Engine.EngineASX);
                x25 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FB2534;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            f11 = MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1C0);
            x0 = typeof(Pixelfactor.IP.Engine.EngineASX);
            x25 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FB2534:
            if (MEM8(x23 + 0xB16) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8));
                goto L_1FB2558;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x23 + 0xB16) = 1;
            x21 = MEM64(MEM64(x0 + 0xB8));
            L_1FB2558:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1FB256C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1FB256C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FB2834;
            t2 = UnityEngine.LayerMask.op_Implicit(MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2E0));
            t3 = UnityEngine.Physics.OverlapSphereNonAlloc(x21, t2, 0, x3);
            if (this.currentUnitComponents == 0) {
                x0 = t3;
                goto L_1FB2834;
            }
            if (MEM64(this.currentUnitComponents + 0x188) == 0) {
                x0 = t3;
                goto L_1FB2834;
            }
            if (*(0x3B0666F) != 0) {
                x21 = t3;
                x22 = MEM64(MEM64(this.currentUnitComponents + 0x188) + 0xC0);
                x26 = &slot(typeof(UnityEngine.Object));
                goto L_1FB25E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            x21 = t3;
            x22 = MEM64(MEM64(this.currentUnitComponents + 0x188) + 0xC0);
            x26 = &slot(typeof(UnityEngine.Object));
            L_1FB25E4:
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                f10 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
                f8 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
                f9 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x4);
                goto L_1FB260C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            f10 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            f8 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            f9 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x4);
            L_1FB260C:
            t4 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t4 & 1) == 0) goto L_1FB263C;
            if (x22 == 0) {
                x0 = t4;
                goto L_1FB2834;
            }
            UnityEngine.Rigidbody.get_velocity(x22);
            f10 = f2;
            f8 = f0;
            f9 = f1;
            L_1FB263C:
            if (x21 < 1) goto L_1FB2800;
            x22 = 0;
            x27 = 0;
            x28 = &slot(methodof(UnityEngine.Component.GetComponent<Projectile>()));
            L_1FB2654:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_1FB2668;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_1FB2668:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_1FB2834;
            if (x27 >= MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18)) goto L_1FB2838;
            if (MEM64((MEM64(MEM64(x0 + 0xB8)) + x27) + 0x20) == 0) {
                x0 = MEM64((MEM64(MEM64(x0 + 0xB8)) + x27) + 0x20);
                goto L_1FB2834;
            }
            t5 = UnityEngine.Component.GetComponent<object>(MEM64((MEM64(MEM64(x0 + 0xB8)) + x27) + 0x20));
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x23 = t5;
                goto L_1FB26AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x23 = t5;
            L_1FB26AC:
            t6 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t6 & 1) == 0) goto L_1FB27F0;
            if (x23 == 0) {
                x0 = t6;
                goto L_1FB2834;
            }
            if (MEM64(x23 + 0x40) == 0) {
                x0 = t6;
                goto L_1FB2834;
            }
            if (MEM8(MEM64(x23 + 0x40) + 0x20) == 0) goto L_1FB27F0;
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x24 = MEM64(MEM64(x23 + 0x40) + 0x68);
                goto L_1FB26E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x24 = MEM64(MEM64(x23 + 0x40) + 0x68);
            L_1FB26E8:
            t7 = UnityEngine.Object.op_Inequality(x24, 0);
            if ((t7 & 1) == 0) goto L_1FB27F0;
            t8 = Pixelfactor.IP.Engine.Projectile.get_RemainingTimeBeforeFuelDepletionAtMaxMoveSpeed(x23);
            t9 = UnityEngine.Component.get_transform(this);
            if (t9 == 0) {
                x0 = t9;
                goto L_1FB2834;
            }
            UnityEngine.Transform.get_position(t9);
            t10 = UnityEngine.Component.get_transform(x23);
            if (t10 == 0) {
                x0 = t10;
                goto L_1FB2834;
            }
            t11 = UnityEngine.Transform.get_position(t10);
            t12 = Pixelfactor.IP.Engine.NpcPilot.GetDistance2D(t11, x1);
            if (MEM64(x23 + 0x40) == 0) goto L_1FB2834;
            if (MEM64(MEM64(x23 + 0x40) + 0x68) == 0) goto L_1FB2834;
            if (this.Engine == 0) {
                x0 = this.Engine;
                goto L_1FB2834;
            }
            t13 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(this.Engine);
            if (t13 == 0) {
                x0 = t13;
                goto L_1FB2834;
            }
            if (t12 >= 0) goto L_1FB27F0;
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                f11 = t12;
                goto L_1FB27C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            f11 = t12;
            L_1FB27C8:
            t14 = UnityEngine.Object.op_Equality(x22, 0);
            if ((t14 & 1) != 0) goto L_1FB27E8;
            if (f11 >= 0) goto L_1FB27F0;
            L_1FB27E8:
            MEM32(nearestDist) = f11;
            x22 = x23;
            L_1FB27F0:
            if (x21 != (x27 + 1)) {
                x27 = (x27 + 1);
                goto L_1FB2654;
            }
            goto L_1FB2804;
            L_1FB2800:
            x22 = 0;
            L_1FB2804:
            return x22;
            L_1FB2834:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FB2838:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x1FB283C Offset: 0x1FB283C
        private float GetMineAvoidDist(float explosionRange)
        {
            if (this.Engine == 0) {
                x0 = this.Engine;
                x1 = explosionRange;
                goto L_1FB289C;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(this.Engine);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FB289C;
            }
            if (this.Engine == 0) {
                x0 = t1;
                goto L_1FB289C;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(this.Engine);
            if (t2 == 0) {
                x0 = t2;
                goto L_1FB289C;
            }
            return t2;
            L_1FB289C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FB9B28 Offset: 0x1FB9B28
        private float Arrive(float maxThrottle, float estimatedMaxSpd, float npThrottleDotThreshold, float navPointDistance, float dotToNp)
        {
            if ((*(0x3B0B1E0) & 1) != 0) {
                f10 = f3;
                f11 = f2;
                f8 = f0;
                f9 = f4;
                x0 = this;
                x1 = maxThrottle;
                x19 = this;
                x2 = estimatedMaxSpd;
                x3 = npThrottleDotThreshold;
                x4 = navPointDistance;
                x5 = dotToNp;
                goto L_1FB9B70;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B1E0) = 1;
            f10 = f3;
            f11 = f2;
            f8 = f0;
            f9 = f4;
            L_1FB9B70:
            if (f9 <= f11) goto L_1FB9CE0;
            if (this.currentUnit == 0) goto L_1FB9D0C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.currentUnit + 0xC0);
                goto L_1FB9BA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.currentUnit + 0xC0);
            L_1FB9BA0:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1FB9CDC;
            }
            if (this.currentUnit == 0) {
                x0 = t1;
                goto L_1FB9D0C;
            }
            if (MEM64(this.currentUnit + 0xC0) == 0) {
                x0 = MEM64(this.currentUnit + 0xC0);
                goto L_1FB9D0C;
            }
            UnityEngine.Rigidbody.get_velocity(MEM64(this.currentUnit + 0xC0));
            if (*(0x3B067B8) != 0) {
                f11 = f0;
                f12 = f1;
                f13 = f2;
                goto L_1FB9BF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B067B8) = 1;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            L_1FB9BF8:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                x0 = typeof(System.Math);
                goto L_1FB9C10;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            L_1FB9C10:
            if (sqrt(((f13 * f13) + ((f11 * f11) + (f12 * f12)))) == 0) goto L_1FB9CDC;
            if (this.currentUnit == 0) goto L_1FB9D0C;
            if (MEM64(this.currentUnit + 0xC0) == 0) {
                x0 = MEM64(this.currentUnit + 0xC0);
                goto L_1FB9D0C;
            }
            t2 = UnityEngine.Rigidbody.get_drag(MEM64(this.currentUnit + 0xC0));
            if (this.Engine == 0) {
                x0 = this.Engine;
                goto L_1FB9D0C;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(this.Engine);
            if (t3 == 0) {
                x0 = t3;
                goto L_1FB9D0C;
            }
            if (MEM64(t3 + 0x78) == 0) {
                x0 = t3;
                goto L_1FB9D0C;
            }
            if (this.Engine == 0) {
                x0 = this.Engine;
                goto L_1FB9D0C;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(this.Engine);
            if (t4 == 0) {
                x0 = t4;
                goto L_1FB9D0C;
            }
            if (MEM64(t4 + 0x78) == 0) {
                x0 = t4;
                goto L_1FB9D0C;
            }
            if (((sqrt(((f13 * f13) + ((f11 * f11) + (f12 * f12)))) / t2) * MEM32(MEM64(t3 + 0x78) + 0x18)) <= f10) {
                x0 = t4;
                x8 = MEM64(t4 + 0x78);
                goto L_1FB9CF8;
            }
            t5 = powf((f10 / ((sqrt(((f13 * f13) + ((f11 * f11) + (f12 * f12)))) / t2) * MEM32(MEM64(t3 + 0x78) + 0x18))), MEM32(MEM64(t4 + 0x78) + 0x20));
            if (this.Engine == 0) {
                x0 = this.Engine;
                goto L_1FB9D0C;
            }
            t6 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(this.Engine);
            if (t6 == 0) {
                x0 = t6;
                goto L_1FB9D0C;
            }
            if (MEM64(t6 + 0x78) == 0) {
                x0 = t6;
                goto L_1FB9D0C;
            }
            t7 = powf(f9, MEM32(MEM64(t6 + 0x78) + 0x24));
            goto L_1FB9CE0;
            L_1FB9CDC:
            L_1FB9CE0:
            return x0;
            L_1FB9CF8:
            t8 = powf(f9, MEM32(x8 + 0x24));
            goto L_1FB9CE0;
            L_1FB9D0C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FB8E74 Offset: 0x1FB8E74
        private float getPreferredThrottle()
        {
            if ((*(0x3B0B1E1) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1FB8EA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B1E1) = 1;
            L_1FB8EA4:
            if (this.targetNavpointType == 1) {
                f8 = ?;
                goto L_1FB8F1C;
            }
            if (this.targetNavpointType == 2) goto L_1FB8EF0;
            if (this.targetNavpointType != 3) {
                f8 = ?;
                goto L_1FB8F64;
            }
            if ((this.avoidType - 2) < 3) {
                f8 = ?;
                goto L_1FB8F64;
            }
            if (this.Engine == 0) {
                x0 = this.Engine;
                goto L_1FB8F78;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(this.Engine);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FB8F78;
            }
            f8 = MEM32(t1 + 0x2C8);
            x0 = t1;
            goto L_1FB8F64;
            L_1FB8EF0:
            if (this.fleet == 0) goto L_1FB8F78;
            if (this.currentUnit == 0) goto L_1FB8F78;
            if (MEM64(this.currentUnit + 0x88) == 0) {
                x0 = MEM64(this.currentUnit + 0x88);
                goto L_1FB8F78;
            }
            t2 = Pixelfactor.IP.Engine.UnitComponentHolder.get_CurrentMaxSpeed(MEM64(this.currentUnit + 0x88));
            f8 = (MEM32(this.fleet + 0x188) / t2);
            goto L_1FB8F64;
            L_1FB8F1C:
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.combatNavigator;
                goto L_1FB8F38;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.combatNavigator;
            L_1FB8F38:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1FB8F64;
            }
            if (this.combatNavigator == 0) {
                x0 = this.combatNavigator;
                goto L_1FB8F78;
            }
            return Pixelfactor.IP.Engine.AICombatNavigator.GetPreferredThrottle(this.combatNavigator); // tail call
            L_1FB8F64:
            return x0;
            L_1FB8F78:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FB9EA0 Offset: 0x1FB9EA0
        public bool IsUnitInTargettingRange(Unit unit, float dist)
        {
            if (this.currentUnit == 0) {
                x0 = this.currentUnit;
                x1 = unit;
                x2 = dist;
                goto L_1FB9F3C;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this.currentUnit) + 0x178))(this.currentUnit, MEM64(MEM64(this.currentUnit) + 0x180), dist, x3, x4, x5, x6, x7);
            if ((t1 & 1) == 0) goto L_1FB9F24;
            if (this.currentUnitComponents == 0) {
                x0 = t1;
                goto L_1FB9F3C;
            }
            if (this.currentUnit == 0) {
                x0 = t1;
                goto L_1FB9F3C;
            }
            if (MEM64(this.currentUnit + 0xE0) == 0) {
                x0 = MEM64(this.currentUnit + 0xE0);
                goto L_1FB9F3C;
            }
            t2 = Pixelfactor.IP.Engine.UnitClass.get_ShieldRingRadius(MEM64(this.currentUnit + 0xE0));
            if (unit == 0) goto L_1FB9F3C;
            if (MEM64(unit + 0xE0) == 0) {
                x0 = MEM64(unit + 0xE0);
                goto L_1FB9F3C;
            }
            t3 = Pixelfactor.IP.Engine.UnitClass.get_ShieldRingRadius(MEM64(unit + 0xE0));
            x0 = (((MEM32(this.currentUnitComponents + 0x80) + t2) - t3) > f0 ? 1 : 0);
            goto L_1FB9F28;
            L_1FB9F24:
            x0 = 1;
            L_1FB9F28:
            return x0;
            L_1FB9F3C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FB5E9C Offset: 0x1FB5E9C
        public bool IsTargetValid(Unit target)
        {
            if ((*(0x3B0B1E2) & 1) != 0) {
                x1 = target;
                x19 = target;
                x20 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1FB5ED8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B1E2) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1FB5ED8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1FB5EE8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1FB5EE8:
            t1 = UnityEngine.Object.op_Inequality(target, 0);
            if ((t1 & 1) == 0) goto L_1FB5F60;
            if (target == 0) {
                x0 = t1;
                goto L_1FB5F74;
            }
            if (MEM8(target + 0x30) == 0) goto L_1FB5F60;
            if (this.currentUnit == 0) {
                x0 = t1;
                goto L_1FB5F74;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = MEM64(target + 0x20);
                x22 = MEM64(this.currentUnit + 0x20);
                goto L_1FB5F28;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = MEM64(target + 0x20);
            x22 = MEM64(this.currentUnit + 0x20);
            L_1FB5F28:
            t2 = UnityEngine.Object.op_Equality(x21, x22);
            if ((t2 & 1) == 0) goto L_1FB5F60;
            if (this.person == 0) {
                x0 = t2;
                goto L_1FB5F74;
            }
            return Pixelfactor.IP.Engine.Unit.IsTargettable(target, MEM64(this.person + 0x88)); // tail call
            L_1FB5F60:
            return 0;
            L_1FB5F74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FB9F40 Offset: 0x1FB9F40
        public float get_ComponentUseCooldownTime()
        {
            return this;
        }

        // RVA: 0x1FB9F48 Offset: 0x1FB9F48
        public void set_ComponentUseCooldownTime(float value)
        {
            this.componentUseCooldownTime = f0;
            return;
        }

        // RVA: 0x1FB5C24 Offset: 0x1FB5C24
        public void UpdateNextComponentUseCooldownTimeForWeaponsFire()
        {
            if ((*(0x3B0B1E3) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1FB5C5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0B1E3) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1FB5C5C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1FB5C6C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1FB5C6C:
            if (*(0x3B07B16) != 0) goto L_1FB5C8C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1FB5C8C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FB5CA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FB5CA0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FB5D0C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1FB5D0C;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x2B8) == 0) goto L_1FB5D0C;
            if (this.pilotSettings == 0) goto L_1FB5D0C;
            t1 = UnityEngine.Time.get_time();
            this.componentUseCooldownTime = (t1 + (MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x2B8) + 0x2C) + ((MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x2B8) + 0x28) - MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x2B8) + 0x2C)) * (MEM32(this.pilotSettings + 0x18) >= 0 ? min(MEM32(this.pilotSettings + 0x18), ?) : 0))));
            return;
            L_1FB5D0C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FB9F50 Offset: 0x1FB9F50
        public void UpdateNextComponentUseCooldownTimeForUndock()
        {
            if ((*(0x3B0B1E4) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1FB9F88;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0B1E4) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1FB9F88:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1FB9F98;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1FB9F98:
            if (*(0x3B07B16) != 0) goto L_1FB9FB8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1FB9FB8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FB9FCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FB9FCC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FBA038;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1FBA038;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x2B8) == 0) goto L_1FBA038;
            if (this.pilotSettings == 0) goto L_1FBA038;
            t1 = UnityEngine.Time.get_time();
            this.componentUseCooldownTime = (t1 + (MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x2B8) + 0x34) + ((MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x2B8) + 0x30) - MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x2B8) + 0x34)) * (MEM32(this.pilotSettings + 0x18) >= 0 ? min(MEM32(this.pilotSettings + 0x18), ?) : 0))));
            return;
            L_1FBA038:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FB5C00 Offset: 0x1FB5C00
        public bool get_HasComponentUseCooldownTimeExpired()
        {
            t1 = UnityEngine.Time.get_time();
            return (t1 > this.componentUseCooldownTime ? 1 : 0);
        }

        // RVA: 0x1FB12E4 Offset: 0x1FB12E4
        public Vector3 get_SectorPosition()
        {
            if (this.currentUnit == 0) {
                x0 = this.currentUnit;
                goto L_1FB1300;
            }
            goto MEM64(MEM64(this.currentUnit) + 0x1B8); // indirect jump / switch
            L_1FB1300:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FBA03C Offset: 0x1FBA03C
        public void ValidateDistanceFromHanger(Unit hangerUnit)
        {
            if ((*(0x3B0B1E5) & 1) != 0) {
                x1 = hangerUnit;
                x19 = hangerUnit;
                x20 = this;
                goto L_1FBA094;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(float));
            IL2CPP_RUNTIME_CLASS_INIT("Ship {0} docking in a hanger ({1}) from a distance of [{2}]" /* string literal */);
            *(0x3B0B1E5) = 1;
            L_1FBA094:
            if (this.currentUnit == 0) {
                x0 = this.currentUnit;
                goto L_1FBA1C8;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this.currentUnit) + 0x1B8))(this.currentUnit, MEM64(MEM64(this.currentUnit) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (hangerUnit == 0) {
                x0 = t1;
                goto L_1FBA1C8;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(hangerUnit) + 0x1B8))(hangerUnit, MEM64(MEM64(hangerUnit) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (*(0x3B06710) != 0) {
                f10 = f2;
                f11 = f0;
                f12 = f1;
                f13 = f2;
                f8 = f0;
                f9 = f1;
                goto L_1FBA0F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06710) = 1;
            f10 = f2;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            f8 = f0;
            f9 = f1;
            L_1FBA0F4:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f11 = (f8 - f11);
                f8 = (f10 - f13);
                f9 = (f9 - f12);
                goto L_1FBA118;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f11 = (f8 - f11);
            f8 = (f10 - f13);
            f9 = (f9 - f12);
            L_1FBA118:
            if (sqrt(((f8 * f8) + ((f11 * f11) + (f9 * f9)))) <= 0x43fa0000) goto L_1FBA1AC;
            local_3c = sqrt(((f8 * f8) + ((f11 * f11) + (f9 * f9))));
            il2cpp_helper_0xB0EA88(typeof(float));
            t3 = System.String.Format("Ship {0} docking in a hanger ({1}) from a distance of [{2}]" /* string literal */, this.currentUnit, hangerUnit, x0);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x19 = t3;
                goto L_1FBA1A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x19 = t3;
            L_1FBA1A0:
            UnityEngine.Debug.LogWarning(x19);
            L_1FBA1AC:
            return;
            L_1FBA1C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FBA1CC Offset: 0x1FBA1CC
        public float ScoreCargoToCollect(Unit cargoUnit, CargoClass cargoClass, int availableQuantity, CargoOwnership cargoOwnership)
        {
            if ((*(0x3B0B1E6) & 1) != 0) {
                x0 = this;
                x1 = cargoUnit;
                x19 = this;
                x2 = cargoClass;
                x20 = availableQuantity;
                x21 = cargoClass;
                x22 = cargoOwnership;
                x23 = cargoUnit;
                x3 = availableQuantity;
                x4 = cargoOwnership;
                goto L_1FBA210;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B1E6) = 1;
            L_1FBA210:
            if (cargoClass == 0) goto L_1FBA3F0;
            if (MEM8(cargoClass + 0x25) == 0) goto L_1FBA238;
            L_1FBA21C:
            L_1FBA224:
            return x0;
            L_1FBA238:
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x24 = this.fleet;
                goto L_1FBA254;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x24 = this.fleet;
            L_1FBA254:
            t1 = UnityEngine.Object.op_Inequality(x24, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1FBA2D0;
            }
            if (this.fleet == 0) {
                x0 = this.fleet;
                goto L_1FBA3F0;
            }
            t2 = Pixelfactor.IP.Engine.Fleet.ScoreCargoToCollect(this.fleet, this, cargoUnit, cargoClass, availableQuantity, cargoOwnership);
            if ((t2 + 0) != 0) goto L_1FBA224;
            if (this.fleet == 0) goto L_1FBA3F0;
            if (MEM64(this.fleet + 0xC8) == 0) goto L_1FBA3F0;
            if (MEM8(cargoClass + 0x48) == 0) {
                x22 = MEM32(MEM64(this.fleet + 0xC8) + 0x40);
                goto L_1FBA348;
            }
            t3 = Pixelfactor.IP.Engine.NpcPilot.IsCargoClassCompatible(this, cargoClass);
            if ((t3 & 1) == 0) {
                x0 = t3;
                x22 = MEM32(MEM64(this.fleet + 0xC8) + 0x40);
                goto L_1FBA358;
            }
            if ((MEM32(MEM64(this.fleet + 0xC8) + 0x40) & 1) == 0) {
                x0 = t3;
                goto L_1FBA21C;
            }
            goto L_1FBA2DC;
            L_1FBA2D0:
            if (x22 == 3) goto L_1FBA224;
            L_1FBA2DC:
            if (MEM8(cargoClass + 0x48) == 0) goto L_1FBA308;
            t4 = Pixelfactor.IP.Engine.NpcPilot.IsCargoClassCompatible(this, cargoClass);
            if ((t4 & 1) == 0) goto L_1FBA328;
            x0 = t4;
            goto L_1FBA224;
            L_1FBA308:
            t5 = Pixelfactor.IP.Engine.PersonExtensions.IsLocalFaction(this.person);
            if ((t5 & 1) == 0) {
                x0 = t5;
                x20 = (MEM32(cargoClass + 0x28) * availableQuantity);
                goto L_1FBA360;
            }
            f1 = (float)((MEM32(cargoClass + 0x28) * availableQuantity));
            x0 = t5;
            goto L_1FBA39C;
            L_1FBA328:
            t6 = Pixelfactor.IP.Engine.PersonExtensions.IsLocalFaction(this.person);
            if ((t6 & 1) == 0) {
                x0 = t6;
                x20 = (MEM32(cargoClass + 0x28) * x20);
                goto L_1FBA3A4;
            }
            f1 = (float)((MEM32(cargoClass + 0x28) * x20));
            x0 = t6;
            goto L_1FBA3E0;
            L_1FBA348:
            if (((x22 >> 2) & 1) != 0) goto L_1FBA2DC;
            if (MEM8(cargoClass + 0x4A) != 0) goto L_1FBA21C;
            goto L_1FBA2DC;
            L_1FBA358:
            if (((x22 >> 1) & 1) == 0) goto L_1FBA21C;
            goto L_1FBA2DC;
            L_1FBA360:
            if (this.person == 0) goto L_1FBA3F0;
            if ((MEM32(this.person + 0x9C) >= 0 ? (0x447a0000 - (min(MEM32(this.person + 0x9C), ?) * 0x447a0000)) : 0x447a0000) >= 0) goto L_1FBA224;
            f1 = (float)(x20);
            L_1FBA39C:
            goto L_1FBA224;
            L_1FBA3A4:
            if (this.person == 0) goto L_1FBA3F0;
            if ((MEM32(this.person + 0x9C) >= 0 ? (*(0x2B42990) - (min(MEM32(this.person + 0x9C), ?) * *(0x2B42990))) : *(0x2B42990)) >= 0) goto L_1FBA224;
            f1 = (float)(x20);
            L_1FBA3E0:
            goto L_1FBA224;
            L_1FBA3F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FBA3F4 Offset: 0x1FBA3F4
        public bool IsCargoClassCompatible(CargoClass cargoClass)
        {
            if ((*(0x3B0B1E7) & 1) != 0) {
                x1 = cargoClass;
                x19 = cargoClass;
                x20 = this;
                goto L_1FBA424;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Contains()));
            *(0x3B0B1E7) = 1;
            L_1FBA424:
            Pixelfactor.IP.Engine.NpcPilot.RecacheCompatibleAmmoTypesIfRequired(this);
            if (cargoClass == 0) goto L_1FBA454;
            if (this.compatibleAmmoTypes == 0) {
                x0 = this.compatibleAmmoTypes;
                goto L_1FBA454;
            }
            return System.Collections.Generic.HashSet<int>.Contains(this.compatibleAmmoTypes, MEM32(cargoClass + 0x60)); // tail call
            L_1FBA454:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FBA458 Offset: 0x1FBA458
        public void RecacheCompatibleAmmoTypesIfRequired()
        {
            if ((*(0x3B0B1E8) & 1) != 0) {
                x19 = this;
                goto L_1FBA490;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.HashSet<int>));
            *(0x3B0B1E8) = 1;
            L_1FBA490:
            if (this.compatibleAmmoTypes == 0) {
                x20 = (this + 0x78);
                goto L_1FBA4D8;
            }
            t1 = UnityEngine.Time.get_time();
            if ((t1 - this.lastCachedCompatibleAmmoTypes) <= ?) goto L_1FBA4CC;
            Pixelfactor.IP.Engine.NpcPilot.CacheCompatibleAmmoTypes(this);
            t2 = UnityEngine.Time.get_time();
            this.lastCachedCompatibleAmmoTypes = t2;
            L_1FBA4CC:
            return;
            L_1FBA4D8:
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.HashSet<int>));
            if (x0 == 0) goto L_1FBA520;
            System.Collections.Generic.HashSet<int>.ctor(x0);
            this.compatibleAmmoTypes = x0;
            IL2CPP_WRITE_BARRIER(x20, x0);
            Pixelfactor.IP.Engine.NpcPilot.CacheCompatibleAmmoTypes(this); // tail call
            return;
            L_1FBA520:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FBA524 Offset: 0x1FBA524
        private void CacheCompatibleAmmoTypes()
        {
            if ((*(0x3B0B1E9) & 1) != 0) {
                x19 = this;
                goto L_1FBA550;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Clear()));
            *(0x3B0B1E9) = 1;
            L_1FBA550:
            if (this.compatibleAmmoTypes == 0) {
                x0 = this.compatibleAmmoTypes;
                goto L_1FBA57C;
            }
            System.Collections.Generic.HashSet<int>.Clear(this.compatibleAmmoTypes);
            Pixelfactor.IP.Engine.NpcPilot.CacheCompatibleAmmoTypes(this.currentUnit, this.compatibleAmmoTypes); // tail call
            return;
            L_1FBA57C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FBA580 Offset: 0x1FBA580
        public static void CacheCompatibleAmmoTypes(Unit unit, HashSet<int> compatibleAmmoTypes)
        {
            if ((*(0x3B0B1EA) & 1) != 0) {
                x0 = unit;
                x1 = compatibleAmmoTypes;
                x19 = unit;
                x20 = compatibleAmmoTypes;
                goto L_1FBA60C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<CargoClass>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<CargoClass>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TurretComponent>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B1EA) = 1;
            L_1FBA60C:
            if (compatibleAmmoTypes == 0) goto L_1FBA854;
            System.Collections.Generic.HashSet<int>.Clear(compatibleAmmoTypes);
            if (unit == 0) goto L_1FBA854;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(unit + 0x88);
                goto L_1FBA644;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(unit + 0x88);
            L_1FBA644:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_1FBA83C;
            if (MEM64(unit + 0x88) == 0) {
                x0 = MEM64(unit + 0x88);
                goto L_1FBA854;
            }
            if (MEM64(MEM64(unit + 0x88) + 0x178) == 0) {
                x0 = MEM64(unit + 0x88);
                goto L_1FBA854;
            }
            if (MEM32(MEM64(MEM64(unit + 0x88) + 0x178) + 0x18) < 1) goto L_1FBA83C;
            t2 = Pixelfactor.IP.Engine.UnitComponentHolder.YieldAllCompatibleAmmoCargoClasses(MEM64(unit + 0x88));
            if (t2 == 0) {
                x0 = t2;
                goto L_1FBA854;
            }
            if (MEM16(MEM64(t2) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<CargoClass>);
                x19 = t2;
                goto L_1FBA6BC;
            }
            x0 = t2;
            x1 = typeof(System.Collections.Generic.IEnumerable<CargoClass>);
            x10 = (MEM64(MEM64(t2) + 0xB0) + 8);
            x19 = t2;
            x8 = MEM64(t2);
            x9 = MEM16(MEM64(t2) + 0x12A);
            L_1FBA6A4:
            if (MEM64(x10 - 0x8) == x1) goto L_1FBA6CC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1FBA6A4;
            }
            L_1FBA6BC:
            il2cpp_helper_0xB00148(x19);
            goto L_1FBA6D8;
            L_1FBA6CC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1FBA6D8:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t3 == 0) {
                x0 = t3;
                x19 = t3;
                x22 = &slot(typeof(System.IDisposable));
                goto L_1FBA858;
            }
            x0 = t3;
            x19 = t3;
            x21 = &slot(typeof(System.Collections.IEnumerator));
            x22 = &slot(typeof(System.IDisposable));
            x23 = &slot(typeof(System.Collections.Generic.IEnumerator<CargoClass>));
            x24 = &slot(methodof(System.Collections.Generic.HashSet<int>.Add()));
            L_1FBA70C:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x21);
                goto L_1FBA73C;
            }
            x1 = MEM64(x21);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1FBA724:
            if (MEM64(x10 - 0x8) == x1) goto L_1FBA74C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1FBA724;
            }
            L_1FBA73C:
            il2cpp_helper_0xB00148(x19);
            goto L_1FBA758;
            L_1FBA74C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1FBA758:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1FBA7D8;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_1FBA798;
            }
            x0 = t4;
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1FBA780:
            if (MEM64(x10 - 0x8) == x1) goto L_1FBA7A8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1FBA780;
            }
            L_1FBA798:
            il2cpp_helper_0xB00148(x19);
            goto L_1FBA7B4;
            L_1FBA7A8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1FBA7B4:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t5 == 0) {
                x0 = t5;
                goto L_1FBA850;
            }
            t6 = System.Collections.Generic.HashSet<int>.Add(compatibleAmmoTypes, MEM32(t5 + 0x60));
            x0 = t6;
            goto L_1FBA70C;
            L_1FBA7D8:
            x20 = 0;
            L_1FBA7DC:
            if (x19 == 0) goto L_1FBA838;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1FBA810;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1FBA7F8:
            if (MEM64(x10 - 0x8) == x1) goto L_1FBA820;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1FBA7F8;
            }
            L_1FBA810:
            il2cpp_helper_0xB00148(x19);
            goto L_1FBA82C;
            L_1FBA820:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1FBA82C:
            t7 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1FBA838:
            if (x20 != 0) goto L_1FBA85C;
            L_1FBA83C:
            return;
            L_1FBA850:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FBA854:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FBA858:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FBA85C:
            il2cpp_helper_0xAF5570(x20);
            goto L_1FBA874;
            L_1FBA874:
            if (x1 != 1) {
                x21 = x0;
                goto L_1FBA894;
            }
            t8 = __cxa_begin_catch(x0);
            t9 = __cxa_end_catch(t8);
            x0 = t9;
            x20 = MEM64(t8);
            goto L_1FBA7DC;
            L_1FBA894:
            if (x19 == 0) {
                x20 = 0;
                goto L_1FBA8F4;
            }
            x20 = 0;
            L_1FBA89C:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1FBA8CC;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1FBA8B4:
            if (MEM64(x10 - 0x8) == x1) goto L_1FBA8DC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1FBA8B4;
            }
            L_1FBA8CC:
            il2cpp_helper_0xB00148(x19);
            goto L_1FBA8E8;
            L_1FBA8DC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1FBA8E8:
            t10 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1FBA8F4:
            if (x20 != 0) goto L_1FBA900;
            _Unwind_Resume(x21);
            L_1FBA900:
            il2cpp_helper_0xAF5570(x20);
            if (x19 != 0) {
                x21 = x0;
                goto L_1FBA89C;
            }
            x21 = x0;
            goto L_1FBA8F4;
        }

        // RVA: 0x1FBA918 Offset: 0x1FBA918
        public void NotifyUnitActiveChanged(bool active)
        {
            return;
        }

        // RVA: 0x1FBA91C Offset: 0x1FBA91C
        public bool get_IsInCombat()
        {
            if ((*(0x3B0B1EB) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1FBA950;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B1EB) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1FBA950:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.fleet;
                goto L_1FBA964;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.fleet;
            L_1FBA964:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1FBA998;
            if (this.fleet == 0) {
                x0 = t1;
                goto L_1FBA9C4;
            }
            if (MEM8(this.fleet + 0x160) == 0) goto L_1FBA998;
            return 1;
            L_1FBA998:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = this.combatTarget;
                goto L_1FBA9AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = this.combatTarget;
            L_1FBA9AC:
            return UnityEngine.Object.op_Inequality(x19, 0); // tail call
            L_1FBA9C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FAD6B0 Offset: 0x1FAD6B0
        public Sector get_Sector()
        {
            if ((*(0x3B0B1EC) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1FAD6E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B1EC) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1FAD6E4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.person;
                goto L_1FAD6F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.person;
            L_1FAD6F8:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) != 0) {
                x0 = 0;
                goto L_1FAD754;
            }
            if (this.person == 0) {
                x0 = 0;
                goto L_1FAD760;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = MEM64(this.person + 0x68);
                goto L_1FAD730;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = MEM64(this.person + 0x68);
            L_1FAD730:
            t2 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t2 & 1) == 0) {
                x0 = 0;
                goto L_1FAD754;
            }
            if (x19 == 0) {
                x0 = 0;
                goto L_1FAD760;
            }
            x0 = MEM64(x19 + 0x20);
            L_1FAD754:
            return x0;
            L_1FAD760:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FBA9C8 Offset: 0x1FBA9C8
        public Person get_Person()
        {
            return this.person;
        }

        // RVA: 0x1FAEB04 Offset: 0x1FAEB04
        private void set_Person(Person value)
        {
            if ((*(0x3B0B1ED) & 1) != 0) {
                x1 = value;
                x19 = this;
                x20 = value;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1FAEB40;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B1ED) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1FAEB40:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = (this + 0x58);
                x21 = this.person;
                goto L_1FAEB54;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = (this + 0x58);
            x21 = this.person;
            L_1FAEB54:
            t1 = UnityEngine.Object.op_Inequality(x21, value);
            if ((t1 & 1) == 0) goto L_1FAEBBC;
            MEM64(x19) = value;
            IL2CPP_WRITE_BARRIER(x19, value);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(x19);
                goto L_1FAEB8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(x19);
            L_1FAEB8C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1FAEBBC;
            if (MEM64(x19) == 0) {
                x0 = MEM64(x19);
                goto L_1FAEBCC;
            }
            Pixelfactor.IP.Engine.Person.FindNpcPilot(MEM64(x19)); // tail call
            return;
            L_1FAEBBC:
            return;
            L_1FAEBCC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FBA9D0 Offset: 0x1FBA9D0
        public void NotifyTurretAdded(ActiveTurret turret)
        {
            Pixelfactor.IP.Engine.NpcPilot.UpdateMineDropperTurretsRefs(this); // tail call
            return;
        }

        // RVA: 0x1FBA9D4 Offset: 0x1FBA9D4
        public void NotifyTurretRemoved(ActiveTurret turret)
        {
            Pixelfactor.IP.Engine.NpcPilot.UpdateMineDropperTurretsRefs(this); // tail call
            return;
        }

        // RVA: 0x1FBA9D8 Offset: 0x1FBA9D8
        public void NotifyMissileLock(Missile missile, int missileLockCount)
        {
            Pixelfactor.IP.Engine.NpcPilot.notifyMissileLocked(this, missile, missileLockCount); // tail call
            return;
        }

        // RVA: 0x1FBA9DC Offset: 0x1FBA9DC
        public void NotifyComponentAdded(ComponentBase component)
        {
            if (component == 0) {
                x0 = this;
                x1 = component;
                goto L_1FBA9F0;
            }
            Pixelfactor.IP.Engine.UnitComponents.ComponentBase.set_UserPowered(component, 1); // tail call
            return;
            L_1FBA9F0:
            local_-10 = x30;
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FBA9F8 Offset: 0x1FBA9F8
        public void NotifyComponentRemoved(ComponentBase component)
        {
            return;
        }

        // RVA: 0x1FBA9FC Offset: 0x1FBA9FC
        public UnitComponentHolder get_CurrentUnitComponents()
        {
            return this.currentUnitComponents;
        }

        // RVA: 0x1FBAA04 Offset: 0x1FBAA04
        public void set_CurrentUnitComponents(UnitComponentHolder value)
        {
            if ((*(0x3B0B1EE) & 1) != 0) {
                x1 = value;
                x19 = this;
                x22 = value;
                x25 = &slot(typeof(UnityEngine.Object));
                goto L_1FBAA6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.NpcPilot.controlledUnit_SceneChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Unit.SectorChangedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0B1EE) = 1;
            x25 = &slot(typeof(UnityEngine.Object));
            L_1FBAA6C:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x20 = this.currentUnitComponents;
                x21 = (this + 0x20);
                goto L_1FBAA84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x20 = this.currentUnitComponents;
            x21 = (this + 0x20);
            L_1FBAA84:
            t1 = UnityEngine.Object.op_Inequality(x20, value);
            if ((t1 & 1) == 0) goto L_1FBADC0;
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_1FBAAA8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_1FBAAA8:
            t2 = UnityEngine.Object.op_Inequality(value, 0);
            if ((t2 & 1) == 0) {
                x1 = 0;
                goto L_1FBAAC8;
            }
            if (value == 0) {
                x0 = t2;
                x1 = 0;
                goto L_1FBADF8;
            }
            x1 = MEM64(value + 0x188);
            L_1FBAAC8:
            Pixelfactor.IP.Engine.NpcPilot.OnUnitChanging(this, x1);
            this.currentUnitComponents = value;
            IL2CPP_WRITE_BARRIER(x21, value);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x20 = this.currentUnitComponents;
                x22 = this.currentUnitComponents;
                goto L_1FBAAF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x20 = this.currentUnitComponents;
            x22 = this.currentUnitComponents;
            L_1FBAAF8:
            t3 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t3 & 1) == 0) {
                x1 = 0;
                goto L_1FBAB1C;
            }
            if (MEM64(x21) == 0) {
                x0 = t3;
                x1 = 0;
                goto L_1FBADF8;
            }
            x1 = MEM64(MEM64(x21) + 0x188);
            L_1FBAB1C:
            this.currentUnit = x1;
            IL2CPP_WRITE_BARRIER((this + 0x18), x1);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x22 = (this + 0x18);
                goto L_1FBAB3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x22 = (this + 0x18);
            L_1FBAB3C:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) {
                x26 = &slot(methodof(Pixelfactor.IP.Engine.NpcPilot.controlledUnit_SceneChanged()));
                x27 = &slot(typeof(Pixelfactor.IP.Engine.Unit.SectorChangedHandler));
                goto L_1FBABAC;
            }
            if (x20 == 0) {
                x0 = t4;
                goto L_1FBADF8;
            }
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.Unit.SectorChangedHandler));
            if (x0 == 0) goto L_1FBADF8;
            Pixelfactor.IP.Engine.Unit.SectorChangedHandler.ctor(x0, this, methodof(Pixelfactor.IP.Engine.NpcPilot.controlledUnit_SceneChanged()));
            if (MEM64(x20 + 0x188) == 0) goto L_1FBADF8;
            Pixelfactor.IP.Engine.Unit.remove_SectorChanged(MEM64(x20 + 0x188), x0);
            Pixelfactor.IP.Engine.UnitComponentHolder.set_PilotNpc(x20, 0);
            x26 = &slot(methodof(Pixelfactor.IP.Engine.NpcPilot.controlledUnit_SceneChanged()));
            x27 = &slot(typeof(Pixelfactor.IP.Engine.Unit.SectorChangedHandler));
            L_1FBABAC:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x23 = MEM64(x21);
                goto L_1FBABC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x23 = MEM64(x21);
            L_1FBABC0:
            t5 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t5 & 1) == 0) goto L_1FBADD8;
            if (MEM64(x21) == 0) {
                x0 = t5;
                goto L_1FBADF8;
            }
            if (MEM64(MEM64(x21) + 0x188) == 0) {
                x0 = MEM64(MEM64(x21) + 0x188);
                goto L_1FBADF8;
            }
            Pixelfactor.IP.Engine.Unit.Init(MEM64(MEM64(x21) + 0x188), 1);
            if (MEM64(x21) == 0) goto L_1FBADF8;
            il2cpp_helper_0xB0EBB0(MEM64(x27));
            if (x0 == 0) goto L_1FBADF8;
            Pixelfactor.IP.Engine.Unit.SectorChangedHandler.ctor(x0, this, MEM64(x26));
            if (MEM64(MEM64(x21) + 0x188) == 0) goto L_1FBADF8;
            Pixelfactor.IP.Engine.Unit.add_SectorChanged(MEM64(MEM64(x21) + 0x188), x0);
            if (this.person == 0) {
                x0 = this.person;
                goto L_1FBADF8;
            }
            Pixelfactor.IP.Engine.Person.set_CurrentUnit(this.person, MEM64(x22));
            if (MEM64(x21) == 0) goto L_1FBADF8;
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x22 = MEM64(MEM64(x21) + 0x140);
                goto L_1FBAC60;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x22 = MEM64(MEM64(x21) + 0x140);
            L_1FBAC60:
            t6 = UnityEngine.Object.op_Equality(x22, 0);
            if ((t6 & 1) == 0) goto L_1FBACBC;
            if (MEM64(x21) == 0) {
                x0 = t6;
                goto L_1FBADF8;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x22 = MEM64(MEM64(x21) + 0x188);
                goto L_1FBAC98;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x22 = MEM64(MEM64(x21) + 0x188);
            L_1FBAC98:
            t7 = Pixelfactor.IP.Engine.UnitExtensions.IsPilottable(x22);
            if ((t7 & 1) == 0) goto L_1FBACBC;
            if (MEM64(x21) == 0) {
                x0 = MEM64(x21);
                goto L_1FBADF8;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.set_PilotPerson(MEM64(x21), this.person);
            L_1FBACBC:
            t8 = UnityEngine.Component.get_transform(this);
            if (*(0x3B0666F) != 0) {
                x0 = t8;
                x22 = t8;
                goto L_1FBACEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            x22 = t8;
            L_1FBACEC:
            if (x22 == 0) goto L_1FBADF8;
            UnityEngine.Transform.set_localPosition(x22, 0);
            if (MEM64(x21) == 0) goto L_1FBADF8;
            if (MEM64(MEM64(x21) + 0x188) == 0) goto L_1FBADF8;
            Pixelfactor.IP.Engine.NpcPilot.UpdateMineDropperTurretsRefs(this);
            if (this.currentUnitComponents == 0) goto L_1FBADF8;
            if (MEM64(this.currentUnitComponents + 0x188) == 0) {
                x0 = MEM64(this.currentUnitComponents + 0x188);
                goto L_1FBADF8;
            }
            t9 = INDIRECT_CALL(MEM64(MEM64(MEM64(this.currentUnitComponents + 0x188)) + 0x178))(MEM64(this.currentUnitComponents + 0x188), MEM64(MEM64(MEM64(this.currentUnitComponents + 0x188)) + 0x180), x2, x3, x4, x5, x6, x7);
            this.hasStaticUnit = (t9 & 1);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = this.fleet;
                goto L_1FBAD64;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = this.fleet;
            L_1FBAD64:
            t10 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t10 & 1) == 0) goto L_1FBADC0;
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_1FBAD88;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_1FBAD88:
            t11 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t11 & 1) == 0) goto L_1FBADC0;
            if (this.fleet == 0) {
                x0 = this.fleet;
                goto L_1FBADF8;
            }
            Pixelfactor.IP.Engine.Fleet.RecacheControlledUnits(this.fleet); // tail call
            return;
            L_1FBADC0:
            return;
            L_1FBADD8:
            Pixelfactor.IP.Engine.NpcPilot.set_Fleet(this, 0); // tail call
            return;
            L_1FBADF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FAE89C Offset: 0x1FAE89C
        private void SetupUnitForNpcPilotting()
        {
            if ((*(0x3B0B1EF) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1FAE900;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.CloakComponent));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TurretComponent>.GetEnumerator()));
            *(0x3B0B1EF) = 1;
            L_1FAE900:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.currentUnitComponents == 0) goto L_1FAE9F8;
            if (MEM64(this.currentUnitComponents + 0x1A0) == 0) {
                x8 = this.currentUnitComponents;
                goto L_1FAE91C;
            }
            MEM32(MEM64(this.currentUnitComponents + 0x1A0) + 0x10) = 0;
            x8 = this.currentUnitComponents;
            L_1FAE91C:
            if (MEM64(x8 + 0x178) == 0) {
                x0 = MEM64(x8 + 0x178);
                goto L_1FAE9F8;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(x8 + 0x178));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.MoveNext()));
            x23 = &slot(typeof(Pixelfactor.IP.Engine.UnitComponents.CloakComponent));
            L_1FAE960:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FAE9C8;
            }
            if (0x3b0b000 == 0) {
                x0 = t2;
                goto L_1FAE9F0;
            }
            if (MEM8(*(0x3B0B000) + 0x12C) < MEM8(MEM64(x23) + 0x12C)) {
                x20 = 0x3b0b000;
                x8 = *(0x3B0B000);
                goto L_1FAE9A4;
            }
            if (MEM64((MEM64(*(0x3B0B000) + 0xC8) + MEM8(MEM64(x23) + 0x12C)) - 0x8) == MEM64(x23)) {
                x0 = t2;
                goto L_1FAE960;
            }
            x20 = 0x3b0b000;
            x8 = *(0x3B0B000);
            L_1FAE9A4:
            t3 = INDIRECT_CALL(MEM64(x8 + 0x308))(x20, MEM64(x8 + 0x310), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1FAE960;
            }
            Pixelfactor.IP.Engine.UnitComponents.TurretComponent.CancelFiring(x20);
            goto L_1FAE960;
            L_1FAE9C8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1FAE9D4:
            Pixelfactor.IP.Engine.NpcPilot.AutoLoadAllTurrets(this);
            return;
            L_1FAE9F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            x22 = x21;
            L_1FAE9F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FAEA0C;
            L_1FAEA0C:
            if (x1 != 1) {
                x20 = x0;
                goto L_1FAEA40;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t4) == 0) goto L_1FAE9D4;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x20 = x0;
            L_1FAEA40:
            x21 = 0;
            goto L_1FAEA4C;
            L_1FAEA4C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_1FAEA64;
            _Unwind_Resume(x20);
            L_1FAEA64:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FB8814 Offset: 0x1FB8814
        private void AutomateTurrets(bool enabled)
        {
            if (this.currentUnitComponents == 0) {
                x0 = this.currentUnitComponents;
                x1 = enabled;
                goto L_1FB8874;
            }
            if ((enabled & 1) == 0) {
                x0 = this.currentUnitComponents;
                goto L_1FB8850;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.InitAutoTurretModuleIfNull(this.currentUnitComponents);
            if (this.currentUnitComponents == 0) {
                x0 = this.currentUnitComponents;
                goto L_1FB8874;
            }
            if (MEM64(this.currentUnitComponents + 0x1A0) == 0) {
                x0 = this.currentUnitComponents;
                goto L_1FB8874;
            }
            MEM32(MEM64(this.currentUnitComponents + 0x1A0) + 0x10) = 1;
            goto L_1FB8860;
            L_1FB8850:
            if (MEM64(x0 + 0x1A0) == 0) goto L_1FB886C;
            MEM32(MEM64(x0 + 0x1A0) + 0x10) = 0;
            L_1FB8860:
            Pixelfactor.IP.Engine.UnitComponentHolder.SetConventionalTurretsAutoFire(x0, 0); // tail call
            return;
            L_1FB886C:
            return;
            L_1FB8874:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FAEC98 Offset: 0x1FAEC98
        public void FindUnit()
        {
            if ((*(0x3B0B1F0) & 1) != 0) {
                x19 = this;
                x20 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.FindInParent<UnitComponentHolder>()));
                goto L_1FAECCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.FindInParent<UnitComponentHolder>()));
            *(0x3B0B1F0) = 1;
            x20 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.FindInParent<UnitComponentHolder>()));
            L_1FAECCC:
            t1 = UnityEngine.Component.get_gameObject(this);
            t2 = Pixelfactor.IP.UnityObjectHelper.FindInParent<object>(t1);
            Pixelfactor.IP.Engine.NpcPilot.set_CurrentUnitComponents(this, t2); // tail call
            return;
        }

        // RVA: 0x1FBADFC Offset: 0x1FBADFC
        public NpcPilotNavpoint get_Navpoint()
        {
            MEM64(x8 + 0x10) = MEM64((this + 0x134) + 0x10);
            MEM64(x8) = MEM64((this + 0x134));
            return this;
        }

        // RVA: 0x1FBAE14 Offset: 0x1FBAE14
        public NpcPilotNavpointType get_NavpointType()
        {
            return this.targetNavpointType;
        }

        // RVA: 0x1FBAE1C Offset: 0x1FBAE1C
        public bool get_IsPathfindingToNavpoint()
        {
            return this.isNavpointFromPathfind;
        }

        // RVA: 0x1FBAE24 Offset: 0x1FBAE24
        public IEnumerable<Vector3> get_PathfindWaypoints()
        {
            return this.pathfindResult;
        }

        // RVA: 0x1FBAE2C Offset: 0x1FBAE2C
        public NpcTargetScanner get_TargetScanner()
        {
            return this.targetScanner;
        }

        // RVA: 0x1FBAE34 Offset: 0x1FBAE34
        public void .ctor()
        {
            if ((*(0x3B0B1F1) & 1) != 0) {
                x19 = this;
                goto L_1FBAE70;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ProjectileTurretComponent>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ProjectileTurretComponent>));
            *(0x3B0B1F1) = 1;
            L_1FBAE70:
            this.nearestHostileTargetDistance = 0x7f7fffff;
            this.DestroyWhenNoUnit = 1;
            this.lastCachedCompatibleAmmoTypes = -0x40800000;
            this.AllowUseCloak = 0x101;
            if (*(0x3B0666F) != 0) {
                x20 = &slot(typeof(System.Collections.Generic.List<ProjectileTurretComponent>));
                goto L_1FBAEB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<ProjectileTurretComponent>));
            L_1FBAEB4:
            this.FormationPosition = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            MEM32((this + 0xFC) + 0x8) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            MEM64((this + 0xFC) + 0x10) = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            MEM32((this + 0xFC) + 0x18) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1FBAF50;
            System.Collections.Generic.List<object>.ctor(x0, 3);
            this.mineDropperTurrets = x0;
            IL2CPP_WRITE_BARRIER((this + 0x128), x0);
            this.lastPathfindTime = -0x3d380000;
            this.nearestNonHostileTargetDistance = 0x7f7fffff;
            this.combatFiringCurrentCheckIndex = -1;
            Pixelfactor.IP.Engine.UnitController.ctor(this); // tail call
            return;
            L_1FBAF50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
