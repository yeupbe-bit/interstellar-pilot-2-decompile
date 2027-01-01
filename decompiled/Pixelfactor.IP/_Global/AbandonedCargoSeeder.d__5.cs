// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1557
// ============================================================================
private sealed class AbandonedCargoSeeder.<SpawnStorageLockerYield>d__5 : IEnumerable<Unit>, IEnumerable, IEnumerator<Unit>, IEnumerator, IDisposable
{
    // ---- Fields ----
    private int <>1__state; // 0x10
    private Unit <>2__current; // 0x18
    private int <>l__initialThreadId; // 0x20
    private Vector3 sectorPosition; // 0x24
    public Vector3 <>3__sectorPosition; // 0x30
    private Sector sector; // 0x40
    public Sector <>3__sector; // 0x48
    private int containerCount; // 0x50
    public int <>3__containerCount; // 0x54
    private IEnumerable<CargoClass> possibleCargoTypes; // 0x58
    public IEnumerable<CargoClass> <>3__possibleCargoTypes; // 0x60
    private int totalMoneyValue; // 0x68
    public int <>3__totalMoneyValue; // 0x6C

    // ---- Methods ----

    // RVA: 0x2011E30 Offset: 0x2011E30
    public void .ctor(int <>1__state)
    {
        System.Object.ctor(this);
        this.<>1__state = <>1__state;
        t1 = System.Environment.get_CurrentManagedThreadId();
        this.<>l__initialThreadId = t1;
        return;
    }

    // RVA: 0x2012574 Offset: 0x2012574
    private void System.IDisposable.Dispose()
    {
        return;
    }

    // RVA: 0x2012578 Offset: 0x2012578
    private bool MoveNext()
    {
        if ((*(0x3B0B472) & 1) != 0) {
            x19 = this;
            goto L_20125B0;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldHelper));
        *(0x3B0B472) = 1;
        L_20125B0:
        if (this.<>1__state == 1) {
            x0 = 0;
            goto L_20126DC;
        }
        if (this.<>1__state != 0) {
            x0 = 0;
            goto L_20126E4;
        }
        this.<>1__state = -1;
        MEM32(this + 0x28) = 0;
        if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            goto L_20125E8;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
        x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
        L_20125E8:
        if (*(0x3B07B16) != 0) goto L_2012608;
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
        *(0x3B07B16) = 1;
        L_2012608:
        if (MEM32(MEM64(x20) + 0xE0) != 0) {
            x0 = MEM64(x20);
            goto L_201261C;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
        x0 = MEM64(x20);
        L_201261C:
        if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20126F0;
        if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) == 0) goto L_20126F0;
        if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) + 0x188) == 0) goto L_20126F0;
        if (MEM32(typeof(Pixelfactor.IP.Engine.WorldHelper) + 0xE0) != 0) {
            x20 = MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) + 0x188) + 0xC8);
            x21 = this.sector;
            goto L_2012658;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldHelper));
        x20 = MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) + 0x188) + 0xC8);
        x21 = this.sector;
        L_2012658:
        t1 = Pixelfactor.IP.Engine.WorldHelper.SpawnUnit(x20, x21, 0, 1, 0);
        if (t1 == 0) {
            x0 = t1;
            goto L_20126F0;
        }
        t2 = UnityEngine.Component.get_transform(t1);
        if (t2 == 0) {
            x0 = t2;
            goto L_20126F0;
        }
        UnityEngine.Transform.set_localPosition(t2, 0);
        t3 = UnityEngine.Component.get_transform(t1);
        Pixelfactor.IP.TransformExtensions.SetRandomLocalYRotation(t3);
        Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedCargo.AbandonedCargoSeeder.SpawnCargoBayComponentCargo(t1, this.containerCount, this.possibleCargoTypes, this.totalMoneyValue);
        this.<>2__current = t1;
        IL2CPP_WRITE_BARRIER((this + 0x18), t1);
        x0 = 1;
        x8 = 1;
        goto L_20126E0;
        L_20126DC:
        x8 = -1;
        L_20126E0:
        this.<>1__state = x8;
        L_20126E4:
        return x0;
        L_20126F0:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x20126F4 Offset: 0x20126F4
    private Unit System.Collections.Generic.IEnumerator<Pixelfactor.IP.Engine.Unit>.get_Current()
    {
        return this.<>2__current;
    }

    // RVA: 0x20126FC Offset: 0x20126FC
    private void System.Collections.IEnumerator.Reset()
    {
        il2cpp_helper_0xB0E95C(typeof(System.NotSupportedException));
        il2cpp_helper_0xB0EBB0(x0);
        il2cpp_helper_0x8B28EC(x0);
        System.NotSupportedException.ctor(x0);
        il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedCargo.AbandonedCargoSeeder.<SpawnStorageLockerYield>d__5.System.Collections.IEnumerator.Reset()));
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x201273C Offset: 0x201273C
    private object System.Collections.IEnumerator.get_Current()
    {
        return this.<>2__current;
    }

    // RVA: 0x2012744 Offset: 0x2012744
    private IEnumerator<Unit> System.Collections.Generic.IEnumerable<Pixelfactor.IP.Engine.Unit>.GetEnumerator()
    {
        if ((*(0x3B0B473) & 1) != 0) {
            x19 = this;
            goto L_2012770;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedCargo.AbandonedCargoSeeder.<SpawnStorageLockerYield>d__5));
        *(0x3B0B473) = 1;
        L_2012770:
        if (this.<>1__state != 2) goto L_201279C;
        t1 = System.Environment.get_CurrentManagedThreadId();
        if (this.<>l__initialThreadId != t1) goto L_201279C;
        this.<>1__state = 0;
        x20 = this;
        goto L_20127CC;
        L_201279C:
        il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedCargo.AbandonedCargoSeeder.<SpawnStorageLockerYield>d__5));
        if (x0 == 0) goto L_201281C;
        System.Object.ctor(x0);
        MEM32(x0 + 0x10) = 0;
        t2 = System.Environment.get_CurrentManagedThreadId();
        MEM32(x0 + 0x20) = t2;
        x20 = x0;
        L_20127CC:
        MEM64(x20 + 0x40) = this.<>3__sector;
        IL2CPP_WRITE_BARRIER((x20 + 0x40), this.<>3__sector);
        MEM32(x20 + 0x2C) = MEM32(this + 0x38);
        MEM64(x20 + 0x24) = this.<>3__sectorPosition;
        MEM32(x20 + 0x50) = this.<>3__containerCount;
        MEM32(x20 + 0x68) = this.<>3__totalMoneyValue;
        MEM64(x20 + 0x58) = this.<>3__possibleCargoTypes;
        IL2CPP_WRITE_BARRIER((x20 + 0x58), this.<>3__possibleCargoTypes);
        return x20;
        L_201281C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x2012820 Offset: 0x2012820
    private IEnumerator System.Collections.IEnumerable.GetEnumerator()
    {
        return Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedCargo.AbandonedCargoSeeder.<SpawnStorageLockerYield>d__5.System.Collections.Generic.IEnumerable<Pixelfactor.IP.Engine.Unit>.GetEnumerator(this); // tail call
    }
}
