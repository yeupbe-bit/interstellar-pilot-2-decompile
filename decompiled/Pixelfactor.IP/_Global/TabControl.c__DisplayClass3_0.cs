// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 275
// ============================================================================
private sealed class TabControl.<>c__DisplayClass3_0
{
    // ---- Fields ----
    public Transform target; // 0x10

    // ---- Methods ----

    // RVA: 0x20AFAB0 Offset: 0x20AFAB0
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x20AFAC0 Offset: 0x20AFAC0
    internal void <WireUpToggle>b__0(bool val)
    {
        if (this.target == 0) {
            x0 = this.target;
            x1 = val;
            goto L_20AFAEC;
        }
        t1 = UnityEngine.Component.get_gameObject(this.target);
        if (t1 == 0) {
            x0 = t1;
            goto L_20AFAEC;
        }
        UnityEngine.GameObject.SetActive(t1, (val & 1)); // tail call
        return;
        L_20AFAEC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
