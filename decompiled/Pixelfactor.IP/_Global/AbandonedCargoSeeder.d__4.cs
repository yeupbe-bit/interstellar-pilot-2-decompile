// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1556
// ============================================================================
private sealed class AbandonedCargoSeeder.<SpawnContainersYield>d__4 : IEnumerable<Unit>, IEnumerable, IEnumerator<Unit>, IEnumerator, IDisposable
{
    // ---- Fields ----
    private int <>1__state; // 0x10
    private Unit <>2__current; // 0x18
    private int <>l__initialThreadId; // 0x20
    private int totalMoneyValue; // 0x24
    public int <>3__totalMoneyValue; // 0x28
    private IEnumerable<CargoClass> possibleCargoTypes; // 0x30
    public IEnumerable<CargoClass> <>3__possibleCargoTypes; // 0x38
    private int containerCount; // 0x40
    public int <>3__containerCount; // 0x44
    private Vector3 sectorPosition; // 0x48
    public Vector3 <>3__sectorPosition; // 0x54
    private AbandonedCargoSeederSettings settings; // 0x60
    public AbandonedCargoSeederSettings <>3__settings; // 0x68
    private Sector sector; // 0x70
    public Sector <>3__sector; // 0x78
    private int <remainingMoneyValue>5__2; // 0x80
    private int <j>5__3; // 0x84

    // ---- Methods ----

    // RVA: 0x2011DFC Offset: 0x2011DFC
    public void .ctor(int <>1__state)
    {
        System.Object.ctor(this);
        this.<>1__state = <>1__state;
        t1 = System.Environment.get_CurrentManagedThreadId();
        this.<>l__initialThreadId = t1;
        return;
    }

    // RVA: 0x2012208 Offset: 0x2012208
    private void System.IDisposable.Dispose()
    {
        return;
    }

    // RVA: 0x201220C Offset: 0x201220C
    private bool MoveNext()
    {
        if ((*(0x3B0B470) & 1) != 0) {
            x19 = this;
            goto L_2012240;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<CargoClass>()));
        *(0x3B0B470) = 1;
        L_2012240:
        if (this.<>1__state == 1) goto L_2012264;
        if (this.<>1__state != 0) goto L_20122BC;
        this.<>1__state = -1;
        this.<remainingMoneyValue>5__2 = this.totalMoneyValue;
        this.<j>5__3 = 0;
        x8 = this.<>1__state;
        goto L_2012278;
        L_2012264:
        this.<>1__state = -1;
        this.<j>5__3 = (this.<j>5__3 + 1);
        x8 = (this.<j>5__3 + 1);
        L_2012278:
        if (x8 >= this.containerCount) goto L_20122BC;
        t1 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(this.possibleCargoTypes);
        if (this.<j>5__3 != (this.containerCount - 1)) {
            x20 = t1;
            goto L_20122C4;
        }
        if (t1 != 0) {
            x0 = t1;
            x20 = t1;
            x8 = this.<remainingMoneyValue>5__2;
            goto L_2012344;
        }
        x0 = t1;
        goto L_2012430;
        L_20122BC:
        x0 = 0;
        goto L_201241C;
        L_20122C4:
        t2 = UnityEngine.Random.Range(0, x1);
        if (*(0x3B0729D) != 0) {
            f8 = t2;
            f9 = (float)(this.<remainingMoneyValue>5__2);
            goto L_2012308;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
        *(0x3B0729D) = 1;
        f8 = t2;
        f9 = (float)(this.<remainingMoneyValue>5__2);
        L_2012308:
        if (MEM32(typeof(System.Math) + 0xE0) != 0) {
            f8 = (f8 * f9);
            x0 = typeof(System.Math);
            goto L_2012324;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
        f8 = (f8 * f9);
        L_2012324:
        if (x20 == 0) goto L_2012430;
        x8 = (((int)(f8)) == 0x7f800000 ? -0x80000000 : x9);
        L_2012344:
        if (this.containerCount < 2) {
            f8 = MEM32(this + 0x50);
            f9 = this.sectorPosition;
            x21 = ((x8 / MEM32(x20 + 0x28)) > 1 ? (x8 / MEM32(x20 + 0x28)) : (0 + 1));
            goto L_201239C;
        }
        Pixelfactor.IP.Geometry.RandomXZUnitVector();
        t3 = UnityEngine.Random.Range(0, x1);
        f8 = (MEM32(this + 0x50) + (f2 * t3));
        f9 = (this.sectorPosition + (f0 * t3));
        x21 = ((x8 / MEM32(x20 + 0x28)) > 1 ? (x8 / MEM32(x20 + 0x28)) : (0 + 1));
        L_201239C:
        if (this.settings == 0) goto L_2012430;
        t4 = UnityEngine.Random.Range(0, x1);
        t5 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedCargo.AbandonedCargoSeeder.CreateAndSetupContainerUnit(x20, x21, this.sector, x3);
        if (t5 == 0) {
            x0 = t5;
            goto L_2012430;
        }
        if (MEM64(t5 + 0x80) == 0) {
            x0 = MEM64(t5 + 0x80);
            goto L_2012430;
        }
        t6 = Pixelfactor.IP.Engine.Cargo.get_CreditsValue(MEM64(t5 + 0x80));
        this.<remainingMoneyValue>5__2 = (this.<remainingMoneyValue>5__2 - t6);
        if (MEM64(t5 + 0x80) == 0) {
            x0 = MEM64(t5 + 0x80);
            goto L_2012430;
        }
        Pixelfactor.IP.Engine.Cargo.SetHealthBasedOnVolume(MEM64(t5 + 0x80));
        this.<>2__current = t5;
        IL2CPP_WRITE_BARRIER((this + 0x18), t5);
        MEM32((this + 0x18) - 0x8) = 1;
        x0 = 1;
        L_201241C:
        return x0;
        L_2012430:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x2012434 Offset: 0x2012434
    private Unit System.Collections.Generic.IEnumerator<Pixelfactor.IP.Engine.Unit>.get_Current()
    {
        return this.<>2__current;
    }

    // RVA: 0x201243C Offset: 0x201243C
    private void System.Collections.IEnumerator.Reset()
    {
        il2cpp_helper_0xB0E95C(typeof(System.NotSupportedException));
        il2cpp_helper_0xB0EBB0(x0);
        il2cpp_helper_0x8B28EC(x0);
        System.NotSupportedException.ctor(x0);
        il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedCargo.AbandonedCargoSeeder.<SpawnContainersYield>d__4.System.Collections.IEnumerator.Reset()));
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x201247C Offset: 0x201247C
    private object System.Collections.IEnumerator.get_Current()
    {
        return this.<>2__current;
    }

    // RVA: 0x2012484 Offset: 0x2012484
    private IEnumerator<Unit> System.Collections.Generic.IEnumerable<Pixelfactor.IP.Engine.Unit>.GetEnumerator()
    {
        if ((*(0x3B0B471) & 1) != 0) {
            x19 = this;
            goto L_20124B0;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedCargo.AbandonedCargoSeeder.<SpawnContainersYield>d__4));
        *(0x3B0B471) = 1;
        L_20124B0:
        if (this.<>1__state != 2) goto L_20124DC;
        t1 = System.Environment.get_CurrentManagedThreadId();
        if (this.<>l__initialThreadId != t1) goto L_20124DC;
        this.<>1__state = 0;
        x20 = this;
        goto L_201250C;
        L_20124DC:
        il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedCargo.AbandonedCargoSeeder.<SpawnContainersYield>d__4));
        if (x0 == 0) goto L_201256C;
        System.Object.ctor(x0);
        MEM32(x0 + 0x10) = 0;
        t2 = System.Environment.get_CurrentManagedThreadId();
        MEM32(x0 + 0x20) = t2;
        x20 = x0;
        L_201250C:
        MEM64(x20 + 0x70) = this.<>3__sector;
        IL2CPP_WRITE_BARRIER((x20 + 0x70), this.<>3__sector);
        MEM32(x20 + 0x50) = MEM32(this + 0x5C);
        MEM64(x20 + 0x48) = this.<>3__sectorPosition;
        MEM32(x20 + 0x40) = this.<>3__containerCount;
        MEM32(x20 + 0x24) = this.<>3__totalMoneyValue;
        MEM64(x20 + 0x30) = this.<>3__possibleCargoTypes;
        IL2CPP_WRITE_BARRIER((x20 + 0x30), this.<>3__possibleCargoTypes);
        MEM64(x20 + 0x60) = this.<>3__settings;
        IL2CPP_WRITE_BARRIER((x20 + 0x60), this.<>3__settings);
        return x20;
        L_201256C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x2012570 Offset: 0x2012570
    private IEnumerator System.Collections.IEnumerable.GetEnumerator()
    {
        return Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.AbandonedCargo.AbandonedCargoSeeder.<SpawnContainersYield>d__4.System.Collections.Generic.IEnumerable<Pixelfactor.IP.Engine.Unit>.GetEnumerator(this); // tail call
    }
}
