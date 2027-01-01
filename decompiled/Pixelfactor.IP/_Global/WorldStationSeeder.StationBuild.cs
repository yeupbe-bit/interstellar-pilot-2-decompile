// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1569
// ============================================================================
public class WorldStationSeeder.StationBuild
{
    // ---- Fields ----
    private Sector <Sector>k__BackingField; // 0x10
    private Vector3 <SectorPosition>k__BackingField; // 0x18
    private UnitClass <UnitClass>k__BackingField; // 0x28
    private Faction <Faction>k__BackingField; // 0x30
    private float <Weight>k__BackingField; // 0x38

    // ---- Methods ----

    // RVA: 0x2017878 Offset: 0x2017878
    public Sector get_Sector()
    {
        return this.<Sector>k__BackingField;
    }

    // RVA: 0x2017880 Offset: 0x2017880
    public void set_Sector(Sector value)
    {
        this.<Sector>k__BackingField = value;
        IL2CPP_WRITE_BARRIER((this + 0x10), value); // tail call
        return;
    }

    // RVA: 0x2017888 Offset: 0x2017888
    public Vector3 get_SectorPosition()
    {
        return this;
    }

    // RVA: 0x2017894 Offset: 0x2017894
    public void set_SectorPosition(Vector3 value)
    {
        this.<SectorPosition>k__BackingField = f0;
        MEM64(this + 0x20) = f1;
        MEM32(this + 0x20) = f2;
        return;
    }

    // RVA: 0x20178A0 Offset: 0x20178A0
    public UnitClass get_UnitClass()
    {
        return this.<UnitClass>k__BackingField;
    }

    // RVA: 0x20178A8 Offset: 0x20178A8
    public void set_UnitClass(UnitClass value)
    {
        this.<UnitClass>k__BackingField = value;
        IL2CPP_WRITE_BARRIER((this + 0x28), value); // tail call
        return;
    }

    // RVA: 0x20178B0 Offset: 0x20178B0
    public Faction get_Faction()
    {
        return this.<Faction>k__BackingField;
    }

    // RVA: 0x20178B8 Offset: 0x20178B8
    public void set_Faction(Faction value)
    {
        this.<Faction>k__BackingField = value;
        IL2CPP_WRITE_BARRIER((this + 0x30), value); // tail call
        return;
    }

    // RVA: 0x20178C0 Offset: 0x20178C0
    public float get_Weight()
    {
        return this;
    }

    // RVA: 0x20178C8 Offset: 0x20178C8
    public void set_Weight(float value)
    {
        this.<Weight>k__BackingField = f0;
        return;
    }

    // RVA: 0x2017258 Offset: 0x2017258
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }
}
