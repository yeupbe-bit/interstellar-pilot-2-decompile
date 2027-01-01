// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.billing
// TypeDefIndex: 2315
// ============================================================================
namespace Pixelfactor.IP.billing
{
    public class PurchaserBridge : MonoBehaviour
    {
        // ---- Fields ----
        private IPurchaser purchaser; // 0x18
        public IPProduct[] Products; // 0x20

        // ---- Methods ----

        // RVA: 0x21517BC Offset: 0x21517BC
        public IPurchaser get_Purchaser()
        {
            return this.purchaser;
        }

        // RVA: 0x21517C4 Offset: 0x21517C4
        public void InitialisePurchaser()
        {
            if ((*(0x3B0BF81) & 1) != 0) {
                x21 = this;
                goto L_21517F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.billing.IPurchaser));
            *(0x3B0BF81) = 1;
            L_21517F4:
            if (this.purchaser == 0) {
                x19 = (this + 0x18);
                goto L_2151810;
            }
            return;
            L_2151810:
            t1 = Pixelfactor.IP.billing.PurchaserBridge.CreatePurchaser(this);
            this.purchaser = t1;
            IL2CPP_WRITE_BARRIER(x19, t1);
            if (this.purchaser == 0) goto L_215190C;
            if (MEM16(MEM64(this.purchaser) + 0x12A) == 0) {
                x1 = typeof(Pixelfactor.IP.billing.IPurchaser);
                x20 = this.purchaser;
                x21 = this.Products;
                x22 = &slot(typeof(Pixelfactor.IP.billing.IPurchaser));
                goto L_215186C;
            }
            x1 = typeof(Pixelfactor.IP.billing.IPurchaser);
            x10 = (MEM64(MEM64(this.purchaser) + 0xB0) + 8);
            x20 = this.purchaser;
            x21 = this.Products;
            x22 = &slot(typeof(Pixelfactor.IP.billing.IPurchaser));
            x8 = MEM64(this.purchaser);
            x9 = MEM16(MEM64(this.purchaser) + 0x12A);
            L_2151854:
            if (MEM64(x10 - 0x8) == x1) goto L_215187C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2151854;
            }
            L_215186C:
            il2cpp_helper_0xB00148(x20);
            goto L_215188C;
            L_215187C:
            x0 = ((x8 + (MEM32(x10) + 3)) + 0x138);
            L_215188C:
            t2 = INDIRECT_CALL(MEM64(x0))(x20, x21, MEM64(x0 + 0x8), x3, x4, x5, x6, x7);
            if (MEM64(x19) == 0) {
                x0 = t2;
                goto L_215190C;
            }
            if (MEM16(MEM64(MEM64(x19)) + 0x12A) == 0) {
                x1 = MEM64(x22);
                x19 = MEM64(x19);
                goto L_21518D4;
            }
            x0 = t2;
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(MEM64(x19)) + 0xB0) + 8);
            x19 = MEM64(x19);
            x8 = MEM64(MEM64(x19));
            x9 = MEM16(MEM64(MEM64(x19)) + 0x12A);
            L_21518BC:
            if (MEM64(x10 - 0x8) == x1) goto L_21518E4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21518BC;
            }
            L_21518D4:
            il2cpp_helper_0xB00148(x19);
            goto L_21518F4;
            L_21518E4:
            x0 = ((x8 + (MEM32(x10) + 13)) + 0x138);
            L_21518F4:
            goto MEM64(x0); // indirect jump / switch
            L_215190C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2151968 Offset: 0x2151968
        public bool AnyProductsUnpurchased()
        {
            if (this.Products == 0) {
                x0 = this;
                goto L_21519D4;
            }
            if (MEM32(this.Products + 0x18) < 1) goto L_21519B8;
            x19 = this.Products;
            x20 = 0;
            x8 = MEM32(this.Products + 0x18);
            L_2151988:
            if (x20 >= x8) goto L_21519D0;
            if (MEM64((x19 + x20) + 0x20) == 0) goto L_21519D4;
            t1 = Pixelfactor.IP.billing.Products.HasProduct(MEM64(MEM64((x19 + x20) + 0x20) + 0x18));
            if ((t1 & 1) == 0) goto L_21519C0;
            if ((x20 + 1) < MEM32(x19 + 0x18)) {
                x0 = t1;
                x20 = (x20 + 1);
                x8 = MEM32(x19 + 0x18);
                goto L_2151988;
            }
            L_21519B8:
            x0 = 0;
            goto L_21519C4;
            L_21519C0:
            x0 = 1;
            L_21519C4:
            return x0;
            L_21519D0:
            il2cpp_helper_0xB0EBC8(x0);
            L_21519D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2151910 Offset: 0x2151910
        public IPurchaser CreatePurchaser()
        {
            if ((*(0x3B0BF82) & 1) != 0) {
                x19 = this;
                goto L_215193C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.AddComponent<UnityPurchaser>()));
            *(0x3B0BF82) = 1;
            L_215193C:
            t1 = UnityEngine.Component.get_gameObject(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_2151964;
            }
            return UnityEngine.GameObject.AddComponent<object>(t1); // tail call
            L_2151964:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21519D8 Offset: 0x21519D8
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
