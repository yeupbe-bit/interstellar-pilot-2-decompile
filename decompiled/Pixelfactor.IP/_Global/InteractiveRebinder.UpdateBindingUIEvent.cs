// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 674
// ============================================================================
public class InteractiveRebinder.UpdateBindingUIEvent : UnityEvent<InteractiveRebinder, string, string, string>
{
    // ---- Methods ----

    // RVA: 0x21EA654 Offset: 0x21EA654
    public void .ctor()
    {
        if ((*(0x3B0C58F) & 1) != 0) {
            x19 = this;
            x21 = &slot(methodof(UnityEngine.Events.UnityEvent<InteractiveRebinder, string, string, string>..ctor()));
            goto L_21EA688;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Events.UnityEvent<InteractiveRebinder, string, string, string>..ctor()));
        *(0x3B0C58F) = 1;
        x21 = &slot(methodof(UnityEngine.Events.UnityEvent<InteractiveRebinder, string, string, string>..ctor()));
        L_21EA688:
        UnityEngine.Events.UnityEvent<object, object, object, object>.ctor(this); // tail call
        return;
    }
}
