// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens
// TypeDefIndex: 320
// ============================================================================
namespace Pixelfactor.IP.UI.Screens
{
    public class CompatibleProjectilesScreen : ScreenBase
    {
        // ---- Fields ----
        public CompatibleProjectileItemList AmmoTypesList; // 0xA8
        public Text TitleText; // 0xB0
        private ProjectileTurretClass turretClass; // 0xB8

        // ---- Methods ----

        // RVA: 0x2157AA0 Offset: 0x2157AA0
        public ProjectileTurretClass get_TurretClass()
        {
            return this.turretClass;
        }

        // RVA: 0x2157AA8 Offset: 0x2157AA8
        public void set_TurretClass(ProjectileTurretClass value)
        {
            if ((*(0x3B0BFCA) & 1) != 0) {
                x1 = value;
                x19 = this;
                x20 = value;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_2157AE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BFCA) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_2157AE4:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = (this + 0xB8);
                x22 = this.turretClass;
                goto L_2157AFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = (this + 0xB8);
            x22 = this.turretClass;
            L_2157AFC:
            t1 = UnityEngine.Object.op_Inequality(x22, value);
            if ((t1 & 1) == 0) goto L_2157B40;
            this.turretClass = value;
            IL2CPP_WRITE_BARRIER(x21, value);
            goto MEM64(MEM64(this) + 0x208); // indirect jump / switch
            L_2157B40:
            return;
        }

        // RVA: 0x2157B60 Offset: 0x2157B60
        public void PopulateCompatibleProjectiles()
        {
            if ((*(0x3B0BFCB) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2157BB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderBy<ProjectileClass, int>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ProjectileClass, int>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CompatibleProjectilesScreen.<>c.<PopulateCompatibleProjectiles>b__6_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.CompatibleProjectilesScreen.<>c));
            *(0x3B0BFCB) = 1;
            L_2157BB4:
            if (this.turretClass == 0) goto L_2157C84;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.CompatibleProjectilesScreen.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.Screens.CompatibleProjectilesScreen.<>c);
                x19 = this.AmmoTypesList;
                x20 = MEM64(this.turretClass + 0x108);
                x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.CompatibleProjectilesScreen.<>c));
                goto L_2157BE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.CompatibleProjectilesScreen.<>c));
            x0 = typeof(Pixelfactor.IP.UI.Screens.CompatibleProjectilesScreen.<>c);
            x19 = this.AmmoTypesList;
            x20 = MEM64(this.turretClass + 0x108);
            x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.CompatibleProjectilesScreen.<>c));
            L_2157BE0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_2157C48;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<ProjectileClass, int>));
                goto L_2157C04;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x21 = &slot(typeof(System.Func<ProjectileClass, int>));
            L_2157C04:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2157C84;
            System.Func<object, int>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.CompatibleProjectilesScreen.<>c.<PopulateCompatibleProjectiles>b__6_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x8), x0);
            x21 = x0;
            L_2157C48:
            t1 = System.Linq.Enumerable.OrderBy<object, int>(x20, x21);
            if (x19 == 0) {
                x0 = t1;
                goto L_2157C84;
            }
            goto MEM64(MEM64(x19) + 0x1E8); // indirect jump / switch
            L_2157C84:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2157C88 Offset: 0x2157C88
        protected override void refresh()
        {
            if ((*(0x3B0BFCC) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_2157CC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("{0} - Ammo Types" /* string literal */);
            *(0x3B0BFCC) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_2157CC8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.turretClass;
                goto L_2157CDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.turretClass;
            L_2157CDC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2157D40;
            Pixelfactor.IP.UI.Screens.CompatibleProjectilesScreen.PopulateCompatibleProjectiles(this);
            if (this.turretClass == 0) goto L_2157D4C;
            t2 = System.String.Format("{0} - Ammo Types" /* string literal */, MEM64(this.turretClass + 0x78));
            if (this.TitleText == 0) {
                x0 = t2;
                goto L_2157D4C;
            }
            goto MEM64(MEM64(this.TitleText) + 0x5E8); // indirect jump / switch
            L_2157D40:
            return;
            L_2157D4C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2157D50 Offset: 0x2157D50
        public void .ctor()
        {
        }
    }
}
