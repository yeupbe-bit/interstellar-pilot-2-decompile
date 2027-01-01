// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.billing
// TypeDefIndex: 2311
// ============================================================================
namespace Pixelfactor.IP.billing
{
    public sealed class PurchaseMadeHandler : MulticastDelegate
    {
        // ---- Methods ----

        // RVA: 0x2151210 Offset: 0x2151210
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
                goto L_2151264;
            }
            if (MEM8(method + 0x52) != 2) goto L_21512A0;
            x8 = 0xa54910;
            goto L_21512E4;
            L_2151264:
            if (x22 != 1) goto L_215129C;
            if (MEM8(this + 0x70) == 0) goto L_21512B4;
            il2cpp_helper_0xB0EA00(method);
            il2cpp_helper_0xB0EED4(method);
            if ((x0 & 1) == 0) goto L_21512C0;
            if ((x0 & 1) == 0) goto L_21512D0;
            x8 = 0xa54a2c;
            goto L_21512E4;
            L_215129C:
            if (x21 == 0) goto L_2151304;
            L_21512A0:
            MEM64(this + 0x18) = MEM64(this + 0x10);
            MEM64(this + 0x40) = MEM64(this + 0x20);
            goto L_21512E8;
            L_21512B4:
            x8 = 0xa548ec;
            goto L_21512E4;
            L_21512C0:
            if ((x0 & 1) == 0) goto L_21512DC;
            x8 = 0xa54954;
            goto L_21512E4;
            L_21512D0:
            x8 = 0xa549e0;
            goto L_21512E4;
            L_21512DC:
            x8 = 0xa54924;
            L_21512E4:
            MEM64(this + 0x18) = x8;
            L_21512E8:
            MEM64(this + 0x38) = 0xa54894;
            return;
            L_2151304:
            il2cpp_helper_0xB0EBD0(0);
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x215131C Offset: 0x215131C
        public virtual void Invoke(IPurchaser sender, string productId)
        {
            goto MEM64(this + 0x18); // indirect jump / switch
        }

        // RVA: 0x2151330 Offset: 0x2151330
        public virtual IAsyncResult BeginInvoke(IPurchaser sender, string productId, AsyncCallback callback, object object)
        {
            local_18 = 0;
            local_20 = x30;
            local_8 = sender;
            local_10 = productId;
            il2cpp_helper_0xB0E914(this);
            return x0;
        }

        // RVA: 0x2151358 Offset: 0x2151358
        public virtual void EndInvoke(IAsyncResult result)
        {
            il2cpp_helper_0xB0E918(result); // tail call
            return;
        }
    }
}
