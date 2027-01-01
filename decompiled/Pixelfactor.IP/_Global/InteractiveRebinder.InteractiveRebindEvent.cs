// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 675
// ============================================================================
public class InteractiveRebinder.InteractiveRebindEvent : UnityEvent<InteractiveRebinder, InputActionRebindingExtensions.RebindingOperation>
{
    // ---- Methods ----

    // RVA: 0x21EA69C Offset: 0x21EA69C
    public void .ctor()
    {
        if ((*(0x3B0C590) & 1) != 0) {
            x19 = this;
            x21 = &slot(methodof(UnityEngine.Events.UnityEvent<InteractiveRebinder, InputActionRebindingExtensions.RebindingOperation>..ctor()));
            goto L_21EA6D0;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Events.UnityEvent<InteractiveRebinder, InputActionRebindingExtensions.RebindingOperation>..ctor()));
        *(0x3B0C590) = 1;
        x21 = &slot(methodof(UnityEngine.Events.UnityEvent<InteractiveRebinder, InputActionRebindingExtensions.RebindingOperation>..ctor()));
        L_21EA6D0:
        UnityEngine.Events.UnityEvent<object, object>.ctor(this); // tail call
        return;
    }
}
