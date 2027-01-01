// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.FleetSettings
// TypeDefIndex: 730
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.FleetSettings
{
    public sealed class SettingValueChangedHandler : MulticastDelegate
    {
        // ---- Methods ----

        // RVA: 0x1E7C9C4 Offset: 0x1E7C9C4
        public void .ctor(object object, IntPtr method)
        {
            MEM64(this + 0x28) = method;
            MEM64(this + 0x10) = MEM64(method + 0x8);
            MEM64(this + 0x20) = object;
            IL2CPP_WRITE_BARRIER((this + 0x20), object);
            MEM64(this + 0x40) = this;
            il2cpp_helper_0xB0EA08(method);
            if ((x0 & 1) == 0) {
                x19 = this;
                x20 = object;
                goto L_1E7CA18;
            }
            if (MEM8(method + 0x52) != 0) goto L_1E7CA1C;
            MEM64(this + 0x18) = 0xa4a88c;
            goto L_1E7CA2C;
            L_1E7CA18:
            if (object == 0) goto L_1E7CA48;
            L_1E7CA1C:
            MEM64(this + 0x18) = MEM64(this + 0x10);
            MEM64(this + 0x40) = MEM64(this + 0x20);
            L_1E7CA2C:
            MEM64(this + 0x38) = 0xa4a84c;
            return;
            L_1E7CA48:
            il2cpp_helper_0xB0EBD0(0);
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x1E7CA60 Offset: 0x1E7CA60
        public virtual void Invoke()
        {
            goto MEM64(this + 0x18); // indirect jump / switch
        }

        // RVA: 0x1E7CA74 Offset: 0x1E7CA74
        public virtual IAsyncResult BeginInvoke(AsyncCallback callback, object object)
        {
            local_8 = 0;
            il2cpp_helper_0xB0E914(this);
            return x0;
        }

        // RVA: 0x1E7CA94 Offset: 0x1E7CA94
        public virtual void EndInvoke(IAsyncResult result)
        {
            il2cpp_helper_0xB0E918(result); // tail call
            return;
        }
    }
}
