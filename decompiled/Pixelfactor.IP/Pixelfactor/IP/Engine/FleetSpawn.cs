// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1296
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public static class FleetSpawn
    {
        // ---- Methods ----

        // RVA: 0x1FA4AF4 Offset: 0x1FA4AF4
        public static Fleet SpawnGroupFromParams(FleetSpawnParams spawnParams)
        {
            if ((*(0x3B0B131) & 1) != 0) {
                x0 = spawnParams;
                x19 = spawnParams;
                goto L_1FA4BF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<FleetSpawnShipParams, ShipHullType>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<ShipHullType>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<FleetSpawnShipParams, ShipHullType>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.GetComponent<Fleet>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FleetSpawnShipParams>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FleetSpawnShipParams>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Object.Instantiate<GameObject>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.FleetSpawn.<>c.<SpawnGroupFromParams>b__0_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.FleetSpawn.<>c));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldHelper));
            IL2CPP_RUNTIME_CLASS_INIT("{0}: AIGroupSpawner failed to spawn controller" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("{0}: AIGroupSpawner failed to spawn unit" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Failed to spawn unit at dock" /* string literal */);
            *(0x3B0B131) = 1;
            L_1FA4BF8:
            if (spawnParams == 0) goto L_1FA51C8;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(spawnParams + 0x40);
                x27 = &slot(typeof(UnityEngine.Object));
                goto L_1FA4C18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(spawnParams + 0x40);
            x27 = &slot(typeof(UnityEngine.Object));
            L_1FA4C18:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1FA4C3C;
            if (MEM64(spawnParams + 0x40) == 0) {
                x0 = t1;
                goto L_1FA51C8;
            }
            x20 = MEM64(spawnParams + 0x40);
            x8 = (MEM64(spawnParams + 0x40) + 0x20);
            goto L_1FA4C44;
            L_1FA4C3C:
            x20 = MEM64(spawnParams + 0x40);
            x8 = (spawnParams + 0x58);
            L_1FA4C44:
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x22 = MEM64(x8);
                goto L_1FA4C58;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x22 = MEM64(x8);
            L_1FA4C58:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FA4C8C;
            }
            if (MEM64(spawnParams + 0x40) == 0) {
                x0 = MEM64(spawnParams + 0x40);
                goto L_1FA51C8;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(MEM64(spawnParams + 0x40)) + 0x1B8))(MEM64(spawnParams + 0x40), MEM64(MEM64(MEM64(spawnParams + 0x40)) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (x22 != 0) {
                f8 = f0;
                goto L_1FA4C98;
            }
            x0 = t3;
            goto L_1FA51C8;
            L_1FA4C8C:
            if (x22 == 0) goto L_1FA51C8;
            f2 = MEM32(spawnParams + 0x50);
            f8 = MEM32(spawnParams + 0x48);
            L_1FA4C98:
            local_8 = f2;
            Pixelfactor.IP.Engine.Sector.ToWorldPosition(x22, 0);
            if (MEM64(spawnParams + 0x18) == 0) {
                x0 = MEM64(spawnParams + 0x18);
                goto L_1FA51C8;
            }
            t4 = UnityEngine.Component.get_gameObject(MEM64(spawnParams + 0x18));
            if (*(0x3B06670) != 0) {
                f10 = f0;
                f11 = f1;
                f12 = f2;
                x21 = t4;
                x28 = 0x3b06000;
                goto L_1FA4CF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Quaternion));
            *(0x3B06670) = 1;
            f10 = f0;
            f11 = f1;
            f12 = f2;
            x21 = t4;
            x28 = 0x3b06000;
            L_1FA4CF0:
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                f13 = MEM32(MEM64(typeof(UnityEngine.Quaternion) + 0xB8) + 0xC);
                f14 = MEM32(MEM64(typeof(UnityEngine.Quaternion) + 0xB8) + 0x8);
                f15 = MEM32(MEM64(typeof(UnityEngine.Quaternion) + 0xB8) + 0x4);
                f9 = MEM32(MEM64(typeof(UnityEngine.Quaternion) + 0xB8));
                x20 = &slot(typeof(UnityEngine.Quaternion));
                x23 = &slot(methodof(UnityEngine.Object.Instantiate<GameObject>()));
                goto L_1FA4D20;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            f13 = MEM32(MEM64(typeof(UnityEngine.Quaternion) + 0xB8) + 0xC);
            f14 = MEM32(MEM64(typeof(UnityEngine.Quaternion) + 0xB8) + 0x8);
            f15 = MEM32(MEM64(typeof(UnityEngine.Quaternion) + 0xB8) + 0x4);
            f9 = MEM32(MEM64(typeof(UnityEngine.Quaternion) + 0xB8));
            x20 = &slot(typeof(UnityEngine.Quaternion));
            x23 = &slot(methodof(UnityEngine.Object.Instantiate<GameObject>()));
            L_1FA4D20:
            t5 = UnityEngine.Object.Instantiate<object>(x21, MEM64(x23), x2);
            if (t5 == 0) {
                x0 = t5;
                goto L_1FA51C8;
            }
            t6 = UnityEngine.GameObject.GetComponent<object>(t5);
            t7 = UnityEngine.GameObject.get_transform(t5);
            t8 = UnityEngine.Component.get_transform(x22);
            if (t7 == 0) {
                x0 = t8;
                x21 = t6;
                goto L_1FA51C8;
            }
            UnityEngine.Transform.SetParent(t7, t8, 1);
            if (t6 == 0) {
                x21 = t6;
                goto L_1FA51C8;
            }
            Pixelfactor.IP.Engine.Fleet.Init(t6);
            Pixelfactor.IP.Engine.Fleet.set_Faction(t6, MEM64(spawnParams + 0x10));
            t9 = UnityEngine.Object.op_Inequality(MEM64(spawnParams + 0x20), 0);
            if ((t9 & 1) == 0) {
                x21 = t6;
                x25 = &slot(typeof(Pixelfactor.IP.Engine.FleetSpawn.<>c));
                goto L_1FA4DE4;
            }
            Pixelfactor.IP.Engine.Fleet.SetHomeBaseToUnit(t6, MEM64(spawnParams + 0x20));
            x21 = t6;
            x25 = &slot(typeof(Pixelfactor.IP.Engine.FleetSpawn.<>c));
            L_1FA4DE4:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                x22 = MEM64(spawnParams + 0x38);
                goto L_1FA4DFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            x22 = MEM64(spawnParams + 0x38);
            L_1FA4DFC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x23 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1FA4E64;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x23 = &slot(typeof(System.Func<FleetSpawnShipParams, ShipHullType>));
                goto L_1FA4E20;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x25);
            x23 = &slot(typeof(System.Func<FleetSpawnShipParams, ShipHullType>));
            L_1FA4E20:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1FA51C8;
            System.Func<object, Int32Enum>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Engine.FleetSpawn.<>c.<SpawnGroupFromParams>b__0_0()));
            MEM64(MEM64(MEM64(x25) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x25) + 0xB8) + 0x8), x0);
            x23 = x0;
            L_1FA4E64:
            t10 = System.Linq.Enumerable.Select<object, Int32Enum>(x22, x23);
            t11 = System.Linq.Enumerable.ToList<Int32Enum>(t10);
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x22 = t11;
                x23 = MEM64(spawnParams + 0x40);
                goto L_1FA4EA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x22 = t11;
            x23 = MEM64(spawnParams + 0x40);
            L_1FA4EA8:
            t12 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t12 & 1) == 0) goto L_1FA4EFC;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x23 = MEM64(spawnParams + 0x40);
                goto L_1FA4ED8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x23 = MEM64(spawnParams + 0x40);
            L_1FA4ED8:
            t13 = Pixelfactor.IP.Engine.UnitExtensions.GetHangar(x23);
            if (t13 == 0) {
                x0 = t13;
                goto L_1FA51C8;
            }
            t14 = Pixelfactor.IP.Engine.UnitHangar.CanUnitsFitInHangar(t13, x22);
            local_c = t14;
            goto L_1FA4F00;
            L_1FA4EFC:
            local_c = 0;
            L_1FA4F00:
            if (MEM64(spawnParams + 0x38) == 0) {
                x0 = MEM64(spawnParams + 0x38);
                goto L_1FA51C8;
            }
            f9 = (f2 + 0);
            x0 = MEM64(spawnParams + 0x38);
            x22 = 0x42480000;
            x23 = 0;
            L_1FA4F24:
            if (x23 >= MEM32(x0 + 0x18)) goto L_1FA51CC;
            t15 = System.Collections.Generic.List<object>.get_Item(x0, x23);
            if (MEM8(x28 + 0x670) != 0) {
                f10 = (f8 + ((float)(x23) * x22));
                x24 = t15;
                goto L_1FA4F68;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x28 + 0x670) = 1;
            f10 = (f8 + ((float)(x23) * x22));
            x24 = t15;
            L_1FA4F68:
            t16 = Pixelfactor.IP.Engine.FleetSpawn.SpawnUnitFromParams(x24, x1, x2);
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x25 = t16;
                goto L_1FA4FA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x25 = t16;
            L_1FA4FA4:
            t17 = UnityEngine.Object.op_Inequality(x25, 0);
            if ((t17 & 1) == 0) goto L_1FA5038;
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x26 = MEM64(spawnParams + 0x40);
                goto L_1FA4FCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x26 = MEM64(spawnParams + 0x40);
            L_1FA4FCC:
            t18 = UnityEngine.Object.op_Inequality(x26, 0);
            if ((t18 & 1) == 0) {
                x0 = t18;
                goto L_1FA5044;
            }
            if ((0 & 1) == 0) {
                x0 = t18;
                goto L_1FA5050;
            }
            if (x25 == 0) {
                x0 = t18;
                goto L_1FA51C8;
            }
            if (MEM64(x25 + 0x88) == 0) {
                x0 = MEM64(x25 + 0x88);
                goto L_1FA51C8;
            }
            t19 = Pixelfactor.IP.Engine.UnitComponentHolder.TryDockInUnit(MEM64(x25 + 0x88), MEM64(spawnParams + 0x40));
            if ((t19 & 1) != 0) goto L_1FA506C;
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) goto L_1FA501C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            L_1FA501C:
            UnityEngine.Debug.LogError("Failed to spawn unit at dock" /* string literal */, x25);
            goto L_1FA506C;
            L_1FA5038:
            x8 = &slot("{0}: AIGroupSpawner failed to spawn unit" /* string literal */);
            goto L_1FA517C;
            L_1FA5044:
            if (x25 == 0) goto L_1FA51C8;
            x1 = MEM64(spawnParams + 0x58);
            goto L_1FA5060;
            L_1FA5050:
            if (MEM64(spawnParams + 0x40) == 0) goto L_1FA51C8;
            if (x25 == 0) goto L_1FA51C8;
            x1 = MEM64(MEM64(spawnParams + 0x40) + 0x20);
            L_1FA5060:
            Pixelfactor.IP.Engine.SectorObject.set_Sector(x25, x1);
            L_1FA506C:
            if (MEM64(x25 + 0x88) == 0) {
                x0 = MEM64(x25 + 0x88);
                goto L_1FA51C8;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.InstallDefaultComponents(MEM64(x25 + 0x88), 1);
            t20 = System.String.IsNullOrEmpty(MEM64(spawnParams + 0x30));
            if ((t20 & 1) != 0) {
                x0 = t20;
                goto L_1FA50A0;
            }
            MEM64(x25 + 0xE8) = MEM64(spawnParams + 0x30);
            IL2CPP_WRITE_BARRIER((x25 + 0xE8), MEM64(spawnParams + 0x30));
            L_1FA50A0:
            if (x24 == 0) goto L_1FA51C8;
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldHelper) + 0xE0) != 0) {
                x24 = MEM64(x24 + 0x10);
                x25 = MEM64(x25 + 0x88);
                goto L_1FA50C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldHelper));
            x24 = MEM64(x24 + 0x10);
            x25 = MEM64(x25 + 0x88);
            L_1FA50C4:
            t21 = Pixelfactor.IP.Engine.WorldHelper.SpawnRandomizedNpcFromPersonPrefab(x24, x25);
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x24 = t21;
                goto L_1FA50EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x24 = t21;
            L_1FA50EC:
            t22 = UnityEngine.Object.op_Inequality(x24, 0);
            if ((t22 & 1) == 0) goto L_1FA5174;
            if (x24 == 0) {
                x0 = t22;
                goto L_1FA51C8;
            }
            Pixelfactor.IP.Engine.NpcPilot.Init(x24);
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x25 = MEM64(spawnParams + 0x10);
                goto L_1FA5120;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x25 = MEM64(spawnParams + 0x10);
            L_1FA5120:
            t23 = UnityEngine.Object.op_Inequality(x25, 0);
            if ((t23 & 1) == 0) goto L_1FA5140;
            Pixelfactor.IP.Engine.NpcPilot.SetCombatEfficiencyFromFactionRange(x24, MEM64(spawnParams + 0x10));
            L_1FA5140:
            t24 = UnityEngine.Random.get_value();
            if (MEM64(x24 + 0xE0) == 0) goto L_1FA51C8;
            MEM32(MEM64(x24 + 0xE0) + 0x1C) = t24;
            Pixelfactor.IP.Engine.NpcPilot.set_Fleet(x24, x21);
            if (MEM64(x24 + 0x58) == 0) {
                x0 = MEM64(x24 + 0x58);
                goto L_1FA51C8;
            }
            Pixelfactor.IP.Engine.Person.AssignFirstPilotRankIfNull(MEM64(x24 + 0x58));
            goto L_1FA51BC;
            L_1FA5174:
            x8 = &slot("{0}: AIGroupSpawner failed to spawn controller" /* string literal */);
            L_1FA517C:
            t25 = System.String.Format(MEM64(x8), x21);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x24 = t25;
                goto L_1FA51AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x24 = t25;
            L_1FA51AC:
            UnityEngine.Debug.LogWarning(x24, x21);
            L_1FA51BC:
            if (MEM64(spawnParams + 0x38) != 0) {
                x0 = MEM64(spawnParams + 0x38);
                x23 = (x23 + 1);
                goto L_1FA4F24;
            }
            x0 = MEM64(spawnParams + 0x38);
            L_1FA51C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FA51CC:
            return x21;
        }

        // RVA: 0x1FA5200 Offset: 0x1FA5200
        public static Unit SpawnUnitFromParams(FleetSpawnShipParams shipParams, Vector3 position, Quaternion rotation)
        {
            if ((*(0x3B0B132) & 1) != 0) {
                f10 = f4;
                f11 = f3;
                f12 = f2;
                f13 = f1;
                f14 = f0;
                f8 = f6;
                f9 = f5;
                x0 = shipParams;
                x1 = position;
                x19 = shipParams;
                x2 = rotation;
                goto L_1FA5274;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.GetComponent<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Object.Instantiate<GameObject>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B132) = 1;
            f10 = f4;
            f11 = f3;
            f12 = f2;
            f13 = f1;
            f14 = f0;
            f8 = f6;
            f9 = f5;
            L_1FA5274:
            if (shipParams == 0) goto L_1FA53A4;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(shipParams + 0x20);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1FA5294;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(shipParams + 0x20);
            x22 = &slot(typeof(UnityEngine.Object));
            L_1FA5294:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) {
                x20 = 0;
                goto L_1FA5380;
            }
            if (x21 == 0) {
                x0 = t1;
                goto L_1FA53A4;
            }
            if (MEM64(x21 + 0xC8) == 0) {
                x0 = MEM64(x21 + 0xC8);
                goto L_1FA53A4;
            }
            t2 = UnityEngine.Component.get_gameObject(MEM64(x21 + 0xC8));
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t2;
                x21 = &slot(methodof(UnityEngine.Object.Instantiate<GameObject>()));
                goto L_1FA52E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t2;
            x21 = &slot(methodof(UnityEngine.Object.Instantiate<GameObject>()));
            L_1FA52E0:
            t3 = UnityEngine.Object.Instantiate<object>(x20, MEM64(x21), x2);
            if (t3 == 0) {
                x0 = t3;
                goto L_1FA53A4;
            }
            t4 = UnityEngine.GameObject.GetComponent<object>(t3);
            if (t4 == 0) {
                x0 = t4;
                goto L_1FA53A4;
            }
            Pixelfactor.IP.Engine.Unit.Init(t4, 1);
            t5 = UnityEngine.Object.op_Inequality(MEM64(t4 + 0x88), 0);
            if ((t5 & 1) == 0) {
                x20 = t4;
                goto L_1FA535C;
            }
            if (MEM8(shipParams + 0x28) == 0) {
                x20 = t4;
                goto L_1FA535C;
            }
            if (MEM64(t4 + 0x88) == 0) {
                x0 = MEM64(t4 + 0x88);
                goto L_1FA53A4;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.AddDefaultCargoLoadout(MEM64(t4 + 0x88));
            x20 = t4;
            L_1FA535C:
            t6 = System.String.IsNullOrEmpty(MEM64(shipParams + 0x18));
            if ((t6 & 1) != 0) goto L_1FA5380;
            if (MEM64(x20 + 0x88) == 0) {
                x0 = MEM64(x20 + 0x88);
                goto L_1FA53A4;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.set_ShipName(MEM64(x20 + 0x88), MEM64(shipParams + 0x18));
            L_1FA5380:
            return x20;
            L_1FA53A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
