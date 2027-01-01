// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Scenarios
// TypeDefIndex: 1002
// ============================================================================
namespace Pixelfactor.IP.Scenarios
{
    public class WorldUnitDebrisSeeder : MonoBehaviour
    {
        // ---- Fields ----
        public float ChanceOfNewGameShipDebris; // 0x18
        private WorldBase world; // 0x20
        public UnitClass[] NewGameShipDebrisClasses; // 0x28

        // ---- Methods ----

        // RVA: 0x1EDA348 Offset: 0x1EDA348
        private void Awake()
        {
            if ((*(0x3B0A8E9) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                x22 = &slot(methodof(Pixelfactor.IP.ComponentExtensions.FindInParents<WorldBase>()));
                goto L_1EDA3C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.ComponentExtensions.FindInParents<WorldBase>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldBase.NewGameHandler));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Scenarios.WorldUnitDebrisSeeder.world_NewGame()));
            IL2CPP_RUNTIME_CLASS_INIT("WorldUnitDebrisSeeder expects parent world object" /* string literal */);
            *(0x3B0A8E9) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            x22 = &slot(methodof(Pixelfactor.IP.ComponentExtensions.FindInParents<WorldBase>()));
            L_1EDA3C4:
            t1 = Pixelfactor.IP.ComponentExtensions.FindInParents<object>(this);
            this.world = t1;
            IL2CPP_WRITE_BARRIER((this + 0x20), t1);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = (this + 0x20);
                x21 = MEM64((this + 0x20));
                goto L_1EDA3F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = (this + 0x20);
            x21 = MEM64((this + 0x20));
            L_1EDA3F8:
            t2 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t2 & 1) == 0) goto L_1EDA448;
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = &slot("WorldUnitDebrisSeeder expects parent world object" /* string literal */);
                goto L_1EDA42C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = &slot("WorldUnitDebrisSeeder expects parent world object" /* string literal */);
            L_1EDA42C:
            UnityEngine.Debug.LogError(MEM64(x20), this); // tail call
            return;
            L_1EDA448:
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.WorldBase.NewGameHandler));
            if (x0 == 0) goto L_1EDA49C;
            Pixelfactor.IP.Engine.WorldBase.NewGameHandler.ctor(x0, this, methodof(Pixelfactor.IP.Scenarios.WorldUnitDebrisSeeder.world_NewGame()));
            if (MEM64(x20) == 0) goto L_1EDA49C;
            Pixelfactor.IP.Engine.WorldBase.add_NewGame(MEM64(x20), x0); // tail call
            return;
            L_1EDA49C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EDA4A0 Offset: 0x1EDA4A0
        private void world_NewGame(WorldBase sender)
        {
            if ((*(0x3B0A8EA) & 1) != 0) {
                x1 = sender;
                x19 = this;
                x20 = sender;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.WorldBase.NewGameHandler));
                goto L_1EDA520;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldBase.NewGameHandler));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Scenarios.WorldUnitDebrisSeeder.world_NewGame()));
            *(0x3B0A8EA) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.WorldBase.NewGameHandler));
            L_1EDA520:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1EDA614;
            Pixelfactor.IP.Engine.WorldBase.NewGameHandler.ctor(x0, this, methodof(Pixelfactor.IP.Scenarios.WorldUnitDebrisSeeder.world_NewGame()));
            if (sender == 0) {
                x21 = x0;
                goto L_1EDA614;
            }
            Pixelfactor.IP.Engine.WorldBase.remove_NewGame(sender, x0);
            if (this.world == 0) {
                x21 = x0;
                goto L_1EDA614;
            }
            if (MEM64(this.world + 0xE0) == 0) {
                x21 = x0;
                goto L_1EDA614;
            }
            if (MEM64(MEM64(this.world + 0xE0) + 0x5A8) == 0) {
                x0 = MEM64(MEM64(this.world + 0xE0) + 0x5A8);
                x21 = x0;
                goto L_1EDA614;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(this.world + 0xE0) + 0x5A8));
            f8 = ?;
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            L_1EDA5A4:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1EDA5EC;
            }
            UnityEngine.Random.get_value();
            if (sender == 0) goto L_1EDA610;
            t3 = powf(f0, (f8 - MEM32(sender + 0xC0)));
            if (t3 >= 0) goto L_1EDA5A4;
            Pixelfactor.IP.Scenarios.WorldUnitDebrisSeeder.CreateShipDebris(this, sender);
            goto L_1EDA5A4;
            L_1EDA5EC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1EDA5F8:
            return;
            L_1EDA610:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EDA614:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1EDA624;
            L_1EDA624:
            if (x1 != 1) {
                x19 = x0;
                goto L_1EDA658;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) == 0) goto L_1EDA5F8;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x19 = x0;
            L_1EDA658:
            x20 = 0;
            goto L_1EDA664;
            L_1EDA664:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1EDA67C;
            _Unwind_Resume(x19);
            L_1EDA67C:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1EDA688 Offset: 0x1EDA688
        private void CreateShipDebris(Sector sector)
        {
            if ((*(0x3B0A8EB) & 1) != 0) {
                x1 = sector;
                x19 = sector;
                x20 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1EDA6C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0A8EB) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1EDA6C4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1EDA6D4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1EDA6D4:
            if (*(0x3B07B16) != 0) goto L_1EDA6F4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1EDA6F4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1EDA708;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1EDA708:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1EDA74C;
            Pixelfactor.IP.Engine.SectorExtensions.GetRandomSafeDeploymentSectorPosition(sector, MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2D4), 0, x3, x4);
            Pixelfactor.IP.Scenarios.WorldUnitDebrisSeeder.CreateShipDebris(this, sector, x2); // tail call
            return;
            L_1EDA74C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EDA750 Offset: 0x1EDA750
        private void CreateShipDebris(Sector sector, Vector3 sectorPosition)
        {
            if ((*(0x3B0A8EC) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x19 = sector;
                x2 = sectorPosition;
                x20 = this;
                x21 = &slot(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<UnitClass>()));
                x25 = &slot(typeof(UnityEngine.Object));
                goto L_1EDA7F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<CargoClass>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<UnitClass>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<CargoClass>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<CargoClass, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Scenarios.WorldUnitDebrisSeeder.<>c.<CreateShipDebris>b__6_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Scenarios.WorldUnitDebrisSeeder.<>c));
            *(0x3B0A8EC) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            x21 = &slot(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<UnitClass>()));
            x25 = &slot(typeof(UnityEngine.Object));
            L_1EDA7F8:
            t1 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(this.NewGameShipDebrisClasses);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = t1;
                goto L_1EDA81C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = t1;
            L_1EDA81C:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1EDA9AC;
            if (this.world == 0) {
                x0 = t2;
                goto L_1EDA9CC;
            }
            if (MEM64(this.world + 0xE0) == 0) {
                x0 = t2;
                goto L_1EDA9CC;
            }
            if (MEM32(typeof(Pixelfactor.IP.Scenarios.WorldUnitDebrisSeeder.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Scenarios.WorldUnitDebrisSeeder.<>c);
                x22 = MEM64(MEM64(this.world + 0xE0) + 0x360);
                x26 = &slot(typeof(Pixelfactor.IP.Scenarios.WorldUnitDebrisSeeder.<>c));
                goto L_1EDA860;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Scenarios.WorldUnitDebrisSeeder.<>c));
            x0 = typeof(Pixelfactor.IP.Scenarios.WorldUnitDebrisSeeder.<>c);
            x22 = MEM64(MEM64(this.world + 0xE0) + 0x360);
            x26 = &slot(typeof(Pixelfactor.IP.Scenarios.WorldUnitDebrisSeeder.<>c));
            L_1EDA860:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x23 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1EDA8C8;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x23 = &slot(typeof(System.Func<CargoClass, bool>));
                goto L_1EDA884;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x26);
            x23 = &slot(typeof(System.Func<CargoClass, bool>));
            L_1EDA884:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1EDA9CC;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Scenarios.WorldUnitDebrisSeeder.<>c.<CreateShipDebris>b__6_0()));
            MEM64(MEM64(MEM64(x26) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x26) + 0xB8) + 0x8), x0);
            x23 = x0;
            L_1EDA8C8:
            t3 = System.Linq.Enumerable.Where<object>(x22, x23);
            t4 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(t3);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x22 = t4;
                goto L_1EDA908;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x22 = t4;
            L_1EDA908:
            t5 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t5 & 1) == 0) goto L_1EDA9AC;
            if (this.world == 0) {
                x0 = t5;
                goto L_1EDA9CC;
            }
            if (x21 == 0) {
                x0 = t5;
                goto L_1EDA9CC;
            }
            t6 = Pixelfactor.IP.Engine.UnitClass.CreateDebris(x21, MEM64(this.world + 0xE0), sector, 0);
            if (t6 == 0) {
                x0 = t6;
                goto L_1EDA9CC;
            }
            MEM8(t6 + 0x20) = 0;
            t7 = UnityEngine.Random.Range(1, 10);
            t8 = Pixelfactor.Maths.RandomXZDirection();
            if (MEM64(t6 + 0x40) == 0) {
                x0 = t8;
                goto L_1EDA9CC;
            }
            t9 = Pixelfactor.IP.Engine.Unit.CreateCargoItem(MEM64(t6 + 0x40), x22, t7, 0);
            if (t9 == 0) {
                x0 = t9;
                goto L_1EDA9CC;
            }
            MEM8(t9 + 0x28) = 0;
            L_1EDA9AC:
            return;
            L_1EDA9CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EDA9D0 Offset: 0x1EDA9D0
        public void .ctor()
        {
            this.ChanceOfNewGameShipDebris = 0x3dcc;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
