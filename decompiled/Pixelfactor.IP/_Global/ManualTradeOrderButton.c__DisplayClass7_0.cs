// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 612
// ============================================================================
private sealed class ManualTradeOrderButton.<>c__DisplayClass7_0
{
    // ---- Fields ----
    public string title; // 0x10
    public ManualTradeOrderButton <>4__this; // 0x18
    public Func<Unit, bool> selectionPredicate; // 0x20
    public Action<SectorMapForm, SectorMapSelectionItem> callback; // 0x28
    public Func<Unit, bool> importantPredicate; // 0x30
    public Func<Unit, bool> <>9__1; // 0x38
    public Func<SectorMapSelectionItem, bool> <>9__2; // 0x40

    // ---- Methods ----

    // RVA: 0x21DB6A8 Offset: 0x21DB6A8
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x21DC274 Offset: 0x21DC274
    internal void <ShowSectorMap>b__0(SectorMapScreen sectorMap)
    {
        if ((*(0x3B0C4E6) & 1) != 0) {
            x0 = this;
            x1 = sectorMap;
            x19 = this;
            x20 = sectorMap;
            goto L_21DC2CC;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Unit, bool>));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<SectorMapSelectionItem, bool>));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.ManualTradeOrderButton.<>c__DisplayClass7_0.<ShowSectorMap>b__1()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.ManualTradeOrderButton.<>c__DisplayClass7_0.<ShowSectorMap>b__2()));
        *(0x3B0C4E6) = 1;
        L_21DC2CC:
        if (sectorMap == 0) goto L_21DC40C;
        if (MEM64(sectorMap + 0xB8) == 0) {
            x0 = MEM64(sectorMap + 0xB8);
            goto L_21DC40C;
        }
        Pixelfactor.IP.UI.Screens.SectorMap.SectorMapForm.set_Title(MEM64(sectorMap + 0xB8), this.title);
        if (MEM64(sectorMap + 0xB8) == 0) goto L_21DC40C;
        MEM8(MEM64(sectorMap + 0xB8) + 0x68) = 1;
        if (this.<>9__1 != 0) {
            x21 = MEM64(MEM64(sectorMap + 0xB8) + 0x58);
            x22 = this.<>9__1;
            goto L_21DC344;
        }
        il2cpp_helper_0xB0EBB0(typeof(System.Func<Unit, bool>));
        if (x0 == 0) goto L_21DC40C;
        System.Func<object, bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.ManualTradeOrderButton.<>c__DisplayClass7_0.<ShowSectorMap>b__1()));
        this.<>9__1 = x0;
        IL2CPP_WRITE_BARRIER((this + 0x38), x0);
        x21 = MEM64(MEM64(sectorMap + 0xB8) + 0x58);
        x22 = x0;
        L_21DC344:
        if (x21 == 0) goto L_21DC40C;
        MEM64(x21 + 0xD0) = x22;
        IL2CPP_WRITE_BARRIER((x21 + 0xD0), x22);
        if (MEM64(sectorMap + 0xB8) == 0) goto L_21DC40C;
        if (this.<>9__2 != 0) {
            x21 = MEM64(MEM64(sectorMap + 0xB8) + 0x58);
            x22 = this.<>9__2;
            goto L_21DC3B0;
        }
        il2cpp_helper_0xB0EBB0(typeof(System.Func<SectorMapSelectionItem, bool>));
        if (x0 == 0) goto L_21DC40C;
        System.Func<SectorMapSelectionItem, bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.Buttons.ManualTradeOrderButton.<>c__DisplayClass7_0.<ShowSectorMap>b__2()));
        this.<>9__2 = x0;
        IL2CPP_WRITE_BARRIER((this + 0x40), x0);
        x21 = MEM64(MEM64(sectorMap + 0xB8) + 0x58);
        x22 = x0;
        L_21DC3B0:
        if (x21 == 0) goto L_21DC40C;
        MEM64(x21 + 0xE0) = x22;
        IL2CPP_WRITE_BARRIER((x21 + 0xE0), x22);
        if (MEM64(sectorMap + 0xB8) == 0) {
            x0 = MEM64(sectorMap + 0xB8);
            goto L_21DC40C;
        }
        MEM64(MEM64(sectorMap + 0xB8) + 0x70) = this.callback;
        IL2CPP_WRITE_BARRIER((MEM64(sectorMap + 0xB8) + 0x70), this.callback);
        Pixelfactor.IP.UI.Screens.SectorMap.SectorMapScreen.RestrictNavigationAway(sectorMap);
        if (MEM64(sectorMap + 0xB8) == 0) goto L_21DC40C;
        if (MEM64(MEM64(sectorMap + 0xB8) + 0x58) == 0) {
            x0 = MEM64(MEM64(sectorMap + 0xB8) + 0x58);
            goto L_21DC40C;
        }
        MEM64(MEM64(MEM64(sectorMap + 0xB8) + 0x58) + 0xC8) = this.importantPredicate;
        IL2CPP_WRITE_BARRIER((MEM64(MEM64(sectorMap + 0xB8) + 0x58) + 0xC8), this.importantPredicate); // tail call
        return;
        L_21DC40C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x21DC410 Offset: 0x21DC410
    internal bool <ShowSectorMap>b__1(Unit unit)
    {
        if ((*(0x3B0C4E7) & 1) != 0) {
            x19 = unit;
            x20 = this;
            goto L_21DC440;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
        *(0x3B0C4E7) = 1;
        L_21DC440:
        t1 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.AlwaysShowUnitOnMap(unit);
        if ((t1 & 1) != 0) goto L_21DC470;
        if (this.<>4__this == 0) {
            x0 = t1;
            goto L_21DC4E4;
        }
        if (MEM64(this.<>4__this + 0x28) == 0) {
            x0 = MEM64(this.<>4__this + 0x28);
            goto L_21DC4E4;
        }
        t2 = Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget.IsUnitOrdered(MEM64(this.<>4__this + 0x28), unit);
        if ((t2 & 1) == 0) {
            x0 = t2;
            goto L_21DC480;
        }
        L_21DC470:
        x0 = 1;
        L_21DC474:
        return x0;
        L_21DC480:
        if (this.<>4__this == 0) goto L_21DC4E4;
        if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
            x21 = MEM64(this.<>4__this + 0x28);
            goto L_21DC4A4;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
        x21 = MEM64(this.<>4__this + 0x28);
        L_21DC4A4:
        t3 = Pixelfactor.IP.UI.Screens.OrdersHelper.CanOrderDockAtTarget(x21, unit);
        if ((t3 & 1) == 0) goto L_21DC4DC;
        if (this.selectionPredicate == 0) {
            x0 = t3;
            goto L_21DC4E4;
        }
        goto MEM64(this.selectionPredicate + 0x18); // indirect jump / switch
        L_21DC4DC:
        x0 = 0;
        goto L_21DC474;
        L_21DC4E4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x21DC4E8 Offset: 0x21DC4E8
    internal bool <ShowSectorMap>b__2(SectorMapSelectionItem item)
    {
        if ((*(0x3B0C4E8) & 1) != 0) {
            x1 = item;
            x19 = item;
            x20 = this;
            x23 = &slot(typeof(UnityEngine.Object));
            goto L_21DC530;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
        *(0x3B0C4E8) = 1;
        x23 = &slot(typeof(UnityEngine.Object));
        L_21DC530:
        if (MEM32(MEM64(x23) + 0xE0) != 0) {
            x21 = MEM64(item);
            goto L_21DC544;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
        x21 = MEM64(item);
        L_21DC544:
        t1 = UnityEngine.Object.op_Inequality(x21, 0);
        if ((t1 & 1) == 0) goto L_21DC5F4;
        if (this.<>4__this == 0) {
            x0 = t1;
            goto L_21DC608;
        }
        if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
            x21 = MEM64(this.<>4__this + 0x28);
            x22 = MEM64(item);
            goto L_21DC580;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
        x21 = MEM64(this.<>4__this + 0x28);
        x22 = MEM64(item);
        L_21DC580:
        t2 = Pixelfactor.IP.UI.Screens.OrdersHelper.CanOrderDockAtTarget(x21, x22);
        if ((t2 & 1) == 0) goto L_21DC5F4;
        if (MEM64(item) == 0) {
            x0 = t2;
            goto L_21DC608;
        }
        if (MEM64(MEM64(item) + 0x88) == 0) {
            x0 = t2;
            goto L_21DC608;
        }
        if (MEM32(MEM64(x23) + 0xE0) != 0) {
            x21 = MEM64(MEM64(MEM64(item) + 0x88) + 0x198);
            goto L_21DC5B8;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
        x21 = MEM64(MEM64(MEM64(item) + 0x88) + 0x198);
        L_21DC5B8:
        t3 = UnityEngine.Object.op_Inequality(x21, 0);
        if ((t3 & 1) == 0) goto L_21DC5F4;
        if (this.selectionPredicate == 0) {
            x0 = t3;
            goto L_21DC608;
        }
        goto MEM64(this.selectionPredicate + 0x18); // indirect jump / switch
        L_21DC5F4:
        return 0;
        L_21DC608:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
