// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens
// TypeDefIndex: 355
// ============================================================================
namespace Pixelfactor.IP.UI.Screens
{
    public sealed class ScreenRegisteredHandler : MulticastDelegate
    {
        // ---- Methods ----

        // RVA: 0x2171018 Offset: 0x2171018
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
                goto L_217106C;
            }
            if (MEM8(method + 0x52) != 2) goto L_21710A8;
            x8 = 0xa559f8;
            goto L_21710EC;
            L_217106C:
            if (x22 != 1) goto L_21710A4;
            if (MEM8(this + 0x70) == 0) goto L_21710BC;
            il2cpp_helper_0xB0EA00(method);
            il2cpp_helper_0xB0EED4(method);
            if ((x0 & 1) == 0) goto L_21710C8;
            if ((x0 & 1) == 0) goto L_21710D8;
            x8 = 0xa55b14;
            goto L_21710EC;
            L_21710A4:
            if (x21 == 0) goto L_217110C;
            L_21710A8:
            MEM64(this + 0x18) = MEM64(this + 0x10);
            MEM64(this + 0x40) = MEM64(this + 0x20);
            goto L_21710F0;
            L_21710BC:
            x8 = 0xa559d4;
            goto L_21710EC;
            L_21710C8:
            if ((x0 & 1) == 0) goto L_21710E4;
            x8 = 0xa55a3c;
            goto L_21710EC;
            L_21710D8:
            x8 = 0xa55ac8;
            goto L_21710EC;
            L_21710E4:
            x8 = 0xa55a0c;
            L_21710EC:
            MEM64(this + 0x18) = x8;
            L_21710F0:
            MEM64(this + 0x38) = 0xa5597c;
            return;
            L_217110C:
            il2cpp_helper_0xB0EBD0(0);
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x2171124 Offset: 0x2171124
        public virtual void Invoke(ScreenNavigator sender, ScreenBase newScreen)
        {
            goto MEM64(this + 0x18); // indirect jump / switch
        }

        // RVA: 0x2171138 Offset: 0x2171138
        public virtual IAsyncResult BeginInvoke(ScreenNavigator sender, ScreenBase newScreen, AsyncCallback callback, object object)
        {
            local_18 = 0;
            local_20 = x30;
            local_8 = sender;
            local_10 = newScreen;
            il2cpp_helper_0xB0E914(this);
            return x0;
        }

        // RVA: 0x2171160 Offset: 0x2171160
        public virtual void EndInvoke(IAsyncResult result)
        {
            il2cpp_helper_0xB0E918(result); // tail call
            return;
        }
    }
}
