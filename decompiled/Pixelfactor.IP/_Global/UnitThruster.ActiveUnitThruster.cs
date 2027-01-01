// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1234
// ============================================================================
private struct UnitThruster.ActiveUnitThruster
{
    // ---- Fields ----
    public ParticleSystem ParticleSystem; // 0x0
    public UnitThrusterParticleSystem ParticleSystemClass; // 0x8
    public float InitialEmissionRate; // 0x10
    public Color InitialStartColor; // 0x14

    // ---- Methods ----

    // RVA: 0x1F66984 Offset: 0x1F66984
    public void .ctor(ParticleSystem particleSystem, UnitThrusterParticleSystem particleSystemClass, float initialEmissionRate, Color initialStartColor)
    {
        MEM64(this + 0x18) = f0;
        this.ParticleSystemClass = f0;
        this.ParticleSystem = particleSystem;
        IL2CPP_WRITE_BARRIER(this, particleSystem);
        MEM64((this + 0x8)) = particleSystemClass;
        IL2CPP_WRITE_BARRIER((this + 0x8), particleSystemClass);
        this.InitialEmissionRate = f0;
        MEM64(this + 0x18) = f1;
        MEM64(this + 0x18) = f2;
        MEM64(this + 0x20) = f3;
        MEM32(this + 0x20) = f4;
        return;
    }
}
