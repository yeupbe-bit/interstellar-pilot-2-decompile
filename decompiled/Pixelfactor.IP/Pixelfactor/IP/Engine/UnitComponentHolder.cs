// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1206
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class UnitComponentHolder : MonoBehaviour
    {
        // ---- Fields ----
        public float TurnAcceleration; // 0x18
        public float TurnRate; // 0x1C
        internal Nullable<float> timeOfLastAttack; // 0x20
        internal float nextPositionBroadcast; // 0x28
        internal Vector3 lastKnownVelocity; // 0x2C
        private float timePilotStatusChanged; // 0x38
        internal float ClaimCooldownTime; // 0x3C
        private float estimatedPointDefenceEffectiveness; // 0x40
        private Nullable<float> <AutoTurretFireCooldownTime>k__BackingField; // 0x44
        internal bool hasAutoFireTurrets; // 0x4C
        public Transform ComponentBaysRoot; // 0x50
        private bool anyTurretUsesAmmo; // 0x58
        private double captureCooldownTime; // 0x60
        private float nextScanTime; // 0x68
        internal float lastUpdate; // 0x6C
        private float lastTimeDetectionRangeUpdated; // 0x70
        private bool isArmedWithConventionalWeapons; // 0x74
        private float cachedCombatRating; // 0x78
        private float lowestRangedTurret; // 0x7C
        private float highestRangedTurret; // 0x80
        private float highestRangedPointDefenceTurret; // 0x84
        internal int conventionalTurretCount; // 0x88
        private float lastTimeFiredWeapons; // 0x8C
        private AutoRepairUnit autoRepairComponent; // 0x90
        private UnitShipTrader shipTrader; // 0x98
        private bool isModified; // 0xA0
        private float constructionProgress; // 0xA4
        private ConstructionState constructionState; // 0xA8
        private static List<Person> pilotCache; // 0x0
        private static List<ComponentBase> reorderCache; // 0x8
        private ActiveUnitComponents activeUnitComponents; // 0xB0
        private List<ComponentBay> bays; // 0xB8
        public CapacitorComponent Capacitor; // 0xC0
        private CargoBayComponent cargoBayComponent; // 0xC8
        public float CargoCapacity; // 0xD0
        public CloakComponent CloakComponent; // 0xD8
        private List<Person> people; // 0xE0
        private float currentMaxSpeedIgnoringDamage; // 0xE8
        private UnitHangarBay dockedInHangarBay; // 0xF0
        private EngineASX engine; // 0xF8
        public UnitEngineComponent EngineComponent; // 0x100
        public UnitCargoFactory FactoryComponent; // 0x108
        private UnitHangar hangarComponent; // 0x110
        private bool hasInit; // 0x118
        private HyperdriveComponent hyperdrive; // 0x120
        public float ImmobilizeTimeout; // 0x128
        public bool IsMobile; // 0x12C
        private List<PassengerGroup> passengerGroups; // 0x130
        public PassengerModuleComponent PassengerModule; // 0x138
        private Person pilotPerson; // 0x140
        public PwrGeneratorComponent PowerGenerator; // 0x148
        public float ScanRange; // 0x150
        public ShieldComponent ShieldComponent; // 0x158
        private TractorTurretComponent tractorTurretComponent; // 0x160
        private string shipName; // 0x168
        private int shipNameId; // 0x170
        public List<TurretComponent> Turrets; // 0x178
        private ProjectileTurretComponent cachedCountermeasureTurret; // 0x180
        private Unit unit; // 0x188
        private List<ComponentBase> unitComponents; // 0x190
        private CargoTrader cargoTrader; // 0x198
        private UnitAutoTurretModule autoTurretModule; // 0x1A0
        private PointDefenceTurretModule pointDefenceTurretModule; // 0x1A8
        internal bool anyComponentRequiresRecharge; // 0x1B0
        private float lastTimePlayedShieldSound; // 0x1B4

        // ---- Methods ----

        // RVA: 0x1F4EB60 Offset: 0x1F4EB60
        public Nullable<float> get_AutoTurretFireCooldownTime()
        {
            return this.<AutoTurretFireCooldownTime>k__BackingField;
        }

        // RVA: 0x1F4EB68 Offset: 0x1F4EB68
        public void set_AutoTurretFireCooldownTime(Nullable<float> value)
        {
            this.<AutoTurretFireCooldownTime>k__BackingField = value;
            return;
        }

        // RVA: 0x1F4EB70 Offset: 0x1F4EB70
        public bool get_IsModified()
        {
            return this.isModified;
        }

        // RVA: 0x1F4EB78 Offset: 0x1F4EB78
        public void set_IsModified(bool value)
        {
            this.isModified = (value & 1);
            return;
        }

        // RVA: 0x1F4EB84 Offset: 0x1F4EB84
        public int get_FreePassengerSpace()
        {
            t1 = Pixelfactor.IP.Engine.UnitComponentHolder.get_PassengerCapacity(this);
            t2 = Pixelfactor.IP.Engine.UnitComponentHolder.get_PassengerCount(this);
            return (t1 - t2);
        }

        // RVA: 0x1F4EBB0 Offset: 0x1F4EBB0
        public int get_PassengerCapacity()
        {
            if ((*(0x3B0AD78) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F4EBE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD78) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F4EBE4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.PassengerModule;
                goto L_1F4EBF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.PassengerModule;
            L_1F4EBF8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F4EC24;
            if (this.PassengerModule == 0) {
                x0 = t1;
                goto L_1F4EC34;
            }
            if (MEM64(this.PassengerModule + 0x50) == 0) {
                x0 = t1;
                goto L_1F4EC34;
            }
            x0 = MEM32(MEM64(this.PassengerModule + 0x50) + 0x88);
            goto L_1F4EC28;
            L_1F4EC24:
            x0 = 0;
            L_1F4EC28:
            return x0;
            L_1F4EC34:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F4EC38 Offset: 0x1F4EC38
        public int get_PassengerCount()
        {
            if ((*(0x3B0AD79) & 1) != 0) {
                x19 = this;
                x20 = 0x3b0a000;
                goto L_1F4EC74;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PassengerGroup>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PassengerGroup>.get_Item()));
            *(0x3B0AD79) = 1;
            x20 = 0x3b0a000;
            L_1F4EC74:
            if (this.passengerGroups == 0) {
                x0 = this.passengerGroups;
                goto L_1F4ECBC;
            }
            x0 = this.passengerGroups;
            x20 = 0;
            x21 = 0;
            x22 = &slot(methodof(System.Collections.Generic.List<PassengerGroup>.get_Item()));
            L_1F4EC8C:
            if (x21 >= MEM32(x0 + 0x18)) goto L_1F4ECC0;
            t1 = System.Collections.Generic.List<object>.get_Item(x0, x21);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F4ECBC;
            }
            if (this.passengerGroups != 0) {
                x0 = this.passengerGroups;
                x20 = (MEM32(t1 + 0x3C) + x20);
                x21 = (x21 + 1);
                goto L_1F4EC8C;
            }
            x0 = this.passengerGroups;
            x20 = (MEM32(t1 + 0x3C) + x20);
            L_1F4ECBC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F4ECC0:
            return x20;
        }

        // RVA: 0x1F4ECD4 Offset: 0x1F4ECD4
        public CargoBayComponent get_CargoBayComponent()
        {
            return this.cargoBayComponent;
        }

        // RVA: 0x1F4ECDC Offset: 0x1F4ECDC
        public void set_CargoBayComponent(CargoBayComponent value)
        {
            this.cargoBayComponent = value;
            IL2CPP_WRITE_BARRIER((this + 0xC8), value); // tail call
            return;
        }

        // RVA: 0x1F4ECE4 Offset: 0x1F4ECE4
        public CargoTrader get_CargoTrader()
        {
            return this.cargoTrader;
        }

        // RVA: 0x1F4ECEC Offset: 0x1F4ECEC
        public List<PassengerGroup> get_PassengerGroups()
        {
            return this.passengerGroups;
        }

        // RVA: 0x1F4ECF4 Offset: 0x1F4ECF4
        public TractorTurretComponent get_TractorTurret()
        {
            return this.tractorTurretComponent;
        }

        // RVA: 0x1F4ECFC Offset: 0x1F4ECFC
        internal void set_TractorTurret(TractorTurretComponent value)
        {
            this.tractorTurretComponent = value;
            IL2CPP_WRITE_BARRIER((this + 0x160), value); // tail call
            return;
        }

        // RVA: 0x1F4ED0C Offset: 0x1F4ED0C
        public bool get_HasInit()
        {
            return this.hasInit;
        }

        // RVA: 0x1F4ED14 Offset: 0x1F4ED14
        public float get_CapacitorCharge()
        {
            if ((*(0x3B0AD7A) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F4ED48;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD7A) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F4ED48:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.Capacitor;
                goto L_1F4ED5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.Capacitor;
            L_1F4ED5C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1F4ED80;
            }
            if (this.Capacitor == 0) {
                x0 = t1;
                goto L_1F4ED8C;
            }
            x0 = t1;
            L_1F4ED80:
            return x0;
            L_1F4ED8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F4ED90 Offset: 0x1F4ED90
        public void set_CapacitorCharge(float value)
        {
            if ((*(0x3B0AD7B) & 1) != 0) {
                f8 = f0;
                x1 = value;
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F4EDCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD7B) = 1;
            f8 = f0;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F4EDCC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.Capacitor;
                goto L_1F4EDE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.Capacitor;
            L_1F4EDE0:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F4EE14;
            if (this.Capacitor == 0) {
                x0 = this.Capacitor;
                goto L_1F4EE24;
            }
            Pixelfactor.IP.Engine.UnitComponents.CapacitorComponent.set_Charge(this.Capacitor, 0); // tail call
            return;
            L_1F4EE14:
            return;
            L_1F4EE24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F4EE28 Offset: 0x1F4EE28
        public float get_EngineThrottle()
        {
            if ((*(0x3B0AD7C) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F4EE5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD7C) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F4EE5C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.EngineComponent;
                goto L_1F4EE70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.EngineComponent;
            L_1F4EE70:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1F4EE9C;
            }
            if (this.EngineComponent == 0) {
                x0 = this.EngineComponent;
                goto L_1F4EEAC;
            }
            return Pixelfactor.IP.Engine.UnitComponents.UnitEngineComponent.get_EngineThrottle(this.EngineComponent); // tail call
            L_1F4EE9C:
            return x0;
            L_1F4EEAC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F4EEB0 Offset: 0x1F4EEB0
        public void set_EngineThrottle(float value)
        {
            if ((*(0x3B0AD7D) & 1) != 0) {
                f8 = f0;
                x1 = value;
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F4EEEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD7D) = 1;
            f8 = f0;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F4EEEC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.EngineComponent;
                goto L_1F4EF00;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.EngineComponent;
            L_1F4EF00:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F4EF44;
            if (this.EngineComponent == 0) {
                x0 = this.EngineComponent;
                goto L_1F4EF54;
            }
            Pixelfactor.IP.Engine.UnitComponents.UnitEngineComponent.set_EngineThrottle(this.EngineComponent, 0); // tail call
            return;
            L_1F4EF44:
            return;
            L_1F4EF54:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F4EF58 Offset: 0x1F4EF58
        public float get_CurrentMaxSpeedIgnoringDamage()
        {
            return this;
        }

        // RVA: 0x1F4EF60 Offset: 0x1F4EF60
        public float get_CurrentMaxSpeed()
        {
            if ((*(0x3B0AD7E) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F4EF94;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD7E) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F4EF94:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.EngineComponent;
                goto L_1F4EFA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.EngineComponent;
            L_1F4EFA8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1F4EFD8;
            }
            if (this.EngineComponent == 0) {
                x0 = this.EngineComponent;
                goto L_1F4EFE8;
            }
            return Pixelfactor.IP.Engine.UnitComponents.UnitEngineComponent.GetCurrentMaxSpeedConsideringDamage(this.EngineComponent, this.unit); // tail call
            L_1F4EFD8:
            return x0;
            L_1F4EFE8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F4EFEC Offset: 0x1F4EFEC
        public bool get_IsCloaked()
        {
            il2cpp_helper_0x1F644CC(this); // tail call
            return x0;
        }

        // RVA: 0x1F4F074 Offset: 0x1F4F074
        public bool get_IsFullyDecloaked()
        {
            if ((*(0x3B0AD80) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F4F0A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD80) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F4F0A8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.CloakComponent;
                goto L_1F4F0BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.CloakComponent;
            L_1F4F0BC:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1F4F0D8;
            }
            x0 = 1;
            goto L_1F4F0EC;
            L_1F4F0D8:
            if (this.CloakComponent == 0) goto L_1F4F0F8;
            x0 = (MEM32(this.CloakComponent + 0x8C) == 0 ? 1 : 0);
            L_1F4F0EC:
            return x0;
            L_1F4F0F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F4F0FC Offset: 0x1F4F0FC
        public void RefreshIsArmed()
        {
            if ((*(0x3B0AD81) & 1) != 0) {
                x19 = this;
                goto L_1F4F150;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TurretComponent>.GetEnumerator()));
            *(0x3B0AD81) = 1;
            L_1F4F150:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            this.isArmedWithConventionalWeapons = 0;
            if (this.Turrets == 0) {
                x0 = this.Turrets;
                goto L_1F4F1DC;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.Turrets);
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.MoveNext()));
            L_1F4F188:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F4F1B8;
            }
            if (0 == 0) {
                x0 = t2;
                goto L_1F4F1D4;
            }
            if (*(0x78) == 0) {
                x0 = t2;
                goto L_1F4F1D8;
            }
            if (MEM8(*(0x78) + 0x9D) == 0) {
                x0 = t2;
                goto L_1F4F188;
            }
            this.isArmedWithConventionalWeapons = 1;
            x0 = t2;
            L_1F4F1B8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1F4F1C4:
            return;
            L_1F4F1D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F4F1D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F4F1DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F4F1E8;
            L_1F4F1E8:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F4F224;
            }
            t3 = __cxa_begin_catch(x0);
            t4 = __cxa_end_catch(t3);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t3) == 0) goto L_1F4F1C4;
            il2cpp_helper_0xAF5570(MEM64(t3));
            x19 = x0;
            L_1F4F224:
            x20 = 0;
            goto L_1F4F230;
            L_1F4F230:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1F4F250;
            _Unwind_Resume(x19);
            L_1F4F250:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F4F25C Offset: 0x1F4F25C
        public void RefreshAnyTurretUsesAmmo()
        {
            if ((*(0x3B0AD82) & 1) != 0) {
                x19 = this;
                goto L_1F4F2B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TurretComponent>.GetEnumerator()));
            *(0x3B0AD82) = 1;
            L_1F4F2B0:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            this.anyTurretUsesAmmo = 0;
            if (this.Turrets == 0) {
                x0 = this.Turrets;
                goto L_1F4F33C;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.Turrets);
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.MoveNext()));
            L_1F4F2E8:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F4F318;
            }
            if (0 == 0) {
                x0 = t2;
                goto L_1F4F334;
            }
            if (*(0x78) == 0) {
                x0 = t2;
                goto L_1F4F338;
            }
            if (MEM8(*(0x78) + 0x9C) == 0) {
                x0 = t2;
                goto L_1F4F2E8;
            }
            this.anyTurretUsesAmmo = 1;
            x0 = t2;
            L_1F4F318:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1F4F324:
            return;
            L_1F4F334:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F4F338:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F4F33C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F4F348;
            L_1F4F348:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F4F384;
            }
            t3 = __cxa_begin_catch(x0);
            t4 = __cxa_end_catch(t3);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t3) == 0) goto L_1F4F324;
            il2cpp_helper_0xAF5570(MEM64(t3));
            x19 = x0;
            L_1F4F384:
            x20 = 0;
            goto L_1F4F390;
            L_1F4F390:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1F4F3B0;
            _Unwind_Resume(x19);
            L_1F4F3B0:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F4F3BC Offset: 0x1F4F3BC
        public List<ComponentBase> get_UnitComponents()
        {
            return this.unitComponents;
        }

        // RVA: 0x1F4F3C4 Offset: 0x1F4F3C4
        public bool get_ShieldEnabled()
        {
            if ((*(0x3B0AD83) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F4F3F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD83) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F4F3F8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.ShieldComponent;
                goto L_1F4F40C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.ShieldComponent;
            L_1F4F40C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F4F434;
            return Pixelfactor.IP.Engine.UnitComponentHolder.GetIsShieldEnabled(this, this.ShieldComponent); // tail call
            L_1F4F434:
            return 0;
        }

        // RVA: 0x1F4F444 Offset: 0x1F4F444
        private bool GetIsShieldEnabled(ShieldComponent shieldComponent)
        {
            if ((*(0x3B0AD84) & 1) != 0) {
                x0 = this;
                x1 = shieldComponent;
                x19 = this;
                x20 = shieldComponent;
                goto L_1F4F474;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0AD84) = 1;
            L_1F4F474:
            if (shieldComponent == 0) goto L_1F4F524;
            t1 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_IsPoweredAndEnergySupplied(shieldComponent);
            if ((t1 & 1) == 0) goto L_1F4F49C;
            t2 = Pixelfactor.IP.Engine.UnitComponentHolder.get_IsFullyDecloaked(this);
            if ((t2 & 1) == 0) goto L_1F4F4A4;
            x0 = 1;
            goto L_1F4F518;
            L_1F4F49C:
            x0 = 0;
            goto L_1F4F518;
            L_1F4F4A4:
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F4F4BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F4F4BC:
            if (*(0x3B07B16) != 0) goto L_1F4F4DC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F4F4DC:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1F4F4F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1F4F4F0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F4F524;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F4F524;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) == 0) goto L_1F4F524;
            x0 = (MEM8(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) + 0x44) != 0 ? 1 : 0);
            L_1F4F518:
            return x0;
            L_1F4F524:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F4F528 Offset: 0x1F4F528
        public bool get_HasDisabledShield()
        {
            if ((*(0x3B0AD85) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F4F55C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD85) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F4F55C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.ShieldComponent;
                goto L_1F4F570;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.ShieldComponent;
            L_1F4F570:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F4F58C;
            x0 = t1;
            x8 = 0;
            goto L_1F4F59C;
            L_1F4F58C:
            t2 = Pixelfactor.IP.Engine.UnitComponentHolder.GetIsShieldEnabled(this, x20);
            x0 = t2;
            x8 = (t2 ^ 1);
            L_1F4F59C:
            return (x8 & 1);
        }

        // RVA: 0x1F4F5AC Offset: 0x1F4F5AC
        public UnitClass get_UnitClass()
        {
            if (this.unit == 0) {
                x0 = this;
                goto L_1F4F5C4;
            }
            return MEM64(this.unit + 0xE0);
            L_1F4F5C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F4F5C8 Offset: 0x1F4F5C8
        public EngineASX get_Engine()
        {
            return this.engine;
        }

        // RVA: 0x1F4F5D0 Offset: 0x1F4F5D0
        public Unit get_Unit()
        {
            return this.unit;
        }

        // RVA: 0x1F4F5D8 Offset: 0x1F4F5D8
        private void set_Unit(Unit value)
        {
            if ((*(0x3B0AD86) & 1) != 0) {
                x1 = value;
                x19 = this;
                x20 = value;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F4F614;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD86) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F4F614:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.unit;
                goto L_1F4F628;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.unit;
            L_1F4F628:
            t1 = UnityEngine.Object.op_Inequality(x21, value);
            if ((t1 & 1) == 0) goto L_1F4F6D0;
            MEM64((this + 0x188)) = value;
            IL2CPP_WRITE_BARRIER((this + 0x188), value);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64((this + 0x188));
                x21 = (this + 0x188);
                goto L_1F4F664;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64((this + 0x188));
            x21 = (this + 0x188);
            L_1F4F664:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F4F6D0;
            if (MEM64(x21) == 0) {
                x0 = MEM64(x21);
                goto L_1F4F6E0;
            }
            MEM64(MEM64(x21) + 0x88) = this;
            IL2CPP_WRITE_BARRIER((MEM64(x21) + 0x88), this);
            if (this.unit == 0) goto L_1F4F6E0;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(this.unit + 0x20);
                goto L_1F4F6A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(this.unit + 0x20);
            L_1F4F6A8:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1F4F6D0;
            Pixelfactor.IP.Engine.UnitComponentHolder.OnUnitChangedScene(this, x1); // tail call
            return;
            L_1F4F6D0:
            return;
            L_1F4F6E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F4F764 Offset: 0x1F4F764
        public Person get_PilotPerson()
        {
            return this.pilotPerson;
        }

        // RVA: 0x1F4F76C Offset: 0x1F4F76C
        public void set_PilotPerson(Person value)
        {
            if ((*(0x3B0AD87) & 1) != 0) {
                x1 = value;
                x19 = this;
                x20 = value;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F4F7A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD87) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F4F7A8:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.pilotPerson;
                goto L_1F4F7BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.pilotPerson;
            L_1F4F7BC:
            t1 = UnityEngine.Object.op_Inequality(x21, value);
            if ((t1 & 1) == 0) goto L_1F4F838;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64((this + 0x140));
                x22 = (this + 0x140);
                goto L_1F4F7E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64((this + 0x140));
            x22 = (this + 0x140);
            L_1F4F7E8:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1F4F810;
            if (x21 == 0) {
                x0 = t2;
                goto L_1F4F848;
            }
            Pixelfactor.IP.Engine.Person.OnPilotStatusChanging(x21, this);
            L_1F4F810:
            this.pilotPerson = value;
            IL2CPP_WRITE_BARRIER(x22, value);
            Pixelfactor.IP.Engine.UnitComponentHolder.OnPilotChanged(this, x21); // tail call
            return;
            L_1F4F838:
            return;
            L_1F4F848:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F4FA24 Offset: 0x1F4FA24
        public bool get_IsDocked()
        {
            if ((*(0x3B0AD88) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F4FA58;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD88) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F4FA58:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = this.dockedInHangarBay;
                goto L_1F4FA6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = this.dockedInHangarBay;
            L_1F4FA6C:
            return UnityEngine.Object.op_Inequality(x19, 0); // tail call
        }

        // RVA: 0x1F4FA84 Offset: 0x1F4FA84
        public UnitHangarBay get_DockedInHangarBay()
        {
            return this.dockedInHangarBay;
        }

        // RVA: 0x1F4FA8C Offset: 0x1F4FA8C
        public void set_DockedInHangarBay(UnitHangarBay value)
        {
        }

        // RVA: 0x1F4FA94 Offset: 0x1F4FA94
        private void SetDockedInHangarBay(UnitHangarBay value, bool updateGameObjectParent)
        {
            if ((*(0x3B0AD89) & 1) != 0) {
                x1 = value;
                x19 = this;
                x2 = updateGameObjectParent;
                x20 = updateGameObjectParent;
                x22 = value;
                x25 = &slot(typeof(UnityEngine.Object));
                goto L_1F4FB0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT("Docking in the specified hangar bay would create a circular loop" /* string literal */);
            *(0x3B0AD89) = 1;
            x25 = &slot(typeof(UnityEngine.Object));
            L_1F4FB0C:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = this.dockedInHangarBay;
                x24 = (this + 0xF0);
                goto L_1F4FB24;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = this.dockedInHangarBay;
            x24 = (this + 0xF0);
            L_1F4FB24:
            t1 = UnityEngine.Object.op_Inequality(x21, value);
            if ((t1 & 1) == 0) goto L_1F4FC14;
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_1F4FB48;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_1F4FB48:
            t2 = UnityEngine.Object.op_Inequality(value, 0);
            if ((t2 & 1) == 0) goto L_1F4FC38;
            if (value == 0) {
                x0 = t2;
                goto L_1F4FED8;
            }
            if (MEM64(value + 0x28) == 0) {
                x0 = t2;
                goto L_1F4FED8;
            }
            if (MEM64(MEM64(value + 0x28) + 0x18) == 0) {
                x0 = t2;
                goto L_1F4FED8;
            }
            if (MEM64(MEM64(MEM64(value + 0x28) + 0x18) + 0x188) == 0) {
                x0 = MEM64(MEM64(MEM64(value + 0x28) + 0x18) + 0x188);
                goto L_1F4FED8;
            }
            t3 = Pixelfactor.IP.Engine.Unit.GetRootUnit(MEM64(MEM64(MEM64(value + 0x28) + 0x18) + 0x188));
            if (this.unit == 0) {
                x0 = t3;
                goto L_1F4FED8;
            }
            t4 = Pixelfactor.IP.Engine.Unit.GetRootUnit(this.unit);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = t3;
                x23 = t4;
                goto L_1F4FBB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = t3;
            x23 = t4;
            L_1F4FBB0:
            t5 = UnityEngine.Object.op_Equality(x21, x23);
            if ((t5 & 1) == 0) goto L_1F4FC38;
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = &slot("Docking in the specified hangar bay would create a circular loop" /* string literal */);
                goto L_1F4FBE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = &slot("Docking in the specified hangar bay would create a circular loop" /* string literal */);
            L_1F4FBE4:
            UnityEngine.Debug.LogError(MEM64(x20), this); // tail call
            return;
            L_1F4FC14:
            return;
            L_1F4FC38:
            if (this.unit == 0) {
                x0 = this.unit;
                goto L_1F4FED8;
            }
            t6 = Pixelfactor.IP.Engine.Unit.GetRootUnit(this.unit);
            MEM64(x24) = value;
            IL2CPP_WRITE_BARRIER(x24, value);
            if (*(0x3B0666F) != 0) {
                x21 = this.dockedInHangarBay;
                x23 = t6;
                goto L_1F4FC80;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            x21 = this.dockedInHangarBay;
            x23 = t6;
            L_1F4FC80:
            this.lastKnownVelocity = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            MEM32(this + 0x34) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            Pixelfactor.IP.Engine.UnitComponentHolder.UpdateParent(this);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x22 = this.dockedInHangarBay;
                goto L_1F4FCBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x22 = this.dockedInHangarBay;
            L_1F4FCBC:
            t7 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t7 & 1) == 0) goto L_1F4FD04;
            Pixelfactor.IP.Engine.UnitComponentHolder.CancelFiringOnAllTurrets(this);
            Pixelfactor.IP.Engine.UnitComponentHolder.SetDockUnitFactionToOursIfNull(this);
            Pixelfactor.IP.Engine.UnitComponentHolder.SetFactionToDockUnitFactionIfNull(this);
            if (this.dockedInHangarBay == 0) {
                x0 = this.dockedInHangarBay;
                goto L_1F4FED8;
            }
            Pixelfactor.IP.Engine.UnitHangarBay.set_DockedUnit(this.dockedInHangarBay, this);
            Pixelfactor.IP.Engine.UnitComponentHolder.OnDockedInHangar(this);
            goto L_1F4FE74;
            L_1F4FD04:
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_1F4FD14;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_1F4FD14:
            t8 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t8 & 1) == 0) goto L_1F4FE64;
            if (*(0x3B06670) != 0) {
                x0 = t8;
                goto L_1F4FD48;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Quaternion));
            *(0x3B06670) = 1;
            L_1F4FD48:
            if (x23 == 0) goto L_1F4FED8;
            if (MEM8(x23 + 0x18) == 0) {
                x22 = this.unit;
                x24 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_1F4FDA8;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x22 = this.unit;
                goto L_1F4FD70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x22 = this.unit;
            L_1F4FD70:
            t9 = Pixelfactor.IP.Engine.UnitExtensions.GetSafeUndockSectorPosition(x23, x22, x2);
            Pixelfactor.IP.Engine.UnitExtensions.GetUndockRotation(t9, this.unit);
            f10 = f2;
            f11 = f3;
            f12 = f0;
            f13 = f1;
            f14 = f2;
            f8 = f0;
            f9 = f1;
            goto L_1F4FE08;
            L_1F4FDA8:
            if (x22 == 0) goto L_1F4FED8;
            if (MEM64(x22 + 0xE0) == 0) {
                x0 = MEM64(x22 + 0xE0);
                goto L_1F4FED8;
            }
            t10 = Pixelfactor.IP.Engine.UnitClass.get_ShieldRingRadius(MEM64(x22 + 0xE0));
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                f10 = MEM32(MEM64(typeof(UnityEngine.Quaternion) + 0xB8) + 0x8);
                f11 = MEM32(MEM64(typeof(UnityEngine.Quaternion) + 0xB8) + 0xC);
                f12 = t10;
                f8 = MEM32(MEM64(typeof(UnityEngine.Quaternion) + 0xB8));
                f9 = MEM32(MEM64(typeof(UnityEngine.Quaternion) + 0xB8) + 0x4);
                goto L_1F4FDE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            f10 = MEM32(MEM64(typeof(UnityEngine.Quaternion) + 0xB8) + 0x8);
            f11 = MEM32(MEM64(typeof(UnityEngine.Quaternion) + 0xB8) + 0xC);
            f12 = t10;
            f8 = MEM32(MEM64(typeof(UnityEngine.Quaternion) + 0xB8));
            f9 = MEM32(MEM64(typeof(UnityEngine.Quaternion) + 0xB8) + 0x4);
            L_1F4FDE8:
            Pixelfactor.IP.Engine.UnitExtensions.GetUndockSectorPosition(x23, x22, x2, x3);
            f12 = f0;
            f13 = f1;
            f14 = f2;
            L_1F4FE08:
            t11 = UnityEngine.Component.get_transform(this);
            if (t11 == 0) {
                x0 = t11;
                goto L_1F4FED8;
            }
            UnityEngine.Transform.set_localPosition(t11, 0);
            t12 = UnityEngine.Component.get_transform(this);
            if (t12 == 0) {
                x0 = t12;
                goto L_1F4FED8;
            }
            UnityEngine.Transform.set_localRotation(t12, 0);
            if (this.unit == 0) {
                x0 = this.unit;
                goto L_1F4FED8;
            }
            Pixelfactor.IP.Engine.Unit.UpdateGasCloud(this.unit);
            L_1F4FE64:
            if (this.unit == 0) {
                x0 = this.unit;
                goto L_1F4FED8;
            }
            Pixelfactor.IP.Engine.Unit.RemoveForcesAndControlInputs(this.unit);
            L_1F4FE74:
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_1F4FE84;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_1F4FE84:
            t13 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t13 & 1) == 0) goto L_1F4FEA8;
            if (x21 == 0) {
                x0 = t13;
                goto L_1F4FED8;
            }
            Pixelfactor.IP.Engine.UnitHangarBay.set_DockedUnit(x21, 0);
            L_1F4FEA8:
            Pixelfactor.IP.Engine.UnitComponentHolder.OnDockedInHangarChanged(this, x21, (x20 & 1)); // tail call
            return;
            L_1F4FED8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F50224 Offset: 0x1F50224
        private void SetFactionToDockUnitFactionIfNull()
        {
            if ((*(0x3B0AD8A) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F5025C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD8A) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F5025C:
            t1 = Pixelfactor.IP.Engine.UnitComponentHolder.get_DockUnit(this);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t1;
                goto L_1F5027C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t1;
            L_1F5027C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F5030C;
            if (x20 == 0) {
                x0 = t2;
                goto L_1F5031C;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(x20 + 0xA8);
                goto L_1F502A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(x20 + 0xA8);
            L_1F502A8:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_1F5030C;
            if (this.unit == 0) {
                x0 = t3;
                goto L_1F5031C;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(this.unit + 0xA8);
                goto L_1F502D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(this.unit + 0xA8);
            L_1F502D8:
            t4 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t4 & 1) == 0) goto L_1F5030C;
            if (this.unit == 0) {
                x0 = this.unit;
                goto L_1F5031C;
            }
            Pixelfactor.IP.Engine.Unit.set_Faction(this.unit, MEM64(x20 + 0xA8)); // tail call
            return;
            L_1F5030C:
            return;
            L_1F5031C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F50160 Offset: 0x1F50160
        private void SetDockUnitFactionToOursIfNull()
        {
            if ((*(0x3B0AD8B) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F50194;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD8B) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F50194:
            t1 = Pixelfactor.IP.Engine.UnitComponentHolder.get_DockUnit(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t1;
                goto L_1F501B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t1;
            L_1F501B4:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F50214;
            if (x20 == 0) {
                x0 = t2;
                goto L_1F50220;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = MEM64(x20 + 0xA8);
                goto L_1F501E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = MEM64(x20 + 0xA8);
            L_1F501E0:
            t3 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t3 & 1) == 0) goto L_1F50214;
            if (this.unit == 0) {
                x0 = t3;
                goto L_1F50220;
            }
            Pixelfactor.IP.Engine.Unit.set_Faction(x20, MEM64(this.unit + 0xA8)); // tail call
            return;
            L_1F50214:
            return;
            L_1F50220:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F50A6C Offset: 0x1F50A6C
        private void OnNotDockedInHangar()
        {
            if (this.unit == 0) {
                x0 = this.unit;
                goto L_1F50A84;
            }
            Pixelfactor.IP.Engine.Unit.RemoveForcesAndControlInputs(this.unit); // tail call
            return;
            L_1F50A84:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F50A88 Offset: 0x1F50A88
        private void OnDockedInHangarChanged(UnitHangarBay oldBay, bool updateGameObjectParent)
        {
            if ((*(0x3B0AD8C) & 1) != 0) {
                x1 = oldBay;
                x19 = oldBay;
                x2 = updateGameObjectParent;
                x20 = this;
                x21 = updateGameObjectParent;
                goto L_1F50AC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD8C) = 1;
            L_1F50AC0:
            if (this.unit == 0) {
                x0 = this.unit;
                goto L_1F50B58;
            }
            Pixelfactor.IP.Engine.Unit.UpdateIsActive(this.unit);
            if (this.unit == 0) goto L_1F50B58;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = MEM64(this.unit + 0x70);
                goto L_1F50AF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = MEM64(this.unit + 0x70);
            L_1F50AF4:
            t1 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t1 & 1) == 0) goto L_1F50B24;
            if (this.unit == 0) {
                x0 = t1;
                goto L_1F50B58;
            }
            if (MEM64(this.unit + 0x70) == 0) {
                x0 = MEM64(this.unit + 0x70);
                goto L_1F50B58;
            }
            Pixelfactor.IP.Engine.ActiveUnit.UpdateVisibility(MEM64(this.unit + 0x70), 1);
            L_1F50B24:
            if ((updateGameObjectParent & 1) == 0) goto L_1F50B30;
            Pixelfactor.IP.Engine.UnitComponentHolder.UpdateParent(this);
            L_1F50B30:
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1F50B58;
            }
            Pixelfactor.IP.Engine.EngineASX.NotifyUnitHangarBayChanged(this.engine, this.unit, oldBay, this.dockedInHangarBay); // tail call
            return;
            L_1F50B58:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F50470 Offset: 0x1F50470
        private void OnDockedInHangar()
        {
            if ((*(0x3B0AD8D) & 1) != 0) {
                x19 = this;
                goto L_1F5049C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD8D) = 1;
            L_1F5049C:
            if (this.autoTurretModule == 0) goto L_1F504AC;
            Pixelfactor.IP.Engine.AutoTurrets.UnitAutoTurretModule.ClearTargets(this.autoTurretModule);
            L_1F504AC:
            t1 = Pixelfactor.IP.Engine.UnitComponentHolder.get_DockUnit(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F50564;
            }
            if (this.unit == 0) {
                x0 = t1;
                goto L_1F50564;
            }
            Pixelfactor.IP.Engine.SectorObject.set_Sector(this.unit, MEM64(t1 + 0x20));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.CloakComponent;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F504EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.CloakComponent;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F504EC:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F50514;
            if (this.CloakComponent == 0) {
                x0 = this.CloakComponent;
                goto L_1F50564;
            }
            Pixelfactor.IP.Engine.UnitComponents.CloakComponent.set_State(this.CloakComponent, 0);
            L_1F50514:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.hyperdrive;
                goto L_1F50528;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.hyperdrive;
            L_1F50528:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1F50558;
            if (this.hyperdrive == 0) {
                x0 = this.hyperdrive;
                goto L_1F50564;
            }
            Pixelfactor.IP.Engine.UnitComponents.HyperdriveComponent.set_State(this.hyperdrive, 0); // tail call
            return;
            L_1F50558:
            return;
            L_1F50564:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F50BEC Offset: 0x1F50BEC
        public UnitHangar get_DockedInHangar()
        {
            if ((*(0x3B0AD8E) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F50C20;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD8E) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F50C20:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.dockedInHangarBay;
                goto L_1F50C34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.dockedInHangarBay;
            L_1F50C34:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = 0;
                goto L_1F50C5C;
            }
            if (this.dockedInHangarBay == 0) {
                x0 = 0;
                goto L_1F50C68;
            }
            x0 = MEM64(this.dockedInHangarBay + 0x28);
            L_1F50C5C:
            return x0;
            L_1F50C68:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F50B5C Offset: 0x1F50B5C
        public Unit get_DockUnit()
        {
            if ((*(0x3B0AD8F) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F50B90;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD8F) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F50B90:
            t1 = Pixelfactor.IP.Engine.UnitComponentHolder.get_DockedInHangar(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = t1;
                goto L_1F50BB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = t1;
            L_1F50BB0:
            t2 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t2 & 1) == 0) {
                x0 = 0;
                goto L_1F50BDC;
            }
            if (x19 == 0) {
                x0 = 0;
                goto L_1F50BE8;
            }
            if (MEM64(x19 + 0x18) == 0) {
                x0 = 0;
                goto L_1F50BE8;
            }
            x0 = MEM64(MEM64(x19 + 0x18) + 0x188);
            L_1F50BDC:
            return x0;
            L_1F50BE8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F50C6C Offset: 0x1F50C6C
        public List<Person> get_Crew()
        {
            return this.people;
        }

        // RVA: 0x1F50C74 Offset: 0x1F50C74
        public string get_ShipName()
        {
            return this.shipName;
        }

        // RVA: 0x1F50C7C Offset: 0x1F50C7C
        public void set_ShipName(string value)
        {
            this.shipName = value;
            IL2CPP_WRITE_BARRIER((this + 0x168), value);
        }

        // RVA: 0x1F50D64 Offset: 0x1F50D64
        public UnitHangar get_HangarComponent()
        {
            return this.hangarComponent;
        }

        // RVA: 0x1F50D6C Offset: 0x1F50D6C
        public void set_HangarComponent(UnitHangar value)
        {
            if ((*(0x3B0AD90) & 1) != 0) {
                x1 = value;
                x19 = value;
                x20 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F50DA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD90) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F50DA8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = this.hangarComponent;
                goto L_1F50DBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = this.hangarComponent;
            L_1F50DBC:
            t1 = UnityEngine.Object.op_Inequality(x21, value);
            if ((t1 & 1) == 0) goto L_1F50DEC;
            MEM64((this + 0x110)) = value;
            IL2CPP_WRITE_BARRIER((this + 0x110), value); // tail call
            return;
            L_1F50DEC:
            return;
        }

        // RVA: 0x1F50DFC Offset: 0x1F50DFC
        public List<ComponentBay> get_Bays()
        {
            return this.bays;
        }

        // RVA: 0x1F50E04 Offset: 0x1F50E04
        public int get_ShipNameId()
        {
            return this.shipNameId;
        }

        // RVA: 0x1F50E0C Offset: 0x1F50E0C
        public ActiveUnitComponents get_ActiveUnitComponents()
        {
            return this.activeUnitComponents;
        }

        // RVA: 0x1F50E14 Offset: 0x1F50E14
        public void set_ActiveUnitComponents(ActiveUnitComponents value)
        {
            this.activeUnitComponents = value;
            IL2CPP_WRITE_BARRIER((this + 0xB0), value); // tail call
            return;
        }

        // RVA: 0x1F50E1C Offset: 0x1F50E1C
        public HyperdriveComponent get_Hyperdrive()
        {
            return this.hyperdrive;
        }

        // RVA: 0x1F50E24 Offset: 0x1F50E24
        public void set_Hyperdrive(HyperdriveComponent value)
        {
            this.hyperdrive = value;
            IL2CPP_WRITE_BARRIER((this + 0x120), value);
        }

        // RVA: 0x1F50F7C Offset: 0x1F50F7C
        public UnitComponentHolder.MoveTypes get_MoveType()
        {
            if ((*(0x3B0AD91) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F50FB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD91) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F50FB0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.hyperdrive;
                goto L_1F50FC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.hyperdrive;
            L_1F50FC4:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F50FF4;
            if (this.hyperdrive == 0) {
                x0 = this.hyperdrive;
                goto L_1F51004;
            }
            t2 = Pixelfactor.IP.Engine.UnitComponents.HyperdriveComponent.get_IsActivated(this.hyperdrive);
            if ((t2 & 1) == 0) goto L_1F50FF4;
            x0 = 1;
            goto L_1F50FF8;
            L_1F50FF4:
            x0 = 0;
            L_1F50FF8:
            return x0;
            L_1F51004:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F51008 Offset: 0x1F51008
        public CloakState get_CloakState()
        {
            if ((*(0x3B0AD92) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F5103C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD92) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F5103C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.CloakComponent;
                goto L_1F51050;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.CloakComponent;
            L_1F51050:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F51074;
            if (this.CloakComponent == 0) {
                x0 = t1;
                goto L_1F51084;
            }
            x0 = MEM32(this.CloakComponent + 0x8C);
            goto L_1F51078;
            L_1F51074:
            x0 = 0;
            L_1F51078:
            return x0;
            L_1F51084:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F51088 Offset: 0x1F51088
        public List<ComponentBay> FindComponentBays()
        {
            if ((*(0x3B0AD93) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F510C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.TransformExtensions.GetComponentsInImmediateChildren<ComponentBay>()));
            *(0x3B0AD93) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F510C8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.ComponentBaysRoot;
                goto L_1F510DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.ComponentBaysRoot;
            L_1F510DC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x21 = &slot(methodof(Pixelfactor.IP.TransformExtensions.GetComponentsInImmediateChildren<ComponentBay>()));
                goto L_1F51100;
            }
            x21 = &slot(methodof(Pixelfactor.IP.TransformExtensions.GetComponentsInImmediateChildren<ComponentBay>()));
            goto L_1F5110C;
            L_1F51100:
            UnityEngine.Component.get_transform(this);
            L_1F5110C:
            return Pixelfactor.IP.TransformExtensions.GetComponentsInImmediateChildren<object>(x0, 0); // tail call
        }

        // RVA: 0x1F51120 Offset: 0x1F51120
        public void Init(Unit unit)
        {
            if ((*(0x3B0AD94) & 1) != 0) {
                x19 = this;
                x20 = 0x3b0a000;
                x21 = unit;
                goto L_1F511E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentInChildren<UnitHangar>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<AutoRepairUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<CargoBayComponent>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<CargoTrader>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<UnitCargoFactory>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<UnitComponentTrader>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBay>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBay>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBay>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentBay>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD94) = 1;
            x20 = 0x3b0a000;
            L_1F511E8:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            this.unit = unit;
            IL2CPP_WRITE_BARRIER((this + 0x188), unit);
            if (this.hasInit != 0) goto L_1F5153C;
            this.hasInit = 1;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = (this + 0x188);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F5122C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = (this + 0x188);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F5122C:
            if (*(0x3B067FB) != 0) goto L_1F5124C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F5124C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                x22 = &slot(methodof(UnityEngine.Component.GetComponent<CargoBayComponent>()));
                goto L_1F51268;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            x22 = &slot(methodof(UnityEngine.Component.GetComponent<CargoBayComponent>()));
            L_1F51268:
            this.engine = MEM64(MEM64(x0 + 0xB8) + 0x10);
            IL2CPP_WRITE_BARRIER((this + 0xF8), MEM64(MEM64(x0 + 0xB8) + 0x10));
            t1 = Pixelfactor.IP.Engine.UnitComponentHolder.FindShipTrader(this);
            this.shipTrader = t1;
            IL2CPP_WRITE_BARRIER((this + 0x98), t1);
            t2 = UnityEngine.Component.GetComponent<object>(this);
            this.cargoBayComponent = t2;
            IL2CPP_WRITE_BARRIER((this + 0xC8), t2);
            if (MEM64((this + 0xC8)) == 0) {
                x0 = MEM64((this + 0xC8));
                goto L_1F51560;
            }
            MEM64(MEM64((this + 0xC8)) + 0x28) = this;
            IL2CPP_WRITE_BARRIER((MEM64((this + 0xC8)) + 0x28), this);
            t3 = Pixelfactor.IP.Engine.UnitComponentHolder.FindComponentBays(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F51560;
            }
            t4 = System.Collections.Generic.List<object>.GetEnumerator(t3);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t4;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentBay>.MoveNext()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentBay>.Dispose()));
            x23 = &slot(typeof(UnityEngine.Object));
            x24 = &slot(methodof(UnityEngine.Component.GetComponent<AutoRepairUnit>()));
            x25 = &slot(methodof(UnityEngine.Component.GetComponentInChildren<UnitHangar>()));
            x26 = &slot(methodof(UnityEngine.Component.GetComponent<UnitCargoFactory>()));
            x27 = &slot(methodof(UnityEngine.Component.GetComponent<UnitComponentTrader>()));
            x28 = &slot(methodof(UnityEngine.Component.GetComponent<CargoTrader>()));
            L_1F51338:
            t5 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1F51360;
            }
            if (local_18 == 0) {
                x0 = local_18;
                goto L_1F5155C;
            }
            Pixelfactor.IP.Engine.UnitComponents.ComponentBay.Init(local_18, this);
            goto L_1F51338;
            L_1F51360:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1F5136C:
            t6 = UnityEngine.Component.GetComponent<object>(this);
            this.cargoTrader = t6;
            IL2CPP_WRITE_BARRIER((this + 0x198), t6);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = (this + 0x198);
                x22 = this.cargoTrader;
                goto L_1F513A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = (this + 0x198);
            x22 = this.cargoTrader;
            L_1F513A0:
            t7 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t7 & 1) == 0) goto L_1F513C4;
            if (MEM64(x21) == 0) {
                x0 = MEM64(x21);
                goto L_1F51560;
            }
            Pixelfactor.IP.Engine.CargoTrader.Init(MEM64(x21));
            L_1F513C4:
            t8 = UnityEngine.Component.GetComponent<object>(this);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = t8;
                goto L_1F513E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = t8;
            L_1F513E8:
            t9 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t9 & 1) == 0) goto L_1F51408;
            if (x21 == 0) {
                x0 = t9;
                goto L_1F51560;
            }
            Pixelfactor.IP.Engine.UnitComponentTrader.Init(x21);
            L_1F51408:
            t10 = UnityEngine.Component.GetComponent<object>(this);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = t10;
                goto L_1F5142C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = t10;
            L_1F5142C:
            t11 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t11 & 1) == 0) goto L_1F51450;
            if (x21 == 0) {
                x0 = t11;
                goto L_1F51560;
            }
            Pixelfactor.IP.Engine.CargoFactory.UnitCargoFactory.Init(x21);
            L_1F51450:
            t12 = UnityEngine.Component.GetComponentInChildren<object>(this);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = t12;
                goto L_1F51474;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = t12;
            L_1F51474:
            t13 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t13 & 1) == 0) goto L_1F51498;
            if (x21 == 0) {
                x0 = t13;
                goto L_1F51560;
            }
            Pixelfactor.IP.Engine.UnitHangar.Init(x21, this);
            L_1F51498:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = (this + 0x90);
                x22 = this.autoRepairComponent;
                goto L_1F514B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = (this + 0x90);
            x22 = this.autoRepairComponent;
            L_1F514B0:
            t14 = UnityEngine.Object.op_Equality(x22, 0);
            if ((t14 & 1) == 0) goto L_1F514E0;
            t15 = UnityEngine.Component.GetComponent<object>(this);
            this.autoRepairComponent = t15;
            IL2CPP_WRITE_BARRIER(x21, t15);
            L_1F514E0:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = MEM64(x21);
                goto L_1F514F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = MEM64(x21);
            L_1F514F4:
            t16 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t16 & 1) == 0) goto L_1F5151C;
            if (MEM64(x21) == 0) {
                x0 = MEM64(x21);
                goto L_1F51560;
            }
            MEM64(MEM64(x21) + 0x18) = MEM64(x20);
            IL2CPP_WRITE_BARRIER((MEM64(x21) + 0x18), MEM64(x20));
            L_1F5151C:
            t17 = Pixelfactor.IP.Engine.UnitComponentHolder.CalculateMaxSpeed(this);
            this.currentMaxSpeedIgnoringDamage = t17;
            Pixelfactor.IP.Engine.UnitComponentHolder.UpdateTurretRanges(this);
            t18 = UnityEngine.Time.get_time();
            this.lastUpdate = t18;
            L_1F5153C:
            return;
            L_1F5155C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F51560:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F5156C;
            L_1F5156C:
            if (x1 != 1) {
                x21 = x0;
                goto L_1F515A8;
            }
            t19 = __cxa_begin_catch(x0);
            t20 = __cxa_end_catch(t19);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t19) == 0) {
                x21 = x0;
                goto L_1F5136C;
            }
            il2cpp_helper_0xAF5570(MEM64(t19));
            x21 = x0;
            L_1F515A8:
            x22 = 0;
            goto L_1F515B4;
            L_1F515B4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x22 != 0) goto L_1F515D4;
            _Unwind_Resume(x21);
            L_1F515D4:
            il2cpp_helper_0xAF5570(x22);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F51918 Offset: 0x1F51918
        public bool RequiresShipName()
        {
            if (this.unit == 0) {
                x0 = this.unit;
                goto L_1F51964;
            }
            t1 = Pixelfactor.IP.Engine.Unit.get_UnitType(this.unit);
            if (t1 != 1) goto L_1F51958;
            if (this.unit == 0) {
                x0 = t1;
                goto L_1F51964;
            }
            if (MEM64(this.unit + 0xE0) == 0) {
                x0 = t1;
                goto L_1F51964;
            }
            x0 = (MEM32(MEM64(this.unit + 0xE0) + 0xA0) == 0 ? 1 : 0);
            goto L_1F5195C;
            L_1F51958:
            x0 = 0;
            L_1F5195C:
            return x0;
            L_1F51964:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F51968 Offset: 0x1F51968
        public AutoRepairUnit get_AutoRepairComponent()
        {
            return this.autoRepairComponent;
        }

        // RVA: 0x1F51970 Offset: 0x1F51970
        public void set_AutoRepairComponent(AutoRepairUnit value)
        {
            this.autoRepairComponent = value;
            IL2CPP_WRITE_BARRIER((this + 0x90), value); // tail call
            return;
        }

        // RVA: 0x1F515E0 Offset: 0x1F515E0
        public void UpdateShipTraderReference()
        {
            t1 = Pixelfactor.IP.Engine.UnitComponentHolder.FindShipTrader(this);
            this.shipTrader = t1;
            IL2CPP_WRITE_BARRIER((this + 0x98), t1); // tail call
            return;
        }

        // RVA: 0x1F51A38 Offset: 0x1F51A38
        public void AddRandomDefaultCargoLoadout(float minRandomQuantityPercentage, float maxRandomQuantityPercentage)
        {
            if ((*(0x3B0AD95) & 1) != 0) {
                f8 = f1;
                f9 = f0;
                x1 = minRandomQuantityPercentage;
                x19 = this;
                x2 = maxRandomQuantityPercentage;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F51A84;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitCargoLoadoutAuto));
            *(0x3B0AD95) = 1;
            f8 = f1;
            f9 = f0;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F51A84:
            t1 = Pixelfactor.IP.Engine.UnitComponentHolder.GetDefaultCargoLoadout(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = t1;
                goto L_1F51AA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = t1;
            L_1F51AA4:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F51B14;
            if (x20 == 0) {
                x0 = t2;
                goto L_1F51B24;
            }
            if (MEM8(MEM64(x20) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.UnitCargoLoadoutAuto) + 0x12C)) goto L_1F51AF0;
            if (MEM64((MEM64(MEM64(x20) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.UnitCargoLoadoutAuto) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.Engine.UnitCargoLoadoutAuto)) goto L_1F51B14;
            L_1F51AF0:
            Pixelfactor.IP.Engine.UnitCargoLoadout.ApplyRandomQuantity(x20, this.unit, 0, x3); // tail call
            return;
            L_1F51B14:
            return;
            L_1F51B24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F51C20 Offset: 0x1F51C20
        public void AddDefaultCargoLoadout()
        {
            if ((*(0x3B0AD96) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F51C60;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitCargoLoadoutAuto));
            *(0x3B0AD96) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F51C60:
            t1 = Pixelfactor.IP.Engine.UnitComponentHolder.GetDefaultCargoLoadout(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = t1;
                goto L_1F51C80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = t1;
            L_1F51C80:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F51CE4;
            if (x20 == 0) {
                x0 = t2;
                goto L_1F51CF0;
            }
            if (MEM8(MEM64(x20) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.UnitCargoLoadoutAuto) + 0x12C)) goto L_1F51CCC;
            if (MEM64((MEM64(MEM64(x20) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.UnitCargoLoadoutAuto) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.Engine.UnitCargoLoadoutAuto)) goto L_1F51CE4;
            L_1F51CCC:
            Pixelfactor.IP.Engine.UnitCargoLoadout.Apply(x20, this.unit); // tail call
            return;
            L_1F51CE4:
            return;
            L_1F51CF0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F51B28 Offset: 0x1F51B28
        public UnitCargoLoadout GetDefaultCargoLoadout()
        {
            if ((*(0x3B0AD97) & 1) != 0) {
                x20 = this;
                goto L_1F51B6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<UnitCargoLoadoutProfile>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<UnitCargoLoadout>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD97) = 1;
            L_1F51B6C:
            if (this.unit == 0) {
                x0 = this.unit;
                goto L_1F51C1C;
            }
            t1 = UnityEngine.Component.GetComponent<object>(this.unit);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t1;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F51BA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F51BA4:
            t2 = UnityEngine.Object.op_Equality(x19, 0);
            if ((t2 & 1) == 0) goto L_1F51C0C;
            if (this.unit == 0) {
                x0 = t2;
                goto L_1F51C1C;
            }
            if (MEM64(this.unit + 0xE0) == 0) {
                x0 = MEM64(this.unit + 0xE0);
                goto L_1F51C1C;
            }
            t3 = UnityEngine.Component.GetComponent<object>(MEM64(this.unit + 0xE0));
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t3;
                goto L_1F51BF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t3;
            L_1F51BF0:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_1F51C0C;
            if (x20 == 0) {
                x0 = t4;
                goto L_1F51C1C;
            }
            x19 = MEM64(x20 + 0x18);
            L_1F51C0C:
            return x19;
            L_1F51C1C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F51CF4 Offset: 0x1F51CF4
        public void InstallDefaultComponents(bool checkForOverride = False)
        {
            if ((*(0x3B0AD98) & 1) != 0) {
                x1 = checkForOverride;
                x19 = this;
                x20 = checkForOverride;
                goto L_1F51D50;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBay>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBay>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBay>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentBay>.GetEnumerator()));
            *(0x3B0AD98) = 1;
            L_1F51D50:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.bays == 0) {
                x0 = this.bays;
                goto L_1F51DD4;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.bays);
            x0 = t1;
            x20 = (checkForOverride & 1);
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentBay>.MoveNext()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentBay>.Dispose()));
            L_1F51D88:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F51DA8;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.InstallBayDefaultComponent(t2, 0, x20);
            goto L_1F51D88;
            L_1F51DA8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1F51DB4:
            t3 = Pixelfactor.IP.Engine.UnitComponentHolder.CalculateMaxSpeed(this);
            this.currentMaxSpeedIgnoringDamage = t3;
            return;
            L_1F51DD4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F51DDC:
            if (x1 != 1) {
                x21 = x0;
                goto L_1F51E10;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) == 0) goto L_1F51DB4;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x21 = x0;
            L_1F51E10:
            x20 = 0;
            goto L_1F51E1C;
            L_1F51E1C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1F51E34;
            _Unwind_Resume(x21);
            L_1F51E34:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F51E40 Offset: 0x1F51E40
        public void InstallBayDefaultComponent(ComponentBay bay, bool checkForOverride = False)
        {
            if ((*(0x3B0AD99) & 1) != 0) {
                x0 = this;
                x1 = bay;
                x19 = bay;
                x2 = checkForOverride;
                x21 = checkForOverride;
                goto L_1F51E80;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<ComponentBayOverride>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD99) = 1;
            L_1F51E80:
            if (bay == 0) goto L_1F51F64;
            if ((checkForOverride & 1) == 0) {
                x20 = MEM64(bay + 0x30);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F51EDC;
            }
            t1 = UnityEngine.Component.GetComponent<object>(bay);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(bay + 0x30);
                x21 = t1;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F51EC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(bay + 0x30);
            x21 = t1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F51EC0:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1F51EDC;
            if (x21 == 0) {
                x0 = t2;
                goto L_1F51F64;
            }
            x20 = MEM64(x21 + 0x18);
            L_1F51EDC:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1F51EEC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1F51EEC:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1F51F10;
            Pixelfactor.IP.Engine.UnitComponents.ComponentBay.InstallComponent(bay, x20);
            L_1F51F10:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(bay + 0x38);
                goto L_1F51F24;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(bay + 0x38);
            L_1F51F24:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_1F51F54;
            if (MEM64(bay + 0x38) == 0) {
                x0 = MEM64(bay + 0x38);
                goto L_1F51F64;
            }
            Pixelfactor.IP.Engine.UnitComponents.ComponentBase.RechargeFull(MEM64(bay + 0x38)); // tail call
            return;
            L_1F51F54:
            return;
            L_1F51F64:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F51F68 Offset: 0x1F51F68
        public void Update()
        {
            if ((*(0x3B0AD9A) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F51F94;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD9A) = 1;
            L_1F51F94:
            if (this.hasInit == 0) goto L_1F51FF4;
            if (this.unit == 0) goto L_1F52000;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.unit + 0xA0);
                goto L_1F51FC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.unit + 0xA0);
            L_1F51FC0:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F51FF4;
            if (this.unit == 0) {
                x0 = t1;
                goto L_1F52000;
            }
            if (MEM8(this.unit + 0x18) == 0) goto L_1F51FF4;
            Pixelfactor.IP.Engine.UnitComponentHolder.Tick(this); // tail call
            return;
            L_1F51FF4:
            return;
            L_1F52000:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F526D4 Offset: 0x1F526D4
        public void InvalidateCombatRating()
        {
            this.cachedCombatRating = -0x40800000;
            return;
        }

        // RVA: 0x1F52004 Offset: 0x1F52004
        public void Tick()
        {
            if ((*(0x3B0AD9B) & 1) != 0) {
                x19 = this;
                goto L_1F52070;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.GetValueOrDefault()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD9B) = 1;
            L_1F52070:
            if (this.lastUpdate != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F52090;
            }
            t1 = UnityEngine.Time.get_time();
            this.lastUpdate = t1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F52090:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F520A0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F520A0:
            if (*(0x3B07B16) != 0) {
                x22 = 0x3b07000;
                goto L_1F520C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x22 = 0x3b07000;
            L_1F520C0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F520D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F520D4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F526D0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F526D0;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) == 0) goto L_1F526D0;
            if (MEM8(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) + 0x24) == 0) goto L_1F52690;
            t2 = UnityEngine.Time.get_time();
            if ((t2 - this.lastUpdate) == 0) goto L_1F52690;
            t3 = UnityEngine.Time.get_time();
            this.lastUpdate = t3;
            if (this.timeOfLastAttack == 0) {
                f8 = (t2 - this.lastUpdate);
                x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x25 = 0x3b06000;
                goto L_1F521BC;
            }
            t4 = Pixelfactor.IP.Engine.UnitComponentHolder.get_AgeOfLastAttack(this);
            if ((t4 & 0xff) == 0) {
                f8 = (t2 - this.lastUpdate);
                x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x25 = 0x3b06000;
                goto L_1F521BC;
            }
            if ((t4 >> 32) <= 0x42f00000) {
                f8 = (t2 - this.lastUpdate);
                x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x25 = 0x3b06000;
                goto L_1F521BC;
            }
            this.timeOfLastAttack = 0;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                f8 = (t2 - this.lastUpdate);
                x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x25 = 0x3b06000;
                goto L_1F5216C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            f8 = (t2 - this.lastUpdate);
            x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x25 = 0x3b06000;
            L_1F5216C:
            if (MEM8(x25 + 0x7FB) != 0) goto L_1F52188;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x25 + 0x7FB) = 1;
            L_1F52188:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_1F5219C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_1F5219C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F526D0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x590) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x590);
                goto L_1F526D0;
            }
            Pixelfactor.IP.Engine.UnitRecentAttacksLog.RemoveAttacksOnUnit(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x590), this.unit);
            L_1F521BC:
            if (this.unit == 0) {
                x0 = this.unit;
                goto L_1F526D0;
            }
            t5 = Pixelfactor.IP.Engine.Unit.get_IsDestroyed(this.unit);
            if ((t5 & 1) != 0) goto L_1F52690;
            if (this.hasInit == 0) goto L_1F52690;
            if (this.constructionState == 0) goto L_1F52214;
            if (this.constructionState == 2) goto L_1F526AC;
            if (this.constructionState != 1) goto L_1F52690;
            Pixelfactor.IP.Engine.UnitComponentHolder.TickConstruction(this, x1); // tail call
            return;
            L_1F52214:
            Pixelfactor.IP.Engine.UnitComponentHolder.UpdateComponents(this, x1);
            if (this.unit == 0) goto L_1F526D0;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.unit + 0xA8);
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1F52244;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.unit + 0xA8);
            x23 = &slot(typeof(UnityEngine.Object));
            L_1F52244:
            t6 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t6 & 1) == 0) goto L_1F523E4;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.cargoTrader;
                goto L_1F5226C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.cargoTrader;
            L_1F5226C:
            t7 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t7 & 1) != 0) goto L_1F522A8;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.shipTrader;
                goto L_1F52294;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.shipTrader;
            L_1F52294:
            t8 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t8 & 1) == 0) goto L_1F523E4;
            L_1F522A8:
            t9 = UnityEngine.Time.get_time();
            if (t9 <= this.nextPositionBroadcast) goto L_1F523E4;
            t10 = UnityEngine.Random.get_value();
            if (t10 >= 0) goto L_1F523E4;
            if (this.unit == 0) {
                x1 = this.unit;
                goto L_1F526D0;
            }
            if (MEM64(this.unit + 0xA8) == 0) {
                x0 = MEM64(this.unit + 0xA8);
                x1 = this.unit;
                goto L_1F526D0;
            }
            t11 = Pixelfactor.IP.Engine.Factions.Faction.ShouldBroadcastUnitPosition(MEM64(this.unit + 0xA8), this.unit);
            if ((t11 & 1) == 0) goto L_1F52358;
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_1F52300;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_1F52300:
            if (MEM8(x25 + 0x7FB) != 0) goto L_1F5231C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x25 + 0x7FB) = 1;
            L_1F5231C:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_1F52330;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_1F52330:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F526D0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x20) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x20);
                goto L_1F526D0;
            }
            Pixelfactor.IP.Engine.Broadcasting.Broadcaster.BroadcastAdvert(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x20), this.unit, 1, 0);
            L_1F52358:
            t12 = UnityEngine.Time.get_time();
            t13 = UnityEngine.Random.get_value();
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                f10 = t13;
                f9 = t12;
                goto L_1F52380;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            f10 = t13;
            f9 = t12;
            L_1F52380:
            if (MEM8(x22 + 0xB16) != 0) goto L_1F5239C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            L_1F5239C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F523B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F523B0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F526D0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F526D0;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) == 0) goto L_1F526D0;
            this.nextPositionBroadcast = (f9 + (f10 * (MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) + 0xE0) * ?)));
            L_1F523E4:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.pilotPerson;
                goto L_1F523F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.pilotPerson;
            L_1F523F8:
            t14 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t14 & 1) == 0) goto L_1F52498;
            if (this.unit == 0) {
                x0 = t14;
                goto L_1F526D0;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(this.unit + 0xD0);
                goto L_1F52428;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(this.unit + 0xD0);
            L_1F52428:
            t15 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t15 & 1) == 0) {
                x0 = t15;
                goto L_1F5244C;
            }
            if (x20 == 0) {
                x0 = t15;
                goto L_1F526D0;
            }
            Pixelfactor.IP.Engine.UnitComponents.TurretComponent.CancelFiring(x20);
            L_1F5244C:
            if (this.pilotPerson == 0) goto L_1F526D0;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(this.pilotPerson + 0x58);
                goto L_1F52468;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(this.pilotPerson + 0x58);
            L_1F52468:
            t16 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t16 & 1) == 0) goto L_1F52498;
            if (this.pilotPerson == 0) {
                x0 = t16;
                goto L_1F526D0;
            }
            if (MEM64(this.pilotPerson + 0x58) == 0) {
                x0 = MEM64(this.pilotPerson + 0x58);
                goto L_1F526D0;
            }
            Pixelfactor.IP.Engine.NpcPilot.Tick(MEM64(this.pilotPerson + 0x58), 0);
            L_1F52498:
            t17 = UnityEngine.Time.get_time();
            if (t17 <= this.nextScanTime) goto L_1F52550;
            t18 = Pixelfactor.IP.Engine.UnitComponentHolder.ShouldPerformScan(this);
            if ((t18 & 1) == 0) goto L_1F52550;
            Pixelfactor.IP.Engine.UnitComponentHolder.PerformScan(this);
            t19 = UnityEngine.Time.get_time();
            if (this.unit == 0) goto L_1F526D0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                f9 = t19;
                x20 = MEM8(this.unit + 0x18);
                goto L_1F524E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            f9 = t19;
            x20 = MEM8(this.unit + 0x18);
            L_1F524E8:
            if (MEM8(x22 + 0xB16) != 0) goto L_1F52504;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            L_1F52504:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F52518;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F52518:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F526D0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F526D0;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x120) == 0) goto L_1F526D0;
            this.nextScanTime = (f9 + MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x120)[(x20 == 0 ? 0x2c : 0x28)]));
            L_1F52550:
            t20 = UnityEngine.Time.get_time();
            if (t20 <= (this.lastTimeDetectionRangeUpdated + ?)) goto L_1F52588;
            if (this.unit == 0) {
                x0 = this.unit;
                goto L_1F526D0;
            }
            Pixelfactor.IP.Engine.Unit.UpdateDetectionRadius(this.unit);
            t21 = UnityEngine.Time.get_time();
            this.lastTimeDetectionRangeUpdated = t21;
            L_1F52588:
            t22 = Pixelfactor.IP.Engine.UnitComponentHolder.get_IsDocked(this);
            if ((t22 & 1) != 0) goto L_1F525C8;
            t23 = Pixelfactor.IP.Engine.UnitComponentHolder.get_IsFullyDecloaked(this);
            if ((t23 & 1) == 0) goto L_1F525C8;
            if (this.autoTurretModule == 0) goto L_1F525B4;
            Pixelfactor.IP.Engine.AutoTurrets.UnitAutoTurretModule.Update(this.autoTurretModule, 0);
            L_1F525B4:
            if (this.pointDefenceTurretModule == 0) goto L_1F525C8;
            Pixelfactor.IP.Engine.AutoTurrets.PointDefenceTurretModule.Update(this.pointDefenceTurretModule, 0);
            L_1F525C8:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.autoRepairComponent;
                goto L_1F525DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.autoRepairComponent;
            L_1F525DC:
            t24 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t24 & 1) == 0) goto L_1F52610;
            t25 = Pixelfactor.IP.Engine.UnitComponentHolder.get_CanAutoRepair(this);
            if ((t25 & 1) == 0) goto L_1F52610;
            if (this.autoRepairComponent == 0) {
                x0 = this.autoRepairComponent;
                goto L_1F526D0;
            }
            Pixelfactor.IP.Engine.AutoRepairUnit.Tick(this.autoRepairComponent, 0);
            L_1F52610:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.FactoryComponent;
                goto L_1F52624;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.FactoryComponent;
            L_1F52624:
            t26 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t26 & 1) == 0) goto L_1F52660;
            if (this.FactoryComponent == 0) {
                x0 = this.FactoryComponent;
                goto L_1F526D0;
            }
            t27 = UnityEngine.Behaviour.get_enabled(this.FactoryComponent);
            if ((t27 & 1) == 0) goto L_1F52660;
            if (this.FactoryComponent == 0) {
                x0 = this.FactoryComponent;
                goto L_1F526D0;
            }
            Pixelfactor.IP.Engine.CargoFactory.UnitCargoFactory.Tick(this.FactoryComponent, 0);
            L_1F52660:
            if (this.IsMobile != 0) goto L_1F52690;
            if (this.ImmobilizeTimeout < 0) goto L_1F52690;
            t28 = UnityEngine.Time.get_time();
            if (t28 <= this.ImmobilizeTimeout) goto L_1F52690;
            this.IsMobile = 1;
            L_1F52690:
            return;
            L_1F526AC:
            Pixelfactor.IP.Engine.UnitComponentHolder.TickDismantling(this, x1); // tail call
            return;
            L_1F526D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F52C1C Offset: 0x1F52C1C
        public bool ShouldPerformScan()
        {
            if ((*(0x3B0AD9C) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F52C48;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD9C) = 1;
            L_1F52C48:
            if (this.unit == 0) goto L_1F52CC8;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.unit + 0xA8);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F52C6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.unit + 0xA8);
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F52C6C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F52CB8;
            if (this.ScanRange <= 0) goto L_1F52CB8;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = this.dockedInHangarBay;
                goto L_1F52CA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = this.dockedInHangarBay;
            L_1F52CA0:
            return UnityEngine.Object.op_Equality(x19, 0); // tail call
            L_1F52CB8:
            return 0;
            L_1F52CC8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F52CCC Offset: 0x1F52CCC
        public void PerformScan()
        {
            if (this.unit == 0) {
                x0 = this.unit;
                goto L_1F52D64;
            }
            if (MEM64(this.unit + 0xA8) == 0) {
                x0 = this.unit;
                goto L_1F52D64;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this.unit) + 0x1B8))(this.unit, MEM64(MEM64(this.unit) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (this.unit == 0) {
                x0 = t1;
                goto L_1F52D64;
            }
            if (MEM64(this.unit + 0xE0) == 0) {
                x0 = MEM64(this.unit + 0xE0);
                goto L_1F52D64;
            }
            t2 = Pixelfactor.IP.Engine.UnitClass.get_ShieldRingRadius(MEM64(this.unit + 0xE0));
            if (MEM64(MEM64(this.unit + 0xA8) + 0xA0) == 0) goto L_1F52D64;
            Pixelfactor.IP.Engine.Factions.FactionIntel.PerformScan(MEM64(MEM64(this.unit + 0xA8) + 0xA0), MEM64(this.unit + 0x20), this.unit, 0, x4); // tail call
            return;
            L_1F52D64:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F52DF8 Offset: 0x1F52DF8
        public void PerformImmediateScan(bool callOnNewUnitScanned)
        {
            if (this.unit == 0) {
                x0 = this.unit;
                x1 = callOnNewUnitScanned;
                goto L_1F52EA0;
            }
            if (MEM64(this.unit + 0xA8) == 0) {
                x0 = this.unit;
                goto L_1F52EA0;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this.unit) + 0x1B8))(this.unit, MEM64(MEM64(this.unit) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (this.unit == 0) {
                x0 = t1;
                goto L_1F52EA0;
            }
            if (MEM64(this.unit + 0xE0) == 0) {
                x0 = MEM64(this.unit + 0xE0);
                goto L_1F52EA0;
            }
            t2 = Pixelfactor.IP.Engine.UnitClass.get_ShieldRingRadius(MEM64(this.unit + 0xE0));
            if (MEM64(MEM64(this.unit + 0xA8) + 0xA0) == 0) goto L_1F52EA0;
            Pixelfactor.IP.Engine.Factions.FactionIntel.PerformScanImmediate(MEM64(MEM64(this.unit + 0xA8) + 0xA0), MEM64(this.unit + 0x20), this.unit, (callOnNewUnitScanned & 1), 0, x5); // tail call
            return;
            L_1F52EA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F52D68 Offset: 0x1F52D68
        public bool get_CanAutoRepair()
        {
            if ((*(0x3B0AD9D) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F52D94;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD9D) = 1;
            L_1F52D94:
            if (this.unit == 0) goto L_1F52DF4;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.unit + 0xA8);
                goto L_1F52DB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.unit + 0xA8);
            L_1F52DB8:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F52DD4;
            x0 = 0;
            goto L_1F52DE8;
            L_1F52DD4:
            if (this.unit == 0) {
                x0 = this.unit;
                goto L_1F52DF4;
            }
            Pixelfactor.IP.Engine.Unit.get_UnitType(this.unit);
            x0 = 1;
            L_1F52DE8:
            return x0;
            L_1F52DF4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F52EA4 Offset: 0x1F52EA4
        public void OnUnitDamagedButNotDestroyed(ref UnitDamageInfo damageInfo, float baseDamage, Unit sourceUnit, Faction sourceFaction, Person ourPilot)
        {
            if ((*(0x3B0AD9E) & 1) != 0) {
                f8 = f0;
                x0 = this;
                x1 = damageInfo;
                x19 = this;
                x2 = baseDamage;
                x20 = sourceUnit;
                x21 = damageInfo;
                x3 = sourceUnit;
                x4 = sourceFaction;
                x5 = ourPilot;
                goto L_1F52F04;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD9E) = 1;
            f8 = f0;
            L_1F52F04:
            this.cachedCombatRating = -0x40800000;
            if (this.unit == 0) goto L_1F532F0;
            if (MEM64(this.unit + 0x20) == 0) {
                x0 = MEM64(this.unit + 0x20);
                goto L_1F532F0;
            }
            t1 = Pixelfactor.IP.Engine.Sector.get_IsActive(MEM64(this.unit + 0x20));
            if ((t1 & 1) == 0) goto L_1F532A4;
            if (this.unit == 0) {
                x0 = t1;
                goto L_1F532F0;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = MEM64(this.unit + 0x70);
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_1F52F4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = MEM64(this.unit + 0x70);
            x24 = &slot(typeof(UnityEngine.Object));
            L_1F52F4C:
            t2 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t2 & 1) == 0) goto L_1F532A4;
            if (this.unit == 0) {
                x0 = t2;
                goto L_1F532F0;
            }
            if (MEM64(this.unit + 0x70) == 0) {
                x0 = t2;
                goto L_1F532F0;
            }
            if (MEM32(MEM64(this.unit + 0x70) + 0x64) >= 0) {
                x25 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F52FB4;
            }
            if (MEM8(damageInfo + 0x10) == 0) {
                x25 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F52FA0;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.PlayShieldsDownAudio(this);
            x25 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            goto L_1F52FB4;
            L_1F52FA0:
            if (MEM32(damageInfo + 0x8) <= 0) goto L_1F52FB4;
            Pixelfactor.IP.Engine.UnitComponentHolder.PlayShieldHitAudio(this);
            L_1F52FB4:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x22 = this.unit;
                goto L_1F52FC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x22 = this.unit;
            L_1F52FC8:
            if (*(0x3B067FB) != 0) {
                x27 = 0x3b06000;
                goto L_1F52FE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x27 = 0x3b06000;
            L_1F52FE8:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_1F52FFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_1F52FFC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F532F0;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_HudCamera(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t3 == 0) {
                x0 = t3;
                goto L_1F532F0;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x23 = MEM64(t3 + 0x40);
                goto L_1F5302C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x23 = MEM64(t3 + 0x40);
            L_1F5302C:
            t4 = UnityEngine.Object.op_Equality(x22, x23);
            if ((t4 & 1) == 0) goto L_1F53228;
            if (MEM32(damageInfo + 0x8) <= 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x26 = 0x3b07000;
                goto L_1F530B4;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x26 = 0x3b07000;
                goto L_1F53068;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            x26 = 0x3b07000;
            L_1F53068:
            if (MEM8(x26 + 0xB16) != 0) goto L_1F53084;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x26 + 0xB16) = 1;
            L_1F53084:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1F53098;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1F53098:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F532F0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) == 0) goto L_1F532F0;
            if (MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) + 0x1E) != 0) goto L_1F5311C;
            L_1F530B4:
            if (MEM32(damageInfo + 0xC) <= 0) goto L_1F53228;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1F530D0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1F530D0:
            if (MEM8(x26 + 0xB16) != 0) goto L_1F530EC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x26 + 0xB16) = 1;
            L_1F530EC:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1F53100;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1F53100:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F532F0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) == 0) goto L_1F532F0;
            if (MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x40) + 0x1F) == 0) goto L_1F53228;
            L_1F5311C:
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_1F5312C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_1F5312C:
            if (MEM8(x27 + 0x7FB) != 0) goto L_1F53148;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x27 + 0x7FB) = 1;
            L_1F53148:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_1F5315C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_1F5315C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F532F0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x358) == 0) goto L_1F532F0;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x23 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x358) + 0x20);
                goto L_1F53184;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x23 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x358) + 0x20);
            L_1F53184:
            if (MEM8(x26 + 0xB16) != 0) goto L_1F531A0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x26 + 0xB16) = 1;
            L_1F531A0:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1F531B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1F531B4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F532F0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F532F0;
            if (MEM8(x26 + 0xB16) != 0) {
                f9 = MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x3E8);
                goto L_1F531E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x22);
            MEM8(x26 + 0xB16) = 1;
            f9 = MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x3E8);
            x0 = MEM64(x22);
            L_1F531E8:
            if (MEM32(x0 + 0xE0) != 0) goto L_1F531F8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x22);
            L_1F531F8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F532F0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F532F0;
            if (x23 == 0) goto L_1F532F0;
            Pixelfactor.IP.ShakeModule.StartShake(x23, 0, x2);
            L_1F53228:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = this.pilotPerson;
                goto L_1F5323C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = this.pilotPerson;
            L_1F5323C:
            t5 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t5 & 1) == 0) goto L_1F532A4;
            if (MEM8(damageInfo + 0x10) == 0) goto L_1F532C0;
            if (this.engine == 0) {
                x0 = t5;
                goto L_1F532F0;
            }
            if (MEM64(this.engine + 0x2B8) == 0) {
                x0 = t5;
                goto L_1F532F0;
            }
            if (this.pilotPerson == 0) {
                x0 = this.pilotPerson;
                goto L_1F532F0;
            }
            Pixelfactor.IP.Engine.Person.RaiseDialogEventRandomly(this.pilotPerson, MEM64(MEM64(this.engine + 0x2B8) + 0xA8), 0, 0, 0); // tail call
            return;
            L_1F532A4:
            return;
            L_1F532C0:
            Pixelfactor.IP.Engine.UnitComponentHolder.RaiseAttackedDialogEvents(this, (MEM32(damageInfo + 0x8) > 0 ? 1 : 0), sourceUnit); // tail call
            return;
            L_1F532F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F536AC Offset: 0x1F536AC
        public void OnAboutToBeDestroyed(Unit sourceUnit)
        {
            if ((*(0x3B0AD9F) & 1) != 0) {
                x0 = this;
                x1 = sourceUnit;
                x19 = this;
                x20 = sourceUnit;
                goto L_1F536F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0AD9F) = 1;
            L_1F536F8:
            if (this.unit == 0) goto L_1F53920;
            if (MEM8(this.unit + 0x18) == 0) {
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F53888;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F53720;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F53720:
            t1 = UnityEngine.Object.op_Inequality(sourceUnit, 0);
            if ((t1 & 1) == 0) goto L_1F53888;
            if (sourceUnit == 0) {
                x0 = t1;
                goto L_1F53920;
            }
            if (MEM8(sourceUnit + 0x18) == 0) goto L_1F53888;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x21 = this.unit;
                goto L_1F5375C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x21 = this.unit;
            L_1F5375C:
            t2 = Pixelfactor.IP.Engine.UnitExtensions.IsStationOrShip(x21);
            if ((t2 & 1) == 0) goto L_1F53888;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1F53778;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1F53778:
            t3 = UnityEngine.Object.op_Inequality(sourceUnit, this);
            if ((t3 & 1) == 0) goto L_1F53888;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(sourceUnit + 0x88);
                goto L_1F537A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(sourceUnit + 0x88);
            L_1F537A0:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) goto L_1F53888;
            if (MEM64(sourceUnit + 0x88) == 0) {
                x0 = t4;
                goto L_1F53920;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(MEM64(sourceUnit + 0x88) + 0x140);
                goto L_1F537D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(MEM64(sourceUnit + 0x88) + 0x140);
            L_1F537D0:
            t5 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t5 & 1) == 0) goto L_1F53888;
            t6 = Pixelfactor.IP.Engine.Unit.IsHostileTo(sourceUnit, this.unit);
            if ((t6 & 1) == 0) goto L_1F53888;
            if (MEM64(sourceUnit + 0x88) == 0) {
                x0 = t6;
                goto L_1F53920;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = MEM64(MEM64(sourceUnit + 0x88) + 0x140);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F5381C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = MEM64(MEM64(sourceUnit + 0x88) + 0x140);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F5381C:
            if (*(0x3B067FB) != 0) goto L_1F5383C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F5383C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F53850;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F53850:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F53920;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2B8) == 0) goto L_1F53920;
            if (x20 == 0) goto L_1F53920;
            Pixelfactor.IP.Engine.Person.RaiseDialogEventRandomly(x20, MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2B8) + 0x58), 0, 0, 0);
            L_1F53888:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.pilotPerson;
                goto L_1F5389C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.pilotPerson;
            L_1F5389C:
            t7 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t7 & 1) == 0) goto L_1F53910;
            if (this.pilotPerson == 0) {
                x0 = this.pilotPerson;
                goto L_1F53920;
            }
            t8 = Pixelfactor.IP.Engine.Person.get_Sector(this.pilotPerson);
            if (t8 == 0) {
                x0 = t8;
                goto L_1F53920;
            }
            t9 = Pixelfactor.IP.Engine.Sector.get_IsActive(t8);
            if ((t9 & 1) == 0) goto L_1F53910;
            if (this.engine == 0) {
                x0 = t9;
                goto L_1F53920;
            }
            if (MEM64(this.engine + 0x2B8) == 0) {
                x0 = t9;
                goto L_1F53920;
            }
            if (this.pilotPerson == 0) {
                x0 = this.pilotPerson;
                goto L_1F53920;
            }
            Pixelfactor.IP.Engine.Person.RaiseDialogEventRandomly(this.pilotPerson, MEM64(MEM64(this.engine + 0x2B8) + 0x50), 0, 0, 0); // tail call
            return;
            L_1F53910:
            return;
            L_1F53920:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F53478 Offset: 0x1F53478
        private void RaiseAttackedDialogEvents(bool shieldDamage, Faction sourceFaction)
        {
            if ((*(0x3B0ADA0) & 1) != 0) {
                x1 = shieldDamage;
                x19 = this;
                x2 = sourceFaction;
                x20 = sourceFaction;
                x21 = shieldDamage;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1F534B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ADA0) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1F534B8:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = this.pilotPerson;
                goto L_1F534CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = this.pilotPerson;
            L_1F534CC:
            t1 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t1 & 1) == 0) goto L_1F535A8;
            if (this.pilotPerson == 0) {
                x0 = t1;
                goto L_1F536A8;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = MEM64(this.pilotPerson + 0x88);
                goto L_1F534FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = MEM64(this.pilotPerson + 0x88);
            L_1F534FC:
            t2 = UnityEngine.Object.op_Inequality(x22, sourceFaction);
            if ((t2 & 1) == 0) goto L_1F535A8;
            if (this.pilotPerson == 0) {
                x0 = t2;
                goto L_1F536A8;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = MEM64(this.pilotPerson + 0x88);
                goto L_1F5352C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = MEM64(this.pilotPerson + 0x88);
            L_1F5352C:
            t3 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F53584;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1F53550;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1F53550:
            t4 = UnityEngine.Object.op_Inequality(sourceFaction, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1F53584;
            }
            if (this.pilotPerson == 0) {
                x0 = t4;
                goto L_1F536A8;
            }
            if (MEM64(this.pilotPerson + 0x88) == 0) {
                x0 = MEM64(this.pilotPerson + 0x88);
                goto L_1F536A8;
            }
            t5 = Pixelfactor.IP.Engine.Factions.Faction.IsHostileTo(MEM64(this.pilotPerson + 0x88), sourceFaction);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1F535E4;
            }
            x0 = t5;
            L_1F53584:
            if (this.engine == 0) goto L_1F536A8;
            if (MEM64(this.engine + 0x2B8) == 0) goto L_1F536A8;
            if ((shieldDamage & 1) == 0) {
                x0 = this.pilotPerson;
                x8 = MEM64(this.engine + 0x2B8);
                goto L_1F535B8;
            }
            if (this.pilotPerson == 0) {
                x0 = this.pilotPerson;
                goto L_1F536A8;
            }
            goto L_1F535C0;
            L_1F535A8:
            return;
            L_1F535B8:
            if (x0 == 0) goto L_1F536A8;
            L_1F535C0:
            L_1F535C4:
            Pixelfactor.IP.Engine.Person.RaiseDialogEventRandomly(x0, MEM64(x8 + 0x68), 0, 0, 0); // tail call
            return;
            L_1F535E4:
            if (this.pilotPerson == 0) goto L_1F536A8;
            if (MEM64(this.pilotPerson + 0x88) == 0) {
                x0 = MEM64(this.pilotPerson + 0x88);
                goto L_1F536A8;
            }
            t6 = Pixelfactor.IP.Engine.Factions.Faction.IsAlliedTo(MEM64(this.pilotPerson + 0x88), sourceFaction);
            if ((t6 & 1) == 0) {
                x0 = t6;
                x8 = this.pilotPerson;
                goto L_1F5362C;
            }
            if (this.engine == 0) {
                x0 = t6;
                goto L_1F536A8;
            }
            if (MEM64(this.engine + 0x2B8) == 0) {
                x0 = t6;
                goto L_1F536A8;
            }
            if (this.pilotPerson == 0) {
                x0 = t6;
                goto L_1F536A8;
            }
            goto L_1F535C4;
            L_1F5362C:
            if (x8 == 0) goto L_1F536A8;
            if (MEM64(x8 + 0x88) == 0) {
                x0 = MEM64(x8 + 0x88);
                goto L_1F536A8;
            }
            t7 = Pixelfactor.IP.Engine.Factions.Faction.GetOpinion(MEM64(x8 + 0x88), sourceFaction);
            if (t7 >= 0) {
                f0 = t7;
                goto L_1F53670;
            }
            if (this.engine == 0) goto L_1F536A8;
            if (MEM64(this.engine + 0x2B8) == 0) goto L_1F536A8;
            if (this.pilotPerson == 0) {
                x0 = this.pilotPerson;
                goto L_1F536A8;
            }
            goto L_1F535C0;
            L_1F53670:
            if (this.engine == 0) goto L_1F536A8;
            if (MEM64(this.engine + 0x2B8) == 0) goto L_1F536A8;
            if (f0 <= ?) {
                x0 = this.pilotPerson;
                x8 = MEM64(this.engine + 0x2B8);
                goto L_1F5369C;
            }
            if (this.pilotPerson == 0) {
                x0 = this.pilotPerson;
                goto L_1F536A8;
            }
            goto L_1F535C0;
            L_1F5369C:
            if (x0 == 0) goto L_1F536A8;
            goto L_1F535C0;
            L_1F536A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F53924 Offset: 0x1F53924
        public void CleanupUnit()
        {
            if ((*(0x3B0ADA1) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F53958;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0ADA1) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F53958:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F53968;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F53968:
            if (*(0x3B067FB) != 0) goto L_1F53988;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F53988:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F5399C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F5399C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F539EC;
            }
            Pixelfactor.IP.Engine.EngineASX.DestroyJobsAtUnit(MEM64(MEM64(x0 + 0xB8) + 0x10), this.unit);
            Pixelfactor.IP.Engine.UnitComponentHolder.RemoveSectorControlIfApplicable(this);
            Pixelfactor.IP.Engine.UnitComponentHolder.DestroyCrew(this);
            Pixelfactor.IP.Engine.UnitComponentHolder.SetDockedInHangarBay(this, 0, 0);
            Pixelfactor.IP.Engine.UnitComponentHolder.UndockAllDockedUnits(this);
            Pixelfactor.IP.Engine.UnitComponentHolder.RemoveShipNameIndex(this); // tail call
            return;
            L_1F539EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F539F0 Offset: 0x1F539F0
        public void RemoveSectorControlIfApplicable()
        {
            if ((*(0x3B0ADA2) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F53A1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ADA2) = 1;
            L_1F53A1C:
            if (this.unit == 0) goto L_1F53A9C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.unit + 0x20);
                goto L_1F53A40;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.unit + 0x20);
            L_1F53A40:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F53A90;
            if (this.unit == 0) {
                x0 = t1;
                goto L_1F53A9C;
            }
            if (MEM64(this.unit + 0xE0) == 0) {
                x0 = t1;
                goto L_1F53A9C;
            }
            if (MEM32(MEM64(this.unit + 0xE0) + 0x38) != 0x400) goto L_1F53A90;
            if (MEM64(this.unit + 0x20) == 0) {
                x0 = MEM64(this.unit + 0x20);
                goto L_1F53A9C;
            }
            Pixelfactor.IP.Engine.Sector.ChangeControllingFaction(MEM64(this.unit + 0x20), 0, 1); // tail call
            return;
            L_1F53A90:
            return;
            L_1F53A9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F53DA4 Offset: 0x1F53DA4
        public float GetCapacitorNormalized()
        {
            if ((*(0x3B0ADA3) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F53DD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ADA3) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F53DD8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.Capacitor;
                goto L_1F53DEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.Capacitor;
            L_1F53DEC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1F53E18;
            }
            if (this.Capacitor == 0) {
                x0 = this.Capacitor;
                goto L_1F53E28;
            }
            return Pixelfactor.IP.Engine.UnitComponents.CapacitorComponent.get_ChargeNormalized(this.Capacitor); // tail call
            L_1F53E18:
            return x0;
            L_1F53E28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F53E2C Offset: 0x1F53E2C
        public int GetCargoCountOf(CargoClass cargoClass)
        {
            if ((*(0x3B0ADA4) & 1) != 0) {
                x1 = cargoClass;
                x19 = cargoClass;
                x20 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F53E68;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ADA4) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F53E68:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = this.cargoBayComponent;
                goto L_1F53E7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = this.cargoBayComponent;
            L_1F53E7C:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_1F53EB0;
            if (this.cargoBayComponent == 0) {
                x0 = this.cargoBayComponent;
                goto L_1F53EC4;
            }
            return Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.GetCountOf(this.cargoBayComponent, cargoClass); // tail call
            L_1F53EB0:
            return 0;
            L_1F53EC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F53EC8 Offset: 0x1F53EC8
        public bool get_ShouldRechargeComponents()
        {
            return (this.constructionState == 0 ? 1 : 0);
        }

        // RVA: 0x1F53EE8 Offset: 0x1F53EE8
        public void FullyRechargeComponents()
        {
            if ((*(0x3B0ADA5) & 1) != 0) {
                x19 = this;
                goto L_1F53F20;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentBase>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentBase>.get_Item()));
            *(0x3B0ADA5) = 1;
            L_1F53F20:
            if (this.unitComponents == 0) {
                x0 = this.unitComponents;
                goto L_1F53F64;
            }
            x0 = this.unitComponents;
            x20 = 0;
            x21 = &slot(methodof(System.Collections.Generic.List<ComponentBase>.get_Item()));
            L_1F53F34:
            if (x20 >= MEM32(x0 + 0x18)) goto L_1F53F68;
            t1 = System.Collections.Generic.List<object>.get_Item(x0, x20);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F53F64;
            }
            Pixelfactor.IP.Engine.UnitComponents.ComponentBase.RechargeFull(t1);
            if (this.unitComponents != 0) {
                x0 = this.unitComponents;
                x20 = (x20 + 1);
                goto L_1F53F34;
            }
            x0 = this.unitComponents;
            L_1F53F64:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F53F68:
            return;
        }

        // RVA: 0x1F528EC Offset: 0x1F528EC
        public void UpdateComponents(float elapsedTime)
        {
            if ((*(0x3B0ADA6) & 1) != 0) {
                f8 = f0;
                x1 = elapsedTime;
                x19 = this;
                goto L_1F52988;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentBase>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TurretComponent>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ADA6) = 1;
            f8 = f0;
            L_1F52988:
            local_38 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_18 = 0;
            local_20 = 0;
            if (f8 == 0) goto L_1F52B14;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.CloakComponent;
                goto L_1F529B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.CloakComponent;
            L_1F529B8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F529E0;
            if (x20 == 0) {
                x0 = t1;
                goto L_1F52B38;
            }
            Pixelfactor.IP.Engine.UnitComponents.CloakComponent.UpdateCloak(x20, 0);
            L_1F529E0:
            if (this.anyComponentRequiresRecharge == 0) goto L_1F52A98;
            if (this.unitComponents == 0) {
                x0 = this.unitComponents;
                goto L_1F52B38;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(this.unitComponents);
            local_30 = local_0;
            local_40 = local_10;
            x0 = t2;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.Dispose()));
            x22 = 0;
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.MoveNext()));
            L_1F52A28:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x30));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F52A84;
            }
            if (x20 == 0) {
                x0 = t3;
                goto L_1F52B30;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x1A8))(x20, MEM64(MEM64(x20) + 0x1B0), x2, x3, x4, x5, x6, x7);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1F52A28;
            }
            if (MEM8(x20 + 0x48) == 0) {
                x0 = t4;
                x22 = 1;
                goto L_1F52A28;
            }
            if (MEM8(x20 + 0x20) == 0) {
                x0 = t4;
                x22 = 1;
                goto L_1F52A28;
            }
            Pixelfactor.IP.Engine.UnitComponents.ComponentBase.RechargeTick(x20, 0);
            x22 = 1;
            goto L_1F52A28;
            L_1F52A84:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            L_1F52A90:
            this.anyComponentRequiresRecharge = (x22 & 1);
            L_1F52A98:
            if (this.hasAutoFireTurrets == 0) goto L_1F52B14;
            if (this.Turrets == 0) {
                x0 = this.Turrets;
                goto L_1F52B38;
            }
            t5 = System.Collections.Generic.List<object>.GetEnumerator(this.Turrets);
            x0 = t5;
            x19 = &slot(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.MoveNext()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.Dispose()));
            L_1F52ACC:
            t6 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x18));
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_1F52B08;
            }
            if (0 == 0) {
                x0 = t6;
                goto L_1F52B2C;
            }
            if (*(0x58) == 0) {
                x0 = t6;
                goto L_1F52ACC;
            }
            if (*(0x48) == 0) {
                x0 = t6;
                goto L_1F52ACC;
            }
            Pixelfactor.IP.Engine.UnitComponents.TurretComponent.UpdateAutoFire(0, 0);
            goto L_1F52ACC;
            L_1F52B08:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x18));
            L_1F52B14:
            return;
            L_1F52B2C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F52B30:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            x23 = x21;
            L_1F52B38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F52B60;
            L_1F52B60:
            if (x1 != 1) {
                x20 = x0;
                goto L_1F52B94;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            if (MEM64(t7) == 0) goto L_1F52A90;
            il2cpp_helper_0xAF5570(MEM64(t7));
            x20 = x0;
            L_1F52B94:
            x21 = 0;
            goto L_1F52BA0;
            L_1F52BA0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            if (x21 == 0) goto L_1F52C08;
            il2cpp_helper_0xAF5570(x21);
            if (x1 != 1) {
                x20 = x0;
                goto L_1F52BEC;
            }
            t9 = __cxa_begin_catch(x0);
            t10 = __cxa_end_catch(t9);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x18));
            if (MEM64(t9) == 0) goto L_1F52B14;
            il2cpp_helper_0xAF5570(MEM64(t9));
            x20 = x0;
            L_1F52BEC:
            x19 = 0;
            goto L_1F52BF8;
            L_1F52BF8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x18));
            if (x19 != 0) goto L_1F52C10;
            L_1F52C08:
            _Unwind_Resume(x20);
            L_1F52C10:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F53F74 Offset: 0x1F53F74
        public bool GetIfAnyComponentNeedsRecharge()
        {
            if ((*(0x3B0ADA7) & 1) != 0) {
                x19 = this;
                goto L_1F53FC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentBase>.GetEnumerator()));
            *(0x3B0ADA7) = 1;
            L_1F53FC8:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.unitComponents == 0) {
                x0 = this.unitComponents;
                goto L_1F54064;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.unitComponents);
            x0 = t1;
            x19 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.Dispose()));
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.MoveNext()));
            L_1F53FFC:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F54030;
            }
            if (0 == 0) {
                x0 = 0;
                goto L_1F54060;
            }
            t3 = INDIRECT_CALL(MEM64(*(0x0) + 0x1A8))(0, MEM64(*(0x0) + 0x1B0), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F53FFC;
            }
            x0 = t3;
            x20 = 1;
            x21 = 4;
            goto L_1F54038;
            L_1F54030:
            x20 = 0;
            x21 = 5;
            L_1F54038:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1F54044:
            return ((x21 == 4 ? 1 : 0) & x20);
            L_1F54060:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F54064:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F54070;
            L_1F54070:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F540AC;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) != 0) {
                x20 = MEM64(t4);
                goto L_1F540B4;
            }
            x20 = MEM64(t4);
            x21 = 0;
            goto L_1F54044;
            L_1F540AC:
            x20 = 0;
            goto L_1F540C0;
            L_1F540B4:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_1F540C0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1F540E0;
            _Unwind_Resume(x19);
            L_1F540E0:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F540EC Offset: 0x1F540EC
        public void RegisterComponentBay(ComponentBay bay)
        {
            if ((*(0x3B0ADA8) & 1) != 0) {
                x1 = bay;
                x19 = bay;
                x20 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F54140;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentBay>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentBay>.Contains()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ADA8) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F54140:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1F54150;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1F54150:
            t1 = UnityEngine.Object.op_Equality(bay, 0);
            if ((t1 & 1) != 0) goto L_1F54218;
            if (this.bays == 0) {
                x0 = this.bays;
                goto L_1F54214;
            }
            t2 = System.Collections.Generic.List<object>.Contains(this.bays, bay);
            if ((t2 & 1) == 0) goto L_1F54194;
            return;
            L_1F54194:
            if (this.bays == 0) {
                x0 = this.bays;
                goto L_1F54214;
            }
            MEM32(this.bays + 0x1C) = (MEM32(this.bays + 0x1C) + 1);
            if (MEM64(this.bays + 0x10) == 0) {
                x0 = this.bays;
                goto L_1F54214;
            }
            if (MEM64(this.bays + 0x18) >= MEM32(MEM64(this.bays + 0x10) + 0x18)) {
                x9 = methodof(System.Collections.Generic.List<ComponentBay>.Add());
                goto L_1F541F4;
            }
            MEM32(this.bays + 0x18) = (MEM64(this.bays + 0x18) + 1);
            MEM64((MEM64(this.bays + 0x10) + MEM64(this.bays + 0x18)) + 0x20) = bay;
            IL2CPP_WRITE_BARRIER(((MEM64(this.bays + 0x10) + MEM64(this.bays + 0x18)) + 0x20), bay); // tail call
            return;
            L_1F541F4:
            System.Collections.Generic.List<object>.AddWithResize(((MEM64(this.bays + 0x10) + MEM64(this.bays + 0x18)) + 0x20), bay); // tail call
            return;
            L_1F54214:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F54218:
            il2cpp_helper_0xB0E95C(typeof(System.NullReferenceException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("bay" /* string literal */);
            System.NullReferenceException.ctor(x0, x0);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.Engine.UnitComponentHolder.RegisterComponentBay()));
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x1F54264 Offset: 0x1F54264
        public void DeregisterComponentBay(ComponentBay bay)
        {
            if ((*(0x3B0ADA9) & 1) != 0) {
                x1 = bay;
                x19 = bay;
                x20 = this;
                goto L_1F542A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentBay>.Contains()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentBay>.Remove()));
            *(0x3B0ADA9) = 1;
            L_1F542A0:
            if (this.bays == 0) {
                x0 = this.bays;
                goto L_1F542F0;
            }
            t1 = System.Collections.Generic.List<object>.Contains(this.bays, bay);
            if ((t1 & 1) == 0) goto L_1F542E4;
            if (this.bays == 0) {
                x0 = this.bays;
                goto L_1F542F0;
            }
            return System.Collections.Generic.List<object>.Remove(this.bays, bay); // tail call
            L_1F542E4:
            return;
            L_1F542F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F542F4 Offset: 0x1F542F4
        public void RegisterComponent(ComponentBase component)
        {
            if ((*(0x3B0ADAA) & 1) != 0) {
                x1 = component;
                x19 = component;
                x20 = this;
                x21 = 0x3b0a000;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F54364;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentBase>.Contains()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentBase>.Insert()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentBase>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentBase>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ADAA) = 1;
            x21 = 0x3b0a000;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F54364:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1F54374;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1F54374:
            t1 = UnityEngine.Object.op_Equality(component, 0);
            if ((t1 & 1) != 0) goto L_1F5445C;
            if (this.unitComponents == 0) {
                x0 = this.unitComponents;
                goto L_1F54430;
            }
            t2 = System.Collections.Generic.List<object>.Contains(this.unitComponents, component);
            if ((t2 & 1) == 0) goto L_1F543BC;
            return;
            L_1F543BC:
            if (this.unitComponents == 0) {
                x0 = this.unitComponents;
                goto L_1F54430;
            }
            x0 = this.unitComponents;
            x21 = 0;
            x23 = &slot(methodof(System.Collections.Generic.List<ComponentBase>.Insert()));
            x24 = &slot(methodof(System.Collections.Generic.List<ComponentBase>.get_Item()));
            L_1F543D8:
            if (x21 >= MEM32(x0 + 0x18)) goto L_1F5443C;
            if (component == 0) goto L_1F54430;
            t3 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.GetRechargePriority(component);
            if (this.unitComponents == 0) {
                x0 = t3;
                goto L_1F54430;
            }
            t4 = System.Collections.Generic.List<object>.get_Item(this.unitComponents, x21);
            if (t4 == 0) {
                x0 = t4;
                goto L_1F54430;
            }
            t5 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.GetRechargePriority(t4);
            if (t3 >= t5) goto L_1F54434;
            if (this.unitComponents != 0) {
                x0 = this.unitComponents;
                x21 = (x21 + 1);
                goto L_1F543D8;
            }
            x0 = this.unitComponents;
            x21 = (x21 + 1);
            L_1F54430:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F54434:
            if (this.unitComponents == 0) {
                x0 = this.unitComponents;
                goto L_1F54430;
            }
            L_1F5443C:
            System.Collections.Generic.List<object>.Insert(this.unitComponents, x21, component); // tail call
            return;
            L_1F5445C:
            il2cpp_helper_0xB0E95C(typeof(System.NullReferenceException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("component" /* string literal */);
            System.NullReferenceException.ctor(x0, x0);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.Engine.UnitComponentHolder.RegisterComponent()));
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x1F544A8 Offset: 0x1F544A8
        public void DeregisterComponent(ComponentBase component)
        {
            if ((*(0x3B0ADAB) & 1) != 0) {
                x1 = component;
                x19 = component;
                x20 = this;
                goto L_1F544E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentBase>.Contains()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentBase>.Remove()));
            *(0x3B0ADAB) = 1;
            L_1F544E4:
            if (this.unitComponents == 0) {
                x0 = this.unitComponents;
                goto L_1F54534;
            }
            t1 = System.Collections.Generic.List<object>.Contains(this.unitComponents, component);
            if ((t1 & 1) == 0) goto L_1F54528;
            if (this.unitComponents == 0) {
                x0 = this.unitComponents;
                goto L_1F54534;
            }
            return System.Collections.Generic.List<object>.Remove(this.unitComponents, component); // tail call
            L_1F54528:
            return;
            L_1F54534:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F54538 Offset: 0x1F54538
        public void DecreaseComponentRechargePriority(ComponentBase component)
        {
            if ((*(0x3B0ADAC) & 1) != 0) {
                x1 = component;
                x19 = component;
                x20 = this;
                goto L_1F54590;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentBase>.IndexOf()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentBase>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentBase>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentBase>.set_Item()));
            *(0x3B0ADAC) = 1;
            L_1F54590:
            if (this.unitComponents == 0) {
                x0 = this.unitComponents;
                goto L_1F54648;
            }
            if (MEM32(this.unitComponents + 0x18) < 2) goto L_1F54638;
            t1 = System.Collections.Generic.List<object>.IndexOf(this.unitComponents, component);
            if (this.unitComponents == 0) {
                x0 = t1;
                goto L_1F54648;
            }
            if (t1 >= (MEM32(this.unitComponents + 0x18) - 1)) goto L_1F54638;
            t2 = System.Collections.Generic.List<object>.get_Item(this.unitComponents, (t1 + 1));
            if (this.unitComponents == 0) {
                x0 = t2;
                goto L_1F54648;
            }
            System.Collections.Generic.List<object>.set_Item(this.unitComponents, t1, t2);
            if (this.unitComponents == 0) {
                x0 = this.unitComponents;
                goto L_1F54648;
            }
            System.Collections.Generic.List<object>.set_Item(this.unitComponents, (t1 + 1), component); // tail call
            return;
            L_1F54638:
            return;
            L_1F54648:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F5464C Offset: 0x1F5464C
        public void IncreaseComponentRechargePriority(ComponentBase component)
        {
            if ((*(0x3B0ADAD) & 1) != 0) {
                x1 = component;
                x19 = component;
                x20 = this;
                goto L_1F546A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentBase>.IndexOf()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentBase>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentBase>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentBase>.set_Item()));
            *(0x3B0ADAD) = 1;
            L_1F546A4:
            if (this.unitComponents == 0) {
                x0 = this.unitComponents;
                goto L_1F54750;
            }
            if (MEM32(this.unitComponents + 0x18) < 2) goto L_1F54740;
            t1 = System.Collections.Generic.List<object>.IndexOf(this.unitComponents, component);
            if (t1 < 2) goto L_1F54740;
            if (this.unitComponents == 0) {
                x0 = this.unitComponents;
                goto L_1F54750;
            }
            t2 = System.Collections.Generic.List<object>.get_Item(this.unitComponents, (t1 - 1));
            if (this.unitComponents == 0) {
                x0 = t2;
                goto L_1F54750;
            }
            System.Collections.Generic.List<object>.set_Item(this.unitComponents, t1, t2);
            if (this.unitComponents == 0) {
                x0 = this.unitComponents;
                goto L_1F54750;
            }
            System.Collections.Generic.List<object>.set_Item(this.unitComponents, (t1 - 1), component); // tail call
            return;
            L_1F54740:
            return;
            L_1F54750:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F54754 Offset: 0x1F54754
        public int CountComponentsOfType(ComponentType componentType)
        {
            if ((*(0x3B0ADAE) & 1) != 0) {
                x1 = componentType;
                x19 = this;
                x20 = componentType;
                goto L_1F547B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentBase>.GetEnumerator()));
            *(0x3B0ADAE) = 1;
            L_1F547B0:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.unitComponents == 0) {
                x0 = this.unitComponents;
                goto L_1F54884;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.unitComponents);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x19 = 0;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.MoveNext()));
            L_1F547F8:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F54850;
            }
            if (local_18 == 0) {
                x0 = local_18;
                goto L_1F54878;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(local_18) + 0x178))(local_18, MEM64(MEM64(local_18) + 0x180), x2, x3, x4, x5, x6, x7);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F5487C;
            }
            if (MEM64(t3 + 0x48) == 0) {
                x0 = MEM64(t3 + 0x48);
                goto L_1F54874;
            }
            t4 = UnityEngine.Object.GetInstanceID(MEM64(t3 + 0x48));
            if (componentType == 0) {
                x0 = t4;
                goto L_1F54880;
            }
            t5 = UnityEngine.Object.GetInstanceID(componentType);
            x0 = t5;
            x19 = (t4 == t5 ? (x19 + 1) : x19);
            goto L_1F547F8;
            L_1F54850:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1F5485C:
            return x19;
            L_1F54874:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F54878:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F5487C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F54880:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F54884:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            x19 = 0;
            x20 = x0;
            goto L_1F548B0;
            L_1F548B0:
            if (x1 != 1) goto L_1F548E0;
            t6 = __cxa_begin_catch(x20);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t6) == 0) goto L_1F5485C;
            il2cpp_helper_0xAF5570(MEM64(t6));
            L_1F548E0:
            x21 = 0;
            goto L_1F548EC;
            L_1F548EC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_1F54904;
            _Unwind_Resume(x20);
            L_1F54904:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F54910 Offset: 0x1F54910
        public bool SupportsAdditionalComponentOfType(ComponentType componentType)
        {
            t1 = Pixelfactor.IP.Engine.UnitComponentHolder.CountComponentsOfType(this, componentType);
            if (componentType == 0) {
                x0 = t1;
                goto L_1F5494C;
            }
            if ((t1 + 1) >= MEM32(componentType + 0x38)) {
                x19 = componentType;
                x8 = (t1 + 1);
                goto L_1F54938;
            }
            x0 = 0;
            goto L_1F54944;
            L_1F54938:
            x0 = (x8 <= MEM32(componentType + 0x34) ? 1 : 0);
            L_1F54944:
            return x0;
            L_1F5494C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F54950 Offset: 0x1F54950
        public bool VerifyHasRequiredComponents()
        {
            if ((*(0x3B0ADAF) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F549E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentType>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentType>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentType>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentType>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(object[]));
            IL2CPP_RUNTIME_CLASS_INIT("{0}: unit does not have required count of component type \"{1}\". Current Count: {2}, Min: {3}, Max: {4}" /* string literal */);
            *(0x3B0ADAF) = 1;
            L_1F549E4:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.engine == 0) goto L_1F54C54;
            if (MEM64(this.engine + 0x3C8) == 0) {
                x0 = MEM64(this.engine + 0x3C8);
                goto L_1F54C54;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.engine + 0x3C8));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentType>.Dispose()));
            x24 = 1;
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentType>.MoveNext()));
            x26 = &slot(typeof(object[]));
            x27 = &slot(typeof(int));
            x28 = &slot("{0}: unit does not have required count of component type \"{1}\". Current Count: {2}, Min: {3}, Max: {4}" /* string literal */);
            L_1F54A54:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F54C20;
            }
            t3 = Pixelfactor.IP.Engine.UnitComponentHolder.CountComponentsOfType(this, x21);
            if (x21 == 0) {
                x0 = t3;
                goto L_1F54C50;
            }
            if (t3 < MEM32(x21 + 0x38)) {
                x22 = t3;
                goto L_1F54A94;
            }
            if (t3 <= MEM32(x21 + 0x34)) {
                x0 = t3;
                goto L_1F54A54;
            }
            x22 = t3;
            L_1F54A94:
            il2cpp_helper_0xB0E9F0(MEM64(x26));
            if (x0 == 0) goto L_1F54C64;
            il2cpp_helper_0xB0EA84(this);
            if (x0 == 0) goto L_1F54C68;
            if (MEM32(x0 + 0x18) == 0) goto L_1F54C74;
            MEM64(x0 + 0x20) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), this);
            il2cpp_helper_0xB0EA84(x21);
            if (x0 == 0) goto L_1F54C78;
            if (MEM32(x0 + 0x18) <= 1) goto L_1F54C58;
            MEM64(x0 + 0x28) = x21;
            IL2CPP_WRITE_BARRIER((x0 + 0x28), x21);
            local_8 = x22;
            il2cpp_helper_0xB0EA88(MEM64(x27));
            if (x0 == 0) {
                x20 = x0;
                x22 = x0;
                goto L_1F54B30;
            }
            il2cpp_helper_0xB0EA84(x0);
            if (x0 == 0) goto L_1F54CA0;
            x20 = x0;
            x22 = x0;
            L_1F54B30:
            if (MEM32(x20 + 0x18) <= 2) goto L_1F54C5C;
            MEM64(x20 + 0x30) = x22;
            IL2CPP_WRITE_BARRIER((x20 + 0x30), x22);
            local_4 = MEM32(x21 + 0x38);
            il2cpp_helper_0xB0EA88(MEM64(x27));
            if (x0 == 0) {
                x22 = x0;
                goto L_1F54B7C;
            }
            il2cpp_helper_0xB0EA84(x0);
            if (x0 == 0) goto L_1F54C94;
            x22 = x0;
            L_1F54B7C:
            if (MEM32(x20 + 0x18) <= 3) goto L_1F54C84;
            MEM64(x20 + 0x38) = x22;
            IL2CPP_WRITE_BARRIER((x20 + 0x38), x22);
            local_0 = MEM32(x21 + 0x34);
            il2cpp_helper_0xB0EA88(MEM64(x27));
            if (x0 == 0) {
                x21 = x0;
                goto L_1F54BC8;
            }
            il2cpp_helper_0xB0EA84(x0);
            if (x0 == 0) goto L_1F54C88;
            x21 = x0;
            L_1F54BC8:
            if (MEM32(x20 + 0x18) <= 4) goto L_1F54C60;
            MEM64(x20 + 0x40) = x21;
            IL2CPP_WRITE_BARRIER((x20 + 0x40), x21);
            t4 = System.String.Format(MEM64(x28), x20);
            if (MEM32(local_b0 + 0xE0) != 0) {
                x20 = t4;
                goto L_1F54C08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            x20 = t4;
            L_1F54C08:
            UnityEngine.Debug.LogWarning(x20, this);
            x24 = 0;
            goto L_1F54A54;
            L_1F54C20:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1F54C2C:
            return (x24 & 1);
            L_1F54C50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F54C54:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F54C58:
            il2cpp_helper_0xB0EBC8(x0);
            L_1F54C5C:
            il2cpp_helper_0xB0EBC8(x0);
            L_1F54C60:
            il2cpp_helper_0xB0EBC8(x0);
            L_1F54C64:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F54C68:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
            L_1F54C74:
            il2cpp_helper_0xB0EBC8(x0);
            L_1F54C78:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
            L_1F54C84:
            il2cpp_helper_0xB0EBC8(x0);
            L_1F54C88:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
            L_1F54C94:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
            L_1F54CA0:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
            goto L_1F54CE4;
            L_1F54CE4:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F54D1C;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t5) == 0) goto L_1F54C2C;
            il2cpp_helper_0xAF5570(MEM64(t5));
            x19 = x0;
            L_1F54D1C:
            x20 = 0;
            goto L_1F54D28;
            L_1F54D28:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1F54D40;
            _Unwind_Resume(x19);
            L_1F54D40:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F54D4C Offset: 0x1F54D4C
        public float ReduceDamageFromArmour(ComponentDamageSettings settings, float hullArmourRating, float hullDamageNormalized, float damage)
        {
            if (settings == 0) {
                x0 = this;
                x1 = settings;
                x2 = hullArmourRating;
                x3 = hullDamageNormalized;
                x4 = damage;
                goto L_1F54DC4;
            }
            t1 = Pixelfactor.Maths.RandomFloatWithPower(0, settings, hullArmourRating);
            return x0;
            L_1F54DC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F54DC8 Offset: 0x1F54DC8
        public void ApplyHullDamageToComponents(float baseDamage, float hullHealthBeforeDamage)
        {
            if ((*(0x3B0ADB0) & 1) != 0) {
                f8 = f1;
                f9 = f0;
                x1 = baseDamage;
                x19 = this;
                x2 = hullHealthBeforeDamage;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F54E3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentBase>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentBase>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponentHolder));
            *(0x3B0ADB0) = 1;
            f8 = f1;
            f9 = f0;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F54E3C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F54E4C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F54E4C:
            if (*(0x3B07B16) != 0) goto L_1F54E6C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F54E6C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F54E80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F54E80:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F5504C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F5504C;
            if (this.unitComponents == 0) goto L_1F5504C;
            if (MEM32(this.unitComponents + 0x18) == 0) goto L_1F5502C;
            if (this.unit == 0) goto L_1F5504C;
            if (MEM64(this.unit + 0xE0) == 0) goto L_1F5504C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitComponentHolder) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xD0);
                x21 = MEM32(MEM64(this.unit + 0xE0) + 0x9C);
                goto L_1F54ED4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitComponentHolder));
            x20 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xD0);
            x21 = MEM32(MEM64(this.unit + 0xE0) + 0x9C);
            L_1F54ED4:
            t1 = Pixelfactor.IP.Engine.UnitComponentHolder.GetArmourRating(x21);
            if (x20 == 0) goto L_1F5504C;
            t2 = Pixelfactor.Maths.RandomFloatWithPower(0, x1, x2);
            if (this.unit == 0) goto L_1F5504C;
            if (MEM64(this.unit + 0x90) == 0) goto L_1F5504C;
            t3 = Pixelfactor.IP.Engine.UnitComponentHolder.ReduceDamageFromArmour(x0, x20, x2, x3, x4);
            if (t3 <= 0) goto L_1F5502C;
            f10 = *(0x2B42998);
            f11 = 0;
            f12 = ?;
            f13 = ?;
            f8 = t3;
            f9 = ?;
            x22 = &slot(methodof(System.Collections.Generic.List<ComponentBase>.get_Item()));
            x23 = -1;
            L_1F54F58:
            if ((x23 + 1) >= MEM32(x20 + 0x34)) goto L_1F5502C;
            if (this.unitComponents == 0) goto L_1F5504C;
            t4 = UnityEngine.Random.Range(0, MEM32(this.unitComponents + 0x18));
            t5 = System.Collections.Generic.List<object>.get_Item(this.unitComponents, t4);
            if (t5 == 0) {
                x0 = t5;
                goto L_1F5504C;
            }
            t6 = INDIRECT_CALL(MEM64(MEM64(t5) + 0x178))(t5, MEM64(MEM64(t5) + 0x180), x2, x3, x4, x5, x6, x7);
            if (t6 == 0) {
                x0 = t6;
                goto L_1F5504C;
            }
            if (MEM64(t6 + 0x48) == 0) {
                x0 = t6;
                goto L_1F5504C;
            }
            if (MEM8(MEM64(t6 + 0x48) + 0x19) == 0) {
                x0 = t6;
                x23 = (x23 + 1);
                goto L_1F55024;
            }
            t7 = Pixelfactor.Maths.RandomFloatWithPower(0, x1, x2);
            t8 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_HealthNormalized(t5);
            if ((f9 - t8) <= f12) {
                f14 = (f8 * (t7 >= 0 ? min(t7, f9) : f11));
                x21 = t5;
                x23 = (x23 + 1);
                goto L_1F55014;
            }
            f14 = (f8 * (t7 >= 0 ? min(t7, f9) : f11));
            x21 = t5;
            x23 = (x23 + 1);
            L_1F55014:
            Pixelfactor.IP.Engine.UnitComponents.ComponentBase.ApplyDamage(x21, 0);
            f8 = (f8 - f14);
            L_1F55024:
            if (f8 > 0) goto L_1F54F58;
            L_1F5502C:
            return;
            L_1F5504C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F550A4 Offset: 0x1F550A4
        internal void OnFactionChanged(Faction oldFaction)
        {
            if ((*(0x3B0ADB1) & 1) != 0) {
                x0 = this;
                x1 = oldFaction;
                x19 = this;
                goto L_1F550D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ADB1) = 1;
            L_1F550D0:
            if (this.constructionState != 2) goto L_1F5511C;
            if (this.unit == 0) goto L_1F55128;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.unit + 0xA8);
                goto L_1F55100;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.unit + 0xA8);
            L_1F55100:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F5511C;
            this.constructionProgress = 0x3f800000;
            L_1F5511C:
            return;
            L_1F55128:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F5512C Offset: 0x1F5512C
        private void CancelDismantle()
        {
            this.constructionProgress = 0x3f800000;
            return;
        }

        // RVA: 0x1F55050 Offset: 0x1F55050
        private static float GetArmourRating(ShipHullType hullType)
        {
            if (hullType > 8) {
                x0 = hullType;
                goto L_1F55074;
            }
            if ((hullType - 1) >= 8) goto L_1F5509C;
            return hullType;
            L_1F55074:
            return hullType;
            L_1F5509C:
            return hullType;
        }

        // RVA: 0x1F55154 Offset: 0x1F55154
        public void DamageShields(float baseDamage, int shieldIndex, ShieldDamageType shieldDamageType, ref UnitDamageInfo damageInfo, ref float remainingDamage)
        {
            if (shieldIndex == 0) {
                f8 = f0;
                x1 = baseDamage;
                x19 = shieldDamageType;
                x2 = shieldIndex;
                x20 = damageInfo;
                x21 = this;
                x22 = baseDamage;
                x3 = shieldDamageType;
                x4 = damageInfo;
                x5 = remainingDamage;
                goto L_1F55228;
            }
            if (shieldIndex == 3) {
                f8 = f0;
                x0 = this;
                goto L_1F552A0;
            }
            if (shieldIndex != 2) goto L_1F55368;
            if (this.ShieldComponent == 0) {
                x0 = this.ShieldComponent;
                goto L_1F55384;
            }
            MEM32(shieldDamageType + 0x8) = (MEM32(this.ShieldComponent + 0x70) > f0 ? f0 : MEM32(this.ShieldComponent + 0x70));
            if (MEM32(damageInfo) >= MEM32(this.ShieldComponent + 0x70)) {
                x0 = this.ShieldComponent;
                goto L_1F55350;
            }
            f8 = (MEM32(this.ShieldComponent + 0x70) > f0 ? f0 : MEM32(this.ShieldComponent + 0x70));
            f9 = (MEM32(damageInfo) / ?);
            x0 = this.ShieldComponent;
            x22 = 0;
            L_1F551C4:
            t1 = Pixelfactor.IP.Engine.UnitComponents.ShieldComponent.GetShieldPoints(x0, x22);
            if (MEM8(shieldDamageType + 0x10) != 0) {
                f10 = (f8 < 0 ? f8 : (t1 < 0 ? t1 : f9));
                goto L_1F551F4;
            }
            MEM8(shieldDamageType + 0x10) = ((f8 < 0 ? f8 : (t1 < 0 ? t1 : f9)) >= t1 ? 1 : 0);
            f10 = (f8 < 0 ? f8 : (t1 < 0 ? t1 : f9));
            L_1F551F4:
            if (this.ShieldComponent == 0) {
                x0 = this.ShieldComponent;
                goto L_1F55384;
            }
            Pixelfactor.IP.Engine.UnitComponents.ShieldComponent.ChangeShieldPoints(this.ShieldComponent, x22, 0);
            if (x22 == 5) goto L_1F55358;
            if (this.ShieldComponent != 0) {
                f8 = (f8 - f10);
                x0 = this.ShieldComponent;
                x22 = (x22 + 1);
                goto L_1F551C4;
            }
            x0 = this.ShieldComponent;
            goto L_1F55384;
            L_1F55228:
            if (((x22 >> 31) & 1) != 0) goto L_1F55368;
            if (this.ShieldComponent == 0) {
                x0 = this.ShieldComponent;
                goto L_1F55384;
            }
            t2 = Pixelfactor.IP.Engine.UnitComponents.ShieldComponent.GetShieldPoints(this.ShieldComponent, x22);
            if (t2 <= 0) goto L_1F55368;
            MEM32(shieldDamageType + 0x8) = (t2 > f8 ? f8 : t2);
            MEM32(damageInfo) = (MEM32(damageInfo) - (t2 > f8 ? f8 : t2));
            if (this.ShieldComponent == 0) {
                x0 = this.ShieldComponent;
                goto L_1F55384;
            }
            Pixelfactor.IP.Engine.UnitComponents.ShieldComponent.ChangeShieldPoints(this.ShieldComponent, x22, 0);
            if (this.ShieldComponent == 0) {
                x0 = this.ShieldComponent;
                goto L_1F55384;
            }
            t3 = Pixelfactor.IP.Engine.UnitComponents.ShieldComponent.IsShieldDepleted(this.ShieldComponent, x22);
            if ((t3 & 1) == 0) goto L_1F55368;
            MEM8(shieldDamageType + 0x10) = 1;
            goto L_1F55368;
            L_1F552A0:
            if (((x22 >> 31) & 1) != 0) goto L_1F55368;
            f10 = ?;
            f9 = ?;
            x24 = -1;
            x25 = 1;
            L_1F552B4:
            t4 = Pixelfactor.Maths.WrapValue((x22 + x24), 0, 6);
            if (this.ShieldComponent == 0) {
                x0 = t4;
                goto L_1F55384;
            }
            t5 = Pixelfactor.IP.Engine.UnitComponents.ShieldComponent.GetShieldPoints(this.ShieldComponent, t4);
            if (t5 <= 0) goto L_1F55340;
            MEM32(shieldDamageType + 0x8) = ((((t4 == x22 ? f10 : f9) * f8) < 0 ? ((t4 == x22 ? f10 : f9) * f8) : t5) + MEM32(shieldDamageType + 0x8));
            if (this.ShieldComponent == 0) {
                x0 = this.ShieldComponent;
                goto L_1F55384;
            }
            Pixelfactor.IP.Engine.UnitComponents.ShieldComponent.ChangeShieldPoints(this.ShieldComponent, t4, 0);
            if (this.ShieldComponent == 0) {
                x0 = this.ShieldComponent;
                goto L_1F55384;
            }
            t6 = Pixelfactor.IP.Engine.UnitComponents.ShieldComponent.IsShieldDepleted(this.ShieldComponent, t4);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_1F55340;
            }
            MEM8(shieldDamageType + 0x10) = x25;
            x0 = t6;
            L_1F55340:
            if ((x24 + 1) != 2) {
                x24 = (x24 + 1);
                goto L_1F552B4;
            }
            goto L_1F55358;
            L_1F55350:
            Pixelfactor.IP.Engine.UnitComponents.ShieldComponent.DepleteAllShields(x0);
            L_1F55358:
            MEM32(damageInfo) = (MEM32(damageInfo) - MEM32(shieldDamageType + 0x8));
            L_1F55368:
            return;
            L_1F55384:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F5539C Offset: 0x1F5539C
        public string GetEditorName(Unit editorUnit)
        {
            if ((*(0x3B0ADB2) & 1) != 0) {
                x0 = this;
                x1 = editorUnit;
                x19 = editorUnit;
                goto L_1F55408;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitType));
            IL2CPP_RUNTIME_CLASS_INIT("{0}_{1}_{2}" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("{0}_No_class" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Abandoned" /* string literal */);
            *(0x3B0ADB2) = 1;
            L_1F55408:
            if (editorUnit == 0) goto L_1F55538;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(editorUnit + 0xA8);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F55428;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(editorUnit + 0xA8);
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F55428:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F55454;
            if (MEM64(editorUnit + 0xA8) == 0) {
                x0 = MEM64(editorUnit + 0xA8);
                goto L_1F55538;
            }
            t2 = Pixelfactor.IP.Engine.Factions.Faction.GetShortNameElseLong(MEM64(editorUnit + 0xA8));
            x20 = t2;
            goto L_1F55460;
            L_1F55454:
            x20 = "Abandoned" /* string literal */;
            L_1F55460:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = MEM64(editorUnit + 0xE0);
                goto L_1F55474;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = MEM64(editorUnit + 0xE0);
            L_1F55474:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_1F554A0;
            if (MEM64(editorUnit + 0xE0) == 0) {
                x0 = MEM64(editorUnit + 0xE0);
                goto L_1F55538;
            }
            t4 = Pixelfactor.IP.Engine.UnitClass.GetClassAndSeriesName(MEM64(editorUnit + 0xE0), 1);
            x0 = t4;
            goto L_1F554E4;
            L_1F554A0:
            t5 = Pixelfactor.IP.Engine.Unit.get_UnitType(editorUnit);
            local_c = t5;
            il2cpp_helper_0xB0EA88(typeof(Pixelfactor.IP.Engine.UnitType));
            t6 = System.String.Format("{0}_No_class" /* string literal */, x0);
            x0 = t6;
            L_1F554E4:
            local_8 = MEM32(editorUnit + 0xD8);
            il2cpp_helper_0xB0EA88(typeof(int));
            t7 = System.String.Format("{0}_{1}_{2}" /* string literal */, x0, x0, x20);
            return t7;
            L_1F55538:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F517BC Offset: 0x1F517BC
        public void UpdateMaxSpeed()
        {
            t1 = Pixelfactor.IP.Engine.UnitComponentHolder.CalculateMaxSpeed(this);
            this.currentMaxSpeedIgnoringDamage = t1;
            return;
        }

        // RVA: 0x1F5553C Offset: 0x1F5553C
        public float CalculateMaxSpeed()
        {
            if ((*(0x3B0ADB3) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F55570;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ADB3) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F55570:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.EngineComponent;
                goto L_1F55584;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.EngineComponent;
            L_1F55584:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1F555F0;
            }
            if (this.unit == 0) {
                x0 = t1;
                goto L_1F5562C;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this.unit + 0xC0);
                goto L_1F555B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this.unit + 0xC0);
            L_1F555B4:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if (this.EngineComponent == 0) {
                x0 = t2;
                goto L_1F5562C;
            }
            if ((t2 & 1) == 0) {
                x0 = MEM64(this.EngineComponent + 0x50);
                goto L_1F55600;
            }
            if (MEM64(this.EngineComponent + 0x50) == 0) {
                x0 = MEM64(this.EngineComponent + 0x50);
                goto L_1F5562C;
            }
            return Pixelfactor.IP.Engine.UnitComponents.UnitEngineClass.CalculateMaxSpeed(MEM64(this.EngineComponent + 0x50), x20); // tail call
            L_1F555F0:
            return x0;
            L_1F55600:
            if (this.unit == 0) goto L_1F5562C;
            if (MEM64(this.unit + 0xE0) == 0) goto L_1F5562C;
            if (x0 == 0) goto L_1F5562C;
            return Pixelfactor.IP.Engine.UnitComponents.UnitEngineClass.CalculateMaxSpeed(x0, 0, x2); // tail call
            L_1F5562C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F55388 Offset: 0x1F55388
        public int WrapShieldIndex(int index)
        {
            return Pixelfactor.Maths.WrapValue(index, 0, 6); // tail call
        }

        // RVA: 0x1F55630 Offset: 0x1F55630
        public void SetComponentsEnabled(bool enabled)
        {
            if ((*(0x3B0ADB4) & 1) != 0) {
                x1 = enabled;
                x19 = this;
                x21 = enabled;
                goto L_1F55670;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentBase>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentBase>.get_Item()));
            *(0x3B0ADB4) = 1;
            L_1F55670:
            if (this.unitComponents == 0) {
                x0 = this.unitComponents;
                goto L_1F556C8;
            }
            x0 = this.unitComponents;
            x20 = 0;
            x21 = (enabled & 1);
            x22 = &slot(methodof(System.Collections.Generic.List<ComponentBase>.get_Item()));
            L_1F55688:
            if (x20 >= MEM32(x0 + 0x18)) goto L_1F556CC;
            t1 = System.Collections.Generic.List<object>.get_Item(x0, x20);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F556C8;
            }
            t2 = UnityEngine.Component.get_gameObject(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_1F556C8;
            }
            UnityEngine.GameObject.SetActive(t2, x21);
            if (this.unitComponents != 0) {
                x0 = this.unitComponents;
                x20 = (x20 + 1);
                goto L_1F55688;
            }
            x0 = this.unitComponents;
            L_1F556C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F556CC:
            return;
        }

        // RVA: 0x1F533C8 Offset: 0x1F533C8
        public void PlayShieldHitAudio()
        {
            if ((*(0x3B0ADB5) & 1) != 0) {
                x19 = &slot(typeof(UnityEngine.Object));
                x20 = this;
                goto L_1F533FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ADB5) = 1;
            x19 = &slot(typeof(UnityEngine.Object));
            L_1F533FC:
            t1 = Pixelfactor.IP.Engine.UnitComponentHolder.GetShieldHitAudio(this);
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x19 = t1;
                goto L_1F5341C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x19 = t1;
            L_1F5341C:
            t2 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t2 & 1) == 0) goto L_1F53468;
            t3 = UnityEngine.Component.get_transform(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F53474;
            }
            t4 = UnityEngine.Transform.get_position(t3);
            if (this.engine == 0) {
                x0 = t4;
                goto L_1F53474;
            }
            return Pixelfactor.IP.Engine.EngineASX.PlayPooledAudioSource(this.engine, x19, 0); // tail call
            L_1F53468:
            return;
            L_1F53474:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F532F4 Offset: 0x1F532F4
        public void PlayShieldsDownAudio()
        {
            if ((*(0x3B0ADB6) & 1) != 0) {
                x19 = this;
                goto L_1F53320;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ADB6) = 1;
            L_1F53320:
            t1 = UnityEngine.Time.get_time();
            if (t1 <= (this.lastTimePlayedShieldSound + *(0x2ADDD84))) goto L_1F533B8;
            t2 = Pixelfactor.IP.Engine.UnitComponentHolder.GetShieldDownAudio(this);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t2;
                goto L_1F53368;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t2;
            L_1F53368:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1F533B8;
            t4 = UnityEngine.Component.get_transform(this);
            if (t4 == 0) {
                x0 = t4;
                goto L_1F533C4;
            }
            t5 = UnityEngine.Transform.get_position(t4);
            if (this.engine == 0) {
                x0 = t5;
                goto L_1F533C4;
            }
            Pixelfactor.IP.Engine.EngineASX.PlayPooledAudioSource(this.engine, x20, 0);
            t6 = UnityEngine.Time.get_time();
            this.lastTimePlayedShieldSound = t6;
            L_1F533B8:
            return;
            L_1F533C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F55804 Offset: 0x1F55804
        public void PlayShieldsUpAudio()
        {
            if ((*(0x3B0ADB7) & 1) != 0) {
                x19 = this;
                goto L_1F55830;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ADB7) = 1;
            L_1F55830:
            t1 = UnityEngine.Time.get_time();
            if (t1 <= (this.lastTimePlayedShieldSound + *(0x2ADDD84))) goto L_1F558C8;
            t2 = Pixelfactor.IP.Engine.UnitComponentHolder.GetShieldUpAudio(this);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t2;
                goto L_1F55878;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t2;
            L_1F55878:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1F558C8;
            t4 = UnityEngine.Component.get_transform(this);
            if (t4 == 0) {
                x0 = t4;
                goto L_1F558D4;
            }
            t5 = UnityEngine.Transform.get_position(t4);
            if (this.engine == 0) {
                x0 = t5;
                goto L_1F558D4;
            }
            Pixelfactor.IP.Engine.EngineASX.PlayPooledAudioSource(this.engine, x20, 0);
            t6 = UnityEngine.Time.get_time();
            this.lastTimePlayedShieldSound = t6;
            L_1F558C8:
            return;
            L_1F558D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F5596C Offset: 0x1F5596C
        public int GetCurrentComponentsMoneyValue(bool ignoreDamage)
        {
            if ((*(0x3B0ADB8) & 1) != 0) {
                x1 = ignoreDamage;
                x19 = this;
                x20 = ignoreDamage;
                goto L_1F559C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentBase>.GetEnumerator()));
            *(0x3B0ADB8) = 1;
            L_1F559C8:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.unitComponents == 0) {
                x0 = this.unitComponents;
                goto L_1F55A8C;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.unitComponents);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x19 = 0;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.MoveNext()));
            L_1F55A10:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F55A5C;
            }
            if ((ignoreDamage & 1) == 0) {
                x0 = local_18;
                goto L_1F55A48;
            }
            if (local_18 == 0) {
                x0 = local_18;
                goto L_1F55A84;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(local_18) + 0x178))(local_18, MEM64(MEM64(local_18) + 0x180), x2, x3, x4, x5, x6, x7);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F55A88;
            }
            t4 = Pixelfactor.IP.Engine.UnitComponents.ComponentClass.GetActualCost(t3);
            x0 = t4;
            goto L_1F55A54;
            L_1F55A48:
            if (x0 == 0) goto L_1F55A80;
            t5 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.CalculateMoneyValue(x0);
            x0 = t5;
            L_1F55A54:
            x19 = (x0 + x19);
            goto L_1F55A10;
            L_1F55A5C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1F55A68:
            return x19;
            L_1F55A80:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F55A84:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F55A88:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F55A8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F55AA8;
            L_1F55AA8:
            if (x1 != 1) {
                x20 = x0;
                goto L_1F55AE4;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t6) == 0) goto L_1F55A68;
            il2cpp_helper_0xAF5570(MEM64(t6));
            x20 = x0;
            L_1F55AE4:
            x21 = 0;
            goto L_1F55AF0;
            L_1F55AF0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_1F55B10;
            _Unwind_Resume(x20);
            L_1F55B10:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F55B1C Offset: 0x1F55B1C
        public void Kill(Faction attackerFaction, KillData killData)
        {
            if ((*(0x3B0ADB9) & 1) != 0) {
                x1 = attackerFaction;
                x19 = this;
                x2 = killData;
                x20 = killData;
                x21 = attackerFaction;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F55B5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ADB9) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F55B5C:
            t1 = Pixelfactor.IP.Engine.UnitComponentHolder.get_PilotNpc(this);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x22 = t1;
                goto L_1F55B7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x22 = t1;
            L_1F55B7C:
            t2 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t2 & 1) == 0) goto L_1F55BA8;
            t3 = Pixelfactor.IP.Engine.UnitComponentHolder.get_PilotNpc(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F55BE8;
            }
            Pixelfactor.IP.Engine.NpcPilot.set_CurrentUnit(t3, 0);
            L_1F55BA8:
            Pixelfactor.IP.Engine.UnitComponentHolder.KillCrew(this, attackerFaction, killData);
            Pixelfactor.IP.Engine.UnitComponentHolder.KillDockedShips(this, killData);
            Pixelfactor.IP.Engine.UnitComponentHolder.set_EngineThrottle(this, x1);
            Pixelfactor.IP.Engine.UnitComponentHolder.SetComponentsEnabled(this, 0); // tail call
            return;
            L_1F55BE8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F4F6E4 Offset: 0x1F4F6E4
        public void OnUnitChangedScene(Sector oldScene)
        {
            if ((*(0x3B0ADBA) & 1) != 0) {
                x1 = oldScene;
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F4F718;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ADBA) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F4F718:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.hangarComponent;
                goto L_1F4F72C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.hangarComponent;
            L_1F4F72C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F4F754;
            if (this.hangarComponent == 0) {
                x0 = this.hangarComponent;
                goto L_1F4F760;
            }
            Pixelfactor.IP.Engine.UnitHangar.UpdateDockedUnitsScene(this.hangarComponent); // tail call
            return;
            L_1F4F754:
            return;
            L_1F4F760:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F56390 Offset: 0x1F56390
        public void Immobilize(float duration)
        {
            this.IsMobile = 0;
            t1 = UnityEngine.Time.get_time();
            this.ImmobilizeTimeout = (t1 + f0);
            return;
        }

        // RVA: 0x1F563C0 Offset: 0x1F563C0
        public void NotifyCollisionDamage(float forceOfImpact)
        {
            if (this.engine == 0) {
                x0 = this.engine;
                x1 = forceOfImpact;
                goto L_1F5648C;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(this.engine);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F5648C;
            }
            if (MEM64(t1 + 0xA0) == 0) {
                x0 = t1;
                goto L_1F5648C;
            }
            if (MEM8(MEM64(t1 + 0xA0) + 0x46) == 0) {
                f8 = f0;
                x19 = this;
                goto L_1F56414;
            }
            t2 = Pixelfactor.IP.Engine.UnitComponentHolder.get_IsFullyDecloaked(this);
            if ((t2 & 1) != 0) {
                f8 = f0;
                goto L_1F56414;
            }
            if (this.CloakComponent == 0) {
                x0 = this.CloakComponent;
                goto L_1F5648C;
            }
            Pixelfactor.IP.Engine.UnitComponents.CloakComponent.set_State(this.CloakComponent, 3);
            f8 = f0;
            L_1F56414:
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1F5648C;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(this.engine);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F5648C;
            }
            if (this.engine == 0) {
                x0 = t3;
                goto L_1F5648C;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(this.engine);
            if (t4 == 0) {
                x0 = t4;
                goto L_1F5648C;
            }
            if ((MEM32(t3 + 0x558) * f8) <= MEM32(t4 + 0x55C)) {
                f8 = (MEM32(t3 + 0x558) * f8);
                goto L_1F5646C;
            }
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1F5648C;
            }
            t5 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(this.engine);
            if (t5 == 0) {
                x0 = t5;
                goto L_1F5648C;
            }
            f8 = MEM32(t5 + 0x55C);
            L_1F5646C:
            this.IsMobile = 0;
            t6 = UnityEngine.Time.get_time();
            this.ImmobilizeTimeout = (f8 + t6);
            return;
            L_1F5648C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F56490 Offset: 0x1F56490
        public void RemovePilotControl()
        {
            if ((*(0x3B0ADBB) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F564C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ADBB) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F564C4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.EngineComponent;
                goto L_1F564D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.EngineComponent;
            L_1F564D8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1F56500;
            }
            if (this.EngineComponent == 0) {
                x0 = this.EngineComponent;
                goto L_1F565A0;
            }
            Pixelfactor.IP.Engine.UnitComponents.UnitEngineComponent.set_EngineThrottle(this.EngineComponent, 0);
            L_1F56500:
            if (this.unit == 0) goto L_1F565A0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this.unit + 0x70);
                goto L_1F5651C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this.unit + 0x70);
            L_1F5651C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F56594;
            if (this.unit == 0) {
                x0 = t2;
                goto L_1F565A0;
            }
            if (MEM64(this.unit + 0x70) == 0) {
                x0 = t2;
                goto L_1F565A0;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this.unit + 0x70) + 0xC8);
                goto L_1F56554;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(this.unit + 0x70) + 0xC8);
            L_1F56554:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1F56594;
            if (this.unit == 0) {
                x0 = t3;
                goto L_1F565A0;
            }
            if (MEM64(this.unit + 0x70) == 0) {
                x0 = t3;
                goto L_1F565A0;
            }
            if (MEM64(MEM64(this.unit + 0x70) + 0xC8) == 0) {
                x0 = MEM64(MEM64(this.unit + 0x70) + 0xC8);
                goto L_1F565A0;
            }
            Pixelfactor.IP.Engine.ActiveUnitShip.set_DesiredTurn(MEM64(MEM64(this.unit + 0x70) + 0xC8), 0); // tail call
            return;
            L_1F56594:
            return;
            L_1F565A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F565A4 Offset: 0x1F565A4
        public bool TryDockInHangar(UnitHangar hangar)
        {
            if ((*(0x3B0ADBC) & 1) != 0) {
                x1 = hangar;
                x19 = this;
                x20 = hangar;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F565E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ADBC) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F565E0:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1F565F0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1F565F0:
            t1 = UnityEngine.Object.op_Inequality(hangar, 0);
            if ((t1 & 1) == 0) goto L_1F566BC;
            if (this.unit == 0) {
                x0 = this.unit;
                goto L_1F566D4;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_IsDestroyed(this.unit);
            if ((t2 & 1) != 0) goto L_1F566BC;
            if (hangar == 0) {
                x0 = t2;
                goto L_1F566D4;
            }
            if (MEM64(hangar + 0x18) == 0) {
                x0 = MEM64(hangar + 0x18);
                goto L_1F566D4;
            }
            t3 = Pixelfactor.IP.Engine.UnitComponentHolder.get_IsDockable(MEM64(hangar + 0x18));
            if ((t3 & 1) == 0) goto L_1F566BC;
            t4 = Pixelfactor.IP.Engine.UnitComponentHolder.get_DockedInHangar(this);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = t4;
                goto L_1F5664C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = t4;
            L_1F5664C:
            t5 = UnityEngine.Object.op_Equality(x21, hangar);
            if ((t5 & 1) == 0) goto L_1F56668;
            x21 = 1;
            goto L_1F566C0;
            L_1F56668:
            t6 = Pixelfactor.IP.Engine.UnitHangar.GetBestUnoccupiedBay(hangar, this, MEM64(hangar + 0x28));
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t6;
                goto L_1F56690;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t6;
            L_1F56690:
            t7 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t7 & 1) == 0) goto L_1F566BC;
            Pixelfactor.IP.Engine.UnitComponentHolder.SetDockedInHangarBay(this, x20, 1);
            x21 = 1;
            goto L_1F566C0;
            L_1F566BC:
            x21 = 0;
            L_1F566C0:
            return x21;
            L_1F566D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F5676C Offset: 0x1F5676C
        public bool TryDockInUnit(Unit unit)
        {
            if ((*(0x3B0ADBD) & 1) != 0) {
                x1 = unit;
                x19 = this;
                x20 = unit;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F567CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT("Attemping to dock at null target" /* string literal */);
            *(0x3B0ADBD) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F567CC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F567DC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F567DC:
            t1 = UnityEngine.Object.op_Inequality(unit, 0);
            if ((t1 & 1) == 0) goto L_1F56854;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) goto L_1F56808;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_1F56808:
            t2 = Pixelfactor.IP.Engine.UnitExtensions.GetHangar(unit);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t2;
                goto L_1F56828;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t2;
            L_1F56828:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1F56854;
            return Pixelfactor.IP.Engine.UnitComponentHolder.TryDockInHangar(this, x20); // tail call
            L_1F56854:
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = &slot("Attemping to dock at null target" /* string literal */);
                goto L_1F56874;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = &slot("Attemping to dock at null target" /* string literal */);
            L_1F56874:
            UnityEngine.Debug.LogError(MEM64(x20), this);
            return 0;
        }

        // RVA: 0x1F56948 Offset: 0x1F56948
        public void FindParents()
        {
            if ((*(0x3B0ADBE) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F56994;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<Sector>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<UnitHangar>()));
            *(0x3B0ADBE) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F56994:
            t1 = Pixelfactor.IP.Engine.UnitComponentHolder.FindDockHangarBay(this);
            Pixelfactor.IP.Engine.UnitComponentHolder.SetDockedInHangarBay(this, t1, 1);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t1;
                goto L_1F569C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t1;
            L_1F569C0:
            t2 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F56A28;
            t3 = UnityEngine.Component.get_gameObject(this);
            t4 = Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<object>(t3);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t4;
                goto L_1F56A08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t4;
            L_1F56A08:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) goto L_1F56A28;
            Pixelfactor.IP.Engine.UnitComponentHolder.TryDockInHangar(this, x20);
            L_1F56A28:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.dockedInHangarBay;
                goto L_1F56A3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.dockedInHangarBay;
            L_1F56A3C:
            t6 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t6 & 1) == 0) goto L_1F56A8C;
            t7 = UnityEngine.Component.get_gameObject(this);
            t8 = Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<object>(t7);
            if (this.unit == 0) {
                x0 = t8;
                goto L_1F56A98;
            }
            Pixelfactor.IP.Engine.SectorObject.set_Sector(this.unit, t8); // tail call
            return;
            L_1F56A8C:
            return;
            L_1F56A98:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F4FEDC Offset: 0x1F4FEDC
        public void UpdateParent()
        {
            if ((*(0x3B0ADBF) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F4FF10;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ADBF) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F4FF10:
            t1 = Pixelfactor.IP.Engine.UnitComponentHolder.get_DockUnit(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t1;
                goto L_1F4FF30;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t1;
            L_1F4FF30:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F4FF54;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.SetParentToDockingBay(this); // tail call
            return;
            L_1F4FF54:
            if (this.unit == 0) goto L_1F4FFF0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this.unit + 0x20);
                goto L_1F4FF70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this.unit + 0x20);
            L_1F4FF70:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            t4 = UnityEngine.Component.get_gameObject(this);
            if (t4 == 0) {
                x0 = t4;
                goto L_1F4FFF0;
            }
            t5 = UnityEngine.GameObject.get_transform(t4);
            if ((t3 & 1) == 0) {
                x0 = t5;
                x20 = t5;
                goto L_1F4FFD0;
            }
            if (this.unit == 0) {
                x0 = t5;
                goto L_1F4FFF0;
            }
            if (MEM64(this.unit + 0x20) == 0) {
                x0 = MEM64(this.unit + 0x20);
                goto L_1F4FFF0;
            }
            t6 = UnityEngine.Component.get_transform(MEM64(this.unit + 0x20));
            if (t5 == 0) {
                x0 = t6;
                goto L_1F4FFF0;
            }
            goto L_1F4FFE0;
            L_1F4FFD0:
            if (x20 == 0) goto L_1F4FFF0;
            L_1F4FFE0:
            UnityEngine.Transform.SetParent(x20, 0, 1); // tail call
            return;
            L_1F4FFF0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F56C54 Offset: 0x1F56C54
        public bool UndockIfDocked()
        {
            t1 = Pixelfactor.IP.Engine.UnitComponentHolder.get_IsDocked(this);
            if ((t1 & 1) == 0) goto L_1F56C80;
            Pixelfactor.IP.Engine.UnitComponentHolder.SetDockedInHangarBay(this, 0, 1);
            x20 = 1;
            goto L_1F56C84;
            L_1F56C80:
            x20 = 0;
            L_1F56C84:
            return x20;
        }

        // RVA: 0x1F56A9C Offset: 0x1F56A9C
        public UnitHangarBay FindDockHangarBay()
        {
            if ((*(0x3B0ADC0) & 1) != 0) {
                x19 = this;
                goto L_1F56AD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<UnitHangarBay>()));
            *(0x3B0ADC0) = 1;
            L_1F56AD4:
            t1 = UnityEngine.Component.get_gameObject(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F56B84;
            }
            t2 = UnityEngine.GameObject.get_transform(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_1F56B84;
            }
            t3 = UnityEngine.Transform.get_parent(t2);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t3;
                goto L_1F56B18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t3;
            L_1F56B18:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_1F56B74;
            t5 = UnityEngine.Component.get_gameObject(this);
            if (t5 == 0) {
                x0 = t5;
                goto L_1F56B84;
            }
            t6 = UnityEngine.GameObject.get_transform(t5);
            if (t6 == 0) {
                x0 = t6;
                goto L_1F56B84;
            }
            t7 = UnityEngine.Transform.get_parent(t6);
            if (t7 == 0) {
                x0 = t7;
                goto L_1F56B84;
            }
            UnityEngine.Component.get_gameObject(t7);
            return Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<object>(x0); // tail call
            L_1F56B74:
            return 0;
            L_1F56B84:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F56C94 Offset: 0x1F56C94
        public void RestoreComponentsHealth()
        {
            if ((*(0x3B0ADC1) & 1) != 0) {
                x19 = this;
                goto L_1F56CE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentBase>.GetEnumerator()));
            *(0x3B0ADC1) = 1;
            L_1F56CE8:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.unitComponents == 0) {
                x0 = this.unitComponents;
                goto L_1F56D80;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.unitComponents);
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.MoveNext()));
            L_1F56D1C:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F56D5C;
            }
            if (this == 0) {
                x0 = t2;
                goto L_1F56D78;
            }
            t3 = INDIRECT_CALL(MEM64(this.pilotCache + 0x178))(this, MEM64(this.pilotCache + 0x180), x2, x3, x4, x5, x6, x7);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F56D7C;
            }
            Pixelfactor.IP.Engine.UnitComponents.ComponentBase.set_HealthPoints(this, 0);
            goto L_1F56D1C;
            L_1F56D5C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1F56D68:
            return;
            L_1F56D78:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F56D7C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F56D80:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F56D94;
            L_1F56D94:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F56DD0;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) == 0) goto L_1F56D68;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x19 = x0;
            L_1F56DD0:
            x20 = 0;
            goto L_1F56DDC;
            L_1F56DDC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1F56DFC;
            _Unwind_Resume(x19);
            L_1F56DFC:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F56E08 Offset: 0x1F56E08
        public void AssignAndReserveShipName(ShipNames shipNames, int shipNameId)
        {
            this.shipNameId = shipNameId;
            if (shipNames == 0) {
                x0 = this;
                x1 = shipNames;
                x2 = shipNameId;
                goto L_1F56E5C;
            }
            t1 = Pixelfactor.IP.Engine.ShipNames.GetShipNameById(shipNames, shipNameId);
            this.shipName = t1;
            IL2CPP_WRITE_BARRIER((this + 0x168), t1);
            Pixelfactor.IP.Engine.ShipNames.ReserveShipName(shipNames, shipNameId); // tail call
            return;
            L_1F56E5C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F56E60 Offset: 0x1F56E60
        public void ClearShipName()
        {
            if ((*(0x3B0ADC2) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F56E94;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0ADC2) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F56E94:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F56EA4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F56EA4:
            if (*(0x3B067FB) != 0) goto L_1F56EC4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F56EC4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F56ED8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F56ED8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F56F0C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5F0) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5F0);
                goto L_1F56F0C;
            }
            Pixelfactor.IP.Engine.ShipNames.UnreserveShipName(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5F0), this.shipNameId);
            this.shipNameId = -1;
            return;
            L_1F56F0C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F56F10 Offset: 0x1F56F10
        public void OnUnitActive()
        {
            if ((*(0x3B0ADC3) & 1) != 0) {
                x19 = this;
                goto L_1F56F48;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentBase>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentBase>.get_Item()));
            *(0x3B0ADC3) = 1;
            L_1F56F48:
            if (this.unitComponents == 0) {
                x0 = this.unitComponents;
                goto L_1F56F8C;
            }
            x0 = this.unitComponents;
            x20 = 0;
            x21 = &slot(methodof(System.Collections.Generic.List<ComponentBase>.get_Item()));
            L_1F56F5C:
            if (x20 >= MEM32(x0 + 0x18)) goto L_1F56F90;
            t1 = System.Collections.Generic.List<object>.get_Item(x0, x20);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F56F8C;
            }
            Pixelfactor.IP.Engine.UnitComponents.ComponentBase.OnUnitActive(t1);
            if (this.unitComponents != 0) {
                x0 = this.unitComponents;
                x20 = (x20 + 1);
                goto L_1F56F5C;
            }
            x0 = this.unitComponents;
            L_1F56F8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F56F90:
            return;
        }

        // RVA: 0x1F56F9C Offset: 0x1F56F9C
        public void OnUnitInactive()
        {
            if ((*(0x3B0ADC4) & 1) != 0) {
                x19 = this;
                goto L_1F56FD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentBase>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentBase>.get_Item()));
            *(0x3B0ADC4) = 1;
            L_1F56FD4:
            if (this.unitComponents == 0) {
                x0 = this.unitComponents;
                goto L_1F57018;
            }
            x0 = this.unitComponents;
            x20 = 0;
            x21 = &slot(methodof(System.Collections.Generic.List<ComponentBase>.get_Item()));
            L_1F56FE8:
            if (x20 >= MEM32(x0 + 0x18)) goto L_1F5701C;
            t1 = System.Collections.Generic.List<object>.get_Item(x0, x20);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F57018;
            }
            Pixelfactor.IP.Engine.UnitComponents.ComponentBase.OnUnitInactive(t1);
            if (this.unitComponents != 0) {
                x0 = this.unitComponents;
                x20 = (x20 + 1);
                goto L_1F56FE8;
            }
            x0 = this.unitComponents;
            L_1F57018:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F5701C:
            return;
        }

        // RVA: 0x1F57028 Offset: 0x1F57028
        public void DropCargoOnDestroyed()
        {
            if ((*(0x3B0ADC5) & 1) != 0) {
                x19 = &slot(typeof(UnityEngine.Object));
                x20 = this;
                x21 = 0x3b0a000;
                goto L_1F570C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<KeyValuePair<CargoClass, int>>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<KeyValuePair<CargoClass, int>>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.KeyValuePair<CargoClass, int>.get_Key()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.KeyValuePair<CargoClass, int>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ADC5) = 1;
            x19 = &slot(typeof(UnityEngine.Object));
            x21 = 0x3b0a000;
            L_1F570C4:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x19 = this.cargoBayComponent;
                goto L_1F570D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x19 = this.cargoBayComponent;
            L_1F570D8:
            t1 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t1 & 1) == 0) goto L_1F5744C;
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1F57484;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(this.engine);
            if (t2 == 0) {
                x0 = t2;
                goto L_1F57484;
            }
            if (this.engine == 0) {
                x0 = t2;
                goto L_1F57484;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(this.engine);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F57484;
            }
            t4 = UnityEngine.Random.get_value();
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1F57484;
            }
            t5 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(this.engine);
            if (t5 == 0) {
                x0 = t5;
                goto L_1F57484;
            }
            t6 = powf(t4, MEM32(t5 + 0x3F4));
            if (this.cargoBayComponent == 0) {
                x0 = this.cargoBayComponent;
                goto L_1F57484;
            }
            t7 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.get_Cargos(this.cargoBayComponent);
            if (t7 == 0) {
                x0 = t7;
                goto L_1F57484;
            }
            if (MEM16(MEM64(t7) + 0x12A) == 0) {
                f12 = MEM32(t2 + 0x3FC);
                f8 = (t6 >= 0 ? min(t6, ?) : 0);
                f9 = MEM32(t3 + 0x3F8);
                x1 = typeof(System.Collections.Generic.IEnumerable<KeyValuePair<CargoClass, int>>);
                x19 = t7;
                goto L_1F571B0;
            }
            f12 = MEM32(t2 + 0x3FC);
            f8 = (t6 >= 0 ? min(t6, ?) : 0);
            f9 = MEM32(t3 + 0x3F8);
            x0 = t7;
            x1 = typeof(System.Collections.Generic.IEnumerable<KeyValuePair<CargoClass, int>>);
            x10 = (MEM64(MEM64(t7) + 0xB0) + 8);
            x19 = t7;
            x8 = MEM64(t7);
            x9 = MEM16(MEM64(t7) + 0x12A);
            L_1F57198:
            if (MEM64(x10 - 0x8) == x1) goto L_1F571C0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F57198;
            }
            L_1F571B0:
            il2cpp_helper_0xB00148(x19);
            goto L_1F571CC;
            L_1F571C0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F571CC:
            t8 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t8 == 0) {
                x0 = t8;
                x19 = t8;
                goto L_1F57494;
            }
            f10 = ?;
            f11 = ?;
            f12 = (f12 + ((f9 - f12) * f8));
            f13 = ?;
            f9 = ?;
            x0 = t8;
            x19 = t8;
            x21 = &slot(typeof(System.Math));
            x24 = -0x80000000;
            x25 = &slot(typeof(System.Collections.IEnumerator));
            x26 = &slot(typeof(System.Collections.Generic.IEnumerator<KeyValuePair<CargoClass, int>>));
            x27 = 0x3b06000;
            x28 = 1;
            L_1F57224:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x25);
                goto L_1F57254;
            }
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1F5723C:
            if (MEM64(x10 - 0x8) == x1) goto L_1F57264;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F5723C;
            }
            L_1F57254:
            il2cpp_helper_0xB00148(x19);
            goto L_1F57270;
            L_1F57264:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F57270:
            t9 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t9 & 1) == 0) {
                x0 = t9;
                goto L_1F573E0;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x26);
                goto L_1F572B0;
            }
            x0 = t9;
            x1 = MEM64(x26);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1F57298:
            if (MEM64(x10 - 0x8) == x1) goto L_1F572C0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F57298;
            }
            L_1F572B0:
            il2cpp_helper_0xB00148(x19);
            goto L_1F572CC;
            L_1F572C0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F572CC:
            t10 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM8(x27 + 0xC10) != 0) {
                x22 = t10;
                x23 = x1;
                goto L_1F572F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x27 + 0xC10) = x28;
            x22 = t10;
            x23 = x1;
            L_1F572F4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F57304;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F57304:
            t11 = modf((sp + 8));
            if ((f12 * (float)(x23)) >= 0) {
                f8 = ((int)((f12 * (float)(x23))));
                x0 = t11;
                goto L_1F5733C;
            }
            if (f0 != f9) {
                f8 = ((int)((f12 * (float)(x23))));
                x0 = t11;
                goto L_1F5735C;
            }
            f0 = local_8;
            f1 = (local_8 + f10);
            x0 = t11;
            x8 = ((int)(local_8));
            goto L_1F57350;
            L_1F5733C:
            if (f0 != f11) goto L_1F57368;
            f0 = local_8;
            f1 = (local_8 + f13);
            x8 = ((int)(local_8));
            L_1F57350:
            f0 = ((x8 & 1) == 0 ? f0 : f1);
            goto L_1F57370;
            L_1F5735C:
            f0 = ((int)((f8 + f9)));
            goto L_1F57370;
            L_1F57368:
            f0 = ((int)((f8 + f11)));
            L_1F57370:
            if ((f0 == x29 ? x24 : ((int)(f0))) < 1) {
                x2 = (f0 == x29 ? x24 : ((int)(f0)));
                goto L_1F57224;
            }
            if (this.unit == 0) {
                x0 = this.unit;
                x2 = (f0 == x29 ? x24 : ((int)(f0)));
                goto L_1F57478;
            }
            t12 = Pixelfactor.IP.Engine.Unit.CreateLootItem(this.unit, x22, (f0 == x29 ? x24 : ((int)(f0))));
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1F5747C;
            }
            t13 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(this.engine);
            if (t13 == 0) {
                x0 = t13;
                goto L_1F57480;
            }
            if (MEM8(t13 + 0x4C4) == 0) {
                x0 = t13;
                goto L_1F57224;
            }
            if (t12 == 0) {
                x0 = t13;
                goto L_1F57488;
            }
            if (this.unit == 0) {
                x0 = t13;
                goto L_1F5748C;
            }
            if (MEM64(t12 + 0x40) == 0) {
                x0 = MEM64(t12 + 0x40);
                goto L_1F57490;
            }
            Pixelfactor.IP.Engine.Unit.set_Faction(MEM64(t12 + 0x40), MEM64(this.unit + 0xA8));
            goto L_1F57224;
            L_1F573E0:
            x21 = 0;
            L_1F573E4:
            if (x19 == 0) goto L_1F57448;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_1F57420;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1F57408:
            if (MEM64(x10 - 0x8) == x1) goto L_1F57430;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F57408;
            }
            L_1F57420:
            il2cpp_helper_0xB00148(x19);
            goto L_1F5743C;
            L_1F57430:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F5743C:
            t14 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1F57448:
            if (x21 != 0) goto L_1F57498;
            L_1F5744C:
            return;
            L_1F57478:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F5747C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F57480:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F57484:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F57488:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F5748C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F57490:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F57494:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F57498:
            il2cpp_helper_0xAF5570(x21);
            goto L_1F574D0;
            L_1F574D0:
            if (x1 != 1) {
                x20 = x0;
                goto L_1F574F0;
            }
            t15 = __cxa_begin_catch(x0);
            t16 = __cxa_end_catch(t15);
            x0 = t16;
            x21 = MEM64(t15);
            goto L_1F573E4;
            L_1F574F0:
            if (x19 == 0) {
                x21 = 0;
                goto L_1F57558;
            }
            x21 = 0;
            L_1F574F8:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_1F57530;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1F57518:
            if (MEM64(x10 - 0x8) == x1) goto L_1F57540;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F57518;
            }
            L_1F57530:
            il2cpp_helper_0xB00148(x19);
            goto L_1F5754C;
            L_1F57540:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F5754C:
            t17 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1F57558:
            if (x21 != 0) goto L_1F57564;
            _Unwind_Resume(x20);
            L_1F57564:
            il2cpp_helper_0xAF5570(x21);
            if (x19 != 0) {
                x20 = x0;
                goto L_1F574F8;
            }
            x20 = x0;
            goto L_1F57558;
        }

        // RVA: 0x1F5757C Offset: 0x1F5757C
        public void AddDefaultProjectileAmmo()
        {
        }

        // RVA: 0x1F57588 Offset: 0x1F57588
        public void AddDefaultProjectileAmmo(float countMultiplier, bool ignoreCapacity)
        {
            if ((*(0x3B0ADC6) & 1) != 0) {
                f8 = f0;
                x1 = countMultiplier;
                x19 = this;
                x2 = ignoreCapacity;
                x21 = countMultiplier;
                goto L_1F575EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TurretComponent>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TurretComponent>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretClass));
            *(0x3B0ADC6) = 1;
            f8 = f0;
            L_1F575EC:
            if (this.Turrets == 0) {
                x0 = this.Turrets;
                goto L_1F576B0;
            }
            x0 = this.Turrets;
            x20 = 0;
            x21 = (countMultiplier & 1);
            x23 = &slot(methodof(System.Collections.Generic.List<TurretComponent>.get_Item()));
            x24 = &slot(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretClass));
            x25 = &slot(typeof(UnityEngine.Object));
            L_1F57614:
            if (x20 >= MEM32(x0 + 0x18)) goto L_1F576B4;
            t1 = System.Collections.Generic.List<object>.get_Item(x0, x20);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F576B0;
            }
            if (MEM64(t1 + 0x78) == 0) goto L_1F57650;
            if (MEM8(MEM64(MEM64(t1 + 0x78)) + 0x12C) >= MEM8(MEM64(x24) + 0x12C)) {
                x10 = MEM64(MEM64(t1 + 0x78));
                x11 = MEM8(MEM64(x24) + 0x12C);
                x8 = MEM64(t1 + 0x78);
                x9 = MEM64(x24);
                goto L_1F57658;
            }
            L_1F57650:
            x22 = 0;
            goto L_1F5766C;
            L_1F57658:
            x22 = (MEM64((MEM64(x10 + 0xC8) + x11) - 0x8) == x9 ? x8 : 0);
            L_1F5766C:
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_1F5767C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_1F5767C:
            t2 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t2 & 1) == 0) goto L_1F576A4;
            Pixelfactor.IP.Engine.UnitComponentHolder.AddDefaultProjectileAmmo(this, x22, x21, x3);
            L_1F576A4:
            if (this.Turrets != 0) {
                x0 = this.Turrets;
                x20 = (x20 + 1);
                goto L_1F57614;
            }
            x0 = this.Turrets;
            L_1F576B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F576B4:
            return;
        }

        // RVA: 0x1F576CC Offset: 0x1F576CC
        public void AddDefaultProjectileAmmo(float countMultiplier, ProjectileTurretClass p, bool ignoreCapacity)
        {
            if ((*(0x3B0ADC7) & 1) != 0) {
                f8 = f0;
                x0 = this;
                x1 = countMultiplier;
                x19 = countMultiplier;
                x2 = p;
                x20 = this;
                x23 = p;
                x3 = ignoreCapacity;
                goto L_1F57730;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ProjectileClass>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ProjectileClass>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ADC7) = 1;
            f8 = f0;
            L_1F57730:
            if (countMultiplier == 0) goto L_1F5787C;
            if (MEM64(countMultiplier + 0x108) == 0) {
                x0 = MEM64(countMultiplier + 0x108);
                goto L_1F5787C;
            }
            x0 = MEM64(countMultiplier + 0x108);
            x21 = 0;
            x22 = &slot(typeof(System.Math));
            x23 = (p & 1);
            x26 = &slot(methodof(System.Collections.Generic.List<ProjectileClass>.get_Item()));
            x27 = &slot(typeof(UnityEngine.Object));
            x28 = 0x3b07000;
            L_1F57764:
            if (x21 >= MEM32(x0 + 0x18)) goto L_1F57880;
            t1 = System.Collections.Generic.List<object>.get_Item(x0, x21);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F5787C;
            }
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x24 = MEM64(t1 + 0x38);
                goto L_1F57798;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x24 = MEM64(t1 + 0x38);
            L_1F57798:
            t2 = UnityEngine.Object.op_Inequality(x24, 0);
            if ((t2 & 1) == 0) goto L_1F57870;
            if (MEM64(countMultiplier + 0x108) == 0) {
                x0 = MEM64(countMultiplier + 0x108);
                goto L_1F5787C;
            }
            t3 = System.Collections.Generic.List<object>.get_Item(MEM64(countMultiplier + 0x108), x21);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F5787C;
            }
            if (MEM32(t3 + 0x40) < 1) goto L_1F57870;
            if (MEM64(countMultiplier + 0x108) == 0) {
                x0 = MEM64(countMultiplier + 0x108);
                goto L_1F5787C;
            }
            t4 = System.Collections.Generic.List<object>.get_Item(MEM64(countMultiplier + 0x108), x21);
            if (t4 == 0) {
                x0 = t4;
                goto L_1F5787C;
            }
            if (MEM64(countMultiplier + 0x108) == 0) {
                x0 = t4;
                goto L_1F5787C;
            }
            t5 = System.Collections.Generic.List<object>.get_Item(MEM64(countMultiplier + 0x108), x21);
            if (t5 == 0) {
                x0 = t5;
                goto L_1F5787C;
            }
            if (MEM8(x28 + 0x29D) != 0) {
                f9 = MEM32(t5 + 0x58);
                x24 = this.cargoBayComponent;
                x25 = MEM64(t4 + 0x38);
                goto L_1F57828;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x22);
            MEM8(x28 + 0x29D) = 1;
            f9 = MEM32(t5 + 0x58);
            x24 = this.cargoBayComponent;
            x25 = MEM64(t4 + 0x38);
            L_1F57828:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1F57838;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1F57838:
            if (x24 == 0) goto L_1F5787C;
            Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.AddToCargo(x24, x25, (((int)(((float)(f9) * f8))) == x29 ? -0x80000000 : ((int)(((int)(((float)(f9) * f8)))))), x23);
            L_1F57870:
            if (MEM64(countMultiplier + 0x108) != 0) {
                x0 = MEM64(countMultiplier + 0x108);
                x21 = (x21 + 1);
                goto L_1F57764;
            }
            x0 = MEM64(countMultiplier + 0x108);
            L_1F5787C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F57880:
            return;
        }

        // RVA: 0x1F578A0 Offset: 0x1F578A0
        public TractorTurretComponent GetTractorTurret()
        {
            return this.tractorTurretComponent;
        }

        // RVA: 0x1F578A8 Offset: 0x1F578A8
        public bool IsCargoClassCompatibleWithAnyComponent(CargoClass cargoClass)
        {
            if ((*(0x3B0ADC8) & 1) != 0) {
                x1 = cargoClass;
                x19 = cargoClass;
                x20 = this;
                goto L_1F57900;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentBase>.GetEnumerator()));
            *(0x3B0ADC8) = 1;
            L_1F57900:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.unitComponents == 0) {
                x0 = this.unitComponents;
                goto L_1F579A0;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.unitComponents);
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.MoveNext()));
            L_1F57934:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F5796C;
            }
            if (0 == 0) {
                x0 = 0;
                goto L_1F5799C;
            }
            t3 = INDIRECT_CALL(MEM64(*(0x0) + 0x198))(0, cargoClass, MEM64(*(0x0) + 0x1A0), x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F57934;
            }
            x0 = t3;
            x19 = 1;
            x21 = 4;
            goto L_1F57974;
            L_1F5796C:
            x19 = 0;
            x21 = 5;
            L_1F57974:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1F57980:
            return ((x21 == 4 ? 1 : 0) & x19);
            L_1F5799C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F579A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F579AC;
            L_1F579AC:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F579EC;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) != 0) {
                x20 = MEM64(t4);
                goto L_1F579F4;
            }
            x19 = 0;
            x21 = 0;
            goto L_1F57980;
            L_1F579EC:
            x20 = 0;
            goto L_1F57A00;
            L_1F579F4:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_1F57A00:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1F57A20;
            _Unwind_Resume(x19);
            L_1F57A20:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F57A2C Offset: 0x1F57A2C
        public IEnumerable<CargoClass> YieldAllCompatibleAmmoCargoClasses()
        {
            if ((*(0x3B0ADC9) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitComponentHolder.<YieldAllCompatibleAmmoCargoClasses>d__238));
                goto L_1F57A60;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponentHolder.<YieldAllCompatibleAmmoCargoClasses>d__238));
            *(0x3B0ADC9) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitComponentHolder.<YieldAllCompatibleAmmoCargoClasses>d__238));
            L_1F57A60:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F57AAC;
            System.Object.ctor(x0);
            MEM32(x0 + 0x10) = -2;
            t1 = System.Environment.get_CurrentManagedThreadId();
            MEM32(x0 + 0x20) = t1;
            MEM64(x0 + 0x28) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x28), this);
            return x0;
            L_1F57AAC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F57AE4 Offset: 0x1F57AE4
        public ComponentBay GetBayById(int id)
        {
            if ((*(0x3B0ADCA) & 1) != 0) {
                x1 = id;
                x19 = id;
                x20 = this;
                x21 = 0x3b0a000;
                goto L_1F57B40;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBay>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBay>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBay>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentBay>.GetEnumerator()));
            *(0x3B0ADCA) = 1;
            x21 = 0x3b0a000;
            L_1F57B40:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.bays == 0) {
                x0 = this.bays;
                goto L_1F57BD4;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.bays);
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentBay>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentBay>.MoveNext()));
            L_1F57B74:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F57BA0;
            }
            if (this == 0) {
                x0 = t2;
                goto L_1F57BD0;
            }
            if (this.lastKnownVelocity != id) {
                x0 = t2;
                goto L_1F57B74;
            }
            x0 = t2;
            x19 = 4;
            goto L_1F57BA8;
            L_1F57BA0:
            x19 = 5;
            x20 = 0;
            L_1F57BA8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1F57BB4:
            return (x19 == 4 ? x20 : 0);
            L_1F57BD0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F57BD4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F57BDC:
            if (x1 != 1) {
                x20 = x0;
                goto L_1F57C10;
            }
            t3 = __cxa_begin_catch(x0);
            t4 = __cxa_end_catch(t3);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t3) != 0) {
                x19 = MEM64(t3);
                goto L_1F57C18;
            }
            x19 = MEM64(t3);
            x20 = 0;
            goto L_1F57BB4;
            L_1F57C10:
            x19 = 0;
            goto L_1F57C24;
            L_1F57C18:
            il2cpp_helper_0xAF5570(x19);
            x20 = x0;
            L_1F57C24:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x19 != 0) goto L_1F57C3C;
            _Unwind_Resume(x20);
            L_1F57C3C:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F57C48 Offset: 0x1F57C48
        public ComponentBay GetBayByName(string name)
        {
            if ((*(0x3B0ADCB) & 1) != 0) {
                x1 = name;
                x19 = name;
                x20 = this;
                x21 = 0x3b0a000;
                goto L_1F57CA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBay>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBay>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBay>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentBay>.GetEnumerator()));
            *(0x3B0ADCB) = 1;
            x21 = 0x3b0a000;
            L_1F57CA4:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.bays == 0) {
                x0 = this.bays;
                goto L_1F57D48;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.bays);
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentBay>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentBay>.MoveNext()));
            L_1F57CD8:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F57D14;
            }
            if (this == 0) {
                x0 = t2;
                goto L_1F57D44;
            }
            t3 = UnityEngine.Object.get_name(this);
            t4 = System.String.op_Equality(t3, name);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1F57CD8;
            }
            x0 = t4;
            x19 = 4;
            goto L_1F57D1C;
            L_1F57D14:
            x19 = 5;
            x20 = 0;
            L_1F57D1C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1F57D28:
            return (x19 == 4 ? x20 : 0);
            L_1F57D44:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F57D48:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F57D58;
            L_1F57D58:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F57D8C;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t5) != 0) {
                x20 = MEM64(t5);
                goto L_1F57D94;
            }
            x19 = 0;
            x20 = MEM64(t5);
            goto L_1F57D28;
            L_1F57D8C:
            x20 = 0;
            goto L_1F57DA0;
            L_1F57D94:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_1F57DA0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1F57DB8;
            _Unwind_Resume(x19);
            L_1F57DB8:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F50E44 Offset: 0x1F50E44
        public void NotifyHyperdriveStateChange()
        {
            if ((*(0x3B0ADCC) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F50E70;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ADCC) = 1;
            L_1F50E70:
            if (this.unit == 0) goto L_1F50F78;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.unit + 0x70);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F50E94;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.unit + 0x70);
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F50E94:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F50F4C;
            if (this.unit == 0) {
                x0 = t1;
                goto L_1F50F78;
            }
            if (MEM64(this.unit + 0x70) == 0) {
                x0 = MEM64(this.unit + 0x70);
                goto L_1F50F78;
            }
            t2 = Pixelfactor.IP.Engine.ActiveUnit.get_UnitRigidBody(MEM64(this.unit + 0x70));
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t2;
                goto L_1F50ED8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t2;
            L_1F50ED8:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1F50F4C;
            if (this.unit == 0) {
                x0 = t3;
                goto L_1F50F78;
            }
            if (MEM64(this.unit + 0x70) == 0) {
                x0 = MEM64(this.unit + 0x70);
                goto L_1F50F78;
            }
            t4 = Pixelfactor.IP.Engine.ActiveUnit.get_UnitRigidBody(MEM64(this.unit + 0x70));
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t4;
                x21 = this.hyperdrive;
                goto L_1F50F20;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t4;
            x21 = this.hyperdrive;
            L_1F50F20:
            t5 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t5 & 1) == 0) goto L_1F50F58;
            if (this.hyperdrive == 0) {
                x0 = this.hyperdrive;
                goto L_1F50F78;
            }
            t6 = Pixelfactor.IP.Engine.UnitComponents.HyperdriveComponent.get_IsActivated(this.hyperdrive);
            if (x20 != 0) {
                x0 = t6;
                goto L_1F50F60;
            }
            x0 = t6;
            goto L_1F50F78;
            L_1F50F4C:
            return;
            L_1F50F58:
            if (x20 == 0) {
                x0 = 0;
                goto L_1F50F78;
            }
            x0 = 0;
            L_1F50F60:
            UnityEngine.Rigidbody.set_isKinematic(x20, (x0 & 1)); // tail call
            return;
            L_1F50F78:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F57DC4 Offset: 0x1F57DC4
        public bool CanUndock()
        {
            if (this.unit == 0) {
                x0 = this;
                goto L_1F57DEC;
            }
            if (MEM8(this.unit + 0x30) == 0) goto L_1F57DE0;
            return Pixelfactor.IP.Engine.UnitComponentHolder.get_IsDocked(this); // tail call
            L_1F57DE0:
            return 0;
            L_1F57DEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F57DF0 Offset: 0x1F57DF0
        public void AddPassengerGroup(PassengerGroup p)
        {
            if ((*(0x3B0ADCD) & 1) != 0) {
                x1 = p;
                x19 = p;
                x20 = this;
                goto L_1F57E20;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PassengerGroup>.Add()));
            *(0x3B0ADCD) = 1;
            L_1F57E20:
            if (this.passengerGroups == 0) {
                x0 = this.passengerGroups;
                goto L_1F57E98;
            }
            MEM32(this.passengerGroups + 0x1C) = (MEM32(this.passengerGroups + 0x1C) + 1);
            if (MEM64(this.passengerGroups + 0x10) == 0) {
                x0 = this.passengerGroups;
                goto L_1F57E98;
            }
            if (MEM64(this.passengerGroups + 0x18) >= MEM32(MEM64(this.passengerGroups + 0x10) + 0x18)) {
                x9 = methodof(System.Collections.Generic.List<PassengerGroup>.Add());
                goto L_1F57E7C;
            }
            MEM32(this.passengerGroups + 0x18) = (MEM64(this.passengerGroups + 0x18) + 1);
            MEM64((MEM64(this.passengerGroups + 0x10) + MEM64(this.passengerGroups + 0x18)) + 0x20) = p;
            IL2CPP_WRITE_BARRIER(((MEM64(this.passengerGroups + 0x10) + MEM64(this.passengerGroups + 0x18)) + 0x20), p); // tail call
            return;
            L_1F57E7C:
            System.Collections.Generic.List<object>.AddWithResize(((MEM64(this.passengerGroups + 0x10) + MEM64(this.passengerGroups + 0x18)) + 0x20), p); // tail call
            return;
            L_1F57E98:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F57E9C Offset: 0x1F57E9C
        public bool RemovePassengerGroup(PassengerGroup p)
        {
            if ((*(0x3B0ADCE) & 1) != 0) {
                x1 = p;
                x19 = p;
                x20 = this;
                goto L_1F57ECC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PassengerGroup>.Remove()));
            *(0x3B0ADCE) = 1;
            L_1F57ECC:
            if (this.passengerGroups == 0) {
                x0 = this.passengerGroups;
                goto L_1F57EF8;
            }
            System.Collections.Generic.List<object>.Remove(this.passengerGroups, p);
            return 0;
            L_1F57EF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F57EFC Offset: 0x1F57EFC
        public void RemoveAllComponentsCharge()
        {
            if ((*(0x3B0ADCF) & 1) != 0) {
                x19 = this;
                goto L_1F57F50;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentBase>.GetEnumerator()));
            *(0x3B0ADCF) = 1;
            L_1F57F50:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.unitComponents == 0) {
                x0 = this.unitComponents;
                goto L_1F57FC8;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.unitComponents);
            x0 = t1;
            x19 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.Dispose()));
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.MoveNext()));
            L_1F57F84:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F57FA8;
            }
            if (0 == 0) {
                x0 = 0;
                goto L_1F57FC4;
            }
            Pixelfactor.IP.Engine.UnitComponents.ComponentBase.RemoveCharge(0);
            goto L_1F57F84;
            L_1F57FA8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1F57FB4:
            return;
            L_1F57FC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F57FC8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F57FD4;
            L_1F57FD4:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F58010;
            }
            t3 = __cxa_begin_catch(x0);
            t4 = __cxa_end_catch(t3);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t3) == 0) goto L_1F57FB4;
            il2cpp_helper_0xAF5570(MEM64(t3));
            x19 = x0;
            L_1F58010:
            x20 = 0;
            goto L_1F5801C;
            L_1F5801C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1F5803C;
            _Unwind_Resume(x19);
            L_1F5803C:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F58048 Offset: 0x1F58048
        public void SetComponentsPowered(bool powered)
        {
            if ((*(0x3B0ADD0) & 1) != 0) {
                x1 = powered;
                x19 = powered;
                x20 = this;
                x21 = 0x3b0a000;
                goto L_1F580A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentBase>.GetEnumerator()));
            *(0x3B0ADD0) = 1;
            x21 = 0x3b0a000;
            L_1F580A4:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.unitComponents == 0) {
                x0 = this.unitComponents;
                goto L_1F5813C;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.unitComponents);
            x0 = t1;
            x19 = (powered & 1);
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.MoveNext()));
            L_1F580DC:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F58118;
            }
            if (this == 0) {
                x0 = t2;
                goto L_1F58138;
            }
            t3 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_CanChangeUserPowered(this);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F580DC;
            }
            Pixelfactor.IP.Engine.UnitComponents.ComponentBase.set_UserPowered(this, x19);
            goto L_1F580DC;
            L_1F58118:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1F58124:
            return;
            L_1F58138:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F5813C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F5814C;
            L_1F5814C:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F58180;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) == 0) goto L_1F58124;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x19 = x0;
            L_1F58180:
            x20 = 0;
            goto L_1F5818C;
            L_1F5818C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1F581A4;
            _Unwind_Resume(x19);
            L_1F581A4:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F581B0 Offset: 0x1F581B0
        public void ValidateDuplicateComponentBays()
        {
            if ((*(0x3B0ADD1) & 1) != 0) {
                x19 = this;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.UnitComponentHolder.<>c));
                goto L_1F582B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.GroupBy<ComponentBay, int>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<IGrouping<int, ComponentBay>, int>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<IGrouping<int, ComponentBay>>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ComponentBay, int>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<IGrouping<int, ComponentBay>, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<IGrouping<int, ComponentBay>, int>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<int>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<int>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.UnitComponentHolder.<>c.<ValidateDuplicateComponentBays>b__247_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.UnitComponentHolder.<>c.<ValidateDuplicateComponentBays>b__247_1()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.UnitComponentHolder.<>c.<ValidateDuplicateComponentBays>b__247_2()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponentHolder.<>c));
            IL2CPP_RUNTIME_CLASS_INIT("Unit {0} has bays with a duplicate bay id: {1}" /* string literal */);
            *(0x3B0ADD1) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.UnitComponentHolder.<>c));
            L_1F582B8:
            t1 = Pixelfactor.IP.Engine.UnitComponentHolder.FindComponentBays(this);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t1;
                x8 = MEM64(x23);
                goto L_1F582DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t1;
            x8 = MEM64(x23);
            L_1F582DC:
            if (MEM64(MEM64(x8 + 0xB8) + 0x8) != 0) {
                x21 = MEM64(MEM64(x8 + 0xB8) + 0x8);
                goto L_1F58348;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<ComponentBay, int>));
                goto L_1F58304;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x21 = &slot(typeof(System.Func<ComponentBay, int>));
            x8 = MEM64(x23);
            L_1F58304:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F586D8;
            System.Func<object, int>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.Engine.UnitComponentHolder.<>c.<ValidateDuplicateComponentBays>b__247_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x8), x0);
            x21 = x0;
            L_1F58348:
            t2 = System.Linq.Enumerable.GroupBy<object, int>(x20, x21);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t2;
                x8 = MEM64(x23);
                goto L_1F5837C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t2;
            x8 = MEM64(x23);
            L_1F5837C:
            if (MEM64(MEM64(x8 + 0xB8) + 0x10) != 0) {
                x21 = MEM64(MEM64(x8 + 0xB8) + 0x10);
                goto L_1F583E8;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<IGrouping<int, ComponentBay>, bool>));
                goto L_1F583A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x21 = &slot(typeof(System.Func<IGrouping<int, ComponentBay>, bool>));
            x8 = MEM64(x23);
            L_1F583A4:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F586D8;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.Engine.UnitComponentHolder.<>c.<ValidateDuplicateComponentBays>b__247_1()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x10), x0);
            x21 = x0;
            L_1F583E8:
            t3 = System.Linq.Enumerable.Where<object>(x20, x21);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t3;
                x8 = MEM64(x23);
                goto L_1F5841C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t3;
            x8 = MEM64(x23);
            L_1F5841C:
            if (MEM64(MEM64(x8 + 0xB8) + 0x18) != 0) {
                x21 = MEM64(MEM64(x8 + 0xB8) + 0x18);
                goto L_1F58488;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<IGrouping<int, ComponentBay>, int>));
                goto L_1F58444;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x21 = &slot(typeof(System.Func<IGrouping<int, ComponentBay>, int>));
            x8 = MEM64(x23);
            L_1F58444:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F586D8;
            System.Func<object, int>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.Engine.UnitComponentHolder.<>c.<ValidateDuplicateComponentBays>b__247_2()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x18) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x18), x0);
            x21 = x0;
            L_1F58488:
            t4 = System.Linq.Enumerable.Select<object, int>(x20, x21);
            if (t4 == 0) {
                x0 = t4;
                goto L_1F586D8;
            }
            if (MEM16(MEM64(t4) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<int>);
                x20 = t4;
                goto L_1F584E0;
            }
            x0 = t4;
            x1 = typeof(System.Collections.Generic.IEnumerable<int>);
            x10 = (MEM64(MEM64(t4) + 0xB0) + 8);
            x20 = t4;
            x8 = MEM64(t4);
            x9 = MEM16(MEM64(t4) + 0x12A);
            L_1F584C8:
            if (MEM64(x10 - 0x8) == x1) goto L_1F584F0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F584C8;
            }
            L_1F584E0:
            il2cpp_helper_0xB00148(x20);
            goto L_1F584FC;
            L_1F584F0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F584FC:
            t5 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t5 == 0) {
                x0 = t5;
                x20 = t5;
                x23 = &slot(typeof(System.IDisposable));
                goto L_1F586DC;
            }
            x0 = t5;
            x20 = t5;
            x23 = &slot(typeof(System.IDisposable));
            x24 = &slot(typeof(System.Collections.IEnumerator));
            x25 = &slot(typeof(System.Collections.Generic.IEnumerator<int>));
            x26 = &slot(typeof(int));
            x27 = &slot("Unit {0} has bays with a duplicate bay id: {1}" /* string literal */);
            x28 = &slot(typeof(UnityEngine.Debug));
            L_1F58540:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_1F58570;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_1F58558:
            if (MEM64(x10 - 0x8) == x1) goto L_1F58580;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F58558;
            }
            L_1F58570:
            il2cpp_helper_0xB00148(x20);
            goto L_1F5858C;
            L_1F58580:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F5858C:
            t6 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_1F58654;
            }
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x25);
                goto L_1F585CC;
            }
            x0 = t6;
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_1F585B4:
            if (MEM64(x10 - 0x8) == x1) goto L_1F585DC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F585B4;
            }
            L_1F585CC:
            il2cpp_helper_0xB00148(x20);
            goto L_1F585E8;
            L_1F585DC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F585E8:
            t7 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            t8 = UnityEngine.Object.get_name(this);
            local_1c = t7;
            il2cpp_helper_0xB0EA88(MEM64(x26));
            t9 = System.String.Format(MEM64(x27), t8, x0);
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x21 = t9;
                goto L_1F58640;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x21 = t9;
            L_1F58640:
            UnityEngine.Debug.LogError(x21, this);
            goto L_1F58540;
            L_1F58654:
            x19 = 0;
            L_1F58658:
            if (x20 == 0) goto L_1F586B4;
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_1F5868C;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_1F58674:
            if (MEM64(x10 - 0x8) == x1) goto L_1F5869C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F58674;
            }
            L_1F5868C:
            il2cpp_helper_0xB00148(x20);
            goto L_1F586A8;
            L_1F5869C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F586A8:
            t10 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1F586B4:
            if (x19 != 0) goto L_1F586E0;
            return;
            L_1F586D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F586DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F586E0:
            il2cpp_helper_0xAF5570(x19);
            goto L_1F586FC;
            L_1F586FC:
            if (x1 != 1) {
                x9 = x0;
                goto L_1F58720;
            }
            t11 = __cxa_begin_catch(x0);
            t12 = __cxa_end_catch(t11);
            x0 = t12;
            x19 = MEM64(t11);
            goto L_1F58658;
            L_1F58720:
            local_8 = x9;
            if (x20 == 0) {
                x19 = 0;
                goto L_1F58784;
            }
            x19 = 0;
            L_1F5872C:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_1F5875C;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_1F58744:
            if (MEM64(x10 - 0x8) == x1) goto L_1F5876C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F58744;
            }
            L_1F5875C:
            il2cpp_helper_0xB00148(x20);
            goto L_1F58778;
            L_1F5876C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F58778:
            t13 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1F58784:
            if (x19 != 0) goto L_1F58790;
            _Unwind_Resume(x9);
            L_1F58790:
            il2cpp_helper_0xAF5570(x19);
            local_8 = x0;
            if (x20 != 0) goto L_1F5872C;
            goto L_1F58784;
        }

        // RVA: 0x1F587A8 Offset: 0x1F587A8
        public void AutoAssignShipNameEditor()
        {
            if ((*(0x3B0ADD2) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(UnityEngine.Component.GetComponent<Unit>()));
                goto L_1F587F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.FindComponent<ShipNames>()));
            *(0x3B0ADD2) = 1;
            x21 = &slot(methodof(UnityEngine.Component.GetComponent<Unit>()));
            L_1F587F4:
            t1 = UnityEngine.Component.GetComponent<object>(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F5888C;
            }
            if (MEM64(t1 + 0xE0) == 0) {
                x0 = t1;
                goto L_1F5888C;
            }
            this.shipName = 0;
            IL2CPP_WRITE_BARRIER((this + 0x168), 0);
            this.shipNameId = -1;
            t2 = Pixelfactor.IP.UnityObjectHelper.FindComponent<object>();
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t2;
                goto L_1F58854;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t2;
            L_1F58854:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1F58880;
            Pixelfactor.IP.Engine.UnitComponentHolder.TryAutoAssignShipName(this, x20, 7); // tail call
            return;
            L_1F58880:
            return;
            L_1F5888C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F589AC Offset: 0x1F589AC
        public void AutoAssignShipName()
        {
            if (this.unit == 0) {
                x0 = this;
                goto L_1F589E8;
            }
            if (MEM64(this.unit + 0xE0) == 0) goto L_1F589E8;
            if (this.engine == 0) goto L_1F589E8;
            Pixelfactor.IP.Engine.UnitComponentHolder.TryAutoAssignShipName(this, MEM64(this.engine + 0x5F0), (MEM8(MEM64(this.unit + 0xE0) + 0xA5) == 0 ? 3 : 5)); // tail call
            return;
            L_1F589E8:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x1F58890 Offset: 0x1F58890
        private void TryAutoAssignShipName(ShipNames shipNames, ShipNameUsage usage)
        {
            if ((*(0x3B0ADD3) & 1) != 0) {
                x19 = this;
                x2 = usage;
                x20 = usage;
                x21 = shipNames;
                x22 = 0x3b0a000;
                goto L_1F588CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ADD3) = 1;
            x22 = 0x3b0a000;
            L_1F588CC:
            local_18 = 0;
            local_c = 0;
            t1 = System.String.IsNullOrEmpty(this.shipName);
            if ((t1 & 1) == 0) goto L_1F58994;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) goto L_1F588FC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            L_1F588FC:
            t2 = UnityEngine.Object.op_Inequality(shipNames, 0);
            if ((t2 & 1) == 0) goto L_1F58994;
            Pixelfactor.IP.Engine.UnitComponentHolder.ClearShipName(this);
            local_18 = 0;
            local_c = -1;
            if (shipNames == 0) goto L_1F589A8;
            t3 = Pixelfactor.IP.Engine.ShipNames.GetAndReserveUniqueShipName(shipNames, 7, usage, (sp + 0x18), (sp + 12));
            if ((t3 & 1) == 0) {
                x22 = (this + 0x168);
                goto L_1F58968;
            }
            this.shipNameId = -1;
            this.shipName = 0;
            IL2CPP_WRITE_BARRIER((this + 0x168), 0);
            goto L_1F58994;
            L_1F58968:
            t4 = Pixelfactor.IP.Engine.ShipNames.GetNonUniqueShipName(shipNames, 7, usage);
            this.shipName = t4;
            IL2CPP_WRITE_BARRIER(x22, t4);
            this.shipNameId = -1;
            L_1F58994:
            return;
            L_1F589A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F589EC Offset: 0x1F589EC
        private void RemoveCrew()
        {
            if ((*(0x3B0ADD4) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.UnitComponentHolder));
                goto L_1F58A58;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Person>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Person>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Person>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Person>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponentHolder));
            *(0x3B0ADD4) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.UnitComponentHolder));
            L_1F58A58:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1F58A6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1F58A6C:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_1F58BEC;
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) = 0;
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) = (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) + 1);
            if (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) < 1) {
                x2 = MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18);
                goto L_1F58A9C;
            }
            System.Array.Clear(MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10), 0, MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18));
            L_1F58A9C:
            if (this.people == 0) {
                x0 = this.people;
                goto L_1F58BEC;
            }
            x0 = this.people;
            x20 = 0;
            x23 = &slot(methodof(System.Collections.Generic.List<Person>.get_Item()));
            x24 = &slot(methodof(System.Collections.Generic.List<Person>.Add()));
            L_1F58AB8:
            if (x20 >= MEM32(x0 + 0x18)) goto L_1F58B64;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x8 = MEM64(x22);
                goto L_1F58AE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            if (this.people == 0) {
                x0 = this.people;
                goto L_1F58BEC;
            }
            x0 = this.people;
            x8 = MEM64(x22);
            L_1F58AE4:
            t1 = System.Collections.Generic.List<object>.get_Item(x0, x20);
            if (MEM64(MEM64(x8 + 0xB8)) == 0) {
                x0 = t1;
                goto L_1F58BEC;
            }
            MEM32(MEM64(MEM64(x8 + 0xB8)) + 0x1C) = (MEM32(MEM64(MEM64(x8 + 0xB8)) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(x8 + 0xB8)) + 0x10) == 0) {
                x0 = t1;
                goto L_1F58BEC;
            }
            if (MEM64(MEM64(MEM64(x8 + 0xB8)) + 0x18) >= MEM32(MEM64(MEM64(MEM64(x8 + 0xB8)) + 0x10) + 0x18)) {
                x1 = t1;
                x21 = MEM64(MEM64(x8 + 0xB8));
                x9 = MEM64(x24);
                goto L_1F58B40;
            }
            MEM32(MEM64(MEM64(x8 + 0xB8)) + 0x18) = (MEM64(MEM64(MEM64(x8 + 0xB8)) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(x8 + 0xB8)) + 0x10) + MEM64(MEM64(MEM64(x8 + 0xB8)) + 0x18)) + 0x20) = t1;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(x8 + 0xB8)) + 0x10) + MEM64(MEM64(MEM64(x8 + 0xB8)) + 0x18)) + 0x20), t1);
            goto L_1F58B54;
            L_1F58B40:
            System.Collections.Generic.List<object>.AddWithResize(x21, x1);
            L_1F58B54:
            if (this.people != 0) {
                x0 = this.people;
                x20 = (x20 + 1);
                goto L_1F58AB8;
            }
            x0 = this.people;
            goto L_1F58BEC;
            L_1F58B64:
            x19 = 0;
            L_1F58B68:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1F58B7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1F58B7C:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_1F58BEC;
            if (x19 >= MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18)) goto L_1F58BD8;
            if (MEM32(x0 + 0xE0) != 0) {
                x8 = MEM64(MEM64(x0 + 0xB8));
                goto L_1F58BB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            if (MEM64(MEM64(MEM64(x22) + 0xB8)) == 0) goto L_1F58BEC;
            x8 = MEM64(MEM64(MEM64(x22) + 0xB8));
            L_1F58BB0:
            t2 = System.Collections.Generic.List<object>.get_Item(x8, x19);
            if (t2 == 0) {
                x0 = t2;
                goto L_1F58BEC;
            }
            Pixelfactor.IP.Engine.Person.set_CurrentUnit(t2, 0);
            x19 = (x19 + 1);
            goto L_1F58B68;
            L_1F58BD8:
            return;
            L_1F58BEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F53AA0 Offset: 0x1F53AA0
        private void DestroyCrew()
        {
            if ((*(0x3B0ADD5) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.UnitComponentHolder));
                goto L_1F53B0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Person>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Person>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Person>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Person>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponentHolder));
            *(0x3B0ADD5) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.UnitComponentHolder));
            L_1F53B0C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1F53B20;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1F53B20:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_1F53C9C;
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) = 0;
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) = (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) + 1);
            if (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) < 1) {
                x2 = MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18);
                goto L_1F53B50;
            }
            System.Array.Clear(MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10), 0, MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18));
            L_1F53B50:
            if (this.people == 0) {
                x0 = this.people;
                goto L_1F53C9C;
            }
            x0 = this.people;
            x20 = 0;
            x23 = &slot(methodof(System.Collections.Generic.List<Person>.get_Item()));
            x24 = &slot(methodof(System.Collections.Generic.List<Person>.Add()));
            L_1F53B6C:
            if (x20 >= MEM32(x0 + 0x18)) goto L_1F53C18;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x8 = MEM64(x22);
                goto L_1F53B98;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            if (this.people == 0) {
                x0 = this.people;
                goto L_1F53C9C;
            }
            x0 = this.people;
            x8 = MEM64(x22);
            L_1F53B98:
            t1 = System.Collections.Generic.List<object>.get_Item(x0, x20);
            if (MEM64(MEM64(x8 + 0xB8)) == 0) {
                x0 = t1;
                goto L_1F53C9C;
            }
            MEM32(MEM64(MEM64(x8 + 0xB8)) + 0x1C) = (MEM32(MEM64(MEM64(x8 + 0xB8)) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(x8 + 0xB8)) + 0x10) == 0) {
                x0 = t1;
                goto L_1F53C9C;
            }
            if (MEM64(MEM64(MEM64(x8 + 0xB8)) + 0x18) >= MEM32(MEM64(MEM64(MEM64(x8 + 0xB8)) + 0x10) + 0x18)) {
                x1 = t1;
                x21 = MEM64(MEM64(x8 + 0xB8));
                x9 = MEM64(x24);
                goto L_1F53BF4;
            }
            MEM32(MEM64(MEM64(x8 + 0xB8)) + 0x18) = (MEM64(MEM64(MEM64(x8 + 0xB8)) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(x8 + 0xB8)) + 0x10) + MEM64(MEM64(MEM64(x8 + 0xB8)) + 0x18)) + 0x20) = t1;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(x8 + 0xB8)) + 0x10) + MEM64(MEM64(MEM64(x8 + 0xB8)) + 0x18)) + 0x20), t1);
            goto L_1F53C08;
            L_1F53BF4:
            System.Collections.Generic.List<object>.AddWithResize(x21, x1);
            L_1F53C08:
            if (this.people != 0) {
                x0 = this.people;
                x20 = (x20 + 1);
                goto L_1F53B6C;
            }
            x0 = this.people;
            goto L_1F53C9C;
            L_1F53C18:
            x19 = 0;
            L_1F53C1C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1F53C30;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1F53C30:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_1F53C9C;
            if (x19 >= MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18)) goto L_1F53C88;
            if (MEM32(x0 + 0xE0) != 0) {
                x8 = MEM64(MEM64(x0 + 0xB8));
                goto L_1F53C64;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            if (MEM64(MEM64(MEM64(x22) + 0xB8)) == 0) goto L_1F53C9C;
            x8 = MEM64(MEM64(MEM64(x22) + 0xB8));
            L_1F53C64:
            t2 = System.Collections.Generic.List<object>.get_Item(x8, x19);
            if (t2 == 0) {
                x0 = t2;
                goto L_1F53C9C;
            }
            Pixelfactor.IP.Engine.Person.SafeDestroy(t2);
            x19 = (x19 + 1);
            goto L_1F53C1C;
            L_1F53C88:
            return;
            L_1F53C9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F55C6C Offset: 0x1F55C6C
        private void KillCrew(Faction attackingFaction, KillData killData)
        {
            if ((*(0x3B0ADD6) & 1) != 0) {
                x1 = attackingFaction;
                x19 = attackingFaction;
                x2 = killData;
                x20 = this;
                x21 = killData;
                x26 = &slot(typeof(Pixelfactor.IP.Engine.UnitComponentHolder));
                goto L_1F55D04;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Person>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<KilledPerson>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Person>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Person>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Person>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponentHolder));
            *(0x3B0ADD6) = 1;
            x26 = &slot(typeof(Pixelfactor.IP.Engine.UnitComponentHolder));
            L_1F55D04:
            local_20 = 0;
            local_28 = 0;
            local_18 = 0;
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x0 = MEM64(x26);
                goto L_1F55D20;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x0 = MEM64(x26);
            L_1F55D20:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_1F56090;
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) = 0;
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) = (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) + 1);
            if (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) < 1) {
                x2 = MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18);
                x8 = MEM64(MEM64(x0 + 0xB8));
                goto L_1F55D50;
            }
            System.Array.Clear(MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10), 0, MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18));
            L_1F55D50:
            if (this.people == 0) {
                x0 = this.people;
                goto L_1F56090;
            }
            x0 = this.people;
            x22 = 0;
            x23 = ((sp + 0x18) + 0x10);
            x24 = ((sp + 0x18) + 8);
            x27 = &slot(methodof(System.Collections.Generic.List<Person>.get_Item()));
            x28 = &slot(typeof(UnityEngine.Object));
            L_1F55D80:
            if (x22 >= MEM32(x0 + 0x18)) goto L_1F55F90;
            t1 = System.Collections.Generic.List<object>.get_Item(x0, x22);
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x25 = t1;
                goto L_1F55DB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x25 = t1;
            L_1F55DB0:
            t2 = UnityEngine.Object.op_Inequality(x25, 0);
            if ((t2 & 1) == 0) goto L_1F55F80;
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x0 = MEM64(x26);
                goto L_1F55DD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x0 = MEM64(x26);
            L_1F55DD8:
            if (this.people == 0) goto L_1F56090;
            t3 = System.Collections.Generic.List<object>.get_Item(this.people, x22);
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = t3;
                goto L_1F56090;
            }
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) = (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10) == 0) {
                x0 = t3;
                goto L_1F56090;
            }
            if (MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x18) >= MEM32(MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10) + 0x18)) {
                x1 = t3;
                x25 = MEM64(MEM64(x0 + 0xB8));
                x9 = local_b0;
                goto L_1F55E44;
            }
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) = (MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10) + MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x18)) + 0x20) = t3;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10) + MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x18)) + 0x20), t3);
            if (killData != 0) goto L_1F55E5C;
            goto L_1F55F80;
            L_1F55E44:
            System.Collections.Generic.List<object>.AddWithResize(x25, x1);
            if (killData == 0) goto L_1F55F80;
            L_1F55E5C:
            local_20 = 0;
            local_28 = 0;
            local_18 = 0;
            if (this.people == 0) {
                x0 = this.people;
                goto L_1F56090;
            }
            t4 = System.Collections.Generic.List<object>.get_Item(this.people, x22);
            if (t4 == 0) {
                x0 = t4;
                goto L_1F56090;
            }
            local_28 = MEM64(t4 + 0x88);
            IL2CPP_WRITE_BARRIER(x23, MEM64(t4 + 0x88));
            if (this.people == 0) {
                x0 = this.people;
                goto L_1F56090;
            }
            t5 = System.Collections.Generic.List<object>.get_Item(this.people, x22);
            if (t5 == 0) {
                x0 = t5;
                goto L_1F56090;
            }
            local_18 = MEM32(t5 + 0xBC);
            if (this.people == 0) {
                x0 = this.people;
                goto L_1F56090;
            }
            t6 = System.Collections.Generic.List<object>.get_Item(this.people, x22);
            local_20 = t6;
            IL2CPP_WRITE_BARRIER(x24, t6);
            local_0 = MEM32(t5 + 0xBC);
            local_10 = MEM64(t4 + 0x88);
            if (MEM64(killData + 0x20) == 0) goto L_1F56090;
            local_30 = MEM32(t5 + 0xBC);
            local_40 = MEM64(t4 + 0x88);
            MEM32(MEM64(killData + 0x20) + 0x1C) = (MEM32(MEM64(killData + 0x20) + 0x1C) + 1);
            if (MEM64(MEM64(killData + 0x20) + 0x10) == 0) goto L_1F56090;
            if (MEM64(MEM64(killData + 0x20) + 0x18) >= MEM32(MEM64(MEM64(killData + 0x20) + 0x10) + 0x18)) {
                x10 = methodof(System.Collections.Generic.List<KilledPerson>.Add());
                x25 = MEM64(killData + 0x20);
                goto L_1F55F58;
            }
            MEM32(MEM64(killData + 0x20) + 0x18) = (MEM64(MEM64(killData + 0x20) + 0x18) + 1);
            MEM64((MEM64(MEM64(killData + 0x20) + 0x10) + (MEM64(MEM64(killData + 0x20) + 0x18) * 0x18)) + 0x30) = MEM64(t4 + 0x88);
            MEM64((MEM64(MEM64(killData + 0x20) + 0x10) + (MEM64(MEM64(killData + 0x20) + 0x18) * 0x18)) + 0x20) = MEM32(t5 + 0xBC);
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(killData + 0x20) + 0x10) + (MEM64(MEM64(killData + 0x20) + 0x18) * 0x18)) + 0x28), 0);
            goto L_1F55F80;
            L_1F55F58:
            local_50 = MEM32(t5 + 0xBC);
            local_60 = MEM64(t4 + 0x88);
            System.Collections.Generic.List<KilledPerson>.AddWithResize(x25, (sp + 0x50));
            L_1F55F80:
            if (this.people != 0) {
                x0 = this.people;
                x22 = (x22 + 1);
                goto L_1F55D80;
            }
            x0 = this.people;
            goto L_1F56090;
            L_1F55F90:
            x21 = 0;
            L_1F55F94:
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x0 = MEM64(x26);
                goto L_1F55FA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x0 = MEM64(x26);
            L_1F55FA8:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_1F56090;
            if (x21 >= MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18)) goto L_1F56070;
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x22 = this.engine;
                goto L_1F55FD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x22 = this.engine;
            L_1F55FD4:
            t7 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t7 & 1) == 0) goto L_1F56030;
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x0 = MEM64(x26);
                x22 = this.engine;
                goto L_1F56000;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x0 = MEM64(x26);
            x22 = this.engine;
            L_1F56000:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_1F56090;
            }
            t8 = System.Collections.Generic.List<object>.get_Item(MEM64(MEM64(x0 + 0xB8)), x21);
            if (x22 == 0) {
                x0 = t8;
                goto L_1F56090;
            }
            Pixelfactor.IP.Engine.EngineASX.NotifyPilotAboutToBeKilled(x22, t8, attackingFaction);
            L_1F56030:
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x0 = MEM64(x26);
                goto L_1F56044;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x0 = MEM64(x26);
            L_1F56044:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_1F56090;
            }
            t9 = System.Collections.Generic.List<object>.get_Item(MEM64(MEM64(x0 + 0xB8)), x21);
            if (t9 == 0) {
                x0 = t9;
                goto L_1F56090;
            }
            Pixelfactor.IP.Engine.Person.TryKill(t9);
            x21 = (x21 + 1);
            goto L_1F55F94;
            L_1F56070:
            return;
            L_1F56090:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F56094 Offset: 0x1F56094
        public void KillDockedShips(KillData killData)
        {
            if ((*(0x3B0ADD7) & 1) != 0) {
                x1 = killData;
                x19 = killData;
                x20 = this;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1F560E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>.ToArray()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ADD7) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1F560E0:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = this.hangarComponent;
                goto L_1F560F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = this.hangarComponent;
            L_1F560F4:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_1F561E4;
            if (this.hangarComponent == 0) {
                x0 = this.hangarComponent;
                goto L_1F561F8;
            }
            t2 = Pixelfactor.IP.Engine.UnitHangar.get_DockedUnitCount(this.hangarComponent);
            if (t2 < 1) goto L_1F561E4;
            if (this.hangarComponent == 0) {
                x0 = t2;
                goto L_1F561F8;
            }
            if (MEM64(this.hangarComponent + 0x30) == 0) {
                x0 = MEM64(this.hangarComponent + 0x30);
                goto L_1F561F8;
            }
            t3 = System.Collections.Generic.List<object>.ToArray(MEM64(this.hangarComponent + 0x30));
            if (t3 == 0) {
                x0 = t3;
                goto L_1F561F8;
            }
            if (MEM32(t3 + 0x18) < 1) goto L_1F561E4;
            x0 = t3;
            x20 = t3;
            x24 = 0;
            x8 = MEM32(t3 + 0x18);
            L_1F56154:
            if (x24 >= x8) goto L_1F561FC;
            if (MEM64((x20 + x24) + 0x20) == 0) goto L_1F561F8;
            if (MEM64(MEM64((x20 + x24) + 0x20) + 0x188) == 0) goto L_1F561F8;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64((x20 + x24) + 0x20);
                x22 = MEM64(MEM64(MEM64((x20 + x24) + 0x20) + 0x188) + 0x90);
                goto L_1F56184;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64((x20 + x24) + 0x20);
            x22 = MEM64(MEM64(MEM64((x20 + x24) + 0x20) + 0x188) + 0x90);
            L_1F56184:
            t4 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t4 & 1) == 0) goto L_1F561A4;
            if (x22 == 0) {
                x0 = t4;
                goto L_1F561F8;
            }
            if (MEM8(x22 + 0x2C) == 0) {
                x0 = t4;
                goto L_1F561C0;
            }
            L_1F561A4:
            t5 = Pixelfactor.IP.Engine.UnitComponentHolder.UndockIfDocked(x21);
            x0 = t5;
            L_1F561AC:
            if ((x24 + 1) < MEM32(x20 + 0x18)) {
                x24 = (x24 + 1);
                x8 = MEM32(x20 + 0x18);
                goto L_1F56154;
            }
            goto L_1F561E4;
            L_1F561C0:
            if (MEM8(x22 + 0x18) == 0) goto L_1F561A4;
            if (killData == 0) goto L_1F561F8;
            Pixelfactor.IP.Engine.DestructableUnit.KillNestedUnit(x22, MEM64(killData + 0x18), MEM64(killData + 0x10), killData);
            goto L_1F561AC;
            L_1F561E4:
            return;
            L_1F561F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F561FC:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x1F53CA0 Offset: 0x1F53CA0
        public int UndockAllDockedUnits()
        {
            if ((*(0x3B0ADD8) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F53CE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>.ToArray()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ADD8) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F53CE0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.hangarComponent;
                goto L_1F53CF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.hangarComponent;
            L_1F53CF4:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F53D88;
            if (this.hangarComponent == 0) {
                x0 = this.hangarComponent;
                goto L_1F53D9C;
            }
            t2 = Pixelfactor.IP.Engine.UnitHangar.get_DockedUnitCount(this.hangarComponent);
            if (t2 < 1) goto L_1F53D88;
            if (this.hangarComponent == 0) {
                x0 = t2;
                goto L_1F53D9C;
            }
            if (MEM64(this.hangarComponent + 0x30) == 0) {
                x0 = MEM64(this.hangarComponent + 0x30);
                goto L_1F53D9C;
            }
            t3 = System.Collections.Generic.List<object>.ToArray(MEM64(this.hangarComponent + 0x30));
            if (t3 == 0) {
                x0 = t3;
                goto L_1F53D9C;
            }
            if (MEM32(t3 + 0x18) < 1) goto L_1F53D88;
            x0 = t3;
            x19 = t3;
            x20 = 0;
            x8 = MEM32(t3 + 0x18);
            L_1F53D54:
            if (x20 >= x8) goto L_1F53DA0;
            if (MEM64((x19 + x20) + 0x20) == 0) {
                x0 = MEM64((x19 + x20) + 0x20);
                goto L_1F53D9C;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.SetDockedInHangarBay(MEM64((x19 + x20) + 0x20), 0, 1);
            if ((x20 + 1) < MEM32(x19 + 0x18)) {
                x20 = (x20 + 1);
                x8 = MEM32(x19 + 0x18);
                goto L_1F53D54;
            }
            x20 = (x20 + 1);
            goto L_1F53D8C;
            L_1F53D88:
            x20 = 0;
            L_1F53D8C:
            return x20;
            L_1F53D9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F53DA0:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x1F58C38 Offset: 0x1F58C38
        public float CalculateDetectionRange(float detectionRange)
        {
            if ((*(0x3B0ADD9) & 1) != 0) {
                f8 = f0;
                x1 = detectionRange;
                x19 = this;
                goto L_1F58C78;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ADD9) = 1;
            f8 = f0;
            L_1F58C78:
            if (this.unit == 0) {
                x0 = this.unit;
                goto L_1F58E50;
            }
            t1 = Pixelfactor.IP.Engine.Unit.get_UnitType(this.unit);
            if (t1 != 1) {
                f9 = ?;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F58CD8;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                f9 = ?;
                x20 = this.EngineComponent;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F58CB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            f9 = ?;
            x20 = this.EngineComponent;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F58CB0:
            t2 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t2 & 1) != 0) goto L_1F58CD4;
            if (this.EngineComponent == 0) {
                x0 = t2;
                goto L_1F58E50;
            }
            if (MEM8(this.EngineComponent + 0x48) != 0) goto L_1F58CD8;
            L_1F58CD4:
            f9 = ?;
            L_1F58CD8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.ShieldComponent;
                goto L_1F58CEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.ShieldComponent;
            L_1F58CEC:
            t3 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t3 & 1) != 0) goto L_1F58D10;
            if (this.ShieldComponent == 0) {
                x0 = t3;
                goto L_1F58E50;
            }
            if (MEM8(this.ShieldComponent + 0x48) != 0) goto L_1F58D1C;
            L_1F58D10:
            f9 = (f9 + *(0x2B429A0));
            L_1F58D1C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.PowerGenerator;
                goto L_1F58D30;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.PowerGenerator;
            L_1F58D30:
            t4 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t4 & 1) != 0) goto L_1F58D54;
            if (this.PowerGenerator == 0) {
                x0 = t4;
                goto L_1F58E50;
            }
            if (MEM8(this.PowerGenerator + 0x48) != 0) goto L_1F58D5C;
            L_1F58D54:
            f9 = (f9 + ?);
            L_1F58D5C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.CloakComponent;
                goto L_1F58D70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.CloakComponent;
            L_1F58D70:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) goto L_1F58DAC;
            if (this.CloakComponent == 0) {
                x0 = this.CloakComponent;
                goto L_1F58E50;
            }
            t6 = Pixelfactor.IP.Engine.UnitComponents.CloakComponent.GetDetectionRangeMultiplier(this.CloakComponent);
            if (MEM32(this.CloakComponent + 0x8C) != 2) {
                f8 = ((f9 * t6) * f8);
                goto L_1F58DB0;
            }
            f8 = ((f9 * t6) * f8);
            goto L_1F58E3C;
            L_1F58DAC:
            f8 = (f9 * f8);
            L_1F58DB0:
            t7 = UnityEngine.Time.get_time();
            if (t7 >= 0) goto L_1F58E3C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F58DE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F58DE4:
            if (*(0x3B07B16) != 0) goto L_1F58E04;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F58E04:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1F58E18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1F58E18:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F58E50;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F58E50;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) == 0) goto L_1F58E50;
            f8 = (f8 + MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) + 0x40));
            L_1F58E3C:
            return x0;
            L_1F58E50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F556DC Offset: 0x1F556DC
        private AudioSource GetShieldHitAudio()
        {
            if ((*(0x3B0ADDA) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F55708;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ADDA) = 1;
            L_1F55708:
            if (this.unit == 0) goto L_1F5576C;
            if (MEM64(this.unit + 0x70) == 0) goto L_1F5576C;
            if (MEM64(MEM64(this.unit + 0x70) + 0x30) == 0) goto L_1F5576C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(this.unit + 0x70) + 0x30) + 0x90);
                goto L_1F5573C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(MEM64(this.unit + 0x70) + 0x30) + 0x90);
            L_1F5573C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) != 0) goto L_1F5575C;
            if (this.engine == 0) {
                x0 = t1;
                goto L_1F5576C;
            }
            x20 = MEM64(this.engine + 0x418);
            L_1F5575C:
            return x20;
            L_1F5576C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F55770 Offset: 0x1F55770
        private AudioSource GetShieldDownAudio()
        {
            if ((*(0x3B0ADDB) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F5579C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ADDB) = 1;
            L_1F5579C:
            if (this.unit == 0) goto L_1F55800;
            if (MEM64(this.unit + 0x70) == 0) goto L_1F55800;
            if (MEM64(MEM64(this.unit + 0x70) + 0x30) == 0) goto L_1F55800;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(this.unit + 0x70) + 0x30) + 0x88);
                goto L_1F557D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(MEM64(this.unit + 0x70) + 0x30) + 0x88);
            L_1F557D0:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) != 0) goto L_1F557F0;
            if (this.engine == 0) {
                x0 = t1;
                goto L_1F55800;
            }
            x20 = MEM64(this.engine + 0x410);
            L_1F557F0:
            return x20;
            L_1F55800:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F558D8 Offset: 0x1F558D8
        private AudioSource GetShieldUpAudio()
        {
            if ((*(0x3B0ADDC) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F55904;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ADDC) = 1;
            L_1F55904:
            if (this.unit == 0) goto L_1F55968;
            if (MEM64(this.unit + 0x70) == 0) goto L_1F55968;
            if (MEM64(MEM64(this.unit + 0x70) + 0x30) == 0) goto L_1F55968;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(this.unit + 0x70) + 0x30) + 0xA0);
                goto L_1F55938;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(MEM64(this.unit + 0x70) + 0x30) + 0xA0);
            L_1F55938:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) != 0) goto L_1F55958;
            if (this.engine == 0) {
                x0 = t1;
                goto L_1F55968;
            }
            x20 = MEM64(this.engine + 0x420);
            L_1F55958:
            return x20;
            L_1F55968:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F4F84C Offset: 0x1F4F84C
        internal void OnPilotChanged(Person oldPilot)
        {
            if ((*(0x3B0ADDD) & 1) != 0) {
                x1 = oldPilot;
                x19 = this;
                x20 = oldPilot;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1F4F888;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ADDD) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1F4F888:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1F4F898;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1F4F898:
            t1 = UnityEngine.Object.op_Inequality(oldPilot, 0);
            if ((t1 & 1) == 0) goto L_1F4F930;
            if (oldPilot == 0) {
                x0 = t1;
                goto L_1F4FA20;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(oldPilot + 0x58);
                goto L_1F4F8C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(oldPilot + 0x58);
            L_1F4F8C4:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1F4F920;
            if (MEM64(oldPilot + 0x58) == 0) {
                x0 = t2;
                goto L_1F4FA20;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(MEM64(oldPilot + 0x58) + 0x18);
                x22 = this.unit;
                goto L_1F4F8F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(MEM64(oldPilot + 0x58) + 0x18);
            x22 = this.unit;
            L_1F4F8F8:
            t3 = UnityEngine.Object.op_Equality(x21, x22);
            if ((t3 & 1) == 0) goto L_1F4F920;
            if (MEM64(oldPilot + 0x58) == 0) {
                x0 = MEM64(oldPilot + 0x58);
                goto L_1F4FA20;
            }
            Pixelfactor.IP.Engine.NpcPilot.set_CurrentUnit(MEM64(oldPilot + 0x58), 0);
            L_1F4F920:
            Pixelfactor.IP.Engine.Person.NotifyPilotStatusChanged(oldPilot, this);
            L_1F4F930:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.pilotPerson;
                goto L_1F4F944;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.pilotPerson;
            L_1F4F944:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_1F4F9FC;
            if (this.pilotPerson == 0) {
                x0 = this.pilotPerson;
                goto L_1F4FA20;
            }
            Pixelfactor.IP.Engine.Person.Init(this.pilotPerson);
            if (this.pilotPerson == 0) goto L_1F4FA20;
            if (this.unit == 0) {
                x0 = this.unit;
                goto L_1F4FA20;
            }
            Pixelfactor.IP.Engine.Unit.set_Faction(this.unit, MEM64(this.pilotPerson + 0x88));
            if (this.pilotPerson == 0) {
                x0 = this.pilotPerson;
                goto L_1F4FA20;
            }
            Pixelfactor.IP.Engine.Person.set_CurrentUnit(this.pilotPerson, this.unit);
            if (this.pilotPerson == 0) goto L_1F4FA20;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(this.pilotPerson + 0x58);
                goto L_1F4F9B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(this.pilotPerson + 0x58);
            L_1F4F9B4:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) goto L_1F4F9E4;
            if (this.pilotPerson == 0) {
                x0 = t5;
                goto L_1F4FA20;
            }
            if (MEM64(this.pilotPerson + 0x58) == 0) {
                x0 = MEM64(this.pilotPerson + 0x58);
                goto L_1F4FA20;
            }
            Pixelfactor.IP.Engine.NpcPilot.set_CurrentUnitComponents(MEM64(this.pilotPerson + 0x58), this);
            L_1F4F9E4:
            if (this.pilotPerson == 0) {
                x0 = this.pilotPerson;
                goto L_1F4FA20;
            }
            Pixelfactor.IP.Engine.Person.NotifyPilotStatusChanged(this.pilotPerson, this);
            goto L_1F4FA04;
            L_1F4F9FC:
            Pixelfactor.IP.Engine.UnitComponentHolder.RemovePilotControl(this);
            L_1F4FA04:
            t6 = UnityEngine.Time.get_time();
            this.timePilotStatusChanged = t6;
            return;
            L_1F4FA20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F58E54 Offset: 0x1F58E54
        public float get_TimePilotStatusChanged()
        {
            return this;
        }

        // RVA: 0x1F56B88 Offset: 0x1F56B88
        private void SetParentToDockingBay()
        {
            t1 = UnityEngine.Component.get_gameObject(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F56C50;
            }
            t2 = UnityEngine.GameObject.get_transform(t1);
            if (this.dockedInHangarBay == 0) {
                x0 = t2;
                goto L_1F56C50;
            }
            t3 = UnityEngine.Component.get_gameObject(this.dockedInHangarBay);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F56C50;
            }
            t4 = UnityEngine.GameObject.get_transform(t3);
            if (t2 == 0) {
                x0 = t4;
                goto L_1F56C50;
            }
            UnityEngine.Transform.SetParent(t2, t4, 1);
            t5 = UnityEngine.Component.get_gameObject(this);
            if (t5 == 0) {
                x0 = t5;
                goto L_1F56C50;
            }
            t6 = UnityEngine.GameObject.get_transform(t5);
            if (*(0x3B0666F) != 0) {
                x0 = t6;
                x19 = t6;
                goto L_1F56C20;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            x19 = t6;
            L_1F56C20:
            if (x19 == 0) goto L_1F56C50;
            UnityEngine.Transform.set_localPosition(x19, 0); // tail call
            return;
            L_1F56C50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F50C9C Offset: 0x1F50C9C
        private void RemoveShipNameIndex()
        {
            if ((*(0x3B0ADDE) & 1) != 0) {
                x19 = this;
                goto L_1F50CC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ADDE) = 1;
            L_1F50CC8:
            if (((this.shipNameId >> 31) & 1) != 0) goto L_1F50D54;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.engine;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F50CEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.engine;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F50CEC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F50D4C;
            if (this.engine == 0) {
                x0 = t1;
                goto L_1F50D60;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this.engine + 0x5F0);
                goto L_1F50D1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this.engine + 0x5F0);
            L_1F50D1C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F50D4C;
            if (this.engine == 0) {
                x0 = t2;
                goto L_1F50D60;
            }
            if (MEM64(this.engine + 0x5F0) == 0) {
                x0 = MEM64(this.engine + 0x5F0);
                goto L_1F50D60;
            }
            Pixelfactor.IP.Engine.ShipNames.UnreserveShipName(MEM64(this.engine + 0x5F0), this.shipNameId);
            L_1F50D4C:
            this.shipNameId = -1;
            L_1F50D54:
            return;
            L_1F50D60:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F58E5C Offset: 0x1F58E5C
        public bool get_IsUnderConstruction()
        {
            return (this.constructionState == 1 ? 1 : 0);
        }

        // RVA: 0x1F53ED8 Offset: 0x1F53ED8
        public bool get_IsUnderConstructionOrDismantling()
        {
            return (this.constructionState != 0 ? 1 : 0);
        }

        // RVA: 0x1F58E6C Offset: 0x1F58E6C
        public ConstructionState get_ConstructionState()
        {
            return this.constructionState;
        }

        // RVA: 0x1F58E74 Offset: 0x1F58E74
        public void set_ConstructionState(ConstructionState value)
        {
            this.constructionState = value;
            return;
        }

        // RVA: 0x1F58E7C Offset: 0x1F58E7C
        public float get_ConstructionProgress()
        {
            return this;
        }

        // RVA: 0x1F55138 Offset: 0x1F55138
        public void set_ConstructionProgress(float value)
        {
            this.constructionProgress = (f0 >= 0 ? min(f0, ?) : 0);
            return;
        }

        // RVA: 0x1F58E84 Offset: 0x1F58E84
        public void CompleteConstruction()
        {
            this.constructionProgress = 0x3f800000;
            if (this.engine == 0) {
                x0 = this;
                goto L_1F58EB0;
            }
            Pixelfactor.IP.Engine.EngineASX.NotifyUnitConstructionFinished(this.engine, this.unit, 0); // tail call
            return;
            L_1F58EB0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F58EB4 Offset: 0x1F58EB4
        public void StartConstruction()
        {
            this.constructionProgress = 0x100000000;
        }

        // RVA: 0x1F58F3C Offset: 0x1F58F3C
        public void CompleteDismantling()
        {
            if ((*(0x3B0ADDF) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F58F70;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0ADDF) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F58F70:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F58F80;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F58F80:
            if (*(0x3B067FB) != 0) goto L_1F58FA0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F58FA0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F58FB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F58FB4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F58FF4;
            }
            Pixelfactor.IP.Engine.EngineASX.NotifyUnitFinishingDismantling(MEM64(MEM64(x0 + 0xB8) + 0x10), this.unit);
            Pixelfactor.IP.Engine.UnitComponentHolder.RefundCreditsPostDismantling(this);
            Pixelfactor.IP.Engine.UnitComponentHolder.MovePeopleFromDismantledUnit(this);
            if (this.unit == 0) {
                x0 = this.unit;
                goto L_1F58FF4;
            }
            Pixelfactor.IP.Engine.Unit.SafeDestroy(this.unit); // tail call
            return;
            L_1F58FF4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F58FF8 Offset: 0x1F58FF8
        private void RefundCreditsPostDismantling()
        {
            if ((*(0x3B0ADE0) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F5903C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ADE0) = 1;
            L_1F5903C:
            if (this.unit == 0) goto L_1F59238;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.unit + 0xA8);
                goto L_1F59060;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.unit + 0xA8);
            L_1F59060:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F59220;
            if (this.unit == 0) {
                x0 = this.unit;
                goto L_1F59238;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_UnitType(this.unit);
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = t2;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F590A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = t2;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F590A4:
            if (*(0x3B07B16) != 0) goto L_1F590C4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F590C4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F590D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F590D8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F59238;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F59238;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) == 0) goto L_1F59238;
            if (this.unit == 0) {
                x0 = this.unit;
                goto L_1F59238;
            }
            t3 = Pixelfactor.IP.Engine.Unit.CalculateCurrentMoneyValue(this.unit, 1, 1);
            if (*(0x3B06C10) != 0) {
                f8 = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0)[(x20 == 2 ? 0xc0 : 0xc4)]);
                f9 = (float)(t3);
                goto L_1F59144;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06C10) = 1;
            f8 = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0)[(x20 == 2 ? 0xc0 : 0xc4)]);
            f9 = (float)(t3);
            L_1F59144:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f9 = (f8 * f9);
                x0 = typeof(System.Math);
                goto L_1F59160;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f9 = (f8 * f9);
            L_1F59160:
            t4 = modf((sp + 0x38));
            if (f9 >= 0) {
                f8 = ((int)(f9));
                x0 = t4;
                goto L_1F59190;
            }
            if (f0 != ?) {
                f1 = ?;
                f8 = ((int)(f9));
                x0 = t4;
                goto L_1F591B8;
            }
            f0 = local_38;
            f1 = ?;
            x0 = t4;
            goto L_1F591A4;
            L_1F59190:
            if (f0 != ?) {
                f1 = ?;
                goto L_1F591C4;
            }
            f0 = local_38;
            f1 = ?;
            L_1F591A4:
            f0 = ((((int)(f0)) & 1) == 0 ? f0 : (f0 + f1));
            goto L_1F591CC;
            L_1F591B8:
            f0 = ((int)((f8 + f1)));
            goto L_1F591CC;
            L_1F591C4:
            f0 = ((int)((f8 + f1)));
            L_1F591CC:
            if ((f0 == 0x7ff0000000000000 ? -0x80000000 : ((int)(f0))) < 1) goto L_1F59220;
            if (this.unit == 0) {
                x1 = (f0 == 0x7ff0000000000000 ? -0x80000000 : ((int)(f0)));
                goto L_1F59238;
            }
            if (MEM64(this.unit + 0xA8) == 0) {
                x0 = MEM64(this.unit + 0xA8);
                x1 = (f0 == 0x7ff0000000000000 ? -0x80000000 : ((int)(f0)));
                goto L_1F59238;
            }
            local_0 = 0;
            local_8 = 0;
            local_10 = 0;
            Pixelfactor.IP.Engine.Factions.Faction.ApplyTransaction(MEM64(this.unit + 0xA8), (f0 == 0x7ff0000000000000 ? -0x80000000 : ((int)(f0))), 0x10, 0, 0, 0, MEM64(this.unit + 0xE0), 0);
            L_1F59220:
            return;
            L_1F59238:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F594C4 Offset: 0x1F594C4
        public void StartDismantle()
        {
            if (this.constructionState == 2) {
                x19 = this;
                goto L_1F594E0;
            }
            this.constructionState = 2;
            L_1F594E0:
            t1 = Pixelfactor.IP.Engine.UnitComponentHolder.get_IsFullyDecloaked(this);
            if ((t1 & 1) != 0) goto L_1F594FC;
            if (this.CloakComponent == 0) {
                x0 = this.CloakComponent;
                goto L_1F59518;
            }
            Pixelfactor.IP.Engine.UnitComponents.CloakComponent.StartDecloak(this.CloakComponent);
            L_1F594FC:
            Pixelfactor.IP.Engine.UnitComponentHolder.MovePeopleFromDismantledUnit(this);
            Pixelfactor.IP.Engine.UnitComponentHolder.UndockAllDockedUnits(this);
            Pixelfactor.IP.Engine.UnitComponentHolder.CancelAllComponentUpgrades(this); // tail call
            return;
            L_1F59518:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F5923C Offset: 0x1F5923C
        private void MovePeopleFromDismantledUnit()
        {
            if ((*(0x3B0ADE1) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F59294;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Person>.ToArray()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Person>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ADE1) = 1;
            L_1F59294:
            if (this.unit == 0) goto L_1F594BC;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.unit + 0xA8);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F592B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.unit + 0xA8);
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F592B8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1F5939C;
            }
            if (this.unit == 0) {
                x0 = t1;
                goto L_1F594BC;
            }
            if (MEM64(this.unit + 0xA8) == 0) {
                x0 = t1;
                goto L_1F594BC;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this.unit + 0xA8) + 0x1A0);
                goto L_1F592F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(this.unit + 0xA8) + 0x1A0);
            L_1F592F0:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F5939C;
            }
            if (this.unit == 0) {
                x0 = t2;
                goto L_1F594BC;
            }
            if (MEM64(this.unit + 0xA8) == 0) {
                x0 = t2;
                goto L_1F594BC;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this.unit + 0xA8) + 0x88);
                goto L_1F59328;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(this.unit + 0xA8) + 0x88);
            L_1F59328:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F5939C;
            }
            if (this.unit == 0) {
                x0 = t3;
                goto L_1F594BC;
            }
            if (MEM64(this.unit + 0xA8) == 0) {
                x0 = t3;
                goto L_1F594BC;
            }
            if (MEM64(MEM64(this.unit + 0xA8) + 0x88) == 0) {
                x0 = t3;
                goto L_1F594BC;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.unit;
                x21 = MEM64(MEM64(MEM64(this.unit + 0xA8) + 0x88) + 0x68);
                goto L_1F59368;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.unit;
            x21 = MEM64(MEM64(MEM64(this.unit + 0xA8) + 0x88) + 0x68);
            L_1F59368:
            t4 = UnityEngine.Object.op_Equality(x21, x20);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1F5939C;
            }
            if (this.unit == 0) {
                x0 = t4;
                goto L_1F594BC;
            }
            if (MEM64(this.unit + 0xA8) == 0) {
                x0 = t4;
                goto L_1F594BC;
            }
            if (MEM64(MEM64(this.unit + 0xA8) + 0x1A0) == 0) {
                x0 = MEM64(MEM64(this.unit + 0xA8) + 0x1A0);
                goto L_1F594BC;
            }
            Pixelfactor.IP.Engine.Factions.FactionAIBase.PlaceLeaderAtBestStation(MEM64(MEM64(this.unit + 0xA8) + 0x1A0));
            L_1F5939C:
            if (this.unit == 0) goto L_1F594BC;
            if (MEM64(this.unit + 0x88) == 0) goto L_1F594BC;
            if (MEM64(MEM64(this.unit + 0x88) + 0xE0) == 0) {
                x0 = MEM64(MEM64(this.unit + 0x88) + 0xE0);
                goto L_1F594BC;
            }
            if (MEM32(MEM64(MEM64(this.unit + 0x88) + 0xE0) + 0x18) < 1) goto L_1F594A8;
            t5 = System.Collections.Generic.List<object>.ToArray(MEM64(MEM64(this.unit + 0x88) + 0xE0));
            if (t5 == 0) {
                x0 = t5;
                goto L_1F594BC;
            }
            if (MEM32(t5 + 0x18) < 1) goto L_1F594A8;
            x0 = t5;
            x19 = t5;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x22 = 0;
            x23 = 0x3b06000;
            x24 = 1;
            x8 = MEM32(t5 + 0x18);
            L_1F593F8:
            if (x22 >= x8) goto L_1F594C0;
            if (MEM64((x19 + x22) + 0x20) == 0) goto L_1F594BC;
            t6 = Pixelfactor.IP.Engine.Person.get_IsLocalPlayer(MEM64((x19 + x22) + 0x20));
            if ((t6 & 1) == 0) {
                x21 = MEM64((x19 + x22) + 0x20);
                goto L_1F59488;
            }
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x21 = MEM64((x19 + x22) + 0x20);
                goto L_1F5942C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x21 = MEM64((x19 + x22) + 0x20);
            L_1F5942C:
            if (MEM8(x23 + 0x7FB) != 0) goto L_1F59440;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x23 + 0x7FB) = x24;
            L_1F59440:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F59454;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F59454:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F594BC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678);
                goto L_1F594BC;
            }
            t7 = Pixelfactor.IP.Engine.WorldBase.TryRespawn(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678), x21);
            if ((t7 & 1) != 0) {
                x0 = t7;
                goto L_1F59498;
            }
            t8 = Pixelfactor.IP.Engine.Person.TryKill(x21);
            x0 = t8;
            goto L_1F59498;
            L_1F59488:
            Pixelfactor.IP.Engine.Person.set_CurrentUnit(x21, 0);
            L_1F59498:
            if ((x22 + 1) < MEM32(x19 + 0x18)) {
                x22 = (x22 + 1);
                x8 = MEM32(x19 + 0x18);
                goto L_1F593F8;
            }
            L_1F594A8:
            return;
            L_1F594BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F594C0:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x1F58EC0 Offset: 0x1F58EC0
        public void SetHealthForConstructionProgress()
        {
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1F58F38;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(this.engine);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F58F38;
            }
            if (this.engine == 0) {
                x0 = t1;
                goto L_1F58F38;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(this.engine);
            if (t2 == 0) {
                x0 = t2;
                goto L_1F58F38;
            }
            if (this.unit == 0) {
                x0 = t2;
                goto L_1F58F38;
            }
            if (MEM64(this.unit + 0x90) == 0) {
                x0 = t2;
                goto L_1F58F38;
            }
            Pixelfactor.IP.Engine.DestructableUnit.set_HealthNormalized(MEM64(this.unit + 0x90), 0); // tail call
            return;
            L_1F58F38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F52770 Offset: 0x1F52770
        public void TickConstruction(float elapsedTime)
        {
            if (this.engine == 0) {
                x0 = this.engine;
                x1 = elapsedTime;
                goto L_1F52860;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(this.engine);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F52860;
            }
            if (this.unit == 0) {
                x0 = t1;
                goto L_1F52860;
            }
            if (MEM64(this.unit + 0xE0) == 0) {
                x0 = t1;
                goto L_1F52860;
            }
            if (MEM64(this.unit + 0x90) == 0) {
                x0 = t1;
                goto L_1F52860;
            }
            this.constructionProgress = (this.constructionProgress + (((f0 / MEM32(t1 + 0x28C)) * MEM32(MEM64(this.unit + 0xE0) + 0xD0)) / MEM32(MEM64(this.unit + 0x90) + 0x3C)));
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1F52860;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(this.engine);
            if (t2 == 0) {
                x0 = t2;
                goto L_1F52860;
            }
            MEM32(MEM64(this.unit + 0x90) + 0x38) = (MEM32(MEM64(this.unit + 0x90) + 0x38) + (((f0 / MEM32(t1 + 0x28C)) * MEM32(MEM64(this.unit + 0xE0) + 0xD0)) * (? - MEM32(t2 + 0x294))));
            if (this.unit == 0) {
                x0 = t2;
                goto L_1F52860;
            }
            if (MEM64(this.unit + 0x90) == 0) {
                x0 = t2;
                goto L_1F52860;
            }
            if (MEM32(MEM64(this.unit + 0x90) + 0x38) <= MEM32(MEM64(this.unit + 0x90) + 0x3C)) {
                f0 = ?;
                x19 = this;
                goto L_1F52828;
            }
            MEM32(MEM64(this.unit + 0x90) + 0x38) = MEM32(MEM64(this.unit + 0x90) + 0x3C);
            f0 = ?;
            L_1F52828:
            if (this.constructionProgress >= f0) goto L_1F52848;
            return;
            L_1F52848:
            Pixelfactor.IP.Engine.UnitComponentHolder.CompleteConstruction(this); // tail call
            return;
            L_1F52860:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F52864 Offset: 0x1F52864
        public void TickDismantling(float elapsedTime)
        {
            if (this.engine == 0) {
                x0 = this.engine;
                x1 = elapsedTime;
                goto L_1F528E8;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(this.engine);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F528E8;
            }
            if (this.unit == 0) {
                x0 = t1;
                goto L_1F528E8;
            }
            if (MEM64(this.unit + 0xE0) == 0) {
                x0 = t1;
                goto L_1F528E8;
            }
            if (MEM64(this.unit + 0x90) == 0) {
                x0 = t1;
                goto L_1F528E8;
            }
            this.constructionProgress = (this.constructionProgress - (((f0 / MEM32(t1 + 0x290)) * MEM32(MEM64(this.unit + 0xE0) + 0xD0)) / MEM32(MEM64(this.unit + 0x90) + 0x3C)));
            if ((this.constructionProgress - (((f0 / MEM32(t1 + 0x290)) * MEM32(MEM64(this.unit + 0xE0) + 0xD0)) / MEM32(MEM64(this.unit + 0x90) + 0x3C))) <= 0) {
                x19 = this;
                goto L_1F528D8;
            }
            return;
            L_1F528D8:
            Pixelfactor.IP.Engine.UnitComponentHolder.CompleteDismantling(this); // tail call
            return;
            L_1F528E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F596D8 Offset: 0x1F596D8
        public void RefreshIsModded()
        {
            t1 = Pixelfactor.IP.Engine.UnitComponentHolder.CalculateIsModded(this);
            this.isModified = (t1 & 1);
            return;
        }

        // RVA: 0x1F596F4 Offset: 0x1F596F4
        public bool CalculateIsModded()
        {
            if ((*(0x3B0ADE2) & 1) != 0) {
                x19 = this;
                goto L_1F59748;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBay>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBay>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBay>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentBay>.GetEnumerator()));
            *(0x3B0ADE2) = 1;
            L_1F59748:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.bays == 0) {
                x0 = this.bays;
                goto L_1F597E0;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.bays);
            x0 = t1;
            x19 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentBay>.Dispose()));
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentBay>.MoveNext()));
            L_1F5977C:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F597AC;
            }
            if (0 == 0) {
                x0 = 0;
                goto L_1F597DC;
            }
            t3 = Pixelfactor.IP.Engine.UnitComponents.ComponentBay.get_IsModded(0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F5977C;
            }
            x0 = t3;
            x20 = 1;
            x21 = 4;
            goto L_1F597B4;
            L_1F597AC:
            x20 = 0;
            x21 = 5;
            L_1F597B4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1F597C0:
            return ((x21 == 4 ? 1 : 0) & x20);
            L_1F597DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F597E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F597EC;
            L_1F597EC:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F59828;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) != 0) {
                x20 = MEM64(t4);
                goto L_1F59830;
            }
            x20 = MEM64(t4);
            x21 = 0;
            goto L_1F597C0;
            L_1F59828:
            x20 = 0;
            goto L_1F5983C;
            L_1F59830:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_1F5983C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1F5985C;
            _Unwind_Resume(x19);
            L_1F5985C:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F55BEC Offset: 0x1F55BEC
        public NpcPilot get_PilotNpc()
        {
            if ((*(0x3B0ADE3) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F55C20;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ADE3) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F55C20:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.pilotPerson;
                goto L_1F55C34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.pilotPerson;
            L_1F55C34:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = 0;
                goto L_1F55C5C;
            }
            if (this.pilotPerson == 0) {
                x0 = 0;
                goto L_1F55C68;
            }
            x0 = MEM64(this.pilotPerson + 0x58);
            L_1F55C5C:
            return x0;
            L_1F55C68:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F59868 Offset: 0x1F59868
        public void set_PilotNpc(NpcPilot value)
        {
            if ((*(0x3B0ADE4) & 1) != 0) {
                x1 = value;
                x19 = this;
                x20 = value;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F598A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ADE4) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F598A4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1F598B4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1F598B4:
            t1 = UnityEngine.Object.op_Implicit(value);
            if ((t1 & 1) == 0) goto L_1F598D0;
            if (value == 0) {
                x0 = t1;
                x1 = 0;
                goto L_1F598E4;
            }
            L_1F598D0:
            Pixelfactor.IP.Engine.UnitComponentHolder.set_PilotPerson(this, MEM64(value + 0x58)); // tail call
            return;
            L_1F598E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F566D8 Offset: 0x1F566D8
        public bool get_IsDockable()
        {
            if ((*(0x3B0ADE5) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F56704;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ADE5) = 1;
            L_1F56704:
            if (this.unit == 0) goto L_1F56760;
            if (MEM8(this.unit + 0x30) == 0) goto L_1F5671C;
            if (this.constructionState == 0) goto L_1F5672C;
            L_1F5671C:
            return 0;
            L_1F5672C:
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = this.hangarComponent;
                goto L_1F56748;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = this.hangarComponent;
            L_1F56748:
            return UnityEngine.Object.op_Inequality(x19, 0); // tail call
            L_1F56760:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F598E8 Offset: 0x1F598E8
        public bool get_IsDockableAndNotDocked()
        {
            if ((*(0x3B0ADE6) & 1) != 0) {
                x19 = this;
                goto L_1F59914;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ADE6) = 1;
            L_1F59914:
            t1 = Pixelfactor.IP.Engine.UnitComponentHolder.get_IsDockable(this);
            if ((t1 & 1) == 0) goto L_1F59954;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = this.dockedInHangarBay;
                goto L_1F5993C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = this.dockedInHangarBay;
            L_1F5993C:
            return UnityEngine.Object.op_Equality(x19, 0); // tail call
            L_1F59954:
            return 0;
        }

        // RVA: 0x1F4FFF4 Offset: 0x1F4FFF4
        public void CancelFiringOnAllTurrets()
        {
            if ((*(0x3B0ADE7) & 1) != 0) {
                x19 = this;
                goto L_1F50048;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TurretComponent>.GetEnumerator()));
            *(0x3B0ADE7) = 1;
            L_1F50048:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.Turrets == 0) {
                x0 = this.Turrets;
                goto L_1F500DC;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.Turrets);
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.MoveNext()));
            L_1F5007C:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F500BC;
            }
            if (this == 0) {
                x0 = t2;
                goto L_1F500D8;
            }
            t3 = INDIRECT_CALL(MEM64(this.pilotCache + 0x308))(this, MEM64(this.pilotCache + 0x310), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F5007C;
            }
            Pixelfactor.IP.Engine.UnitComponents.TurretComponent.CancelFiring(this);
            goto L_1F5007C;
            L_1F500BC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1F500C8:
            return;
            L_1F500D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F500DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F500EC;
            L_1F500EC:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F50128;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) == 0) goto L_1F500C8;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x19 = x0;
            L_1F50128:
            x20 = 0;
            goto L_1F50134;
            L_1F50134:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1F50154;
            _Unwind_Resume(x19);
            L_1F50154:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F51978 Offset: 0x1F51978
        public UnitShipTrader FindShipTrader()
        {
            if ((*(0x3B0ADE8) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                x21 = &slot(methodof(UnityEngine.Component.GetComponent<UnitShipTrader>()));
                goto L_1F519C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<UnitShipTrader>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ADE8) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            x21 = &slot(methodof(UnityEngine.Component.GetComponent<UnitShipTrader>()));
            L_1F519C4:
            t1 = UnityEngine.Component.GetComponent<object>(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = t1;
                goto L_1F519E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = t1;
            L_1F519E8:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F51A10;
            }
            return x20;
            L_1F51A10:
            if (this.unit == 0) goto L_1F51A34;
            if (MEM64(this.unit + 0xE0) == 0) {
                x0 = MEM64(this.unit + 0xE0);
                goto L_1F51A34;
            }
            return UnityEngine.Component.GetComponent<object>(MEM64(this.unit + 0xE0)); // tail call
            L_1F51A34:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F59964 Offset: 0x1F59964
        public UnitShipTrader get_CustomShipTrader()
        {
            if ((*(0x3B0ADE9) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(UnityEngine.Component.GetComponent<UnitShipTrader>()));
                goto L_1F59998;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<UnitShipTrader>()));
            *(0x3B0ADE9) = 1;
            x21 = &slot(methodof(UnityEngine.Component.GetComponent<UnitShipTrader>()));
            L_1F59998:
            return UnityEngine.Component.GetComponent<object>(this); // tail call
        }

        // RVA: 0x1F599AC Offset: 0x1F599AC
        public UnitShipTrader get_ShipTrader()
        {
            return this.shipTrader;
        }

        // RVA: 0x1F599B4 Offset: 0x1F599B4
        public float get_Width()
        {
            if (this.unit == 0) {
                x0 = this;
                goto L_1F599DC;
            }
            if (MEM64(this.unit + 0xE0) == 0) goto L_1F599DC;
            if (MEM64(MEM64(this.unit + 0xE0) + 0x40) == 0) goto L_1F599DC;
            return this;
            L_1F599DC:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x1F599E0 Offset: 0x1F599E0
        public void RegisterWeaponsFire()
        {
            t1 = UnityEngine.Time.get_time();
            this.lastTimeFiredWeapons = t1;
            return;
        }

        // RVA: 0x1F599FC Offset: 0x1F599FC
        public UnitAutoTurretModule get_AutoTurretModule()
        {
            return this.autoTurretModule;
        }

        // RVA: 0x1F59A04 Offset: 0x1F59A04
        public void set_AutoTurretModule(UnitAutoTurretModule value)
        {
            this.autoTurretModule = value;
            IL2CPP_WRITE_BARRIER((this + 0x1a0), value); // tail call
            return;
        }

        // RVA: 0x1F59A14 Offset: 0x1F59A14
        public PointDefenceTurretModule get_PointDefenceTurretModule()
        {
            return this.pointDefenceTurretModule;
        }

        // RVA: 0x1F59A1C Offset: 0x1F59A1C
        public void set_PointDefenceTurretModule(PointDefenceTurretModule value)
        {
            this.pointDefenceTurretModule = value;
            IL2CPP_WRITE_BARRIER((this + 0x1a8), value); // tail call
            return;
        }

        // RVA: 0x1F59A2C Offset: 0x1F59A2C
        public void InitAutoTurretModuleIfNull()
        {
            if ((*(0x3B0ADEA) & 1) != 0) {
                x19 = this;
                goto L_1F59A58;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.AutoTurrets.UnitAutoTurretModule));
            *(0x3B0ADEA) = 1;
            L_1F59A58:
            if (this.autoTurretModule == 0) goto L_1F59A6C;
            return;
            L_1F59A6C:
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.AutoTurrets.UnitAutoTurretModule));
            if (x0 == 0) goto L_1F59AAC;
            Pixelfactor.IP.Engine.AutoTurrets.UnitAutoTurretModule.ctor(x0, this);
            this.autoTurretModule = x0;
            IL2CPP_WRITE_BARRIER((this + 0x1a0), x0); // tail call
            return;
            L_1F59AAC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F59AB0 Offset: 0x1F59AB0
        public void InitPointDefenceAutoTurretModuleIfNull()
        {
            if ((*(0x3B0ADEB) & 1) != 0) {
                x19 = this;
                goto L_1F59ADC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.AutoTurrets.PointDefenceTurretModule));
            *(0x3B0ADEB) = 1;
            L_1F59ADC:
            if (this.pointDefenceTurretModule == 0) goto L_1F59AF0;
            return;
            L_1F59AF0:
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.AutoTurrets.PointDefenceTurretModule));
            if (x0 == 0) goto L_1F59B30;
            Pixelfactor.IP.Engine.AutoTurrets.PointDefenceTurretModule.ctor(x0, this);
            this.pointDefenceTurretModule = x0;
            IL2CPP_WRITE_BARRIER((this + 0x1a8), x0); // tail call
            return;
            L_1F59B30:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F517D4 Offset: 0x1F517D4
        public void UpdateTurretRanges()
        {
            if ((*(0x3B0ADEC) & 1) != 0) {
                x19 = this;
                goto L_1F51828;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TurretComponent>.GetEnumerator()));
            *(0x3B0ADEC) = 1;
            L_1F51828:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            this.highestRangedPointDefenceTurret = -0x800001;
            this.lowestRangedTurret = *(0x2B429D0);
            if (this.Turrets == 0) {
                x0 = this.Turrets;
                goto L_1F518AC;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.Turrets);
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.MoveNext()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.Dispose()));
            L_1F51870:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F51890;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.UpdateTurretRangesWithTurret(this, 0);
            goto L_1F51870;
            L_1F51890:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1F5189C:
            return;
            L_1F518AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F518B4:
            if (x1 != 1) {
                x20 = x0;
                goto L_1F518E8;
            }
            t3 = __cxa_begin_catch(x0);
            t4 = __cxa_end_catch(t3);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t3) == 0) goto L_1F5189C;
            il2cpp_helper_0xAF5570(MEM64(t3));
            x20 = x0;
            L_1F518E8:
            x19 = 0;
            goto L_1F518F4;
            L_1F518F4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x19 != 0) goto L_1F5190C;
            _Unwind_Resume(x20);
            L_1F5190C:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F59B90 Offset: 0x1F59B90
        public void SetConventionalTurretsAutoFire(bool autoFire)
        {
            if ((*(0x3B0ADED) & 1) != 0) {
                x1 = autoFire;
                x19 = this;
                x21 = autoFire;
                goto L_1F59BD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TurretComponent>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TurretComponent>.get_Item()));
            *(0x3B0ADED) = 1;
            L_1F59BD0:
            if (this.Turrets == 0) {
                x0 = this.Turrets;
                goto L_1F59C40;
            }
            x0 = this.Turrets;
            x20 = 0;
            x21 = (autoFire & 1);
            x22 = &slot(methodof(System.Collections.Generic.List<TurretComponent>.get_Item()));
            L_1F59BE8:
            if (x20 >= MEM32(x0 + 0x18)) goto L_1F59C44;
            t1 = System.Collections.Generic.List<object>.get_Item(x0, x20);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F59C40;
            }
            t2 = Pixelfactor.IP.Engine.UnitComponents.TurretComponent.CanAutoFire(t1);
            if ((t2 & 1) == 0) goto L_1F59C34;
            if (this.Turrets == 0) {
                x0 = this.Turrets;
                goto L_1F59C40;
            }
            t3 = System.Collections.Generic.List<object>.get_Item(this.Turrets, x20);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F59C40;
            }
            Pixelfactor.IP.Engine.UnitComponents.TurretComponent.set_AutoFire(t3, x21);
            L_1F59C34:
            if (this.Turrets != 0) {
                x0 = this.Turrets;
                x20 = (x20 + 1);
                goto L_1F59BE8;
            }
            x0 = this.Turrets;
            L_1F59C40:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F59C44:
            return;
        }

        // RVA: 0x1F59B34 Offset: 0x1F59B34
        public void UpdateTurretRangesWithTurret(TurretComponent turret)
        {
            if (turret == 0) {
                x0 = this;
                x1 = turret;
                goto L_1F59B8C;
            }
            if (MEM64(turret + 0x78) == 0) goto L_1F59B8C;
            if (MEM8(MEM64(turret + 0x78) + 0x88) == 0) {
                x8 = MEM64(turret + 0x78);
                goto L_1F59B60;
            }
            f0 = (this.highestRangedPointDefenceTurret > MEM32(MEM64(turret + 0x78) + 0xE0) ? this.highestRangedPointDefenceTurret : MEM32(MEM64(turret + 0x78) + 0xE0));
            x0 = (this + 0x84);
            goto L_1F59B80;
            L_1F59B60:
            MEM32((x0 + 0x7C) + 0x4) = (MEM32((x0 + 0x7C) + 0x4) > MEM32(x8 + 0xE0) ? MEM32((x0 + 0x7C) + 0x4) : MEM32(x8 + 0xE0));
            f0 = (MEM32(x0 + 0x7C) < 0 ? MEM32(x0 + 0x7C) : MEM32(x8 + 0xE0));
            x0 = (x0 + 0x7C);
            L_1F59B80:
            MEM32(x0) = f0;
            return;
            L_1F59B8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F59C54 Offset: 0x1F59C54
        private int GetConventionalTurretCount()
        {
            if ((*(0x3B0ADEE) & 1) != 0) {
                x19 = this;
                goto L_1F59CA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TurretComponent>.GetEnumerator()));
            *(0x3B0ADEE) = 1;
            L_1F59CA8:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.Turrets == 0) {
                x0 = this.Turrets;
                goto L_1F59D34;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.Turrets);
            x0 = t1;
            x19 = 0;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.MoveNext()));
            L_1F59CE0:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F59D0C;
            }
            if (0 == 0) {
                x0 = t2;
                goto L_1F59D2C;
            }
            if (*(0x78) == 0) {
                x0 = t2;
                goto L_1F59D30;
            }
            x0 = t2;
            x19 = (x19 + MEM8(*(0x78) + 0x9D));
            goto L_1F59CE0;
            L_1F59D0C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1F59D18:
            return x19;
            L_1F59D2C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F59D30:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F59D34:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F59D40;
            L_1F59D40:
            if (x1 != 1) {
                x20 = x0;
                goto L_1F59D7C;
            }
            t3 = __cxa_begin_catch(x0);
            t4 = __cxa_end_catch(t3);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t3) == 0) goto L_1F59D18;
            il2cpp_helper_0xAF5570(MEM64(t3));
            x20 = x0;
            L_1F59D7C:
            x21 = 0;
            goto L_1F59D88;
            L_1F59D88:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x21 != 0) goto L_1F59DA8;
            _Unwind_Resume(x20);
            L_1F59DA8:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F59DB4 Offset: 0x1F59DB4
        public float get_LowestRangeTurret()
        {
            return this;
        }

        // RVA: 0x1F59DBC Offset: 0x1F59DBC
        public float get_HighestRangedTurret()
        {
            return this;
        }

        // RVA: 0x1F59DC4 Offset: 0x1F59DC4
        public float get_HighestRangePointDefenceTurret()
        {
            return this;
        }

        // RVA: 0x1F59DCC Offset: 0x1F59DCC
        public int get_LastConventionalTurretCount()
        {
            return this.conventionalTurretCount;
        }

        // RVA: 0x1F59DD4 Offset: 0x1F59DD4
        public bool get_IsArmedWithConventionalWeapons()
        {
            return this.isArmedWithConventionalWeapons;
        }

        // RVA: 0x1F59DDC Offset: 0x1F59DDC
        public void set_IsArmedWithConventionalWeapons(bool value)
        {
            this.isArmedWithConventionalWeapons = (value & 1);
            return;
        }

        // RVA: 0x1F59DE8 Offset: 0x1F59DE8
        public bool get_AnyTurretUsesAmmo()
        {
            return this.anyTurretUsesAmmo;
        }

        // RVA: 0x1F59DF0 Offset: 0x1F59DF0
        public void set_AnyTurretUsesAmmo(bool value)
        {
            this.anyTurretUsesAmmo = (value & 1);
            return;
        }

        // RVA: 0x1F59DFC Offset: 0x1F59DFC
        public float get_NextScanTime()
        {
            return this;
        }

        // RVA: 0x1F59E04 Offset: 0x1F59E04
        public void set_NextScanTime(float value)
        {
            this.nextScanTime = f0;
            return;
        }

        // RVA: 0x1F59E0C Offset: 0x1F59E0C
        public double get_CaptureCooldownTime()
        {
            return this;
        }

        // RVA: 0x1F59E14 Offset: 0x1F59E14
        public void set_CaptureCooldownTime(double value)
        {
            this.captureCooldownTime = f0;
            return;
        }

        // RVA: 0x1F59E1C Offset: 0x1F59E1C
        public float get_CombatRating()
        {
            if (this.cachedCombatRating >= 0) {
                x0 = this;
                goto L_1F59E38;
            }
            t1 = Pixelfactor.IP.Engine.UnitComponentHolder.CalculateCombatRating(this);
            this.cachedCombatRating = t1;
            L_1F59E38:
            return x0;
        }

        // RVA: 0x1F59E40 Offset: 0x1F59E40
        public void CacheCombatRating()
        {
            t1 = Pixelfactor.IP.Engine.UnitComponentHolder.CalculateCombatRating(this);
            this.cachedCombatRating = t1;
            return;
        }

        // RVA: 0x1F59E58 Offset: 0x1F59E58
        public float CalculateCombatRating()
        {
            if ((*(0x3B0ADEF) & 1) != 0) {
                x19 = this;
                goto L_1F59ED4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TurretComponent>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponentHolder));
            *(0x3B0ADEF) = 1;
            L_1F59ED4:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.Turrets == 0) {
                x0 = this.Turrets;
                goto L_1F5A020;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.Turrets);
            local_20 = local_8;
            local_30 = local_18;
            f8 = 0;
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.Dispose()));
            x22 = &slot(typeof(UnityEngine.Object));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.MoveNext()));
            x24 = &slot(typeof(Pixelfactor.IP.Engine.UnitComponentHolder));
            L_1F59F2C:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F59F78;
            }
            if (0x3b0a000 == 0) {
                x0 = t2;
                goto L_1F5A018;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                x20 = 0x3b0a000;
                x25 = *(0x3B0A078);
                goto L_1F59F58;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = 0x3b0a000;
            x25 = *(0x3B0A078);
            L_1F59F58:
            if (x25 == 0) goto L_1F5A01C;
            t3 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_HealthNormalized(x20);
            f8 = (f8 + (MEM32(x25 + 0x98) * t3));
            goto L_1F59F2C;
            L_1F59F78:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1F59F84:
            if (this.unit == 0) goto L_1F5A020;
            if (MEM64(this.unit + 0x90) == 0) goto L_1F5A020;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                f9 = MEM32(MEM64(this.unit + 0x90) + 0x38);
                x20 = this.ShieldComponent;
                goto L_1F59FAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            f9 = MEM32(MEM64(this.unit + 0x90) + 0x38);
            x20 = this.ShieldComponent;
            L_1F59FAC:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) {
                f10 = 0;
                goto L_1F59FD8;
            }
            if (this.ShieldComponent == 0) {
                x0 = t4;
                goto L_1F5A020;
            }
            f10 = (MEM32(this.ShieldComponent + 0x70) / ?);
            L_1F59FD8:
            t5 = Pixelfactor.IP.Engine.UnitComponentHolder.CalculateMaxSpeed(this);
            Pixelfactor.IP.Engine.CombatRatings.CombatRatingHelper.CalculateCombatRating(0, x1, x2, x3);
            return x0;
            L_1F5A018:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F5A01C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F5A020:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F5A034;
            L_1F5A034:
            if (x1 != 1) {
                x20 = x0;
                goto L_1F5A070;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t6) == 0) goto L_1F59F84;
            il2cpp_helper_0xAF5570(MEM64(t6));
            x20 = x0;
            L_1F5A070:
            x21 = 0;
            goto L_1F5A07C;
            L_1F5A07C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_1F5A09C;
            _Unwind_Resume(x20);
            L_1F5A09C:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F5A0A8 Offset: 0x1F5A0A8
        public static float CalculateCombatRatingFromTurretClass(TurretClass turretClass)
        {
            if (turretClass == 0) {
                x0 = turretClass;
                goto L_1F5A0BC;
            }
            return turretClass;
            L_1F5A0BC:
            IL2CPP_THROW_NULL_REFERENCE(turretClass);
        }

        // RVA: 0x1F5A0C0 Offset: 0x1F5A0C0
        public ProjectileTurretComponent get_CountermeasureTurret()
        {
            return this.cachedCountermeasureTurret;
        }

        // RVA: 0x1F5A0C8 Offset: 0x1F5A0C8
        public void set_CountermeasureTurret(ProjectileTurretComponent value)
        {
            this.cachedCountermeasureTurret = value;
            IL2CPP_WRITE_BARRIER((this + 0x180), value); // tail call
            return;
        }

        // RVA: 0x1F5A0D8 Offset: 0x1F5A0D8
        public float get_EstimatedPointDefenceEffectiveness()
        {
            return this;
        }

        // RVA: 0x1F5A0E0 Offset: 0x1F5A0E0
        public void UpdateEstimatedPointDefenceEffectiveness()
        {
            t1 = Pixelfactor.IP.Engine.UnitComponentHolder.CalculateEstimatedPointDefenceEffectiveness(this);
            this.estimatedPointDefenceEffectiveness = t1;
            return;
        }

        // RVA: 0x1F5A0F8 Offset: 0x1F5A0F8
        public float CalculateEstimatedPointDefenceEffectiveness()
        {
            if ((*(0x3B0ADF0) & 1) != 0) {
                x19 = this;
                goto L_1F5A150;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TurretComponent>.GetEnumerator()));
            *(0x3B0ADF0) = 1;
            L_1F5A150:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.Turrets == 0) {
                x0 = this.Turrets;
                goto L_1F5A1F0;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.Turrets);
            f8 = 0;
            x0 = t1;
            x19 = &slot(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.Dispose()));
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.MoveNext()));
            L_1F5A188:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F5A1C4;
            }
            if (0 == 0) {
                x0 = t2;
                goto L_1F5A1E8;
            }
            if (*(0x78) == 0) {
                x0 = t2;
                goto L_1F5A1EC;
            }
            if (MEM8(*(0x78) + 0x88) == 0) {
                x0 = t2;
                goto L_1F5A188;
            }
            f8 = ((f8 + MEM32(*(0x78) + 0xAC)) - (f8 * MEM32(*(0x78) + 0xAC)));
            x0 = t2;
            goto L_1F5A188;
            L_1F5A1C4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1F5A1D0:
            return x0;
            L_1F5A1E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F5A1EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F5A1F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F5A1FC;
            L_1F5A1FC:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F5A238;
            }
            t3 = __cxa_begin_catch(x0);
            t4 = __cxa_end_catch(t3);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t3) == 0) goto L_1F5A1D0;
            il2cpp_helper_0xAF5570(MEM64(t3));
            x19 = x0;
            L_1F5A238:
            x20 = 0;
            goto L_1F5A244;
            L_1F5A244:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1F5A264;
            _Unwind_Resume(x19);
            L_1F5A264:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F5951C Offset: 0x1F5951C
        public void CancelAllComponentUpgrades()
        {
            if ((*(0x3B0ADF1) & 1) != 0) {
                x19 = this;
                goto L_1F59580;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBay>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBay>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBay>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentBay>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ADF1) = 1;
            L_1F59580:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.bays == 0) {
                x0 = this.bays;
                goto L_1F5964C;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.bays);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentBay>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentBay>.MoveNext()));
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F595CC:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F59624;
            }
            if (x23 == 0) {
                x0 = t2;
                goto L_1F59644;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = MEM64(x23 + 0x20);
                goto L_1F595F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = MEM64(x23 + 0x20);
            L_1F595F8:
            t3 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F595CC;
            }
            if (MEM64(x23 + 0x20) == 0) {
                x0 = MEM64(x23 + 0x20);
                goto L_1F59648;
            }
            Pixelfactor.IP.Engine.Core.Units.UnitComponents.ComponentBayUpgrade.CancelUpgrade(MEM64(x23 + 0x20), 1);
            goto L_1F595CC;
            L_1F59624:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1F59630:
            return;
            L_1F59644:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F59648:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F5964C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F59664;
            L_1F59664:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F596A0;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t4) == 0) goto L_1F59630;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x19 = x0;
            L_1F596A0:
            x20 = 0;
            goto L_1F596AC;
            L_1F596AC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1F596CC;
            _Unwind_Resume(x19);
            L_1F596CC:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F526E0 Offset: 0x1F526E0
        public Nullable<float> get_AgeOfLastAttack()
        {
            if ((*(0x3B0ADF2) & 1) != 0) {
                x19 = this;
                goto L_1F52724;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.GetValueOrDefault()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_HasValue()));
            *(0x3B0ADF2) = 1;
            L_1F52724:
            t1 = UnityEngine.Time.get_time();
            if (this.timeOfLastAttack == 0) goto L_1F5275C;
            local_8 = 0;
            System.Nullable<float>.ctor((sp + 8), methodof(System.Nullable<float>..ctor()));
            x0 = 0;
            goto L_1F52764;
            L_1F5275C:
            local_8 = 0;
            x0 = 0;
            L_1F52764:
            return x0;
        }

        // RVA: 0x1F5A270 Offset: 0x1F5A270
        public void .ctor()
        {
            if ((*(0x3B0ADF3) & 1) != 0) {
                x19 = this;
                goto L_1F5A30C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentBase>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PassengerGroup>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TurretComponent>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Person>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentBay>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<TurretComponent>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<PassengerGroup>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ComponentBay>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Person>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ComponentBase>));
            *(0x3B0ADF3) = 1;
            L_1F5A30C:
            this.nextPositionBroadcast = 0x3f800000;
            this.TurnAcceleration = *(0x2B429D8);
            if (*(0x3B0666F) != 0) {
                x20 = 0x3f800000;
                x21 = &slot(typeof(System.Collections.Generic.List<ComponentBay>));
                goto L_1F5A348;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            x20 = 0x3f800000;
            x21 = &slot(typeof(System.Collections.Generic.List<ComponentBay>));
            L_1F5A348:
            this.cachedCombatRating = -0x40800000;
            this.lastTimeFiredWeapons = -0x800001;
            this.lastKnownVelocity = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            MEM32(this + 0x34) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            this.timePilotStatusChanged = -0x40800000;
            this.constructionProgress = x20;
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F5A4E0;
            System.Collections.Generic.List<object>.ctor(x0, 10);
            this.bays = x0;
            IL2CPP_WRITE_BARRIER((this + 0xB8), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<Person>));
            if (x0 == 0) goto L_1F5A4E0;
            System.Collections.Generic.List<object>.ctor(x0);
            this.people = x0;
            IL2CPP_WRITE_BARRIER((this + 0xE0), x0);
            MEM8((this + 0xE0) + 0x4C) = 1;
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<PassengerGroup>));
            if (x0 == 0) goto L_1F5A4E0;
            System.Collections.Generic.List<object>.ctor(x0, 1);
            this.passengerGroups = x0;
            IL2CPP_WRITE_BARRIER((this + 0x130), x0);
            this.ScanRange = 0x44bb;
            this.shipNameId = -1;
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<TurretComponent>));
            if (x0 == 0) goto L_1F5A4E0;
            System.Collections.Generic.List<object>.ctor(x0);
            this.Turrets = x0;
            IL2CPP_WRITE_BARRIER((this + 0x178), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<ComponentBase>));
            if (x0 == 0) goto L_1F5A4E0;
            System.Collections.Generic.List<object>.ctor(x0, 10);
            this.unitComponents = x0;
            IL2CPP_WRITE_BARRIER((this + 0x190), x0);
            this.anyComponentRequiresRecharge = 1;
            this.lastTimePlayedShieldSound = -0x800001;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_1F5A4E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F5A4E4 Offset: 0x1F5A4E4
        private static void .cctor()
        {
            if ((*(0x3B0ADF4) & 1) != 0) {
                x20 = &slot(typeof(System.Collections.Generic.List<Person>));
                goto L_1F5A544;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentBase>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Person>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Person>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ComponentBase>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponentHolder));
            *(0x3B0ADF4) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<Person>));
            L_1F5A544:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1F5A5D0;
            System.Collections.Generic.List<object>.ctor(x0);
            MEM64(MEM64(typeof(Pixelfactor.IP.Engine.UnitComponentHolder) + 0xB8)) = x0;
            IL2CPP_WRITE_BARRIER(MEM64(typeof(Pixelfactor.IP.Engine.UnitComponentHolder) + 0xB8), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<ComponentBase>));
            if (x0 == 0) goto L_1F5A5D0;
            System.Collections.Generic.List<object>.ctor(x0, 0x14);
            MEM64(MEM64(typeof(Pixelfactor.IP.Engine.UnitComponentHolder) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(typeof(Pixelfactor.IP.Engine.UnitComponentHolder) + 0xB8) + 0x8), x0); // tail call
            return;
            L_1F5A5D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
