// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 98
// ============================================================================
private sealed class ComponentInfoGenerator.<>c__DisplayClass0_0
{
    // ---- Fields ----
    public ProjectileTurretClass projectileTurretClass; // 0x10

    // ---- Methods ----

    // RVA: 0x1E63B88 Offset: 0x1E63B88
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1E63BD8 Offset: 0x1E63BD8
    internal float <refresh>b__0(ProjectileClass e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1E63BF8;
        }
        return Pixelfactor.IP.Engine.ProjectileClass.GetDamage(e, this.projectileTurretClass); // tail call
        L_1E63BF8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
