// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 2099
// ============================================================================
private sealed class AdvDialogController.<>c__DisplayClass2_0
{
    // ---- Fields ----
    public AdvDialogController <>4__this; // 0x10
    public Faction sourceFaction; // 0x18
    public Person sourcePerson; // 0x20
    public Nullable<float> opinionToSource; // 0x28
    public bool sourceIsFreelancer; // 0x30

    // ---- Methods ----

    // RVA: 0x2117E2C Offset: 0x2117E2C
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x2118050 Offset: 0x2118050
    internal bool <GetMessaage>b__0(AdvDialogMessage e)
    {
        if (this.<>4__this == 0) {
            x0 = this;
            x1 = e;
            goto L_2118070;
        }
        return Pixelfactor.IP.Engine.Dialog.AdvDialogController.MessageMatches(this, e, this.sourceFaction, this.sourcePerson, this.opinionToSource, this.sourceIsFreelancer); // tail call
        L_2118070:
        IL2CPP_THROW_NULL_REFERENCE(this);
    }
}
