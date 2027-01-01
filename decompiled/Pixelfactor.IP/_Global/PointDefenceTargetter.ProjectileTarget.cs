// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 2290
// ============================================================================
private struct PointDefenceTargetter.ProjectileTarget
{
    // ---- Fields ----
    public Projectile Projectile; // 0x0
    public float BaseScore; // 0x8
    public Unit Unit; // 0x10

    // ---- Methods ----

    // RVA: 0x214C92C Offset: 0x214C92C
    public void .ctor(Projectile projectile, float baseScore)
    {
        this.BaseScore = 0;
        this.Unit = 0;
        this.Projectile = projectile;
        IL2CPP_WRITE_BARRIER(this, projectile);
        this.BaseScore = f0;
        if (this.Projectile == 0) goto L_214C96C;
        this.Unit = MEM64(this.Projectile + 0x70);
        IL2CPP_WRITE_BARRIER((this + 0x10), MEM64(this.Projectile + 0x70)); // tail call
        return;
        L_214C96C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
