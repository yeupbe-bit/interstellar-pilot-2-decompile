// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1513
// ============================================================================
public class UnstableWormholeSeeder.SectorScore : IWeighted
{
    // ---- Fields ----
    private Sector <Sector>k__BackingField; // 0x10
    private float <Weight>k__BackingField; // 0x18

    // ---- Methods ----

    // RVA: 0x20062DC Offset: 0x20062DC
    public Sector get_Sector()
    {
        return this.<Sector>k__BackingField;
    }

    // RVA: 0x20062E4 Offset: 0x20062E4
    public void set_Sector(Sector value)
    {
        this.<Sector>k__BackingField = value;
        IL2CPP_WRITE_BARRIER((this + 0x10), value); // tail call
        return;
    }

    // RVA: 0x20062EC Offset: 0x20062EC
    public float get_Weight()
    {
        return this;
    }

    // RVA: 0x20062F4 Offset: 0x20062F4
    public void set_Weight(float value)
    {
        this.<Weight>k__BackingField = f0;
        return;
    }

    // RVA: 0x200624C Offset: 0x200624C
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }
}
