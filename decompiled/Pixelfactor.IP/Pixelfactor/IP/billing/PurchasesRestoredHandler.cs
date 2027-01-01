// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.billing
// TypeDefIndex: 2314
// ============================================================================
namespace Pixelfactor.IP.billing
{
    public sealed class PurchasesRestoredHandler : MulticastDelegate
    {
        // ---- Methods ----

        // RVA: 0x21515F4 Offset: 0x21515F4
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
                goto L_2151648;
            }
            if (MEM8(method + 0x52) != 2) goto L_2151684;
            x8 = 0xa54f18;
            goto L_21516C8;
            L_2151648:
            if (x22 != 1) goto L_2151680;
            if (MEM8(this + 0x70) == 0) goto L_2151698;
            il2cpp_helper_0xB0EA00(method);
            il2cpp_helper_0xB0EED4(method);
            if ((x0 & 1) == 0) goto L_21516A4;
            if ((x0 & 1) == 0) goto L_21516B4;
            x8 = 0xa55038;
            goto L_21516C8;
            L_2151680:
            if (x21 == 0) goto L_21516E8;
            L_2151684:
            MEM64(this + 0x18) = MEM64(this + 0x10);
            MEM64(this + 0x40) = MEM64(this + 0x20);
            goto L_21516CC;
            L_2151698:
            x8 = 0xa54ef0;
            goto L_21516C8;
            L_21516A4:
            if ((x0 & 1) == 0) goto L_21516C0;
            x8 = 0xa54f60;
            goto L_21516C8;
            L_21516B4:
            x8 = 0xa54fec;
            goto L_21516C8;
            L_21516C0:
            x8 = 0xa54f30;
            L_21516C8:
            MEM64(this + 0x18) = x8;
            L_21516CC:
            MEM64(this + 0x38) = 0xa54e98;
            return;
            L_21516E8:
            il2cpp_helper_0xB0EBD0(0);
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x2151700 Offset: 0x2151700
        public virtual void Invoke(IPurchaser sender, bool result)
        {
            goto MEM64(this + 0x18); // indirect jump / switch
        }

        // RVA: 0x2151718 Offset: 0x2151718
        public virtual IAsyncResult BeginInvoke(IPurchaser sender, bool result, AsyncCallback callback, object object)
        {
            local_2c = (result & 1);
            if ((*(0x3B0BF80) & 1) != 0) {
                x1 = sender;
                x19 = object;
                x2 = result;
                x20 = callback;
                x21 = this;
                x22 = sender;
                x23 = &slot(typeof(bool));
                x3 = callback;
                x4 = object;
                goto L_215176C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(bool));
            *(0x3B0BF80) = 1;
            x23 = &slot(typeof(bool));
            L_215176C:
            local_18 = 0;
            local_8 = sender;
            il2cpp_helper_0xB0EA88(MEM64(x23));
            local_10 = x0;
            il2cpp_helper_0xB0E914(this);
            return x0;
        }

        // RVA: 0x21517B0 Offset: 0x21517B0
        public virtual void EndInvoke(IAsyncResult result)
        {
            il2cpp_helper_0xB0E918(result); // tail call
            return;
        }
    }
}
