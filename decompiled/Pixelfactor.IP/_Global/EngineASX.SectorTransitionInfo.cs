// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1086
// ============================================================================
private class EngineASX.SectorTransitionInfo
{
    // ---- Fields ----
    private Sector <TargetSector>k__BackingField; // 0x10
    private Wormhole <Wormhole>k__BackingField; // 0x18
    private Nullable<Quaternion> <ManualTargetLocalRotation>k__BackingField; // 0x20
    private Nullable<Vector3> <ManualTargetSectorPosition>k__BackingField; // 0x34
    private Unit <WormholeUserUnit>k__BackingField; // 0x48
    private bool <WasSectorDiscovered>k__BackingField; // 0x50

    // ---- Methods ----

    // RVA: 0x1F102D8 Offset: 0x1F102D8
    public void .ctor(Wormhole wormhole, Sector targetScene, Unit wormholeUser)
    {
        System.Object.ctor(this);
        this.<Wormhole>k__BackingField = wormhole;
        IL2CPP_WRITE_BARRIER((this + 0x18), wormhole);
        this.<TargetSector>k__BackingField = targetScene;
        IL2CPP_WRITE_BARRIER((this + 0x10), targetScene);
        this.<WormholeUserUnit>k__BackingField = wormholeUser;
        IL2CPP_WRITE_BARRIER((this + 0x48), wormholeUser); // tail call
        return;
    }

    // RVA: 0x1F10338 Offset: 0x1F10338
    public Sector get_TargetSector()
    {
        return this.<TargetSector>k__BackingField;
    }

    // RVA: 0x1F10340 Offset: 0x1F10340
    private void set_TargetSector(Sector value)
    {
        this.<TargetSector>k__BackingField = value;
        IL2CPP_WRITE_BARRIER((this + 0x10), value); // tail call
        return;
    }

    // RVA: 0x1F10348 Offset: 0x1F10348
    public Wormhole get_Wormhole()
    {
        return this.<Wormhole>k__BackingField;
    }

    // RVA: 0x1F10350 Offset: 0x1F10350
    private void set_Wormhole(Wormhole value)
    {
        this.<Wormhole>k__BackingField = value;
        IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
        return;
    }

    // RVA: 0x1F10358 Offset: 0x1F10358
    public Nullable<Quaternion> get_ManualTargetLocalRotation()
    {
        MEM32(x8 + 0x10) = MEM32(this + 0x30);
        MEM64(x8) = this.<ManualTargetLocalRotation>k__BackingField;
        return this;
    }

    // RVA: 0x1F1036C Offset: 0x1F1036C
    public void set_ManualTargetLocalRotation(Nullable<Quaternion> value)
    {
        MEM32(this + 0x30) = MEM32(value + 0x10);
        this.<ManualTargetLocalRotation>k__BackingField = MEM64(value);
        return;
    }

    // RVA: 0x1F10380 Offset: 0x1F10380
    public Nullable<Vector3> get_ManualTargetSectorPosition()
    {
        return this.<ManualTargetSectorPosition>k__BackingField;
    }

    // RVA: 0x1F10390 Offset: 0x1F10390
    public void set_ManualTargetSectorPosition(Nullable<Vector3> value)
    {
        this.<ManualTargetSectorPosition>k__BackingField = value;
        MEM64(this + 0x3C) = x2;
        return;
    }

    // RVA: 0x1F1039C Offset: 0x1F1039C
    public Unit get_WormholeUserUnit()
    {
        return this.<WormholeUserUnit>k__BackingField;
    }

    // RVA: 0x1F103A4 Offset: 0x1F103A4
    private void set_WormholeUserUnit(Unit value)
    {
        this.<WormholeUserUnit>k__BackingField = value;
        IL2CPP_WRITE_BARRIER((this + 0x48), value); // tail call
        return;
    }

    // RVA: 0x1F103AC Offset: 0x1F103AC
    public bool get_WasSectorDiscovered()
    {
        return this.<WasSectorDiscovered>k__BackingField;
    }

    // RVA: 0x1F103B4 Offset: 0x1F103B4
    public void set_WasSectorDiscovered(bool value)
    {
        this.<WasSectorDiscovered>k__BackingField = (value & 1);
        return;
    }
}
