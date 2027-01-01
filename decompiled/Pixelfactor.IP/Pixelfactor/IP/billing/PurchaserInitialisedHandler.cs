// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.billing
// TypeDefIndex: 2312
// ============================================================================
namespace Pixelfactor.IP.billing
{
    public sealed class PurchaserInitialisedHandler : MulticastDelegate
    {
        // ---- Methods ----

        // RVA: 0x2151364 Offset: 0x2151364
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
                goto L_21513B8;
            }
            if (MEM8(method + 0x52) != 1) goto L_21513C0;
            x8 = 0xa54b28;
            goto L_2151434;
            L_21513B8:
            if (x22 == 0) goto L_21513D4;
            if (object == 0) goto L_2151454;
            L_21513C0:
            MEM64(this + 0x18) = MEM64(this + 0x10);
            MEM64(this + 0x40) = MEM64(this + 0x20);
            goto L_2151438;
            L_21513D4:
            if (MEM8(this + 0x70) == 0) goto L_2151404;
            il2cpp_helper_0xB0EA00(method);
            il2cpp_helper_0xB0EED4(method);
            if ((x0 & 1) == 0) goto L_2151410;
            if ((x0 & 1) == 0) goto L_2151420;
            x8 = 0xa54c20;
            goto L_2151434;
            L_2151404:
            x8 = 0xa54b08;
            goto L_2151434;
            L_2151410:
            if ((x0 & 1) == 0) goto L_215142C;
            x8 = 0xa54b60;
            goto L_2151434;
            L_2151420:
            x8 = 0xa54be4;
            goto L_2151434;
            L_215142C:
            x8 = 0xa54b38;
            L_2151434:
            MEM64(this + 0x18) = x8;
            L_2151438:
            MEM64(this + 0x38) = 0xa54ac0;
            return;
            L_2151454:
            il2cpp_helper_0xB0EBD0(0);
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x215146C Offset: 0x215146C
        public virtual void Invoke(IPurchaser sender)
        {
            goto MEM64(this + 0x18); // indirect jump / switch
        }

        // RVA: 0x2151480 Offset: 0x2151480
        public virtual IAsyncResult BeginInvoke(IPurchaser sender, AsyncCallback callback, object object)
        {
            local_8 = 0;
            local_10 = x30;
            local_0 = sender;
            il2cpp_helper_0xB0E914(this);
            return x0;
        }

        // RVA: 0x21514A0 Offset: 0x21514A0
        public virtual void EndInvoke(IAsyncResult result)
        {
            il2cpp_helper_0xB0E918(result); // tail call
            return;
        }
    }
}
