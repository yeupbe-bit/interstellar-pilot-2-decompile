// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.billing
// TypeDefIndex: 2313
// ============================================================================
namespace Pixelfactor.IP.billing
{
    public sealed class PurchaserInitialisationFailedHandler : MulticastDelegate
    {
        // ---- Methods ----

        // RVA: 0x21514AC Offset: 0x21514AC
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
                goto L_2151500;
            }
            if (MEM8(method + 0x52) != 1) goto L_2151508;
            x8 = 0xa54d14;
            goto L_215157C;
            L_2151500:
            if (x22 == 0) goto L_215151C;
            if (object == 0) goto L_215159C;
            L_2151508:
            MEM64(this + 0x18) = MEM64(this + 0x10);
            MEM64(this + 0x40) = MEM64(this + 0x20);
            goto L_2151580;
            L_215151C:
            if (MEM8(this + 0x70) == 0) goto L_215154C;
            il2cpp_helper_0xB0EA00(method);
            il2cpp_helper_0xB0EED4(method);
            if ((x0 & 1) == 0) goto L_2151558;
            if ((x0 & 1) == 0) goto L_2151568;
            x8 = 0xa54e0c;
            goto L_215157C;
            L_215154C:
            x8 = 0xa54cf4;
            goto L_215157C;
            L_2151558:
            if ((x0 & 1) == 0) goto L_2151574;
            x8 = 0xa54d4c;
            goto L_215157C;
            L_2151568:
            x8 = 0xa54dd0;
            goto L_215157C;
            L_2151574:
            x8 = 0xa54d24;
            L_215157C:
            MEM64(this + 0x18) = x8;
            L_2151580:
            MEM64(this + 0x38) = 0xa54cac;
            return;
            L_215159C:
            il2cpp_helper_0xB0EBD0(0);
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x21515B4 Offset: 0x21515B4
        public virtual void Invoke(IPurchaser sender)
        {
            goto MEM64(this + 0x18); // indirect jump / switch
        }

        // RVA: 0x21515C8 Offset: 0x21515C8
        public virtual IAsyncResult BeginInvoke(IPurchaser sender, AsyncCallback callback, object object)
        {
            local_8 = 0;
            local_10 = x30;
            local_0 = sender;
            il2cpp_helper_0xB0E914(this);
            return x0;
        }

        // RVA: 0x21515E8 Offset: 0x21515E8
        public virtual void EndInvoke(IAsyncResult result)
        {
            il2cpp_helper_0xB0E918(result); // tail call
            return;
        }
    }
}
