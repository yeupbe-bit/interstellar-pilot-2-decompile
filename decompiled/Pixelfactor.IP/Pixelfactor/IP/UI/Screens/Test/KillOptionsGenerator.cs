// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Test
// TypeDefIndex: 453
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Test
{
    public class KillOptionsGenerator : MonoBehaviour
    {
        // ---- Fields ----
        public TargetUnitOptions TargetUnitOptions; // 0x18
        public Button DestroyAsteroidsButton; // 0x20
        public Button DestroyTargetFactionUnitsButton; // 0x28
        public Button KillTargetUnitButton; // 0x30
        public Button KillSectorHostilesButton; // 0x38

        // ---- Methods ----

        // RVA: 0x219EDE8 Offset: 0x219EDE8
        private void Awake()
        {
            if ((*(0x3B0C26D) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_219EE60;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.KillOptionsGenerator.DestroyAsteroidsButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.KillOptionsGenerator.DestroyTargetFactionUnitsButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.KillOptionsGenerator.KillSectorHostilesButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.KillOptionsGenerator.KillTargetUnitButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.KillOptionsGenerator.TargetUnitOptions_OptionChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.OptionChangedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0C26D) = 1;
            L_219EE60:
            if (this.DestroyAsteroidsButton == 0) goto L_219EFD4;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_219EFD4;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.KillOptionsGenerator.DestroyAsteroidsButtonClick()));
            if (MEM64(this.DestroyAsteroidsButton + 0xF8) == 0) goto L_219EFD4;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.DestroyAsteroidsButton + 0xF8), x0);
            if (this.DestroyTargetFactionUnitsButton == 0) goto L_219EFD4;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_219EFD4;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.KillOptionsGenerator.DestroyTargetFactionUnitsButtonClick()));
            if (MEM64(this.DestroyTargetFactionUnitsButton + 0xF8) == 0) goto L_219EFD4;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.DestroyTargetFactionUnitsButton + 0xF8), x0);
            if (this.KillTargetUnitButton == 0) goto L_219EFD4;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_219EFD4;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.KillOptionsGenerator.KillTargetUnitButtonClick()));
            if (MEM64(this.KillTargetUnitButton + 0xF8) == 0) goto L_219EFD4;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.KillTargetUnitButton + 0xF8), x0);
            if (this.KillSectorHostilesButton == 0) goto L_219EFD4;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_219EFD4;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.KillOptionsGenerator.KillSectorHostilesButtonClick()));
            if (MEM64(this.KillSectorHostilesButton + 0xF8) == 0) goto L_219EFD4;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.KillSectorHostilesButton + 0xF8), x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.OptionChangedHandler));
            if (x0 == 0) goto L_219EFD4;
            Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.OptionChangedHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.KillOptionsGenerator.TargetUnitOptions_OptionChanged()));
            if (this.TargetUnitOptions == 0) goto L_219EFD4;
            Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.add_OptionChanged(this.TargetUnitOptions, x0); // tail call
            return;
            L_219EFD4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x219EFD8 Offset: 0x219EFD8
        private void KillSectorHostilesButtonClick()
        {
            if ((*(0x3B0C26E) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_219F034;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT("{0} hostiles killed" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("No hostiles found" /* string literal */);
            *(0x3B0C26E) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_219F034:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_219F044;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_219F044:
            if (*(0x3B067FB) != 0) {
                x22 = 0x3b06000;
                goto L_219F064;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x22 = 0x3b06000;
            L_219F064:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_219F078;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_219F078:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_219F1B0;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM8(x22 + 0x7FB) != 0) {
                x20 = t1;
                goto L_219F0AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            x20 = t1;
            L_219F0AC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_219F0C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_219F0C0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_219F1B0;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            t3 = Pixelfactor.IP.Testing.TestHelper.KillActiveSectorHostiles(x20, t2);
            if (*(0x3B067FC) != 0) {
                x0 = t3;
                x21 = t3;
                goto L_219F108;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x21 = t3;
            L_219F108:
            if (x21 == 0) {
                x20 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_219F168;
            }
            local_c = x21;
            il2cpp_helper_0xB0EA88(typeof(int));
            t4 = System.String.Format("{0} hostiles killed" /* string literal */, x0);
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x0 = t4;
                goto L_219F1B0;
            }
            x1 = t4;
            x2 = 1;
            x20 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
            x4 = 3;
            goto L_219F180;
            L_219F168:
            if (x20 == 0) goto L_219F1B0;
            x1 = "No hostiles found" /* string literal */;
            x2 = 1;
            x4 = 5;
            L_219F180:
            Pixelfactor.IP.UI.UIController.ShowMessageBox(x20, x1, x2, 0, x4, 0, 0x202);
            Pixelfactor.IP.UI.Screens.Test.KillOptionsGenerator.Refresh(this);
            return;
            L_219F1B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x219F1E8 Offset: 0x219F1E8
        private void TargetUnitOptions_OptionChanged(TargetUnitOptions sender)
        {
        }

        // RVA: 0x219F328 Offset: 0x219F328
        private void OnEnable()
        {
            Pixelfactor.IP.UI.Screens.Test.KillOptionsGenerator.Refresh(this); // tail call
            return;
        }

        // RVA: 0x219F32C Offset: 0x219F32C
        private bool HasSectorHostiles()
        {
            if ((*(0x3B0C26F) & 1) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_219F368;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Any<Unit>()));
            *(0x3B0C26F) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_219F368:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_219F378;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_219F378:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_219F398;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_219F398:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_219F3AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_219F3AC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_219F428;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM8(x21 + 0x7FB) != 0) {
                x19 = t1;
                goto L_219F3E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            x19 = t1;
            L_219F3E0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_219F3F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_219F3F4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_219F428;
            Pixelfactor.IP.Testing.TestHelper.GetSectorHostiles(x19, MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8));
            return System.Linq.Enumerable.Any<object>(x0); // tail call
            L_219F428:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x219F1B4 Offset: 0x219F1B4
        public void Refresh()
        {
            if (this.TargetUnitOptions == 0) {
                x0 = this.TargetUnitOptions;
                goto L_219F1E4;
            }
            Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.Refresh(this.TargetUnitOptions);
            Pixelfactor.IP.UI.Screens.Test.KillOptionsGenerator.RefreshKillTargetUnitButton(this);
            Pixelfactor.IP.UI.Screens.Test.KillOptionsGenerator.RefreshKillTargetFactionUnitsButton(this);
            Pixelfactor.IP.UI.Screens.Test.KillOptionsGenerator.RefreshKillSectorHostilesButton(this); // tail call
            return;
            L_219F1E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x219F1EC Offset: 0x219F1EC
        private void RefreshKillTargetUnitButton()
        {
            if ((*(0x3B0C270) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_219F23C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT("Kill " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Kill current target" /* string literal */);
            *(0x3B0C270) = 1;
            L_219F23C:
            if (this.TargetUnitOptions == 0) goto L_219F324;
            t1 = Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.get_TargetUnitType(this.TargetUnitOptions);
            t2 = Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.GetTargetUnit(this.TargetUnitOptions, t1);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t2;
                x21 = this.KillTargetUnitButton;
                goto L_219F27C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t2;
            x21 = this.KillTargetUnitButton;
            L_219F27C:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if (x21 == 0) {
                x0 = t3;
                goto L_219F324;
            }
            UnityEngine.UI.Selectable.set_interactable(x21, (t3 & 1));
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) {
                x19 = this.KillTargetUnitButton;
                goto L_219F304;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x19 = this.KillTargetUnitButton;
                x21 = &slot("Kill " /* string literal */);
                goto L_219F2D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x19 = this.KillTargetUnitButton;
            x21 = &slot("Kill " /* string literal */);
            L_219F2D8:
            t5 = Pixelfactor.IP.Engine.UnitExtensions.GetFriendlyName(x20, 0);
            t6 = System.String.Concat(MEM64(x21), t5);
            goto L_219F310;
            L_219F304:
            L_219F310:
            Pixelfactor.IP.UI.Extensions.ButtonExtensions.SetText(x19, "Kill current target" /* string literal */); // tail call
            return;
            L_219F324:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x219F42C Offset: 0x219F42C
        private void RefreshKillTargetFactionUnitsButton()
        {
            if ((*(0x3B0C271) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_219F494;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Destroy " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" units" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Destroy faction units" /* string literal */);
            *(0x3B0C271) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_219F494:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_219F4A4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_219F4A4:
            if (*(0x3B067FB) != 0) {
                x23 = 0x3b06000;
                goto L_219F4C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x23 = 0x3b06000;
            L_219F4C4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_219F4D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_219F4D8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_219F6CC;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_HudTargetFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_219F50C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_219F50C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_219F5EC;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_219F530;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_219F530:
            if (MEM8(x23 + 0x7FB) != 0) goto L_219F54C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_219F54C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_219F560;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_219F560:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_219F6CC;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_HudTargetFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM8(x23 + 0x7FB) != 0) {
                x20 = t3;
                goto L_219F594;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            x20 = t3;
            L_219F594:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_219F5A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_219F5A8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_219F6CC;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = t4;
                goto L_219F5D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = t4;
            L_219F5D4:
            t5 = UnityEngine.Object.op_Inequality(x20, x21);
            x20 = t5;
            goto L_219F5F0;
            L_219F5EC:
            x20 = 0;
            L_219F5F0:
            if (this.DestroyTargetFactionUnitsButton == 0) {
                x0 = this.DestroyTargetFactionUnitsButton;
                goto L_219F6CC;
            }
            t6 = UnityEngine.Component.get_gameObject(this.DestroyTargetFactionUnitsButton);
            if (t6 == 0) {
                x0 = t6;
                goto L_219F6CC;
            }
            UnityEngine.GameObject.SetActive(t6, (x20 & 1));
            if ((x20 & 1) == 0) {
                x19 = this.DestroyTargetFactionUnitsButton;
                goto L_219F6A8;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = this.DestroyTargetFactionUnitsButton;
                goto L_219F628;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = this.DestroyTargetFactionUnitsButton;
            L_219F628:
            if (MEM8(x23 + 0x7FB) != 0) goto L_219F644;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_219F644:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_219F658;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_219F658:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_219F6CC;
            }
            t7 = Pixelfactor.IP.Engine.EngineASX.get_HudTargetFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t7 == 0) {
                x0 = t7;
                goto L_219F6CC;
            }
            t8 = Pixelfactor.IP.Engine.Factions.Faction.GetShortNameElseLong(t7);
            t9 = System.String.Concat("Destroy " /* string literal */, t8, " units" /* string literal */);
            goto L_219F6B4;
            L_219F6A8:
            L_219F6B4:
            Pixelfactor.IP.UI.Extensions.ButtonExtensions.SetText(x19, "Destroy faction units" /* string literal */); // tail call
            return;
            L_219F6CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x219F6D0 Offset: 0x219F6D0
        private void RefreshKillSectorHostilesButton()
        {
            if ((*(0x3B0C272) & 1) != 0) {
                x19 = this;
                goto L_219F714;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(" hostiles" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Kill " /* string literal */);
            *(0x3B0C272) = 1;
            L_219F714:
            if (this.KillSectorHostilesButton == 0) {
                x0 = this.KillSectorHostilesButton;
                goto L_219F7E0;
            }
            t1 = UnityEngine.Component.get_gameObject(this.KillSectorHostilesButton);
            t2 = Pixelfactor.IP.UI.Screens.Test.KillOptionsGenerator.HasSectorHostiles(t1);
            if (t1 == 0) {
                x0 = t2;
                goto L_219F7E0;
            }
            UnityEngine.GameObject.SetActive(t1, (t2 & 1));
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = this.KillSectorHostilesButton;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_219F75C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = this.KillSectorHostilesButton;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_219F75C:
            if (*(0x3B067FB) != 0) goto L_219F77C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_219F77C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_219F790;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_219F790:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_219F7E0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8) == 0) goto L_219F7E0;
            t3 = System.String.Concat("Kill " /* string literal */, MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8) + 0xB0), " hostiles" /* string literal */);
            Pixelfactor.IP.UI.Extensions.ButtonExtensions.SetText(x19, t3); // tail call
            return;
            L_219F7E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x219F7E4 Offset: 0x219F7E4
        private void DestroyTargetFactionUnitsButtonClick()
        {
            if ((*(0x3B0C273) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_219F888;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("{0:N0} unit(s) were killed" /* string literal */);
            *(0x3B0C273) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_219F888:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_219F8A0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_219F8A0:
            if (*(0x3B067FB) != 0) goto L_219F8C0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_219F8C0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_219F8D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_219F8D4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_219FAA4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_219FAA4;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178) == 0) goto L_219FAA4;
            if (MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178) + 0xA8) == 0) goto L_219FAA4;
            t1 = System.Linq.Enumerable.ToList<object>(MEM64(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178) + 0xA8) + 0x1F8));
            if (t1 == 0) {
                x0 = t1;
                goto L_219FAA4;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(t1);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t2;
            x22 = &slot("{0:N0} unit(s) were killed" /* string literal */);
            x23 = &slot(typeof(int));
            x24 = 0;
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            x27 = &slot(typeof(UnityEngine.Object));
            L_219F960:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_219F9E8;
            }
            if (MEM32(MEM64(x27) + 0xE0) != 0) goto L_219F984;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            L_219F984:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_219F960;
            }
            if (x20 == 0) {
                x0 = t4;
                goto L_219FAA0;
            }
            if (MEM8(x20 + 0x30) == 0) {
                x0 = t4;
                goto L_219F960;
            }
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x21 = MEM64(x20 + 0x90);
                goto L_219F9B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x21 = MEM64(x20 + 0x90);
            L_219F9B8:
            t5 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_219F960;
            }
            if (MEM64(x20 + 0x90) == 0) {
                x0 = MEM64(x20 + 0x90);
                goto L_219FAA8;
            }
            t6 = Pixelfactor.IP.Engine.DestructableUnit.KillAnonymously(MEM64(x20 + 0x90));
            x0 = t6;
            x24 = (x24 + (t6 & 1));
            goto L_219F960;
            L_219F9E8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_219F9F4:
            if (x24 < 1) goto L_219FA7C;
            if (*(0x3B067FC) != 0) goto L_219FA1C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_219FA1C:
            local_8 = x24;
            il2cpp_helper_0xB0EA88(MEM64(x23));
            t7 = System.String.Format(MEM64(x22), x0);
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x0 = t7;
                goto L_219FAA4;
            }
            Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), t7, 1, 0, 3, 0, 0x202);
            L_219FA7C:
            Pixelfactor.IP.UI.Screens.Test.KillOptionsGenerator.Refresh(this);
            return;
            L_219FAA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_219FAA4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_219FAA8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_219FAC8;
            L_219FAC8:
            if (x1 != 1) {
                x20 = x0;
                goto L_219FAFC;
            }
            t8 = __cxa_begin_catch(x0);
            t9 = __cxa_end_catch(t8);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t8) == 0) goto L_219F9F4;
            il2cpp_helper_0xAF5570(MEM64(t8));
            x20 = x0;
            L_219FAFC:
            x21 = 0;
            goto L_219FB08;
            L_219FB08:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_219FB20;
            _Unwind_Resume(x20);
            L_219FB20:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x219FB2C Offset: 0x219FB2C
        private void DestroyAsteroidsButtonClick()
        {
            if ((*(0x3B0C274) & 1) != 0) {
                x19 = this;
                goto L_219FB90;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.KillOptionsGenerator.<>c.<DestroyAsteroidsButtonClick>b__15_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Test.KillOptionsGenerator.<>c));
            IL2CPP_RUNTIME_CLASS_INIT("Destroy all asteroids" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Are you sure?" /* string literal */);
            *(0x3B0C274) = 1;
            L_219FB90:
            if (*(0x3B067FC) != 0) {
                x24 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.KillOptionsGenerator.<>c));
                goto L_219FBB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x24 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.KillOptionsGenerator.<>c));
            L_219FBB8:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                x20 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                x21 = &slot("Are you sure?" /* string literal */);
                goto L_219FBE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            x20 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
            x21 = &slot("Are you sure?" /* string literal */);
            L_219FBE8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x21 = MEM64(x21);
                x22 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_219FC54;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = MEM64(x21);
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler));
                goto L_219FC10;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x24);
            x21 = MEM64(x21);
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler));
            L_219FC10:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_219FC9C;
            Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Test.KillOptionsGenerator.<>c.<DestroyAsteroidsButtonClick>b__15_0()));
            MEM64(MEM64(MEM64(x24) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x24) + 0xB8) + 0x8), x0);
            x22 = x0;
            L_219FC54:
            if (x20 == 0) goto L_219FC9C;
            Pixelfactor.IP.UI.UIController.ShowMessageBox(x20, x21, 2, x22, 4, "Destroy all asteroids" /* string literal */, 0x202);
            Pixelfactor.IP.UI.Screens.Test.KillOptionsGenerator.Refresh(this); // tail call
            return;
            L_219FC9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x219FCA0 Offset: 0x219FCA0
        private void KillTargetUnitButtonClick()
        {
            if ((*(0x3B0C275) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_219FCE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(" was killed" /* string literal */);
            *(0x3B0C275) = 1;
            L_219FCE8:
            if (this.TargetUnitOptions == 0) goto L_219FE5C;
            t1 = Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.get_TargetUnitType(this.TargetUnitOptions);
            t2 = Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.GetTargetUnit(this.TargetUnitOptions, t1);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t2;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_219FD24;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t2;
            x21 = &slot(typeof(UnityEngine.Object));
            L_219FD24:
            t3 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t3 & 1) != 0) goto L_219FDC4;
            if (x20 == 0) {
                x0 = t3;
                goto L_219FE5C;
            }
            if (MEM8(x20 + 0x30) == 0) goto L_219FDC4;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = MEM64(x20 + 0x90);
                goto L_219FD58;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = MEM64(x20 + 0x90);
            L_219FD58:
            t4 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t4 & 1) != 0) goto L_219FDC4;
            t5 = Pixelfactor.IP.Engine.Unit.get_IsSameRootUnitAsPlayer(x20);
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x21 = t5;
                goto L_219FD98;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x21 = t5;
            L_219FD98:
            t6 = Pixelfactor.IP.Engine.UnitExtensions.GetFriendlyName(x20, 0);
            if (MEM64(x20 + 0x90) == 0) {
                x0 = t6;
                goto L_219FE5C;
            }
            Pixelfactor.IP.Engine.DestructableUnit.KillAnonymously(MEM64(x20 + 0x90));
            if ((x21 & 1) == 0) {
                x20 = t6;
                goto L_219FDD4;
            }
            L_219FDC4:
            return;
            L_219FDD4:
            if (*(0x3B067FC) != 0) {
                x22 = &slot(" was killed" /* string literal */);
                goto L_219FDFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x22 = &slot(" was killed" /* string literal */);
            L_219FDFC:
            t7 = System.String.Concat(x20, MEM64(x22));
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x0 = t7;
                goto L_219FE5C;
            }
            Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), t7, 1, 0, 3, 0, 0x202);
            Pixelfactor.IP.UI.Screens.Test.KillOptionsGenerator.Refresh(this); // tail call
            return;
            L_219FE5C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x219FE60 Offset: 0x219FE60
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
