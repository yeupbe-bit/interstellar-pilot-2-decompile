// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.UnitComponents
// TypeDefIndex: 2135
// ============================================================================
namespace Pixelfactor.IP.Engine.UnitComponents
{
    public abstract class ComponentBase : MonoBehaviour
    {
        // ---- Fields ----
        private GameObject activeGameObject; // 0x18
        public bool AutoChargeEnabled; // 0x20
        private ComponentBay bay; // 0x28
        private float energySupply; // 0x30
        private bool hasActiveUnit; // 0x34
        private bool hasInit; // 0x35
        private float healthPoints; // 0x38
        public int RechargePriority; // 0x3C
        private UnitComponentHolder unitComponents; // 0x40
        private bool userPowered; // 0x48

        // ---- Methods ----

        public abstract ComponentClass get_ComponentClass();

        // RVA: 0x212195C Offset: 0x212195C
        public ComponentBay get_Bay()
        {
            return this.bay;
        }

        // RVA: 0x2121964 Offset: 0x2121964
        public void set_Bay(ComponentBay value)
        {
            if ((*(0x3B0BD82) & 1) != 0) {
                x1 = value;
                x19 = this;
                x22 = value;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_21219B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("{0}: bay changed from {1} to {2}" /* string literal */);
            *(0x3B0BD82) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_21219B8:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = (this + 0x28);
                x21 = this.bay;
                goto L_21219D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = (this + 0x28);
            x21 = this.bay;
            L_21219D0:
            t1 = UnityEngine.Object.op_Inequality(x21, value);
            if ((t1 & 1) == 0) goto L_2121B48;
            MEM64(x20) = value;
            IL2CPP_WRITE_BARRIER(x20, value);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(x20);
                goto L_2121A08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(x20);
            L_2121A08:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_2121A54;
            if (x21 == 0) {
                x0 = t2;
                goto L_2121B58;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = MEM64(x21 + 0x38);
                goto L_2121A34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = MEM64(x21 + 0x38);
            L_2121A34:
            t3 = UnityEngine.Object.op_Equality(x22, this);
            if ((t3 & 1) == 0) goto L_2121A54;
            Pixelfactor.IP.Engine.UnitComponents.ComponentBay.set_InstalledComponent(x21, 0);
            L_2121A54:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = MEM64(x20);
                goto L_2121A68;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = MEM64(x20);
            L_2121A68:
            t4 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t4 & 1) == 0) goto L_2121A8C;
            if (MEM64(x20) == 0) {
                x0 = MEM64(x20);
                goto L_2121B58;
            }
            Pixelfactor.IP.Engine.UnitComponents.ComponentBay.set_InstalledComponent(MEM64(x20), this);
            L_2121A8C:
            if (MEM32(typeof(Pixelfactor.IP.LogWrapper) + 0xE0) != 0) {
                x22 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_2121AA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.LogWrapper));
            x22 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_2121AA4:
            t5 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t5 & 1) == 0) goto L_2121AFC;
            t6 = System.String.Format("{0}: bay changed from {1} to {2}" /* string literal */, this, x21, this.bay);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = t6;
                goto L_2121AE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = t6;
            L_2121AE8:
            Pixelfactor.IP.LogWrapper.Log(x21, this, 3);
            L_2121AFC:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(x20);
                goto L_2121B10;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(x20);
            L_2121B10:
            t7 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t7 & 1) == 0) goto L_2121B34;
            if (MEM64(x20) == 0) {
                x0 = t7;
                x1 = 0;
                goto L_2121B58;
            }
            L_2121B34:
            Pixelfactor.IP.Engine.UnitComponents.ComponentBase.set_UnitComponents(this, MEM64(MEM64(x20) + 0x48)); // tail call
            return;
            L_2121B48:
            return;
            L_2121B58:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2120854 Offset: 0x2120854
        public Unit get_Unit()
        {
            if ((*(0x3B0BD83) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_2120888;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BD83) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_2120888:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.unitComponents;
                goto L_212089C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.unitComponents;
            L_212089C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = 0;
                goto L_21208C4;
            }
            if (this.unitComponents == 0) {
                x0 = 0;
                goto L_21208D0;
            }
            x0 = MEM64(this.unitComponents + 0x188);
            L_21208C4:
            return x0;
            L_21208D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2122144 Offset: 0x2122144
        public UnitComponentHolder get_UnitComponents()
        {
            return this.unitComponents;
        }

        // RVA: 0x2121D14 Offset: 0x2121D14
        private void set_UnitComponents(UnitComponentHolder value)
        {
            if ((*(0x3B0BD84) & 1) != 0) {
                x1 = value;
                x19 = this;
                x22 = value;
                x26 = &slot(typeof(UnityEngine.Object));
                goto L_2121D88;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("{0}: unit changed from {1} to {2}" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("{0}: Changing unit from {1} to {2}" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("NULL" /* string literal */);
            *(0x3B0BD84) = 1;
            x26 = &slot(typeof(UnityEngine.Object));
            L_2121D88:
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x20 = this.unitComponents;
                x21 = (this + 0x40);
                goto L_2121DA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x20 = this.unitComponents;
            x21 = (this + 0x40);
            L_2121DA0:
            t1 = UnityEngine.Object.op_Inequality(x20, value);
            if ((t1 & 1) == 0) goto L_2122128;
            MEM64(x21) = value;
            IL2CPP_WRITE_BARRIER(x21, value);
            if (MEM32(typeof(Pixelfactor.IP.LogWrapper) + 0xE0) != 0) {
                x20 = MEM64(x21);
                x25 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_2121DE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.LogWrapper));
            x20 = MEM64(x21);
            x25 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_2121DE0:
            t2 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t2 & 1) == 0) goto L_2121ECC;
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x22 = &slot("{0}: Changing unit from {1} to {2}" /* string literal */);
                goto L_2121E04;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x22 = &slot("{0}: Changing unit from {1} to {2}" /* string literal */);
            L_2121E04:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) {
                x22 = MEM64(x22);
                x27 = &slot("NULL" /* string literal */);
                goto L_2121E40;
            }
            if (x20 == 0) {
                x0 = t3;
                goto L_2122140;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x168))(x20, MEM64(MEM64(x20) + 0x170), x2, x3, x4, x5, x6, x7);
            x22 = MEM64(x22);
            x23 = t4;
            x27 = &slot("NULL" /* string literal */);
            goto L_2121E44;
            L_2121E40:
            x23 = MEM64(x27);
            L_2121E44:
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x24 = MEM64(x21);
                goto L_2121E58;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x24 = MEM64(x21);
            L_2121E58:
            t5 = UnityEngine.Object.op_Inequality(x24, 0);
            if ((t5 & 1) == 0) goto L_2121E88;
            if (MEM64(x21) == 0) {
                x0 = MEM64(x21);
                goto L_2122140;
            }
            t6 = INDIRECT_CALL(MEM64(MEM64(MEM64(x21)) + 0x168))(MEM64(x21), MEM64(MEM64(MEM64(x21)) + 0x170), x2, x3, x4, x5, x6, x7);
            x3 = t6;
            goto L_2121E8C;
            L_2121E88:
            x3 = MEM64(x27);
            L_2121E8C:
            t7 = System.String.Format(x22, this, x23, x3);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x22 = t7;
                goto L_2121EB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x22 = t7;
            L_2121EB8:
            Pixelfactor.IP.LogWrapper.Log(x22, this, 3);
            L_2121ECC:
            if (this.hasActiveUnit == 0) goto L_2121EE8;
            t8 = INDIRECT_CALL(MEM64(MEM64(this) + 0x1D8))(this, MEM64(MEM64(this) + 0x1E0), x2, x3, x4, x5, x6, x7);
            this.hasActiveUnit = 0;
            L_2121EE8:
            if (MEM32(MEM64(x26) + 0xE0) != 0) goto L_2121EF8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            L_2121EF8:
            t9 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t9 & 1) == 0) goto L_2121F94;
            if (x20 == 0) {
                x0 = t9;
                goto L_2122140;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.DeregisterComponent(x20, this);
            t10 = INDIRECT_CALL(MEM64(MEM64(this) + 0x208))(this, x20, MEM64(MEM64(this) + 0x210), x3, x4, x5, x6, x7);
            if (MEM64(x20 + 0x188) == 0) {
                x0 = MEM64(x20 + 0x188);
                goto L_2122140;
            }
            t11 = Pixelfactor.IP.Engine.Unit.get_NpcPilot(MEM64(x20 + 0x188));
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x22 = t11;
                goto L_2121F60;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x22 = t11;
            L_2121F60:
            t12 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t12 & 1) == 0) goto L_2121F94;
            if (MEM64(x20 + 0x188) == 0) {
                x0 = MEM64(x20 + 0x188);
                goto L_2122140;
            }
            t13 = Pixelfactor.IP.Engine.Unit.get_NpcPilot(MEM64(x20 + 0x188));
            if (t13 == 0) {
                x0 = t13;
                goto L_2122140;
            }
            Pixelfactor.IP.Engine.NpcPilot.NotifyComponentRemoved(t13, this);
            L_2121F94:
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x22 = MEM64(x21);
                goto L_2121FA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x22 = MEM64(x21);
            L_2121FA8:
            t14 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t14 & 1) == 0) goto L_21220AC;
            if (MEM64(x21) == 0) {
                x0 = MEM64(x21);
                goto L_2122140;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.RegisterComponent(MEM64(x21), this);
            t15 = INDIRECT_CALL(MEM64(MEM64(this) + 0x1F8))(this, this.unitComponents, MEM64(MEM64(this) + 0x200), x3, x4, x5, x6, x7);
            t16 = INDIRECT_CALL(MEM64(MEM64(this) + 0x1A8))(this, MEM64(MEM64(this) + 0x1B0), x2, x3, x4, x5, x6, x7);
            if ((t16 & 1) == 0) {
                x0 = t16;
                x8 = this.unitComponents;
                goto L_212200C;
            }
            if (this.unitComponents == 0) {
                x0 = t16;
                goto L_2122140;
            }
            MEM8(this.unitComponents + 0x1B0) = 1;
            x8 = this.unitComponents;
            goto L_2122010;
            L_212200C:
            if (x8 == 0) goto L_2122140;
            L_2122010:
            if (MEM64(x8 + 0x188) == 0) {
                x0 = MEM64(x8 + 0x188);
                goto L_2122140;
            }
            t17 = Pixelfactor.IP.Engine.Unit.get_NpcPilot(MEM64(x8 + 0x188));
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x22 = t17;
                goto L_2122038;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x22 = t17;
            L_2122038:
            t18 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t18 & 1) == 0) {
                x0 = t18;
                goto L_2122074;
            }
            if (MEM64(x21) == 0) {
                x0 = t18;
                goto L_2122140;
            }
            if (MEM64(MEM64(x21) + 0x188) == 0) {
                x0 = MEM64(MEM64(x21) + 0x188);
                goto L_2122140;
            }
            t19 = Pixelfactor.IP.Engine.Unit.get_NpcPilot(MEM64(MEM64(x21) + 0x188));
            if (t19 == 0) {
                x0 = t19;
                goto L_2122140;
            }
            Pixelfactor.IP.Engine.NpcPilot.NotifyComponentAdded(t19, this);
            L_2122074:
            if (MEM64(x21) == 0) goto L_2122140;
            if (MEM64(MEM64(x21) + 0x188) == 0) goto L_2122140;
            if (MEM8(MEM64(MEM64(x21) + 0x188) + 0xB1) == 0) goto L_21220AC;
            if (this.hasActiveUnit != 0) goto L_21220AC;
            t20 = INDIRECT_CALL(MEM64(MEM64(this) + 0x1C8))(this, MEM64(MEM64(this) + 0x1D0), x2, x3, x4, x5, x6, x7);
            this.hasActiveUnit = 1;
            L_21220AC:
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_21220BC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_21220BC:
            t21 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t21 & 1) == 0) goto L_2122128;
            t22 = System.String.Format("{0}: unit changed from {1} to {2}" /* string literal */, this, x20, this.unitComponents);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x20 = t22;
                goto L_2122100;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x20 = t22;
            L_2122100:
            Pixelfactor.IP.LogWrapper.Log(x20, this, 3); // tail call
            return;
            L_2122128:
            return;
            L_2122140:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21221A0 Offset: 0x21221A0
        public void RestoreHealth()
        {
        }

        // RVA: 0x21221F8 Offset: 0x21221F8
        public float get_EnergySupply()
        {
            return this;
        }

        // RVA: 0x2122200 Offset: 0x2122200
        public void set_EnergySupply(float value)
        {
            this.energySupply = (f0 >= 0 ? min(f0, ?) : 0);
            return;
        }

        // RVA: 0x212221C Offset: 0x212221C
        public float get_HealthPoints()
        {
            return this;
        }

        // RVA: 0x2122224 Offset: 0x2122224
        public void set_HealthPoints(float value)
        {
            t1 = INDIRECT_CALL(MEM64(MEM64(this) + 0x178))(this, MEM64(MEM64(this) + 0x180), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t1;
                goto L_212226C;
            }
            this.healthPoints = (f0 >= 0 ? (MEM32(t1 + 0x68) < 0 ? MEM32(t1 + 0x68) : f0) : 0);
            return;
            L_212226C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2122270 Offset: 0x2122270
        public GameObject get_ActiveGameObject()
        {
            return this.activeGameObject;
        }

        // RVA: 0x2120FA4 Offset: 0x2120FA4
        public EngineASX get_Engine()
        {
            if (this.unitComponents == 0) {
                x0 = this;
                goto L_2120FBC;
            }
            return MEM64(this.unitComponents + 0xF8);
            L_2120FBC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2122278 Offset: 0x2122278
        public bool get_IsDamaged()
        {
            t1 = INDIRECT_CALL(MEM64(MEM64(this) + 0x178))(this, MEM64(MEM64(this) + 0x180), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t1;
                goto L_21222AC;
            }
            return (this.healthPoints < 0 ? 1 : 0);
            L_21222AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21222B0 Offset: 0x21222B0
        public float get_NormalizedDamage()
        {
            t1 = INDIRECT_CALL(MEM64(MEM64(this) + 0x178))(this, MEM64(MEM64(this) + 0x180), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t1;
                goto L_21222E8;
            }
            return t1;
            L_21222E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2122320 Offset: 0x2122320
        public Faction get_Faction()
        {
            if ((*(0x3B0BD85) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_2122354;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BD85) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_2122354:
            t1 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_Unit(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = t1;
                goto L_2122374;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = t1;
            L_2122374:
            t2 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t2 & 1) == 0) {
                x0 = 0;
                goto L_2122398;
            }
            if (x19 == 0) {
                x0 = 0;
                goto L_21223A4;
            }
            x0 = MEM64(x19 + 0xA8);
            L_2122398:
            return x0;
            L_21223A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21223A8 Offset: 0x21223A8
        public bool get_UserPowered()
        {
            return this.userPowered;
        }

        // RVA: 0x2115AA0 Offset: 0x2115AA0
        public void set_UserPowered(bool value)
        {
            if (this.userPowered != (value & 1)) {
                x0 = this;
                x8 = (value & 1);
                goto L_2115AB4;
            }
            return;
            L_2115AB4:
            this.userPowered = x8;
            goto MEM64(MEM64(this) + 0x258); // indirect jump / switch
        }

        // RVA: 0x21223B0 Offset: 0x21223B0
        public bool get_IsPoweredAndEnergySupplied()
        {
            if ((*(0x3B0BD86) & 1) != 0) {
                x19 = this;
                goto L_21223DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BD86) = 1;
            L_21223DC:
            if (this.userPowered == 0) goto L_2122428;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.unitComponents;
                goto L_2122400;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.unitComponents;
            L_2122400:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2122428;
            if (this.unitComponents == 0) {
                x0 = this.unitComponents;
                goto L_2122448;
            }
            t2 = Pixelfactor.IP.Engine.UnitComponentHolder.get_IsUnderConstructionOrDismantling(this.unitComponents);
            if ((t2 & 1) == 0) goto L_2122438;
            L_2122428:
            x0 = 0;
            L_212242C:
            return x0;
            L_2122438:
            x0 = (this.energySupply > 0 ? 1 : 0);
            goto L_212242C;
            L_2122448:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x212244C Offset: 0x212244C
        public void Init(ComponentBay componentBay)
        {
            if ((*(0x3B0BD87) & 1) != 0) {
                x19 = this;
                x20 = componentBay;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_21224A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("{0}: Trying to init component but haven't set a ComponentClass" /* string literal */);
            *(0x3B0BD87) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_21224A0:
            t1 = INDIRECT_CALL(MEM64(MEM64(this) + 0x178))(this, MEM64(MEM64(this) + 0x180), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = t1;
                goto L_21224C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = t1;
            L_21224C8:
            t2 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t2 & 1) == 0) goto L_2122530;
            t3 = System.String.Format("{0}: Trying to init component but haven't set a ComponentClass" /* string literal */, this);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = t3;
                goto L_2122514;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = t3;
            L_2122514:
            UnityEngine.Debug.LogError(x20, this); // tail call
            return;
            L_2122530:
            if (this.hasInit != 0) goto L_2122548;
            t4 = INDIRECT_CALL(MEM64(MEM64(this) + 0x1B8))(this, MEM64(MEM64(this) + 0x1C0), x2, x3, x4, x5, x6, x7);
            L_2122548:
            Pixelfactor.IP.Engine.UnitComponents.ComponentBase.set_Bay(this, x20); // tail call
            return;
        }

        // RVA: 0x2122174 Offset: 0x2122174
        public void OnUnitActive()
        {
            if (this.hasActiveUnit != 0) goto L_2122198;
            t1 = INDIRECT_CALL(MEM64(MEM64(this) + 0x1C8))(this, MEM64(MEM64(this) + 0x1D0), x2, x3, x4, x5, x6, x7);
            this.hasActiveUnit = 1;
            L_2122198:
            return;
        }

        // RVA: 0x212214C Offset: 0x212214C
        public void OnUnitInactive()
        {
            if (this.hasActiveUnit == 0) goto L_212216C;
            t1 = INDIRECT_CALL(MEM64(MEM64(this) + 0x1D8))(this, MEM64(MEM64(this) + 0x1E0), x2, x3, x4, x5, x6, x7);
            this.hasActiveUnit = 0;
            L_212216C:
            return;
        }

        // RVA: 0x2115AC8 Offset: 0x2115AC8
        public void RechargeFull()
        {
            goto MEM64(MEM64(this) + 0x218); // indirect jump / switch
        }

        // RVA: 0x2122560 Offset: 0x2122560
        public void RemoveCharge()
        {
            goto MEM64(MEM64(this) + 0x228); // indirect jump / switch
        }

        // RVA: 0x2122570 Offset: 0x2122570
        public void RechargeTick(float elapsedTime)
        {
            goto MEM64(MEM64(this) + 0x238); // indirect jump / switch
        }

        // RVA: 0x2122580 Offset: 0x2122580
        protected virtual void tick(float elapsedTime)
        {
            return;
        }

        // RVA: 0x2122584 Offset: 0x2122584
        public int CalculateMoneyValue()
        {
            t1 = INDIRECT_CALL(MEM64(MEM64(this) + 0x178))(this, MEM64(MEM64(this) + 0x180), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t1;
                goto L_21225D8;
            }
            if (((MEM32(t1 + 0x34) >> 31) & 1) == 0) {
                x19 = this;
                x20 = MEM32(t1 + 0x34);
                goto L_21225B8;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(t1) + 0x198))(t1, MEM64(MEM64(t1) + 0x1A0), x2, x3, x4, x5, x6, x7);
            x20 = t2;
            L_21225B8:
            t3 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_RepairCost(this);
            return Pixelfactor.IP.Engine.ComponentTradeHelper.AdjustComponentPrice(((x20 - t3) & ~ (x20 - t3))); // tail call
            L_21225D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21225DC Offset: 0x21225DC
        public int get_RepairCost()
        {
            t1 = INDIRECT_CALL(MEM64(MEM64(this) + 0x178))(this, MEM64(MEM64(this) + 0x180), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t1;
                goto L_2122734;
            }
            t2 = Pixelfactor.IP.Engine.UnitComponents.ComponentClass.GetActualCost(t1);
            t3 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_NormalizedDamage(this);
            if (this.unitComponents == 0) goto L_2122734;
            if (MEM64(this.unitComponents + 0xF8) == 0) {
                x0 = MEM64(this.unitComponents + 0xF8);
                goto L_2122734;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(this.unitComponents + 0xF8));
            if (t4 == 0) {
                x0 = t4;
                goto L_2122734;
            }
            t5 = INDIRECT_CALL(MEM64(MEM64(this) + 0x178))(this, MEM64(MEM64(this) + 0x180), x2, x3, x4, x5, x6, x7);
            if (t5 == 0) {
                x0 = t5;
                goto L_2122734;
            }
            if (*(0x3B06C10) != 0) {
                f10 = MEM32(t5 + 0x80);
                f8 = ((t3 * (float)(t2)) * MEM32(t4 + 0x2E0));
                goto L_212267C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06C10) = 1;
            f10 = MEM32(t5 + 0x80);
            f8 = ((t3 * (float)(t2)) * MEM32(t4 + 0x2E0));
            L_212267C:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f9 = (f8 * f10);
                x0 = typeof(System.Math);
                goto L_2122698;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f9 = (f8 * f10);
            L_2122698:
            modf((sp + 8));
            if (f9 >= 0) {
                f8 = ((int)(f9));
                goto L_21226C8;
            }
            if (f0 != ?) {
                f1 = ?;
                f8 = ((int)(f9));
                goto L_21226F0;
            }
            f0 = local_8;
            f1 = ?;
            goto L_21226DC;
            L_21226C8:
            if (f0 != ?) {
                f1 = ?;
                goto L_21226FC;
            }
            f0 = local_8;
            f1 = ?;
            L_21226DC:
            f0 = ((((int)(f0)) & 1) == 0 ? f0 : (f0 + f1));
            goto L_2122704;
            L_21226F0:
            f0 = ((int)((f8 + f1)));
            goto L_2122704;
            L_21226FC:
            f0 = ((int)((f8 + f1)));
            L_2122704:
            return (f0 == 0x7ff0000000000000 ? -0x80000000 : ((int)(f0)));
            L_2122734:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2122808 Offset: 0x2122808
        public void ApplyDamage(float hullDamage)
        {
            Pixelfactor.IP.Engine.UnitComponents.ComponentBase.set_HealthPoints(this, hullDamage);
            goto MEM64(MEM64(this) + 0x248); // indirect jump / switch
        }

        // RVA: 0x2122848 Offset: 0x2122848
        public virtual bool CanUseCargoClass(CargoClass c)
        {
            return 0;
        }

        // RVA: 0x2122850 Offset: 0x2122850
        public virtual bool RequiresRecharge()
        {
            return 0;
        }

        // RVA: 0x2122858 Offset: 0x2122858
        protected virtual void init()
        {
            Pixelfactor.IP.Engine.UnitComponents.ComponentBase.set_HealthNormalized(this, x1);
            t1 = INDIRECT_CALL(MEM64(MEM64(this) + 0x178))(this, MEM64(MEM64(this) + 0x180), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t1;
                goto L_212289C;
            }
            if (MEM64(t1 + 0x48) == 0) {
                x0 = t1;
                goto L_212289C;
            }
            this.hasInit = 1;
            this.AutoChargeEnabled = MEM8(MEM64(t1 + 0x48) + 0x30);
            return;
            L_212289C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21228A0 Offset: 0x21228A0
        protected virtual void onUnitActive()
        {
            if ((*(0x3B0BD88) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_21228F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("{0}: Unit is becoming active but there is already a game object" /* string literal */);
            *(0x3B0BD88) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_21228F0:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = (this + 0x18);
                x21 = this.activeGameObject;
                goto L_2122908;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = (this + 0x18);
            x21 = this.activeGameObject;
            L_2122908:
            t1 = UnityEngine.Object.op_Implicit(x21);
            if ((t1 & 1) == 0) goto L_212297C;
            t2 = System.String.Format("{0}: Unit is becoming active but there is already a game object" /* string literal */, this);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x21 = t2;
                goto L_2122950;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x21 = t2;
            L_2122950:
            UnityEngine.Debug.LogError(x21);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(x20);
                goto L_2122970;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(x20);
            L_2122970:
            UnityEngine.Object.Destroy(x21);
            L_212297C:
            t3 = INDIRECT_CALL(MEM64(MEM64(this) + 0x1E8))(this, MEM64(MEM64(this) + 0x1F0), x2, x3, x4, x5, x6, x7);
            this.activeGameObject = t3;
            IL2CPP_WRITE_BARRIER(x20, t3); // tail call
            return;
        }

        // RVA: 0x21229A8 Offset: 0x21229A8
        protected virtual void onUnitInactive()
        {
            if ((*(0x3B0BD89) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_21229DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BD89) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_21229DC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = (this + 0x18);
                x20 = this.activeGameObject;
                goto L_21229F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = (this + 0x18);
            x20 = this.activeGameObject;
            L_21229F0:
            t1 = UnityEngine.Object.op_Implicit(x20);
            if ((t1 & 1) == 0) goto L_2122A38;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(x19);
                goto L_2122A14;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(x19);
            L_2122A14:
            UnityEngine.Object.Destroy(x20);
            MEM64(x19) = 0;
            IL2CPP_WRITE_BARRIER(x19, 0); // tail call
            return;
            L_2122A38:
            return;
        }

        // RVA: 0x2122A44 Offset: 0x2122A44
        protected virtual GameObject CreateActiveGameObject()
        {
            return 0;
        }

        // RVA: 0x211E7E8 Offset: 0x211E7E8
        protected virtual void onAttachedToUnit(UnitComponentHolder unit)
        {
            return;
        }

        // RVA: 0x211E80C Offset: 0x211E80C
        protected virtual void onDetachedFromUnit(UnitComponentHolder unit)
        {
            return;
        }

        // RVA: 0x211E82C Offset: 0x211E82C
        protected virtual void rechargeFull()
        {
            return;
        }

        // RVA: 0x2122A4C Offset: 0x2122A4C
        protected virtual void removeCharge()
        {
            return;
        }

        // RVA: 0x2122A50 Offset: 0x2122A50
        protected virtual void rechargeTick(float elapsedTime)
        {
            return;
        }

        // RVA: 0x2122A54 Offset: 0x2122A54
        protected virtual void processDamage(float actualDamge)
        {
            return;
        }

        // RVA: 0x2122A58 Offset: 0x2122A58
        protected virtual void OnUserPoweredChanged()
        {
            if ((*(0x3B0BD8A) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_2122A8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BD8A) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_2122A8C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.unitComponents;
                goto L_2122AA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.unitComponents;
            L_2122AA0:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2122AD4;
            if (this.unitComponents == 0) {
                x0 = t1;
                goto L_2122AE0;
            }
            if (MEM64(this.unitComponents + 0x188) == 0) {
                x0 = MEM64(this.unitComponents + 0x188);
                goto L_2122AE0;
            }
            Pixelfactor.IP.Engine.Unit.UpdateDetectionRadius(MEM64(this.unitComponents + 0x188)); // tail call
            return;
            L_2122AD4:
            return;
            L_2122AE0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2122AE4 Offset: 0x2122AE4
        private void OnDestroy()
        {
            if ((*(0x3B0BD8B) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_2122B18;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BD8B) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_2122B18:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.bay;
                goto L_2122B2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.bay;
            L_2122B2C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2122B58;
            if (this.bay == 0) {
                x0 = this.bay;
                goto L_2122B64;
            }
            Pixelfactor.IP.Engine.UnitComponents.ComponentBay.set_InstalledComponent(this.bay, 0); // tail call
            return;
            L_2122B58:
            return;
            L_2122B64:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21222EC Offset: 0x21222EC
        public float get_HealthNormalized()
        {
            t1 = INDIRECT_CALL(MEM64(MEM64(this) + 0x178))(this, MEM64(MEM64(this) + 0x180), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t1;
                goto L_212231C;
            }
            return t1;
            L_212231C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21221A8 Offset: 0x21221A8
        public void set_HealthNormalized(float value)
        {
            t1 = INDIRECT_CALL(MEM64(MEM64(this) + 0x178))(this, MEM64(MEM64(this) + 0x180), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t1;
                goto L_21221F4;
            }
            Pixelfactor.IP.Engine.UnitComponents.ComponentBase.set_HealthPoints(this, x1); // tail call
            return;
            L_21221F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2122B68 Offset: 0x2122B68
        public bool get_CanChangeUserPowered()
        {
            t1 = INDIRECT_CALL(MEM64(MEM64(this) + 0x178))(this, MEM64(MEM64(this) + 0x180), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t1;
                goto L_2122B90;
            }
            if (MEM64(t1 + 0x48) == 0) {
                x0 = t1;
                goto L_2122B90;
            }
            return MEM8(MEM64(t1 + 0x48) + 0x1A);
            L_2122B90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2122BB0 Offset: 0x2122BB0
        public virtual bool ShouldShowFiringArcSprite()
        {
            return 0;
        }

        // RVA: 0x2122BB8 Offset: 0x2122BB8
        public int GetRechargePriority()
        {
            t1 = INDIRECT_CALL(MEM64(MEM64(this) + 0x178))(this, MEM64(MEM64(this) + 0x180), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t1;
                goto L_2122C0C;
            }
            if (MEM64(t1 + 0x48) == 0) {
                x0 = t1;
                goto L_2122C0C;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this) + 0x178))(this, MEM64(MEM64(this) + 0x180), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t2;
                goto L_2122C0C;
            }
            return (MEM32(t2 + 0x18) + (MEM32(MEM64(t1 + 0x48) + 0x3C) * 0x64));
            L_2122C0C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x211E8F4 Offset: 0x211E8F4
        public virtual void OnUpgradedFrom(ComponentBase oldComponent)
        {
            return;
        }

        // RVA: 0x211E918 Offset: 0x211E918
        protected void .ctor()
        {
            this.AutoChargeEnabled = 1;
            this.energySupply = 0x3f800000;
            this.healthPoints = 0x3f800000;
            this.userPowered = 1;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
