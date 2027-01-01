// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.UnitComponents
// TypeDefIndex: 2136
// ============================================================================
namespace Pixelfactor.IP.Engine.UnitComponents
{
    public class ComponentBay : MonoBehaviour
    {
        // ---- Fields ----
        public ComponentBayType BayType; // 0x18
        public ComponentBayUpgrade Upgrade; // 0x20
        private bool hasInit; // 0x28
        public int Id; // 0x2C
        public ComponentClass InitialComponentClass; // 0x30
        private ComponentBase installedComponent; // 0x38
        public ShipHullType MaxClass; // 0x40
        public bool OverrideUnitClassRating; // 0x44
        private UnitComponentHolder unitComponents; // 0x48
        public Vector3 WeaponArc; // 0x50

        // ---- Methods ----

        // RVA: 0x2122C10 Offset: 0x2122C10
        public ComponentClass get_InstalledComponentClass()
        {
            if ((*(0x3B0BD8C) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_2122C44;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BD8C) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_2122C44:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.installedComponent;
                goto L_2122C58;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.installedComponent;
            L_2122C58:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2122C88;
            if (this.installedComponent == 0) {
                x0 = this.installedComponent;
                goto L_2122C98;
            }
            goto MEM64(MEM64(this.installedComponent) + 0x178); // indirect jump / switch
            L_2122C88:
            return 0;
            L_2122C98:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2122C9C Offset: 0x2122C9C
        public ComponentBase get_InstalledComponent()
        {
            return this.installedComponent;
        }

        // RVA: 0x2121B5C Offset: 0x2121B5C
        public void set_InstalledComponent(ComponentBase value)
        {
            if ((*(0x3B0BD8D) & 1) != 0) {
                x1 = value;
                x19 = this;
                x22 = value;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_2121BB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("{0}: InstalledComponent changed from {1} to {2}" /* string literal */);
            *(0x3B0BD8D) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_2121BB0:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.installedComponent;
                x21 = (this + 0x38);
                goto L_2121BC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.installedComponent;
            x21 = (this + 0x38);
            L_2121BC8:
            t1 = UnityEngine.Object.op_Inequality(x20, value);
            if ((t1 & 1) == 0) goto L_2121D00;
            MEM64(x21) = value;
            IL2CPP_WRITE_BARRIER(x21, value);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(x21);
                goto L_2121C00;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(x21);
            L_2121C00:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_2121C4C;
            if (x20 == 0) {
                x0 = t2;
                goto L_2121D10;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = MEM64(x20 + 0x28);
                goto L_2121C2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = MEM64(x20 + 0x28);
            L_2121C2C:
            t3 = UnityEngine.Object.op_Equality(x22, this);
            if ((t3 & 1) == 0) goto L_2121C4C;
            Pixelfactor.IP.Engine.UnitComponents.ComponentBase.set_Bay(x20, 0);
            L_2121C4C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = MEM64(x21);
                goto L_2121C60;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = MEM64(x21);
            L_2121C60:
            t4 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t4 & 1) == 0) goto L_2121C84;
            if (MEM64(x21) == 0) {
                x0 = MEM64(x21);
                goto L_2121D10;
            }
            Pixelfactor.IP.Engine.UnitComponents.ComponentBase.set_Bay(MEM64(x21), this);
            L_2121C84:
            if (MEM32(typeof(Pixelfactor.IP.LogWrapper) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_2121C9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.LogWrapper));
            x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_2121C9C:
            t5 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t5 & 1) == 0) goto L_2121D00;
            t6 = System.String.Format("{0}: InstalledComponent changed from {1} to {2}" /* string literal */, this, x20, this.installedComponent);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t6;
                goto L_2121CE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t6;
            L_2121CE0:
            Pixelfactor.IP.LogWrapper.Log(x20, this, 3); // tail call
            return;
            L_2121D00:
            return;
            L_2121D10:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2122CA4 Offset: 0x2122CA4
        public Unit get_Unit()
        {
            if ((*(0x3B0BD8E) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_2122CD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BD8E) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_2122CD8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.unitComponents;
                goto L_2122CEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.unitComponents;
            L_2122CEC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = 0;
                goto L_2122D14;
            }
            if (this.unitComponents == 0) {
                x0 = 0;
                goto L_2122D20;
            }
            x0 = MEM64(this.unitComponents + 0x188);
            L_2122D14:
            return x0;
            L_2122D20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2122D24 Offset: 0x2122D24
        public UnitComponentHolder get_UnitComponents()
        {
            return this.unitComponents;
        }

        // RVA: 0x2122D2C Offset: 0x2122D2C
        private void set_UnitComponents(UnitComponentHolder value)
        {
            if ((*(0x3B0BD8F) & 1) != 0) {
                x1 = value;
                x19 = this;
                x21 = value;
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_2122D6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BD8F) = 1;
            x24 = &slot(typeof(UnityEngine.Object));
            L_2122D6C:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = (this + 0x48);
                x22 = this.unitComponents;
                goto L_2122D84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = (this + 0x48);
            x22 = this.unitComponents;
            L_2122D84:
            t1 = UnityEngine.Object.op_Inequality(x22, value);
            if ((t1 & 1) == 0) goto L_2122EA0;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = this.unitComponents;
                x23 = this.installedComponent;
                goto L_2122DB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = this.unitComponents;
            x23 = this.installedComponent;
            L_2122DB0:
            t2 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t2 & 1) == 0) goto L_2122DD4;
            if (this.installedComponent == 0) {
                x0 = this.installedComponent;
                goto L_2122EB4;
            }
            Pixelfactor.IP.Engine.UnitComponents.ComponentBase.set_Bay(this.installedComponent, 0);
            L_2122DD4:
            MEM64(x20) = value;
            IL2CPP_WRITE_BARRIER(x20, value);
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_2122DF4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_2122DF4:
            t3 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t3 & 1) == 0) goto L_2122E1C;
            if (x22 == 0) {
                x0 = t3;
                goto L_2122EB4;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.DeregisterComponentBay(x22, this);
            L_2122E1C:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = MEM64(x20);
                goto L_2122E30;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = MEM64(x20);
            L_2122E30:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) goto L_2122EA0;
            if (MEM64(x20) == 0) {
                x0 = MEM64(x20);
                goto L_2122EB4;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.RegisterComponentBay(MEM64(x20), this);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = this.installedComponent;
                goto L_2122E6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = this.installedComponent;
            L_2122E6C:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) goto L_2122EA0;
            if (this.installedComponent == 0) {
                x0 = this.installedComponent;
                goto L_2122EB4;
            }
            Pixelfactor.IP.Engine.UnitComponents.ComponentBase.set_Bay(this.installedComponent, this); // tail call
            return;
            L_2122EA0:
            return;
            L_2122EB4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2122EB8 Offset: 0x2122EB8
        public void Init(UnitComponentHolder unitComponentHolder)
        {
            if ((*(0x3B0BD90) & 1) != 0) {
                x19 = this;
                x20 = unitComponentHolder;
                goto L_2122F10;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("ComponentBay has not been parented to a Unit" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("{0}: BayType has not been set" /* string literal */);
            *(0x3B0BD90) = 1;
            L_2122F10:
            if (this.hasInit != 0) goto L_2123000;
            this.hasInit = 1;
            Pixelfactor.IP.Engine.UnitComponents.ComponentBay.set_UnitComponents(this, unitComponentHolder);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.unitComponents;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_2122F48;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.unitComponents;
            x22 = &slot(typeof(UnityEngine.Object));
            L_2122F48:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) {
                x21 = &slot(typeof(UnityEngine.Debug));
                goto L_2122F8C;
            }
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = &slot("ComponentBay has not been parented to a Unit" /* string literal */);
                x21 = &slot(typeof(UnityEngine.Debug));
                goto L_2122F7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = &slot("ComponentBay has not been parented to a Unit" /* string literal */);
            x21 = &slot(typeof(UnityEngine.Debug));
            L_2122F7C:
            UnityEngine.Debug.LogError(MEM64(x20), this);
            L_2122F8C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.BayType;
                goto L_2122FA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.BayType;
            L_2122FA0:
            t2 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t2 & 1) == 0) goto L_2123000;
            t3 = System.String.Format("{0}: BayType has not been set" /* string literal */, this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t3;
                goto L_2122FE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t3;
            L_2122FE4:
            UnityEngine.Debug.LogWarning(x20, this); // tail call
            return;
            L_2123000:
            return;
        }

        // RVA: 0x2123010 Offset: 0x2123010
        public bool ComponentCanBeInstalled(ComponentBase component, bool ignoreExisting)
        {
            if ((*(0x3B0BD91) & 1) != 0) {
                x0 = this;
                x1 = component;
                x19 = ignoreExisting;
                x2 = ignoreExisting;
                x20 = this;
                x21 = component;
                goto L_2123048;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BD91) = 1;
            L_2123048:
            if (component == 0) goto L_21230D0;
            t1 = INDIRECT_CALL(MEM64(MEM64(component) + 0x178))(component, MEM64(MEM64(component) + 0x180), x2, x3, x4, x5, x6, x7);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = t1;
                goto L_212307C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = t1;
            L_212307C:
            t2 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t2 & 1) == 0) goto L_21230BC;
            t3 = INDIRECT_CALL(MEM64(MEM64(component) + 0x178))(component, MEM64(MEM64(component) + 0x180), x2, x3, x4, x5, x6, x7);
            return Pixelfactor.IP.Engine.UnitComponents.ComponentBay.ComponentCanBeInstalled(this, t3, (ignoreExisting & 1)); // tail call
            L_21230BC:
            return 0;
            L_21230D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21230D4 Offset: 0x21230D4
        public bool ComponentCanBeInstalled(ComponentClass componentClass, bool ignoreExisting)
        {
            if ((*(0x3B0BD92) & 1) != 0) {
                x1 = componentClass;
                x19 = componentClass;
                x2 = ignoreExisting;
                x20 = this;
                x21 = ignoreExisting;
                goto L_212310C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BD92) = 1;
            L_212310C:
            if ((ignoreExisting & 1) != 0) goto L_2123140;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = this.installedComponent;
                goto L_212312C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = this.installedComponent;
            L_212312C:
            t1 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t1 & 1) == 0) goto L_2123174;
            L_2123140:
            t2 = Pixelfactor.IP.Engine.UnitComponents.ComponentBay.IsComponentClassCompatible(this, componentClass);
            if ((t2 & 1) == 0) goto L_2123174;
            if (componentClass == 0) {
                x0 = t2;
                goto L_2123188;
            }
            if (this.unitComponents == 0) {
                x0 = this.unitComponents;
                goto L_2123188;
            }
            return Pixelfactor.IP.Engine.UnitComponentHolder.SupportsAdditionalComponentOfType(this.unitComponents, MEM64(componentClass + 0x48)); // tail call
            L_2123174:
            return 0;
            L_2123188:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21231C8 Offset: 0x21231C8
        public void VerifyComponentClass(ComponentClass componentClass)
        {
            if ((*(0x3B0BD93) & 1) != 0) {
                x1 = componentClass;
                x19 = this;
                x20 = componentClass;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_2123240;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("{0}: ComponentClass \"{1}\" is not the correct rating" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("{0}: Installing component in occupied bay." /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("{0}: Another component of type \"{1}\" is not supported" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("{0}: ComponentClass \"{1}\" is not the correct type." /* string literal */);
            *(0x3B0BD93) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_2123240:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.unitComponents;
                goto L_2123254;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.unitComponents;
            L_2123254:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_212333C;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_2123278;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_2123278:
            t2 = UnityEngine.Object.op_Inequality(componentClass, 0);
            if ((t2 & 1) == 0) goto L_212333C;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.installedComponent;
                goto L_21232A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.installedComponent;
            L_21232A0:
            t3 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t3 & 1) == 0) {
                x22 = &slot(typeof(UnityEngine.Debug));
                goto L_212334C;
            }
            t4 = Pixelfactor.IP.Engine.UnitComponents.ComponentBay.IsComponentCorrectType(this, componentClass);
            if ((t4 & 1) == 0) {
                x22 = &slot(typeof(UnityEngine.Debug));
                goto L_2123368;
            }
            t5 = Pixelfactor.IP.Engine.UnitComponents.ComponentBay.IsComponentCorrectRating(this, componentClass);
            if ((t5 & 1) != 0) {
                x0 = t5;
                x22 = &slot(typeof(UnityEngine.Debug));
                goto L_2123320;
            }
            t6 = System.String.Format("{0}: ComponentClass \"{1}\" is not the correct rating" /* string literal */, this, componentClass);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x21 = t6;
                x22 = &slot(typeof(UnityEngine.Debug));
                goto L_2123310;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x21 = t6;
            x22 = &slot(typeof(UnityEngine.Debug));
            L_2123310:
            UnityEngine.Debug.LogWarning(x21, this);
            L_2123320:
            if (componentClass == 0) goto L_21233CC;
            if (this.unitComponents == 0) {
                x0 = this.unitComponents;
                goto L_21233CC;
            }
            t7 = Pixelfactor.IP.Engine.UnitComponentHolder.SupportsAdditionalComponentOfType(this.unitComponents, MEM64(componentClass + 0x48));
            if ((t7 & 1) == 0) goto L_212337C;
            L_212333C:
            return;
            L_212334C:
            t8 = System.String.Format("{0}: Installing component in occupied bay." /* string literal */, this);
            x0 = t8;
            goto L_2123398;
            L_2123368:
            x1 = this;
            x2 = componentClass;
            x8 = &slot("{0}: ComponentClass \"{1}\" is not the correct type." /* string literal */);
            goto L_212338C;
            L_212337C:
            x2 = MEM64(componentClass + 0x48);
            x8 = &slot("{0}: Another component of type \"{1}\" is not supported" /* string literal */);
            L_212338C:
            t9 = System.String.Format(MEM64(x8), this, x2);
            x0 = t9;
            L_2123398:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = x0;
                goto L_21233B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = x0;
            L_21233B0:
            UnityEngine.Debug.LogWarning(x20, this); // tail call
            return;
            L_21233CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21158D4 Offset: 0x21158D4
        public ComponentBase InstallComponent(ComponentClass componentClass)
        {
            if ((*(0x3B0BD94) & 1) != 0) {
                x19 = this;
                x21 = componentClass;
                goto L_2115914;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.GetComponent<ComponentBase>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.GameObject));
            *(0x3B0BD94) = 1;
            L_2115914:
            Pixelfactor.IP.Engine.UnitComponents.ComponentBay.DestroyInstalledComponent(this, 0);
            if (componentClass == 0) goto L_2115A9C;
            t1 = INDIRECT_CALL(MEM64(MEM64(componentClass) + 0x178))(componentClass, MEM64(MEM64(componentClass) + 0x180), x2, x3, x4, x5, x6, x7);
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.GameObject));
            if (x0 == 0) goto L_2115A9C;
            UnityEngine.GameObject.ctor(x0, t1);
            t2 = INDIRECT_CALL(MEM64(MEM64(componentClass) + 0x188))(componentClass, x0, MEM64(MEM64(componentClass) + 0x190), x3, x4, x5, x6, x7);
            t3 = UnityEngine.GameObject.get_transform(x0);
            t4 = UnityEngine.Component.get_gameObject(this);
            if (t4 == 0) {
                x0 = t4;
                goto L_2115A9C;
            }
            t5 = UnityEngine.GameObject.get_transform(t4);
            if (t3 == 0) {
                x0 = t5;
                goto L_2115A9C;
            }
            UnityEngine.Transform.SetParent(t3, t5);
            t6 = UnityEngine.GameObject.GetComponent<object>(x0);
            t7 = UnityEngine.GameObject.get_transform(x0);
            if (*(0x3B0666F) != 0) {
                x0 = t7;
                x20 = x0;
                x21 = t6;
                x22 = t7;
                goto L_21159F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            x20 = x0;
            x21 = t6;
            x22 = t7;
            L_21159F8:
            if (x22 == 0) goto L_2115A9C;
            UnityEngine.Transform.set_localPosition(x22, 0);
            t8 = UnityEngine.GameObject.get_transform(x20);
            if (*(0x3B06670) != 0) {
                x0 = t8;
                x20 = t8;
                goto L_2115A50;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Quaternion));
            *(0x3B06670) = 1;
            x20 = t8;
            L_2115A50:
            if (x20 == 0) goto L_2115A9C;
            UnityEngine.Transform.set_localRotation(x20, 0);
            if (x21 == 0) goto L_2115A9C;
            Pixelfactor.IP.Engine.UnitComponents.ComponentBase.Init(x21, this);
            return x21;
            L_2115A9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21234B4 Offset: 0x21234B4
        public void InstallInitialComponent()
        {
            if ((*(0x3B0BD95) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_21234E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BD95) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_21234E8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.InitialComponentClass;
                goto L_21234FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.InitialComponentClass;
            L_21234FC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2123524;
            return Pixelfactor.IP.Engine.UnitComponents.ComponentBay.InstallComponent(this, this.InitialComponentClass); // tail call
            L_2123524:
            return;
        }

        // RVA: 0x212318C Offset: 0x212318C
        public bool IsComponentClassCompatible(ComponentClass componentClass)
        {
            t1 = Pixelfactor.IP.Engine.UnitComponents.ComponentBay.get_Unit(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_21231C4;
            }
            if (MEM64(t1 + 0xE0) == 0) {
                x0 = t1;
                goto L_21231C4;
            }
            return Pixelfactor.IP.Engine.UnitComponents.ComponentBay.IsComponentClassCompatible(this, componentClass, MEM32(MEM64(t1 + 0xE0) + 0x9C)); // tail call
            L_21231C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2119D7C Offset: 0x2119D7C
        public bool IsComponentClassCompatible(ComponentClass componentClass, ShipHullType unitHullType)
        {
            t1 = Pixelfactor.IP.Engine.UnitComponents.ComponentBay.IsComponentCorrectType(this, componentClass);
            if ((t1 & 1) == 0) goto L_2119DC4;
            if (componentClass == 0) {
                x0 = t1;
                goto L_2119DD4;
            }
            if (this.OverrideUnitClassRating == 0) {
                x0 = t1;
                x19 = unitHullType;
                x8 = MEM32(componentClass + 0x6C);
                x9 = MEM32(componentClass + 0x70);
                goto L_2119DAC;
            }
            x0 = t1;
            x19 = this.MaxClass;
            x8 = MEM32(componentClass + 0x6C);
            x9 = MEM32(componentClass + 0x70);
            L_2119DAC:
            x0 = ((x19 <= x8 ? 1 : 0) & (x19 >= x9 ? 1 : 0));
            goto L_2119DC8;
            L_2119DC4:
            x0 = 0;
            L_2119DC8:
            return x0;
            L_2119DD4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21233D0 Offset: 0x21233D0
        public bool IsComponentCorrectType(ComponentClass componentClass)
        {
            if ((*(0x3B0BD96) & 1) != 0) {
                x0 = this;
                x1 = componentClass;
                x19 = componentClass;
                x20 = this;
                goto L_2123400;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BD96) = 1;
            L_2123400:
            if (componentClass == 0) goto L_212343C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = MEM64(componentClass + 0x38);
                x20 = this.BayType;
                goto L_2123424;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = MEM64(componentClass + 0x38);
            x20 = this.BayType;
            L_2123424:
            return UnityEngine.Object.op_Equality(x19, x20); // tail call
            L_212343C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2123440 Offset: 0x2123440
        public bool IsComponentCorrectRating(ComponentClass componentClass)
        {
            t1 = Pixelfactor.IP.Engine.UnitComponents.ComponentBay.get_Unit(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_21234A4;
            }
            if (MEM64(t1 + 0xE0) == 0) {
                x0 = t1;
                goto L_21234A4;
            }
            if (componentClass == 0) {
                x0 = t1;
                goto L_21234A4;
            }
            return ((MEM32((this.OverrideUnitClassRating == 0 ? (MEM64(t1 + 0xE0) + 0x9c) : (this + 0x40))) <= MEM32(componentClass + 0x6C) ? 1 : 0) & (MEM32((this.OverrideUnitClassRating == 0 ? (MEM64(t1 + 0xE0) + 0x9c) : (this + 0x40))) >= MEM32(componentClass + 0x70) ? 1 : 0));
            L_21234A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2123530 Offset: 0x2123530
        public bool IsComponentCorrectRating(ComponentClass componentClass, ShipHullType unitHullType)
        {
            if (componentClass == 0) {
                x0 = this;
                x1 = componentClass;
                x2 = unitHullType;
                goto L_2123564;
            }
            if (this.OverrideUnitClassRating == 0) {
                x8 = MEM32(componentClass + 0x6C);
                x9 = MEM32(componentClass + 0x70);
                goto L_2123548;
            }
            x2 = this.MaxClass;
            x8 = MEM32(componentClass + 0x6C);
            x9 = MEM32(componentClass + 0x70);
            L_2123548:
            return ((x2 <= x8 ? 1 : 0) & (x2 >= x9 ? 1 : 0));
            L_2123564:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2123568 Offset: 0x2123568
        public ShipHullType GetCompatibleHullType(ShipHullType installedHullType)
        {
            if (this.OverrideUnitClassRating == 0) {
                x0 = installedHullType;
                goto L_212357C;
            }
            x0 = this.MaxClass;
            L_212357C:
            return x0;
        }

        // RVA: 0x2115E4C Offset: 0x2115E4C
        public void DestroyInstalledComponent(bool immediate = False)
        {
            if ((*(0x3B0BD97) & 1) != 0) {
                x1 = immediate;
                x19 = this;
                x20 = immediate;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_2115E88;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BD97) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_2115E88:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.installedComponent;
                goto L_2115E9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.installedComponent;
            L_2115E9C:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_2115EEC;
            if (this.installedComponent == 0) {
                x0 = this.installedComponent;
                goto L_2115F18;
            }
            t2 = UnityEngine.Component.get_gameObject(this.installedComponent);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = t2;
                goto L_2115ED8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = t2;
            L_2115ED8:
            if ((immediate & 1) == 0) {
                x0 = x21;
                x1 = 0;
                goto L_2115EFC;
            }
            UnityEngine.Object.DestroyImmediate(x21);
            goto L_2115F00;
            L_2115EEC:
            return;
            L_2115EFC:
            UnityEngine.Object.Destroy(x0);
            L_2115F00:
            Pixelfactor.IP.Engine.UnitComponents.ComponentBay.set_InstalledComponent(this, 0); // tail call
            return;
            L_2115F18:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2123580 Offset: 0x2123580
        private void OnDestroy()
        {
            Pixelfactor.IP.Engine.UnitComponents.ComponentBay.set_UnitComponents(this, 0); // tail call
            return;
        }

        // RVA: 0x2123588 Offset: 0x2123588
        public string GetFriendlyName()
        {
            if (this.BayType == 0) {
                x0 = this;
                goto L_21235B4;
            }
            if (MEM8(this.BayType + 0x1C) == 0) {
                x8 = this.BayType;
                goto L_21235A8;
            }
            return UnityEngine.Object.get_name(this); // tail call
            L_21235A8:
            return MEM64(x8 + 0x28);
            L_21235B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21235B8 Offset: 0x21235B8
        public string GetFriendlyNameAndIfModded()
        {
            if ((*(0x3B0BD98) & 1) != 0) {
                x19 = this;
                goto L_21235E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT("+" /* string literal */);
            *(0x3B0BD98) = 1;
            L_21235E4:
            t1 = Pixelfactor.IP.Engine.UnitComponents.ComponentBay.GetFriendlyName(this);
            t2 = Pixelfactor.IP.Engine.UnitComponents.ComponentBay.get_IsModded(this);
            if ((t2 & 1) == 0) {
                x20 = t1;
                goto L_212361C;
            }
            return System.String.Concat(t1, "+" /* string literal */); // tail call
            L_212361C:
            return x20;
        }

        // RVA: 0x212362C Offset: 0x212362C
        public bool get_IsModded()
        {
            if ((*(0x3B0BD99) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_2123664;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BD99) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_2123664:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.InitialComponentClass;
                goto L_2123678;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.InitialComponentClass;
            L_2123678:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.installedComponent;
                x21 = t1;
                goto L_21236A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.installedComponent;
            x21 = t1;
            L_21236A4:
            if ((x21 & 1) == 0) {
                x0 = x20;
                x1 = 0;
                x2 = 0;
                goto L_21236F8;
            }
            t2 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t2 & 1) != 0) goto L_2123700;
            if (this.installedComponent == 0) {
                x0 = this.installedComponent;
                goto L_212371C;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(this.installedComponent) + 0x178))(this.installedComponent, MEM64(MEM64(this.installedComponent) + 0x180), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = this.InitialComponentClass;
                x20 = t3;
                goto L_21236EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = this.InitialComponentClass;
            x20 = t3;
            L_21236EC:
            x0 = x20;
            x1 = x19;
            x2 = 0;
            L_21236F8:
            t4 = UnityEngine.Object.op_Inequality(x0, x1);
            if ((t4 & 1) == 0) goto L_2123708;
            L_2123700:
            x0 = 1;
            goto L_212370C;
            L_2123708:
            x0 = 0;
            L_212370C:
            return x0;
            L_212371C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2123720 Offset: 0x2123720
        public bool GetIsRearFacingOnly()
        {
            if (MEM32(this + 0x54) >= 0x43870000) goto L_2123774;
            t1 = UnityEngine.Component.get_transform(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_2123780;
            }
            t2 = UnityEngine.Transform.get_localEulerAngles(t1);
            x0 = ((f1 > 0x42b40000 ? 1 : 0) & (f1 < 0 ? 1 : 0));
            goto L_2123778;
            L_2123774:
            x0 = 0;
            L_2123778:
            return x0;
            L_2123780:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2123784 Offset: 0x2123784
        public Sprite GetFiringArcSprite()
        {
            if ((*(0x3B0BD9A) & 1) != 0) {
                x19 = this;
                goto L_21237B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0BD9A) = 1;
            L_21237B4:
            if (MEM32(this + 0x54) != 0x43b40000) {
                f8 = MEM32(this + 0x54);
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2123828;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21237E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21237E0:
            if (*(0x3B067FB) != 0) goto L_2123800;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2123800:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_2123814;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_2123814:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21238A8;
            x8 = (MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x68);
            goto L_2123894;
            L_2123828:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_2123838;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_2123838:
            if (*(0x3B067FB) != 0) goto L_2123858;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2123858:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_212386C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_212386C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21238A8;
            if (f8 != 0x43340000) {
                x8 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2123890;
            }
            x8 = (MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x60);
            goto L_2123894;
            L_2123890:
            x8 = (x8 + 0x58);
            L_2123894:
            return MEM64(x8);
            L_21238A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21238AC Offset: 0x21238AC
        public bool ShouldShowFiringArcSpriteConsideringCurrentComponent(bool showIf360degrees = False)
        {
            if ((*(0x3B0BD9B) & 1) != 0) {
                x1 = showIf360degrees;
                x19 = showIf360degrees;
                x20 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_21238E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BD9B) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_21238E8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = this.installedComponent;
                goto L_21238FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = this.installedComponent;
            L_21238FC:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_212392C;
            }
            if (this.installedComponent == 0) {
                x0 = this.installedComponent;
                goto L_2123974;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this.installedComponent) + 0x268))(this.installedComponent, MEM64(MEM64(this.installedComponent) + 0x270), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_212395C;
            }
            x0 = t2;
            L_212392C:
            if (this.BayType == 0) goto L_2123974;
            if (MEM32(this.BayType + 0x20) != 6) goto L_212395C;
            x8 = ((MEM32(this + 0x54) < 0 ? 1 : 0) | showIf360degrees);
            goto L_2123960;
            L_212395C:
            x8 = 0;
            L_2123960:
            return (x8 & 1);
            L_2123974:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2123978 Offset: 0x2123978
        public bool ShouldShowFiringArcSprite(bool showIf360degrees = False)
        {
            if (this.BayType == 0) {
                x0 = this;
                x1 = showIf360degrees;
                goto L_21239BC;
            }
            if (MEM32(this.BayType + 0x20) != 6) goto L_21239AC;
            x8 = ((MEM32(this + 0x54) < 0 ? 1 : 0) | showIf360degrees);
            goto L_21239B0;
            L_21239AC:
            x8 = 0;
            L_21239B0:
            return (x8 & 1);
            L_21239BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21239C0 Offset: 0x21239C0
        public ComponentBayUpgrade StartUpgrade(ComponentClass componentClass)
        {
            if ((*(0x3B0BD9C) & 1) != 0) {
                x19 = this;
                x20 = componentClass;
                goto L_21239F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.AddComponent<ComponentBayUpgrade>()));
            *(0x3B0BD9C) = 1;
            L_21239F0:
            Pixelfactor.IP.Engine.UnitComponents.ComponentBay.CancelUpgrade(this, 1);
            t1 = UnityEngine.Component.get_gameObject(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_2123A50;
            }
            t2 = UnityEngine.GameObject.AddComponent<object>(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_2123A50;
            }
            MEM64(t2 + 0x18) = componentClass;
            IL2CPP_WRITE_BARRIER((t2 + 0x18), componentClass);
            Pixelfactor.IP.Engine.Core.Units.UnitComponents.ComponentBayUpgrade.Init(t2, this);
            return t2;
            L_2123A50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2123A54 Offset: 0x2123A54
        public void CancelUpgrade(bool refundCredits = True)
        {
            if ((*(0x3B0BD9D) & 1) != 0) {
                x1 = refundCredits;
                x19 = this;
                x20 = refundCredits;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_2123A90;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BD9D) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_2123A90:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = (this + 0x20);
                x21 = this.Upgrade;
                goto L_2123AA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = (this + 0x20);
            x21 = this.Upgrade;
            L_2123AA4:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_2123AE8;
            if (MEM64(x19) == 0) {
                x0 = MEM64(x19);
                goto L_2123AF8;
            }
            Pixelfactor.IP.Engine.Core.Units.UnitComponents.ComponentBayUpgrade.CancelUpgrade(MEM64(x19), (refundCredits & 1));
            MEM64(x19) = 0;
            IL2CPP_WRITE_BARRIER(x19, 0); // tail call
            return;
            L_2123AE8:
            return;
            L_2123AF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2123AFC Offset: 0x2123AFC
        public void .ctor()
        {
            this.Id = -1;
            this.MaxClass = 2;
            this.WeaponArc = *(0x2B41768);
            MEM32(this + 0x58) = 0;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
