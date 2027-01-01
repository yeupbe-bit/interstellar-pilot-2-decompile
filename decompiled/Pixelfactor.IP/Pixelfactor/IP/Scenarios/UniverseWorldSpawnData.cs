// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Scenarios
// TypeDefIndex: 999
// ============================================================================
namespace Pixelfactor.IP.Scenarios
{
    public class UniverseWorldSpawnData : MonoBehaviour
    {
        // ---- Fields ----
        public UniverseGameTypeInfo GameTypeInfo; // 0x18
        public int SpawnedUnitIndex; // 0x20
        public float PlayerVirtue; // 0x24

        // ---- Methods ----

        // RVA: 0x1ED9708 Offset: 0x1ED9708
        public bool get_IsPlayerSpawn()
        {
            if ((*(0x3B0A8E0) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1ED973C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A8E0) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1ED973C:
            t1 = Pixelfactor.IP.Scenarios.UniverseWorldSpawnData.GetSpawnedUnitInfo(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t1;
                goto L_1ED975C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t1;
            L_1ED975C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1ED97A4;
            if (this.GameTypeInfo == 0) {
                x0 = t2;
                goto L_1ED97B4;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = MEM64(this.GameTypeInfo + 0x40);
                goto L_1ED978C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = MEM64(this.GameTypeInfo + 0x40);
            L_1ED978C:
            return UnityEngine.Object.op_Equality(x20, x19); // tail call
            L_1ED97A4:
            return 0;
            L_1ED97B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ED9840 Offset: 0x1ED9840
        public Unit Spawn(UniverseWorld world, UniverseScenarioData scenarioData)
        {
            if ((*(0x3B0A8E1) & 1) != 0) {
                x19 = this;
                x2 = scenarioData;
                x20 = scenarioData;
                x21 = world;
                x23 = &slot(typeof(UnityEngine.Object));
                x24 = &slot(methodof(UnityEngine.Component.GetComponent<FactionSetup>()));
                goto L_1ED98C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<FactionSetup>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(object[]));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("The unit index {0} is invalid for this game type" /* string literal */);
            *(0x3B0A8E1) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            x24 = &slot(methodof(UnityEngine.Component.GetComponent<FactionSetup>()));
            L_1ED98C8:
            t1 = UnityEngine.Component.GetComponent<object>(this);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = t1;
                goto L_1ED98EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = t1;
            L_1ED98EC:
            t2 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t2 & 1) == 0) goto L_1ED9910;
            if (x22 == 0) {
                x0 = t2;
                goto L_1ED9A50;
            }
            Pixelfactor.IP.Engine.Factions.FactionSetup.ApplyAttitudes(x22);
            L_1ED9910:
            if (((this.SpawnedUnitIndex >> 31) & 1) != 0) goto L_1ED9A34;
            t3 = Pixelfactor.IP.Scenarios.UniverseWorldSpawnData.GetSpawnedUnitInfo(this);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = t3;
                goto L_1ED9938;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = t3;
            L_1ED9938:
            t4 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t4 & 1) == 0) goto L_1ED9994;
            if (world == 0) {
                x0 = t4;
                goto L_1ED9A50;
            }
            if (MEM64(world + 0xE0) == 0) {
                x0 = MEM64(world + 0xE0);
                goto L_1ED9A50;
            }
            t5 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(world + 0xE0));
            if (t5 == 0) {
                x0 = t5;
                goto L_1ED9A50;
            }
            MEM32(t5 + 0x150) = this.PlayerVirtue;
            t6 = Pixelfactor.IP.Scenarios.UniverseWorldSpawnData.CreatePlayerUnit(t5, x1, x2, x22);
            Pixelfactor.IP.Scenarios.UniverseWorldSpawnData.SetupNewPlayerUnit(this, world, scenarioData, x22, t6);
            x23 = t6;
            goto L_1ED9A38;
            L_1ED9994:
            il2cpp_helper_0xB0E9F0(typeof(object[]));
            local_c = this.SpawnedUnitIndex;
            il2cpp_helper_0xB0EA88(typeof(int));
            if (x0 == 0) goto L_1ED9A50;
            if (x0 == 0) {
                x20 = x0;
                x21 = x0;
                goto L_1ED99E8;
            }
            il2cpp_helper_0xB0EA84(x0);
            if (x0 == 0) goto L_1ED9A58;
            x20 = x0;
            x21 = x0;
            L_1ED99E8:
            if (MEM32(x20 + 0x18) == 0) goto L_1ED9A54;
            MEM64(x20 + 0x20) = x21;
            IL2CPP_WRITE_BARRIER((x20 + 0x20), x21);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x22 = &slot("The unit index {0} is invalid for this game type" /* string literal */);
                goto L_1ED9A20;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x22 = &slot("The unit index {0} is invalid for this game type" /* string literal */);
            L_1ED9A20:
            UnityEngine.Debug.LogErrorFormat(this, MEM64(x22), x20);
            L_1ED9A34:
            x23 = 0;
            L_1ED9A38:
            return x23;
            L_1ED9A50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1ED9A54:
            il2cpp_helper_0xB0EBC8(x0);
            L_1ED9A58:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x1ED9B00 Offset: 0x1ED9B00
        private void SetupNewPlayerUnit(UniverseWorld world, UniverseScenarioData scenarioData, UniverseGameTypeSpawnUnit spawnUnit, Unit newPlayerUnit)
        {
            if ((*(0x3B0A8E2) & 1) != 0) {
                x0 = this;
                x1 = world;
                x19 = newPlayerUnit;
                x2 = scenarioData;
                x20 = world;
                x21 = this;
                x22 = spawnUnit;
                x23 = scenarioData;
                x3 = spawnUnit;
                x4 = newPlayerUnit;
                goto L_1ED9B84;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentInParent<Sector>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT("Unable to determine to spawn unit in " /* string literal */);
            *(0x3B0A8E2) = 1;
            L_1ED9B84:
            if (world == 0) goto L_1ED9E00;
            if (MEM64(world + 0xE0) == 0) goto L_1ED9E00;
            if (MEM64(MEM64(world + 0xE0) + 0x4B0) == 0) {
                x0 = MEM64(MEM64(world + 0xE0) + 0x4B0);
                goto L_1ED9E00;
            }
            t1 = Pixelfactor.IP.Engine.GamePlayer.get_Faction(MEM64(MEM64(world + 0xE0) + 0x4B0));
            if (newPlayerUnit == 0) {
                x0 = t1;
                goto L_1ED9E00;
            }
            Pixelfactor.IP.Engine.Unit.set_Faction(newPlayerUnit, t1);
            if (scenarioData == 0) goto L_1ED9E00;
            if (MEM64(scenarioData + 0x38) == 0) goto L_1ED9E00;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x23 = MEM64(MEM64(scenarioData + 0x38) + 0x40);
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_1ED9BDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x23 = MEM64(MEM64(scenarioData + 0x38) + 0x40);
            x24 = &slot(typeof(UnityEngine.Object));
            L_1ED9BDC:
            t2 = UnityEngine.Object.op_Equality(spawnUnit, x23);
            if ((t2 & 1) == 0) goto L_1ED9C14;
            if (MEM64(world + 0xE0) == 0) {
                x0 = t2;
                goto L_1ED9E00;
            }
            if (MEM64(MEM64(world + 0xE0) + 0x4B0) == 0) {
                x0 = t2;
                goto L_1ED9E00;
            }
            if (MEM64(MEM64(MEM64(world + 0xE0) + 0x4B0) + 0x48) == 0) {
                x0 = MEM64(MEM64(MEM64(world + 0xE0) + 0x4B0) + 0x48);
                goto L_1ED9E00;
            }
            Pixelfactor.IP.Engine.Person.set_CurrentUnit(MEM64(MEM64(MEM64(world + 0xE0) + 0x4B0) + 0x48), newPlayerUnit);
            L_1ED9C14:
            t3 = UnityEngine.Component.get_gameObject(this);
            t4 = Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<object>(t3);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = t4;
                goto L_1ED9C48;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = t4;
            L_1ED9C48:
            t5 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t5 & 1) == 0) goto L_1ED9CDC;
            if (x22 == 0) {
                x0 = t5;
                goto L_1ED9E00;
            }
            Pixelfactor.IP.Engine.SectorObject.set_Sector(newPlayerUnit, MEM64(x22 + 0x20));
            if (MEM64(newPlayerUnit + 0x88) == 0) {
                x0 = MEM64(newPlayerUnit + 0x88);
                goto L_1ED9E00;
            }
            t6 = Pixelfactor.IP.Engine.UnitComponentHolder.TryDockInUnit(MEM64(newPlayerUnit + 0x88), x22);
            if ((t6 & 1) != 0) goto L_1ED9DDC;
            t7 = UnityEngine.Component.get_transform(newPlayerUnit);
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x23 = t7;
                goto L_1ED9CB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x23 = t7;
            L_1ED9CB4:
            t8 = Pixelfactor.IP.Engine.UnitExtensions.GetSafeUndockSectorPosition(x22, newPlayerUnit, 0);
            if (x23 == 0) {
                x0 = t8;
                goto L_1ED9E00;
            }
            UnityEngine.Transform.set_localPosition(x23, 0);
            goto L_1ED9DDC;
            L_1ED9CDC:
            t9 = UnityEngine.Component.GetComponentInParent<object>(this);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = t9;
                goto L_1ED9D08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = t9;
            L_1ED9D08:
            t10 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t10 & 1) == 0) goto L_1ED9DAC;
            Pixelfactor.IP.Engine.SectorObject.set_Sector(newPlayerUnit, x22);
            t11 = UnityEngine.Component.get_transform(this);
            if (t11 == 0) {
                x0 = t11;
                goto L_1ED9E00;
            }
            UnityEngine.Transform.get_position(t11);
            t12 = UnityEngine.Component.get_transform(newPlayerUnit);
            if (t12 == 0) {
                x0 = t12;
                goto L_1ED9E00;
            }
            UnityEngine.Transform.set_position(t12, 0);
            t13 = UnityEngine.Component.get_transform(newPlayerUnit);
            t14 = UnityEngine.Component.get_transform(this);
            if (t14 == 0) {
                x0 = t14;
                goto L_1ED9E00;
            }
            t15 = UnityEngine.Transform.get_rotation(t14);
            if (t13 == 0) {
                x0 = t15;
                goto L_1ED9E00;
            }
            UnityEngine.Transform.set_rotation(t13, 0);
            goto L_1ED9DDC;
            L_1ED9DAC:
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x22 = &slot("Unable to determine to spawn unit in " /* string literal */);
                goto L_1ED9DCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x22 = &slot("Unable to determine to spawn unit in " /* string literal */);
            L_1ED9DCC:
            UnityEngine.Debug.LogError(MEM64(x22), this);
            L_1ED9DDC:
            Pixelfactor.IP.Scenarios.UniverseWorldSpawnData.ApplySpecificGameModesToSingleUnit(this, world, newPlayerUnit); // tail call
            return;
            L_1ED9E00:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ED9E04 Offset: 0x1ED9E04
        private void ApplySpecificGameModesToSingleUnit(UniverseWorld world, Unit newPlayerUnit)
        {
            if (this.GameTypeInfo == 0) {
                x0 = this;
                x1 = world;
                x2 = newPlayerUnit;
                goto L_1ED9E34;
            }
            if (MEM32(this.GameTypeInfo + 0x38) != 4) goto L_1ED9E2C;
            Pixelfactor.IP.Scenarios.UniverseWorldSpawnData.SetupScavenengerGameType(world, newPlayerUnit); // tail call
            return;
            L_1ED9E2C:
            return;
            L_1ED9E34:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ED9E38 Offset: 0x1ED9E38
        private static void SetupScavenengerGameType(UniverseWorld world, Unit newPlayerUnit)
        {
            if ((*(0x3B0A8E3) & 1) != 0) {
                x0 = world;
                x1 = newPlayerUnit;
                x19 = world;
                x20 = newPlayerUnit;
                goto L_1ED9EC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.FirstOrDefault<ComponentBay>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ComponentBay, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Scenarios.UniverseWorldSpawnData.<>c.<SetupScavenengerGameType>b__8_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Scenarios.UniverseWorldSpawnData.<>c));
            IL2CPP_RUNTIME_CLASS_INIT("Cannot install a tractor beam on the player's ship because world hasn't defined a tractor beam type" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Cannot install a tractor beam on the player's ship because couldn't find the right bay type" /* string literal */);
            *(0x3B0A8E3) = 1;
            L_1ED9EC4:
            if (world == 0) goto L_1EDA058;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(world + 0x1B8);
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_1ED9EE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(world + 0x1B8);
            x24 = &slot(typeof(UnityEngine.Object));
            L_1ED9EE4:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) {
                x23 = &slot(typeof(UnityEngine.Debug));
                goto L_1EDA00C;
            }
            if (newPlayerUnit == 0) {
                x0 = t1;
                goto L_1EDA058;
            }
            if (MEM64(newPlayerUnit + 0x88) == 0) {
                x0 = t1;
                goto L_1EDA058;
            }
            if (MEM32(typeof(Pixelfactor.IP.Scenarios.UniverseWorldSpawnData.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Scenarios.UniverseWorldSpawnData.<>c);
                x20 = MEM64(MEM64(newPlayerUnit + 0x88) + 0xB8);
                x23 = &slot(typeof(UnityEngine.Debug));
                x25 = &slot(typeof(Pixelfactor.IP.Scenarios.UniverseWorldSpawnData.<>c));
                goto L_1ED9F2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Scenarios.UniverseWorldSpawnData.<>c));
            x0 = typeof(Pixelfactor.IP.Scenarios.UniverseWorldSpawnData.<>c);
            x20 = MEM64(MEM64(newPlayerUnit + 0x88) + 0xB8);
            x23 = &slot(typeof(UnityEngine.Debug));
            x25 = &slot(typeof(Pixelfactor.IP.Scenarios.UniverseWorldSpawnData.<>c));
            L_1ED9F2C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1ED9F94;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<ComponentBay, bool>));
                goto L_1ED9F50;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x25);
            x21 = &slot(typeof(System.Func<ComponentBay, bool>));
            L_1ED9F50:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1EDA058;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Scenarios.UniverseWorldSpawnData.<>c.<SetupScavenengerGameType>b__8_0()));
            MEM64(MEM64(MEM64(x25) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x25) + 0xB8) + 0x8), x0);
            x21 = x0;
            L_1ED9F94:
            t2 = System.Linq.Enumerable.FirstOrDefault<object>(x20, x21);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = t2;
                goto L_1ED9FC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = t2;
            L_1ED9FC4:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1EDA040;
            if (x20 == 0) {
                x0 = t3;
                goto L_1EDA058;
            }
            t4 = Pixelfactor.IP.Engine.UnitComponents.ComponentBay.InstallComponent(x20, MEM64(world + 0x1B8));
            if (t4 == 0) {
                x0 = t4;
                goto L_1EDA058;
            }
            Pixelfactor.IP.Engine.UnitComponents.ComponentBase.set_UserPowered(t4, 1); // tail call
            return;
            L_1EDA00C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x19 = &slot("Cannot install a tractor beam on the player's ship because world hasn't defined a tractor beam type" /* string literal */);
                goto L_1EDA024;
            }
            x0 = MEM64(x23);
            x19 = &slot("Cannot install a tractor beam on the player's ship because world hasn't defined a tractor beam type" /* string literal */);
            L_1EDA020:
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_1EDA024:
            UnityEngine.Debug.LogWarning(MEM64(x19)); // tail call
            return;
            L_1EDA040:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x19 = &slot("Cannot install a tractor beam on the player's ship because couldn't find the right bay type" /* string literal */);
                goto L_1EDA024;
            }
            x0 = MEM64(x23);
            x19 = &slot("Cannot install a tractor beam on the player's ship because couldn't find the right bay type" /* string literal */);
            goto L_1EDA020;
            L_1EDA058:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ED9A64 Offset: 0x1ED9A64
        private Unit CreatePlayerUnit(UniverseWorld world, UniverseScenarioData scenarioData, UniverseGameTypeSpawnUnit spawnUnit)
        {
            if ((*(0x3B0A8E4) & 1) != 0) {
                x0 = this;
                x1 = world;
                x19 = spawnUnit;
                x2 = scenarioData;
                x3 = spawnUnit;
                goto L_1ED9A90;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldHelper));
            *(0x3B0A8E4) = 1;
            L_1ED9A90:
            if (spawnUnit == 0) goto L_1ED9AFC;
            if (MEM64(spawnUnit + 0x20) == 0) goto L_1ED9AFC;
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldHelper) + 0xE0) != 0) {
                x20 = MEM64(MEM64(spawnUnit + 0x20) + 0xC8);
                goto L_1ED9AB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldHelper));
            x20 = MEM64(MEM64(spawnUnit + 0x20) + 0xC8);
            L_1ED9AB8:
            t1 = Pixelfactor.IP.Engine.WorldHelper.SpawnUnitAndInstallComponents(x20, 0, 1, 0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1ED9AFC;
            }
            if (MEM64(t1 + 0x90) == 0) {
                x0 = MEM64(t1 + 0x90);
                goto L_1ED9AFC;
            }
            Pixelfactor.IP.Engine.DestructableUnit.set_HealthNormalized(MEM64(t1 + 0x90), 0);
            return t1;
            L_1ED9AFC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ED97B8 Offset: 0x1ED97B8
        private UniverseGameTypeSpawnUnit GetSpawnedUnitInfo()
        {
            if ((*(0x3B0A8E5) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1ED97F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UniverseGameTypeSpawnUnit>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UniverseGameTypeSpawnUnit>.get_Item()));
            *(0x3B0A8E5) = 1;
            L_1ED97F0:
            if (((this.SpawnedUnitIndex >> 31) & 1) != 0) goto L_1ED982C;
            if (this.GameTypeInfo == 0) {
                x1 = this.SpawnedUnitIndex;
                goto L_1ED983C;
            }
            if (MEM64(this.GameTypeInfo + 0x48) == 0) {
                x0 = MEM64(this.GameTypeInfo + 0x48);
                x1 = this.SpawnedUnitIndex;
                goto L_1ED983C;
            }
            if (this.SpawnedUnitIndex >= MEM32(MEM64(this.GameTypeInfo + 0x48) + 0x18)) goto L_1ED982C;
            return System.Collections.Generic.List<object>.get_Item(MEM64(this.GameTypeInfo + 0x48), this.SpawnedUnitIndex); // tail call
            L_1ED982C:
            return 0;
            L_1ED983C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EDA05C Offset: 0x1EDA05C
        public void .ctor()
        {
            this.SpawnedUnitIndex = -0xffff0000c100;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
