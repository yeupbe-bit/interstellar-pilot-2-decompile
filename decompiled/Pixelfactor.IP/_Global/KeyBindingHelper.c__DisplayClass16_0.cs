// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 679
// ============================================================================
private sealed class KeyBindingHelper.<>c__DisplayClass16_0
{
    // ---- Fields ----
    public InputBinding binding; // 0x10

    // ---- Methods ----

    // RVA: 0x21EC83C Offset: 0x21EC83C
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x21EC844 Offset: 0x21EC844
    internal bool <GetBindingEffectivePath>b__0(InputBinding x)
    {
        t1 = UnityEngine.InputSystem.InputBinding.get_id(x);
        t2 = UnityEngine.InputSystem.InputBinding.get_id((this + 0x10));
        return System.Guid.op_Equality(t1, x1); // tail call
    }
}
