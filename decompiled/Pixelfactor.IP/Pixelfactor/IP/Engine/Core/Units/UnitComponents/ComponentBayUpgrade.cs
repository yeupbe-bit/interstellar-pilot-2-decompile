// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Core.Units.UnitComponents
// TypeDefIndex: 2196
// ============================================================================
namespace Pixelfactor.IP.Engine.Core.Units.UnitComponents
{
    public class ComponentBayUpgrade : MonoBehaviour
    {
        // ---- Fields ----
        public ComponentClass NewComponentClass; // 0x18
        public float Progress; // 0x20
        private ComponentBay componentBay; // 0x28
        private float upgradeRate; // 0x30
        public int NewComponentPrice; // 0x34
        public int ExistingComponentPrice; // 0x38

        // ---- Methods ----

        // RVA: 0x2133298 Offset: 0x2133298
        public void UpdateUpgradeRate()
        {
            if ((*(0x3B0BE3A) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_21332DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BE3A) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_21332DC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.NewComponentClass;
                goto L_21332F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.NewComponentClass;
            L_21332F0:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_213339C;
            if (this.NewComponentClass == 0) {
                x0 = this.NewComponentClass;
                goto L_21333B4;
            }
            t2 = Pixelfactor.IP.Engine.UnitComponents.ComponentClass.GetUpgradeTime(this.NewComponentClass);
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                f8 = t2;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_2133330;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            f8 = t2;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_2133330:
            if (*(0x3B07B16) != 0) goto L_2133350;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_2133350:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_2133364;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_2133364:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21333B4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_21333B4;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) == 0) goto L_21333B4;
            f0 = (? / ((f8 * MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) + 0x18)) + ?));
            goto L_21333A0;
            L_213339C:
            f0 = ?;
            L_21333A0:
            this.upgradeRate = f0;
            return;
            L_21333B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21333B8 Offset: 0x21333B8
        public void Init(ComponentBay componentBay)
        {
            if ((*(0x3B0BE3B) & 1) != 0) {
                x19 = this;
                x21 = componentBay;
                goto L_21333EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BE3B) = 1;
            L_21333EC:
            this.componentBay = componentBay;
            IL2CPP_WRITE_BARRIER((this + 0x28), componentBay);
            if (MEM64((this + 0x28)) == 0) goto L_21334A4;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = (this + 0x28);
                x21 = MEM64(MEM64((this + 0x28)) + 0x20);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_2133424;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = (this + 0x28);
            x21 = MEM64(MEM64((this + 0x28)) + 0x20);
            x22 = &slot(typeof(UnityEngine.Object));
            L_2133424:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_213347C;
            if (MEM64(x20) == 0) {
                x0 = t1;
                goto L_21334A4;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(MEM64(x20) + 0x20);
                goto L_2133454;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(MEM64(x20) + 0x20);
            L_2133454:
            t2 = UnityEngine.Object.op_Inequality(x21, this);
            if ((t2 & 1) == 0) goto L_213347C;
            if (MEM64(x20) == 0) {
                x0 = t2;
                goto L_21334A4;
            }
            if (MEM64(MEM64(x20) + 0x20) == 0) {
                x0 = MEM64(MEM64(x20) + 0x20);
                goto L_21334A4;
            }
            Pixelfactor.IP.Engine.Core.Units.UnitComponents.ComponentBayUpgrade.Destroy(MEM64(MEM64(x20) + 0x20));
            L_213347C:
            if (MEM64(x20) == 0) {
                x0 = MEM64(x20);
                goto L_21334A4;
            }
            MEM64(MEM64(x20) + 0x20) = this;
            IL2CPP_WRITE_BARRIER((MEM64(x20) + 0x20), this);
            Pixelfactor.IP.Engine.Core.Units.UnitComponents.ComponentBayUpgrade.UpdateUpgradeRate(this); // tail call
            return;
            L_21334A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2133570 Offset: 0x2133570
        private void Update()
        {
            if ((*(0x3B0BE3C) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21335A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0BE3C) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21335A8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21335BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21335BC:
            if (MEM8(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21335F0;
            t1 = UnityEngine.Time.get_deltaTime();
            this.Progress = (this.Progress + (this.upgradeRate * t1));
            if ((this.Progress + (this.upgradeRate * t1)) >= ?) goto L_2133600;
            L_21335F0:
            return;
            L_2133600:
        }

        // RVA: 0x2133614 Offset: 0x2133614
        private void Complete()
        {
            if ((*(0x3B0BE3D) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_213364C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BE3D) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_213364C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.NewComponentClass;
                goto L_2133660;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.NewComponentClass;
            L_2133660:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if (this.componentBay == 0) {
                x0 = t1;
                goto L_2133780;
            }
            if ((t1 & 1) == 0) {
                x8 = this.componentBay;
                goto L_2133754;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(this.componentBay + 0x38);
                x21 = this.NewComponentClass;
                goto L_2133694;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(this.componentBay + 0x38);
            x21 = this.NewComponentClass;
            L_2133694:
            t2 = UnityEngine.Object.op_Inequality(x20, x21);
            if ((t2 & 1) == 0) goto L_2133764;
            if (this.componentBay == 0) {
                x0 = this.componentBay;
                goto L_2133780;
            }
            t3 = Pixelfactor.IP.Engine.UnitComponents.ComponentBay.InstallComponent(this.componentBay, this.NewComponentClass);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(this.componentBay + 0x38);
                x21 = t3;
                goto L_21336D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(this.componentBay + 0x38);
            x21 = t3;
            L_21336D8:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_2133708;
            }
            if (x21 == 0) {
                x0 = t4;
                goto L_2133780;
            }
            t5 = INDIRECT_CALL(MEM64(MEM64(x21) + 0x278))(x21, x20, MEM64(MEM64(x21) + 0x280), x3, x4, x5, x6, x7);
            x0 = t5;
            L_2133708:
            if (this.componentBay == 0) goto L_2133780;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(this.componentBay + 0x48);
                goto L_2133724;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(this.componentBay + 0x48);
            L_2133724:
            t6 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t6 & 1) == 0) goto L_2133764;
            if (this.componentBay == 0) {
                x0 = t6;
                goto L_2133780;
            }
            if (MEM64(this.componentBay + 0x48) == 0) {
                x0 = MEM64(this.componentBay + 0x48);
                goto L_2133780;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.RefreshIsModded(MEM64(this.componentBay + 0x48));
            goto L_2133764;
            L_2133754:
            Pixelfactor.IP.Engine.UnitComponents.ComponentBay.DestroyInstalledComponent(x8, 0);
            L_2133764:
            Pixelfactor.IP.Engine.Core.Units.UnitComponents.ComponentBayUpgrade.ChangeCreditsOnCompletion(this);
            Pixelfactor.IP.Engine.Core.Units.UnitComponents.ComponentBayUpgrade.Destroy(this); // tail call
            return;
            L_2133780:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2133818 Offset: 0x2133818
        public void CancelUpgrade(bool refundCredits = True)
        {
            if ((refundCredits & 1) == 0) {
                x19 = this;
                goto L_21338DC;
            }
            if (this.ExistingComponentPrice >= 0) goto L_21338DC;
            if (this.componentBay == 0) {
                x0 = this.componentBay;
                x1 = refundCredits;
                goto L_21338F4;
            }
            t1 = Pixelfactor.IP.Engine.UnitComponents.ComponentBay.get_Unit(this.componentBay);
            if (t1 == 0) {
                x0 = t1;
                goto L_21338F4;
            }
            if (*(0x3B09D98) != 0) {
                x20 = MEM64(t1 + 0xA8);
                x21 = this.NewComponentPrice;
                x22 = this.ExistingComponentPrice;
                goto L_2133878;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B09D98) = 1;
            x20 = MEM64(t1 + 0xA8);
            x21 = this.NewComponentPrice;
            x22 = this.ExistingComponentPrice;
            L_2133878:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                x21 = (x22 - x21);
                goto L_2133894;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            x21 = (x22 - x21);
            L_2133894:
            if (this.componentBay == 0) {
                x0 = this.componentBay;
                goto L_21338F4;
            }
            t2 = Pixelfactor.IP.Engine.UnitComponents.ComponentBay.get_Unit(this.componentBay);
            if (x20 == 0) {
                x0 = t2;
                goto L_21338F4;
            }
            local_0 = 0;
            local_8 = 0;
            local_10 = 0;
            Pixelfactor.IP.Engine.Factions.Faction.ApplyTransaction(x20, (x21 < 0 ? -x21 : x21), 3, 0, t2, 0, 0, 0);
            L_21338DC:
            Pixelfactor.IP.Engine.Core.Units.UnitComponents.ComponentBayUpgrade.Destroy(this); // tail call
            return;
            L_21338F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2133784 Offset: 0x2133784
        public void ChangeCreditsOnCompletion()
        {
            if ((this.ExistingComponentPrice - this.NewComponentPrice) < 1) goto L_2133804;
            if (this.componentBay == 0) {
                x0 = this.componentBay;
                goto L_2133814;
            }
            t1 = Pixelfactor.IP.Engine.UnitComponents.ComponentBay.get_Unit(this.componentBay);
            if (t1 == 0) {
                x0 = t1;
                goto L_2133814;
            }
            if (this.componentBay == 0) {
                x0 = this.componentBay;
                goto L_2133814;
            }
            t2 = Pixelfactor.IP.Engine.UnitComponents.ComponentBay.get_Unit(this.componentBay);
            if (MEM64(t1 + 0xA8) == 0) {
                x0 = t2;
                goto L_2133814;
            }
            local_0 = 0;
            local_8 = 0;
            local_10 = 0;
            Pixelfactor.IP.Engine.Factions.Faction.ApplyTransaction(MEM64(t1 + 0xA8), (this.ExistingComponentPrice - this.NewComponentPrice), 3, 0, t2, 0, 0, 0);
            L_2133804:
            return;
            L_2133814:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21338F8 Offset: 0x21338F8
        public int get_CreditsDelta()
        {
            return (this.ExistingComponentPrice - this.NewComponentPrice);
        }

        // RVA: 0x21334A8 Offset: 0x21334A8
        public void Destroy()
        {
            if ((*(0x3B0BE3E) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_21334DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BE3E) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_21334DC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.componentBay;
                goto L_21334F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.componentBay;
            L_21334F0:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2133548;
            if (this.componentBay == 0) {
                x0 = t1;
                goto L_213356C;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this.componentBay + 0x20);
                goto L_2133520;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this.componentBay + 0x20);
            L_2133520:
            t2 = UnityEngine.Object.op_Equality(x20, this);
            if ((t2 & 1) == 0) goto L_2133548;
            if (this.componentBay == 0) {
                x0 = this.componentBay;
                goto L_213356C;
            }
            MEM64(this.componentBay + 0x20) = 0;
            IL2CPP_WRITE_BARRIER((this.componentBay + 0x20), 0);
            L_2133548:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_2133558;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_2133558:
            UnityEngine.Object.Destroy(this); // tail call
            return;
            L_213356C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2133904 Offset: 0x2133904
        public void .ctor()
        {
            this.upgradeRate = 0x3f800000;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
