// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1468
// ============================================================================
public struct CreateShipsSeeder.ShipBuildLocationItem : IWeighted
{
    // ---- Fields ----
    private UnitClass <UnitClass>k__BackingField; // 0x0
    private Unit <Dock>k__BackingField; // 0x8
    private float <Weight>k__BackingField; // 0x10
    private Sector <Sector>k__BackingField; // 0x18
    private Vector3 <SectorPosition>k__BackingField; // 0x20

    // ---- Methods ----

    // RVA: 0x1FF5394 Offset: 0x1FF5394
    public UnitClass get_UnitClass()
    {
        return this.<UnitClass>k__BackingField;
    }

    // RVA: 0x1FF539C Offset: 0x1FF539C
    public void set_UnitClass(UnitClass value)
    {
        this.<UnitClass>k__BackingField = value;
        IL2CPP_WRITE_BARRIER(this, value); // tail call
        return;
    }

    // RVA: 0x1FF53A4 Offset: 0x1FF53A4
    public Unit get_Dock()
    {
        return this.<Dock>k__BackingField;
    }

    // RVA: 0x1FF53AC Offset: 0x1FF53AC
    public void set_Dock(Unit value)
    {
        this.<Dock>k__BackingField = value;
        IL2CPP_WRITE_BARRIER((this + 0x8), value); // tail call
        return;
    }

    // RVA: 0x1FF53B4 Offset: 0x1FF53B4
    public float get_Weight()
    {
        return this;
    }

    // RVA: 0x1FF53BC Offset: 0x1FF53BC
    public void set_Weight(float value)
    {
        this.<Weight>k__BackingField = f0;
        return;
    }

    // RVA: 0x1FF53C4 Offset: 0x1FF53C4
    public Sector get_Sector()
    {
        return this.<Sector>k__BackingField;
    }

    // RVA: 0x1FF53CC Offset: 0x1FF53CC
    public void set_Sector(Sector value)
    {
        this.<Sector>k__BackingField = value;
        IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
        return;
    }

    // RVA: 0x1FF53D4 Offset: 0x1FF53D4
    public Vector3 get_SectorPosition()
    {
        return this;
    }

    // RVA: 0x1FF53E0 Offset: 0x1FF53E0
    public void set_SectorPosition(Vector3 value)
    {
        this.<SectorPosition>k__BackingField = f0;
        MEM64(this + 0x28) = f1;
        MEM32(this + 0x28) = f2;
        return;
    }

    // RVA: 0x1FF3F8C Offset: 0x1FF3F8C
    public static CreateShipsSeeder.ShipBuildLocationItem FromDock(Unit dock, UnitClass unitClass, float weight)
    {
        local_0 = f0;
        local_8 = f0;
        local_20 = f0;
        local_8 = dock;
        IL2CPP_WRITE_BARRIER((sp | 8), dock);
        local_0 = unitClass;
        IL2CPP_WRITE_BARRIER(sp, unitClass);
        local_10 = f0;
        MEM64(x8 + 0x10) = f0;
        MEM64(x8 + 0x18) = local_18;
        MEM64(x8) = unitClass;
        return x0;
    }

    // RVA: 0x1FF4000 Offset: 0x1FF4000
    public static CreateShipsSeeder.ShipBuildLocationItem FromSectorPosition(Sector sector, Vector3 sectorPosition, UnitClass unitClass, float weight)
    {
        local_10 = f0;
        local_18 = f0;
        local_0 = f0;
        local_18 = sector;
        IL2CPP_WRITE_BARRIER((sp + 0x18), sector);
        local_20 = f0;
        local_28 = f1;
        local_28 = f2;
        local_0 = sectorPosition;
        IL2CPP_WRITE_BARRIER(sp, sectorPosition);
        local_10 = f3;
        MEM64(x8 + 0x10) = f3;
        MEM64(x8 + 0x18) = sector;
        MEM64(x8) = sectorPosition;
        return x0;
    }
}
