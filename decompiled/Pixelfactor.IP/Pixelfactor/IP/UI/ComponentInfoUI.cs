// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 101
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class ComponentInfoUI : ScreenBase
    {
        // ---- Fields ----
        public Button CompatibleProjectilesButton; // 0xA8
        public ComponentInfoGenerator ComponentInfoGenerator; // 0xB0
        public Text ComponentNameLabel; // 0xB8
        public ComponentClass CurrentComponentClass; // 0xC0
        public Text DescriptionLabel; // 0xC8

        // ---- Methods ----

        // RVA: 0x1E63BFC Offset: 0x1E63BFC
        public string GetComponentDescription(ComponentClass componentClass)
        {
            if ((*(0x3B0A3F0) & 1) != 0) {
                x0 = this;
                x1 = componentClass;
                x19 = componentClass;
                goto L_1E63C28;
            }
            IL2CPP_RUNTIME_CLASS_INIT("No description available" /* string literal */);
            *(0x3B0A3F0) = 1;
            L_1E63C28:
            if (componentClass == 0) goto L_1E63C80;
            t1 = System.String.IsNullOrEmpty(MEM64(componentClass + 0x50));
            if ((t1 & 1) == 0) {
                x20 = (componentClass + 0x50);
                goto L_1E63C70;
            }
            if (MEM64(componentClass + 0x48) == 0) {
                x0 = t1;
                goto L_1E63C80;
            }
            t2 = System.String.IsNullOrEmpty(MEM64(MEM64(componentClass + 0x48) + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                x20 = (componentClass + 0x50);
                goto L_1E63C64;
            }
            x20 = &slot("No description available" /* string literal */);
            goto L_1E63C70;
            L_1E63C64:
            if (MEM64(componentClass + 0x48) == 0) goto L_1E63C80;
            x20 = (MEM64(componentClass + 0x48) + 0x20);
            L_1E63C70:
            return MEM64(x20);
            L_1E63C80:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E63C84 Offset: 0x1E63C84
        protected override void awake()
        {
            if ((*(0x3B0A3F1) & 1) != 0) {
                x19 = this;
                goto L_1E63CBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ComponentInfoUI.CompatibleProjectilesButton_Activated()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0A3F1) = 1;
            L_1E63CBC:
            Pixelfactor.IP.UI.Screens.ScreenBase.awake(this);
            if (this.CompatibleProjectilesButton == 0) goto L_1E63D20;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E63D20;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.ComponentInfoUI.CompatibleProjectilesButton_Activated()));
            if (MEM64(this.CompatibleProjectilesButton + 0xF8) == 0) goto L_1E63D20;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.CompatibleProjectilesButton + 0xF8), x0); // tail call
            return;
            L_1E63D20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E63D24 Offset: 0x1E63D24
        protected override void refresh()
        {
            if ((*(0x3B0A3F2) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1E63D64;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.StatGeneratorUI<ComponentClass>.Refresh()));
            *(0x3B0A3F2) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1E63D64:
            Pixelfactor.IP.UI.Screens.ScreenBase.refresh(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.CurrentComponentClass;
                goto L_1E63D84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.CurrentComponentClass;
            L_1E63D84:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1E63E44;
            t2 = Pixelfactor.IP.UI.ComponentInfoUI.GetComponentDescription(t1, this.CurrentComponentClass);
            if (this.DescriptionLabel == 0) {
                x0 = t2;
                goto L_1E63EA0;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(this.DescriptionLabel) + 0x5E8))(this.DescriptionLabel, t2, MEM64(MEM64(this.DescriptionLabel) + 0x5F0), x3, x4, x5, x6, x7);
            if (this.CurrentComponentClass == 0) {
                x0 = this.CurrentComponentClass;
                goto L_1E63EA0;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(this.CurrentComponentClass) + 0x178))(this.CurrentComponentClass, MEM64(MEM64(this.CurrentComponentClass) + 0x180), x2, x3, x4, x5, x6, x7);
            if (this.ComponentNameLabel == 0) {
                x0 = t4;
                goto L_1E63EA0;
            }
            t5 = INDIRECT_CALL(MEM64(MEM64(this.ComponentNameLabel) + 0x5E8))(this.ComponentNameLabel, t4, MEM64(MEM64(this.ComponentNameLabel) + 0x5F0), x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.ComponentInfoGenerator;
                goto L_1E63E04;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.ComponentInfoGenerator;
            L_1E63E04:
            t6 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t6 & 1) == 0) goto L_1E63E44;
            if (this.ComponentInfoGenerator == 0) {
                x0 = this.ComponentInfoGenerator;
                goto L_1E63EA0;
            }
            MEM64(this.ComponentInfoGenerator + 0x20) = this.CurrentComponentClass;
            IL2CPP_WRITE_BARRIER((this.ComponentInfoGenerator + 0x20), this.CurrentComponentClass);
            if (this.ComponentInfoGenerator == 0) {
                x0 = this.ComponentInfoGenerator;
                goto L_1E63EA0;
            }
            Pixelfactor.IP.UI.StatGeneratorUI<object>.Refresh(this.ComponentInfoGenerator);
            L_1E63E44:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.CompatibleProjectilesButton;
                x21 = this.CurrentComponentClass;
                goto L_1E63E5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.CompatibleProjectilesButton;
            x21 = this.CurrentComponentClass;
            L_1E63E5C:
            t7 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t7 & 1) == 0) goto L_1E63E80;
            t8 = Pixelfactor.IP.UI.ComponentInfoUI.CanShowCompatibleProjectiles(this);
            if (x20 != 0) {
                x0 = t8;
                goto L_1E63E88;
            }
            x0 = t8;
            goto L_1E63EA0;
            L_1E63E80:
            if (x20 == 0) {
                x0 = 0;
                goto L_1E63EA0;
            }
            x0 = 0;
            L_1E63E88:
            UnityEngine.UI.Selectable.set_interactable(x20, (x0 & 1)); // tail call
            return;
            L_1E63EA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E63F30 Offset: 0x1E63F30
        private void CompatibleProjectilesButton_Activated()
        {
            if ((*(0x3B0A3F3) & 1) != 0) {
                x19 = this;
                goto L_1E63F68;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretClass));
            *(0x3B0A3F3) = 1;
            L_1E63F68:
            if (this.CurrentComponentClass == 0) {
                x8 = &slot(typeof(UnityEngine.Object));
                goto L_1E63F98;
            }
            if (MEM8(MEM64(this.CurrentComponentClass) + 0x12C) >= MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretClass) + 0x12C)) {
                x10 = typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretClass);
                x11 = MEM64(this.CurrentComponentClass);
                x12 = MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretClass) + 0x12C);
                x8 = &slot(typeof(UnityEngine.Object));
                x9 = this.CurrentComponentClass;
                goto L_1E63FA0;
            }
            x8 = &slot(typeof(UnityEngine.Object));
            L_1E63F98:
            x19 = 0;
            goto L_1E63FB4;
            L_1E63FA0:
            x19 = (MEM64((MEM64(x11 + 0xC8) + x12) - 0x8) == x10 ? x9 : 0);
            L_1E63FB4:
            if (MEM32(MEM64(x8) + 0xE0) != 0) goto L_1E63FC4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x8));
            L_1E63FC4:
            t1 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t1 & 1) == 0) goto L_1E64028;
            if (*(0x3B067FC) != 0) goto L_1E63FF8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1E63FF8:
            il2cpp_helper_0x1E77710(x0); // tail call
            return;
            L_1E64028:
            return;
        }

        // RVA: 0x1E64038 Offset: 0x1E64038
        private int ProjectilesWithAmmoCount(IEnumerable<ProjectileClass> projectileTypes)
        {
            if ((*(0x3B0A3F4) & 1) != 0) {
                x1 = projectileTypes;
                x19 = projectileTypes;
                x22 = &slot(typeof(Pixelfactor.IP.UI.ComponentInfoUI.<>c));
                goto L_1E64094;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Count<ProjectileClass>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ProjectileClass, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ComponentInfoUI.<>c.<ProjectilesWithAmmoCount>b__9_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ComponentInfoUI.<>c));
            *(0x3B0A3F4) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.UI.ComponentInfoUI.<>c));
            L_1E64094:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1E640A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1E640A8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1E64110;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x20 = &slot(typeof(System.Func<ProjectileClass, bool>));
                goto L_1E640CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x22);
            x20 = &slot(typeof(System.Func<ProjectileClass, bool>));
            L_1E640CC:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1E64134;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.ComponentInfoUI.<>c.<ProjectilesWithAmmoCount>b__9_0()));
            MEM64(MEM64(MEM64(x22) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x22) + 0xB8) + 0x8), x0);
            x20 = x0;
            L_1E64110:
            return System.Linq.Enumerable.Count<object>(projectileTypes, x20); // tail call
            L_1E64134:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E63EA4 Offset: 0x1E63EA4
        private bool CanShowCompatibleProjectiles()
        {
            if ((*(0x3B0A3F5) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1E63ED0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretClass));
            *(0x3B0A3F5) = 1;
            L_1E63ED0:
            if (this.CurrentComponentClass == 0) goto L_1E63F0C;
            if (MEM8(MEM64(this.CurrentComponentClass) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretClass) + 0x12C)) goto L_1E63F0C;
            if (MEM64((MEM64(MEM64(this.CurrentComponentClass) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretClass) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretClass)) {
                x8 = this.CurrentComponentClass;
                goto L_1E63F1C;
            }
            L_1E63F0C:
            x0 = 0;
            L_1E63F10:
            return x0;
            L_1E63F1C:
            t1 = Pixelfactor.IP.UI.ComponentInfoUI.ProjectilesWithAmmoCount(x0, MEM64(x8 + 0x108));
            x0 = (t1 > 0 ? 1 : 0);
            goto L_1E63F10;
        }

        // RVA: 0x1E64138 Offset: 0x1E64138
        public void .ctor()
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.ctor(this); // tail call
            return;
        }
    }
}
