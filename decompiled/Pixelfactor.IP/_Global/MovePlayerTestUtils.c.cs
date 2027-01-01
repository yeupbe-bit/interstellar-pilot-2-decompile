// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 959
// ============================================================================
private sealed class MovePlayerTestUtils.<>c
{
    // ---- Fields ----
    public static readonly MovePlayerTestUtils.<>c <>9; // 0x0
    public static Func<Unit, bool> <>9__2_0; // 0x8
    public static Func<Unit, bool> <>9__3_0; // 0x10
    public static Func<Unit, bool> <>9__4_0; // 0x18
    public static Func<Unit, bool> <>9__5_0; // 0x20
    public static Func<Unit, bool> <>9__6_0; // 0x28
    public static Func<Unit, bool> <>9__7_0; // 0x30
    public static Func<Unit, bool> <>9__8_0; // 0x38
    public static Func<Unit, bool> <>9__10_0; // 0x40
    public static Func<Unit, bool> <>9__11_0; // 0x48
    public static Func<Unit, bool> <>9__16_0; // 0x50
    public static Func<Sector, bool> <>9__24_0; // 0x58
    public static Func<Sector, bool> <>9__25_0; // 0x60
    public static Func<Sector, bool> <>9__26_0; // 0x68

    // ---- Methods ----

    // RVA: 0x1ECD634 Offset: 0x1ECD634
    private static void .cctor()
    {
        if ((*(0x3B0A87C) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c));
            goto L_1ECD664;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c));
        *(0x3B0A87C) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c));
        L_1ECD664:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_1ECD6A0;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_1ECD6A0:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1ECD6A4 Offset: 0x1ECD6A4
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1ECD6AC Offset: 0x1ECD6AC
    internal bool <MoveToRandomShipUnderAttack>b__2_0(Unit unit)
    {
        if (unit == 0) {
            x0 = this;
            x1 = unit;
            goto L_1ECD6EC;
        }
        t1 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
        if (t1 != 1) goto L_1ECD6E0;
        return Pixelfactor.IP.Engine.Unit.IsUnderAttack(unit, 0); // tail call
        L_1ECD6E0:
        return 0;
        L_1ECD6EC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1ECD6F0 Offset: 0x1ECD6F0
    internal bool <MoveToRandomForeignCloakedShip>b__3_0(Unit unit)
    {
        if (unit == 0) {
            x0 = this;
            x1 = unit;
            goto L_1ECD72C;
        }
        t1 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
        if (t1 != 1) goto L_1ECD720;
        return Pixelfactor.IP.Engine.Unit.get_IsFullyCloaked(unit); // tail call
        L_1ECD720:
        return 0;
        L_1ECD72C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1ECD730 Offset: 0x1ECD730
    internal bool <MoveToBountyTarget>b__4_0(Unit unit)
    {
        if ((*(0x3B0A87D) & 1) != 0) {
            x0 = this;
            x1 = unit;
            x19 = unit;
            goto L_1ECD75C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
        *(0x3B0A87D) = 1;
        L_1ECD75C:
        if (unit == 0) goto L_1ECD7B0;
        t1 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
        if (t1 != 1) goto L_1ECD7A0;
        if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) goto L_1ECD78C;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
        L_1ECD78C:
        return Pixelfactor.IP.Engine.UnitExtensions.UnitPilotHasBounty(unit); // tail call
        L_1ECD7A0:
        return 0;
        L_1ECD7B0:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1ECD7B4 Offset: 0x1ECD7B4
    internal bool <MoveToBountyTargetUnderAttack>b__5_0(Unit unit)
    {
        if ((*(0x3B0A87E) & 1) != 0) {
            x0 = this;
            x1 = unit;
            x19 = unit;
            goto L_1ECD7E0;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
        *(0x3B0A87E) = 1;
        L_1ECD7E0:
        if (unit == 0) goto L_1ECD84C;
        t1 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
        if (t1 != 1) goto L_1ECD83C;
        t2 = Pixelfactor.IP.Engine.Unit.IsUnderAttack(unit, 0);
        if ((t2 & 1) == 0) goto L_1ECD83C;
        if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) goto L_1ECD828;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
        L_1ECD828:
        return Pixelfactor.IP.Engine.UnitExtensions.UnitPilotHasBounty(unit); // tail call
        L_1ECD83C:
        return 0;
        L_1ECD84C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1ECD850 Offset: 0x1ECD850
    internal bool <MoveToRandomUnitUnderAttack>b__6_0(Unit unit)
    {
        if (unit == 0) {
            x0 = this;
            x1 = unit;
            goto L_1ECD864;
        }
        return Pixelfactor.IP.Engine.Unit.IsUnderAttack(unit, 0); // tail call
        L_1ECD864:
        local_-10 = x30;
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1ECD86C Offset: 0x1ECD86C
    internal bool <MoveToRandomLab>b__7_0(Unit unit)
    {
        if ((*(0x3B0A87F) & 1) != 0) {
            x0 = this;
            x1 = unit;
            x19 = unit;
            goto L_1ECD898;
        }
        IL2CPP_RUNTIME_CLASS_INIT("Lab" /* string literal */);
        *(0x3B0A87F) = 1;
        L_1ECD898:
        if (unit == 0) goto L_1ECD8FC;
        t1 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
        if (t1 != 2) goto L_1ECD8EC;
        if (MEM64(unit + 0xE0) == 0) {
            x0 = t1;
            goto L_1ECD8FC;
        }
        if (MEM32(MEM64(unit + 0xE0) + 0x38) != 4) goto L_1ECD8EC;
        if (MEM64(unit + 0x28) == 0) {
            x0 = MEM64(unit + 0x28);
            goto L_1ECD8FC;
        }
        return System.String.Contains(MEM64(unit + 0x28), "Lab" /* string literal */, 3); // tail call
        L_1ECD8EC:
        return 0;
        L_1ECD8FC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1ECD900 Offset: 0x1ECD900
    internal bool <MoveToRandomBar>b__8_0(Unit unit)
    {
        if (unit == 0) {
            x0 = this;
            x1 = unit;
            goto L_1ECD944;
        }
        t1 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
        if (t1 != 2) goto L_1ECD938;
        if (MEM64(unit + 0xE0) == 0) {
            x0 = t1;
            goto L_1ECD944;
        }
        x0 = (MEM32(MEM64(unit + 0xE0) + 0x38) == 0x200 ? 1 : 0);
        goto L_1ECD93C;
        L_1ECD938:
        x0 = 0;
        L_1ECD93C:
        return x0;
        L_1ECD944:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1ECD948 Offset: 0x1ECD948
    internal bool <MoveToUnitUnderConstruction>b__10_0(Unit unit)
    {
        if (unit == 0) {
            x0 = this;
            x1 = unit;
            goto L_1ECD984;
        }
        t1 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
        if (t1 != 2) goto L_1ECD978;
        return Pixelfactor.IP.Engine.Unit.get_IsUnderConstruction(unit); // tail call
        L_1ECD978:
        return 0;
        L_1ECD984:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1ECD988 Offset: 0x1ECD988
    internal bool <MoveToRandomNonGenericBanditShip>b__11_0(Unit e)
    {
        if ((*(0x3B0A880) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            goto L_1ECD9C0;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        IL2CPP_RUNTIME_CLASS_INIT("Bandits" /* string literal */);
        *(0x3B0A880) = 1;
        L_1ECD9C0:
        if (e == 0) goto L_1ECDA2C;
        if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
            x20 = MEM64(e + 0xA8);
            goto L_1ECD9E0;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
        x20 = MEM64(e + 0xA8);
        L_1ECD9E0:
        t1 = UnityEngine.Object.op_Inequality(x20, 0);
        if ((t1 & 1) == 0) goto L_1ECDA1C;
        if (MEM64(e + 0xA8) == 0) {
            x0 = t1;
            goto L_1ECDA2C;
        }
        return System.String.op_Inequality(MEM64(MEM64(e + 0xA8) + 0x1E8), "Bandits" /* string literal */); // tail call
        L_1ECDA1C:
        return 0;
        L_1ECDA2C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1ECDA30 Offset: 0x1ECDA30
    internal bool <MoveToAbandonedShip>b__16_0(Unit unit)
    {
        if ((*(0x3B0A881) & 1) != 0) {
            x0 = this;
            x1 = unit;
            x19 = unit;
            goto L_1ECDA5C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0A881) = 1;
        L_1ECDA5C:
        if (unit == 0) goto L_1ECDAB8;
        t1 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
        if (t1 != 1) goto L_1ECDAA8;
        if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
            x19 = MEM64(unit + 0xA8);
            goto L_1ECDA90;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
        x19 = MEM64(unit + 0xA8);
        L_1ECDA90:
        return UnityEngine.Object.op_Equality(x19, 0); // tail call
        L_1ECDAA8:
        return 0;
        L_1ECDAB8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1ECDABC Offset: 0x1ECDABC
    internal bool <MoveLocalUnitToAnotherSector>b__24_0(Sector e)
    {
        if ((*(0x3B0A882) & 1) != 0) {
            x1 = e;
            x19 = e;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            goto L_1ECDAFC;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0A882) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
        L_1ECDAFC:
        if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1ECDB0C;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
        L_1ECDB0C:
        if (*(0x3B067FB) != 0) goto L_1ECDB2C;
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
        *(0x3B067FB) = 1;
        L_1ECDB2C:
        if (MEM32(MEM64(x20) + 0xE0) != 0) {
            x0 = MEM64(x20);
            goto L_1ECDB40;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
        x0 = MEM64(x20);
        L_1ECDB40:
        if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1ECDB80;
        if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
            x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
            goto L_1ECDB68;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
        x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
        L_1ECDB68:
        return UnityEngine.Object.op_Inequality(e, x20); // tail call
        L_1ECDB80:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1ECDB84 Offset: 0x1ECDB84
    internal bool <MoveLocalUnitToFringeSector>b__25_0(Sector e)
    {
        if ((*(0x3B0A883) & 1) != 0) {
            x1 = e;
            x19 = e;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            goto L_1ECDBC4;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0A883) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
        L_1ECDBC4:
        if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1ECDBD4;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
        L_1ECDBD4:
        if (*(0x3B067FB) != 0) goto L_1ECDBF4;
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
        *(0x3B067FB) = 1;
        L_1ECDBF4:
        if (MEM32(MEM64(x20) + 0xE0) != 0) {
            x0 = MEM64(x20);
            goto L_1ECDC08;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
        x0 = MEM64(x20);
        L_1ECDC08:
        if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1ECDC74;
        if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
            x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
            goto L_1ECDC30;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
        x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
        L_1ECDC30:
        t1 = UnityEngine.Object.op_Inequality(e, x20);
        if ((t1 & 1) == 0) goto L_1ECDC64;
        if (e == 0) {
            x0 = t1;
            goto L_1ECDC74;
        }
        t2 = Pixelfactor.IP.Engine.Sector.get_FringeSectorRating(e);
        x0 = (t2 > ? ? 1 : 0);
        goto L_1ECDC68;
        L_1ECDC64:
        x0 = 0;
        L_1ECDC68:
        return x0;
        L_1ECDC74:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1ECDC78 Offset: 0x1ECDC78
    internal bool <MoveLocalUnitToPlanetSector>b__26_0(Sector e)
    {
        if ((*(0x3B0A884) & 1) != 0) {
            x1 = e;
            x19 = e;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            goto L_1ECDCB8;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0A884) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
        L_1ECDCB8:
        if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1ECDCC8;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
        L_1ECDCC8:
        if (*(0x3B067FB) != 0) goto L_1ECDCE8;
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
        *(0x3B067FB) = 1;
        L_1ECDCE8:
        if (MEM32(MEM64(x20) + 0xE0) != 0) {
            x0 = MEM64(x20);
            goto L_1ECDCFC;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
        x0 = MEM64(x20);
        L_1ECDCFC:
        if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1ECDD58;
        if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
            x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
            goto L_1ECDD24;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
        x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
        L_1ECDD24:
        t1 = UnityEngine.Object.op_Inequality(e, x20);
        if ((t1 & 1) == 0) goto L_1ECDD48;
        if (e == 0) {
            x0 = t1;
            goto L_1ECDD58;
        }
        x0 = ((MEM8(e + 0x5C) >> 1) & 0x1);
        goto L_1ECDD4C;
        L_1ECDD48:
        x0 = 0;
        L_1ECDD4C:
        return x0;
        L_1ECDD58:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
