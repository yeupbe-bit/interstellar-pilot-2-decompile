// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens
// TypeDefIndex: 354
// ============================================================================
namespace Pixelfactor.IP.UI.Screens
{
    public sealed class NavigatedBackHandler : MulticastDelegate
    {
        // ---- Methods ----

        // RVA: 0x2170EC4 Offset: 0x2170EC4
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
                x20 = method;
                x21 = object;
                x22 = MEM8(method + 0x52);
                goto L_2170F18;
            }
            if (MEM8(method + 0x52) != 2) goto L_2170F54;
            x8 = 0xa557cc;
            goto L_2170F98;
            L_2170F18:
            if (x22 != 1) goto L_2170F50;
            if (MEM8(this + 0x70) == 0) goto L_2170F68;
            il2cpp_helper_0xB0EA00(method);
            il2cpp_helper_0xB0EED4(method);
            if ((x0 & 1) == 0) goto L_2170F74;
            if ((x0 & 1) == 0) goto L_2170F84;
            x8 = 0xa558e8;
            goto L_2170F98;
            L_2170F50:
            if (x21 == 0) goto L_2170FB8;
            L_2170F54:
            MEM64(this + 0x18) = MEM64(this + 0x10);
            MEM64(this + 0x40) = MEM64(this + 0x20);
            goto L_2170F9C;
            L_2170F68:
            x8 = 0xa557a8;
            goto L_2170F98;
            L_2170F74:
            if ((x0 & 1) == 0) goto L_2170F90;
            x8 = 0xa55810;
            goto L_2170F98;
            L_2170F84:
            x8 = 0xa5589c;
            goto L_2170F98;
            L_2170F90:
            x8 = 0xa557e0;
            L_2170F98:
            MEM64(this + 0x18) = x8;
            L_2170F9C:
            MEM64(this + 0x38) = 0xa55750;
            return;
            L_2170FB8:
            il2cpp_helper_0xB0EBD0(0);
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x2170FD0 Offset: 0x2170FD0
        public virtual void Invoke(ScreenNavigator sender, ScreenBase newScreen)
        {
            goto MEM64(this + 0x18); // indirect jump / switch
        }

        // RVA: 0x2170FE4 Offset: 0x2170FE4
        public virtual IAsyncResult BeginInvoke(ScreenNavigator sender, ScreenBase newScreen, AsyncCallback callback, object object)
        {
            local_18 = 0;
            local_20 = x30;
            local_8 = sender;
            local_10 = newScreen;
            il2cpp_helper_0xB0E914(this);
            return x0;
        }

        // RVA: 0x217100C Offset: 0x217100C
        public virtual void EndInvoke(IAsyncResult result)
        {
            il2cpp_helper_0xB0E918(result); // tail call
            return;
        }
    }
}
