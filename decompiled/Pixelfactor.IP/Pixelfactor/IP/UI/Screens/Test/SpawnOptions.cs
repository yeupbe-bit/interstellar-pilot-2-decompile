// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Test
// TypeDefIndex: 462
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Test
{
    public class SpawnOptions : MonoBehaviour
    {
        // ---- Fields ----
        public Button SpawnEveryShipButton; // 0x18
        public Button SpawnBanditHorde; // 0x20
        public Button SpawnEveryStationButton; // 0x28
        public Button SpawnPlayerFleet8SmallShipsButton; // 0x30
        public Button SpawnPlayerFleet8LargeShipsButton; // 0x38
        public Button SpawnPlayerMiningFleetButton; // 0x40
        public Button SpawnPlayerPropertyLowButton; // 0x48
        public Button SpawnPlayerPropertyMediumButton; // 0x50
        public Button SpawnPlayerPropertyHighButton; // 0x58
        public Button SpawnBanditHordeMultiSectorButton; // 0x60
        public Button SpawnAsteroidTypeA; // 0x68
        public Button SpawnAsteroidTypeH; // 0x70

        // ---- Methods ----

        // RVA: 0x21A1B18 Offset: 0x21A1B18
        private void Awake()
        {
            if ((*(0x3B0C285) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21A1BD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.SpawnOptions.SpawnAsteroidTypeAClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.SpawnOptions.SpawnAsteroidTypeHClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.SpawnOptions.SpawnBanditHordeClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.SpawnOptions.SpawnBanditHordeMultiSectorButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.SpawnOptions.SpawnEveryShipButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.SpawnOptions.SpawnEveryStationButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.SpawnOptions.SpawnPlayerFleet8LargeShipsButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.SpawnOptions.SpawnPlayerFleet8SmallShipsButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.SpawnOptions.SpawnPlayerMiningFleetButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.SpawnOptions.SpawnPlayerPropertyHighButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.SpawnOptions.SpawnPlayerPropertyLowButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.SpawnOptions.SpawnPlayerPropertyMediumButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0C285) = 1;
            L_21A1BD8:
            if (this.SpawnEveryShipButton == 0) goto L_21A1F4C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21A1F4C;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.SpawnOptions.SpawnEveryShipButtonClick()));
            if (MEM64(this.SpawnEveryShipButton + 0xF8) == 0) goto L_21A1F4C;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.SpawnEveryShipButton + 0xF8), x0);
            if (this.SpawnBanditHorde == 0) goto L_21A1F4C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21A1F4C;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.SpawnOptions.SpawnBanditHordeClick()));
            if (MEM64(this.SpawnBanditHorde + 0xF8) == 0) goto L_21A1F4C;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.SpawnBanditHorde + 0xF8), x0);
            if (this.SpawnBanditHordeMultiSectorButton == 0) goto L_21A1F4C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21A1F4C;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.SpawnOptions.SpawnBanditHordeMultiSectorButtonClick()));
            if (MEM64(this.SpawnBanditHordeMultiSectorButton + 0xF8) == 0) goto L_21A1F4C;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.SpawnBanditHordeMultiSectorButton + 0xF8), x0);
            if (this.SpawnEveryStationButton == 0) goto L_21A1F4C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21A1F4C;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.SpawnOptions.SpawnEveryStationButtonClick()));
            if (MEM64(this.SpawnEveryStationButton + 0xF8) == 0) goto L_21A1F4C;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.SpawnEveryStationButton + 0xF8), x0);
            if (this.SpawnPlayerFleet8SmallShipsButton == 0) goto L_21A1F4C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21A1F4C;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.SpawnOptions.SpawnPlayerFleet8SmallShipsButtonClick()));
            if (MEM64(this.SpawnPlayerFleet8SmallShipsButton + 0xF8) == 0) goto L_21A1F4C;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.SpawnPlayerFleet8SmallShipsButton + 0xF8), x0);
            if (this.SpawnPlayerFleet8LargeShipsButton == 0) goto L_21A1F4C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21A1F4C;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.SpawnOptions.SpawnPlayerFleet8LargeShipsButtonClick()));
            if (MEM64(this.SpawnPlayerFleet8LargeShipsButton + 0xF8) == 0) goto L_21A1F4C;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.SpawnPlayerFleet8LargeShipsButton + 0xF8), x0);
            if (this.SpawnPlayerMiningFleetButton == 0) goto L_21A1F4C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21A1F4C;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.SpawnOptions.SpawnPlayerMiningFleetButtonClick()));
            if (MEM64(this.SpawnPlayerMiningFleetButton + 0xF8) == 0) goto L_21A1F4C;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.SpawnPlayerMiningFleetButton + 0xF8), x0);
            if (this.SpawnPlayerPropertyLowButton == 0) goto L_21A1F4C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21A1F4C;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.SpawnOptions.SpawnPlayerPropertyLowButtonClick()));
            if (MEM64(this.SpawnPlayerPropertyLowButton + 0xF8) == 0) goto L_21A1F4C;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.SpawnPlayerPropertyLowButton + 0xF8), x0);
            if (this.SpawnPlayerPropertyMediumButton == 0) goto L_21A1F4C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21A1F4C;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.SpawnOptions.SpawnPlayerPropertyMediumButtonClick()));
            if (MEM64(this.SpawnPlayerPropertyMediumButton + 0xF8) == 0) goto L_21A1F4C;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.SpawnPlayerPropertyMediumButton + 0xF8), x0);
            if (this.SpawnPlayerPropertyHighButton == 0) goto L_21A1F4C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21A1F4C;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.SpawnOptions.SpawnPlayerPropertyHighButtonClick()));
            if (MEM64(this.SpawnPlayerPropertyHighButton + 0xF8) == 0) goto L_21A1F4C;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.SpawnPlayerPropertyHighButton + 0xF8), x0);
            if (this.SpawnAsteroidTypeA == 0) goto L_21A1F4C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21A1F4C;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.SpawnOptions.SpawnAsteroidTypeAClick()));
            if (MEM64(this.SpawnAsteroidTypeA + 0xF8) == 0) goto L_21A1F4C;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.SpawnAsteroidTypeA + 0xF8), x0);
            if (this.SpawnAsteroidTypeH == 0) goto L_21A1F4C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21A1F4C;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.SpawnOptions.SpawnAsteroidTypeHClick()));
            if (MEM64(this.SpawnAsteroidTypeH + 0xF8) == 0) goto L_21A1F4C;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.SpawnAsteroidTypeH + 0xF8), x0); // tail call
            return;
            L_21A1F4C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21A1F50 Offset: 0x21A1F50
        private void SpawnAsteroidTypeAClick()
        {
            if ((*(0x3B0C286) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_21A1F80;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0C286) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_21A1F80:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_21A1F90;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_21A1F90:
            if (*(0x3B07B16) != 0) goto L_21A1FB0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_21A1FB0:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_21A1FC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_21A1FC4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21A1FF0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) == 0) goto L_21A1FF0;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) + 0x198) == 0) goto L_21A1FF0;
            Pixelfactor.IP.UI.Screens.Test.SpawnOptions.SpawnAsteroid(x0, MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) + 0x198) + 0xC8)); // tail call
            return;
            L_21A1FF0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21A23E8 Offset: 0x21A23E8
        private void SpawnAsteroidTypeHClick()
        {
            if ((*(0x3B0C287) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_21A2418;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0C287) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_21A2418:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_21A2428;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_21A2428:
            if (*(0x3B07B16) != 0) goto L_21A2448;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_21A2448:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_21A245C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_21A245C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21A2488;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) == 0) goto L_21A2488;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) + 0x190) == 0) goto L_21A2488;
            Pixelfactor.IP.UI.Screens.Test.SpawnOptions.SpawnAsteroid(x0, MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) + 0x190) + 0xC8)); // tail call
            return;
            L_21A2488:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21A1FF4 Offset: 0x21A1FF4
        private void SpawnAsteroid(Unit prefab)
        {
            if ((*(0x3B0C288) & 1) != 0) {
                x1 = prefab;
                x19 = prefab;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21A209C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
            IL2CPP_RUNTIME_CLASS_INIT("Asteroid has been spawned in current sector" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Failed to spawn asteroid" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Failed to find position to spawn asteroid" /* string literal */);
            *(0x3B0C288) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21A209C:
            local_0 = 0;
            local_8 = 0;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_21A20B0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_21A20B0:
            if (*(0x3B067FB) != 0) {
                x23 = 0x3b06000;
                goto L_21A20D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x23 = 0x3b06000;
            L_21A20D0:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_21A20E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_21A20E4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21A23E4;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            Pixelfactor.IP.Testing.Spawning.SpawnUtils.GetSpawnSectorPositionFromLocalUnit(t1, 0);
            if (MEM8(x23 + 0x7FB) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                goto L_21A2130;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            f10 = f2;
            f8 = f0;
            f9 = f1;
            L_21A2130:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_21A2144;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_21A2144:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21A23E4;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_21A216C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_21A216C:
            if (*(0x3B07B16) != 0) {
                x24 = 0x3b07000;
                goto L_21A218C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x24 = 0x3b07000;
            L_21A218C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21A21A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21A21A0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21A23E4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_21A23E4;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x218) == 0) goto L_21A23E4;
            if (MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x218) + 0x78) == 0) goto L_21A23E4;
            if (MEM8(x24 + 0xB16) != 0) {
                f11 = MEM32(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x218) + 0x78) + 0x20);
                goto L_21A21E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x24 + 0xB16) = 1;
            f11 = MEM32(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x218) + 0x78) + 0x20);
            x0 = MEM64(x21);
            L_21A21E4:
            if (MEM32(x0 + 0xE0) != 0) goto L_21A21F4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x21);
            L_21A21F4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21A23E4;
            if (MEM32(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder) + 0xE0) != 0) {
                x21 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2C4);
                goto L_21A221C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
            x21 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2C4);
            L_21A221C:
            t2 = Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder.FindSectorPositionOrNull(x20, x21, 4, 0, x4);
            local_0 = t2;
            local_8 = x1;
            if ((t2 & 0xff) == 0) goto L_21A2358;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_21A225C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_21A225C:
            if (MEM8(x23 + 0x7FB) != 0) goto L_21A2278;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_21A2278:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_21A228C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_21A228C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21A23E4;
            System.Nullable<Vector3>.get_Value(sp);
            t3 = Pixelfactor.IP.Testing.Spawning.SpawnUtils.TrySpawnUnit(prefab, MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8), 0, 1, 0, 0, 0);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t3;
                goto L_21A22F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t3;
            L_21A22F0:
            t4 = UnityEngine.Object.op_Inequality(x19, 0);
            if (*(0x3B067FC) != 0) {
                x19 = t4;
                goto L_21A2324;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x19 = t4;
            L_21A2324:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_21A23E4;
            }
            if ((x19 & 1) == 0) {
                x0 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_21A239C;
            }
            Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), "Asteroid has been spawned in current sector" /* string literal */);
            goto L_21A23C4;
            L_21A2358:
            if (*(0x3B067FC) != 0) goto L_21A2378;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21A2378:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_21A23E4;
            }
            x0 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
            x8 = &slot("Failed to find position to spawn asteroid" /* string literal */);
            goto L_21A23A4;
            L_21A239C:
            x8 = &slot("Failed to spawn asteroid" /* string literal */);
            L_21A23A4:
            Pixelfactor.IP.UI.UIController.ShowMessageBox(x0, MEM64(x8), 1, 0, 1, 0, 0x202);
            L_21A23C4:
            return;
            L_21A23E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21A248C Offset: 0x21A248C
        private void SpawnPlayerPropertyLowButtonClick()
        {
            if ((*(0x3B0C289) & 1) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21A24BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0C289) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21A24BC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_21A24CC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_21A24CC:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_21A24EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_21A24EC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21A2500;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21A2500:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21A25A0;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM8(x21 + 0x7FB) != 0) {
                x19 = t1;
                goto L_21A2534;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            x19 = t1;
            L_21A2534:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21A2548;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21A2548:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21A25A0;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalPlayerSector(MEM64(MEM64(x0 + 0xB8) + 0x10));
            t3 = Pixelfactor.IP.Testing.Spawning.SpawnUtils.SpawnPropertyEverywhere(x19, t2, 5, 4, 0x14, 0, x6, x7);
            Pixelfactor.IP.UI.Screens.Test.SpawnOptions.ReportOnSpawnPlayerUnits(t3, t3); // tail call
            return;
            L_21A25A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21A288C Offset: 0x21A288C
        private void SpawnPlayerPropertyMediumButtonClick()
        {
            if ((*(0x3B0C28A) & 1) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21A28BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0C28A) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21A28BC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_21A28CC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_21A28CC:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_21A28EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_21A28EC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21A2900;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21A2900:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21A29A0;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM8(x21 + 0x7FB) != 0) {
                x19 = t1;
                goto L_21A2934;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            x19 = t1;
            L_21A2934:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21A2948;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21A2948:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21A29A0;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalPlayerSector(MEM64(MEM64(x0 + 0xB8) + 0x10));
            t3 = Pixelfactor.IP.Testing.Spawning.SpawnUtils.SpawnPropertyEverywhere(x19, t2, 5, 4, 0x14, 0, x6, x7);
            Pixelfactor.IP.UI.Screens.Test.SpawnOptions.ReportOnSpawnPlayerUnits(t3, t3); // tail call
            return;
            L_21A29A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21A25A4 Offset: 0x21A25A4
        private void ReportOnSpawnPlayerUnits(List<Unit> units)
        {
            if ((*(0x3B0C28B) & 1) != 0) {
                x0 = this;
                x1 = units;
                x19 = units;
                goto L_21A2640;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Count<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Unit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.SpawnOptions.<>c.<ReportOnSpawnPlayerUnits>b__18_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.SpawnOptions.<>c.<ReportOnSpawnPlayerUnits>b__18_1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Test.SpawnOptions.<>c));
            IL2CPP_RUNTIME_CLASS_INIT("No units were spawned. It's possible there are too many units already" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Spawned {0} stations and {1} ships" /* string literal */);
            *(0x3B0C28B) = 1;
            L_21A2640:
            if (units == 0) goto L_21A2888;
            if (*(0x3B067FC) != 0) {
                x21 = MEM32(units + 0x18);
                goto L_21A2668;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x21 = MEM32(units + 0x18);
            L_21A2668:
            if (x21 == 0) {
                x20 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_21A2840;
            }
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.Test.SpawnOptions.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.Screens.Test.SpawnOptions.<>c);
                x20 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                x21 = &slot("Spawned {0} stations and {1} ships" /* string literal */);
                x25 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.SpawnOptions.<>c));
                goto L_21A26A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.Test.SpawnOptions.<>c));
            x0 = typeof(Pixelfactor.IP.UI.Screens.Test.SpawnOptions.<>c);
            x20 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
            x21 = &slot("Spawned {0} stations and {1} ships" /* string literal */);
            x25 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.SpawnOptions.<>c));
            L_21A26A4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x21 = MEM64(x21);
                x22 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                x26 = &slot(typeof(System.Func<Unit, bool>));
                goto L_21A2710;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = MEM64(x21);
                x26 = &slot(typeof(System.Func<Unit, bool>));
                goto L_21A26CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x25);
            x21 = MEM64(x21);
            x26 = &slot(typeof(System.Func<Unit, bool>));
            L_21A26CC:
            il2cpp_helper_0xB0EBB0(MEM64(x26));
            if (x0 == 0) goto L_21A2888;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Test.SpawnOptions.<>c.<ReportOnSpawnPlayerUnits>b__18_0()));
            MEM64(MEM64(MEM64(x25) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x25) + 0xB8) + 0x8), x0);
            x22 = x0;
            L_21A2710:
            t1 = System.Linq.Enumerable.Count<object>(units, x22);
            local_c = t1;
            il2cpp_helper_0xB0EA88(typeof(int));
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x22 = x0;
                x27 = &slot(typeof(int));
                x28 = &slot(methodof(System.Linq.Enumerable.Count<Unit>()));
                x8 = MEM64(x25);
                goto L_21A2760;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x22 = x0;
            x27 = &slot(typeof(int));
            x28 = &slot(methodof(System.Linq.Enumerable.Count<Unit>()));
            x8 = MEM64(x25);
            L_21A2760:
            if (MEM64(MEM64(x8 + 0xB8) + 0x10) != 0) {
                x23 = MEM64(MEM64(x8 + 0xB8) + 0x10);
                goto L_21A27C4;
            }
            if (MEM32(x8 + 0xE0) != 0) goto L_21A2780;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x8 = MEM64(x25);
            L_21A2780:
            il2cpp_helper_0xB0EBB0(MEM64(x26));
            if (x0 == 0) goto L_21A2888;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Test.SpawnOptions.<>c.<ReportOnSpawnPlayerUnits>b__18_1()));
            MEM64(MEM64(MEM64(x25) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x25) + 0xB8) + 0x10), x0);
            x23 = x0;
            L_21A27C4:
            t2 = System.Linq.Enumerable.Count<object>(units, x23);
            local_8 = t2;
            il2cpp_helper_0xB0EA88(MEM64(x27));
            t3 = System.String.Format(x21, x22, x0);
            if (x20 == 0) {
                x0 = t3;
                goto L_21A2888;
            }
            Pixelfactor.IP.UI.UIController.ShowMessageBox(x20, t3, 1, 0, 5, 0, 0x202);
            return;
            L_21A2840:
            if (x20 == 0) goto L_21A2888;
            Pixelfactor.IP.UI.UIController.ShowMessageBox(x20, "No units were spawned. It's possible there are too many units already" /* string literal */, 1, 0, 1, 0, 0x202); // tail call
            return;
            L_21A2888:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21A29A4 Offset: 0x21A29A4
        private void SpawnPlayerPropertyHighButtonClick()
        {
            if ((*(0x3B0C28C) & 1) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21A29D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0C28C) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21A29D4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_21A29E4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_21A29E4:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_21A2A04;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_21A2A04:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21A2A18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21A2A18:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21A2AB4;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM8(x21 + 0x7FB) != 0) {
                x19 = t1;
                goto L_21A2A4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            x19 = t1;
            L_21A2A4C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21A2A60;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21A2A60:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21A2AB4;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalPlayerSector(MEM64(MEM64(x0 + 0xB8) + 0x10));
            t3 = Pixelfactor.IP.Testing.Spawning.SpawnUtils.SpawnPropertyEverywhere(x19, t2, 5, 4, 0x14, 0, x6, x7);
            Pixelfactor.IP.UI.Screens.Test.SpawnOptions.ReportOnSpawnPlayerUnits(t3, t3); // tail call
            return;
            L_21A2AB4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21A2AB8 Offset: 0x21A2AB8
        private void SpawnEveryShipButtonClick()
        {
            if ((*(0x3B0C28D) & 1) != 0) goto L_21A2AF0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT("{0} ships were spawned in current sector" /* string literal */);
            *(0x3B0C28D) = 1;
            L_21A2AF0:
            t1 = Pixelfactor.IP.Testing.Spawning.SpawnUtils.SpawnEveryShip();
            if (*(0x3B067FC) != 0) {
                x20 = t1;
                x21 = &slot("{0} ships were spawned in current sector" /* string literal */);
                x22 = &slot(typeof(int));
                goto L_21A2B2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x20 = t1;
            x21 = &slot("{0} ships were spawned in current sector" /* string literal */);
            x22 = &slot(typeof(int));
            L_21A2B2C:
            local_c = x20;
            il2cpp_helper_0xB0EA88(MEM64(x22));
            t2 = System.String.Format(MEM64(x21), x0);
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x0 = t2;
                goto L_21A2B88;
            }
            Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), t2);
            return;
            L_21A2B88:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21A2B8C Offset: 0x21A2B8C
        private void SpawnBanditHordeClick()
        {
            if ((*(0x3B0C28E) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21A2BD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT("{0} ships were spawned in current sector" /* string literal */);
            *(0x3B0C28E) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21A2BD8:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_21A2BE8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_21A2BE8:
            if (*(0x3B067FB) != 0) goto L_21A2C08;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21A2C08:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_21A2C1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_21A2C1C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21A2CD0;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalPlayerSector(MEM64(MEM64(x0 + 0xB8) + 0x10));
            t2 = Pixelfactor.IP.Testing.Spawning.SpawnUtils.SpawnBanditHordesAtRandomSectorPositions(t1, 2, 5);
            if (*(0x3B067FC) != 0) {
                x20 = t2;
                x21 = &slot("{0} ships were spawned in current sector" /* string literal */);
                x22 = &slot(typeof(int));
                goto L_21A2C74;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x20 = t2;
            x21 = &slot("{0} ships were spawned in current sector" /* string literal */);
            x22 = &slot(typeof(int));
            L_21A2C74:
            local_c = x20;
            il2cpp_helper_0xB0EA88(MEM64(x22));
            t3 = System.String.Format(MEM64(x21), x0);
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x0 = t3;
                goto L_21A2CD0;
            }
            Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), t3);
            return;
            L_21A2CD0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21A2CD4 Offset: 0x21A2CD4
        private void SpawnBanditHordeMultiSectorButtonClick()
        {
            if ((*(0x3B0C28F) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21A2D5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT("{0} ships were spawned in different sectors" /* string literal */);
            *(0x3B0C28F) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21A2D5C:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_21A2D74;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_21A2D74:
            if (*(0x3B067FB) != 0) goto L_21A2D94;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21A2D94:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_21A2DA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_21A2DA8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21A2ED4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8);
                goto L_21A2ED4;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8));
            f8 = *(0x2B421DC);
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            x21 = &slot("{0} ships were spawned in different sectors" /* string literal */);
            x22 = &slot(typeof(int));
            x23 = 0;
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            L_21A2DFC:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_21A2E40;
            }
            t3 = UnityEngine.Random.get_value();
            if (x23 == 0) goto L_21A2E24;
            if (t3 >= 0) goto L_21A2DFC;
            L_21A2E24:
            t4 = Pixelfactor.IP.Testing.Spawning.SpawnUtils.SpawnBanditHordesAtRandomSectorPositions(x19, 2, 5);
            x0 = t4;
            x23 = (t4 + x23);
            goto L_21A2DFC;
            L_21A2E40:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_21A2E4C:
            if (*(0x3B067FC) != 0) goto L_21A2E6C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21A2E6C:
            local_4 = x23;
            il2cpp_helper_0xB0EA88(MEM64(x22));
            t5 = System.String.Format(MEM64(x21), x0);
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x0 = t5;
                goto L_21A2ED4;
            }
            Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), t5);
            return;
            L_21A2ED4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_21A2EE0;
            L_21A2EE0:
            if (x1 != 1) {
                x19 = x0;
                goto L_21A2F14;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t6) == 0) goto L_21A2E4C;
            il2cpp_helper_0xAF5570(MEM64(t6));
            x19 = x0;
            L_21A2F14:
            x20 = 0;
            goto L_21A2F20;
            L_21A2F20:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_21A2F38;
            _Unwind_Resume(x19);
            L_21A2F38:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x21A2F44 Offset: 0x21A2F44
        private void SpawnEveryStationButtonClick()
        {
            if ((*(0x3B0C290) & 1) != 0) goto L_21A2F7C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT("{0} stations were spawned in current sector" /* string literal */);
            *(0x3B0C290) = 1;
            L_21A2F7C:
            t1 = Pixelfactor.IP.Testing.Spawning.SpawnUtils.SpawnEveryStation();
            if (*(0x3B067FC) != 0) {
                x20 = t1;
                x21 = &slot("{0} stations were spawned in current sector" /* string literal */);
                x22 = &slot(typeof(int));
                goto L_21A2FB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x20 = t1;
            x21 = &slot("{0} stations were spawned in current sector" /* string literal */);
            x22 = &slot(typeof(int));
            L_21A2FB8:
            local_c = x20;
            il2cpp_helper_0xB0EA88(MEM64(x22));
            t2 = System.String.Format(MEM64(x21), x0);
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x0 = t2;
                goto L_21A3014;
            }
            Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), t2);
            return;
            L_21A3014:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21A3018 Offset: 0x21A3018
        private void SpawnPlayerFleet8SmallShipsButtonClick()
        {
            if ((*(0x3B0C291) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21A3074;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT("{0} ships were spawned in current sector" /* string literal */);
            *(0x3B0C291) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21A3074:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_21A3084;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_21A3084:
            if (*(0x3B067FB) != 0) {
                x22 = 0x3b06000;
                goto L_21A30A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x22 = 0x3b06000;
            L_21A30A4:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_21A30B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_21A30B8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21A329C;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM8(x22 + 0x7FB) != 0) {
                x20 = t1;
                goto L_21A30EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            x20 = t1;
            L_21A30EC:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_21A3100;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_21A3100:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21A329C;
            if (MEM8(x22 + 0x7FB) != 0) {
                x21 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
                goto L_21A312C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x22 + 0x7FB) = 1;
            x0 = MEM64(x19);
            x21 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
            L_21A312C:
            if (MEM32(x0 + 0xE0) != 0) goto L_21A313C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x19);
            L_21A313C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21A329C;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t2 == 0) {
                x0 = t2;
                goto L_21A329C;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(t2) + 0x1B8))(t2, MEM64(MEM64(t2) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (MEM8(x22 + 0x7FB) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                goto L_21A3188;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            f10 = f2;
            f8 = f0;
            f9 = f1;
            L_21A3188:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_21A319C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_21A319C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21A329C;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t4 == 0) {
                x0 = t4;
                goto L_21A329C;
            }
            t5 = UnityEngine.Component.get_transform(t4);
            if (t5 == 0) {
                x0 = t5;
                goto L_21A329C;
            }
            UnityEngine.Transform.get_forward(t5);
            Pixelfactor.IP.Testing.Spawning.SpawnUtils.SpawnFleetWithSmallUnits(x20, x21, 8, 0);
            if (*(0x3B067FC) != 0) {
                x22 = &slot("{0} ships were spawned in current sector" /* string literal */);
                x23 = &slot(typeof(int));
                x24 = 8;
                goto L_21A3230;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x22 = &slot("{0} ships were spawned in current sector" /* string literal */);
            x23 = &slot(typeof(int));
            x24 = 8;
            L_21A3230:
            local_c = x24;
            il2cpp_helper_0xB0EA88(MEM64(x23));
            t6 = System.String.Format(MEM64(x22), x0);
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x0 = t6;
                goto L_21A329C;
            }
            Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), t6);
            return;
            L_21A329C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21A32A0 Offset: 0x21A32A0
        private void SpawnPlayerFleet8LargeShipsButtonClick()
        {
            if ((*(0x3B0C292) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21A32FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT("{0} ships were spawned in current sector" /* string literal */);
            *(0x3B0C292) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21A32FC:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_21A330C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_21A330C:
            if (*(0x3B067FB) != 0) {
                x22 = 0x3b06000;
                goto L_21A332C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x22 = 0x3b06000;
            L_21A332C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_21A3340;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_21A3340:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21A3524;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM8(x22 + 0x7FB) != 0) {
                x20 = t1;
                goto L_21A3374;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            x20 = t1;
            L_21A3374:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_21A3388;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_21A3388:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21A3524;
            if (MEM8(x22 + 0x7FB) != 0) {
                x21 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
                goto L_21A33B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x22 + 0x7FB) = 1;
            x0 = MEM64(x19);
            x21 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
            L_21A33B4:
            if (MEM32(x0 + 0xE0) != 0) goto L_21A33C4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x19);
            L_21A33C4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21A3524;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t2 == 0) {
                x0 = t2;
                goto L_21A3524;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(t2) + 0x1B8))(t2, MEM64(MEM64(t2) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (MEM8(x22 + 0x7FB) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                goto L_21A3410;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            f10 = f2;
            f8 = f0;
            f9 = f1;
            L_21A3410:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_21A3424;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_21A3424:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21A3524;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t4 == 0) {
                x0 = t4;
                goto L_21A3524;
            }
            t5 = UnityEngine.Component.get_transform(t4);
            if (t5 == 0) {
                x0 = t5;
                goto L_21A3524;
            }
            UnityEngine.Transform.get_forward(t5);
            Pixelfactor.IP.Testing.Spawning.SpawnUtils.SpawnFleetWithLargerUnits(x20, x21, 8, 0);
            if (*(0x3B067FC) != 0) {
                x22 = &slot("{0} ships were spawned in current sector" /* string literal */);
                x23 = &slot(typeof(int));
                x24 = 8;
                goto L_21A34B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x22 = &slot("{0} ships were spawned in current sector" /* string literal */);
            x23 = &slot(typeof(int));
            x24 = 8;
            L_21A34B8:
            local_c = x24;
            il2cpp_helper_0xB0EA88(MEM64(x23));
            t6 = System.String.Format(MEM64(x22), x0);
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x0 = t6;
                goto L_21A3524;
            }
            Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), t6);
            return;
            L_21A3524:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21A3528 Offset: 0x21A3528
        private void SpawnPlayerMiningFleetButtonClick()
        {
            if ((*(0x3B0C293) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21A3584;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT("{0} ships were spawned in current sector" /* string literal */);
            *(0x3B0C293) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21A3584:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_21A3594;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_21A3594:
            if (*(0x3B067FB) != 0) {
                x22 = 0x3b06000;
                goto L_21A35B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x22 = 0x3b06000;
            L_21A35B4:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_21A35C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_21A35C8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21A37AC;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM8(x22 + 0x7FB) != 0) {
                x20 = t1;
                goto L_21A35FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            x20 = t1;
            L_21A35FC:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_21A3610;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_21A3610:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21A37AC;
            if (MEM8(x22 + 0x7FB) != 0) {
                x21 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
                goto L_21A363C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x22 + 0x7FB) = 1;
            x0 = MEM64(x19);
            x21 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
            L_21A363C:
            if (MEM32(x0 + 0xE0) != 0) goto L_21A364C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x19);
            L_21A364C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21A37AC;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t2 == 0) {
                x0 = t2;
                goto L_21A37AC;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(t2) + 0x1B8))(t2, MEM64(MEM64(t2) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (MEM8(x22 + 0x7FB) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                goto L_21A3698;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            f10 = f2;
            f8 = f0;
            f9 = f1;
            L_21A3698:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_21A36AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_21A36AC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21A37AC;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t4 == 0) {
                x0 = t4;
                goto L_21A37AC;
            }
            t5 = UnityEngine.Component.get_transform(t4);
            if (t5 == 0) {
                x0 = t5;
                goto L_21A37AC;
            }
            UnityEngine.Transform.get_forward(t5);
            Pixelfactor.IP.Testing.Spawning.SpawnUtils.SpawnFleetWithLargerMiningUnits(x20, x21, 8, 0);
            if (*(0x3B067FC) != 0) {
                x22 = &slot("{0} ships were spawned in current sector" /* string literal */);
                x23 = &slot(typeof(int));
                x24 = 8;
                goto L_21A3740;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x22 = &slot("{0} ships were spawned in current sector" /* string literal */);
            x23 = &slot(typeof(int));
            x24 = 8;
            L_21A3740:
            local_c = x24;
            il2cpp_helper_0xB0EA88(MEM64(x23));
            t6 = System.String.Format(MEM64(x22), x0);
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x0 = t6;
                goto L_21A37AC;
            }
            Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), t6);
            return;
            L_21A37AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21A37B0 Offset: 0x21A37B0
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
