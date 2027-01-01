// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 495
// ============================================================================
private sealed class SkirmishHelper.<GetAvailableVanillaShips>d__0 : IEnumerable<UnitClass>, IEnumerable, IEnumerator<UnitClass>, IEnumerator, IDisposable
{
    // ---- Fields ----
    private int <>1__state; // 0x10
    private UnitClass <>2__current; // 0x18
    private int <>l__initialThreadId; // 0x20
    private UnitClass[] <>7__wrap1; // 0x28
    private int <>7__wrap2; // 0x30

    // ---- Methods ----

    // RVA: 0x21B143C Offset: 0x21B143C
    public void .ctor(int <>1__state)
    {
        System.Object.ctor(this);
        this.<>1__state = <>1__state;
        t1 = System.Environment.get_CurrentManagedThreadId();
        this.<>l__initialThreadId = t1;
        return;
    }

    // RVA: 0x21B22CC Offset: 0x21B22CC
    private void System.IDisposable.Dispose()
    {
        return;
    }

    // RVA: 0x21B22D0 Offset: 0x21B22D0
    private bool MoveNext()
    {
        if ((*(0x3B0C315) & 1) != 0) {
            x19 = this;
            goto L_21B2300;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
        *(0x3B0C315) = 1;
        L_21B2300:
        if (this.<>1__state == 1) goto L_21B2390;
        if (this.<>1__state != 0) goto L_21B243C;
        this.<>1__state = -1;
        if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            goto L_21B2330;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
        x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
        L_21B2330:
        if (*(0x3B07B16) != 0) goto L_21B2350;
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
        *(0x3B07B16) = 1;
        L_21B2350:
        if (MEM32(MEM64(x20) + 0xE0) != 0) {
            x0 = MEM64(x20);
            goto L_21B2364;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
        x0 = MEM64(x20);
        L_21B2364:
        if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21B246C;
        this.<>7__wrap1 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x228);
        IL2CPP_WRITE_BARRIER((this + 0x28), MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x228));
        MEM32((this + 0x28) + 0x8) = 0;
        x8 = 0;
        goto L_21B2418;
        L_21B2390:
        this.<>1__state = -1;
        goto L_21B240C;
        L_21B239C:
        if (this.<>1__state >= 1) goto L_21B2470;
        if (MEM64((x9 + x8) + 0x20) == 0) goto L_21B246C;
        if (MEM8(MEM64((x9 + x8) + 0x20) + 0xA7) == 0) goto L_21B240C;
        if (MEM8(MEM64((x9 + x8) + 0x20) + 0xA8) == 0) goto L_21B240C;
        if (MEM8(MEM64((x9 + x8) + 0x20) + 0xA4) == 0) goto L_21B240C;
        t1 = Pixelfactor.IP.Engine.UnitClass.GetEffectivenessAtStrategy(MEM64((x9 + x8) + 0x20), 1);
        if (t1 > *(0x2ADDD84)) {
            x20 = MEM64((x9 + x8) + 0x20);
            goto L_21B23FC;
        }
        t2 = Pixelfactor.IP.Engine.UnitClass.GetEffectivenessAtStrategy(MEM64((x9 + x8) + 0x20), 2);
        if (t2 <= *(0x2ADDD84)) goto L_21B240C;
        x20 = MEM64((x9 + x8) + 0x20);
        L_21B23FC:
        t3 = Pixelfactor.IP.Engine.UnitClass.get_IsBarebonesShip(x20);
        if ((t3 & 1) == 0) goto L_21B2450;
        L_21B240C:
        this.<>7__wrap2 = (this.<>7__wrap2 + 1);
        x8 = (this.<>7__wrap2 + 1);
        L_21B2418:
        if (this.<>7__wrap1 == 0) {
            x0 = (this + 0x28);
            goto L_21B246C;
        }
        if (x8 < MEM32(this.<>7__wrap1 + 0x18)) {
            x0 = (this + 0x28);
            x9 = this.<>7__wrap1;
            goto L_21B239C;
        }
        MEM64((this + 0x28)) = 0;
        IL2CPP_WRITE_BARRIER((this + 0x28), 0);
        L_21B243C:
        x0 = 0;
        L_21B2440:
        return x0;
        L_21B2450:
        this.<>2__current = x20;
        IL2CPP_WRITE_BARRIER((this + 0x18), x20);
        MEM32((this + 0x18) - 0x8) = 1;
        x0 = 1;
        goto L_21B2440;
        L_21B246C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        L_21B2470:
        il2cpp_helper_0xB0EBC8(x0);
    }

    // RVA: 0x21B2474 Offset: 0x21B2474
    private UnitClass System.Collections.Generic.IEnumerator<Pixelfactor.IP.Engine.UnitClass>.get_Current()
    {
        return this.<>2__current;
    }

    // RVA: 0x21B247C Offset: 0x21B247C
    private void System.Collections.IEnumerator.Reset()
    {
        il2cpp_helper_0xB0E95C(typeof(System.NotSupportedException));
        il2cpp_helper_0xB0EBB0(x0);
        il2cpp_helper_0x8B28EC(x0);
        System.NotSupportedException.ctor(x0);
        il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishHelper.<GetAvailableVanillaShips>d__0.System.Collections.IEnumerator.Reset()));
        il2cpp_helper_0xB0EA70(x0);
    }

    // RVA: 0x21B24BC Offset: 0x21B24BC
    private object System.Collections.IEnumerator.get_Current()
    {
        return this.<>2__current;
    }

    // RVA: 0x21B24C4 Offset: 0x21B24C4
    private IEnumerator<UnitClass> System.Collections.Generic.IEnumerable<Pixelfactor.IP.Engine.UnitClass>.GetEnumerator()
    {
        if ((*(0x3B0C316) & 1) != 0) {
            x19 = this;
            goto L_21B24F0;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishHelper.<GetAvailableVanillaShips>d__0));
        *(0x3B0C316) = 1;
        L_21B24F0:
        if (this.<>1__state != 2) goto L_21B2518;
        t1 = System.Environment.get_CurrentManagedThreadId();
        if (this.<>l__initialThreadId != t1) goto L_21B2518;
        this.<>1__state = 0;
        goto L_21B2548;
        L_21B2518:
        il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishHelper.<GetAvailableVanillaShips>d__0));
        if (x0 == 0) goto L_21B2558;
        System.Object.ctor(x0);
        MEM32(x0 + 0x10) = 0;
        t2 = System.Environment.get_CurrentManagedThreadId();
        MEM32(x0 + 0x20) = t2;
        x19 = x0;
        L_21B2548:
        return x19;
        L_21B2558:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x21B255C Offset: 0x21B255C
    private IEnumerator System.Collections.IEnumerable.GetEnumerator()
    {
        return Pixelfactor.IP.UI.Screens.Skirmish.SkirmishHelper.<GetAvailableVanillaShips>d__0.System.Collections.Generic.IEnumerable<Pixelfactor.IP.Engine.UnitClass>.GetEnumerator(this); // tail call
    }
}
