// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens
// TypeDefIndex: 353
// ============================================================================
namespace Pixelfactor.IP.UI.Screens
{
    public sealed class ScreenNavigatedHandler : MulticastDelegate
    {
        // ---- Methods ----

        // RVA: 0x2170D70 Offset: 0x2170D70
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
                goto L_2170DC4;
            }
            if (MEM8(method + 0x52) != 2) goto L_2170E00;
            x8 = 0xa555a0;
            goto L_2170E44;
            L_2170DC4:
            if (x22 != 1) goto L_2170DFC;
            if (MEM8(this + 0x70) == 0) goto L_2170E14;
            il2cpp_helper_0xB0EA00(method);
            il2cpp_helper_0xB0EED4(method);
            if ((x0 & 1) == 0) goto L_2170E20;
            if ((x0 & 1) == 0) goto L_2170E30;
            x8 = 0xa556bc;
            goto L_2170E44;
            L_2170DFC:
            if (x21 == 0) goto L_2170E64;
            L_2170E00:
            MEM64(this + 0x18) = MEM64(this + 0x10);
            MEM64(this + 0x40) = MEM64(this + 0x20);
            goto L_2170E48;
            L_2170E14:
            x8 = 0xa5557c;
            goto L_2170E44;
            L_2170E20:
            if ((x0 & 1) == 0) goto L_2170E3C;
            x8 = 0xa555e4;
            goto L_2170E44;
            L_2170E30:
            x8 = 0xa55670;
            goto L_2170E44;
            L_2170E3C:
            x8 = 0xa555b4;
            L_2170E44:
            MEM64(this + 0x18) = x8;
            L_2170E48:
            MEM64(this + 0x38) = 0xa55524;
            return;
            L_2170E64:
            il2cpp_helper_0xB0EBD0(0);
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x2170E7C Offset: 0x2170E7C
        public virtual void Invoke(ScreenNavigator sender, ScreenBase screen)
        {
            goto MEM64(this + 0x18); // indirect jump / switch
        }

        // RVA: 0x2170E90 Offset: 0x2170E90
        public virtual IAsyncResult BeginInvoke(ScreenNavigator sender, ScreenBase screen, AsyncCallback callback, object object)
        {
            local_18 = 0;
            local_20 = x30;
            local_8 = sender;
            local_10 = screen;
            il2cpp_helper_0xB0E914(this);
            return x0;
        }

        // RVA: 0x2170EB8 Offset: 0x2170EB8
        public virtual void EndInvoke(IAsyncResult result)
        {
            il2cpp_helper_0xB0E918(result); // tail call
            return;
        }
    }
}
