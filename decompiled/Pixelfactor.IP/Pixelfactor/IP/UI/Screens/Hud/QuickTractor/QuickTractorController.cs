// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Hud.QuickTractor
// TypeDefIndex: 717
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Hud.QuickTractor
{
    public class QuickTractorController : MonoBehaviour
    {
        // ---- Fields ----
        public HudScreen HudScreen; // 0x18
        public QuickTractorButton TractorButton; // 0x20
        private HashSet<int> shipCompatibleCargoClasses; // 0x28
        private float lastTimeCachedCompatibleCargoClasses; // 0x30

        // ---- Methods ----

        // RVA: 0x1E78E48 Offset: 0x1E78E48
        private void Awake()
        {
            if ((*(0x3B0A4D4) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1E78E98;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Hud.QuickTractor.QuickTractorController.HudScreen_ScanComplete()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Hud.QuickTractor.QuickTractorController.TractorLoot()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Hud.HudAutoScanner.ScanCompleteHandler));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0A4D4) = 1;
            L_1E78E98:
            if (this.TractorButton == 0) goto L_1E78F68;
            if (MEM64(this.TractorButton + 0x18) == 0) goto L_1E78F68;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E78F68;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Hud.QuickTractor.QuickTractorController.TractorLoot()));
            if (MEM64(MEM64(this.TractorButton + 0x18) + 0xF8) == 0) goto L_1E78F68;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(MEM64(this.TractorButton + 0x18) + 0xF8), x0);
            if (this.TractorButton == 0) {
                x0 = this.TractorButton;
                goto L_1E78F68;
            }
            t1 = UnityEngine.Component.get_gameObject(this.TractorButton);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E78F68;
            }
            UnityEngine.GameObject.SetActive(t1, 0);
            if (this.HudScreen == 0) goto L_1E78F68;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.Hud.HudAutoScanner.ScanCompleteHandler));
            if (x0 == 0) goto L_1E78F68;
            Pixelfactor.IP.UI.Screens.Hud.HudAutoScanner.ScanCompleteHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Hud.QuickTractor.QuickTractorController.HudScreen_ScanComplete()));
            if (MEM64(this.HudScreen + 0x128) == 0) goto L_1E78F68;
            Pixelfactor.IP.UI.Screens.Hud.HudAutoScanner.add_ScanComplete(MEM64(this.HudScreen + 0x128), x0); // tail call
            return;
            L_1E78F68:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E78F6C Offset: 0x1E78F6C
        private void HudScreen_ScanComplete(HudAutoScanner sender)
        {
            if ((*(0x3B0A4D5) & 1) != 0) {
                x0 = this;
                x1 = sender;
                x19 = this;
                goto L_1E78FA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A4D5) = 1;
            L_1E78FA8:
            if (this.HudScreen == 0) goto L_1E79124;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.HudScreen + 0x220);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1E78FCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.HudScreen + 0x220);
            x21 = &slot(typeof(UnityEngine.Object));
            L_1E78FCC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1E790FC;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E78FF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E78FF8:
            if (*(0x3B067FB) != 0) {
                x22 = 0x3b06000;
                goto L_1E79018;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x22 = 0x3b06000;
            L_1E79018:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1E7902C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1E7902C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1E79124;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_IsPlayerPilot(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if ((t2 & 1) == 0) goto L_1E790FC;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1E79054;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1E79054:
            if (MEM8(x22 + 0x7FB) != 0) goto L_1E79070;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_1E79070:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1E79084;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1E79084:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1E79124;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t3 == 0) {
                x0 = t3;
                goto L_1E79124;
            }
            t4 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(t3);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t4;
                goto L_1E790BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t4;
            L_1E790BC:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                x21 = this.TractorButton;
                goto L_1E79118;
            }
            if (this.HudScreen == 0) {
                x0 = t5;
                goto L_1E79124;
            }
            t6 = Pixelfactor.IP.UI.Screens.Hud.QuickTractor.QuickTractorController.GetBestTractorableCargo(this, MEM64(this.HudScreen + 0x220), x20);
            if (this.TractorButton == 0) {
                x0 = t6;
                goto L_1E79124;
            }
            goto L_1E79108;
            L_1E790FC:
            if (this.TractorButton == 0) {
                x0 = this.TractorButton;
                goto L_1E79124;
            }
            L_1E79104:
            L_1E79108:
            Pixelfactor.IP.UI.Screens.Hud.QuickTractor.QuickTractorButton.set_CargoComponent(this.TractorButton, 0); // tail call
            return;
            L_1E79118:
            if (x21 == 0) goto L_1E79124;
            goto L_1E79104;
            L_1E79124:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E79670 Offset: 0x1E79670
        public void TractorLoot()
        {
            if ((*(0x3B0A4D6) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1E7969C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A4D6) = 1;
            L_1E7969C:
            if (this.HudScreen == 0) goto L_1E79750;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.HudScreen + 0x220);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1E796C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.HudScreen + 0x220);
            x21 = &slot(typeof(UnityEngine.Object));
            L_1E796C0:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1E79744;
            if (this.TractorButton == 0) {
                x0 = t1;
                goto L_1E79750;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this.TractorButton + 0x28);
                goto L_1E796F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this.TractorButton + 0x28);
            L_1E796F0:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1E79744;
            if (this.TractorButton == 0) {
                x0 = t2;
                goto L_1E79750;
            }
            if (MEM64(this.TractorButton + 0x28) == 0) {
                x0 = t2;
                goto L_1E79750;
            }
            if (MEM64(MEM64(this.TractorButton + 0x28) + 0x40) == 0) {
                x0 = t2;
                x1 = MEM64(MEM64(this.TractorButton + 0x28) + 0x40);
                goto L_1E79750;
            }
            if (MEM8(MEM64(MEM64(this.TractorButton + 0x28) + 0x40) + 0x30) == 0) goto L_1E79744;
            if (this.HudScreen == 0) {
                x0 = t2;
                x1 = MEM64(MEM64(this.TractorButton + 0x28) + 0x40);
                goto L_1E79750;
            }
            if (MEM64(this.HudScreen + 0x220) == 0) {
                x0 = MEM64(this.HudScreen + 0x220);
                x1 = MEM64(MEM64(this.TractorButton + 0x28) + 0x40);
                goto L_1E79750;
            }
            return Pixelfactor.IP.Engine.UnitComponents.TurretComponent.Fire(MEM64(this.HudScreen + 0x220), MEM64(MEM64(this.TractorButton + 0x28) + 0x40)); // tail call
            L_1E79744:
            return;
            L_1E79750:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E79754 Offset: 0x1E79754
        private void Update()
        {
            if ((*(0x3B0A4D7) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E79798;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A4D7) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E79798:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1E797AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1E797AC:
            if (MEM8(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1E7995C;
            if (this.HudScreen == 0) goto L_1E7996C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.HudScreen + 0x220);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1E797DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.HudScreen + 0x220);
            x22 = &slot(typeof(UnityEngine.Object));
            L_1E797DC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1E798A8;
            if (this.TractorButton == 0) {
                x0 = t1;
                goto L_1E7996C;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(this.TractorButton + 0x28);
                goto L_1E7980C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(this.TractorButton + 0x28);
            L_1E7980C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1E798A8;
            if (this.TractorButton == 0) {
                x0 = t2;
                goto L_1E7996C;
            }
            if (MEM64(this.TractorButton + 0x28) == 0) {
                x0 = t2;
                goto L_1E7996C;
            }
            if (MEM64(MEM64(this.TractorButton + 0x28) + 0x40) == 0) {
                x0 = t2;
                goto L_1E7996C;
            }
            if (MEM8(MEM64(MEM64(this.TractorButton + 0x28) + 0x40) + 0x30) == 0) goto L_1E798A8;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(this.TractorButton + 0x28) + 0x40) + 0xD0);
                goto L_1E79854;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(MEM64(MEM64(this.TractorButton + 0x28) + 0x40) + 0xD0);
            L_1E79854:
            t3 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t3 & 1) == 0) goto L_1E798A8;
            if (this.HudScreen == 0) {
                x0 = t3;
                goto L_1E7996C;
            }
            if (this.TractorButton == 0) {
                x0 = t3;
                goto L_1E7996C;
            }
            if (MEM64(this.TractorButton + 0x28) == 0) {
                x0 = t3;
                goto L_1E7996C;
            }
            if (MEM64(this.HudScreen + 0x220) == 0) {
                x0 = MEM64(this.HudScreen + 0x220);
                goto L_1E7996C;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(MEM64(this.HudScreen + 0x220)) + 0x2F8))(MEM64(this.HudScreen + 0x220), MEM64(MEM64(this.TractorButton + 0x28) + 0x40), 0, MEM64(MEM64(MEM64(this.HudScreen + 0x220)) + 0x300), x4, x5, x6, x7);
            x20 = t4;
            goto L_1E798AC;
            L_1E798A8:
            x20 = 0;
            L_1E798AC:
            if (this.TractorButton == 0) {
                x0 = this.TractorButton;
                goto L_1E7996C;
            }
            t5 = UnityEngine.Component.get_gameObject(this.TractorButton);
            if (t5 == 0) {
                x0 = t5;
                goto L_1E7996C;
            }
            UnityEngine.GameObject.SetActive(t5, (x20 & 1));
            t6 = UnityEngine.Time.get_time();
            if (t6 <= (this.lastTimeCachedCompatibleCargoClasses + 0x42f00000)) goto L_1E7995C;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1E798FC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1E798FC:
            if (*(0x3B067FB) != 0) goto L_1E7991C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1E7991C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1E79930;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1E79930:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1E7996C;
            }
            t7 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            Pixelfactor.IP.Engine.NpcPilot.CacheCompatibleAmmoTypes(t7, this.shipCompatibleCargoClasses);
            t8 = UnityEngine.Time.get_time();
            this.lastTimeCachedCompatibleCargoClasses = t8;
            L_1E7995C:
            return;
            L_1E7996C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E79128 Offset: 0x1E79128
        public Cargo GetBestTractorableCargo(TractorTurretComponent tractorComponent, CargoBayComponent cargoBayComponent)
        {
            if ((*(0x3B0A4D8) & 1) != 0) {
                x0 = this;
                x1 = tractorComponent;
                x19 = cargoBayComponent;
                x2 = cargoBayComponent;
                x20 = tractorComponent;
                x26 = this;
                goto L_1E7919C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A4D8) = 1;
            L_1E7919C:
            if (cargoBayComponent == 0) goto L_1E79668;
            t1 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.get_FreeSpace(cargoBayComponent);
            if (t1 <= 0) {
                x0 = 0;
                goto L_1E79640;
            }
            if (tractorComponent == 0) {
                x0 = 0;
                goto L_1E79668;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(tractorComponent) + 0x2E8))(tractorComponent, MEM64(MEM64(tractorComponent) + 0x2F0), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) goto L_1E79600;
            t3 = UnityEngine.Component.get_transform(tractorComponent);
            if (t3 == 0) {
                x0 = t3;
                goto L_1E79668;
            }
            t4 = UnityEngine.Transform.get_position(t3);
            if (MEM64(tractorComponent + 0x78) == 0) {
                x0 = t4;
                goto L_1E79668;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                f10 = f2;
                f11 = MEM32(MEM64(tractorComponent + 0x78) + 0xE0);
                f8 = f0;
                f9 = f1;
                x0 = typeof(Pixelfactor.IP.Engine.EngineASX);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E79228;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            f10 = f2;
            f11 = MEM32(MEM64(tractorComponent + 0x78) + 0xE0);
            f8 = f0;
            f9 = f1;
            x0 = typeof(Pixelfactor.IP.Engine.EngineASX);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E79228:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x23 = MEM64(MEM64(x0 + 0xB8));
                goto L_1E79244;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x23 = MEM64(MEM64(x0 + 0xB8));
            L_1E79244:
            if (*(0x3B07B16) != 0) goto L_1E79264;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1E79264:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1E79278;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1E79278:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1E79668;
            t5 = UnityEngine.LayerMask.op_Implicit(MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2D0));
            t6 = UnityEngine.Physics.OverlapSphereNonAlloc(x23, t5, 2, 0, x4);
            if (t6 < 1) {
                x27 = &slot(typeof(UnityEngine.Object));
                goto L_1E79608;
            }
            f9 = 0;
            x21 = &slot(methodof(UnityEngine.Component.GetComponent<Unit>()));
            x23 = 0;
            x27 = &slot(typeof(UnityEngine.Object));
            x28 = (t6 < 10 ? t6 : 10);
            L_1E792E4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1E792F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1E792F8:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_1E79668;
            if (x29 >= MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18)) goto L_1E7966C;
            if (MEM64((MEM64(MEM64(x0 + 0xB8)) + x29) + 0x20) == 0) {
                x0 = MEM64((MEM64(MEM64(x0 + 0xB8)) + x29) + 0x20);
                goto L_1E79668;
            }
            t7 = UnityEngine.Component.GetComponent<object>(MEM64((MEM64(MEM64(x0 + 0xB8)) + x29) + 0x20));
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x24 = t7;
                goto L_1E7933C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x24 = t7;
            L_1E7933C:
            t8 = UnityEngine.Object.op_Inequality(x24, 0);
            if ((t8 & 1) == 0) goto L_1E795F0;
            if (x24 == 0) {
                x0 = t8;
                goto L_1E79668;
            }
            if (MEM8(x24 + 0x30) == 0) goto L_1E795F0;
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x25 = MEM64(x24 + 0x80);
                goto L_1E79370;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x25 = MEM64(x24 + 0x80);
            L_1E79370:
            t9 = UnityEngine.Object.op_Inequality(x25, 0);
            if ((t9 & 1) == 0) goto L_1E795F0;
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x25 = MEM64(x24 + 0xD0);
                goto L_1E79398;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x25 = MEM64(x24 + 0xD0);
            L_1E79398:
            t10 = UnityEngine.Object.op_Equality(x25, 0);
            if ((t10 & 1) == 0) goto L_1E795F0;
            if (MEM64(x24 + 0x80) == 0) {
                x0 = t10;
                goto L_1E79668;
            }
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x25 = MEM64(MEM64(x24 + 0x80) + 0x18);
                goto L_1E793C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x25 = MEM64(MEM64(x24 + 0x80) + 0x18);
            L_1E793C8:
            t11 = UnityEngine.Object.op_Inequality(x25, 0);
            if ((t11 & 1) == 0) goto L_1E795F0;
            if (MEM64(x24 + 0x80) == 0) {
                x0 = t11;
                goto L_1E79668;
            }
            t12 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.GetFreeSpaceFor(cargoBayComponent, MEM64(MEM64(x24 + 0x80) + 0x18));
            if (t12 < 1) goto L_1E795F0;
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x25 = MEM64(x24 + 0xA8);
                goto L_1E79410;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x25 = MEM64(x24 + 0xA8);
            L_1E79410:
            t13 = UnityEngine.Object.op_Equality(x25, 0);
            if ((t13 & 1) != 0) goto L_1E79580;
            local_8 = MEM64(x24 + 0xA8);
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1E7943C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1E7943C:
            if (*(0x3B067FB) != 0) goto L_1E7945C;
            IL2CPP_RUNTIME_CLASS_INIT(x22);
            *(0x3B067FB) = 1;
            L_1E7945C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1E79470;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1E79470:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1E79668;
            }
            t14 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x25 = t14;
                goto L_1E7949C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x25 = t14;
            L_1E7949C:
            t15 = UnityEngine.Object.op_Equality(MEM64(x24 + 0xA8), x25);
            if ((t15 & 1) != 0) goto L_1E79580;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1E794C0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1E794C0:
            if (*(0x3B067FB) != 0) goto L_1E794E0;
            IL2CPP_RUNTIME_CLASS_INIT(x22);
            *(0x3B067FB) = 1;
            L_1E794E0:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1E794F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1E794F4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1E79668;
            }
            t16 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t16 == 0) {
                x0 = t16;
                goto L_1E79668;
            }
            if (MEM8(t16 + 0x108) == 0) goto L_1E795F0;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1E79524;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1E79524:
            if (*(0x3B067FB) != 0) goto L_1E79544;
            IL2CPP_RUNTIME_CLASS_INIT(x22);
            *(0x3B067FB) = 1;
            L_1E79544:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1E79558;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1E79558:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1E79668;
            }
            t17 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t17 == 0) {
                x0 = t17;
                goto L_1E79668;
            }
            t18 = Pixelfactor.IP.Engine.Factions.Faction.IsHostileTo(t17, MEM64(x24 + 0xA8));
            if ((t18 & 1) == 0) goto L_1E795F0;
            L_1E79580:
            t19 = INDIRECT_CALL(MEM64(MEM64(tractorComponent) + 0x2F8))(tractorComponent, x24, 0, MEM64(MEM64(tractorComponent) + 0x300), x4, x5, x6, x7);
            if ((t19 & 1) == 0) goto L_1E795F0;
            t20 = Pixelfactor.IP.UI.Screens.Hud.QuickTractor.QuickTractorController.GetCargoScore(this, MEM64(x24 + 0x80));
            if (t20 < 0) goto L_1E795F0;
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                f8 = t20;
                goto L_1E795C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            f8 = t20;
            L_1E795C8:
            t21 = UnityEngine.Object.op_Equality(x23, 0);
            f9 = ((((f8 > f9 ? 1 : 0) | t21) & 1) != 0 ? f8 : f9);
            x23 = ((((f8 > f9 ? 1 : 0) | t21) & 1) != 0 ? x24 : x23);
            L_1E795F0:
            if (x29 < x28) goto L_1E792E4;
            goto L_1E7960C;
            L_1E79600:
            x0 = 0;
            goto L_1E79640;
            L_1E79608:
            x23 = 0;
            L_1E7960C:
            if (MEM32(MEM64(x27) + 0xE0) != 0) goto L_1E7961C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            L_1E7961C:
            t22 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t22 & 1) == 0) {
                x0 = 0;
                goto L_1E79640;
            }
            if (x23 == 0) {
                x0 = 0;
                goto L_1E79668;
            }
            x0 = MEM64(x23 + 0x80);
            L_1E79640:
            return x0;
            L_1E79668:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E7966C:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x1E79970 Offset: 0x1E79970
        private float GetCargoScore(Cargo cargo)
        {
            if ((*(0x3B0A4D9) & 1) != 0) {
                x0 = this;
                x1 = cargo;
                x19 = this;
                x20 = cargo;
                goto L_1E799AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Contains()));
            *(0x3B0A4D9) = 1;
            L_1E799AC:
            if (cargo == 0) goto L_1E79A68;
            if (MEM64(cargo + 0x18) == 0) goto L_1E79A68;
            if (MEM8(MEM64(cargo + 0x18) + 0x48) == 0) goto L_1E79A50;
            if (this.shipCompatibleCargoClasses == 0) {
                x0 = this.shipCompatibleCargoClasses;
                goto L_1E79A68;
            }
            t1 = System.Collections.Generic.HashSet<int>.Contains(this.shipCompatibleCargoClasses, MEM32(MEM64(cargo + 0x18) + 0x60));
            if ((t1 & 1) == 0) goto L_1E799E8;
            x0 = t1;
            goto L_1E79A54;
            L_1E799E8:
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E79A00;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E79A00:
            if (*(0x3B067FB) != 0) goto L_1E79A20;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1E79A20:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1E79A34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1E79A34:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1E79A68;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) goto L_1E79A68;
            if (MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x6C) == 0) goto L_1E79A60;
            L_1E79A50:
            L_1E79A54:
            return x0;
            L_1E79A60:
            goto L_1E79A54;
            L_1E79A68:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E79A6C Offset: 0x1E79A6C
        public void CleanupOnDisable()
        {
            if (this.TractorButton == 0) {
                x0 = this.TractorButton;
                goto L_1E79A94;
            }
            t1 = UnityEngine.Component.get_gameObject(this.TractorButton);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E79A94;
            }
            UnityEngine.GameObject.SetActive(t1, 0); // tail call
            return;
            L_1E79A94:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E79A98 Offset: 0x1E79A98
        public void .ctor()
        {
            if ((*(0x3B0A4DA) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.HashSet<int>));
                goto L_1E79AD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.HashSet<int>));
            *(0x3B0A4DA) = 1;
            x21 = &slot(typeof(System.Collections.Generic.HashSet<int>));
            L_1E79AD8:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E79B28;
            System.Collections.Generic.HashSet<int>.ctor(x0, 8);
            this.shipCompatibleCargoClasses = x0;
            IL2CPP_WRITE_BARRIER((this + 0x28), x0);
            this.lastTimeCachedCompatibleCargoClasses = -0x800001;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_1E79B28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
