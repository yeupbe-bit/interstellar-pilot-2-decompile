// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP
// TypeDefIndex: 14
// ============================================================================
namespace Pixelfactor.IP
{
    public static class ComponentExtensions
    {
        // ---- Methods ----

        public static T FindInParents<T>(Component component) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ComponentExtensions.FindInParents<object>
        // RVA: 0xD0A168 Offset: 0xD0A168
        public static T FindInParents<T>(Component component)
        {
            if (MEM64(x1 + 0x38) != 0) {
                x0 = component;
                x19 = x1;
                x20 = component;
                goto L_D0A188;
            }
            il2cpp_helper_0xAFFFA8(x1);
            x19 = x1;
            L_D0A188:
            if (component == 0) goto L_D0A1AC;
            UnityEngine.Component.get_gameObject(component);
            return Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<object>(x0); // tail call
            L_D0A1AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        public static T FindInParents<T>(GameObject gameObject) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: ComponentExtensions.FindInParents<object>
        // RVA: 0xD0A1B0 Offset: 0xD0A1B0
        public static T FindInParents<T>(GameObject gameObject)
        {
            if (MEM64(x1 + 0x38) != 0) {
                x19 = gameObject;
                x8 = MEM64(x1 + 0x38);
                goto L_D0A1D4;
            }
            il2cpp_helper_0xAFFFA8(x1);
            x8 = MEM64(x1 + 0x38);
            L_D0A1D4:
            return Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<object>(gameObject); // tail call
        }
    }
}
