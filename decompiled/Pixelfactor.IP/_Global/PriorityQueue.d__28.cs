// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 36
// ============================================================================
private sealed class PriorityQueue.<GetEnumerator>d__28<TValue, TPriority> : IEnumerator<PriorityQueueItem<TValue, TPriority>>, IEnumerator, IDisposable
{
    // ---- Fields ----
    private int <>1__state; // 0x0
    private PriorityQueueItem<TValue, TPriority> <>2__current; // 0x0
    public PriorityQueue<TValue, TPriority> <>4__this; // 0x0
    private int <i>5__2; // 0x0

    // ---- Methods ----

    public void .ctor(int <>1__state) { /* no native body (RVA: -1) */ }

    // GenericInstMethod: PriorityQueue.<GetEnumerator>d__28<MineSearchSectorItem, float>..ctor
    // RVA: 0xEF9060 Offset: 0xEF9060
    public void .ctor(int <>1__state)
    {
        System.Object.ctor(this);
        MEM32(this + 0x10) = <>1__state;
        return;
    }

    // GenericInstMethod: PriorityQueue.<GetEnumerator>d__28<object, int>..ctor
    // RVA: 0xEF91DC Offset: 0xEF91DC
    public void .ctor(int <>1__state)
    {
        System.Object.ctor(this);
        MEM32(this + 0x10) = <>1__state;
        return;
    }

    // GenericInstMethod: PriorityQueue.<GetEnumerator>d__28<object, float>..ctor
    // RVA: 0xEF9330 Offset: 0xEF9330
    public void .ctor(int <>1__state)
    {
        System.Object.ctor(this);
        MEM32(this + 0x10) = <>1__state;
        return;
    }

    // GenericInstMethod: PriorityQueue.<GetEnumerator>d__28<RearmItem, float>..ctor
    // RVA: 0xEF9484 Offset: 0xEF9484
    public void .ctor(int <>1__state)
    {
        System.Object.ctor(this);
        MEM32(this + 0x10) = <>1__state;
        return;
    }

    // GenericInstMethod: PriorityQueue.<GetEnumerator>d__28<UnitSearchSectorItem, float>..ctor
    // RVA: 0xEF95F4 Offset: 0xEF95F4
    public void .ctor(int <>1__state)
    {
        System.Object.ctor(this);
        MEM32(this + 0x10) = <>1__state;
        return;
    }

    // GenericInstMethod: PriorityQueue.<GetEnumerator>d__28<WorldSeederUnitDiscoverySectorNode, float>..ctor
    // RVA: 0xEF9770 Offset: 0xEF9770
    public void .ctor(int <>1__state)
    {
        System.Object.ctor(this);
        MEM32(this + 0x10) = <>1__state;
        return;
    }

    // GenericInstMethod: PriorityQueue.<GetEnumerator>d__28<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
    // RVA: 0xEF98E0 Offset: 0xEF98E0
    public void .ctor(int <>1__state)
    {
        System.Object.ctor(this);
        if ((MEM8(MEM64(MEM64(MEM64(x2 + 0x20) + 0xC0)) + 0x132) & 1) != 0) {
            x0 = MEM64(MEM64(MEM64(x2 + 0x20) + 0xC0));
            x19 = <>1__state;
            x20 = this;
            goto L_EF9914;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x2 + 0x20) + 0xC0)));
        L_EF9914:
        il2cpp_helper_0x8B4EA4(this); // tail call
        return;
    }

    // GenericInstMethod: PriorityQueue.<GetEnumerator>d__28<AdvPathfinder.SectorPathNode, float>..ctor
    // RVA: 0xEF9E5C Offset: 0xEF9E5C
    public void .ctor(int <>1__state)
    {
        System.Object.ctor(this);
        MEM32(this + 0x10) = <>1__state;
        return;
    }

    // GenericInstMethod: PriorityQueue.<GetEnumerator>d__28<IntelUniversePathCalculator.UniversePathCalcNode, float>..ctor
    // RVA: 0xEF9FC0 Offset: 0xEF9FC0
    public void .ctor(int <>1__state)
    {
        System.Object.ctor(this);
        MEM32(this + 0x10) = <>1__state;
        return;
    }

    // GenericInstMethod: PriorityQueue.<GetEnumerator>d__28<NpcPathfinder.SectorPathNode, float>..ctor
    // RVA: 0xEFA13C Offset: 0xEFA13C
    public void .ctor(int <>1__state)
    {
        System.Object.ctor(this);
        MEM32(this + 0x10) = <>1__state;
        return;
    }

    // GenericInstMethod: PriorityQueue.<GetEnumerator>d__28<PathFinder.SectorPathNode, float>..ctor
    // RVA: 0xEFA294 Offset: 0xEFA294
    public void .ctor(int <>1__state)
    {
        System.Object.ctor(this);
        MEM32(this + 0x10) = <>1__state;
        return;
    }

    // GenericInstMethod: PriorityQueue.<GetEnumerator>d__28<WorldStationSeeder.StationSpawnSector, float>..ctor
    // RVA: 0xEFA428 Offset: 0xEFA428
    public void .ctor(int <>1__state)
    {
        System.Object.ctor(this);
        MEM32(this + 0x10) = <>1__state;
        return;
    }

    private void System.IDisposable.Dispose() { /* no native body (RVA: -1) */ }

    // GenericInstMethod: PriorityQueue.<GetEnumerator>d__28<MineSearchSectorItem, float>.System.IDisposable.Dispose
    // RVA: 0xEF9088 Offset: 0xEF9088
    private void System.IDisposable.Dispose()
    {
        return;
    }

    // GenericInstMethod: PriorityQueue.<GetEnumerator>d__28<object, int>.System.IDisposable.Dispose
    // RVA: 0xEF9204 Offset: 0xEF9204
    private void System.IDisposable.Dispose()
    {
        return;
    }

    // GenericInstMethod: PriorityQueue.<GetEnumerator>d__28<object, float>.System.IDisposable.Dispose
    // RVA: 0xEF9358 Offset: 0xEF9358
    private void System.IDisposable.Dispose()
    {
        return;
    }

    // GenericInstMethod: PriorityQueue.<GetEnumerator>d__28<RearmItem, float>.System.IDisposable.Dispose
    // RVA: 0xEF94AC Offset: 0xEF94AC
    private void System.IDisposable.Dispose()
    {
        return;
    }

    // GenericInstMethod: PriorityQueue.<GetEnumerator>d__28<UnitSearchSectorItem, float>.System.IDisposable.Dispose
    // RVA: 0xEF961C Offset: 0xEF961C
    private void System.IDisposable.Dispose()
    {
        return;
    }

    // GenericInstMethod: PriorityQueue.<GetEnumerator>d__28<WorldSeederUnitDiscoverySectorNode, float>.System.IDisposable.Dispose
    // RVA: 0xEF9798 Offset: 0xEF9798
    private void System.IDisposable.Dispose()
    {
        return;
    }

    // GenericInstMethod: PriorityQueue.<GetEnumerator>d__28<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.IDisposable.Dispose
    // RVA: 0xEF992C Offset: 0xEF992C
    private void System.IDisposable.Dispose()
    {
        return;
    }

    // GenericInstMethod: PriorityQueue.<GetEnumerator>d__28<AdvPathfinder.SectorPathNode, float>.System.IDisposable.Dispose
    // RVA: 0xEF9E84 Offset: 0xEF9E84
    private void System.IDisposable.Dispose()
    {
        return;
    }

    // GenericInstMethod: PriorityQueue.<GetEnumerator>d__28<IntelUniversePathCalculator.UniversePathCalcNode, float>.System.IDisposable.Dispose
    // RVA: 0xEF9FE8 Offset: 0xEF9FE8
    private void System.IDisposable.Dispose()
    {
        return;
    }

    // GenericInstMethod: PriorityQueue.<GetEnumerator>d__28<NpcPathfinder.SectorPathNode, float>.System.IDisposable.Dispose
    // RVA: 0xEFA164 Offset: 0xEFA164
    private void System.IDisposable.Dispose()
    {
        return;
    }

    // GenericInstMethod: PriorityQueue.<GetEnumerator>d__28<PathFinder.SectorPathNode, float>.System.IDisposable.Dispose
    // RVA: 0xEFA2BC Offset: 0xEFA2BC
    private void System.IDisposable.Dispose()
    {
        return;
    }

    // GenericInstMethod: PriorityQueue.<GetEnumerator>d__28<WorldStationSeeder.StationSpawnSector, float>.System.IDisposable.Dispose
    // RVA: 0xEFA450 Offset: 0xEFA450
    private void System.IDisposable.Dispose()
    {
        return;
    }

    private bool MoveNext() { /* no native body (RVA: -1) */ }

    // GenericInstMethod: PriorityQueue.<GetEnumerator>d__28<MineSearchSectorItem, float>.MoveNext
    // RVA: 0xEF908C Offset: 0xEF908C
    private bool MoveNext()
    {
        if (MEM32(this + 0x10) == 1) {
            x0 = this;
            x19 = this;
            x8 = MEM64(this + 0x40);
            goto L_EF90BC;
        }
        if (MEM32(this + 0x10) != 0) goto L_EF9128;
        MEM32(this + 0x10) = -1;
        MEM32(this + 0x48) = 0;
        if (MEM64(this + 0x40) != 0) {
            x8 = MEM64(this + 0x40);
            x9 = MEM32(this + 0x10);
            goto L_EF90D4;
        }
        goto L_EF9134;
        L_EF90BC:
        MEM32(this + 0x10) = -1;
        MEM32(this + 0x48) = (MEM32(this + 0x48) + 1);
        if (x8 == 0) goto L_EF9134;
        x9 = (MEM32(this + 0x48) + 1);
        L_EF90D4:
        if (x9 >= MEM32(x8 + 0x28)) goto L_EF9128;
        if (MEM64(x8 + 0x20) == 0) goto L_EF9134;
        if (x9 >= MEM32(MEM64(x8 + 0x20) + 0x18)) goto L_EF9138;
        MEM64(this + 0x38) = MEM64(MEM64(x8 + 0x20) + 0x40);
        MEM64(this + 0x28) = MEM64(MEM64(x8 + 0x20) + 0x28);
        MEM64(this + 0x18) = MEM64(MEM64(x8 + 0x20) + 0x20);
        IL2CPP_WRITE_BARRIER((this + 0x18), 0);
        MEM32(this + 0x10) = 1;
        x0 = 1;
        goto L_EF912C;
        L_EF9128:
        x0 = 0;
        L_EF912C:
        return x0;
        L_EF9134:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        L_EF9138:
        il2cpp_helper_0xB0EBC8(x0);
    }

    // GenericInstMethod: PriorityQueue.<GetEnumerator>d__28<object, int>.MoveNext
    // RVA: 0xEF9208 Offset: 0xEF9208
    private bool MoveNext()
    {
        if (MEM32(this + 0x10) == 1) {
            x0 = this;
            x19 = this;
            x8 = MEM64(this + 0x28);
            goto L_EF9238;
        }
        if (MEM32(this + 0x10) != 0) goto L_EF9294;
        MEM32(this + 0x10) = -1;
        MEM32(this + 0x30) = 0;
        if (MEM64(this + 0x28) != 0) {
            x8 = MEM64(this + 0x28);
            x9 = MEM32(this + 0x10);
            goto L_EF9250;
        }
        goto L_EF92A0;
        L_EF9238:
        MEM32(this + 0x10) = -1;
        MEM32(this + 0x30) = (MEM32(this + 0x30) + 1);
        if (x8 == 0) goto L_EF92A0;
        x9 = (MEM32(this + 0x30) + 1);
        L_EF9250:
        if (x9 >= MEM32(x8 + 0x28)) goto L_EF9294;
        if (MEM64(x8 + 0x20) == 0) goto L_EF92A0;
        if (x9 >= MEM32(MEM64(x8 + 0x20) + 0x18)) goto L_EF92A4;
        MEM64(this + 0x18) = MEM64((MEM64(x8 + 0x20) + x9) + 0x20);
        IL2CPP_WRITE_BARRIER((this + 0x18), 0);
        MEM32((this + 0x18) - 0x8) = 1;
        x0 = 1;
        goto L_EF9298;
        L_EF9294:
        x0 = 0;
        L_EF9298:
        return x0;
        L_EF92A0:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        L_EF92A4:
        il2cpp_helper_0xB0EBC8(x0);
    }

    // GenericInstMethod: PriorityQueue.<GetEnumerator>d__28<object, float>.MoveNext
    // RVA: 0xEF935C Offset: 0xEF935C
    private bool MoveNext()
    {
        if (MEM32(this + 0x10) == 1) {
            x0 = this;
            x19 = this;
            x8 = MEM64(this + 0x28);
            goto L_EF938C;
        }
        if (MEM32(this + 0x10) != 0) goto L_EF93E8;
        MEM32(this + 0x10) = -1;
        MEM32(this + 0x30) = 0;
        if (MEM64(this + 0x28) != 0) {
            x8 = MEM64(this + 0x28);
            x9 = MEM32(this + 0x10);
            goto L_EF93A4;
        }
        goto L_EF93F4;
        L_EF938C:
        MEM32(this + 0x10) = -1;
        MEM32(this + 0x30) = (MEM32(this + 0x30) + 1);
        if (x8 == 0) goto L_EF93F4;
        x9 = (MEM32(this + 0x30) + 1);
        L_EF93A4:
        if (x9 >= MEM32(x8 + 0x28)) goto L_EF93E8;
        if (MEM64(x8 + 0x20) == 0) goto L_EF93F4;
        if (x9 >= MEM32(MEM64(x8 + 0x20) + 0x18)) goto L_EF93F8;
        MEM64(this + 0x18) = MEM64((MEM64(x8 + 0x20) + x9) + 0x20);
        IL2CPP_WRITE_BARRIER((this + 0x18), 0);
        MEM32((this + 0x18) - 0x8) = 1;
        x0 = 1;
        goto L_EF93EC;
        L_EF93E8:
        x0 = 0;
        L_EF93EC:
        return x0;
        L_EF93F4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        L_EF93F8:
        il2cpp_helper_0xB0EBC8(x0);
    }

    // GenericInstMethod: PriorityQueue.<GetEnumerator>d__28<RearmItem, float>.MoveNext
    // RVA: 0xEF94B0 Offset: 0xEF94B0
    private bool MoveNext()
    {
        if (MEM32(this + 0x10) == 1) {
            x0 = this;
            x19 = this;
            x8 = MEM64(this + 0x30);
            goto L_EF94E0;
        }
        if (MEM32(this + 0x10) != 0) goto L_EF9548;
        MEM32(this + 0x10) = -1;
        MEM32(this + 0x38) = 0;
        if (MEM64(this + 0x30) != 0) {
            x8 = MEM64(this + 0x30);
            x9 = MEM32(this + 0x10);
            goto L_EF94F8;
        }
        goto L_EF9554;
        L_EF94E0:
        MEM32(this + 0x10) = -1;
        MEM32(this + 0x38) = (MEM32(this + 0x38) + 1);
        if (x8 == 0) goto L_EF9554;
        x9 = (MEM32(this + 0x38) + 1);
        L_EF94F8:
        if (x9 >= MEM32(x8 + 0x28)) goto L_EF9548;
        if (MEM64(x8 + 0x20) == 0) goto L_EF9554;
        if (x9 >= MEM32(MEM64(x8 + 0x20) + 0x18)) goto L_EF9558;
        MEM64(this + 0x28) = MEM64(MEM64(x8 + 0x20) + 0x30);
        MEM64(this + 0x18) = MEM64(MEM64(x8 + 0x20) + 0x20);
        IL2CPP_WRITE_BARRIER((this + 0x18), 0);
        MEM32(this + 0x10) = 1;
        x0 = 1;
        goto L_EF954C;
        L_EF9548:
        x0 = 0;
        L_EF954C:
        return x0;
        L_EF9554:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        L_EF9558:
        il2cpp_helper_0xB0EBC8(x0);
    }

    // GenericInstMethod: PriorityQueue.<GetEnumerator>d__28<UnitSearchSectorItem, float>.MoveNext
    // RVA: 0xEF9620 Offset: 0xEF9620
    private bool MoveNext()
    {
        if (MEM32(this + 0x10) == 1) {
            x0 = this;
            x19 = this;
            x8 = MEM64(this + 0x40);
            goto L_EF9650;
        }
        if (MEM32(this + 0x10) != 0) goto L_EF96BC;
        MEM32(this + 0x10) = -1;
        MEM32(this + 0x48) = 0;
        if (MEM64(this + 0x40) != 0) {
            x8 = MEM64(this + 0x40);
            x9 = MEM32(this + 0x10);
            goto L_EF9668;
        }
        goto L_EF96C8;
        L_EF9650:
        MEM32(this + 0x10) = -1;
        MEM32(this + 0x48) = (MEM32(this + 0x48) + 1);
        if (x8 == 0) goto L_EF96C8;
        x9 = (MEM32(this + 0x48) + 1);
        L_EF9668:
        if (x9 >= MEM32(x8 + 0x28)) goto L_EF96BC;
        if (MEM64(x8 + 0x20) == 0) goto L_EF96C8;
        if (x9 >= MEM32(MEM64(x8 + 0x20) + 0x18)) goto L_EF96CC;
        MEM64(this + 0x38) = MEM64(MEM64(x8 + 0x20) + 0x40);
        MEM64(this + 0x28) = MEM64(MEM64(x8 + 0x20) + 0x28);
        MEM64(this + 0x18) = MEM64(MEM64(x8 + 0x20) + 0x20);
        IL2CPP_WRITE_BARRIER((this + 0x18), 0);
        MEM32(this + 0x10) = 1;
        x0 = 1;
        goto L_EF96C0;
        L_EF96BC:
        x0 = 0;
        L_EF96C0:
        return x0;
        L_EF96C8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        L_EF96CC:
        il2cpp_helper_0xB0EBC8(x0);
    }

    // GenericInstMethod: PriorityQueue.<GetEnumerator>d__28<WorldSeederUnitDiscoverySectorNode, float>.MoveNext
    // RVA: 0xEF979C Offset: 0xEF979C
    private bool MoveNext()
    {
        if (MEM32(this + 0x10) == 1) {
            x0 = this;
            x19 = this;
            x8 = MEM64(this + 0x30);
            goto L_EF97CC;
        }
        if (MEM32(this + 0x10) != 0) goto L_EF9834;
        MEM32(this + 0x10) = -1;
        MEM32(this + 0x38) = 0;
        if (MEM64(this + 0x30) != 0) {
            x8 = MEM64(this + 0x30);
            x9 = MEM32(this + 0x10);
            goto L_EF97E4;
        }
        goto L_EF9840;
        L_EF97CC:
        MEM32(this + 0x10) = -1;
        MEM32(this + 0x38) = (MEM32(this + 0x38) + 1);
        if (x8 == 0) goto L_EF9840;
        x9 = (MEM32(this + 0x38) + 1);
        L_EF97E4:
        if (x9 >= MEM32(x8 + 0x28)) goto L_EF9834;
        if (MEM64(x8 + 0x20) == 0) goto L_EF9840;
        if (x9 >= MEM32(MEM64(x8 + 0x20) + 0x18)) goto L_EF9844;
        MEM64(this + 0x28) = MEM64(MEM64(x8 + 0x20) + 0x30);
        MEM64(this + 0x18) = MEM64(MEM64(x8 + 0x20) + 0x20);
        IL2CPP_WRITE_BARRIER((this + 0x18), 0);
        MEM32(this + 0x10) = 1;
        x0 = 1;
        goto L_EF9838;
        L_EF9834:
        x0 = 0;
        L_EF9838:
        return x0;
        L_EF9840:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        L_EF9844:
        il2cpp_helper_0xB0EBC8(x0);
    }

    // GenericInstMethod: PriorityQueue.<GetEnumerator>d__28<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext
    // RVA: 0xEF9930 Offset: 0xEF9930
    private bool MoveNext()
    {
        local_b48 = MEM64(x23 + 0x28);
        if ((MEM8(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0x18) + 0x132) & 1) != 0) {
            x19 = this;
            x20 = x1;
            x8 = MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0x18);
            goto L_EF9980;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0x18));
        x20 = x1;
        x8 = x0;
        L_EF9980:
        if (((MEM32(x8 + 0x28) >> 31) & 1) != 0) goto L_EF9990;
        x8 = 8;
        x9 = MEM32(x8 + 0x28);
        goto L_EF999C;
        L_EF9990:
        il2cpp_helper_0xB0EEE8(x8);
        x8 = (x0 - 0x10);
        L_EF999C:
        if ((MEM8(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0)) + 0x132) & 1) != 0) {
            x0 = MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0));
            x21 = x8;
            x22 = (sp - ((x8 + 15) & 0x1fffffff0));
            goto L_EF99CC;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0)));
        x21 = x8;
        x22 = (sp - ((x8 + 15) & 0x1fffffff0));
        L_EF99CC:
        il2cpp_helper_0xB0E96C(this);
        if ((MEM8(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0)) + 0x132) & 1) != 0) {
            x0 = MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0));
            x25 = MEM32(x0);
            goto L_EF99F8;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0)));
        x25 = MEM32(x0);
        L_EF99F8:
        il2cpp_helper_0xB0E96C(this);
        if (x25 == 1) {
            x24 = MEM64(x0);
            goto L_EF9A68;
        }
        if (x25 != 0) goto L_EF9BE8;
        if ((MEM8(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0)) + 0x132) & 1) != 0) {
            x0 = MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0));
            x24 = MEM64(x0);
            goto L_EF9A30;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0)));
        x24 = MEM64(x0);
        L_EF9A30:
        il2cpp_helper_0x8B4EA4(this);
        if ((MEM8(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0)) + 0x132) & 1) != 0) {
            x0 = MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0));
            goto L_EF9A58;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0)));
        L_EF9A58:
        x0 = this;
        x2 = 0;
        x8 = MEM64(x0 + 0x80);
        goto L_EF9AE4;
        L_EF9A68:
        if ((MEM8(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0)) + 0x132) & 1) != 0) {
            x0 = MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0));
            goto L_EF9A80;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0)));
        L_EF9A80:
        il2cpp_helper_0x8B4EA4(this);
        if ((MEM8(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0)) + 0x132) & 1) != 0) {
            x0 = MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0));
            goto L_EF9AA8;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0)));
        L_EF9AA8:
        il2cpp_helper_0xB0E96C(this);
        if ((MEM8(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0)) + 0x132) & 1) != 0) {
            x0 = MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0));
            x25 = MEM32(x0);
            goto L_EF9AD8;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0)));
        x25 = MEM32(x0);
        L_EF9AD8:
        x0 = this;
        x2 = (x25 + 1);
        x8 = MEM64(x0 + 0x80);
        L_EF9AE4:
        il2cpp_helper_0x8B4EA4(this);
        if ((MEM8(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0)) + 0x132) & 1) != 0) {
            x0 = MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0));
            goto L_EF9B04;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0)));
        L_EF9B04:
        il2cpp_helper_0xB0E96C(this);
        if (x24 == 0) goto L_EF9C1C;
        if (MEM32(x0) >= MEM32(x24 + 0x28)) goto L_EF9BE8;
        if ((MEM8(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0)) + 0x132) & 1) != 0) {
            x0 = MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0));
            x24 = MEM64(x24 + 0x20);
            goto L_EF9B44;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0)));
        x24 = MEM64(x24 + 0x20);
        L_EF9B44:
        il2cpp_helper_0xB0E96C(this);
        if (x24 == 0) goto L_EF9C1C;
        if (MEM64(x0) >= MEM32(x24 + 0x18)) goto L_EF9C24;
        memcpy(x22, ((x24 + (MEM32(MEM64(x24) + 0x100) * MEM64(x0))) + 0x20), x21);
        if ((MEM8(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0)) + 0x132) & 1) != 0) {
            x0 = MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0));
            goto L_EF9BA0;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0)));
        L_EF9BA0:
        il2cpp_helper_0xB0E970(this);
        if ((MEM8(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0)) + 0x132) & 1) != 0) {
            x0 = MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0));
            goto L_EF9BD0;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0)));
        L_EF9BD0:
        il2cpp_helper_0x8B4EA4(this);
        x20 = 1;
        goto L_EF9BEC;
        L_EF9BE8:
        x20 = 0;
        L_EF9BEC:
        if (MEM64(x23 + 0x28) != MEM64(x23 + 0x28)) goto L_EF9C20;
        return x20;
        L_EF9C1C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        L_EF9C20:
        t1 = __stack_chk_fail(x0);
        x0 = t1;
        L_EF9C24:
        il2cpp_helper_0xB0EBC8(x0);
    }

    // GenericInstMethod: PriorityQueue.<GetEnumerator>d__28<AdvPathfinder.SectorPathNode, float>.MoveNext
    // RVA: 0xEF9E88 Offset: 0xEF9E88
    private bool MoveNext()
    {
        if (MEM32(this + 0x10) == 1) {
            x0 = this;
            x8 = MEM64(this + 0x30);
            goto L_EF9EB4;
        }
        if (MEM32(this + 0x10) != 0) goto L_EF9F10;
        MEM32(this + 0x10) = -1;
        MEM32(this + 0x38) = 0;
        if (MEM64(this + 0x30) != 0) {
            x8 = MEM64(this + 0x30);
            x9 = MEM32(this + 0x10);
            goto L_EF9ECC;
        }
        goto L_EF9F20;
        L_EF9EB4:
        MEM32(this + 0x10) = -1;
        MEM32(this + 0x38) = (MEM32(this + 0x38) + 1);
        if (x8 == 0) goto L_EF9F20;
        x9 = (MEM32(this + 0x38) + 1);
        L_EF9ECC:
        if (x9 >= MEM32(x8 + 0x28)) goto L_EF9F10;
        if (MEM64(x8 + 0x20) == 0) goto L_EF9F20;
        if (x9 >= MEM32(MEM64(x8 + 0x20) + 0x18)) goto L_EF9F24;
        MEM32(this + 0x10) = 1;
        MEM64(this + 0x24) = MEM64(MEM64(x8 + 0x20) + 0x30);
        MEM64(this + 0x14) = MEM64(MEM64(x8 + 0x20) + 0x20);
        x8 = 1;
        goto L_EF9F14;
        L_EF9F10:
        x8 = 0;
        L_EF9F14:
        return x8;
        L_EF9F20:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        L_EF9F24:
        il2cpp_helper_0xB0EBC8(x0);
    }

    // GenericInstMethod: PriorityQueue.<GetEnumerator>d__28<IntelUniversePathCalculator.UniversePathCalcNode, float>.MoveNext
    // RVA: 0xEF9FEC Offset: 0xEF9FEC
    private bool MoveNext()
    {
        if (MEM32(this + 0x10) == 1) {
            x0 = this;
            x19 = this;
            x8 = MEM64(this + 0x40);
            goto L_EFA01C;
        }
        if (MEM32(this + 0x10) != 0) goto L_EFA088;
        MEM32(this + 0x10) = -1;
        MEM32(this + 0x48) = 0;
        if (MEM64(this + 0x40) != 0) {
            x8 = MEM64(this + 0x40);
            x9 = MEM32(this + 0x10);
            goto L_EFA034;
        }
        goto L_EFA094;
        L_EFA01C:
        MEM32(this + 0x10) = -1;
        MEM32(this + 0x48) = (MEM32(this + 0x48) + 1);
        if (x8 == 0) goto L_EFA094;
        x9 = (MEM32(this + 0x48) + 1);
        L_EFA034:
        if (x9 >= MEM32(x8 + 0x28)) goto L_EFA088;
        if (MEM64(x8 + 0x20) == 0) goto L_EFA094;
        if (x9 >= MEM32(MEM64(x8 + 0x20) + 0x18)) goto L_EFA098;
        MEM64(this + 0x38) = MEM64(MEM64(x8 + 0x20) + 0x40);
        MEM64(this + 0x28) = MEM64(MEM64(x8 + 0x20) + 0x28);
        MEM64(this + 0x18) = MEM64(MEM64(x8 + 0x20) + 0x20);
        IL2CPP_WRITE_BARRIER((this + 0x20), 0);
        MEM32(this + 0x10) = 1;
        x0 = 1;
        goto L_EFA08C;
        L_EFA088:
        x0 = 0;
        L_EFA08C:
        return x0;
        L_EFA094:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        L_EFA098:
        il2cpp_helper_0xB0EBC8(x0);
    }

    // GenericInstMethod: PriorityQueue.<GetEnumerator>d__28<NpcPathfinder.SectorPathNode, float>.MoveNext
    // RVA: 0xEFA168 Offset: 0xEFA168
    private bool MoveNext()
    {
        if (MEM32(this + 0x10) == 1) {
            x0 = this;
            x8 = MEM64(this + 0x38);
            goto L_EFA194;
        }
        if (MEM32(this + 0x10) != 0) goto L_EFA1EC;
        MEM32(this + 0x10) = -1;
        MEM32(this + 0x40) = 0;
        if (MEM64(this + 0x38) != 0) {
            x8 = MEM64(this + 0x38);
            x9 = MEM32(this + 0x10);
            goto L_EFA1AC;
        }
        goto L_EFA1FC;
        L_EFA194:
        MEM32(this + 0x10) = -1;
        MEM32(this + 0x40) = (MEM32(this + 0x40) + 1);
        if (x8 == 0) goto L_EFA1FC;
        x9 = (MEM32(this + 0x40) + 1);
        L_EFA1AC:
        if (x9 >= MEM32(x8 + 0x28)) goto L_EFA1EC;
        if (MEM64(x8 + 0x20) == 0) goto L_EFA1FC;
        if (x9 >= MEM32(MEM64(x8 + 0x20) + 0x18)) goto L_EFA200;
        MEM32(this + 0x10) = 1;
        MEM64(this + 0x24) = MEM64((MEM64(x8 + 0x20) + (int)(x9)) + 0x28);
        MEM64(this + 0x14) = MEM64((MEM64(x8 + 0x20) + (int)(x9)) + 0x20);
        x8 = 1;
        goto L_EFA1F0;
        L_EFA1EC:
        x8 = 0;
        L_EFA1F0:
        return x8;
        L_EFA1FC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        L_EFA200:
        il2cpp_helper_0xB0EBC8(x0);
    }

    // GenericInstMethod: PriorityQueue.<GetEnumerator>d__28<PathFinder.SectorPathNode, float>.MoveNext
    // RVA: 0xEFA2C0 Offset: 0xEFA2C0
    private bool MoveNext()
    {
        if (MEM32(this + 0x10) == 1) {
            x0 = this;
            x19 = this;
            x8 = MEM64(this + 0x50);
            goto L_EFA2F0;
        }
        if (MEM32(this + 0x10) != 0) goto L_EFA364;
        MEM32(this + 0x10) = -1;
        MEM32(this + 0x58) = 0;
        if (MEM64(this + 0x50) != 0) {
            x8 = MEM64(this + 0x50);
            x9 = MEM32(this + 0x10);
            goto L_EFA308;
        }
        goto L_EFA370;
        L_EFA2F0:
        MEM32(this + 0x10) = -1;
        MEM32(this + 0x58) = (MEM32(this + 0x58) + 1);
        if (x8 == 0) goto L_EFA370;
        x9 = (MEM32(this + 0x58) + 1);
        L_EFA308:
        if (x9 >= MEM32(x8 + 0x28)) goto L_EFA364;
        if (MEM64(x8 + 0x20) == 0) goto L_EFA370;
        if (x9 >= MEM32(MEM64(x8 + 0x20) + 0x18)) goto L_EFA374;
        MEM64(this + 0x48) = MEM64(MEM64(x8 + 0x20) + 0x50);
        MEM64(this + 0x38) = MEM64(MEM64(x8 + 0x20) + 0x38);
        MEM64(this + 0x28) = MEM64(MEM64(x8 + 0x20) + 0x30);
        MEM64(this + 0x18) = MEM64(MEM64(x8 + 0x20) + 0x20);
        IL2CPP_WRITE_BARRIER((this + 0x20), 0);
        MEM32(this + 0x10) = 1;
        x0 = 1;
        goto L_EFA368;
        L_EFA364:
        x0 = 0;
        L_EFA368:
        return x0;
        L_EFA370:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        L_EFA374:
        il2cpp_helper_0xB0EBC8(x0);
    }

    // GenericInstMethod: PriorityQueue.<GetEnumerator>d__28<WorldStationSeeder.StationSpawnSector, float>.MoveNext
    // RVA: 0xEFA454 Offset: 0xEFA454
    private bool MoveNext()
    {
        if (MEM32(this + 0x10) == 1) {
            x0 = this;
            x19 = this;
            x8 = MEM64(this + 0x30);
            goto L_EFA484;
        }
        if (MEM32(this + 0x10) != 0) goto L_EFA4EC;
        MEM32(this + 0x10) = -1;
        MEM32(this + 0x38) = 0;
        if (MEM64(this + 0x30) != 0) {
            x8 = MEM64(this + 0x30);
            x9 = MEM32(this + 0x10);
            goto L_EFA49C;
        }
        goto L_EFA4F8;
        L_EFA484:
        MEM32(this + 0x10) = -1;
        MEM32(this + 0x38) = (MEM32(this + 0x38) + 1);
        if (x8 == 0) goto L_EFA4F8;
        x9 = (MEM32(this + 0x38) + 1);
        L_EFA49C:
        if (x9 >= MEM32(x8 + 0x28)) goto L_EFA4EC;
        if (MEM64(x8 + 0x20) == 0) goto L_EFA4F8;
        if (x9 >= MEM32(MEM64(x8 + 0x20) + 0x18)) goto L_EFA4FC;
        MEM64(this + 0x28) = MEM64(MEM64(x8 + 0x20) + 0x30);
        MEM64(this + 0x18) = MEM64(MEM64(x8 + 0x20) + 0x20);
        IL2CPP_WRITE_BARRIER((this + 0x18), 0);
        MEM32(this + 0x10) = 1;
        x0 = 1;
        goto L_EFA4F0;
        L_EFA4EC:
        x0 = 0;
        L_EFA4F0:
        return x0;
        L_EFA4F8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        L_EFA4FC:
        il2cpp_helper_0xB0EBC8(x0);
    }

    private PriorityQueueItem<TValue, TPriority> System.Collections.Generic.IEnumerator<Pixelfactor.IP.PriorityQueueItem<TValue,TPriority>>.get_Current() { /* no native body (RVA: -1) */ }

    // GenericInstMethod: PriorityQueue.<GetEnumerator>d__28<MineSearchSectorItem, float>.System.Collections.Generic.IEnumerator<Pixelfactor.IP.PriorityQueueItem<TValue,TPriority>>.get_Current
    // RVA: 0xEF913C Offset: 0xEF913C
    private PriorityQueueItem<TValue, TPriority> System.Collections.Generic.IEnumerator<Pixelfactor.IP.PriorityQueueItem<TValue,TPriority>>.get_Current()
    {
        MEM64(x8 + 0x20) = MEM64(this + 0x38);
        MEM64(x8) = MEM64(this + 0x18);
        MEM64(x8 + 0x8) = MEM64(this + 0x28);
        return this;
    }

    // GenericInstMethod: PriorityQueue.<GetEnumerator>d__28<object, int>.System.Collections.Generic.IEnumerator<Pixelfactor.IP.PriorityQueueItem<TValue,TPriority>>.get_Current
    // RVA: 0xEF92A8 Offset: 0xEF92A8
    private PriorityQueueItem<TValue, TPriority> System.Collections.Generic.IEnumerator<Pixelfactor.IP.PriorityQueueItem<TValue,TPriority>>.get_Current()
    {
        return MEM64(this + 0x18);
    }

    // GenericInstMethod: PriorityQueue.<GetEnumerator>d__28<object, float>.System.Collections.Generic.IEnumerator<Pixelfactor.IP.PriorityQueueItem<TValue,TPriority>>.get_Current
    // RVA: 0xEF93FC Offset: 0xEF93FC
    private PriorityQueueItem<TValue, TPriority> System.Collections.Generic.IEnumerator<Pixelfactor.IP.PriorityQueueItem<TValue,TPriority>>.get_Current()
    {
        return MEM64(this + 0x18);
    }

    // GenericInstMethod: PriorityQueue.<GetEnumerator>d__28<RearmItem, float>.System.Collections.Generic.IEnumerator<Pixelfactor.IP.PriorityQueueItem<TValue,TPriority>>.get_Current
    // RVA: 0xEF955C Offset: 0xEF955C
    private PriorityQueueItem<TValue, TPriority> System.Collections.Generic.IEnumerator<Pixelfactor.IP.PriorityQueueItem<TValue,TPriority>>.get_Current()
    {
        MEM64(x8 + 0x10) = MEM64(this + 0x28);
        MEM64(x8) = MEM64(this + 0x18);
        return this;
    }

    // GenericInstMethod: PriorityQueue.<GetEnumerator>d__28<UnitSearchSectorItem, float>.System.Collections.Generic.IEnumerator<Pixelfactor.IP.PriorityQueueItem<TValue,TPriority>>.get_Current
    // RVA: 0xEF96D0 Offset: 0xEF96D0
    private PriorityQueueItem<TValue, TPriority> System.Collections.Generic.IEnumerator<Pixelfactor.IP.PriorityQueueItem<TValue,TPriority>>.get_Current()
    {
        MEM64(x8 + 0x20) = MEM64(this + 0x38);
        MEM64(x8) = MEM64(this + 0x18);
        MEM64(x8 + 0x8) = MEM64(this + 0x28);
        return this;
    }

    // GenericInstMethod: PriorityQueue.<GetEnumerator>d__28<WorldSeederUnitDiscoverySectorNode, float>.System.Collections.Generic.IEnumerator<Pixelfactor.IP.PriorityQueueItem<TValue,TPriority>>.get_Current
    // RVA: 0xEF9848 Offset: 0xEF9848
    private PriorityQueueItem<TValue, TPriority> System.Collections.Generic.IEnumerator<Pixelfactor.IP.PriorityQueueItem<TValue,TPriority>>.get_Current()
    {
        MEM64(x8 + 0x10) = MEM64(this + 0x28);
        MEM64(x8) = MEM64(this + 0x18);
        return this;
    }

    // GenericInstMethod: PriorityQueue.<GetEnumerator>d__28<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.Generic.IEnumerator<Pixelfactor.IP.PriorityQueueItem<TValue,TPriority>>.get_Current
    // RVA: 0xEF9C28 Offset: 0xEF9C28
    private PriorityQueueItem<TValue, TPriority> System.Collections.Generic.IEnumerator<Pixelfactor.IP.PriorityQueueItem<TValue,TPriority>>.get_Current()
    {
        local_b38 = MEM64(x24 + 0x28);
        if ((MEM8(MEM64(MEM64(MEM64(x2 + 0x20) + 0xC0) + 0x18) + 0x132) & 1) != 0) {
            x19 = x1;
            x20 = this;
            x22 = x2;
            x8 = MEM64(MEM64(MEM64(x2 + 0x20) + 0xC0) + 0x18);
            goto L_EF9C78;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x2 + 0x20) + 0xC0) + 0x18));
        x19 = x1;
        x22 = x2;
        x8 = x0;
        L_EF9C78:
        if (((MEM32(x8 + 0x28) >> 31) & 1) != 0) goto L_EF9C88;
        x21 = 8;
        x9 = MEM32(x8 + 0x28);
        goto L_EF9C94;
        L_EF9C88:
        il2cpp_helper_0xB0EEE8(x8);
        x21 = (x0 - 0x10);
        L_EF9C94:
        if ((MEM8(MEM64(MEM64(MEM64(x22 + 0x20) + 0xC0)) + 0x132) & 1) != 0) {
            x0 = MEM64(MEM64(MEM64(x22 + 0x20) + 0xC0));
            x23 = (sp - ((x21 + 15) & 0x1fffffff0));
            goto L_EF9CC0;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x22 + 0x20) + 0xC0)));
        x23 = (sp - ((x21 + 15) & 0x1fffffff0));
        L_EF9CC0:
        il2cpp_helper_0xB0E96C(this);
        memcpy(x23, x0, x21);
        memcpy(x19, x23, x21);
        if (MEM64(x24 + 0x28) != MEM64(x24 + 0x28)) goto L_EF9D18;
        return x0;
        L_EF9D18:
        __stack_chk_fail(x0);
    }

    // GenericInstMethod: PriorityQueue.<GetEnumerator>d__28<AdvPathfinder.SectorPathNode, float>.System.Collections.Generic.IEnumerator<Pixelfactor.IP.PriorityQueueItem<TValue,TPriority>>.get_Current
    // RVA: 0xEF9F28 Offset: 0xEF9F28
    private PriorityQueueItem<TValue, TPriority> System.Collections.Generic.IEnumerator<Pixelfactor.IP.PriorityQueueItem<TValue,TPriority>>.get_Current()
    {
        MEM64(x8 + 0x10) = MEM64(this + 0x24);
        MEM64(x8) = MEM64(this + 0x14);
        return this;
    }

    // GenericInstMethod: PriorityQueue.<GetEnumerator>d__28<IntelUniversePathCalculator.UniversePathCalcNode, float>.System.Collections.Generic.IEnumerator<Pixelfactor.IP.PriorityQueueItem<TValue,TPriority>>.get_Current
    // RVA: 0xEFA09C Offset: 0xEFA09C
    private PriorityQueueItem<TValue, TPriority> System.Collections.Generic.IEnumerator<Pixelfactor.IP.PriorityQueueItem<TValue,TPriority>>.get_Current()
    {
        MEM64(x8 + 0x20) = MEM64(this + 0x38);
        MEM64(x8) = MEM64(this + 0x18);
        MEM64(x8 + 0x8) = MEM64(this + 0x28);
        return this;
    }

    // GenericInstMethod: PriorityQueue.<GetEnumerator>d__28<NpcPathfinder.SectorPathNode, float>.System.Collections.Generic.IEnumerator<Pixelfactor.IP.PriorityQueueItem<TValue,TPriority>>.get_Current
    // RVA: 0xEFA204 Offset: 0xEFA204
    private PriorityQueueItem<TValue, TPriority> System.Collections.Generic.IEnumerator<Pixelfactor.IP.PriorityQueueItem<TValue,TPriority>>.get_Current()
    {
        MEM64(x8) = MEM64(this + 0x14);
        MEM64(x8 + 0x8) = MEM64(this + 0x24);
        return this;
    }

    // GenericInstMethod: PriorityQueue.<GetEnumerator>d__28<PathFinder.SectorPathNode, float>.System.Collections.Generic.IEnumerator<Pixelfactor.IP.PriorityQueueItem<TValue,TPriority>>.get_Current
    // RVA: 0xEFA378 Offset: 0xEFA378
    private PriorityQueueItem<TValue, TPriority> System.Collections.Generic.IEnumerator<Pixelfactor.IP.PriorityQueueItem<TValue,TPriority>>.get_Current()
    {
        MEM64(x8 + 0x30) = MEM64(this + 0x48);
        MEM64(x8) = MEM64(this + 0x18);
        MEM64(x8 + 0x10) = MEM64(this + 0x28);
        MEM64(x8 + 0x18) = MEM64(this + 0x38);
        return this;
    }

    // GenericInstMethod: PriorityQueue.<GetEnumerator>d__28<WorldStationSeeder.StationSpawnSector, float>.System.Collections.Generic.IEnumerator<Pixelfactor.IP.PriorityQueueItem<TValue,TPriority>>.get_Current
    // RVA: 0xEFA500 Offset: 0xEFA500
    private PriorityQueueItem<TValue, TPriority> System.Collections.Generic.IEnumerator<Pixelfactor.IP.PriorityQueueItem<TValue,TPriority>>.get_Current()
    {
        MEM64(x8 + 0x10) = MEM64(this + 0x28);
        MEM64(x8) = MEM64(this + 0x18);
        return this;
    }

    private void System.Collections.IEnumerator.Reset() { /* no native body (RVA: -1) */ }

    // GenericInstMethod: PriorityQueue.<GetEnumerator>d__28<MineSearchSectorItem, float>.System.Collections.IEnumerator.Reset
    // RVA: 0xEF9154 Offset: 0xEF9154
    private void System.Collections.IEnumerator.Reset()
    {
        il2cpp_helper_0xB0E95C(typeof(System.NotSupportedException));
        il2cpp_helper_0xB0EBB0(x0);
        il2cpp_helper_0x8B28EC(x0);
        System.NotSupportedException.ctor(x0);
        il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.PriorityQueue.<GetEnumerator>d__28<MineSearchSectorItem, float>.System.Collections.IEnumerator.Reset()));
        il2cpp_helper_0xB0EA70(x0);
    }

    // GenericInstMethod: PriorityQueue.<GetEnumerator>d__28<object, int>.System.Collections.IEnumerator.Reset
    // RVA: 0xEF92B4 Offset: 0xEF92B4
    private void System.Collections.IEnumerator.Reset()
    {
        il2cpp_helper_0xB0E95C(typeof(System.NotSupportedException));
        il2cpp_helper_0xB0EBB0(x0);
        il2cpp_helper_0x8B28EC(x0);
        System.NotSupportedException.ctor(x0);
        il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.PriorityQueue.<GetEnumerator>d__28<object, int>.System.Collections.IEnumerator.Reset()));
        il2cpp_helper_0xB0EA70(x0);
    }

    // GenericInstMethod: PriorityQueue.<GetEnumerator>d__28<object, float>.System.Collections.IEnumerator.Reset
    // RVA: 0xEF9408 Offset: 0xEF9408
    private void System.Collections.IEnumerator.Reset()
    {
        il2cpp_helper_0xB0E95C(typeof(System.NotSupportedException));
        il2cpp_helper_0xB0EBB0(x0);
        il2cpp_helper_0x8B28EC(x0);
        System.NotSupportedException.ctor(x0);
        il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.PriorityQueue.<GetEnumerator>d__28<object, float>.System.Collections.IEnumerator.Reset()));
        il2cpp_helper_0xB0EA70(x0);
    }

    // GenericInstMethod: PriorityQueue.<GetEnumerator>d__28<RearmItem, float>.System.Collections.IEnumerator.Reset
    // RVA: 0xEF9570 Offset: 0xEF9570
    private void System.Collections.IEnumerator.Reset()
    {
        il2cpp_helper_0xB0E95C(typeof(System.NotSupportedException));
        il2cpp_helper_0xB0EBB0(x0);
        il2cpp_helper_0x8B28EC(x0);
        System.NotSupportedException.ctor(x0);
        il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.PriorityQueue.<GetEnumerator>d__28<RearmItem, float>.System.Collections.IEnumerator.Reset()));
        il2cpp_helper_0xB0EA70(x0);
    }

    // GenericInstMethod: PriorityQueue.<GetEnumerator>d__28<UnitSearchSectorItem, float>.System.Collections.IEnumerator.Reset
    // RVA: 0xEF96E8 Offset: 0xEF96E8
    private void System.Collections.IEnumerator.Reset()
    {
        il2cpp_helper_0xB0E95C(typeof(System.NotSupportedException));
        il2cpp_helper_0xB0EBB0(x0);
        il2cpp_helper_0x8B28EC(x0);
        System.NotSupportedException.ctor(x0);
        il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.PriorityQueue.<GetEnumerator>d__28<UnitSearchSectorItem, float>.System.Collections.IEnumerator.Reset()));
        il2cpp_helper_0xB0EA70(x0);
    }

    // GenericInstMethod: PriorityQueue.<GetEnumerator>d__28<WorldSeederUnitDiscoverySectorNode, float>.System.Collections.IEnumerator.Reset
    // RVA: 0xEF985C Offset: 0xEF985C
    private void System.Collections.IEnumerator.Reset()
    {
        il2cpp_helper_0xB0E95C(typeof(System.NotSupportedException));
        il2cpp_helper_0xB0EBB0(x0);
        il2cpp_helper_0x8B28EC(x0);
        System.NotSupportedException.ctor(x0);
        il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.PriorityQueue.<GetEnumerator>d__28<WorldSeederUnitDiscoverySectorNode, float>.System.Collections.IEnumerator.Reset()));
        il2cpp_helper_0xB0EA70(x0);
    }

    // GenericInstMethod: PriorityQueue.<GetEnumerator>d__28<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IEnumerator.Reset
    // RVA: 0xEF9D1C Offset: 0xEF9D1C
    private void System.Collections.IEnumerator.Reset()
    {
        il2cpp_helper_0xB0E95C(typeof(System.NotSupportedException));
        il2cpp_helper_0xB0EBB0(x0);
        il2cpp_helper_0x8B28EC(x0);
        System.NotSupportedException.ctor(x0);
        il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.PriorityQueue.<GetEnumerator>d__28<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IEnumerator.Reset()));
        il2cpp_helper_0xB0EA70(x0);
    }

    // GenericInstMethod: PriorityQueue.<GetEnumerator>d__28<AdvPathfinder.SectorPathNode, float>.System.Collections.IEnumerator.Reset
    // RVA: 0xEF9F3C Offset: 0xEF9F3C
    private void System.Collections.IEnumerator.Reset()
    {
        il2cpp_helper_0xB0E95C(typeof(System.NotSupportedException));
        il2cpp_helper_0xB0EBB0(x0);
        il2cpp_helper_0x8B28EC(x0);
        System.NotSupportedException.ctor(x0);
        il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.PriorityQueue.<GetEnumerator>d__28<AdvPathfinder.SectorPathNode, float>.System.Collections.IEnumerator.Reset()));
        il2cpp_helper_0xB0EA70(x0);
    }

    // GenericInstMethod: PriorityQueue.<GetEnumerator>d__28<IntelUniversePathCalculator.UniversePathCalcNode, float>.System.Collections.IEnumerator.Reset
    // RVA: 0xEFA0B4 Offset: 0xEFA0B4
    private void System.Collections.IEnumerator.Reset()
    {
        il2cpp_helper_0xB0E95C(typeof(System.NotSupportedException));
        il2cpp_helper_0xB0EBB0(x0);
        il2cpp_helper_0x8B28EC(x0);
        System.NotSupportedException.ctor(x0);
        il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.PriorityQueue.<GetEnumerator>d__28<IntelUniversePathCalculator.UniversePathCalcNode, float>.System.Collections.IEnumerator.Reset()));
        il2cpp_helper_0xB0EA70(x0);
    }

    // GenericInstMethod: PriorityQueue.<GetEnumerator>d__28<NpcPathfinder.SectorPathNode, float>.System.Collections.IEnumerator.Reset
    // RVA: 0xEFA214 Offset: 0xEFA214
    private void System.Collections.IEnumerator.Reset()
    {
        il2cpp_helper_0xB0E95C(typeof(System.NotSupportedException));
        il2cpp_helper_0xB0EBB0(x0);
        il2cpp_helper_0x8B28EC(x0);
        System.NotSupportedException.ctor(x0);
        il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.PriorityQueue.<GetEnumerator>d__28<NpcPathfinder.SectorPathNode, float>.System.Collections.IEnumerator.Reset()));
        il2cpp_helper_0xB0EA70(x0);
    }

    // GenericInstMethod: PriorityQueue.<GetEnumerator>d__28<PathFinder.SectorPathNode, float>.System.Collections.IEnumerator.Reset
    // RVA: 0xEFA398 Offset: 0xEFA398
    private void System.Collections.IEnumerator.Reset()
    {
        il2cpp_helper_0xB0E95C(typeof(System.NotSupportedException));
        il2cpp_helper_0xB0EBB0(x0);
        il2cpp_helper_0x8B28EC(x0);
        System.NotSupportedException.ctor(x0);
        il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.PriorityQueue.<GetEnumerator>d__28<PathFinder.SectorPathNode, float>.System.Collections.IEnumerator.Reset()));
        il2cpp_helper_0xB0EA70(x0);
    }

    // GenericInstMethod: PriorityQueue.<GetEnumerator>d__28<WorldStationSeeder.StationSpawnSector, float>.System.Collections.IEnumerator.Reset
    // RVA: 0xEFA514 Offset: 0xEFA514
    private void System.Collections.IEnumerator.Reset()
    {
        il2cpp_helper_0xB0E95C(typeof(System.NotSupportedException));
        il2cpp_helper_0xB0EBB0(x0);
        il2cpp_helper_0x8B28EC(x0);
        System.NotSupportedException.ctor(x0);
        il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.PriorityQueue.<GetEnumerator>d__28<WorldStationSeeder.StationSpawnSector, float>.System.Collections.IEnumerator.Reset()));
        il2cpp_helper_0xB0EA70(x0);
    }

    private object System.Collections.IEnumerator.get_Current() { /* no native body (RVA: -1) */ }

    // GenericInstMethod: PriorityQueue.<GetEnumerator>d__28<MineSearchSectorItem, float>.System.Collections.IEnumerator.get_Current
    // RVA: 0xEF9194 Offset: 0xEF9194
    private object System.Collections.IEnumerator.get_Current()
    {
        local_20 = MEM64(this + 0x38);
        local_0 = MEM64(this + 0x18);
        local_8 = MEM64(this + 0x28);
        if ((MEM8(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0x18) + 0x132) & 1) != 0) {
            x0 = MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0x18);
            goto L_EF91C8;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0x18));
        L_EF91C8:
        il2cpp_helper_0xB0EA88(x0);
        return x0;
    }

    // GenericInstMethod: PriorityQueue.<GetEnumerator>d__28<object, int>.System.Collections.IEnumerator.get_Current
    // RVA: 0xEF92F4 Offset: 0xEF92F4
    private object System.Collections.IEnumerator.get_Current()
    {
        local_0 = MEM64(this + 0x18);
        if ((MEM8(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0x18) + 0x132) & 1) != 0) {
            x0 = MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0x18);
            goto L_EF931C;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0x18));
        L_EF931C:
        il2cpp_helper_0xB0EA88(x0);
        return x0;
    }

    // GenericInstMethod: PriorityQueue.<GetEnumerator>d__28<object, float>.System.Collections.IEnumerator.get_Current
    // RVA: 0xEF9448 Offset: 0xEF9448
    private object System.Collections.IEnumerator.get_Current()
    {
        local_0 = MEM64(this + 0x18);
        if ((MEM8(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0x18) + 0x132) & 1) != 0) {
            x0 = MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0x18);
            goto L_EF9470;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0x18));
        L_EF9470:
        il2cpp_helper_0xB0EA88(x0);
        return x0;
    }

    // GenericInstMethod: PriorityQueue.<GetEnumerator>d__28<RearmItem, float>.System.Collections.IEnumerator.get_Current
    // RVA: 0xEF95B0 Offset: 0xEF95B0
    private object System.Collections.IEnumerator.get_Current()
    {
        local_10 = MEM64(this + 0x28);
        local_0 = MEM64(this + 0x18);
        if ((MEM8(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0x18) + 0x132) & 1) != 0) {
            x0 = MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0x18);
            goto L_EF95E0;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0x18));
        L_EF95E0:
        il2cpp_helper_0xB0EA88(x0);
        return x0;
    }

    // GenericInstMethod: PriorityQueue.<GetEnumerator>d__28<UnitSearchSectorItem, float>.System.Collections.IEnumerator.get_Current
    // RVA: 0xEF9728 Offset: 0xEF9728
    private object System.Collections.IEnumerator.get_Current()
    {
        local_20 = MEM64(this + 0x38);
        local_0 = MEM64(this + 0x18);
        local_8 = MEM64(this + 0x28);
        if ((MEM8(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0x18) + 0x132) & 1) != 0) {
            x0 = MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0x18);
            goto L_EF975C;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0x18));
        L_EF975C:
        il2cpp_helper_0xB0EA88(x0);
        return x0;
    }

    // GenericInstMethod: PriorityQueue.<GetEnumerator>d__28<WorldSeederUnitDiscoverySectorNode, float>.System.Collections.IEnumerator.get_Current
    // RVA: 0xEF989C Offset: 0xEF989C
    private object System.Collections.IEnumerator.get_Current()
    {
        local_10 = MEM64(this + 0x28);
        local_0 = MEM64(this + 0x18);
        if ((MEM8(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0x18) + 0x132) & 1) != 0) {
            x0 = MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0x18);
            goto L_EF98CC;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0x18));
        L_EF98CC:
        il2cpp_helper_0xB0EA88(x0);
        return x0;
    }

    // GenericInstMethod: PriorityQueue.<GetEnumerator>d__28<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IEnumerator.get_Current
    // RVA: 0xEF9D5C Offset: 0xEF9D5C
    private object System.Collections.IEnumerator.get_Current()
    {
        local_b38 = MEM64(x23 + 0x28);
        if ((MEM8(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0x18) + 0x132) & 1) != 0) {
            x19 = x1;
            x20 = this;
            x8 = MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0x18);
            goto L_EF9DA8;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0x18));
        x19 = x1;
        x8 = x0;
        L_EF9DA8:
        if (((MEM32(x8 + 0x28) >> 31) & 1) != 0) goto L_EF9DB8;
        x22 = 8;
        x9 = MEM32(x8 + 0x28);
        goto L_EF9DC4;
        L_EF9DB8:
        il2cpp_helper_0xB0EEE8(x8);
        x22 = (x0 - 0x10);
        L_EF9DC4:
        if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0)) + 0x132) & 1) != 0) {
            x0 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0));
            x21 = (sp - ((x22 + 15) & 0x1fffffff0));
            goto L_EF9DF0;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0)));
        x21 = (sp - ((x22 + 15) & 0x1fffffff0));
        L_EF9DF0:
        il2cpp_helper_0xB0E96C(this);
        memcpy(x21, x0, x22);
        if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x18) + 0x132) & 1) != 0) {
            x0 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x18);
            goto L_EF9E28;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x18));
        L_EF9E28:
        il2cpp_helper_0xB0EA88(x0);
        if (MEM64(x23 + 0x28) != MEM64(x23 + 0x28)) goto L_EF9E58;
        return x0;
        L_EF9E58:
        __stack_chk_fail(x0);
    }

    // GenericInstMethod: PriorityQueue.<GetEnumerator>d__28<AdvPathfinder.SectorPathNode, float>.System.Collections.IEnumerator.get_Current
    // RVA: 0xEF9F7C Offset: 0xEF9F7C
    private object System.Collections.IEnumerator.get_Current()
    {
        local_10 = MEM64(this + 0x24);
        local_0 = MEM64(this + 0x14);
        if ((MEM8(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0x18) + 0x132) & 1) != 0) {
            x0 = MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0x18);
            goto L_EF9FAC;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0x18));
        L_EF9FAC:
        il2cpp_helper_0xB0EA88(x0);
        return x0;
    }

    // GenericInstMethod: PriorityQueue.<GetEnumerator>d__28<IntelUniversePathCalculator.UniversePathCalcNode, float>.System.Collections.IEnumerator.get_Current
    // RVA: 0xEFA0F4 Offset: 0xEFA0F4
    private object System.Collections.IEnumerator.get_Current()
    {
        local_20 = MEM64(this + 0x38);
        local_0 = MEM64(this + 0x18);
        local_8 = MEM64(this + 0x28);
        if ((MEM8(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0x18) + 0x132) & 1) != 0) {
            x0 = MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0x18);
            goto L_EFA128;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0x18));
        L_EFA128:
        il2cpp_helper_0xB0EA88(x0);
        return x0;
    }

    // GenericInstMethod: PriorityQueue.<GetEnumerator>d__28<NpcPathfinder.SectorPathNode, float>.System.Collections.IEnumerator.get_Current
    // RVA: 0xEFA254 Offset: 0xEFA254
    private object System.Collections.IEnumerator.get_Current()
    {
        local_0 = MEM64(this + 0x14);
        local_8 = MEM64(this + 0x24);
        if ((MEM8(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0x18) + 0x132) & 1) != 0) {
            x0 = MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0x18);
            goto L_EFA280;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0x18));
        L_EFA280:
        il2cpp_helper_0xB0EA88(x0);
        return x0;
    }

    // GenericInstMethod: PriorityQueue.<GetEnumerator>d__28<PathFinder.SectorPathNode, float>.System.Collections.IEnumerator.get_Current
    // RVA: 0xEFA3D8 Offset: 0xEFA3D8
    private object System.Collections.IEnumerator.get_Current()
    {
        local_30 = MEM64(this + 0x48);
        local_10 = MEM64(this + 0x28);
        local_18 = MEM64(this + 0x38);
        local_0 = MEM64(this + 0x18);
        if ((MEM8(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0x18) + 0x132) & 1) != 0) {
            x0 = MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0x18);
            goto L_EFA414;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0x18));
        L_EFA414:
        il2cpp_helper_0xB0EA88(x0);
        return x0;
    }

    // GenericInstMethod: PriorityQueue.<GetEnumerator>d__28<WorldStationSeeder.StationSpawnSector, float>.System.Collections.IEnumerator.get_Current
    // RVA: 0xEFA554 Offset: 0xEFA554
    private object System.Collections.IEnumerator.get_Current()
    {
        local_10 = MEM64(this + 0x28);
        local_0 = MEM64(this + 0x18);
        if ((MEM8(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0x18) + 0x132) & 1) != 0) {
            x0 = MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0x18);
            goto L_EFA584;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0x18));
        L_EFA584:
        il2cpp_helper_0xB0EA88(x0);
        return x0;
    }
}
