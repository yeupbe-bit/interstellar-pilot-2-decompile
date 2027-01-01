// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 956
// ============================================================================
private sealed class SpawnUtils.<>c__DisplayClass25_0
{
    // ---- Fields ----
    public List<Unit> units; // 0x10
    public float chanceOfStationInSector; // 0x18
    public int maxStationsInSector; // 0x1C
    public float stationCountPower; // 0x20
    public Faction faction; // 0x28
    public float chanceOfShipInSector; // 0x30
    public int maxShipsInSector; // 0x34
    public float shipCountPower; // 0x38

    // ---- Methods ----

    // RVA: 0x1EC9BA4 Offset: 0x1EC9BA4
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1EC9BAC Offset: 0x1EC9BAC
    internal void <SpawnPropertyEverywhere>b__0(Sector sector)
    {
        if ((*(0x3B0A85F) & 1) != 0) {
            x0 = this;
            x1 = sector;
            x19 = sector;
            x20 = this;
            goto L_1EC9C94;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<UnitClass>()));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<UnitClass>()));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<UnitClass, bool>));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.Add()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.get_Count()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<LayerMask>..ctor()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_HasValue()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_Value()));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Testing.Spawning.SpawnUtils.<>c.<SpawnPropertyEverywhere>b__25_1()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Testing.Spawning.SpawnUtils.<>c.<SpawnPropertyEverywhere>b__25_2()));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Testing.Spawning.SpawnUtils.<>c));
        *(0x3B0A85F) = 1;
        L_1EC9C94:
        local_10 = 0;
        local_18 = 0;
        local_0 = 0;
        local_8 = 0;
        if (this.units == 0) goto L_1ECA2D4;
        if (MEM32(this.units + 0x18) == 0) {
            x8 = this.units;
            goto L_1EC9CC8;
        }
        t1 = UnityEngine.Random.get_value();
        if (t1 >= 0) goto L_1ECA2AC;
        if (this.units == 0) goto L_1ECA2D4;
        x8 = this.units;
        L_1EC9CC8:
        if (MEM32(x8 + 0x18) == 0) {
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            x26 = &slot(methodof(System.Linq.Enumerable.Where<UnitClass>()));
            x27 = &slot(typeof(Pixelfactor.IP.Testing.Spawning.SpawnUtils.<>c));
            x28 = 0x3b06000;
            goto L_1EC9D10;
        }
        t2 = UnityEngine.Random.get_value();
        if (t2 >= 0) {
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            x26 = &slot(methodof(System.Linq.Enumerable.Where<UnitClass>()));
            x27 = &slot(typeof(Pixelfactor.IP.Testing.Spawning.SpawnUtils.<>c));
            x28 = 0x3b06000;
            goto L_1EC9FC0;
        }
        x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
        x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
        x26 = &slot(methodof(System.Linq.Enumerable.Where<UnitClass>()));
        x27 = &slot(typeof(Pixelfactor.IP.Testing.Spawning.SpawnUtils.<>c));
        x28 = 0x3b06000;
        L_1EC9D10:
        t3 = Pixelfactor.Maths.RandomIntWithPower(1, this.maxStationsInSector, 0);
        if (t3 < 1) {
            x0 = t3;
            goto L_1EC9FC0;
        }
        f8 = *(0x2B42320);
        x23 = t3;
        L_1EC9D38:
        if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1EC9D48;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        L_1EC9D48:
        if (MEM8(x28 + 0x7FB) != 0) goto L_1EC9D60;
        IL2CPP_RUNTIME_CLASS_INIT(x21);
        MEM8(x28 + 0x7FB) = 1;
        L_1EC9D60:
        if (MEM32(MEM64(x21) + 0xE0) != 0) {
            x0 = MEM64(x21);
            goto L_1EC9D74;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        x0 = MEM64(x21);
        L_1EC9D74:
        if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1ECA2D4;
        if (MEM32(MEM64(x27) + 0xE0) != 0) {
            x0 = MEM64(x27);
            x24 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x618);
            goto L_1EC9D98;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
        x0 = MEM64(x27);
        x24 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x618);
        L_1EC9D98:
        if (MEM64(MEM64(x0 + 0xB8) + 0x50) != 0) {
            x25 = MEM64(MEM64(x0 + 0xB8) + 0x50);
            goto L_1EC9E08;
        }
        if (MEM32(x0 + 0xE0) != 0) goto L_1EC9DB4;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
        x0 = MEM64(x27);
        L_1EC9DB4:
        il2cpp_helper_0xB0EBB0(typeof(System.Func<UnitClass, bool>));
        if (x0 == 0) goto L_1ECA2D4;
        System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Testing.Spawning.SpawnUtils.<>c.<SpawnPropertyEverywhere>b__25_1()));
        MEM64(MEM64(MEM64(x27) + 0xB8) + 0x50) = x0;
        IL2CPP_WRITE_BARRIER((MEM64(MEM64(x27) + 0xB8) + 0x50), x0);
        x25 = x0;
        x26 = &slot(methodof(System.Linq.Enumerable.Where<UnitClass>()));
        L_1EC9E08:
        t4 = System.Linq.Enumerable.Where<object>(x24, x25);
        t5 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(t4);
        if (MEM32(local_b0 + 0xE0) != 0) {
            x24 = t5;
            goto L_1EC9E40;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
        x24 = t5;
        L_1EC9E40:
        t6 = UnityEngine.Object.op_Inequality(x24, 0);
        if ((t6 & 1) == 0) {
            x0 = t6;
            goto L_1EC9FB8;
        }
        t7 = UnityEngine.Random.Range(0, x1);
        if (MEM32(MEM64(x22) + 0xE0) != 0) {
            f9 = t7;
            goto L_1EC9E78;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
        f9 = t7;
        L_1EC9E78:
        if (*(0x3B07B16) != 0) goto L_1EC9E98;
        IL2CPP_RUNTIME_CLASS_INIT(x22);
        *(0x3B07B16) = 1;
        L_1EC9E98:
        if (MEM32(MEM64(x22) + 0xE0) != 0) {
            x0 = MEM64(x22);
            goto L_1EC9EAC;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
        x0 = MEM64(x22);
        L_1EC9EAC:
        if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1ECA2D4;
        if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1ECA2D4;
        t8 = Pixelfactor.IP.Engine.SectorExtensions.GetRandomSafeDeploymentSectorPositionOrNull(sector, 0, 0, x3);
        local_10 = t8;
        local_18 = x1;
        if ((t8 & 0xff) == 0) {
            x0 = t8;
            goto L_1EC9FB8;
        }
        if (x24 == 0) {
            x0 = t8;
            goto L_1ECA2D4;
        }
        System.Nullable<Vector3>.get_Value((sp + 0x10));
        t9 = Pixelfactor.IP.Testing.Spawning.SpawnUtils.TrySpawnUnit(MEM64(x24 + 0xC8), sector, this.faction, 1, 0, 1, 0);
        if (MEM32(local_b0 + 0xE0) != 0) {
            x24 = t9;
            goto L_1EC9F38;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
        x24 = t9;
        L_1EC9F38:
        t10 = UnityEngine.Object.op_Inequality(x24, 0);
        if ((t10 & 1) == 0) {
            x0 = t10;
            goto L_1EC9FB8;
        }
        if (this.units == 0) {
            x0 = this.units;
            goto L_1ECA2D4;
        }
        MEM32(this.units + 0x1C) = (MEM32(this.units + 0x1C) + 1);
        if (MEM64(this.units + 0x10) == 0) {
            x0 = this.units;
            goto L_1ECA2D4;
        }
        if (MEM64(this.units + 0x18) >= MEM32(MEM64(this.units + 0x10) + 0x18)) {
            x0 = this.units;
            x9 = methodof(System.Collections.Generic.List<Unit>.Add());
            goto L_1EC9FA4;
        }
        MEM32(this.units + 0x18) = (MEM64(this.units + 0x18) + 1);
        MEM64((MEM64(this.units + 0x10) + MEM64(this.units + 0x18)) + 0x20) = x24;
        IL2CPP_WRITE_BARRIER(((MEM64(this.units + 0x10) + MEM64(this.units + 0x18)) + 0x20), x24);
        goto L_1EC9FB8;
        L_1EC9FA4:
        System.Collections.Generic.List<object>.AddWithResize(x0, x24);
        L_1EC9FB8:
        if (MEM64(this.units + 0x18) != MEM32(MEM64(this.units + 0x10) + 0x18)) {
            x23 = (x23 - 1);
            goto L_1EC9D38;
        }
        L_1EC9FC0:
        if (this.units == 0) goto L_1ECA2D4;
        if (MEM32(this.units + 0x18) == 0) goto L_1EC9FD8;
        UnityEngine.Random.get_value();
        L_1EC9FD8:
        t11 = Pixelfactor.Maths.RandomIntWithPower(1, this.maxShipsInSector, 0);
        if (t11 < 1) goto L_1ECA2AC;
        f8 = *(0x2B42320);
        x23 = t11;
        L_1ECA000:
        if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1ECA010;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        L_1ECA010:
        if (MEM8(x28 + 0x7FB) != 0) goto L_1ECA028;
        IL2CPP_RUNTIME_CLASS_INIT(x21);
        MEM8(x28 + 0x7FB) = 1;
        L_1ECA028:
        if (MEM32(MEM64(x21) + 0xE0) != 0) {
            x0 = MEM64(x21);
            goto L_1ECA03C;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        x0 = MEM64(x21);
        L_1ECA03C:
        if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1ECA2D4;
        if (MEM32(MEM64(x27) + 0xE0) != 0) {
            x0 = MEM64(x27);
            x24 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x618);
            goto L_1ECA060;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
        x0 = MEM64(x27);
        x24 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x618);
        L_1ECA060:
        if (MEM64(MEM64(x0 + 0xB8) + 0x58) != 0) {
            x25 = MEM64(MEM64(x0 + 0xB8) + 0x58);
            goto L_1ECA0D0;
        }
        if (MEM32(x0 + 0xE0) != 0) goto L_1ECA07C;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
        x0 = MEM64(x27);
        L_1ECA07C:
        il2cpp_helper_0xB0EBB0(typeof(System.Func<UnitClass, bool>));
        if (x0 == 0) goto L_1ECA2D4;
        System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Testing.Spawning.SpawnUtils.<>c.<SpawnPropertyEverywhere>b__25_2()));
        MEM64(MEM64(MEM64(x27) + 0xB8) + 0x58) = x0;
        IL2CPP_WRITE_BARRIER((MEM64(MEM64(x27) + 0xB8) + 0x58), x0);
        x25 = x0;
        x26 = &slot(methodof(System.Linq.Enumerable.Where<UnitClass>()));
        L_1ECA0D0:
        t12 = System.Linq.Enumerable.Where<object>(x24, x25);
        t13 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(t12);
        if (MEM32(local_b0 + 0xE0) != 0) {
            x24 = t13;
            goto L_1ECA108;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
        x24 = t13;
        L_1ECA108:
        t14 = UnityEngine.Object.op_Inequality(x24, 0);
        if ((t14 & 1) == 0) goto L_1ECA2A4;
        t15 = UnityEngine.Random.Range(0, x1);
        if (x24 == 0) goto L_1ECA2D4;
        t16 = Pixelfactor.IP.Engine.UnitClass.get_ShieldRingRadius(x24);
        if (MEM32(MEM64(x22) + 0xE0) != 0) {
            f10 = t16;
            f9 = t15;
            goto L_1ECA154;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
        f10 = t16;
        f9 = t15;
        L_1ECA154:
        if (*(0x3B07B16) != 0) goto L_1ECA174;
        IL2CPP_RUNTIME_CLASS_INIT(x22);
        *(0x3B07B16) = 1;
        L_1ECA174:
        if (MEM32(MEM64(x22) + 0xE0) != 0) {
            x0 = MEM64(x22);
            goto L_1ECA188;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
        x0 = MEM64(x22);
        L_1ECA188:
        if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1ECA2D4;
        local_28 = 0;
        System.Nullable<LayerMask>.ctor((sp + 0x28), MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2C4));
        t17 = Pixelfactor.IP.Engine.SectorExtensions.GetRandomSafeDeploymentSectorPositionOrNull(sector, 0, 0, x3);
        local_0 = t17;
        local_8 = x1;
        if ((t17 & 0xff) == 0) goto L_1ECA2A4;
        System.Nullable<Vector3>.get_Value(sp);
        t18 = Pixelfactor.IP.Testing.Spawning.SpawnUtils.TrySpawnUnit(MEM64(x24 + 0xC8), sector, this.faction, 1, 0, 1, 0);
        if (MEM32(local_b0 + 0xE0) != 0) {
            x24 = t18;
            goto L_1ECA224;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
        x24 = t18;
        L_1ECA224:
        t19 = UnityEngine.Object.op_Inequality(x24, 0);
        if ((t19 & 1) == 0) goto L_1ECA2A4;
        if (this.units == 0) {
            x0 = this.units;
            goto L_1ECA2D4;
        }
        MEM32(this.units + 0x1C) = (MEM32(this.units + 0x1C) + 1);
        if (MEM64(this.units + 0x10) == 0) {
            x0 = this.units;
            goto L_1ECA2D4;
        }
        if (MEM64(this.units + 0x18) >= MEM32(MEM64(this.units + 0x10) + 0x18)) {
            x0 = this.units;
            x9 = methodof(System.Collections.Generic.List<Unit>.Add());
            goto L_1ECA290;
        }
        MEM32(this.units + 0x18) = (MEM64(this.units + 0x18) + 1);
        MEM64((MEM64(this.units + 0x10) + MEM64(this.units + 0x18)) + 0x20) = x24;
        IL2CPP_WRITE_BARRIER(((MEM64(this.units + 0x10) + MEM64(this.units + 0x18)) + 0x20), x24);
        goto L_1ECA2A4;
        L_1ECA290:
        System.Collections.Generic.List<object>.AddWithResize(x0, x24);
        L_1ECA2A4:
        if (MEM64(this.units + 0x18) != MEM32(MEM64(this.units + 0x10) + 0x18)) {
            x23 = (x23 - 1);
            goto L_1ECA000;
        }
        L_1ECA2AC:
        return;
        L_1ECA2D4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
