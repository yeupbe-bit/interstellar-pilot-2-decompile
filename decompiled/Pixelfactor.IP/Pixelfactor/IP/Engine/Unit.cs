// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1186
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class Unit : SectorObject
    {
        // ---- Fields ----
        public string ClassName; // 0x28
        private bool isValidAndNotDestroyed; // 0x30
        private float initTime; // 0x34
        public float Mass; // 0x38
        private float detectionRadius; // 0x3C
        internal float LastTimeEnteredWormhole; // 0x40
        internal int internalUnitIndex; // 0x44
        public int Seed; // 0x48
        public Collider CollisionCollider; // 0x50
        private UnitGasCloud unitGasCloud; // 0x58
        public float Radius; // 0x60
        public Collider DamageCollider; // 0x68
        private ActiveUnit activeUnit; // 0x70
        private Asteroid asteroid; // 0x78
        public Cargo CargoComponent; // 0x80
        private UnitComponentHolder components; // 0x88
        private DestructableUnit destructable; // 0x90
        public UnitDebris DebrisComponent; // 0x98
        private EngineASX engine; // 0xA0
        private Faction faction; // 0xA8
        public bool hasInit; // 0xB0
        private bool isActiveInEngine; // 0xB1
        private Wormhole wormholeComponent; // 0xB8
        private Rigidbody rBody; // 0xC0
        public int RpProvision; // 0xC8
        private TractorTurretComponent tractorer; // 0xD0
        private int uniqueId; // 0xD8
        private UnitClass unitClass; // 0xE0
        public string UnitName; // 0xE8
        public string UnitShortName; // 0xF0
        private Unit.KilledHandler Killed; // 0xF8
        private Unit.SectorChangedHandler SectorChanged; // 0x100
        private string designation; // 0x108
        private string shortDesignation; // 0x110

        // ---- Methods ----

        // RVA: 0x1F40ED4 Offset: 0x1F40ED4
        public bool get_IsDiscoverableType()
        {
            if (this.unitClass == 0) {
                x0 = this;
                goto L_1F40F38;
            }
            if (MEM32(this.unitClass + 0xE0) > 4) {
                x8 = MEM32(this.unitClass + 0xE0);
                goto L_1F40F0C;
            }
            if ((MEM32(this.unitClass + 0xE0) - 1) >= 4) goto L_1F40F2C;
            x0 = ((11 >> ((MEM32(this.unitClass + 0xE0) - 1) & 15)) & 1);
            goto L_1F40F30;
            L_1F40F0C:
            if ((x8 - 8) >= 0x39) goto L_1F40F2C;
            x0 = ((0x100 >> (x8 - 8)) & 1);
            goto L_1F40F30;
            L_1F40F2C:
            x0 = 0;
            L_1F40F30:
            return x0;
            L_1F40F38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F40F8C Offset: 0x1F40F8C
        public static bool UnitTypeIsTargettable(UnitType unitType)
        {
            if (unitType > 8) {
                x8 = unitType;
                goto L_1F40FB4;
            }
            if ((unitType - 1) >= 8) goto L_1F40FD0;
            return ((0x8b >> (unitType - 1)) & 1);
            L_1F40FB4:
            if (x8 == 0x10) {
                x0 = 1;
                goto L_1F40FD4;
            }
            if (x8 == 0x40) {
                x0 = 1;
                goto L_1F40FD4;
            }
            if (x8 == 0x800) {
                x0 = 1;
                goto L_1F40FD4;
            }
            L_1F40FD0:
            x0 = 0;
            L_1F40FD4:
            return x0;
        }

        // RVA: 0x1F40F3C Offset: 0x1F40F3C
        public static bool UnitTypeIsDiscoverable(UnitType unitType)
        {
            if (unitType > 4) {
                x0 = unitType;
                goto L_1F40F64;
            }
            if ((unitType - 1) >= 4) goto L_1F40F84;
            return ((11 >> ((unitType - 1) & 15)) & 1);
            L_1F40F64:
            if ((x0 - 8) >= 0x39) goto L_1F40F84;
            return ((0x100 >> (x0 - 8)) & 1);
            L_1F40F84:
            return 0;
        }

        // RVA: 0x1F40FD8 Offset: 0x1F40FD8
        public int get_UniqueId()
        {
            return this.uniqueId;
        }

        // RVA: 0x1F40FE0 Offset: 0x1F40FE0
        public void SetUniqueId(int value)
        {
            this.uniqueId = value;
            return;
        }

        // RVA: 0x1F3FEC4 Offset: 0x1F3FEC4
        public void add_Killed(Unit.KilledHandler value)
        {
            if ((*(0x3B0ACE6) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_1F3FEF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Unit.KilledHandler));
            *(0x3B0ACE6) = 1;
            L_1F3FEF8:
            x20 = (this + 0xF8);
            x21 = this.Killed;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.Unit.KilledHandler));
            L_1F3FF04:
            t1 = System.Delegate.Combine(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_1F3FF2C;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_1F3FF58;
            }
            x8 = t1;
            L_1F3FF2C:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_1F3FF04;
            }
            return;
            L_1F3FF58:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x1F405C4 Offset: 0x1F405C4
        public void remove_Killed(Unit.KilledHandler value)
        {
            if ((*(0x3B0ACE7) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_1F405F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Unit.KilledHandler));
            *(0x3B0ACE7) = 1;
            L_1F405F8:
            x20 = (this + 0xF8);
            x21 = this.Killed;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.Unit.KilledHandler));
            L_1F40604:
            t1 = System.Delegate.Remove(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_1F4062C;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_1F40658;
            }
            x8 = t1;
            L_1F4062C:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_1F40604;
            }
            return;
            L_1F40658:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x1F40FE8 Offset: 0x1F40FE8
        public void add_SectorChanged(Unit.SectorChangedHandler value)
        {
            if ((*(0x3B0ACE8) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_1F4101C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Unit.SectorChangedHandler));
            *(0x3B0ACE8) = 1;
            L_1F4101C:
            x20 = (this + 0x100);
            x21 = this.SectorChanged;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.Unit.SectorChangedHandler));
            L_1F4102C:
            t1 = System.Delegate.Combine(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_1F41054;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_1F41080;
            }
            x8 = t1;
            L_1F41054:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_1F4102C;
            }
            return;
            L_1F41080:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x1F41088 Offset: 0x1F41088
        public void remove_SectorChanged(Unit.SectorChangedHandler value)
        {
            if ((*(0x3B0ACE9) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_1F410BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Unit.SectorChangedHandler));
            *(0x3B0ACE9) = 1;
            L_1F410BC:
            x20 = (this + 0x100);
            x21 = this.SectorChanged;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.Unit.SectorChangedHandler));
            L_1F410CC:
            t1 = System.Delegate.Remove(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_1F410F4;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_1F41120;
            }
            x8 = t1;
            L_1F410F4:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_1F410CC;
            }
            return;
            L_1F41120:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x1F41128 Offset: 0x1F41128
        public Faction get_Faction()
        {
            return this.faction;
        }

        // RVA: 0x1F36A9C Offset: 0x1F36A9C
        public void set_Faction(Faction value)
        {
            if ((*(0x3B0ACEA) & 1) != 0) {
                x1 = value;
                x19 = this;
                x20 = value;
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_1F36B10;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("NULL" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("{0}: I'm Changing faction from {1} to {2}" /* string literal */);
            *(0x3B0ACEA) = 1;
            x24 = &slot(typeof(UnityEngine.Object));
            L_1F36B10:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = (this + 0xA8);
                x22 = this.faction;
                goto L_1F36B28;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = (this + 0xA8);
            x22 = this.faction;
            L_1F36B28:
            t1 = UnityEngine.Object.op_Inequality(x22, value);
            if ((t1 & 1) == 0) goto L_1F36BDC;
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_1F36B4C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_1F36B4C:
            t2 = UnityEngine.Object.op_Inequality(this, 0);
            if ((t2 & 1) == 0) goto L_1F36C7C;
            if (MEM32(typeof(Pixelfactor.IP.LogWrapper) + 0xE0) != 0) {
                x25 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_1F36B78;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.LogWrapper));
            x25 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_1F36B78:
            t3 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t3 & 1) == 0) goto L_1F36C7C;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = MEM64(x21);
                x23 = &slot("{0}: I'm Changing faction from {1} to {2}" /* string literal */);
                goto L_1F36BA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = MEM64(x21);
            x23 = &slot("{0}: I'm Changing faction from {1} to {2}" /* string literal */);
            L_1F36BA0:
            t4 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t4 & 1) == 0) {
                x22 = MEM64(x23);
                x26 = &slot("NULL" /* string literal */);
                goto L_1F36BF4;
            }
            if (MEM64(x21) == 0) {
                x0 = MEM64(x21);
                goto L_1F36D14;
            }
            t5 = INDIRECT_CALL(MEM64(MEM64(MEM64(x21)) + 0x168))(MEM64(x21), MEM64(MEM64(MEM64(x21)) + 0x170), x2, x3, x4, x5, x6, x7);
            x22 = MEM64(x23);
            x23 = t5;
            x26 = &slot("NULL" /* string literal */);
            goto L_1F36BF8;
            L_1F36BDC:
            return;
            L_1F36BF4:
            x23 = MEM64(x26);
            L_1F36BF8:
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_1F36C08;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_1F36C08:
            t6 = UnityEngine.Object.op_Inequality(value, 0);
            if ((t6 & 1) == 0) goto L_1F36C38;
            if (value == 0) {
                x0 = t6;
                goto L_1F36D14;
            }
            t7 = INDIRECT_CALL(MEM64(MEM64(value) + 0x168))(value, MEM64(MEM64(value) + 0x170), x2, x3, x4, x5, x6, x7);
            x3 = t7;
            goto L_1F36C3C;
            L_1F36C38:
            x3 = MEM64(x26);
            L_1F36C3C:
            t8 = System.String.Format(x22, this, x23, x3);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x22 = t8;
                goto L_1F36C68;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x22 = t8;
            L_1F36C68:
            Pixelfactor.IP.LogWrapper.Log(x22, this, 2);
            L_1F36C7C:
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x22 = MEM64(x21);
                x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F36C98;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x22 = MEM64(x21);
            x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F36C98:
            if (*(0x3B067FB) != 0) goto L_1F36CB8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F36CB8:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1F36CCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1F36CCC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F36D14;
            }
            Pixelfactor.IP.Engine.EngineASX.RemoveUnitFromShipsByFactionType(MEM64(MEM64(x0 + 0xB8) + 0x10), this);
            this.faction = value;
            IL2CPP_WRITE_BARRIER(x21, value);
            Pixelfactor.IP.Engine.Unit.OnFactionChanged(this, x22); // tail call
            return;
            L_1F36D14:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F413FC Offset: 0x1F413FC
        public void SetFactionOnly(Faction newFaction)
        {
            this.faction = newFaction;
            IL2CPP_WRITE_BARRIER((this + 0xA8), newFaction); // tail call
            return;
        }

        // RVA: 0x1F39D60 Offset: 0x1F39D60
        public bool get_IsPlayerCurrentUnit()
        {
            if ((*(0x3B0ACEB) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F39DA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ACEB) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F39DA0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F39DB0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F39DB0:
            if (*(0x3B067FB) != 0) goto L_1F39DD0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F39DD0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F39DE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F39DE4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F39E64;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F39E18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F39E18:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F39E54;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F39E3C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F39E3C:
            return UnityEngine.Object.op_Equality(this, x20); // tail call
            L_1F39E54:
            return 0;
            L_1F39E64:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F41404 Offset: 0x1F41404
        public bool get_IsPlayerCurrentUnitOrRoot()
        {
            if ((*(0x3B0ACEC) & 1) != 0) {
                x19 = this;
                goto L_1F41430;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ACEC) = 1;
            L_1F41430:
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1F414EC;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(this.engine);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F41460;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F41460:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F414A0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F41484;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F41484:
            t3 = UnityEngine.Object.op_Equality(this, x20);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F414B0;
            }
            x0 = 1;
            goto L_1F414A4;
            L_1F414A0:
            x0 = 0;
            L_1F414A4:
            return x0;
            L_1F414B0:
            if (x20 == 0) goto L_1F414EC;
            t4 = Pixelfactor.IP.Engine.Unit.GetRootUnit(x20);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t4;
                goto L_1F414D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t4;
            L_1F414D4:
            return UnityEngine.Object.op_Equality(this, x20); // tail call
            L_1F414EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F415B8 Offset: 0x1F415B8
        public bool get_IsSameRootUnitAsPlayer()
        {
            if ((*(0x3B0ACED) & 1) != 0) {
                x19 = this;
                goto L_1F415E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ACED) = 1;
            L_1F415E4:
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1F41680;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(this.engine);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F41614;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F41614:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F41670;
            t3 = Pixelfactor.IP.Engine.Unit.GetRootUnit(this);
            if (x20 == 0) {
                x0 = t3;
                goto L_1F41680;
            }
            t4 = Pixelfactor.IP.Engine.Unit.GetRootUnit(x20);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = t3;
                x20 = t4;
                goto L_1F41658;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = t3;
            x20 = t4;
            L_1F41658:
            return UnityEngine.Object.op_Equality(x19, x20); // tail call
            L_1F41670:
            return 0;
            L_1F41680:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F41684 Offset: 0x1F41684
        public bool get_IsArmed()
        {
            if ((*(0x3B0ACEE) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F416B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ACEE) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F416B8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.components;
                goto L_1F416CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.components;
            L_1F416CC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1F416F4;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_IsUnderConstructionOrDismantling(this);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F41704;
            }
            x0 = 0;
            goto L_1F4171C;
            L_1F416F4:
            if (this.unitClass == 0) goto L_1F41728;
            x8 = (this.unitClass + 0xa4);
            goto L_1F41710;
            L_1F41704:
            if (this.components == 0) goto L_1F41728;
            x8 = (this.components + 0x74);
            L_1F41710:
            x0 = (MEM8(x8) != 0 ? 1 : 0);
            L_1F4171C:
            return x0;
            L_1F41728:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F34C00 Offset: 0x1F34C00
        public UnitType get_UnitType()
        {
            if (this.unitClass == 0) {
                x0 = this;
                goto L_1F34C18;
            }
            return MEM32(this.unitClass + 0xE0);
            L_1F34C18:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F417B4 Offset: 0x1F417B4
        public bool get_ShieldEnabled()
        {
            if ((*(0x3B0ACEF) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F417E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ACEF) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F417E8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.components;
                goto L_1F417FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.components;
            L_1F417FC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F41828;
            if (this.components == 0) {
                x0 = this.components;
                goto L_1F41838;
            }
            return Pixelfactor.IP.Engine.UnitComponentHolder.get_ShieldEnabled(this.components); // tail call
            L_1F41828:
            return 0;
            L_1F41838:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F4183C Offset: 0x1F4183C
        public void TransformForUndockFrom(Unit playerRootUnit)
        {
            if ((*(0x3B0ACF0) & 1) != 0) {
                x19 = this;
                x20 = playerRootUnit;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_1F41878;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0ACF0) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_1F41878:
            t1 = UnityEngine.Component.get_transform(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = t1;
                goto L_1F4189C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = t1;
            L_1F4189C:
            t2 = Pixelfactor.IP.Engine.UnitExtensions.GetSafeUndockSectorPosition(playerRootUnit, this, 0);
            if (x21 == 0) {
                x0 = t2;
                goto L_1F418FC;
            }
            UnityEngine.Transform.set_localPosition(x21, 0);
            t3 = UnityEngine.Component.get_transform(this);
            t4 = Pixelfactor.IP.Engine.UnitExtensions.GetUndockRotation(playerRootUnit, this);
            if (t3 == 0) {
                x0 = t4;
                goto L_1F418FC;
            }
            UnityEngine.Transform.set_localRotation(t3, 0); // tail call
            return;
            L_1F418FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F41900 Offset: 0x1F41900
        public NpcPilot get_NpcPilot()
        {
            if ((*(0x3B0ACF1) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F41934;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ACF1) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F41934:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.components;
                goto L_1F41948;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.components;
            L_1F41948:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = 0;
                goto L_1F419B0;
            }
            if (this.components == 0) {
                x0 = 0;
                goto L_1F419BC;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this.components + 0x140);
                goto L_1F41980;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this.components + 0x140);
            L_1F41980:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) {
                x0 = 0;
                goto L_1F419B0;
            }
            if (this.components == 0) {
                x0 = 0;
                goto L_1F419BC;
            }
            if (MEM64(this.components + 0x140) == 0) {
                x0 = 0;
                goto L_1F419BC;
            }
            x0 = MEM64(MEM64(this.components + 0x140) + 0x58);
            L_1F419B0:
            return x0;
            L_1F419BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F39474 Offset: 0x1F39474
        public bool get_IsFullyCloaked()
        {
            if ((*(0x3B0ACF2) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F394A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ACF2) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F394A8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.components;
                goto L_1F394BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.components;
            L_1F394BC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F394E8;
            if (this.components == 0) {
                x0 = this.components;
                goto L_1F394F8;
            }
            return Pixelfactor.IP.Engine.UnitComponentHolder.get_IsCloaked(this.components); // tail call
            L_1F394E8:
            return 0;
            L_1F394F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F419C0 Offset: 0x1F419C0
        public CloakState get_CloakState()
        {
            if ((*(0x3B0ACF3) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F419F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ACF3) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F419F4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.components;
                goto L_1F41A08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.components;
            L_1F41A08:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F41A34;
            if (this.components == 0) {
                x0 = this.components;
                goto L_1F41A44;
            }
            return Pixelfactor.IP.Engine.UnitComponentHolder.get_CloakState(this.components); // tail call
            L_1F41A34:
            return 0;
            L_1F41A44:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F41A48 Offset: 0x1F41A48
        public CloakComponent get_CloakComponent()
        {
            if ((*(0x3B0ACF4) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F41A7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ACF4) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F41A7C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.components;
                goto L_1F41A90;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.components;
            L_1F41A90:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = 0;
                goto L_1F41AB8;
            }
            if (this.components == 0) {
                x0 = 0;
                goto L_1F41AC4;
            }
            x0 = MEM64(this.components + 0xD8);
            L_1F41AB8:
            return x0;
            L_1F41AC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F41AC8 Offset: 0x1F41AC8
        public bool get_IsFullyDecloaked()
        {
            if ((*(0x3B0ACF5) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F41AFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ACF5) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F41AFC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.components;
                goto L_1F41B10;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.components;
            L_1F41B10:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F41B34;
            return 1;
            L_1F41B34:
            if (this.components == 0) {
                x0 = this.components;
                goto L_1F41B4C;
            }
            return Pixelfactor.IP.Engine.UnitComponentHolder.get_IsFullyDecloaked(this.components); // tail call
            L_1F41B4C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F41B50 Offset: 0x1F41B50
        public UnitClass get_UnitClass()
        {
            return this.unitClass;
        }

        // RVA: 0x1F41B58 Offset: 0x1F41B58
        public EngineASX get_Engine()
        {
            return this.engine;
        }

        // RVA: 0x1F41B60 Offset: 0x1F41B60
        private void set_Engine(EngineASX value)
        {
        }

        // RVA: 0x1F41B64 Offset: 0x1F41B64
        internal void SetEngine(EngineASX value)
        {
            if ((*(0x3B0ACF6) & 1) != 0) {
                x1 = value;
                x19 = this;
                x22 = value;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1F41BA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ACF6) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1F41BA0:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = (this + 0xA0);
                x21 = this.engine;
                goto L_1F41BB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = (this + 0xA0);
            x21 = this.engine;
            L_1F41BB8:
            t1 = UnityEngine.Object.op_Inequality(x21, value);
            if ((t1 & 1) == 0) goto L_1F41C98;
            MEM64(x20) = value;
            IL2CPP_WRITE_BARRIER(x20, value);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(x20);
                goto L_1F41BF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(x20);
            L_1F41BF0:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1F41C2C;
            if (x21 == 0) {
                x0 = t2;
                goto L_1F41CC8;
            }
            if (MEM64(x21 + 0x6F8) == 0) {
                x0 = MEM64(x21 + 0x6F8);
                goto L_1F41CC8;
            }
            Pixelfactor.IP.Engine.MissileLockController.RemoveMissileLocks(MEM64(x21 + 0x6F8), this);
            Pixelfactor.IP.Engine.EngineASX.DeregisterUnit(x21, this);
            L_1F41C2C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(x20);
                goto L_1F41C40;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(x20);
            L_1F41C40:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) {
                x8 = this.uniqueId;
                goto L_1F41CA8;
            }
            if (((this.uniqueId >> 31) & 1) == 0) goto L_1F41C70;
            if (MEM64(x20) == 0) {
                x0 = MEM64(x20);
                goto L_1F41CC8;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.GetUniqueUnitId(MEM64(x20));
            this.uniqueId = t4;
            L_1F41C70:
            Pixelfactor.IP.Engine.Unit.RefreshIsValidAndNotDestroyed(this);
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1F41CC8;
            }
            Pixelfactor.IP.Engine.EngineASX.RegisterUnit(this.engine, this); // tail call
            return;
            L_1F41C98:
            return;
            L_1F41CA8:
            if (((x8 >> 31) & 1) != 0) goto L_1F41CB4;
            this.uniqueId = -1;
            L_1F41CB4:
            Pixelfactor.IP.Engine.Unit.RefreshIsValidAndNotDestroyed(this); // tail call
            return;
            L_1F41CC8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F41CCC Offset: 0x1F41CCC
        public Rigidbody get_RBody()
        {
            return this.rBody;
        }

        // RVA: 0x1F41CD4 Offset: 0x1F41CD4
        public Asteroid get_Asteroid()
        {
            return this.asteroid;
        }

        // RVA: 0x1F41CDC Offset: 0x1F41CDC
        public void set_Asteroid(Asteroid value)
        {
            this.asteroid = value;
            IL2CPP_WRITE_BARRIER((this + 0x78), value); // tail call
            return;
        }

        // RVA: 0x1F41CE4 Offset: 0x1F41CE4
        public Unit get_TractorerUnit()
        {
            if ((*(0x3B0ACF7) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F41D18;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ACF7) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F41D18:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = this.tractorer;
                goto L_1F41D2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = this.tractorer;
            L_1F41D2C:
            t1 = UnityEngine.Object.op_Equality(x19, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1F41D50;
            }
            return 0;
            L_1F41D50:
            if (x19 == 0) goto L_1F41D68;
            return Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_Unit(x19); // tail call
            L_1F41D68:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F41D6C Offset: 0x1F41D6C
        public TractorTurretComponent get_TractorerTurret()
        {
            return this.tractorer;
        }

        // RVA: 0x1F41D74 Offset: 0x1F41D74
        public void set_TractorerTurret(TractorTurretComponent value)
        {
            if ((*(0x3B0ACF8) & 1) != 0) {
                x1 = value;
                x19 = value;
                x20 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F41DB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ACF8) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F41DB0:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = (this + 0xD0);
                x21 = this.tractorer;
                goto L_1F41DC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = (this + 0xD0);
            x21 = this.tractorer;
            L_1F41DC4:
            t1 = UnityEngine.Object.op_Inequality(x21, value);
            if ((t1 & 1) == 0) goto L_1F41DF4;
            MEM64(x20) = value;
            IL2CPP_WRITE_BARRIER(x20, value); // tail call
            return;
            L_1F41DF4:
            return;
        }

        // RVA: 0x1F41E04 Offset: 0x1F41E04
        public bool get_IsActiveInEngine()
        {
            return this.isActiveInEngine;
        }

        // RVA: 0x1F41E0C Offset: 0x1F41E0C
        public void set_IsActiveInEngine(bool value)
        {
            if (this.isActiveInEngine != (value & 1)) {
                x0 = this;
                x1 = value;
                x8 = (value & 1);
                goto L_1F41E20;
            }
            return;
            L_1F41E20:
            this.isActiveInEngine = x8;
            if ((value & 1) == 0) goto L_1F41E2C;
            Pixelfactor.IP.Engine.Unit.OnUnitActive(this); // tail call
            return;
            L_1F41E2C:
            Pixelfactor.IP.Engine.Unit.OnUnitInactive(this); // tail call
            return;
        }

        // RVA: 0x1F422F8 Offset: 0x1F422F8
        public ActiveUnit get_ActiveUnit()
        {
            return this.activeUnit;
        }

        // RVA: 0x1F42300 Offset: 0x1F42300
        public void set_ActiveUnit(ActiveUnit value)
        {
            this.activeUnit = value;
            IL2CPP_WRITE_BARRIER((this + 0x70), value); // tail call
            return;
        }

        // RVA: 0x1F42308 Offset: 0x1F42308
        public bool OverlapsSectorPosition(Vector3 sectorPosition, float radiusMultiplier)
        {
            t1 = INDIRECT_CALL(MEM64(MEM64(this) + 0x1B8))(this, MEM64(MEM64(this) + 0x1C0), radiusMultiplier, x3, x4, x5, x6, x7);
            if (*(0x3B06710) != 0) {
                f10 = f1;
                f11 = f0;
                f12 = f0;
                f13 = f1;
                f14 = f2;
                f8 = f3;
                f9 = f2;
                x19 = this;
                goto L_1F4236C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06710) = 1;
            f10 = f1;
            f11 = f0;
            f12 = f0;
            f13 = f1;
            f14 = f2;
            f8 = f3;
            f9 = f2;
            L_1F4236C:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                x0 = typeof(System.Math);
                goto L_1F42384;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            L_1F42384:
            if (this.unitClass == 0) goto L_1F423E4;
            if (MEM64(this.unitClass + 0x40) == 0) goto L_1F423E4;
            return (sqrt((((f14 - f9) * (f14 - f9)) + (((f12 - f11) * (f12 - f11)) + ((f13 - f10) * (f13 - f10))))) < 0 ? 1 : 0);
            L_1F423E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F423E8 Offset: 0x1F423E8
        public UnitComponentHolder get_Components()
        {
            return this.components;
        }

        // RVA: 0x1F423F0 Offset: 0x1F423F0
        public void set_Components(UnitComponentHolder value)
        {
            this.components = value;
            IL2CPP_WRITE_BARRIER((this + 0x88), value); // tail call
            return;
        }

        // RVA: 0x1F3E524 Offset: 0x1F3E524
        public bool get_IsDocked()
        {
            if ((*(0x3B0ACF9) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F3E558;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ACF9) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F3E558:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.components;
                goto L_1F3E56C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.components;
            L_1F3E56C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F3E598;
            if (this.components == 0) {
                x0 = this.components;
                goto L_1F3E5A8;
            }
            return Pixelfactor.IP.Engine.UnitComponentHolder.get_IsDocked(this.components); // tail call
            L_1F3E598:
            return 0;
            L_1F3E5A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F384A4 Offset: 0x1F384A4
        public CargoBayComponent get_CargoBayComponent()
        {
            if ((*(0x3B0ACFA) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F384D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ACFA) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F384D8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.components;
                goto L_1F384EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.components;
            L_1F384EC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = 0;
                goto L_1F38514;
            }
            if (this.components == 0) {
                x0 = 0;
                goto L_1F38520;
            }
            x0 = MEM64(this.components + 0xC8);
            L_1F38514:
            return x0;
            L_1F38520:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F423F8 Offset: 0x1F423F8
        public override bool get_IsStatic()
        {
            t1 = UnityEngine.Component.get_gameObject(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F42450;
            }
            t2 = UnityEngine.GameObject.get_isStatic(t1);
            if ((t2 & 1) != 0) goto L_1F4242C;
            if (this.unitClass == 0) {
                x0 = t2;
                goto L_1F42450;
            }
            if (MEM32(this.unitClass + 0xE0) != 2) {
                x0 = t2;
                x8 = MEM32(this.unitClass + 0xE0);
                goto L_1F42434;
            }
            L_1F4242C:
            x0 = 1;
            goto L_1F42448;
            L_1F42434:
            x0 = ((x8 == 8 ? 1 : 0) | (x8 == 0x10 ? 1 : 0));
            L_1F42448:
            return x0;
            L_1F42450:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F37ADC Offset: 0x1F37ADC
        public bool get_IsOwnedByPlayer()
        {
            if ((*(0x3B0ACFB) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F37B1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ACFB) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F37B1C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F37B2C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F37B2C:
            if (*(0x3B067FB) != 0) goto L_1F37B4C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F37B4C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F37B60;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F37B60:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F37BE4;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F37B94;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F37B94:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F37BD4;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = this.faction;
                goto L_1F37BBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = this.faction;
            L_1F37BBC:
            return UnityEngine.Object.op_Equality(x19, x20); // tail call
            L_1F37BD4:
            return 0;
            L_1F37BE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F42454 Offset: 0x1F42454
        public float get_CurrentSpeed()
        {
            if ((*(0x3B0ACFC) & 1) != 0) {
                x19 = this;
                goto L_1F42488;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ACFC) = 1;
            L_1F42488:
            t1 = INDIRECT_CALL(MEM64(MEM64(this) + 0x178))(this, MEM64(MEM64(this) + 0x180), x2, x3, x4, x5, x6, x7);
            if ((t1 & 1) != 0) {
                x0 = t1;
                goto L_1F4253C;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = this.rBody;
                goto L_1F424B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = this.rBody;
            L_1F424B8:
            t2 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F4253C;
            }
            if (x19 == 0) {
                x0 = t2;
                goto L_1F42554;
            }
            UnityEngine.Rigidbody.get_velocity(x19);
            if (*(0x3B067B8) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                goto L_1F42508;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B067B8) = 1;
            f10 = f2;
            f8 = f0;
            f9 = f1;
            L_1F42508:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                x0 = typeof(System.Math);
                goto L_1F42520;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            L_1F42520:
            goto L_1F42540;
            L_1F4253C:
            L_1F42540:
            return x0;
            L_1F42554:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F3AD94 Offset: 0x1F3AD94
        internal void RaiseKilled(DestroyedUnitArgs args)
        {
            if (this.Killed == 0) goto L_1F3ADBC;
            goto MEM64(this.Killed + 0x18); // indirect jump / switch
            L_1F3ADBC:
            return;
        }

        // RVA: 0x1F3C244 Offset: 0x1F3C244
        public static float GetYBearing(Vector3 p1, Vector3 p2)
        {
            t1 = atan2f((f3 - f0), (f5 - f2));
            return x0;
        }

        // RVA: 0x1F3C32C Offset: 0x1F3C32C
        public static float GetYBearing(Vector3 movement)
        {
            t1 = atan2f(f0, f2);
            return x0;
        }

        // RVA: 0x1F42558 Offset: 0x1F42558
        public float GetLocalYBearingToWorldPosition(Vector3 position)
        {
            t1 = UnityEngine.Component.get_transform(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F425DC;
            }
            UnityEngine.Transform.get_position(t1);
            t2 = UnityEngine.Component.get_transform(this);
            if (t2 == 0) {
                x0 = t2;
                goto L_1F425DC;
            }
            t3 = atan2f((f0 - f0), (f2 - f2));
            UnityEngine.Transform.get_eulerAngles(t2);
            return Pixelfactor.IP.Geometry.WrapDegreesForBearing(0); // tail call
            L_1F425DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F425E0 Offset: 0x1F425E0
        public static Unit GetRoot(Unit unit)
        {
            if ((*(0x3B0ACFD) & 1) != 0) {
                x19 = unit;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F42614;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ACFD) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F42614:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F42624;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F42624:
            t1 = UnityEngine.Object.op_Inequality(unit, 0);
            if ((t1 & 1) == 0) goto L_1F4264C;
            if (unit == 0) {
                x0 = t1;
                goto L_1F4265C;
            }
            return Pixelfactor.IP.Engine.Unit.GetRootUnit(unit); // tail call
            L_1F4264C:
            return 0;
            L_1F4265C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F42660 Offset: 0x1F42660
        public override string ToString()
        {
            if ((*(0x3B0ACFE) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F426BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("[Unit \"{0}\" ID:{1}]" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Unit" /* string literal */);
            *(0x3B0ACFE) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F426BC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F426CC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F426CC:
            t1 = UnityEngine.Object.op_Inequality(this, 0);
            if ((t1 & 1) == 0) goto L_1F42730;
            local_c = this.uniqueId;
            il2cpp_helper_0xB0EA88(typeof(int));
            t2 = UnityEngine.Object.get_name(this);
            t3 = System.String.Format("[Unit \"{0}\" ID:{1}]" /* string literal */, x0, t2);
            x0 = t3;
            goto L_1F4273C;
            L_1F42730:
            x0 = "Unit" /* string literal */;
            L_1F4273C:
            return x0;
        }

        // RVA: 0x1F4274C Offset: 0x1F4274C
        public override float GetSpeed()
        {
            return Pixelfactor.IP.Engine.Unit.get_CurrentSpeed(this); // tail call
        }

        // RVA: 0x1F42750 Offset: 0x1F42750
        public void InitAndFindParents()
        {
            Pixelfactor.IP.Engine.Unit.Init(this, 1); // tail call
            return;
        }

        // RVA: 0x1F36308 Offset: 0x1F36308
        public void Init(bool autoFindParents = True)
        {
            if ((*(0x3B0ACFF) & 1) != 0) {
                x1 = autoFindParents;
                x19 = this;
                x20 = autoFindParents;
                goto L_1F36388;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.TryGetComponent<AsteroidCluster>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.TryGetComponent<Cargo>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.TryGetComponent<DestructableUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.TryGetComponent<UnitComponentHolder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.TryGetComponent<Wormhole>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ACFF) = 1;
            L_1F36388:
            local_20 = 0;
            local_28 = 0;
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.hasInit != 0) goto L_1F36640;
            this.hasInit = 1;
            if (((this.Seed >> 31) & 1) == 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F363C8;
            }
            t1 = UnityEngine.Random.Range(0, 0x7fffffff);
            this.Seed = t1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F363C8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F363D8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F363D8:
            if (*(0x3B067FB) != 0) goto L_1F363F8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F363F8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F36414;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F36414:
            Pixelfactor.IP.Engine.Unit.SetEngine(this, MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.CollisionCollider;
                goto L_1F36438;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.CollisionCollider;
            L_1F36438:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) {
                x23 = &slot(methodof(UnityEngine.Component.TryGetComponent<DestructableUnit>()));
                goto L_1F36460;
            }
            Pixelfactor.IP.Engine.Unit.SetCollisionColliderEnabled(this, 0);
            x23 = &slot(methodof(UnityEngine.Component.TryGetComponent<DestructableUnit>()));
            L_1F36460:
            t3 = UnityEngine.Component.TryGetComponent<object>(this, (sp + 0x28));
            if ((t3 & 1) == 0) goto L_1F3649C;
            this.destructable = 0;
            IL2CPP_WRITE_BARRIER((this + 0x90), 0);
            if (MEM64((this + 0x90)) == 0) {
                x0 = MEM64((this + 0x90));
                goto L_1F36654;
            }
            MEM64(MEM64((this + 0x90)) + 0x20) = this;
            IL2CPP_WRITE_BARRIER((MEM64((this + 0x90)) + 0x20), this);
            L_1F3649C:
            t4 = UnityEngine.Component.TryGetComponent<object>(this, (sp + 0x20));
            if ((t4 & 1) == 0) goto L_1F364E0;
            this.wormholeComponent = 0;
            IL2CPP_WRITE_BARRIER((this + 0xB8), 0);
            if (MEM64((this + 0xB8)) == 0) {
                x0 = MEM64((this + 0xB8));
                goto L_1F36654;
            }
            Pixelfactor.IP.Engine.Wormhole.Init(MEM64((this + 0xB8)), this);
            L_1F364E0:
            t5 = UnityEngine.Component.TryGetComponent<object>(this, (sp + 0x18));
            if ((t5 & 1) == 0) goto L_1F36524;
            this.components = 0;
            IL2CPP_WRITE_BARRIER((this + 0x88), 0);
            if (MEM64((this + 0x88)) == 0) {
                x0 = MEM64((this + 0x88));
                goto L_1F36654;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.Init(MEM64((this + 0x88)), this);
            L_1F36524:
            t6 = UnityEngine.Component.TryGetComponent<object>(this, (sp + 0x10));
            if ((t6 & 1) == 0) goto L_1F36564;
            this.CargoComponent = 0;
            IL2CPP_WRITE_BARRIER((this + 0x80), 0);
            if (MEM64((this + 0x80)) == 0) {
                x0 = MEM64((this + 0x80));
                goto L_1F36654;
            }
            Pixelfactor.IP.Engine.Cargo.Init(MEM64((this + 0x80)), this);
            L_1F36564:
            t7 = UnityEngine.Component.TryGetComponent<object>(this, (sp + 8));
            if ((t7 & 1) == 0) goto L_1F36594;
            if (0 == 0) {
                x0 = 0;
                goto L_1F36654;
            }
            *(0x18) = this;
            IL2CPP_WRITE_BARRIER(0x18, this);
            L_1F36594:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.asteroid;
                goto L_1F365A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.asteroid;
            L_1F365A8:
            t8 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t8 & 1) == 0) goto L_1F365CC;
            if (this.asteroid == 0) {
                x0 = this.asteroid;
                goto L_1F36654;
            }
            Pixelfactor.IP.Engine.Asteroid.Init(this.asteroid, this);
            L_1F365CC:
            Pixelfactor.IP.Engine.Unit.ApplyUnitClass(this);
            if ((autoFindParents & 1) == 0) goto L_1F365E0;
            Pixelfactor.IP.Engine.Unit.FindParents(this);
            L_1F365E0:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.faction;
                goto L_1F365F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.faction;
            L_1F365F4:
            t9 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t9 & 1) == 0) goto L_1F36614;
            Pixelfactor.IP.Engine.Unit.OnFactionChanged(this, 0);
            L_1F36614:
            t10 = Pixelfactor.IP.Engine.Unit.CalculateDetectionRange(this);
            this.detectionRadius = t10;
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1F36654;
            }
            Pixelfactor.IP.Engine.EngineASX.OnUnitInitialised(this.engine, this);
            t11 = UnityEngine.Time.get_time();
            this.initTime = t11;
            L_1F36640:
            return;
            L_1F36654:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F42894 Offset: 0x1F42894
        public float get_SecondsSinceInit()
        {
            t1 = UnityEngine.Time.get_time();
            return x0;
        }

        // RVA: 0x1F428B4 Offset: 0x1F428B4
        private void OnEnable()
        {
            if ((*(0x3B0AD00) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F428E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD00) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F428E8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.engine;
                goto L_1F428FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.engine;
            L_1F428FC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F4292C;
            t2 = Pixelfactor.IP.Engine.Unit.CalculateShouldBeActive(this);
            Pixelfactor.IP.Engine.Unit.set_IsActiveInEngine(this, (t2 & 1)); // tail call
            return;
            L_1F4292C:
            return;
        }

        // RVA: 0x1F4024C Offset: 0x1F4024C
        public void CleanupUnit()
        {
            if ((*(0x3B0AD01) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F40298;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("{0}: Unit Cleanup" /* string literal */);
            *(0x3B0AD01) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F40298:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.engine;
                goto L_1F402AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.engine;
            L_1F402AC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F4039C;
            if (MEM32(typeof(Pixelfactor.IP.LogWrapper) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_1F402D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.LogWrapper));
            x20 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_1F402D8:
            t2 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t2 & 1) == 0) goto L_1F40328;
            t3 = System.String.Format("{0}: Unit Cleanup" /* string literal */, this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = t3;
                goto L_1F40314;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = t3;
            L_1F40314:
            Pixelfactor.IP.LogWrapper.Log(x20, this, 2);
            L_1F40328:
            Pixelfactor.IP.Engine.Unit.DestroyActiveUnit(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.components;
                goto L_1F40344;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.components;
            L_1F40344:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_1F40368;
            if (this.components == 0) {
                x0 = this.components;
                goto L_1F403A8;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.CleanupUnit(this.components);
            L_1F40368:
            Pixelfactor.IP.Engine.SectorObject.SetSector(this, 0, 0);
            Pixelfactor.IP.Engine.Unit.set_Faction(this, 0);
            Pixelfactor.IP.Engine.Unit.SetEngine(this, 0); // tail call
            return;
            L_1F4039C:
            return;
            L_1F403A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F38C94 Offset: 0x1F38C94
        public int GetShieldIndex(Vector3 worldPosition)
        {
            t1 = UnityEngine.Component.get_transform(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F38D40;
            }
            t2 = UnityEngine.Transform.InverseTransformPoint(t1, 0);
            t3 = atan2f(f0, f2);
            t4 = Pixelfactor.Maths.WrapValue(0, x1, x2);
            return ((((t4 / 0x42700000) == 0x7f800000 ? -0x80000000 : ((int)((t4 / 0x42700000)))) < 5 ? ((t4 / 0x42700000) == 0x7f800000 ? -0x80000000 : ((int)((t4 / 0x42700000)))) : 5) & ~ (((t4 / 0x42700000) == 0x7f800000 ? -0x80000000 : ((int)((t4 / 0x42700000)))) < 5 ? ((t4 / 0x42700000) == 0x7f800000 ? -0x80000000 : ((int)((t4 / 0x42700000)))) : 5));
            L_1F38D40:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F429E8 Offset: 0x1F429E8
        public void GenerateLoot()
        {
            if ((*(0x3B0AD02) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F42A54;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<UnitLootData>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitLootItem>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitLootItem>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD02) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F42A54:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.unitClass;
                goto L_1F42A68;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.unitClass;
            L_1F42A68:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F42D4C;
            if (this.engine == 0) {
                x0 = t1;
                goto L_1F42D6C;
            }
            if (MEM64(this.engine + 0x678) == 0) {
                x0 = t1;
                goto L_1F42D6C;
            }
            if (MEM8(MEM64(this.engine + 0x678) + 0xEC) == 0) goto L_1F42CD4;
            t2 = UnityEngine.Component.GetComponent<object>(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t2;
                goto L_1F42AC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t2;
            L_1F42AC0:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1F42B58;
            if (x20 == 0) {
                x0 = t3;
                goto L_1F42D6C;
            }
            if (MEM64(x20 + 0x18) == 0) {
                x0 = MEM64(x20 + 0x18);
                goto L_1F42D6C;
            }
            x0 = MEM64(x20 + 0x18);
            x21 = 0;
            x23 = &slot(methodof(System.Collections.Generic.List<UnitLootItem>.get_Item()));
            L_1F42AEC:
            if (x21 >= MEM32(x0 + 0x18)) goto L_1F42CD4;
            t4 = System.Collections.Generic.List<object>.get_Item(x0, x21);
            if (t4 == 0) goto L_1F42B48;
            t5 = UnityEngine.Random.get_value();
            if (t5 >= 0) goto L_1F42B48;
            t6 = UnityEngine.Random.Range(MEM32(t4 + 0x1C), (MEM32(t4 + 0x18) + 1));
            if (t6 < 1) goto L_1F42B48;
            Pixelfactor.IP.Engine.Unit.CreateLootItem(this, MEM64(t4 + 0x10), t6);
            L_1F42B48:
            if (MEM64(x20 + 0x18) != 0) {
                x0 = MEM64(x20 + 0x18);
                x21 = (x21 + 1);
                goto L_1F42AEC;
            }
            x0 = MEM64(x20 + 0x18);
            goto L_1F42D6C;
            L_1F42B58:
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1F42D6C;
            }
            t7 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(this.engine);
            if (t7 == 0) {
                x0 = t7;
                goto L_1F42D6C;
            }
            if (MEM64(t7 + 0x438) == 0) {
                x0 = t7;
                goto L_1F42D6C;
            }
            x0 = t7;
            x20 = t7;
            x21 = &slot(typeof(System.Math));
            x24 = 0;
            x25 = 0x3b07000;
            x26 = 1;
            x27 = 0x7f800000;
            x28 = -0x80000000;
            x8 = MEM64(t7 + 0x438);
            L_1F42B94:
            if (x24 >= MEM32(x8 + 0x18)) goto L_1F42CD4;
            if (x24 >= MEM32(x8 + 0x18)) goto L_1F42D70;
            if (this.unitClass == 0) goto L_1F42D6C;
            if (MEM64(x20 + 0x458) == 0) goto L_1F42D6C;
            if (x24 >= MEM32(MEM64(x20 + 0x458) + 0x18)) goto L_1F42D70;
            if (MEM8(x25 + 0x29D) != 0) {
                f8 = MEM32((MEM64(x20 + 0x458) + x24) + 0x20);
                f9 = (float)(MEM32(this.unitClass + 0xC0));
                x22 = MEM64((x8 + x24) + 0x20);
                goto L_1F42BF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x25 + 0x29D) = x26;
            f8 = MEM32((MEM64(x20 + 0x458) + x24) + 0x20);
            f9 = (float)(MEM32(this.unitClass + 0xC0));
            x22 = MEM64((x8 + x24) + 0x20);
            L_1F42BF0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                f8 = (f9 / f8);
                x0 = MEM64(x21);
                goto L_1F42C04;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            f8 = (f9 / f8);
            L_1F42C04:
            if (MEM64(x20 + 0x450) == 0) goto L_1F42D6C;
            if (x24 >= MEM32(MEM64(x20 + 0x450) + 0x18)) goto L_1F42D70;
            if (MEM8(x25 + 0x29D) != 0) {
                f8 = MEM32(x20 + 0x440);
                f9 = (float)(((((int)(f8)) == x27 ? x28 : x8) < MEM32((MEM64(x20 + 0x450) + x24) + 0x20) ? MEM32((MEM64(x20 + 0x450) + x24) + 0x20) : (((int)(f8)) == x27 ? x28 : x8)));
                x23 = ((((int)(f8)) == x27 ? x28 : x8) < MEM32((MEM64(x20 + 0x450) + x24) + 0x20) ? MEM32((MEM64(x20 + 0x450) + x24) + 0x20) : (((int)(f8)) == x27 ? x28 : x8));
                goto L_1F42C58;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x25 + 0x29D) = x26;
            f8 = MEM32(x20 + 0x440);
            f9 = (float)(((((int)(f8)) == x27 ? x28 : x8) < MEM32((MEM64(x20 + 0x450) + x24) + 0x20) ? MEM32((MEM64(x20 + 0x450) + x24) + 0x20) : (((int)(f8)) == x27 ? x28 : x8)));
            x23 = ((((int)(f8)) == x27 ? x28 : x8) < MEM32((MEM64(x20 + 0x450) + x24) + 0x20) ? MEM32((MEM64(x20 + 0x450) + x24) + 0x20) : (((int)(f8)) == x27 ? x28 : x8));
            L_1F42C58:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                f8 = (f8 * f9);
                x0 = MEM64(x21);
                goto L_1F42C6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            f8 = (f8 * f9);
            L_1F42C6C:
            if (MEM64(x20 + 0x448) == 0) goto L_1F42D6C;
            if (x24 >= MEM32(MEM64(x20 + 0x448) + 0x18)) goto L_1F42D70;
            t8 = UnityEngine.Random.Range(x23, (((((int)(f8)) == x27 ? x28 : x8) > MEM32((MEM64(x20 + 0x448) + x24) + 0x20) ? MEM32((MEM64(x20 + 0x448) + x24) + 0x20) : (((int)(f8)) == x27 ? x28 : x8)) + 1));
            t9 = Pixelfactor.IP.Engine.Unit.CreateLootItem(this, x22, t8);
            if (MEM64(x20 + 0x438) != 0) {
                x0 = t9;
                x24 = (x24 + 1);
                x8 = MEM64(x20 + 0x438);
                goto L_1F42B94;
            }
            x0 = t9;
            goto L_1F42D6C;
            L_1F42CD4:
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1F42D6C;
            }
            t10 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(this.engine);
            if (t10 == 0) {
                x0 = t10;
                goto L_1F42D6C;
            }
            if (MEM8(t10 + 0x400) == 0) goto L_1F42D4C;
            if (this.unitClass == 0) {
                x0 = t10;
                goto L_1F42D6C;
            }
            if ((MEM32(this.unitClass + 0xE0) - 1) > 1) goto L_1F42D4C;
            t11 = INDIRECT_CALL(MEM64(MEM64(this) + 0x1B8))(this, MEM64(MEM64(this) + 0x1C0), x2, x3, x4, x5, x6, x7);
            return Pixelfactor.IP.Engine.UnitClass.CreateDebris(this.unitClass, this.engine, MEM64(this + 0x20), x3); // tail call
            L_1F42D4C:
            return;
            L_1F42D6C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F42D70:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x1F42D74 Offset: 0x1F42D74
        public Cargo CreateLootItem(CargoClass cargoClass, int quantity)
        {
            if ((*(0x3B0AD03) & 1) != 0) {
                x1 = cargoClass;
                x19 = this;
                x2 = quantity;
                x20 = quantity;
                x21 = cargoClass;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1F42DE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.GetComponent<Rigidbody>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Attempting to create cargo item with null scene" /* string literal */);
            *(0x3B0AD03) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1F42DE0:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = MEM64(this + 0x20);
                goto L_1F42DF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = MEM64(this + 0x20);
            L_1F42DF4:
            t1 = UnityEngine.Object.op_Equality(x22, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1F42E38;
            }
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x22 = &slot("Attempting to create cargo item with null scene" /* string literal */);
                goto L_1F42E28;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x22 = &slot("Attempting to create cargo item with null scene" /* string literal */);
            L_1F42E28:
            UnityEngine.Debug.LogError(MEM64(x22), this);
            L_1F42E38:
            if (this.unitClass == 0) goto L_1F42F58;
            if (MEM64(this.unitClass + 0x40) == 0) goto L_1F42F58;
            t2 = UnityEngine.Random.Range(0, x1);
            Pixelfactor.Maths.RandomXZDirection();
            t3 = INDIRECT_CALL(MEM64(MEM64(this) + 0x1B8))(this, MEM64(MEM64(this) + 0x1C0), x2, x3, x4, x5, x6, x7);
            t4 = Pixelfactor.IP.Engine.Unit.CreateCargoItem(this, cargoClass, quantity, x3);
            if (t4 == 0) {
                x0 = t4;
                goto L_1F42F58;
            }
            t5 = UnityEngine.Component.get_gameObject(t4);
            if (this.isActiveInEngine == 0) {
                x20 = t4;
                goto L_1F42F3C;
            }
            if (t5 == 0) {
                x0 = t5;
                goto L_1F42F58;
            }
            t6 = UnityEngine.GameObject.GetComponent<object>(t5);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                x19 = t5;
                x20 = t4;
                x21 = t6;
                x22 = &slot(methodof(UnityEngine.GameObject.GetComponent<Rigidbody>()));
                goto L_1F42F08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            f10 = f2;
            f8 = f0;
            f9 = f1;
            x19 = t5;
            x20 = t4;
            x21 = t6;
            x22 = &slot(methodof(UnityEngine.GameObject.GetComponent<Rigidbody>()));
            L_1F42F08:
            t7 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t7 & 1) == 0) goto L_1F42F3C;
            t8 = UnityEngine.GameObject.GetComponent<object>(x19);
            Pixelfactor.IP.Engine.Unit.ApplyCargoForces(t8, t8, x2);
            L_1F42F3C:
            return x20;
            L_1F42F58:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F4331C Offset: 0x1F4331C
        public Cargo CreateCargoItem(CargoClass cargoClass, int quantity, Vector3 sectorPosition)
        {
            if (this.engine == 0) {
                x0 = this;
                x1 = cargoClass;
                x2 = quantity;
                x3 = sectorPosition;
                goto L_1F43340;
            }
            return Pixelfactor.IP.Engine.Unit.CreateCargoItem(cargoClass, MEM64(this.engine + 0x388), quantity, MEM64(this + 0x20), x4); // tail call
            L_1F43340:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F43514 Offset: 0x1F43514
        public static Cargo CreateCargoItem(CargoClass cargoClass, Cargo prefab, int quantity, Sector sector, Vector3 sectorPosition)
        {
            if ((*(0x3B0AD04) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x1 = prefab;
                x19 = quantity;
                x2 = quantity;
                x20 = sector;
                x21 = cargoClass;
                x22 = prefab;
                x24 = &slot(typeof(UnityEngine.Object));
                x3 = sector;
                x4 = sectorPosition;
                goto L_1F435A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.InstantiateAndGetComponent<Cargo>()));
            IL2CPP_RUNTIME_CLASS_INIT("Cannot create cargo item. Null cargo class" /* string literal */);
            *(0x3B0AD04) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            x24 = &slot(typeof(UnityEngine.Object));
            L_1F435A0:
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_1F435B0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_1F435B0:
            t1 = UnityEngine.Object.op_Equality(cargoClass, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1F435F8;
            }
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x19 = &slot("Cannot create cargo item. Null cargo class" /* string literal */);
                goto L_1F435E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x19 = &slot("Cannot create cargo item. Null cargo class" /* string literal */);
            L_1F435E4:
            UnityEngine.Debug.LogError(MEM64(x19));
            x22 = 0;
            goto L_1F43704;
            L_1F435F8:
            if (sector == 0) goto L_1F43724;
            t2 = UnityEngine.Component.get_transform(sector);
            t3 = Pixelfactor.IP.UnityObjectHelper.InstantiateAndGetComponent<object>(x22, t2);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F43724;
            }
            t4 = UnityEngine.Component.get_transform(t3);
            t5 = UnityEngine.Component.get_transform(sector);
            if (t4 == 0) {
                x0 = t5;
                goto L_1F43724;
            }
            UnityEngine.Transform.SetParent(t4, t5, 1);
            t6 = UnityEngine.Component.get_transform(t3);
            if (t6 == 0) {
                x0 = t6;
                goto L_1F43724;
            }
            UnityEngine.Transform.set_localPosition(t6, 0);
            t7 = UnityEngine.Component.get_transform(t3);
            t8 = UnityEngine.Random.get_rotation();
            if (t7 == 0) {
                x0 = t8;
                goto L_1F43724;
            }
            UnityEngine.Transform.set_localRotation(t7, 0);
            t9 = UnityEngine.Component.GetComponent<object>(t3);
            if (t9 == 0) {
                x0 = t9;
                goto L_1F43724;
            }
            Pixelfactor.IP.Engine.Unit.Init(t9, 0);
            MEM8(t3 + 0x28) = 1;
            MEM64(t3 + 0x18) = cargoClass;
            IL2CPP_WRITE_BARRIER((t3 + 0x18), cargoClass);
            Pixelfactor.IP.Engine.Cargo.SetSpawnTime(t3);
            if (MEM64(t3 + 0x40) == 0) {
                x0 = MEM64(t3 + 0x40);
                goto L_1F43724;
            }
            Pixelfactor.IP.Engine.SectorObject.set_Sector(MEM64(t3 + 0x40), sector);
            MEM32(t3 + 0x38) = x19;
            Pixelfactor.IP.Engine.Cargo.SetHealthBasedOnVolume(t3);
            x22 = t3;
            L_1F43704:
            return x22;
            L_1F43724:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F3AC6C Offset: 0x1F3AC6C
        public void AwardPlayerWithKilledUnitXp(Faction attackerFaction)
        {
            if ((*(0x3B0AD05) & 1) != 0) {
                x1 = attackerFaction;
                x19 = this;
                x20 = attackerFaction;
                goto L_1F3AC9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD05) = 1;
            L_1F3AC9C:
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1F3AD90;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(this.engine);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F3AD90;
            }
            if (MEM8(t1 + 0x4B8) == 0) goto L_1F3AD84;
            if (this.unitClass == 0) {
                x0 = t1;
                goto L_1F3AD90;
            }
            if (MEM32(this.unitClass + 0xBC) < 2) goto L_1F3AD84;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F3ACE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F3ACE4:
            t2 = UnityEngine.Object.op_Inequality(attackerFaction, 0);
            if ((t2 & 1) == 0) goto L_1F3AD84;
            if (attackerFaction == 0) {
                x0 = t2;
                goto L_1F3AD90;
            }
            t3 = Pixelfactor.IP.Engine.Factions.Faction.get_IsPlayerFaction(attackerFaction);
            if ((t3 & 1) == 0) goto L_1F3AD84;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = this.faction;
                goto L_1F3AD20;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = this.faction;
            L_1F3AD20:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) goto L_1F3AD84;
            if (this.faction == 0) {
                x0 = this.faction;
                goto L_1F3AD90;
            }
            t5 = Pixelfactor.IP.Engine.Factions.Faction.IsHostileTo(this.faction, attackerFaction);
            if ((t5 & 1) == 0) goto L_1F3AD84;
            if (this.engine == 0) {
                x0 = t5;
                goto L_1F3AD90;
            }
            if (this.unitClass == 0) {
                x0 = t5;
                goto L_1F3AD90;
            }
            if (MEM64(this.engine + 0x4B0) == 0) {
                x0 = MEM64(this.engine + 0x4B0);
                goto L_1F3AD90;
            }
            Pixelfactor.IP.Engine.GamePlayer.AddXp(MEM64(this.engine + 0x4B0), ((MEM32(this.unitClass + 0xBC) < 0 ? (MEM32(this.unitClass + 0xBC) + 1) : MEM32(this.unitClass + 0xBC)) >>s 1)); // tail call
            return;
            L_1F3AD84:
            return;
            L_1F3AD90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F3AA60 Offset: 0x1F3AA60
        public void UpdateRigidBodyOnDeath()
        {
            if ((*(0x3B0AD06) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                x22 = &slot(methodof(UnityEngine.Component.GetComponent<Rigidbody>()));
                goto L_1F3AAB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Rigidbody>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD06) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            x22 = &slot(methodof(UnityEngine.Component.GetComponent<Rigidbody>()));
            L_1F3AAB4:
            t1 = UnityEngine.Component.GetComponent<object>(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = t1;
                goto L_1F3AAD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = t1;
            L_1F3AAD8:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F3AC50;
            if (x20 == 0) {
                x0 = t2;
                goto L_1F3AC68;
            }
            UnityEngine.Rigidbody.set_freezeRotation(x20, 0);
            UnityEngine.Rigidbody.set_constraints(x20, 4);
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1F3AC68;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(this.engine);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F3AC68;
            }
            UnityEngine.Rigidbody.set_angularDrag(x20, 0);
            t4 = UnityEngine.Random.get_value();
            UnityEngine.Quaternion.Internal_FromEulerRad(0);
            if (*(0x3B0666E) != 0) {
                f10 = f2;
                f11 = f3;
                f8 = f0;
                f9 = f1;
                goto L_1F3AB94;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666E) = 1;
            f10 = f2;
            f11 = f3;
            f8 = f0;
            f9 = f1;
            L_1F3AB94:
            UnityEngine.Quaternion.op_Multiply(0, x1);
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1F3AC68;
            }
            t5 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(this.engine);
            if (t5 == 0) {
                x0 = t5;
                goto L_1F3AC68;
            }
            t6 = UnityEngine.Random.Range(0, x1);
            t7 = UnityEngine.Rigidbody.get_mass(x20);
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1F3AC68;
            }
            t8 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(this.engine);
            if (t8 == 0) {
                x0 = t8;
                goto L_1F3AC68;
            }
            UnityEngine.Rigidbody.AddTorque(x20, 1, 0); // tail call
            return;
            L_1F3AC50:
            return;
            L_1F3AC68:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F37BE8 Offset: 0x1F37BE8
        public void SafeDestroy()
        {
            if ((*(0x3B0AD07) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_1F37C34;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("{0}: DestroyGameObject" /* string literal */);
            *(0x3B0AD07) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_1F37C34:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F37C44;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F37C44:
            t1 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t1 & 1) == 0) {
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F37C9C;
            }
            t2 = System.String.Format("{0}: DestroyGameObject" /* string literal */, this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = t2;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F37C88;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = t2;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F37C88:
            Pixelfactor.IP.LogWrapper.Log(x20, this, 2);
            L_1F37C9C:
            Pixelfactor.IP.Engine.Unit.CleanupUnit(this);
            t3 = UnityEngine.Component.get_gameObject(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = t3;
                goto L_1F37CC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = t3;
            L_1F37CC8:
            UnityEngine.Object.Destroy(x19); // tail call
            return;
        }

        // RVA: 0x1F4373C Offset: 0x1F4373C
        public bool IsHostileTo(Unit otherUnit)
        {
            if ((*(0x3B0AD08) & 1) != 0) {
                x1 = otherUnit;
                x19 = this;
                x20 = otherUnit;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F43778;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD08) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F43778:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1F43788;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1F43788:
            t1 = UnityEngine.Object.op_Inequality(otherUnit, 0);
            if ((t1 & 1) == 0) goto L_1F437B8;
            if (otherUnit == 0) {
                x0 = t1;
                goto L_1F437CC;
            }
            return Pixelfactor.IP.Engine.Unit.IsHostileTo(this, MEM64(otherUnit + 0xA8)); // tail call
            L_1F437B8:
            return 0;
            L_1F437CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F43890 Offset: 0x1F43890
        public bool IsHostileToTwoWay(Unit otherUnit)
        {
            if ((*(0x3B0AD09) & 1) != 0) {
                x1 = otherUnit;
                x19 = this;
                x20 = otherUnit;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F438CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD09) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F438CC:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1F438DC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1F438DC:
            t1 = UnityEngine.Object.op_Inequality(otherUnit, 0);
            if ((t1 & 1) == 0) goto L_1F4390C;
            if (otherUnit == 0) {
                x0 = t1;
                goto L_1F43938;
            }
            t2 = Pixelfactor.IP.Engine.Unit.IsHostileTo(this, MEM64(otherUnit + 0xA8));
            if ((t2 & 1) == 0) goto L_1F43920;
            x0 = 1;
            goto L_1F43910;
            L_1F4390C:
            x0 = 0;
            L_1F43910:
            return x0;
            L_1F43920:
            return Pixelfactor.IP.Engine.Unit.IsHostileTo(otherUnit, this); // tail call
            L_1F43938:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F437D0 Offset: 0x1F437D0
        public bool IsHostileTo(Faction otherFaction)
        {
            if ((*(0x3B0AD0A) & 1) != 0) {
                x1 = otherFaction;
                x19 = otherFaction;
                x20 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F4380C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD0A) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F4380C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.faction;
                goto L_1F43820;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.faction;
            L_1F43820:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_1F43878;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1F43844;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1F43844:
            t2 = UnityEngine.Object.op_Inequality(otherFaction, 0);
            if ((t2 & 1) == 0) goto L_1F43878;
            if (this.faction == 0) {
                x0 = this.faction;
                goto L_1F4388C;
            }
            return Pixelfactor.IP.Engine.Factions.Faction.IsHostileTo(this.faction, otherFaction); // tail call
            L_1F43878:
            return 0;
            L_1F4388C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F4393C Offset: 0x1F4393C
        public bool IsHostileToTwoWay(Faction otherFaction)
        {
            if ((*(0x3B0AD0B) & 1) != 0) {
                x1 = otherFaction;
                x19 = otherFaction;
                x20 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F43978;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD0B) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F43978:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.faction;
                goto L_1F4398C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.faction;
            L_1F4398C:
            t1 = UnityEngine.Object.op_Equality(otherFaction, x21);
            if ((t1 & 1) != 0) goto L_1F43A0C;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.faction;
                goto L_1F439B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.faction;
            L_1F439B4:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1F43A0C;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1F439D8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1F439D8:
            t3 = UnityEngine.Object.op_Inequality(otherFaction, 0);
            if ((t3 & 1) == 0) goto L_1F43A0C;
            if (this.faction == 0) {
                x0 = this.faction;
                goto L_1F43A40;
            }
            t4 = Pixelfactor.IP.Engine.Factions.Faction.IsHostileTo(this.faction, otherFaction);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1F43A20;
            }
            x0 = 1;
            goto L_1F43A10;
            L_1F43A0C:
            x0 = 0;
            L_1F43A10:
            return x0;
            L_1F43A20:
            if (otherFaction == 0) goto L_1F43A40;
            return Pixelfactor.IP.Engine.Factions.Faction.IsHostileTo(otherFaction, this.faction); // tail call
            L_1F43A40:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F43A44 Offset: 0x1F43A44
        public bool IsHostileToOrAlwaysHostileToTwoWay(Faction otherFaction)
        {
            if ((*(0x3B0AD0C) & 1) != 0) {
                x1 = otherFaction;
                x19 = otherFaction;
                x20 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F43A80;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD0C) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F43A80:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.faction;
                goto L_1F43A94;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.faction;
            L_1F43A94:
            t1 = UnityEngine.Object.op_Equality(otherFaction, x21);
            if ((t1 & 1) != 0) goto L_1F43B14;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.faction;
                goto L_1F43ABC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.faction;
            L_1F43ABC:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1F43B14;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1F43AE0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1F43AE0:
            t3 = UnityEngine.Object.op_Inequality(otherFaction, 0);
            if ((t3 & 1) == 0) goto L_1F43B14;
            if (this.faction == 0) {
                x0 = this.faction;
                goto L_1F43B48;
            }
            t4 = Pixelfactor.IP.Engine.Factions.Faction.IsHostileToOrAlwaysHostileTo(this.faction, otherFaction);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1F43B28;
            }
            x0 = 1;
            goto L_1F43B18;
            L_1F43B14:
            x0 = 0;
            L_1F43B18:
            return x0;
            L_1F43B28:
            if (otherFaction == 0) goto L_1F43B48;
            return Pixelfactor.IP.Engine.Factions.Faction.IsHostileToOrAlwaysHostileTo(otherFaction, this.faction); // tail call
            L_1F43B48:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F43B4C Offset: 0x1F43B4C
        public bool get_IsValidAndNotDestroyed()
        {
            return this.isValidAndNotDestroyed;
        }

        // RVA: 0x1F43B54 Offset: 0x1F43B54
        public override bool get_IsValid()
        {
            if ((*(0x3B0AD0D) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F43B88;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD0D) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F43B88:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.engine;
                goto L_1F43B9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.engine;
            L_1F43B9C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F43C00;
            if (((this.uniqueId >> 31) & 1) != 0) goto L_1F43C00;
            t2 = UnityEngine.Component.get_gameObject(this);
            if (t2 == 0) {
                x0 = t2;
                goto L_1F43C10;
            }
            t3 = UnityEngine.GameObject.get_activeSelf(t2);
            if ((t3 & 1) == 0) goto L_1F43C00;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = MEM64(this + 0x20);
                goto L_1F43BE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = MEM64(this + 0x20);
            L_1F43BE8:
            return UnityEngine.Object.op_Inequality(x19, 0); // tail call
            L_1F43C00:
            return 0;
            L_1F43C10:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F43C14 Offset: 0x1F43C14
        private bool CalculateIsValidAndNotDestroyed()
        {
            t1 = INDIRECT_CALL(MEM64(MEM64(this) + 0x1C8))(this, MEM64(MEM64(this) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1F43C3C;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_IsDestroyed(this);
            x0 = t2;
            x8 = (t2 ^ 1);
            goto L_1F43C40;
            L_1F43C3C:
            x8 = 0;
            L_1F43C40:
            return (x8 & 1);
        }

        // RVA: 0x1F39FB4 Offset: 0x1F39FB4
        internal void RefreshIsValidAndNotDestroyed()
        {
            t1 = INDIRECT_CALL(MEM64(MEM64(this) + 0x1C8))(this, MEM64(MEM64(this) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t1 & 1) == 0) {
                x19 = this;
                goto L_1F39FE0;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_IsDestroyed(this);
            x8 = ((-t2) & 1);
            goto L_1F39FE4;
            L_1F39FE0:
            x8 = 0;
            L_1F39FE4:
            this.isValidAndNotDestroyed = x8;
            return;
        }

        // RVA: 0x1F43C4C Offset: 0x1F43C4C
        public bool IsTargettable(Faction sourceFaction)
        {
            if ((*(0x3B0AD0E) & 1) != 0) {
                x1 = sourceFaction;
                x19 = sourceFaction;
                x20 = this;
                goto L_1F43C8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD0E) = 1;
            L_1F43C8C:
            if (this.isValidAndNotDestroyed == 0) goto L_1F43CA0;
            t1 = Pixelfactor.IP.Engine.Unit.get_IsDocked(this);
            if ((t1 & 1) == 0) goto L_1F43CA8;
            L_1F43CA0:
            x0 = 0;
            goto L_1F43D28;
            L_1F43CA8:
            t2 = Pixelfactor.IP.Engine.Unit.get_IsFullyCloaked(this);
            if ((t2 & 1) == 0) goto L_1F43D24;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F43CCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F43CCC:
            if (*(0x3B07B16) != 0) goto L_1F43CEC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F43CEC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F43D00;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F43D00:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F43DB0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F43DB0;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) == 0) goto L_1F43DB0;
            if (MEM8(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) + 0x48) == 0) goto L_1F43D38;
            L_1F43D24:
            x0 = 1;
            L_1F43D28:
            return x0;
            L_1F43D38:
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = this.faction;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F43D54;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = this.faction;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F43D54:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_1F43CA0;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.faction;
                goto L_1F43D7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.faction;
            L_1F43D7C:
            t4 = UnityEngine.Object.op_Equality(x21, sourceFaction);
            if ((t4 & 1) != 0) goto L_1F43D24;
            if (this.faction == 0) {
                x0 = this.faction;
                goto L_1F43DB0;
            }
            return Pixelfactor.IP.Engine.Factions.Faction.IsAlliedTo(this.faction, sourceFaction); // tail call
            L_1F43DB0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F43DB4 Offset: 0x1F43DB4
        public bool IsTargettableQuick()
        {
            if ((*(0x3B0AD0F) & 1) != 0) {
                x19 = this;
                goto L_1F43DE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0AD0F) = 1;
            L_1F43DE0:
            if (this.isValidAndNotDestroyed == 0) goto L_1F43DF4;
            t1 = Pixelfactor.IP.Engine.Unit.get_IsDocked(this);
            if ((t1 & 1) == 0) goto L_1F43E04;
            L_1F43DF4:
            x0 = 0;
            L_1F43DF8:
            return x0;
            L_1F43E04:
            t2 = Pixelfactor.IP.Engine.Unit.get_IsFullyCloaked(this);
            if ((t2 & 1) == 0) goto L_1F43E88;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F43E28;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F43E28:
            if (*(0x3B07B16) != 0) goto L_1F43E48;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F43E48:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1F43E5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1F43E5C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F43E90;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F43E90;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) == 0) goto L_1F43E90;
            x0 = (MEM8(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) + 0x48) != 0 ? 1 : 0);
            goto L_1F43DF8;
            L_1F43E88:
            x0 = 1;
            goto L_1F43DF8;
            L_1F43E90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F43E94 Offset: 0x1F43E94
        public bool get_IsDockable()
        {
            if ((*(0x3B0AD10) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F43EC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD10) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F43EC8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.components;
                goto L_1F43EDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.components;
            L_1F43EDC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F43F30;
            if (this.components == 0) {
                x0 = this.components;
                goto L_1F43F40;
            }
            t2 = Pixelfactor.IP.Engine.UnitComponentHolder.get_IsDockable(this.components);
            if ((t2 & 1) == 0) goto L_1F43F30;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = this.faction;
                goto L_1F43F18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = this.faction;
            L_1F43F18:
            return UnityEngine.Object.op_Inequality(x19, 0); // tail call
            L_1F43F30:
            return 0;
            L_1F43F40:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F43F44 Offset: 0x1F43F44
        public bool get_IsDockableAndNotDocked()
        {
            if ((*(0x3B0AD11) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F43F78;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD11) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F43F78:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.components;
                goto L_1F43F8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.components;
            L_1F43F8C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F43FF4;
            if (this.components == 0) {
                x0 = this.components;
                goto L_1F44004;
            }
            t2 = Pixelfactor.IP.Engine.UnitComponentHolder.get_IsDockable(this.components);
            if ((t2 & 1) == 0) goto L_1F43FF4;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.faction;
                goto L_1F43FC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.faction;
            L_1F43FC8:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1F43FF4;
            if (this.components == 0) {
                x0 = this.components;
                goto L_1F44004;
            }
            return Pixelfactor.IP.Engine.UnitComponentHolder.get_IsDockableAndNotDocked(this.components); // tail call
            L_1F43FF4:
            return 0;
            L_1F44004:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F44008 Offset: 0x1F44008
        public bool get_CanDock()
        {
            if (this.isValidAndNotDestroyed == 0) goto L_1F44014;
            return Pixelfactor.IP.Engine.Unit.get_IsMobile(this); // tail call
            L_1F44014:
            return 0;
        }

        // RVA: 0x1F440B4 Offset: 0x1F440B4
        public bool IsCollisionDamageApplied(Unit otherUnit, float forceOfImpact)
        {
            if ((*(0x3B0AD12) & 1) != 0) {
                f8 = f0;
                x0 = this;
                x1 = otherUnit;
                x19 = this;
                x2 = forceOfImpact;
                x20 = otherUnit;
                goto L_1F440EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD12) = 1;
            f8 = f0;
            L_1F440EC:
            if (otherUnit == 0) goto L_1F441C4;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(otherUnit + 0xA8);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F4410C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(otherUnit + 0xA8);
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F4410C:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) != 0) goto L_1F4418C;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = this.faction;
                goto L_1F44134;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = this.faction;
            L_1F44134:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F4415C;
            }
            if (this.faction == 0) {
                x0 = this.faction;
                goto L_1F441C4;
            }
            t3 = Pixelfactor.IP.Engine.Factions.Faction.get_IsPlayerFaction(this.faction);
            if ((t3 & 1) != 0) goto L_1F4418C;
            x0 = t3;
            L_1F4415C:
            if (x20 == 0) goto L_1F441C4;
            t4 = Pixelfactor.IP.Engine.Factions.Faction.get_IsPlayerFaction(x20);
            if ((t4 & 1) != 0) goto L_1F4418C;
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1F441C4;
            }
            t5 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(this.engine);
            if (t5 == 0) {
                x0 = t5;
                goto L_1F441C4;
            }
            if (MEM8(t5 + 0x33D) == 0) goto L_1F441BC;
            L_1F4418C:
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1F441C4;
            }
            t6 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(this.engine);
            if (t6 == 0) {
                x0 = t6;
                goto L_1F441C4;
            }
            x0 = (MEM32(t6 + 0x550) < 0 ? 1 : 0);
            L_1F441AC:
            return x0;
            L_1F441BC:
            x0 = 0;
            goto L_1F441AC;
            L_1F441C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F441C8 Offset: 0x1F441C8
        public void EnterWormhole(Wormhole wormhole, Nullable<float> distanceFromWormholeMultiplier)
        {
            local_18 = distanceFromWormholeMultiplier;
            if ((*(0x3B0AD13) & 1) != 0) {
                x0 = this;
                x1 = wormhole;
                x19 = this;
                x2 = distanceFromWormholeMultiplier;
                x21 = wormhole;
                x22 = distanceFromWormholeMultiplier;
                goto L_1F44268;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("{0} attempted to enter gate with null target scene" /* string literal */);
            *(0x3B0AD13) = 1;
            L_1F44268:
            if (wormhole == 0) goto L_1F448F4;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(wormhole + 0x18);
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1F44288;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(wormhole + 0x18);
            x23 = &slot(typeof(UnityEngine.Object));
            L_1F44288:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F442C8;
            if ((distanceFromWormholeMultiplier & 0xff) == 0) goto L_1F44338;
            System.Nullable<float>.get_Value((sp + 0x18));
            Pixelfactor.IP.Engine.Wormhole.GetSafeTargetSectorPositionWithExitDistanceMultiplier(wormhole, 0);
            goto L_1F44344;
            L_1F442C8:
            t2 = System.String.Format("{0} attempted to enter gate with null target scene" /* string literal */, this);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x19 = t2;
                goto L_1F44300;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x19 = t2;
            L_1F44300:
            UnityEngine.Debug.LogWarning(x19, wormhole); // tail call
            return;
            L_1F44338:
            Pixelfactor.IP.Engine.Wormhole.GetTargetSectorPosition(wormhole);
            L_1F44344:
            Pixelfactor.IP.Engine.Wormhole.GetTargetRotation(wormhole);
            Pixelfactor.IP.Engine.Unit.PlayerWormholeEntryAudio(x19);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                f10 = f2;
                f11 = f0;
                f12 = f1;
                f13 = f2;
                f14 = f3;
                f8 = f0;
                f9 = f1;
                x22 = MEM64(x19 + 0xA8);
                goto L_1F44388;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            f10 = f2;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            f14 = f3;
            f8 = f0;
            f9 = f1;
            x22 = MEM64(x19 + 0xA8);
            L_1F44388:
            t3 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t3 & 1) == 0) goto L_1F44404;
            if (MEM64(x19 + 0xA8) == 0) {
                x0 = t3;
                goto L_1F448F4;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = MEM64(MEM64(x19 + 0xA8) + 0xA0);
                goto L_1F443B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = MEM64(MEM64(x19 + 0xA8) + 0xA0);
            L_1F443B8:
            t4 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t4 & 1) == 0) goto L_1F44404;
            if (x22 == 0) {
                x0 = t4;
                goto L_1F448F4;
            }
            Pixelfactor.IP.Engine.Factions.FactionIntel.EnterWormhole(x22, wormhole);
            Pixelfactor.IP.Engine.Factions.FactionIntel.DiscoverUnit(x22, MEM64(wormhole + 0x68), 1);
            Pixelfactor.IP.Engine.Factions.FactionIntel.DiscoverSector(x22, x20);
            L_1F44404:
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F4441C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F4441C:
            if (*(0x3B067FB) != 0) goto L_1F4443C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F4443C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1F44450;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1F44450:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F448F4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x150) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x150);
                goto L_1F448F4;
            }
            Pixelfactor.IP.Engine.Core.RecentWormholeEntries.RegisterWormholeEntry(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x150), x19, wormhole);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(x19 + 0x88);
                goto L_1F44488;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(x19 + 0x88);
            L_1F44488:
            t5 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t5 & 1) == 0) {
                x24 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x25 = 0x3b07000;
                x26 = &slot(typeof(UnityEngine.Vector3));
                x27 = 0x3b06000;
                goto L_1F44788;
            }
            if (MEM64(x19 + 0x88) == 0) {
                x0 = t5;
                goto L_1F448F4;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(MEM64(x19 + 0x88) + 0x160);
                x24 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x25 = 0x3b07000;
                x26 = &slot(typeof(UnityEngine.Vector3));
                x27 = 0x3b06000;
                goto L_1F444D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(MEM64(x19 + 0x88) + 0x160);
            x24 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            x25 = 0x3b07000;
            x26 = &slot(typeof(UnityEngine.Vector3));
            x27 = 0x3b06000;
            L_1F444D0:
            t6 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t6 & 1) == 0) goto L_1F44788;
            if (MEM64(x19 + 0x88) == 0) {
                x0 = t6;
                goto L_1F448F4;
            }
            if (MEM64(MEM64(x19 + 0x88) + 0x160) == 0) {
                x0 = t6;
                goto L_1F448F4;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(MEM64(MEM64(x19 + 0x88) + 0x160) + 0x90);
                goto L_1F44508;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(MEM64(MEM64(x19 + 0x88) + 0x160) + 0x90);
            L_1F44508:
            t7 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t7 & 1) == 0) goto L_1F44788;
            if (MEM64(x19 + 0x88) == 0) {
                x0 = t7;
                goto L_1F448F4;
            }
            if (MEM64(MEM64(x19 + 0x88) + 0x160) == 0) {
                x0 = MEM64(MEM64(x19 + 0x88) + 0x160);
                goto L_1F448F4;
            }
            t8 = Pixelfactor.IP.Engine.UnitComponents.TractorTurretComponent.get_IsPullingUnit(MEM64(MEM64(x19 + 0x88) + 0x160));
            if (MEM64(x19 + 0x88) == 0) {
                x0 = t8;
                goto L_1F448F4;
            }
            if ((t8 & 1) == 0) {
                x0 = MEM64(MEM64(x19 + 0x88) + 0x160);
                goto L_1F446D8;
            }
            if (MEM64(MEM64(x19 + 0x88) + 0x160) == 0) {
                x0 = MEM64(MEM64(x19 + 0x88) + 0x160);
                goto L_1F448F4;
            }
            t9 = Pixelfactor.IP.Engine.UnitComponents.TractorTurretComponent.CanPullUnitThroughWormhole(MEM64(MEM64(x19 + 0x88) + 0x160), MEM64(MEM64(MEM64(x19 + 0x88) + 0x160) + 0x90));
            if (MEM64(x19 + 0x88) == 0) {
                x0 = t9;
                goto L_1F448F4;
            }
            if (MEM64(MEM64(x19 + 0x88) + 0x160) == 0) {
                x0 = MEM64(MEM64(x19 + 0x88) + 0x160);
                goto L_1F448F4;
            }
            if ((t9 & 1) == 0) {
                x0 = MEM64(MEM64(x19 + 0x88) + 0x160);
                goto L_1F446EC;
            }
            if (MEM64(MEM64(MEM64(x19 + 0x88) + 0x160) + 0x90) == 0) {
                x0 = MEM64(MEM64(x19 + 0x88) + 0x160);
                goto L_1F448F4;
            }
            Pixelfactor.IP.Engine.SectorObject.set_Sector(MEM64(MEM64(MEM64(x19 + 0x88) + 0x160) + 0x90), x20);
            if (MEM64(x19 + 0x88) == 0) goto L_1F448F4;
            if (MEM64(MEM64(x19 + 0x88) + 0x160) == 0) {
                x0 = MEM64(MEM64(x19 + 0x88) + 0x160);
                goto L_1F448F4;
            }
            t10 = UnityEngine.Component.get_transform(MEM64(MEM64(x19 + 0x88) + 0x160));
            t11 = UnityEngine.Component.get_transform(MEM64(MEM64(MEM64(x19 + 0x88) + 0x160) + 0x90));
            if (t11 == 0) {
                x0 = t11;
                goto L_1F448F4;
            }
            t12 = UnityEngine.Transform.get_position(t11);
            if (t10 == 0) {
                x0 = t12;
                goto L_1F448F4;
            }
            t13 = UnityEngine.Transform.InverseTransformPoint(t10, 0);
            if (MEM64(x19 + 0x88) == 0) {
                x0 = t13;
                goto L_1F448F4;
            }
            if (MEM64(MEM64(x19 + 0x88) + 0x160) == 0) {
                x0 = t13;
                goto L_1F448F4;
            }
            local_c = f1;
            local_14 = f2;
            local_14 = f0;
            if (MEM64(MEM64(MEM64(x19 + 0x88) + 0x160) + 0x80) == 0) {
                x0 = t13;
                goto L_1F448F4;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                f15 = MEM32(MEM64(MEM64(MEM64(x19 + 0x88) + 0x160) + 0x80) + 0xE0);
                x21 = MEM64(MEM64(MEM64(x19 + 0x88) + 0x160) + 0x90);
                goto L_1F44600;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            f15 = MEM32(MEM64(MEM64(MEM64(x19 + 0x88) + 0x160) + 0x80) + 0xE0);
            x21 = MEM64(MEM64(MEM64(x19 + 0x88) + 0x160) + 0x90);
            L_1F44600:
            if (MEM8(x25 + 0xB16) != 0) goto L_1F4461C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x25 + 0xB16) = 1;
            L_1F4461C:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_1F44630;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_1F44630:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F448F4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F448F4;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x148) == 0) goto L_1F448F4;
            if (*(0x3B0670F) != 0) {
                f15 = (f15 > MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x148) + 0x20) ? f15 : MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x148) + 0x20));
                goto L_1F44678;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0670F) = 1;
            f15 = (f15 > MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x148) + 0x20) ? f15 : MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x148) + 0x20));
            L_1F44678:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f5 = ?;
                goto L_1F44698;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f5 = ?;
            L_1F44698:
            if (sqrt(((local_10 * local_10) + ((f0 * f0) + (f1 * f1)))) <= *(0x2ADDC54)) {
                f15 = (f15 * f5);
                goto L_1F446F8;
            }
            f0 = (f0 / sqrt(((local_10 * local_10) + ((f0 * f0) + (f1 * f1)))));
            f1 = (local_10 / sqrt(((local_10 * local_10) + ((f0 * f0) + (f1 * f1)))));
            f15 = (f15 * f5);
            goto L_1F44724;
            L_1F446D8:
            if (x0 == 0) goto L_1F448F4;
            Pixelfactor.IP.Engine.UnitComponents.TractorTurretComponent.set_TractorTarget(x0, 0);
            goto L_1F44788;
            L_1F446EC:
            Pixelfactor.IP.Engine.UnitComponents.TractorTurretComponent.StopPullingUnit(x0);
            goto L_1F44788;
            L_1F446F8:
            if (MEM8(x27 + 0x66F) != 0) goto L_1F44714;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            MEM8(x27 + 0x66F) = 1;
            L_1F44714:
            f0 = MEM32(MEM64(MEM64(x26) + 0xB8));
            f1 = MEM32(MEM64(MEM64(x26) + 0xB8) + 0x8);
            L_1F44724:
            local_14 = (f15 * f0);
            t14 = UnityEngine.Component.get_transform(x21);
            t15 = UnityEngine.Quaternion.op_Multiply(0, x1);
            if (t14 == 0) {
                x0 = t15;
                goto L_1F448F4;
            }
            UnityEngine.Transform.set_localPosition(t14, 0);
            Pixelfactor.IP.Engine.Unit.RemoveForcesAndControlInputs(x21);
            L_1F44788:
            Pixelfactor.IP.Engine.SectorObject.SetSectorAndLocation(x19, x20, 1, 0, x4);
            Pixelfactor.IP.Engine.Unit.RemoveForcesAndControlInputs(x19);
            t16 = UnityEngine.Time.get_time();
            MEM32(x19 + 0x40) = t16;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(x19 + 0x88);
                goto L_1F447E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(x19 + 0x88);
            L_1F447E0:
            t17 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t17 & 1) == 0) goto L_1F448B8;
            if (MEM8(x27 + 0x66F) != 0) {
                x0 = t17;
                x20 = MEM64(x19 + 0x88);
                goto L_1F44814;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            MEM8(x27 + 0x66F) = 1;
            x20 = MEM64(x19 + 0x88);
            L_1F44814:
            if (x20 == 0) goto L_1F448F4;
            MEM64(x20 + 0x2C) = MEM64(MEM64(MEM64(x26) + 0xB8));
            MEM32(x20 + 0x34) = MEM32(MEM64(MEM64(x26) + 0xB8) + 0x8);
            if (MEM64(x19 + 0x88) == 0) goto L_1F448F4;
            t18 = UnityEngine.Time.get_time();
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                f8 = t18;
                f9 = MEM32(MEM64(x19 + 0x88) + 0x68);
                x20 = MEM64(x19 + 0x88);
                goto L_1F44858;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            f8 = t18;
            f9 = MEM32(MEM64(x19 + 0x88) + 0x68);
            x20 = MEM64(x19 + 0x88);
            L_1F44858:
            if (MEM8(x25 + 0xB16) != 0) goto L_1F44874;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x25 + 0xB16) = 1;
            L_1F44874:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_1F44888;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_1F44888:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F448F4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F448F4;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) == 0) goto L_1F448F4;
            MEM32(x20 + 0x68) = (f9 > (f8 + MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) + 0x84)) ? f9 : (f8 + MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) + 0x84)));
            L_1F448B8:
            Pixelfactor.IP.Engine.Unit.PlayerWormholeExitAudio(x19);
            Pixelfactor.IP.Engine.Unit.OnMoved(x19);
            return;
            L_1F448F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F448F8 Offset: 0x1F448F8
        private void PlayerWormholeEntryAudio()
        {
            if ((*(0x3B0AD14) & 1) != 0) {
                x19 = this;
                goto L_1F44924;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD14) = 1;
            L_1F44924:
            t1 = Pixelfactor.IP.Engine.Unit.get_IsPlayerCurrentUnit(this);
            if ((t1 & 1) != 0) goto L_1F449C0;
            if (this.isActiveInEngine == 0) goto L_1F449C0;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.activeUnit;
                goto L_1F44954;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.activeUnit;
            L_1F44954:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F449C0;
            if (this.activeUnit == 0) {
                x0 = t2;
                goto L_1F449CC;
            }
            if (MEM32(this.activeUnit + 0x64) >= 0) goto L_1F449C0;
            if (this.engine == 0) {
                x0 = t2;
                goto L_1F449CC;
            }
            t3 = UnityEngine.Component.get_transform(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F449CC;
            }
            UnityEngine.Transform.get_position(t3);
            return Pixelfactor.IP.Engine.EngineASX.PlayPooledAudioSource(this.engine, MEM64(this.engine + 0x250), 0); // tail call
            L_1F449C0:
            return;
            L_1F449CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F44B74 Offset: 0x1F44B74
        private void PlayerWormholeExitAudio()
        {
            if ((*(0x3B0AD15) & 1) != 0) {
                x19 = this;
                goto L_1F44BA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD15) = 1;
            L_1F44BA0:
            t1 = Pixelfactor.IP.Engine.Unit.get_IsPlayerCurrentUnit(this);
            if ((t1 & 1) != 0) goto L_1F44C3C;
            if (this.isActiveInEngine == 0) goto L_1F44C3C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.activeUnit;
                goto L_1F44BD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.activeUnit;
            L_1F44BD0:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F44C3C;
            if (this.activeUnit == 0) {
                x0 = t2;
                goto L_1F44C48;
            }
            if (MEM32(this.activeUnit + 0x64) >= 0) goto L_1F44C3C;
            if (this.engine == 0) {
                x0 = t2;
                goto L_1F44C48;
            }
            t3 = UnityEngine.Component.get_transform(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F44C48;
            }
            UnityEngine.Transform.get_position(t3);
            return Pixelfactor.IP.Engine.EngineASX.PlayPooledAudioSource(this.engine, MEM64(this.engine + 0x248), 0); // tail call
            L_1F44C3C:
            return;
            L_1F44C48:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F449D0 Offset: 0x1F449D0
        public void RemoveForcesAndControlInputs()
        {
            if ((*(0x3B0AD16) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F44A0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD16) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F44A0C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.components;
                goto L_1F44A20;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.components;
            L_1F44A20:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F44A48;
            if (this.components == 0) {
                x0 = this.components;
                goto L_1F44B70;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.set_EngineThrottle(this.components, 0);
            L_1F44A48:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.activeUnit;
                goto L_1F44A5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.activeUnit;
            L_1F44A5C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F44AB4;
            if (this.activeUnit == 0) {
                x0 = t2;
                goto L_1F44B70;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this.activeUnit + 0xC8);
                goto L_1F44A8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this.activeUnit + 0xC8);
            L_1F44A8C:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1F44AB4;
            if (this.activeUnit == 0) {
                x0 = t3;
                goto L_1F44B70;
            }
            if (MEM64(this.activeUnit + 0xC8) == 0) {
                x0 = MEM64(this.activeUnit + 0xC8);
                goto L_1F44B70;
            }
            Pixelfactor.IP.Engine.ActiveUnitShip.RemoveForces(MEM64(this.activeUnit + 0xC8));
            L_1F44AB4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.rBody;
                goto L_1F44AC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.rBody;
            L_1F44AC8:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_1F44B5C;
            if (*(0x3B0666F) != 0) {
                x0 = t4;
                x19 = this.rBody;
                goto L_1F44B00;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            x19 = this.rBody;
            L_1F44B00:
            if (x19 == 0) goto L_1F44B70;
            UnityEngine.Rigidbody.set_angularVelocity(x19, 0);
            UnityEngine.Rigidbody.set_velocity(x19, 0); // tail call
            return;
            L_1F44B5C:
            return;
            L_1F44B70:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F3B3BC Offset: 0x1F3B3BC
        public void FindParents()
        {
            if ((*(0x3B0AD17) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F3B3F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD17) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F3B3F0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.components;
                goto L_1F3B404;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.components;
            L_1F3B404:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F3B430;
            if (this.components == 0) {
                x0 = this.components;
                goto L_1F3B440;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.FindParents(this.components); // tail call
            return;
            L_1F3B430:
            Pixelfactor.IP.Engine.Unit.FindSectorFromParents(this); // tail call
            return;
            L_1F3B440:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F44D08 Offset: 0x1F44D08
        public void FindSectorFromParents()
        {
            if ((*(0x3B0AD18) & 1) != 0) {
                x19 = this;
                x20 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<Sector>()));
                goto L_1F44D3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<Sector>()));
            *(0x3B0AD18) = 1;
            x20 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<Sector>()));
            L_1F44D3C:
            t1 = UnityEngine.Component.get_gameObject(this);
            t2 = Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<object>(t1);
            Pixelfactor.IP.Engine.SectorObject.set_Sector(this, t2); // tail call
            return;
        }

        // RVA: 0x1F3D9A8 Offset: 0x1F3D9A8
        public void SetRBody()
        {
            if ((*(0x3B0AD19) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(UnityEngine.Component.GetComponent<Rigidbody>()));
                goto L_1F3D9DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Rigidbody>()));
            *(0x3B0AD19) = 1;
            x21 = &slot(methodof(UnityEngine.Component.GetComponent<Rigidbody>()));
            L_1F3D9DC:
            t1 = UnityEngine.Component.GetComponent<object>(this);
            this.rBody = t1;
            IL2CPP_WRITE_BARRIER((this + 0xC0), t1); // tail call
            return;
        }

        // RVA: 0x1F44D68 Offset: 0x1F44D68
        public int CalculateCurrentMoneyValue(bool includeCargo = True, bool includeComponents = True)
        {
            if ((*(0x3B0AD1A) & 1) != 0) {
                x0 = this;
                x1 = includeCargo;
                x19 = this;
                x2 = includeComponents;
                x20 = includeCargo;
                x21 = includeComponents;
                goto L_1F44DB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD1A) = 1;
            L_1F44DB8:
            if (this.unitClass == 0) goto L_1F44F38;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = this.destructable;
                x23 = MEM32(this.unitClass + 0x64);
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_1F44DE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = this.destructable;
            x23 = MEM32(this.unitClass + 0x64);
            x24 = &slot(typeof(UnityEngine.Object));
            L_1F44DE0:
            t1 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t1 & 1) == 0) goto L_1F44E84;
            if (this.destructable == 0) {
                x0 = t1;
                goto L_1F44F38;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                f8 = MEM32(this.destructable + 0x3C);
                x22 = this.unitClass;
                x25 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F44E1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            f8 = MEM32(this.destructable + 0x3C);
            x22 = this.unitClass;
            x25 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F44E1C:
            if (*(0x3B067FB) != 0) goto L_1F44E3C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F44E3C:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_1F44E50;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_1F44E50:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F44F38;
            if (x22 == 0) goto L_1F44F38;
            t2 = Pixelfactor.IP.Engine.UnitClass.CalculateHullValue(x0, MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x440), x2);
            if (this.destructable == 0) {
                x0 = t2;
                goto L_1F44F38;
            }
            t3 = Pixelfactor.IP.Engine.DestructableUnit.get_HullRepairCost(this.destructable);
            x23 = ((t2 + x23) - t3);
            L_1F44E84:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = this.components;
                goto L_1F44E98;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = this.components;
            L_1F44E98:
            t4 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1F44F18;
            }
            if ((includeComponents & 1) == 0) {
                x0 = t4;
                goto L_1F44EC8;
            }
            if (this.components == 0) {
                x0 = this.components;
                goto L_1F44F38;
            }
            t5 = Pixelfactor.IP.Engine.UnitComponentHolder.GetCurrentComponentsMoneyValue(this.components, 0);
            x0 = t5;
            x23 = (t5 + x23);
            L_1F44EC8:
            if ((includeCargo & 1) == 0) goto L_1F44F18;
            if (this.components == 0) goto L_1F44F38;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = MEM64(this.components + 0xC8);
                goto L_1F44EE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = MEM64(this.components + 0xC8);
            L_1F44EE8:
            t6 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_1F44F18;
            }
            if (this.components == 0) {
                x0 = t6;
                goto L_1F44F38;
            }
            if (MEM64(this.components + 0xC8) == 0) {
                x0 = MEM64(this.components + 0xC8);
                goto L_1F44F38;
            }
            t7 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.CalculateCargoValue(MEM64(this.components + 0xC8));
            x0 = t7;
            x23 = (t7 + x23);
            L_1F44F18:
            return (x23 & ~ x23);
            L_1F44F38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F44F3C Offset: 0x1F44F3C
        public int CalculateCurrentHullValue(EngineEconomySettings economySettings)
        {
            if (this.destructable == 0) {
                x0 = this;
                x1 = economySettings;
                goto L_1F44F5C;
            }
            if (this.unitClass == 0) goto L_1F44F5C;
            return Pixelfactor.IP.Engine.UnitClass.CalculateHullValue(this, economySettings, x2); // tail call
            L_1F44F5C:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x1F42938 Offset: 0x1F42938
        public void UpdateIsActive()
        {
            t1 = Pixelfactor.IP.Engine.Unit.CalculateShouldBeActive(this);
            Pixelfactor.IP.Engine.Unit.set_IsActiveInEngine(this, (t1 & 1)); // tail call
            return;
        }

        // RVA: 0x1F44F60 Offset: 0x1F44F60
        public bool CalculateShouldBeActive()
        {
            if ((*(0x3B0AD1B) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F44F94;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD1B) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F44F94:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.engine;
                goto L_1F44FA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.engine;
            L_1F44FA8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F44FF0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this + 0x20);
                goto L_1F44FD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this + 0x20);
            L_1F44FD0:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F44FF0;
            t3 = Pixelfactor.IP.Engine.Unit.get_IsDocked(this);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F45000;
            }
            L_1F44FF0:
            return 0;
            L_1F45000:
            if (this.engine == 0) goto L_1F45038;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = MEM64(this + 0x20);
                x20 = MEM64(this.engine + 0x2C8);
                goto L_1F45020;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = MEM64(this + 0x20);
            x20 = MEM64(this.engine + 0x2C8);
            L_1F45020:
            return UnityEngine.Object.op_Equality(x19, x20); // tail call
            L_1F45038:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F4503C Offset: 0x1F4503C
        public void AutoNameGameObject()
        {
            t1 = UnityEngine.Component.get_gameObject(this);
            t2 = Pixelfactor.IP.Engine.Unit.GetEditorName(this);
            if (t1 == 0) {
                x0 = t2;
                goto L_1F45078;
            }
            UnityEngine.Object.set_name(t1, t2); // tail call
            return;
            L_1F45078:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F3A784 Offset: 0x1F3A784
        public string GetEditorName()
        {
            if ((*(0x3B0AD1C) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F3A824;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Cargo>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<UnitComponentHolder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Wormhole>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitType));
            IL2CPP_RUNTIME_CLASS_INIT("{0}_{1}" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("{0}_{1}_{2}" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("No-faction" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("{0}_No_class" /* string literal */);
            *(0x3B0AD1C) = 1;
            L_1F3A824:
            if (this.unitClass == 0) goto L_1F3AA5C;
            if (MEM32(this.unitClass + 0xE0) <= 4) {
                x8 = MEM32(this.unitClass + 0xE0);
                goto L_1F3A870;
            }
            if (MEM32(this.unitClass + 0xE0) == 8) goto L_1F3A92C;
            if (MEM32(this.unitClass + 0xE0) != 0x80) goto L_1F3A8B0;
            t1 = UnityEngine.Component.get_gameObject(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F3AA5C;
            }
            return UnityEngine.Object.get_name(t1); // tail call
            L_1F3A870:
            if ((x8 - 1) < 2) goto L_1F3A8F8;
            if (x8 != 4) goto L_1F3A8B0;
            t2 = UnityEngine.Component.GetComponent<object>(this);
            if (t2 == 0) {
                x0 = t2;
                goto L_1F3AA5C;
            }
            return Pixelfactor.IP.Engine.Cargo.GetEditorName(t2); // tail call
            L_1F3A8B0:
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.faction;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F3A8CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.faction;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F3A8CC:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1F3A95C;
            if (this.faction == 0) {
                x0 = this.faction;
                goto L_1F3AA5C;
            }
            t4 = Pixelfactor.IP.Engine.Factions.Faction.GetShortNameElseLong(this.faction);
            x20 = t4;
            goto L_1F3A968;
            L_1F3A8F8:
            t5 = UnityEngine.Component.GetComponent<object>(this);
            if (t5 == 0) {
                x0 = t5;
                goto L_1F3AA5C;
            }
            return Pixelfactor.IP.Engine.UnitComponentHolder.GetEditorName(t5, this); // tail call
            L_1F3A92C:
            t6 = UnityEngine.Component.GetComponent<object>(this);
            if (t6 == 0) {
                x0 = t6;
                goto L_1F3AA5C;
            }
            return Pixelfactor.IP.Engine.Wormhole.GetEditorName(t6); // tail call
            L_1F3A95C:
            x20 = "No-faction" /* string literal */;
            L_1F3A968:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = this.unitClass;
                goto L_1F3A97C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = this.unitClass;
            L_1F3A97C:
            t7 = UnityEngine.Object.op_Inequality(x21, 0);
            if (this.unitClass == 0) {
                x0 = t7;
                goto L_1F3AA5C;
            }
            if ((t7 & 1) == 0) {
                x22 = &slot("{0}_{1}_{2}" /* string literal */);
                x23 = &slot(typeof(int));
                x8 = MEM32(this.unitClass + 0xE0);
                x9 = &slot(typeof(Pixelfactor.IP.Engine.UnitType));
                goto L_1F3A9E8;
            }
            local_8 = MEM32(this.unitClass + 0xE0);
            il2cpp_helper_0xB0EA88(typeof(Pixelfactor.IP.Engine.UnitType));
            t8 = System.String.Format("{0}_{1}" /* string literal */, x0, this.ClassName);
            x0 = t8;
            x22 = &slot("{0}_{1}_{2}" /* string literal */);
            x23 = &slot(typeof(int));
            goto L_1F3AA14;
            L_1F3A9E8:
            local_c = x8;
            il2cpp_helper_0xB0EA88(MEM64(x9));
            t9 = System.String.Format("{0}_No_class" /* string literal */, x0);
            x0 = t9;
            L_1F3AA14:
            local_4 = this.uniqueId;
            il2cpp_helper_0xB0EA88(MEM64(x23));
            t10 = System.String.Format(MEM64(x22), x0, x0, x20);
            return t10;
            L_1F3AA5C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F4507C Offset: 0x1F4507C
        public void ResetMass()
        {
            if ((*(0x3B0AD1D) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F450A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD1D) = 1;
            L_1F450A8:
            if (this.unitClass == 0) goto L_1F45114;
            if (MEM32(this.unitClass + 0xE0) == 0x80) goto L_1F45108;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.rBody;
                goto L_1F450D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.rBody;
            L_1F450D8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F45108;
            if (this.rBody == 0) {
                x0 = this.rBody;
                goto L_1F45114;
            }
            UnityEngine.Rigidbody.set_mass(this.rBody, 0); // tail call
            return;
            L_1F45108:
            return;
            L_1F45114:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F45118 Offset: 0x1F45118
        public float GetMass()
        {
            if ((*(0x3B0AD1E) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F4514C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD1E) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F4514C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.rBody;
                goto L_1F45160;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.rBody;
            L_1F45160:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1F4518C;
            }
            if (this.rBody == 0) {
                x0 = this.rBody;
                goto L_1F4519C;
            }
            return UnityEngine.Rigidbody.get_mass(this.rBody); // tail call
            L_1F4518C:
            return x0;
            L_1F4519C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F451A0 Offset: 0x1F451A0
        public bool IsPlayerOrAllied()
        {
            if ((*(0x3B0AD1F) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F451E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD1F) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F451E4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F451F4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F451F4:
            if (*(0x3B067FB) != 0) goto L_1F45214;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F45214:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F45228;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F45228:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F45384;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0);
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1F45250;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0);
            x23 = &slot(typeof(UnityEngine.Object));
            L_1F45250:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F45334;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = this.faction;
                goto L_1F45278;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = this.faction;
            L_1F45278:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F45348;
            }
            if (x20 == 0) {
                x0 = t2;
                goto L_1F45384;
            }
            t3 = Pixelfactor.IP.Engine.GamePlayer.get_Faction(x20);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = t3;
                goto L_1F452B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = t3;
            L_1F452B4:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1F4534C;
            }
            t5 = Pixelfactor.IP.Engine.GamePlayer.get_Faction(x20);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = this.faction;
                x22 = t5;
                goto L_1F452F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = this.faction;
            x22 = t5;
            L_1F452F0:
            t6 = UnityEngine.Object.op_Equality(x21, x22);
            if ((t6 & 1) != 0) goto L_1F4532C;
            t7 = Pixelfactor.IP.Engine.GamePlayer.get_Faction(x20);
            if (this.faction == 0) {
                x0 = t7;
                goto L_1F45384;
            }
            t8 = Pixelfactor.IP.Engine.Factions.Faction.IsAlliedTo(this.faction, t7);
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_1F4534C;
            }
            L_1F4532C:
            x0 = 1;
            goto L_1F45338;
            L_1F45334:
            x0 = 0;
            L_1F45338:
            return x0;
            L_1F45348:
            if (x20 == 0) goto L_1F45384;
            L_1F4534C:
            if (MEM64(x20 + 0x48) == 0) goto L_1F45384;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x20 + 0x48) + 0x68);
                goto L_1F45368;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(MEM64(x20 + 0x48) + 0x68);
            L_1F45368:
            return UnityEngine.Object.op_Equality(this, x20); // tail call
            L_1F45384:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F45388 Offset: 0x1F45388
        public bool HasMissileLock()
        {
            if (this.engine == 0) {
                x0 = this;
                goto L_1F453AC;
            }
            if (MEM64(this.engine + 0x6F8) == 0) {
                x0 = MEM64(this.engine + 0x6F8);
                x1 = this;
                goto L_1F453AC;
            }
            return Pixelfactor.IP.Engine.MissileLockController.HasMissileLock(MEM64(this.engine + 0x6F8), this); // tail call
            L_1F453AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F453B0 Offset: 0x1F453B0
        public Missile GetNearestMissileLock(out float nearestDist)
        {
            if (this.engine == 0) {
                x0 = this;
                x1 = nearestDist;
                goto L_1F453DC;
            }
            if (MEM64(this.engine + 0x6F8) == 0) {
                x0 = MEM64(this.engine + 0x6F8);
                goto L_1F453DC;
            }
            return Pixelfactor.IP.Engine.MissileLockController.GetNearestMissileLock(MEM64(this.engine + 0x6F8), this, nearestDist); // tail call
            L_1F453DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F453E0 Offset: 0x1F453E0
        public Missile GetNearestNonDisruptedMissileLock(out float nearestDist)
        {
            if (this.engine == 0) {
                x0 = this;
                x1 = nearestDist;
                goto L_1F4540C;
            }
            if (MEM64(this.engine + 0x6F8) == 0) {
                x0 = MEM64(this.engine + 0x6F8);
                goto L_1F4540C;
            }
            return Pixelfactor.IP.Engine.MissileLockController.GetNearestNonDisruptedMissileLock(MEM64(this.engine + 0x6F8), this, nearestDist); // tail call
            L_1F4540C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F45410 Offset: 0x1F45410
        public UnitShipTrader get_ShipTrader()
        {
            if ((*(0x3B0AD20) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F45444;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD20) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F45444:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.components;
                goto L_1F45458;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.components;
            L_1F45458:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = 0;
                goto L_1F45480;
            }
            if (this.components == 0) {
                x0 = 0;
                goto L_1F4548C;
            }
            x0 = MEM64(this.components + 0x98);
            L_1F45480:
            return x0;
            L_1F4548C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F45490 Offset: 0x1F45490
        public bool get_HasComponentTrader()
        {
            if ((*(0x3B0AD21) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F454C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD21) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F454C4:
            t1 = Pixelfactor.IP.Engine.Unit.GetComponentTrader(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = t1;
                goto L_1F454E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = t1;
            L_1F454E4:
            return UnityEngine.Object.op_Inequality(x19, 0); // tail call
        }

        // RVA: 0x1F454FC Offset: 0x1F454FC
        public UnitComponentTrader GetComponentTrader()
        {
            if ((*(0x3B0AD22) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(UnityEngine.Component.GetComponent<UnitComponentTrader>()));
                goto L_1F45530;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<UnitComponentTrader>()));
            *(0x3B0AD22) = 1;
            x21 = &slot(methodof(UnityEngine.Component.GetComponent<UnitComponentTrader>()));
            L_1F45530:
            return UnityEngine.Component.GetComponent<object>(this); // tail call
        }

        // RVA: 0x1F45544 Offset: 0x1F45544
        public bool IsRootUnit()
        {
            if ((*(0x3B0AD23) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F45578;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD23) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F45578:
            t1 = Pixelfactor.IP.Engine.Unit.GetRootUnit(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = t1;
                goto L_1F45598;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = t1;
            L_1F45598:
            return UnityEngine.Object.op_Equality(x20, this); // tail call
        }

        // RVA: 0x1F414F0 Offset: 0x1F414F0
        public Unit GetRootUnit()
        {
            x19 = &slot(typeof(UnityEngine.Object));
            x20 = this;
            x22 = 0x3b0a000;
            x23 = 1;
            L_1F41510:
            if ((MEM8(x22 + 0xD24) & 1) != 0) goto L_1F41524;
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x22 + 0xD24) = x23;
            L_1F41524:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x21 = this.components;
                goto L_1F41538;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x21 = this.components;
            L_1F41538:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_1F415A4;
            if (this.components == 0) {
                x0 = this.components;
                goto L_1F415A0;
            }
            t2 = Pixelfactor.IP.Engine.UnitComponentHolder.get_DockUnit(this.components);
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x21 = t2;
                goto L_1F41574;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x21 = t2;
            L_1F41574:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_1F415A4;
            if (this.components == 0) {
                x0 = this.components;
                goto L_1F415A0;
            }
            t4 = Pixelfactor.IP.Engine.UnitComponentHolder.get_DockUnit(this.components);
            if (t4 != 0) {
                x20 = t4;
                goto L_1F41510;
            }
            x0 = t4;
            x20 = t4;
            L_1F415A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F415A4:
            return x20;
        }

        // RVA: 0x1F455B0 Offset: 0x1F455B0
        public bool IsScannedByPlayer()
        {
            if ((*(0x3B0AD25) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F455DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD25) = 1;
            L_1F455DC:
            if (this.engine == 0) goto L_1F45650;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.engine + 0x480);
                goto L_1F45600;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.engine + 0x480);
            L_1F45600:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F45640;
            if (this.engine == 0) {
                x0 = t1;
                goto L_1F45650;
            }
            if (MEM64(this.engine + 0x480) == 0) {
                x0 = t1;
                goto L_1F45650;
            }
            if (MEM64(MEM64(this.engine + 0x480) + 0x128) == 0) {
                x0 = MEM64(MEM64(this.engine + 0x480) + 0x128);
                goto L_1F45650;
            }
            return Pixelfactor.IP.UI.Screens.Hud.HudAutoScanner.IsUnitInScanCache(MEM64(MEM64(this.engine + 0x480) + 0x128), this); // tail call
            L_1F45640:
            return 0;
            L_1F45650:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F45654 Offset: 0x1F45654
        public int GetJumpDistTo(Unit unit)
        {
            if (unit == 0) {
                x0 = this;
                x1 = unit;
                goto L_1F45674;
            }
            if (MEM64(this + 0x20) == 0) {
                x0 = MEM64(this + 0x20);
                goto L_1F45674;
            }
            return Pixelfactor.IP.Engine.Sector.CalculateSectorJumpDistance(MEM64(this + 0x20), MEM64(unit + 0x20)); // tail call
            L_1F45674:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F45678 Offset: 0x1F45678
        public int GetJumpDistTo(Sector scene)
        {
            if (MEM64(this + 0x20) == 0) {
                x0 = MEM64(this + 0x20);
                x1 = scene;
                goto L_1F45690;
            }
            return Pixelfactor.IP.Engine.Sector.CalculateSectorJumpDistance(MEM64(this + 0x20), scene); // tail call
            L_1F45690:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F45694 Offset: 0x1F45694
        protected override void OnUpdateParent()
        {
            if ((*(0x3B0AD26) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F456C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD26) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F456C8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.components;
                goto L_1F456DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.components;
            L_1F456DC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F45708;
            if (this.components == 0) {
                x0 = this.components;
                goto L_1F4571C;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.UpdateParent(this.components); // tail call
            return;
            L_1F45708:
            Pixelfactor.IP.Engine.SectorObject.OnUpdateParent(this); // tail call
            return;
            L_1F4571C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F45720 Offset: 0x1F45720
        protected override void OnSectorChanged(Sector oldSector)
        {
            if ((*(0x3B0AD27) & 1) != 0) {
                x19 = oldSector;
                x20 = this;
                goto L_1F45778;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("{0}: Changed scene from \"{1}\" to \"{2}\"" /* string literal */);
            *(0x3B0AD27) = 1;
            L_1F45778:
            Pixelfactor.IP.Engine.SectorObject.OnSectorChanged(this, oldSector);
            Pixelfactor.IP.Engine.Unit.RefreshIsValidAndNotDestroyed(this);
            if (this.isActiveInEngine == 0) {
                x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_1F457AC;
            }
            this.isActiveInEngine = 0;
            Pixelfactor.IP.Engine.Unit.OnUnitInactive(this);
            x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_1F457AC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F457BC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F457BC:
            t1 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t1 & 1) == 0) {
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F4581C;
            }
            t2 = System.String.Format("{0}: Changed scene from \"{1}\" to \"{2}\"" /* string literal */, this, oldSector, MEM64(this + 0x20));
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = t2;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F45808;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = t2;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F45808:
            Pixelfactor.IP.LogWrapper.Log(x21, this, 3);
            L_1F4581C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.components;
                goto L_1F45830;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.components;
            L_1F45830:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_1F45858;
            if (this.components == 0) {
                x0 = this.components;
                goto L_1F45A1C;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.OnUnitChangedScene(this.components, oldSector);
            L_1F45858:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1F45868;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1F45868:
            t4 = UnityEngine.Object.op_Inequality(oldSector, 0);
            if ((t4 & 1) == 0) goto L_1F45890;
            if (oldSector == 0) {
                x0 = t4;
                goto L_1F45A1C;
            }
            Pixelfactor.IP.Engine.Sector.RemoveUnit(oldSector, this);
            L_1F45890:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(this + 0x20);
                goto L_1F458A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(this + 0x20);
            L_1F458A4:
            t5 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t5 & 1) == 0) goto L_1F458CC;
            if (MEM64(this + 0x20) == 0) {
                x0 = MEM64(this + 0x20);
                goto L_1F45A1C;
            }
            Pixelfactor.IP.Engine.Sector.AddUnit(MEM64(this + 0x20), this);
            L_1F458CC:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.faction;
                goto L_1F458E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.faction;
            L_1F458E0:
            t6 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t6 & 1) == 0) goto L_1F45920;
            t7 = Pixelfactor.IP.Engine.Unit.get_IsDiscoverableType(this);
            if ((t7 & 1) == 0) goto L_1F45920;
            if (this.faction == 0) {
                x0 = t7;
                goto L_1F45A1C;
            }
            if (MEM64(this.faction + 0xA0) == 0) {
                x0 = MEM64(this.faction + 0xA0);
                goto L_1F45A1C;
            }
            Pixelfactor.IP.Engine.Factions.FactionIntel.DiscoverUnit(MEM64(this.faction + 0xA0), this, 1);
            L_1F45920:
            Pixelfactor.IP.Engine.Unit.ChangeGasCloud(this, 0);
            t8 = Pixelfactor.IP.Engine.Unit.CalculateShouldBeActive(this);
            Pixelfactor.IP.Engine.Unit.set_IsActiveInEngine(this, (t8 & 1));
            if (this.unitClass == 0) goto L_1F45A1C;
            if (MEM32(this.unitClass + 0xE0) > 4) goto L_1F459E0;
            if (((1 << MEM32(this.unitClass + 0xE0)) & 0x16) == 0) goto L_1F459E0;
            t9 = Pixelfactor.IP.Engine.Unit.get_IsOwnedByPlayer(this);
            if ((t9 & 1) == 0) goto L_1F459E0;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F4598C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F4598C:
            if (*(0x3B067FB) != 0) goto L_1F459AC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F459AC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F459C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F459C0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F45A1C;
            }
            Pixelfactor.IP.Engine.EngineASX.RaisePlayerPropertyChangedSector(MEM64(MEM64(x0 + 0xB8) + 0x10), this, oldSector, MEM64(this + 0x20));
            L_1F459E0:
            if (this.SectorChanged == 0) goto L_1F45A0C;
            goto MEM64(this.SectorChanged + 0x18); // indirect jump / switch
            L_1F45A0C:
            return;
            L_1F45A1C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F45AB4 Offset: 0x1F45AB4
        private void Start()
        {
            if ((*(0x3B0AD28) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_1F45AF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT("{0}: Hello, I'm now active" /* string literal */);
            *(0x3B0AD28) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_1F45AF4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F45B04;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F45B04:
            t1 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t1 & 1) == 0) goto L_1F45B5C;
            t2 = System.String.Format("{0}: Hello, I'm now active" /* string literal */, this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = t2;
                goto L_1F45B40;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = t2;
            L_1F45B40:
            Pixelfactor.IP.LogWrapper.Log(x20, this, 2); // tail call
            return;
            L_1F45B5C:
            return;
        }

        // RVA: 0x1F45B68 Offset: 0x1F45B68
        public bool IsDestroyedUnitReadyToCleanup()
        {
            if ((*(0x3B0AD29) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F45B9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD29) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F45B9C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.activeUnit;
                goto L_1F45BB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.activeUnit;
            L_1F45BB0:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) != 0) {
                x0 = t1;
                goto L_1F45C10;
            }
            if (this.activeUnit == 0) {
                x0 = t1;
                goto L_1F45C24;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this.activeUnit + 0x50);
                goto L_1F45BE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this.activeUnit + 0x50);
            L_1F45BE0:
            t2 = UnityEngine.Object.op_Implicit(x20);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F45C10;
            }
            if (this.activeUnit == 0) {
                x0 = t2;
                goto L_1F45C24;
            }
            if (MEM64(this.activeUnit + 0x50) == 0) {
                x0 = MEM64(this.activeUnit + 0x50);
                goto L_1F45C24;
            }
            t3 = Pixelfactor.IP.Engine.AnimatedUnitExplosion.get_IsPlaying(MEM64(this.activeUnit + 0x50));
            x0 = t3;
            x8 = (t3 ^ 1);
            goto L_1F45C14;
            L_1F45C10:
            x8 = 1;
            L_1F45C14:
            return (x8 & 1);
            L_1F45C24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F427F4 Offset: 0x1F427F4
        public void ApplyUnitClass()
        {
            if ((*(0x3B0AD2A) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F42828;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD2A) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F42828:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.destructable;
                goto L_1F4283C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.destructable;
            L_1F4283C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F42868;
            if (this.destructable == 0) {
                x0 = this.destructable;
                goto L_1F42878;
            }
            if (MEM32(this.destructable + 0x38) >= 0) goto L_1F42868;
            Pixelfactor.IP.Engine.DestructableUnit.RestoreHealth(this.destructable);
            L_1F42868:
            Pixelfactor.IP.Engine.Unit.ResetMass(this); // tail call
            return;
            L_1F42878:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F41130 Offset: 0x1F41130
        private void OnFactionChanged(Faction oldFaction)
        {
            if ((*(0x3B0AD2B) & 1) != 0) {
                x1 = oldFaction;
                x19 = this;
                x20 = oldFaction;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1F4117C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD2B) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1F4117C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = this.components;
                goto L_1F41190;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = this.components;
            L_1F41190:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1F411B8;
            }
            if (this.components == 0) {
                x0 = this.components;
                goto L_1F413F8;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.OnFactionChanged(this.components, oldFaction);
            L_1F411B8:
            if (this.unitClass == 0) goto L_1F413F8;
            if ((MEM32(this.unitClass + 0xE0) - 1) > 0x3f) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x24 = 0x3b06000;
                x8 = this.unitClass;
                goto L_1F412C8;
            }
            if (((1 << (MEM32(this.unitClass + 0xE0) - 1)) & 0x8000) == 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x24 = 0x3b06000;
                x8 = this.unitClass;
                goto L_1F412C8;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x24 = 0x3b06000;
                goto L_1F41204;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x24 = 0x3b06000;
            L_1F41204:
            t2 = UnityEngine.Object.op_Inequality(oldFaction, 0);
            if ((t2 & 1) == 0) goto L_1F4122C;
            if (oldFaction == 0) {
                x0 = t2;
                goto L_1F413F8;
            }
            Pixelfactor.IP.Engine.Factions.Faction.RemoveUnit(oldFaction, this);
            L_1F4122C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = this.faction;
                goto L_1F41240;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = this.faction;
            L_1F41240:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F412C0;
            }
            if (this.faction == 0) {
                x0 = this.faction;
                goto L_1F413F8;
            }
            Pixelfactor.IP.Engine.Factions.Faction.AddUnit(this.faction, this);
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1F41278;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1F41278:
            if (MEM8(x24 + 0x7FB) != 0) goto L_1F41294;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x24 + 0x7FB) = 1;
            L_1F41294:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1F412A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1F412A8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F413F8;
            }
            Pixelfactor.IP.Engine.EngineASX.AddUnitToShipsByFactionType(MEM64(MEM64(x0 + 0xB8) + 0x10), this);
            L_1F412C0:
            if (this.unitClass == 0) goto L_1F413F8;
            x8 = this.unitClass;
            L_1F412C8:
            if (MEM32(x8 + 0xE0) > 4) goto L_1F413C4;
            if (((1 << MEM32(x8 + 0xE0)) & 0x16) == 0) goto L_1F413C4;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(this + 0x20);
                goto L_1F412FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(this + 0x20);
            L_1F412FC:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) goto L_1F413C4;
            t5 = Pixelfactor.IP.Engine.Unit.get_IsOwnedByPlayer(this);
            if ((t5 & 1) != 0) goto L_1F41354;
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1F4132C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1F4132C:
            t6 = UnityEngine.Object.op_Inequality(oldFaction, 0);
            if ((t6 & 1) == 0) goto L_1F413C4;
            if (oldFaction == 0) {
                x0 = t6;
                goto L_1F413F8;
            }
            t7 = Pixelfactor.IP.Engine.Factions.Faction.get_IsPlayerFaction(oldFaction);
            if ((t7 & 1) == 0) goto L_1F413C4;
            L_1F41354:
            t8 = Pixelfactor.IP.Engine.Unit.get_IsOwnedByPlayer(this);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t8;
                goto L_1F41374;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t8;
            L_1F41374:
            if (MEM8(x24 + 0x7FB) != 0) goto L_1F41390;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x24 + 0x7FB) = 1;
            L_1F41390:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1F413A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1F413A4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F413F8;
            }
            if ((x20 & 1) == 0) {
                x3 = MEM64(this + 0x20);
                goto L_1F413D8;
            }
            goto L_1F413E0;
            L_1F413C4:
            return;
            L_1F413D8:
            L_1F413E0:
            Pixelfactor.IP.Engine.EngineASX.RaisePlayerPropertyChangedSector(MEM64(MEM64(x0 + 0xB8) + 0x10), this, x3, 0); // tail call
            return;
            L_1F413F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F39FF8 Offset: 0x1F39FF8
        public AudioSource GetHullHitAudio()
        {
            if ((*(0x3B0AD2C) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F3A024;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD2C) = 1;
            L_1F3A024:
            if (this.activeUnit == 0) goto L_1F3A080;
            if (MEM64(this.activeUnit + 0x30) == 0) goto L_1F3A080;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this.activeUnit + 0x30) + 0x68);
                goto L_1F3A050;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(this.activeUnit + 0x30) + 0x68);
            L_1F3A050:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) != 0) goto L_1F3A070;
            if (this.engine == 0) {
                x0 = t1;
                goto L_1F3A080;
            }
            x20 = MEM64(this.engine + 0x408);
            L_1F3A070:
            return x20;
            L_1F3A080:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F43344 Offset: 0x1F43344
        private void ApplyCargoForces(Vector3 spawnDirection, Rigidbody rb)
        {
            local_0 = f0;
            local_8 = f1;
            local_8 = f2;
            if ((*(0x3B0AD2D) & 1) != 0) {
                x1 = spawnDirection;
                x19 = spawnDirection;
                x2 = rb;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F43390;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0AD2D) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F43390:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F433A0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F433A0:
            if (*(0x3B07B16) != 0) goto L_1F433C0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F433C0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F433D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F433D4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F43510;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F43510;
            t1 = UnityEngine.Random.Range(0, x1);
            UnityEngine.Random.get_rotationUniform();
            if (*(0x3B0666E) != 0) {
                f10 = f1;
                f11 = f2;
                f12 = f3;
                f8 = t1;
                f9 = f0;
                x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268);
                goto L_1F43434;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666E) = 1;
            f10 = f1;
            f11 = f2;
            f12 = f3;
            f8 = t1;
            f9 = f0;
            x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268);
            L_1F43434:
            UnityEngine.Quaternion.op_Multiply(0, x1);
            t2 = UnityEngine.Random.get_value();
            if (spawnDirection == 0) goto L_1F43510;
            UnityEngine.Rigidbody.set_angularVelocity(spawnDirection, 0);
            Pixelfactor.IP.Geometry.RotateVectorRandomlyXY(sp, 0, x2);
            t3 = UnityEngine.Random.Range(0, x1);
            UnityEngine.Rigidbody.AddForce(spawnDirection, 0, 0);
            return;
            L_1F43510:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F45C28 Offset: 0x1F45C28
        private void OnCollisionEnter(Collision collisionInfo)
        {
            if ((*(0x3B0AD2E) & 1) != 0) {
                x1 = collisionInfo;
                x19 = collisionInfo;
                x20 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F45C64;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD2E) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F45C64:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.activeUnit;
                goto L_1F45C78;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.activeUnit;
            L_1F45C78:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_1F45CFC;
            if (this.activeUnit == 0) {
                x0 = t1;
                goto L_1F45D4C;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(this.activeUnit + 0x50);
                goto L_1F45CA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(this.activeUnit + 0x50);
            L_1F45CA8:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1F45CFC;
            if (this.activeUnit == 0) {
                x0 = t2;
                goto L_1F45D4C;
            }
            if (MEM64(this.activeUnit + 0x50) == 0) {
                x0 = MEM64(this.activeUnit + 0x50);
                goto L_1F45D4C;
            }
            t3 = Pixelfactor.IP.Engine.AnimatedUnitExplosion.get_IsPlaying(MEM64(this.activeUnit + 0x50));
            if ((t3 & 1) == 0) goto L_1F45CFC;
            if (this.activeUnit == 0) {
                x0 = t3;
                goto L_1F45D4C;
            }
            if (MEM64(this.activeUnit + 0x50) == 0) {
                x0 = MEM64(this.activeUnit + 0x50);
                goto L_1F45D4C;
            }
            Pixelfactor.IP.Engine.AnimatedUnitExplosion.CreateFinalExplosion(MEM64(this.activeUnit + 0x50)); // tail call
            return;
            L_1F45CFC:
            Pixelfactor.IP.Engine.Unit.TryRaiseNpcCrashDialogEvent(this, collisionInfo);
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1F45D4C;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(this.engine);
            if (t4 == 0) {
                x0 = t4;
                goto L_1F45D4C;
            }
            if (MEM8(t4 + 0x3C4) == 0) goto L_1F45D3C;
            Pixelfactor.IP.Engine.Unit.ApplyCollisionDamage(this, collisionInfo); // tail call
            return;
            L_1F45D3C:
            return;
            L_1F45D4C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F45D50 Offset: 0x1F45D50
        private void TryRaiseNpcCrashDialogEvent(Collision collisionInfo)
        {
            if ((*(0x3B0AD2F) & 1) != 0) {
                x1 = collisionInfo;
                x19 = this;
                x21 = collisionInfo;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1F45DF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.GetComponent<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<DialogRequestArguments>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT("TargetPilotTitle" /* string literal */);
            *(0x3B0AD2F) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1F45DF0:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.components;
                goto L_1F45E04;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.components;
            L_1F45E04:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F46570;
            if (this.components == 0) {
                x0 = t1;
                goto L_1F4659C;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(this.components + 0x140);
                goto L_1F45E34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(this.components + 0x140);
            L_1F45E34:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F46570;
            if (this.components == 0) {
                x0 = t2;
                goto L_1F4659C;
            }
            if (MEM64(this.components + 0x140) == 0) {
                x0 = MEM64(this.components + 0x140);
                goto L_1F4659C;
            }
            t3 = Pixelfactor.IP.Engine.Person.get_IsLocalPlayer(MEM64(this.components + 0x140));
            if ((t3 & 1) != 0) goto L_1F46570;
            if (this.components == 0) {
                x0 = t3;
                goto L_1F4659C;
            }
            if (MEM64(this.components + 0x140) == 0) {
                x0 = t3;
                goto L_1F4659C;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this.components + 0x140) + 0x88);
                goto L_1F45E88;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(MEM64(this.components + 0x140) + 0x88);
            L_1F45E88:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_1F46570;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.activeUnit;
                goto L_1F45EB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.activeUnit;
            L_1F45EB0:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) goto L_1F46570;
            t6 = Pixelfactor.IP.Engine.Unit.get_IsFullyCloaked(this);
            if ((t6 & 1) != 0) goto L_1F46570;
            if (this.activeUnit == 0) {
                x0 = t6;
                goto L_1F4659C;
            }
            if (MEM32(this.activeUnit + 0x64) >= 0) goto L_1F46570;
            if (collisionInfo == 0) {
                x0 = t6;
                goto L_1F4659C;
            }
            t7 = UnityEngine.Collision.get_gameObject(collisionInfo);
            if (t7 == 0) {
                x0 = t7;
                goto L_1F4659C;
            }
            t8 = UnityEngine.GameObject.GetComponent<object>(t7);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t8;
                goto L_1F45F28;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t8;
            L_1F45F28:
            t9 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t9 & 1) == 0) goto L_1F46570;
            if (this.components == 0) {
                x0 = t9;
                goto L_1F4659C;
            }
            if (MEM64(this.components + 0x140) == 0) {
                x0 = t9;
                goto L_1F4659C;
            }
            if (MEM64(MEM64(this.components + 0x140) + 0x88) == 0) {
                x0 = MEM64(MEM64(this.components + 0x140) + 0x88);
                goto L_1F4659C;
            }
            t10 = Pixelfactor.IP.Engine.Factions.Faction.IsHostileTo(MEM64(MEM64(this.components + 0x140) + 0x88), x20);
            if ((t10 & 1) != 0) goto L_1F46570;
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1F45F74;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1F45F74:
            t11 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t11 & 1) == 0) goto L_1F46570;
            if (x20 == 0) {
                x0 = t11;
                goto L_1F4659C;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = MEM64(x20 + 0x88);
                goto L_1F45FA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = MEM64(x20 + 0x88);
            L_1F45FA0:
            t12 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t12 & 1) == 0) goto L_1F46570;
            if (MEM64(x20 + 0x88) == 0) {
                x0 = t12;
                goto L_1F4659C;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = MEM64(MEM64(x20 + 0x88) + 0x140);
                goto L_1F45FD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = MEM64(MEM64(x20 + 0x88) + 0x140);
            L_1F45FD0:
            t13 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t13 & 1) == 0) goto L_1F46570;
            if (MEM64(x20 + 0x88) == 0) {
                x0 = t13;
                goto L_1F4659C;
            }
            if (MEM64(MEM64(x20 + 0x88) + 0x140) == 0) {
                x0 = t13;
                goto L_1F4659C;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = MEM64(MEM64(MEM64(x20 + 0x88) + 0x140) + 0x88);
                goto L_1F46008;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = MEM64(MEM64(MEM64(x20 + 0x88) + 0x140) + 0x88);
            L_1F46008:
            t14 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t14 & 1) == 0) goto L_1F46570;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) goto L_1F46034;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_1F46034:
            t15 = Pixelfactor.IP.Engine.UnitExtensions.GetFleet(x20);
            t16 = Pixelfactor.IP.Engine.UnitExtensions.GetFleet(this);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x1 = t16;
                x22 = t15;
                goto L_1F46070;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x1 = t16;
            x22 = t15;
            L_1F46070:
            t17 = UnityEngine.Object.op_Inequality(x22, x1);
            if ((t17 & 1) == 0) goto L_1F46570;
            UnityEngine.Collision.get_impulse(collisionInfo);
            if (*(0x3B067B8) != 0) {
                f10 = f1;
                f8 = f2;
                f9 = f0;
                goto L_1F460B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B067B8) = 1;
            f10 = f1;
            f8 = f2;
            f9 = f0;
            L_1F460B8:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x25 = &slot(typeof(System.Math));
                goto L_1F460D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            x25 = &slot(typeof(System.Math));
            L_1F460D8:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1F460E8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1F460E8:
            if (*(0x3B07B16) != 0) {
                x24 = 0x3b07000;
                goto L_1F46108;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x24 = 0x3b07000;
            L_1F46108:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1F4611C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1F4611C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F4659C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F4659C;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x190) == 0) goto L_1F4659C;
            if (sqrt(((f8 * f8) + ((f9 * f9) + (f10 * f10)))) <= MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x190) + 0x18)) goto L_1F46570;
            t18 = UnityEngine.Component.get_transform(this);
            t19 = UnityEngine.Component.get_transform(x20);
            if (t19 == 0) {
                x0 = t19;
                goto L_1F4659C;
            }
            t20 = UnityEngine.Transform.get_position(t19);
            if (t18 == 0) {
                x0 = t20;
                goto L_1F4659C;
            }
            UnityEngine.Transform.InverseTransformPoint(t18, 0);
            if (*(0x3B0666E) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                goto L_1F461C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666E) = 1;
            f10 = f2;
            f8 = f0;
            f9 = f1;
            L_1F461C0:
            if (*(0x3B0670F) != 0) {
                f11 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x50);
                f12 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x4C);
                f13 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x48);
                x21 = &slot(typeof(UnityEngine.Vector3));
                goto L_1F461F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0670F) = 1;
            f11 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x50);
            f12 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x4C);
            f13 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x48);
            x21 = &slot(typeof(UnityEngine.Vector3));
            L_1F461F8:
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_1F46208;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_1F46208:
            if (sqrt(((f10 * f10) + ((f8 * f8) + (f9 * f9)))) <= *(0x2ADDC54)) goto L_1F46240;
            f14 = (f8 / sqrt(((f10 * f10) + ((f8 * f8) + (f9 * f9)))));
            f8 = (f10 / sqrt(((f10 * f10) + ((f8 * f8) + (f9 * f9)))));
            f9 = (f9 / sqrt(((f10 * f10) + ((f8 * f8) + (f9 * f9)))));
            goto L_1F46270;
            L_1F46240:
            if (*(0x3B0666F) != 0) goto L_1F46260;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            L_1F46260:
            f14 = MEM32(MEM64(MEM64(x21) + 0xB8));
            f8 = MEM32(MEM64(MEM64(x21) + 0xB8) + 0x8);
            f9 = MEM32(MEM64(MEM64(x21) + 0xB8) + 0x4);
            L_1F46270:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1F46280;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1F46280:
            if (MEM8(x24 + 0xB16) != 0) goto L_1F4629C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x24 + 0xB16) = 1;
            L_1F4629C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1F462B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1F462B0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F4659C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F4659C;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x190) == 0) goto L_1F4659C;
            if (((f11 * f8) + ((f13 * f14) + (f12 * f9))) >= 0) goto L_1F46570;
            if (MEM64(x20 + 0x88) == 0) goto L_1F4659C;
            if (MEM64(MEM64(x20 + 0x88) + 0x140) == 0) goto L_1F4659C;
            if (this.components == 0) goto L_1F4659C;
            if (MEM64(this.components + 0x140) == 0) goto L_1F4659C;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(MEM64(MEM64(x20 + 0x88) + 0x140) + 0x88);
                x22 = MEM64(MEM64(this.components + 0x140) + 0x88);
                goto L_1F46324;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(MEM64(MEM64(x20 + 0x88) + 0x140) + 0x88);
            x22 = MEM64(MEM64(this.components + 0x140) + 0x88);
            L_1F46324:
            t21 = UnityEngine.Object.op_Equality(x21, x22);
            if ((t21 & 1) == 0) {
                x0 = t21;
                x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F46460;
            }
            if (MEM64(x20 + 0x88) == 0) {
                x0 = t21;
                goto L_1F4659C;
            }
            if (this.components == 0) {
                x0 = t21;
                goto L_1F4659C;
            }
            if (MEM64(MEM64(x20 + 0x88) + 0x140) == 0) {
                x0 = MEM64(MEM64(x20 + 0x88) + 0x140);
                goto L_1F4659C;
            }
            t22 = Pixelfactor.IP.Engine.Person.OutRanks(MEM64(MEM64(x20 + 0x88) + 0x140), MEM64(this.components + 0x140));
            if ((t22 & 1) == 0) {
                x0 = t22;
                x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F46460;
            }
            if (MEM64(x20 + 0x88) == 0) {
                x0 = t22;
                goto L_1F4659C;
            }
            if (MEM64(MEM64(x20 + 0x88) + 0x140) == 0) {
                x0 = MEM64(MEM64(x20 + 0x88) + 0x140);
                goto L_1F4659C;
            }
            t23 = Pixelfactor.IP.Engine.Person.get_Title(MEM64(MEM64(x20 + 0x88) + 0x140));
            t24 = Pixelfactor.IP.Engine.Dialog.DialogRequestArguments.Init("TargetPilotTitle" /* string literal */, t23);
            if (this.components == 0) {
                x0 = t24;
                goto L_1F4659C;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = MEM64(this.components + 0x140);
                x20 = t24;
                x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F463BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = MEM64(this.components + 0x140);
            x20 = t24;
            x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F463BC:
            if (*(0x3B067FB) != 0) goto L_1F463DC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F463DC:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_1F463F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_1F463F0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F4659C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2B8) == 0) goto L_1F4659C;
            t25 = UnityEngine.Random.Range(0, x1);
            local_0 = 0;
            local_8 = 0;
            System.Nullable<DialogRequestArguments>.ctor(sp, x20);
            if (x19 == 0) goto L_1F4659C;
            Pixelfactor.IP.Engine.Person.RaiseDialogEventRandomly(x19, MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2B8) + 0xC8), 0, 0, 0);
            goto L_1F46570;
            L_1F46460:
            if (MEM64(x20 + 0x88) == 0) goto L_1F4659C;
            if (MEM64(MEM64(x20 + 0x88) + 0x140) == 0) goto L_1F4659C;
            if (MEM64(x19 + 0x88) == 0) goto L_1F4659C;
            if (MEM64(MEM64(x19 + 0x88) + 0x140) == 0) goto L_1F4659C;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(x20 + 0x88) + 0x140) + 0x88);
                x21 = MEM64(MEM64(MEM64(x19 + 0x88) + 0x140) + 0x88);
                goto L_1F46498;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(MEM64(MEM64(x20 + 0x88) + 0x140) + 0x88);
            x21 = MEM64(MEM64(MEM64(x19 + 0x88) + 0x140) + 0x88);
            L_1F46498:
            t26 = UnityEngine.Object.op_Inequality(x20, x21);
            if ((t26 & 1) == 0) goto L_1F46570;
            if (MEM64(x19 + 0x88) == 0) {
                x0 = t26;
                goto L_1F4659C;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x19 = MEM64(MEM64(x19 + 0x88) + 0x140);
                goto L_1F464C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x19 = MEM64(MEM64(x19 + 0x88) + 0x140);
            L_1F464C8:
            if (*(0x3B067FB) != 0) goto L_1F464E8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F464E8:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_1F464FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_1F464FC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F4659C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2B8) == 0) goto L_1F4659C;
            UnityEngine.Random.Range(0, x1);
            if (x19 == 0) goto L_1F4659C;
            Pixelfactor.IP.Engine.Person.RaiseDialogEventRandomly(x19, MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2B8) + 0xC0), 0, 0, 0); // tail call
            return;
            L_1F46570:
            return;
            L_1F4659C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F465A0 Offset: 0x1F465A0
        private void ApplyCollisionDamage(Collision collisionInfo)
        {
            if ((*(0x3B0AD30) & 1) != 0) {
                x0 = this;
                x1 = collisionInfo;
                x19 = this;
                x20 = collisionInfo;
                goto L_1F46610;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.GetComponent<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(float));
            IL2CPP_RUNTIME_CLASS_INIT("{0}: OnCollisionEnter. ForceOfImpact: {1}" /* string literal */);
            *(0x3B0AD30) = 1;
            L_1F46610:
            if (collisionInfo == 0) goto L_1F467E8;
            UnityEngine.Collision.get_relativeVelocity(collisionInfo);
            if (*(0x3B067B8) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                goto L_1F4664C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B067B8) = 1;
            f10 = f2;
            f8 = f0;
            f9 = f1;
            L_1F4664C:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_1F4666C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_1F4666C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                f8 = ((f10 * f10) + ((f8 * f8) + (f9 * f9)));
                goto L_1F46690;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            f8 = ((f10 * f10) + ((f8 * f8) + (f9 * f9)));
            L_1F46690:
            t1 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t1 & 1) == 0) {
                f8 = sqrt(f8);
                goto L_1F46704;
            }
            local_c = sqrt(f8);
            il2cpp_helper_0xB0EA88(typeof(float));
            t2 = System.String.Format("{0}: OnCollisionEnter. ForceOfImpact: {1}" /* string literal */, this, x0);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                f8 = sqrt(f8);
                x21 = t2;
                goto L_1F466F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            f8 = sqrt(f8);
            x21 = t2;
            L_1F466F0:
            Pixelfactor.IP.LogWrapper.Log(x21, this, 2);
            L_1F46704:
            t3 = UnityEngine.Collision.get_gameObject(collisionInfo);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F467E8;
            }
            t4 = UnityEngine.GameObject.GetComponent<object>(t3);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t4;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F46744;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t4;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F46744:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if (x20 != 0) goto L_1F4675C;
            if ((t5 & 1) != 0) {
                x0 = t5;
                goto L_1F467E8;
            }
            L_1F4675C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F4676C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F4676C:
            t6 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t6 & 1) == 0) goto L_1F46790;
            Pixelfactor.IP.Engine.Unit.IsCollisionDamageApplied(this, x20, x2);
            L_1F46790:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.components;
                goto L_1F467A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.components;
            L_1F467A4:
            t7 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t7 & 1) == 0) goto L_1F467CC;
            if (this.components == 0) {
                x0 = this.components;
                goto L_1F467E8;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.NotifyCollisionDamage(this.components, 0);
            L_1F467CC:
            return;
            L_1F467E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F467EC Offset: 0x1F467EC
        private void ApplyCollisionDamage(float forceOfImpact, Unit sourceUnit, Faction sourceFaction)
        {
            return;
        }

        // RVA: 0x1F467F0 Offset: 0x1F467F0
        public string GetActiveUnitResourceName()
        {
            if (this.unitClass == 0) {
                x0 = this.unitClass;
                goto L_1F46804;
            }
            return Pixelfactor.IP.Engine.UnitClass.get_ActiveUnitClassName(this.unitClass); // tail call
            L_1F46804:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F46888 Offset: 0x1F46888
        public void ReloadActiveUnit()
        {
            Pixelfactor.IP.Engine.Unit.OnUnitActive(this); // tail call
            return;
        }

        // RVA: 0x1F41E30 Offset: 0x1F41E30
        private void OnUnitActive()
        {
            if ((*(0x3B0AD31) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F41E78;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD31) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F41E78:
            Pixelfactor.IP.Engine.Unit.DestroyActiveUnit(this);
            Pixelfactor.IP.Engine.Unit.CreateActiveUnit(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.CollisionCollider;
                goto L_1F41E9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.CollisionCollider;
            L_1F41E9C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1F41EF8;
            }
            if (this.unitClass == 0) {
                x0 = t1;
                goto L_1F420D4;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this.unitClass + 0x40);
                goto L_1F41ECC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this.unitClass + 0x40);
            L_1F41ECC:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F41EF8;
            }
            if (this.unitClass == 0) {
                x0 = t2;
                goto L_1F420D4;
            }
            if (MEM64(this.unitClass + 0x40) == 0) {
                x0 = t2;
                goto L_1F420D4;
            }
            if (MEM8(MEM64(this.unitClass + 0x40) + 0x6A) == 0) goto L_1F41FF4;
            x0 = t2;
            L_1F41EF8:
            if (this.unitClass == 0) goto L_1F420D4;
            if (MEM8(this.unitClass + 0xA7) == 0) goto L_1F41F4C;
            t3 = UnityEngine.Component.get_transform(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F420D4;
            }
            UnityEngine.Transform.get_position(t3);
            t4 = UnityEngine.Component.get_transform(this);
            if (t4 == 0) {
                x0 = t4;
                goto L_1F420D4;
            }
            UnityEngine.Transform.set_position(t4, 0);
            L_1F41F4C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.components;
                goto L_1F41F60;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.components;
            L_1F41F60:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) goto L_1F41F84;
            if (this.components == 0) {
                x0 = this.components;
                goto L_1F420D4;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.OnUnitActive(this.components);
            L_1F41F84:
            t6 = Pixelfactor.IP.Engine.Unit.get_NpcPilot(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t6;
                goto L_1F41FA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t6;
            L_1F41FA4:
            t7 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t7 & 1) == 0) goto L_1F41FE0;
            t8 = Pixelfactor.IP.Engine.Unit.get_NpcPilot(this);
            if (t8 == 0) {
                x0 = t8;
                goto L_1F420D4;
            }
            Pixelfactor.IP.Engine.NpcPilot.NotifyUnitActiveChanged(t8, 1); // tail call
            return;
            L_1F41FE0:
            return;
            L_1F41FF4:
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F4200C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F4200C:
            if (*(0x3B07B16) != 0) {
                x22 = 0x3b07000;
                goto L_1F4202C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x22 = 0x3b07000;
            L_1F4202C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F42040;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F42040:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F420D4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F420D4;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) == 0) goto L_1F420D4;
            if (MEM8(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) + 0x32) == 0) goto L_1F41EF8;
            if (MEM32(x0 + 0xE0) != 0) goto L_1F42070;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_1F42070:
            if (MEM8(x22 + 0xB16) != 0) goto L_1F4208C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            L_1F4208C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F420A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F420A0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F420D4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F420D4;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x200) == 0) goto L_1F420D4;
            if (MEM8(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x200) + 0x8C) != 0) goto L_1F41EF8;
            Pixelfactor.IP.Engine.Unit.SetCollisionColliderEnabled(this, 1);
            goto L_1F41EF8;
            L_1F420D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F4688C Offset: 0x1F4688C
        private void CreateActiveUnit()
        {
            if ((*(0x3B0AD32) & 1) != 0) {
                x19 = this;
                goto L_1F46934;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<ActiveUnitComponents>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<ActiveUnitMoon>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.TryGetComponent<ActiveUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Object.Instantiate<ActiveUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Active unit \"{0}\" does not have an ActiveUnit component" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("\"" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Cannot load active unit \"" /* string literal */);
            *(0x3B0AD32) = 1;
            L_1F46934:
            local_18 = 0;
            if (this.unitClass == 0) {
                x0 = this.unitClass;
                goto L_1F46E38;
            }
            t1 = Pixelfactor.IP.Engine.UnitClass.get_ActiveUnitClassName(this.unitClass);
            t2 = System.String.IsNullOrEmpty(t1);
            if ((t2 & 1) != 0) goto L_1F46E1C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = t1;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F4696C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = t1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F4696C:
            if (*(0x3B07B16) != 0) goto L_1F4698C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F4698C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F469A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F469A0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F46E38;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x178) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x178);
                goto L_1F46E38;
            }
            t3 = Pixelfactor.IP.Engine.LoadedActiveUnitPrefabCache.GetActiveUnit(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x178), this.engine, x20);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = t3;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F469E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = t3;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F469E4:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) {
                x25 = &slot(typeof(UnityEngine.Debug));
                goto L_1F46D1C;
            }
            t5 = UnityEngine.Component.get_transform(this);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t5;
                x23 = &slot(methodof(UnityEngine.Object.Instantiate<ActiveUnit>()));
                x25 = &slot(typeof(UnityEngine.Debug));
                goto L_1F46A2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t5;
            x23 = &slot(methodof(UnityEngine.Object.Instantiate<ActiveUnit>()));
            x25 = &slot(typeof(UnityEngine.Debug));
            L_1F46A2C:
            t6 = UnityEngine.Object.Instantiate<object>(x21, x20);
            if (t6 == 0) {
                x0 = t6;
                goto L_1F46E38;
            }
            t7 = UnityEngine.Component.get_transform(t6);
            if (*(0x3B0666F) != 0) {
                x0 = t7;
                x20 = t6;
                x21 = t7;
                x23 = 0x3b06000;
                goto L_1F46A70;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            x20 = t6;
            x21 = t7;
            x23 = 0x3b06000;
            L_1F46A70:
            if (x21 == 0) goto L_1F46E38;
            UnityEngine.Transform.set_localPosition(x21, 0);
            t8 = UnityEngine.Component.get_transform(x20);
            if (*(0x3B06670) != 0) {
                x0 = t8;
                x21 = t8;
                x24 = &slot(typeof(UnityEngine.Vector3));
                goto L_1F46AC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Quaternion));
            *(0x3B06670) = 1;
            x21 = t8;
            x24 = &slot(typeof(UnityEngine.Vector3));
            L_1F46AC8:
            if (x21 == 0) goto L_1F46E38;
            UnityEngine.Transform.set_localRotation(x21, 0);
            t9 = UnityEngine.Component.TryGetComponent<object>(x20, (sp + 0x18));
            if ((t9 & 1) == 0) goto L_1F46D6C;
            if (0 == 0) {
                x0 = 0;
                goto L_1F46E38;
            }
            Pixelfactor.IP.Engine.ActiveUnit.set_Unit(0, this);
            if (0 == 0) {
                x0 = 0;
                goto L_1F46E38;
            }
            Pixelfactor.IP.Engine.ActiveUnit.Init(0);
            if (this.unitClass == 0) goto L_1F46E38;
            if (MEM32(this.unitClass + 0xE0) != 0x100) goto L_1F46B94;
            if (0 == 0) {
                x0 = 0;
                goto L_1F46E38;
            }
            t10 = UnityEngine.Component.GetComponent<object>(0);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = t10;
                goto L_1F46B74;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = t10;
            L_1F46B74:
            t11 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t11 & 1) == 0) {
                x0 = t11;
                goto L_1F46B94;
            }
            if (x21 == 0) {
                x0 = t11;
                goto L_1F46E38;
            }
            Pixelfactor.IP.Engine.ActiveUnitMoon.Init(x21);
            L_1F46B94:
            if (0 == 0) goto L_1F46E38;
            if (*(0x30) == 0) goto L_1F46E38;
            if (MEM8(*(0x30) + 0x85) == 0) goto L_1F46DCC;
            Pixelfactor.IP.Engine.Unit.CreateRigidbodyIfNull(this);
            if (0 == 0) goto L_1F46E38;
            if (*(0x70) == 0) goto L_1F46E38;
            if (this.rBody == 0) {
                x0 = this.rBody;
                goto L_1F46E38;
            }
            UnityEngine.Rigidbody.set_mass(this.rBody, 0);
            if (0 == 0) goto L_1F46E38;
            if (*(0x70) == 0) goto L_1F46E38;
            if (MEM64(*(0x70) + 0xE0) == 0) goto L_1F46E38;
            if (this.rBody == 0) {
                x0 = this.rBody;
                goto L_1F46E38;
            }
            UnityEngine.Rigidbody.set_drag(this.rBody, 0);
            if (0 == 0) goto L_1F46E38;
            if (*(0x30) == 0) goto L_1F46E38;
            if (this.rBody == 0) {
                x0 = this.rBody;
                goto L_1F46E38;
            }
            UnityEngine.Rigidbody.set_angularDrag(this.rBody, 0);
            if (this.rBody == 0) {
                x0 = this.rBody;
                goto L_1F46E38;
            }
            UnityEngine.Rigidbody.set_useGravity(this.rBody, 0);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.components;
                goto L_1F46C50;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.components;
            L_1F46C50:
            t12 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t12 & 1) == 0) {
                x0 = t12;
                goto L_1F46CEC;
            }
            if (this.components == 0) {
                x0 = t12;
                goto L_1F46E38;
            }
            if (MEM8(x23 + 0x66F) != 0) {
                f8 = MEM32(this.components + 0x2C);
                f9 = MEM64(this.components + 0x30);
                x0 = t12;
                goto L_1F46C90;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            MEM8(x23 + 0x66F) = 1;
            f8 = MEM32(this.components + 0x2C);
            f9 = MEM64(this.components + 0x30);
            L_1F46C90:
            if ((((f9 - MEM64(MEM64(MEM64(x24) + 0xB8) + 0x4)) * (f9 - MEM64(MEM64(MEM64(x24) + 0xB8) + 0x4))) + (((f8 - MEM32(MEM64(MEM64(x24) + 0xB8))) * (f8 - MEM32(MEM64(MEM64(x24) + 0xB8)))) + ((f9 - MEM64(MEM64(MEM64(x24) + 0xB8) + 0x4)) * (f9 - MEM64(MEM64(MEM64(x24) + 0xB8) + 0x4))))) < 0) goto L_1F46CEC;
            if (this.components == 0) goto L_1F46E38;
            if (this.rBody == 0) {
                x0 = this.rBody;
                goto L_1F46E38;
            }
            UnityEngine.Rigidbody.set_velocity(this.rBody, 0);
            L_1F46CEC:
            if (0 == 0) goto L_1F46E38;
            if (*(0x30) == 0) goto L_1F46E38;
            if (MEM8(*(0x30) + 0x84) == 0) goto L_1F46DCC;
            if (this.rBody == 0) {
                x0 = this.rBody;
                goto L_1F46E38;
            }
            if (MEM8(*(0x30) + 0x86) == 0) {
                x0 = this.rBody;
                goto L_1F46DC0;
            }
            x0 = this.rBody;
            x1 = 0x74;
            goto L_1F46DC4;
            L_1F46D1C:
            t13 = System.String.Concat("Cannot load active unit \"" /* string literal */, x20, "\"" /* string literal */);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x20 = t13;
                goto L_1F46D58;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x20 = t13;
            L_1F46D58:
            UnityEngine.Debug.LogError(x20, this);
            goto L_1F46E1C;
            L_1F46D6C:
            if (this.unitClass == 0) {
                x0 = this.unitClass;
                goto L_1F46E38;
            }
            t14 = Pixelfactor.IP.Engine.UnitClass.get_ActiveUnitClassName(this.unitClass);
            t15 = System.String.Format("Active unit \"{0}\" does not have an ActiveUnit component" /* string literal */, t14);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = t15;
                goto L_1F46DAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = t15;
            L_1F46DAC:
            UnityEngine.Debug.LogError(x21, this);
            goto L_1F46DCC;
            L_1F46DC0:
            x1 = 0x70;
            L_1F46DC4:
            UnityEngine.Rigidbody.set_constraints(x0, x1);
            L_1F46DCC:
            t16 = UnityEngine.Component.GetComponent<object>(x20);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t16;
                goto L_1F46DF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t16;
            L_1F46DF8:
            t17 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t17 & 1) == 0) goto L_1F46E1C;
            if (x20 == 0) {
                x0 = t17;
                goto L_1F46E38;
            }
            Pixelfactor.IP.Engine.ActiveUnitComponents.set_UnitComponents(x20, this.components);
            L_1F46E1C:
            return;
            L_1F46E38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F46E3C Offset: 0x1F46E3C
        private void CreateRigidbodyIfNull()
        {
            if ((*(0x3B0AD33) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F46E8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.TryGetComponent<Rigidbody>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.AddComponent<Rigidbody>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD33) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F46E8C:
            local_8 = 0;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = (this + 0xC0);
                x21 = this.rBody;
                goto L_1F46EA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = (this + 0xC0);
            x21 = this.rBody;
            L_1F46EA8:
            t1 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t1 & 1) == 0) goto L_1F46F14;
            t2 = UnityEngine.Component.TryGetComponent<object>(this, (sp + 8));
            if ((t2 & 1) == 0) goto L_1F46EE4;
            MEM64(x20) = 0;
            x1 = 0;
            goto L_1F46F0C;
            L_1F46EE4:
            t3 = UnityEngine.Component.get_gameObject(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F46F24;
            }
            t4 = UnityEngine.GameObject.AddComponent<object>(t3);
            MEM64(x20) = t4;
            x1 = t4;
            L_1F46F0C:
            IL2CPP_WRITE_BARRIER(x20, x1);
            L_1F46F14:
            return;
            L_1F46F24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F420D8 Offset: 0x1F420D8
        private void OnUnitInactive()
        {
            if ((*(0x3B0AD34) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F42110;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD34) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F42110:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = (this + 0xC0);
                x21 = this.rBody;
                goto L_1F42128;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = (this + 0xC0);
            x21 = this.rBody;
            L_1F42128:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_1F421AC;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.activeUnit;
                goto L_1F42150;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.activeUnit;
            L_1F42150:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1F421AC;
            if (this.activeUnit == 0) {
                x0 = t2;
                goto L_1F422F4;
            }
            if (MEM64(this.activeUnit + 0x30) == 0) {
                x0 = t2;
                goto L_1F422F4;
            }
            if (MEM8(MEM64(this.activeUnit + 0x30) + 0x85) == 0) goto L_1F421AC;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(x20);
                goto L_1F42190;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(x20);
            L_1F42190:
            UnityEngine.Object.DestroyImmediate(x21);
            MEM64(x20) = 0;
            IL2CPP_WRITE_BARRIER(x20, 0);
            L_1F421AC:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.components;
                goto L_1F421C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.components;
            L_1F421C0:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1F421E4;
            if (this.components == 0) {
                x0 = this.components;
                goto L_1F422F4;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.OnUnitInactive(this.components);
            L_1F421E4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.activeUnit;
                goto L_1F421F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.activeUnit;
            L_1F421F8:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_1F42250;
            if (this.activeUnit == 0) {
                x0 = t4;
                goto L_1F422F4;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(this.activeUnit + 0xC8);
                goto L_1F42228;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(this.activeUnit + 0xC8);
            L_1F42228:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) goto L_1F42250;
            if (this.activeUnit == 0) {
                x0 = t5;
                goto L_1F422F4;
            }
            if (MEM64(this.activeUnit + 0xC8) == 0) {
                x0 = MEM64(this.activeUnit + 0xC8);
                goto L_1F422F4;
            }
            Pixelfactor.IP.Engine.ActiveUnitShip.RemoveForces(MEM64(this.activeUnit + 0xC8));
            L_1F42250:
            Pixelfactor.IP.Engine.Unit.DestroyActiveUnit(this);
            t6 = Pixelfactor.IP.Engine.Unit.get_NpcPilot(this);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t6;
                goto L_1F42278;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t6;
            L_1F42278:
            t7 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t7 & 1) == 0) goto L_1F422A4;
            t8 = Pixelfactor.IP.Engine.Unit.get_NpcPilot(this);
            if (t8 == 0) {
                x0 = t8;
                goto L_1F422F4;
            }
            Pixelfactor.IP.Engine.NpcPilot.NotifyUnitActiveChanged(t8, 0);
            L_1F422A4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.CollisionCollider;
                goto L_1F422B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.CollisionCollider;
            L_1F422B8:
            t9 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t9 & 1) == 0) goto L_1F422E4;
            Pixelfactor.IP.Engine.Unit.SetCollisionColliderEnabled(this, 0); // tail call
            return;
            L_1F422E4:
            return;
            L_1F422F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F42954 Offset: 0x1F42954
        private void DestroyActiveUnit()
        {
            if ((*(0x3B0AD35) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F42988;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD35) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F42988:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = (this + 0x70);
                x20 = this.activeUnit;
                goto L_1F4299C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = (this + 0x70);
            x20 = this.activeUnit;
            L_1F4299C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F429D8;
            if (MEM64(x19) == 0) {
                x0 = MEM64(x19);
                goto L_1F429E4;
            }
            Pixelfactor.IP.Engine.ActiveUnit.SafeDestroy(MEM64(x19));
            MEM64(x19) = 0;
            IL2CPP_WRITE_BARRIER(x19, 0); // tail call
            return;
            L_1F429D8:
            return;
            L_1F429E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F46F28 Offset: 0x1F46F28
        public bool get_IsUnderConstruction()
        {
            if ((*(0x3B0AD36) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F46F5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD36) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F46F5C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.components;
                goto L_1F46F70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.components;
            L_1F46F70:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F46F9C;
            if (this.components == 0) {
                x0 = this.components;
                goto L_1F46FAC;
            }
            return Pixelfactor.IP.Engine.UnitComponentHolder.get_IsUnderConstruction(this.components); // tail call
            L_1F46F9C:
            return 0;
            L_1F46FAC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F4172C Offset: 0x1F4172C
        public bool get_IsUnderConstructionOrDismantling()
        {
            if ((*(0x3B0AD37) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F41760;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD37) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F41760:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.components;
                goto L_1F41774;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.components;
            L_1F41774:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F417A0;
            if (this.components == 0) {
                x0 = t1;
                goto L_1F417B0;
            }
            x0 = (MEM32(this.components + 0xA8) != 0 ? 1 : 0);
            goto L_1F417A4;
            L_1F417A0:
            x0 = 0;
            L_1F417A4:
            return x0;
            L_1F417B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F46FB0 Offset: 0x1F46FB0
        public bool get_IsDismantling()
        {
            if ((*(0x3B0AD38) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F46FE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD38) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F46FE4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.components;
                goto L_1F46FF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.components;
            L_1F46FF8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F47024;
            if (this.components == 0) {
                x0 = t1;
                goto L_1F47034;
            }
            x0 = (MEM32(this.components + 0xA8) == 2 ? 1 : 0);
            goto L_1F47028;
            L_1F47024:
            x0 = 0;
            L_1F47028:
            return x0;
            L_1F47034:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F47038 Offset: 0x1F47038
        public bool IsAttackingFleet(Fleet fleet)
        {
            if (this.engine == 0) {
                x0 = this;
                x1 = fleet;
                goto L_1F47064;
            }
            if (MEM64(this.engine + 0x598) == 0) {
                x0 = MEM64(this.engine + 0x598);
                goto L_1F47064;
            }
            return Pixelfactor.IP.Engine.FleetRecentAttacksLog.FleetRecentlyAttackedBy(MEM64(this.engine + 0x598), this, fleet); // tail call
            L_1F47064:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F47068 Offset: 0x1F47068
        public bool IsAttackingFaction(Faction targetFaction)
        {
            if ((*(0x3B0AD39) & 1) != 0) {
                x1 = targetFaction;
                x19 = targetFaction;
                x20 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F470A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD39) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F470A4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = this.faction;
                goto L_1F470B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = this.faction;
            L_1F470B8:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_1F470EC;
            if (targetFaction == 0) {
                x0 = t1;
                goto L_1F47100;
            }
            t2 = Pixelfactor.IP.Engine.Factions.Faction.GetRecentDamageFrom(targetFaction, this.faction);
            x0 = (t2 > 0 ? 1 : 0);
            goto L_1F470F0;
            L_1F470EC:
            x0 = 0;
            L_1F470F0:
            return x0;
            L_1F47100:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F47104 Offset: 0x1F47104
        public bool IsAttackingUnit(Unit unit)
        {
            if (this.engine == 0) {
                x0 = this;
                x1 = unit;
                goto L_1F47134;
            }
            if (MEM64(this.engine + 0x590) == 0) {
                x0 = MEM64(this.engine + 0x590);
                goto L_1F47134;
            }
            return Pixelfactor.IP.Engine.UnitRecentAttacksLog.IsUnitAttackingUnit(MEM64(this.engine + 0x590), this, unit, 0); // tail call
            L_1F47134:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F47138 Offset: 0x1F47138
        public Wormhole get_WormholeComponent()
        {
            return this.wormholeComponent;
        }

        // RVA: 0x1F34A4C Offset: 0x1F34A4C
        public bool get_IsDestroyed()
        {
            if ((*(0x3B0AD3A) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F34A80;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD3A) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F34A80:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.destructable;
                goto L_1F34A94;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.destructable;
            L_1F34A94:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F34AC0;
            if (this.destructable == 0) {
                x0 = t1;
                goto L_1F34AD0;
            }
            x0 = (MEM8(this.destructable + 0x2D) != 0 ? 1 : 0);
            goto L_1F34AC4;
            L_1F34AC0:
            x0 = 0;
            L_1F34AC4:
            return x0;
            L_1F34AD0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F47140 Offset: 0x1F47140
        public DestructableUnit get_Destructable()
        {
            return this.destructable;
        }

        // RVA: 0x1F47148 Offset: 0x1F47148
        public void PlayEjectCargoAudioSource()
        {
            if ((*(0x3B0AD3B) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F47198;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.InstantiateAndGetComponent<AudioSource>()));
            *(0x3B0AD3B) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F47198:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F471A8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F471A8:
            if (*(0x3B067FB) != 0) {
                x22 = 0x3b06000;
                goto L_1F471C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x22 = 0x3b06000;
            L_1F471C8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F471DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F471DC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F472E0;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2A0);
                goto L_1F47204;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2A0);
            L_1F47204:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F472D0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F47228;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F47228:
            if (MEM8(x22 + 0x7FB) != 0) goto L_1F47244;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_1F47244:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F47258;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F47258:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F472E0;
            t2 = Pixelfactor.IP.UnityObjectHelper.InstantiateAndGetComponent<object>(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2A0), 0);
            if (t2 == 0) {
                x0 = t2;
                goto L_1F472E0;
            }
            t3 = UnityEngine.Component.get_transform(t2);
            t4 = UnityEngine.Component.get_transform(this);
            if (t4 == 0) {
                x0 = t4;
                goto L_1F472E0;
            }
            t5 = UnityEngine.Transform.get_position(t4);
            if (t3 == 0) {
                x0 = t5;
                goto L_1F472E0;
            }
            UnityEngine.Transform.set_position(t3, 0);
            UnityEngine.AudioSource.Play(t2); // tail call
            return;
            L_1F472D0:
            return;
            L_1F472E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F472E4 Offset: 0x1F472E4
        public bool IsUnderAttack(float maxTimeSinceLastAttack = 30)
        {
            if (this.engine == 0) {
                x0 = this;
                x1 = maxTimeSinceLastAttack;
                goto L_1F47308;
            }
            if (MEM64(this.engine + 0x590) == 0) {
                x0 = MEM64(this.engine + 0x590);
                x1 = this;
                goto L_1F47308;
            }
            return Pixelfactor.IP.Engine.UnitRecentAttacksLog.IsUnderAttack(MEM64(this.engine + 0x590), this, 0); // tail call
            L_1F47308:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F4730C Offset: 0x1F4730C
        public UnitGasCloud get_UnitGasCloud()
        {
            return this.unitGasCloud;
        }

        // RVA: 0x1F47314 Offset: 0x1F47314
        public void set_UnitGasCloud(UnitGasCloud value)
        {
            this.unitGasCloud = value;
            IL2CPP_WRITE_BARRIER((this + 0x58), value); // tail call
            return;
        }

        // RVA: 0x1F45A20 Offset: 0x1F45A20
        public void ChangeGasCloud(UnitGasCloud newUnitGasCloud)
        {
            if ((*(0x3B0AD3C) & 1) != 0) {
                x1 = newUnitGasCloud;
                x19 = this;
                x20 = newUnitGasCloud;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1F45A5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD3C) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1F45A5C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = (this + 0x58);
                x22 = this.unitGasCloud;
                goto L_1F45A74;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = (this + 0x58);
            x22 = this.unitGasCloud;
            L_1F45A74:
            t1 = UnityEngine.Object.op_Inequality(x22, newUnitGasCloud);
            if ((t1 & 1) == 0) goto L_1F45A98;
            MEM64(x21) = newUnitGasCloud;
            IL2CPP_WRITE_BARRIER(x21, newUnitGasCloud);
            L_1F45A98:
            t2 = Pixelfactor.IP.Engine.Unit.CalculateDetectionRange(this);
            this.detectionRadius = t2;
            return;
        }

        // RVA: 0x1F4287C Offset: 0x1F4287C
        public void UpdateDetectionRadius()
        {
            t1 = Pixelfactor.IP.Engine.Unit.CalculateDetectionRange(this);
            this.detectionRadius = t1;
            return;
        }

        // RVA: 0x1F4731C Offset: 0x1F4731C
        public float CalculateDetectionRange()
        {
            if ((*(0x3B0AD3D) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F4734C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD3D) = 1;
            L_1F4734C:
            if (this.unitClass == 0) goto L_1F473F8;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                f8 = MEM32(this.unitClass + 0xE8);
                x20 = this.unitGasCloud;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F47374;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            f8 = MEM32(this.unitClass + 0xE8);
            x20 = this.unitGasCloud;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F47374:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F4739C;
            if (this.unitGasCloud == 0) {
                x0 = this.unitGasCloud;
                goto L_1F473F8;
            }
            t2 = Pixelfactor.IP.Engine.Core.Units.UnitGasCloud.GetDetectionRangeMultiplier(this.unitGasCloud);
            f8 = (f8 * t2);
            L_1F4739C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.components;
                goto L_1F473B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.components;
            L_1F473B0:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F473E4;
            }
            if (this.components == 0) {
                x0 = this.components;
                goto L_1F473F8;
            }
            return Pixelfactor.IP.Engine.UnitComponentHolder.CalculateDetectionRange(this.components, 0); // tail call
            L_1F473E4:
            return x0;
            L_1F473F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F473FC Offset: 0x1F473FC
        public float GetDetectionRange()
        {
            return this;
        }

        // RVA: 0x1F47404 Offset: 0x1F47404
        public void UpdateGasCloud()
        {
            if ((*(0x3B0AD3E) & 1) != 0) {
                x19 = this;
                goto L_1F47438;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GasClouds.GasCloudHelper));
            *(0x3B0AD3E) = 1;
            L_1F47438:
            t1 = UnityEngine.Component.get_transform(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F474AC;
            }
            UnityEngine.Transform.get_position(t1);
            if (MEM32(typeof(Pixelfactor.IP.Engine.GasClouds.GasCloudHelper) + 0xE0) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                x20 = MEM64(this + 0x20);
                goto L_1F47478;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GasClouds.GasCloudHelper));
            f10 = f2;
            f8 = f0;
            f9 = f1;
            x20 = MEM64(this + 0x20);
            L_1F47478:
            t2 = Pixelfactor.IP.Engine.GasClouds.GasCloudHelper.GetGasCloudAtWorldPosition(x20, 0);
            Pixelfactor.IP.Engine.Unit.ChangeGasCloud(this, t2); // tail call
            return;
            L_1F474AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F42758 Offset: 0x1F42758
        public void SetCollisionColliderEnabled(bool enabled)
        {
            if ((*(0x3B0AD3F) & 1) != 0) {
                x1 = enabled;
                x19 = enabled;
                x20 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F42794;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD3F) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F42794:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = this.CollisionCollider;
                goto L_1F427A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = this.CollisionCollider;
            L_1F427A8:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_1F427E0;
            if (this.CollisionCollider == 0) {
                x0 = this.CollisionCollider;
                goto L_1F427F0;
            }
            UnityEngine.Collider.set_isTrigger(this.CollisionCollider, ((-enabled) & 1)); // tail call
            return;
            L_1F427E0:
            return;
            L_1F427F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F474B0 Offset: 0x1F474B0
        public bool GetCollisionColliderEnabled()
        {
            if (this.CollisionCollider == 0) {
                x0 = this.CollisionCollider;
                goto L_1F474D4;
            }
            t1 = UnityEngine.Collider.get_isTrigger(this.CollisionCollider);
            return ((-t1) & 1);
            L_1F474D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F36D88 Offset: 0x1F36D88
        public string GetShortDesignation()
        {
            if (this.designation != 0) {
                x19 = this;
                goto L_1F36DA0;
            }
            Pixelfactor.IP.Engine.Unit.UpdateDesignation(this);
            L_1F36DA0:
            return this.shortDesignation;
        }

        // RVA: 0x1F47594 Offset: 0x1F47594
        public string GetDesignation()
        {
            if (this.designation != 0) {
                x0 = this.designation;
                goto L_1F475B0;
            }
            Pixelfactor.IP.Engine.Unit.UpdateDesignation(this);
            x0 = this.designation;
            L_1F475B0:
            return x0;
        }

        // RVA: 0x1F474D8 Offset: 0x1F474D8
        private void UpdateDesignation()
        {
            if ((*(0x3B0AD40) & 1) != 0) {
                x19 = this;
                goto L_1F4751C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Core.Units.UnitDesignationBuilder));
            IL2CPP_RUNTIME_CLASS_INIT("Seed was not set" /* string literal */);
            *(0x3B0AD40) = 1;
            L_1F4751C:
            if (((this.Seed >> 31) & 1) == 0) {
                x20 = this.Seed;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.Core.Units.UnitDesignationBuilder));
                goto L_1F47560;
            }
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = &slot("Seed was not set" /* string literal */);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.Core.Units.UnitDesignationBuilder));
                goto L_1F4754C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = &slot("Seed was not set" /* string literal */);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.Core.Units.UnitDesignationBuilder));
            L_1F4754C:
            UnityEngine.Debug.LogWarning(MEM64(x20), this);
            x20 = this.Seed;
            L_1F47560:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = (this + 0x110);
                x21 = (this + 0x108);
                goto L_1F47578;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = (this + 0x110);
            x21 = (this + 0x108);
            L_1F47578:
            Pixelfactor.IP.Engine.Core.Units.UnitDesignationBuilder.CalculateUnitDesignation(x20, x21, x19); // tail call
            return;
        }

        // RVA: 0x1F475B8 Offset: 0x1F475B8
        public bool get_ShowWithOwnershipColours()
        {
            if (this.unitClass == 0) {
                x0 = this;
                goto L_1F475E8;
            }
            return ((MEM32(this.unitClass + 0xE0) == 4 ? 1 : 0) | ((MEM32(this.unitClass + 0xE0) - 1) < 2 ? 1 : 0));
            L_1F475E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F4401C Offset: 0x1F4401C
        public bool get_IsMobile()
        {
            if ((*(0x3B0AD41) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F44048;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD41) = 1;
            L_1F44048:
            if (this.unitClass == 0) goto L_1F440B0;
            if (MEM32(this.unitClass + 0xE0) != 1) goto L_1F44064;
            if (MEM32(this.unitClass + 0xA0) == 0) goto L_1F44074;
            L_1F44064:
            return 0;
            L_1F44074:
            if (this.components == 0) goto L_1F440B0;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = MEM64(this.components + 0x100);
                goto L_1F44098;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = MEM64(this.components + 0x100);
            L_1F44098:
            return UnityEngine.Object.op_Inequality(x19, 0); // tail call
            L_1F440B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F47610 Offset: 0x1F47610
        public override Vector3 get_SectorPosition()
        {
            if ((*(0x3B0AD42) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F4764C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD42) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F4764C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.components;
                goto L_1F47660;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.components;
            L_1F47660:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) != 0) goto L_1F476B0;
            if (this.components == 0) {
                x0 = this.components;
                goto L_1F47730;
            }
            t2 = Pixelfactor.IP.Engine.UnitComponentHolder.get_DockedInHangar(this.components);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t2;
                goto L_1F4769C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t2;
            L_1F4769C:
            t3 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t3 & 1) == 0) goto L_1F476CC;
            L_1F476B0:
            t4 = UnityEngine.Component.get_transform(this);
            if (t4 == 0) {
                x0 = t4;
                goto L_1F47730;
            }
            t5 = UnityEngine.Transform.get_localPosition(t4);
            x0 = t5;
            goto L_1F4771C;
            L_1F476CC:
            t6 = UnityEngine.Component.get_transform(this);
            if (t6 == 0) {
                x0 = t6;
                goto L_1F47730;
            }
            UnityEngine.Transform.get_localPosition(t6);
            if (this.components == 0) {
                x0 = this.components;
                goto L_1F47730;
            }
            t7 = Pixelfactor.IP.Engine.UnitComponentHolder.get_DockUnit(this.components);
            if (t7 == 0) {
                x0 = t7;
                goto L_1F47730;
            }
            t8 = INDIRECT_CALL(MEM64(MEM64(t7) + 0x1B8))(t7, MEM64(MEM64(t7) + 0x1C0), x2, x3, x4, x5, x6, x7);
            x0 = t8;
            L_1F4771C:
            return x0;
            L_1F47730:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F47734 Offset: 0x1F47734
        public override bool get_ShouldZeroPositionY()
        {
            if (this.unitClass == 0) {
                x0 = this;
                goto L_1F47794;
            }
            if (MEM32(this.unitClass + 0xE0) <= 8) {
                x8 = MEM32(this.unitClass + 0xE0);
                goto L_1F4776C;
            }
            if (MEM32(this.unitClass + 0xE0) == 0x10) {
                x0 = 1;
                goto L_1F4778C;
            }
            if (MEM32(this.unitClass + 0xE0) == 0x200) {
                x0 = 1;
                goto L_1F4778C;
            }
            if (MEM32(this.unitClass + 0xE0) != 0x400) goto L_1F47788;
            x0 = 1;
            goto L_1F4778C;
            L_1F4776C:
            if ((x8 - 1) >= 8) goto L_1F47788;
            x0 = ((0x83 >> (x8 - 1)) & 1);
            goto L_1F4778C;
            L_1F47788:
            x0 = 0;
            L_1F4778C:
            return x0;
            L_1F47794:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F47798 Offset: 0x1F47798
        public override float get_ObjectRadius()
        {
            return this;
        }

        // RVA: 0x1F477A0 Offset: 0x1F477A0
        public override bool ShouldTreatAtStatic()
        {
            if (this.unitClass == 0) {
                x0 = this;
                goto L_1F477D0;
            }
            if (MEM32(this.unitClass + 0xE0) != 1) goto L_1F477C4;
            return Pixelfactor.IP.Engine.SectorObject.ShouldTreatAtStatic(this); // tail call
            L_1F477C4:
            return 1;
            L_1F477D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F477D4 Offset: 0x1F477D4
        public float get_CombatRating()
        {
            if ((*(0x3B0AD43) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F47808;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD43) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F47808:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.components;
                goto L_1F4781C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.components;
            L_1F4781C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1F47848;
            }
            if (this.components == 0) {
                x0 = this.components;
                goto L_1F47858;
            }
            return Pixelfactor.IP.Engine.UnitComponentHolder.get_CombatRating(this.components); // tail call
            L_1F47848:
            return x0;
            L_1F47858:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F44C4C Offset: 0x1F44C4C
        public void OnMoved()
        {
            if ((*(0x3B0AD44) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F44C80;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD44) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F44C80:
            Pixelfactor.IP.Engine.Unit.UpdateGasCloudIfNecessary(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.components;
                goto L_1F44C9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.components;
            L_1F44C9C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F44CF8;
            if (*(0x3B0666F) != 0) {
                x0 = t1;
                x19 = this.components;
                goto L_1F44CD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            x19 = this.components;
            L_1F44CD4:
            if (x19 == 0) goto L_1F44D04;
            MEM64(x19 + 0x2C) = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            MEM32(x19 + 0x34) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            L_1F44CF8:
            return;
            L_1F44D04:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F4785C Offset: 0x1F4785C
        public void UpdateGasCloudIfNecessary()
        {
            if (this.unitClass == 0) {
                x0 = this;
                goto L_1F478C4;
            }
            if (MEM32(this.unitClass + 0xE0) > 4) {
                x8 = MEM32(this.unitClass + 0xE0);
                goto L_1F47890;
            }
            if (MEM32(this.unitClass + 0xE0) > 4) goto L_1F478BC;
            if (((1 << MEM32(this.unitClass + 0xE0)) & 0x16) != 0) goto L_1F478B4;
            goto L_1F478BC;
            L_1F47890:
            if ((x8 - 8) > 0x38) goto L_1F478BC;
            if (((1 << (x8 - 8)) & 0x100) == 0) goto L_1F478BC;
            L_1F478B4:
            Pixelfactor.IP.Engine.Unit.UpdateGasCloud(this); // tail call
            return;
            L_1F478BC:
            return;
            L_1F478C4:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x1F478C8 Offset: 0x1F478C8
        public override Vector3 get_Velocity()
        {
            if ((*(0x3B0AD45) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F478FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD45) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F478FC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.rBody;
                goto L_1F47910;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.rBody;
            L_1F47910:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1F47938;
            }
            if (this.rBody == 0) {
                x0 = this.rBody;
                goto L_1F4797C;
            }
            t2 = UnityEngine.Rigidbody.get_velocity(this.rBody);
            x0 = t2;
            goto L_1F47970;
            L_1F47938:
            if (*(0x3B0666F) != 0) goto L_1F47958;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            L_1F47958:
            L_1F47970:
            return x0;
            L_1F4797C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F47980 Offset: 0x1F47980
        public bool get_CanHaveFaction()
        {
            if (this.unitClass == 0) {
                x0 = this;
                goto L_1F479DC;
            }
            if (MEM32(this.unitClass + 0xE0) <= 4) {
                x8 = MEM32(this.unitClass + 0xE0);
                goto L_1F479B0;
            }
            if (MEM32(this.unitClass + 0xE0) == 0x40) {
                x0 = 1;
                goto L_1F479D4;
            }
            if (MEM32(this.unitClass + 0xE0) == 0x80) {
                x0 = 1;
                goto L_1F479D4;
            }
            goto L_1F479D0;
            L_1F479B0:
            if ((x8 - 1) >= 4) goto L_1F479D0;
            x0 = ((11 >> ((x8 - 1) & 15)) & 1);
            goto L_1F479D4;
            L_1F479D0:
            x0 = 0;
            L_1F479D4:
            return x0;
            L_1F479DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F479E0 Offset: 0x1F479E0
        public CargoTrader get_CargoTrader()
        {
            if ((*(0x3B0AD46) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F47A14;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD46) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F47A14:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.components;
                goto L_1F47A28;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.components;
            L_1F47A28:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = 0;
                goto L_1F47A50;
            }
            if (this.components == 0) {
                x0 = 0;
                goto L_1F47A5C;
            }
            x0 = MEM64(this.components + 0x198);
            L_1F47A50:
            return x0;
            L_1F47A5C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F47A60 Offset: 0x1F47A60
        public string GetClassAndSeriesName(bool shortName = False)
        {
            if ((*(0x3B0AD47) & 1) != 0) {
                x1 = shortName;
                x19 = this;
                x20 = shortName;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F47AA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("+" /* string literal */);
            *(0x3B0AD47) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F47AA8:
            t1 = Pixelfactor.IP.Engine.Unit.GetClassAndSeriesNameInternal(this, (shortName & 1));
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t1;
                x21 = this.components;
                goto L_1F47AD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t1;
            x21 = this.components;
            L_1F47AD0:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1F47B18;
            if (this.components == 0) {
                x0 = t2;
                goto L_1F47B2C;
            }
            if (MEM8(this.components + 0xA0) == 0) goto L_1F47B18;
            return System.String.Concat(x20, "+" /* string literal */); // tail call
            L_1F47B18:
            return x20;
            L_1F47B2C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F47B30 Offset: 0x1F47B30
        private string GetClassAndSeriesNameInternal(bool shortName)
        {
            if ((*(0x3B0AD48) & 1) != 0) {
                x1 = shortName;
                x19 = this;
                x20 = shortName;
                goto L_1F47B70;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("{0}-{1}" /* string literal */);
            *(0x3B0AD48) = 1;
            L_1F47B70:
            t1 = Pixelfactor.IP.Engine.Unit.GetClassName(this, (shortName & 1));
            if (this.unitClass == 0) {
                x0 = t1;
                goto L_1F47C60;
            }
            if ((MEM32(this.unitClass + 0xE0) - 1) > 1) {
                x19 = t1;
                goto L_1F47C28;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t1;
                x21 = MEM64(this.unitClass + 0xD8);
                goto L_1F47BB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t1;
            x21 = MEM64(this.unitClass + 0xD8);
            L_1F47BB4:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1F47C28;
            t3 = System.String.IsNullOrEmpty(x19);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F47BF8;
            }
            if ((shortName & 1) == 0) {
                x0 = t3;
                goto L_1F47C20;
            }
            if (x21 == 0) {
                x0 = t3;
                goto L_1F47C60;
            }
            t4 = System.String.IsNullOrWhiteSpace(MEM64(x21 + 0x30));
            if ((t4 & 1) != 0) goto L_1F47C24;
            x19 = MEM64(x21 + 0x30);
            goto L_1F47C28;
            L_1F47BF8:
            if ((shortName & 1) == 0) {
                x22 = &slot("{0}-{1}" /* string literal */);
                goto L_1F47C3C;
            }
            if (x21 == 0) goto L_1F47C60;
            t5 = System.String.IsNullOrWhiteSpace(MEM64(x21 + 0x30));
            if ((t5 & 1) != 0) {
                x22 = &slot("{0}-{1}" /* string literal */);
                goto L_1F47C40;
            }
            x22 = &slot("{0}-{1}" /* string literal */);
            goto L_1F47C44;
            L_1F47C20:
            if (x21 == 0) goto L_1F47C60;
            L_1F47C24:
            x19 = MEM64(x21 + 0x28);
            L_1F47C28:
            return x19;
            L_1F47C3C:
            if (x21 == 0) goto L_1F47C60;
            L_1F47C40:
            L_1F47C44:
            return System.String.Format(MEM64(x22), MEM64(x21 + 0x28), x19); // tail call
            L_1F47C60:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F47C64 Offset: 0x1F47C64
        public string GetClassName(bool shortName = False)
        {
            if ((shortName & 1) == 0) {
                x19 = this;
                goto L_1F47C88;
            }
            if (this.unitClass == 0) {
                x0 = this;
                x1 = shortName;
                goto L_1F47CA8;
            }
            t1 = System.String.IsNullOrEmpty(MEM64(this.unitClass + 0x78));
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1F47C90;
            }
            L_1F47C88:
            x8 = (this + 0x28);
            goto L_1F47C9C;
            L_1F47C90:
            if (this.unitClass == 0) goto L_1F47CA8;
            x8 = (this.unitClass + 0x78);
            L_1F47C9C:
            return MEM64(x8);
            L_1F47CA8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F47CAC Offset: 0x1F47CAC
        public void TryPlayCargoDoorAudio()
        {
            if ((*(0x3B0AD49) & 1) != 0) {
                x19 = this;
                goto L_1F47CE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD49) = 1;
            L_1F47CE4:
            if (MEM8(this + 0x18) == 0) goto L_1F47DCC;
            t1 = Pixelfactor.IP.Engine.Unit.GetRootUnit(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F47DD8;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t1;
                x20 = MEM64(t1 + 0x70);
                goto L_1F47D18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t1;
            x20 = MEM64(t1 + 0x70);
            L_1F47D18:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F47DCC;
            if (MEM64(x19 + 0x70) == 0) {
                x0 = t2;
                goto L_1F47DD8;
            }
            if (MEM32(MEM64(x19 + 0x70) + 0x64) >= 0) goto L_1F47DCC;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F47D60;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F47D60:
            if (*(0x3B067FB) != 0) goto L_1F47D80;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F47D80:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F47D94;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F47D94:
            t3 = UnityEngine.Component.get_transform(x19);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F47DD8;
            }
            t4 = UnityEngine.Transform.get_position(t3);
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = t4;
                goto L_1F47DD8;
            }
            Pixelfactor.IP.Engine.EngineASX.PlayCollectCargoAudio(MEM64(MEM64(x0 + 0xB8) + 0x10), 0); // tail call
            return;
            L_1F47DCC:
            return;
            L_1F47DD8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F47DDC Offset: 0x1F47DDC
        public Sprite GetRenderSprite()
        {
            if (this.unitClass == 0) {
                x0 = this.unitClass;
                goto L_1F47DF0;
            }
            return Pixelfactor.IP.Engine.UnitClass.GetRenderSprite(this.unitClass); // tail call
            L_1F47DF0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F47E98 Offset: 0x1F47E98
        public Sprite GetIconSprite()
        {
            if (this.unitClass == 0) {
                x0 = this.unitClass;
                goto L_1F47EAC;
            }
            return Pixelfactor.IP.Engine.UnitClass.GetIconSprite(this.unitClass); // tail call
            L_1F47EAC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F47F54 Offset: 0x1F47F54
        public float GetMaxHealth()
        {
            if ((*(0x3B0AD4A) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F47F80;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD4A) = 1;
            L_1F47F80:
            if (this.unitClass == 0) goto L_1F47FF8;
            if (MEM32(this.unitClass + 0xE0) != 4) goto L_1F47FA8;
            if (this.CargoComponent == 0) {
                x0 = this.CargoComponent;
                goto L_1F47FF8;
            }
            return Pixelfactor.IP.Engine.Cargo.GetHealthBasedOnVolume(this.CargoComponent); // tail call
            L_1F47FA8:
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.destructable;
                goto L_1F47FC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.destructable;
            L_1F47FC4:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1F47FE8;
            }
            if (this.destructable == 0) {
                x0 = t1;
                goto L_1F47FF8;
            }
            x0 = t1;
            goto L_1F47FEC;
            L_1F47FE8:
            L_1F47FEC:
            return x0;
            L_1F47FF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F47FFC Offset: 0x1F47FFC
        public void .ctor()
        {
            this.Mass = 0x3f800000;
            this.LastTimeEnteredWormhole = -0x3d380000;
            this.internalUnitIndex = f0;
            this.Radius = 0x3f800000;
            this.uniqueId = -1;
            Pixelfactor.IP.Engine.SectorObject.ctor(this); // tail call
            return;
        }
    }
}
