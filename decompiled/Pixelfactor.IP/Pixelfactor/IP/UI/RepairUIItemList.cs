// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 202
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class RepairUIItemList : ScrollList<RepairItem>
    {
        // ---- Fields ----
        private RepairUI repairUI; // 0xF8

        // ---- Methods ----

        // RVA: 0x1F998CC Offset: 0x1F998CC
        protected override void awake()
        {
            if ((*(0x3B0B097) & 1) != 0) {
                x19 = this;
                x20 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<RepairUI>()));
                x22 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<RepairItem>.awake()));
                goto L_1F99918;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<RepairItem>.awake()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<RepairUI>()));
            *(0x3B0B097) = 1;
            x20 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<RepairUI>()));
            x22 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<RepairItem>.awake()));
            L_1F99918:
            Pixelfactor.IP.UI.ScrollList<object>.awake(this);
            t1 = UnityEngine.Component.get_gameObject(this);
            t2 = Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<object>(t1);
            this.repairUI = t2;
            IL2CPP_WRITE_BARRIER((this + 0xF8), t2); // tail call
            return;
        }

        // RVA: 0x1F99954 Offset: 0x1F99954
        protected override void OnRefreshing()
        {
            if ((*(0x3B0B098) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(System.Collections.Generic.List<RepairItem>));
                x22 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<RepairItem>.OnRefreshing()));
                goto L_1F999F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<RepairItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<RepairItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentBase>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentBase>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<RepairItem>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.RepairItem));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<RepairItem>.OnRefreshing()));
            *(0x3B0B098) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<RepairItem>));
            x22 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<RepairItem>.OnRefreshing()));
            L_1F999F4:
            Pixelfactor.IP.UI.ScrollList<object>.OnRefreshing(this);
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1F99BD4;
            System.Collections.Generic.List<object>.ctor(x0);
            if (this.repairUI == 0) {
                x20 = x0;
                goto L_1F99BD4;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = x0;
                x21 = MEM64(this.repairUI + 0x118);
                goto L_1F99A44;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = x0;
            x21 = MEM64(this.repairUI + 0x118);
            L_1F99A44:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_1F99BD8;
            if (x21 == 0) {
                x0 = t1;
                goto L_1F99BD4;
            }
            if (MEM64(x21 + 0x90) == 0) {
                x0 = t1;
                goto L_1F99BD4;
            }
            if (MEM32(MEM64(x21 + 0x90) + 0x38) >= 0) {
                x0 = t1;
                x25 = &slot(typeof(Pixelfactor.IP.UI.RepairItem));
                x26 = &slot(methodof(System.Collections.Generic.List<RepairItem>.Add()));
                goto L_1F99AF4;
            }
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.RepairItem));
            if (x0 == 0) goto L_1F99BD4;
            System.Object.ctor(x0);
            MEM32(x20 + 0x1C) = (MEM32(x20 + 0x1C) + 1);
            if (MEM64(x20 + 0x10) == 0) goto L_1F99BD4;
            if (MEM64(x20 + 0x18) >= MEM32(MEM64(x20 + 0x10) + 0x18)) {
                x22 = x0;
                x25 = &slot(typeof(Pixelfactor.IP.UI.RepairItem));
                x26 = &slot(methodof(System.Collections.Generic.List<RepairItem>.Add()));
                x9 = methodof(System.Collections.Generic.List<RepairItem>.Add());
                goto L_1F99ADC;
            }
            MEM32(x20 + 0x18) = (MEM64(x20 + 0x18) + 1);
            MEM64((MEM64(x20 + 0x10) + MEM64(x20 + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(x20 + 0x10) + MEM64(x20 + 0x18)) + 0x20), x0);
            x25 = &slot(typeof(Pixelfactor.IP.UI.RepairItem));
            x26 = &slot(methodof(System.Collections.Generic.List<RepairItem>.Add()));
            goto L_1F99AF4;
            L_1F99ADC:
            System.Collections.Generic.List<object>.AddWithResize(x20, x22);
            L_1F99AF4:
            if (MEM64(x21 + 0x88) == 0) goto L_1F99BD4;
            f8 = ?;
            x22 = 0;
            x27 = &slot(methodof(System.Collections.Generic.List<ComponentBase>.get_Item()));
            x8 = MEM64(x21 + 0x88);
            L_1F99B0C:
            if (MEM64(x8 + 0x190) == 0) {
                x0 = MEM64(x8 + 0x190);
                goto L_1F99BD4;
            }
            if (x22 >= MEM32(MEM64(x8 + 0x190) + 0x18)) goto L_1F99BD8;
            t2 = System.Collections.Generic.List<object>.get_Item(MEM64(x8 + 0x190), x22);
            if (t2 == 0) {
                x0 = t2;
                goto L_1F99BD4;
            }
            t3 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_HealthNormalized(t2);
            if (t3 >= 0) goto L_1F99BC8;
            il2cpp_helper_0xB0EBB0(MEM64(x25));
            if (x0 == 0) goto L_1F99BD4;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = t2;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t2);
            MEM32(x20 + 0x1C) = (MEM32(x20 + 0x1C) + 1);
            if (MEM64(x20 + 0x10) == 0) goto L_1F99BD4;
            if (MEM64(x20 + 0x18) >= MEM32(MEM64(x20 + 0x10) + 0x18)) {
                x23 = x0;
                x9 = MEM64(x26);
                goto L_1F99BB0;
            }
            MEM32(x20 + 0x18) = (MEM64(x20 + 0x18) + 1);
            MEM64((MEM64(x20 + 0x10) + MEM64(x20 + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(x20 + 0x10) + MEM64(x20 + 0x18)) + 0x20), x0);
            goto L_1F99BC8;
            L_1F99BB0:
            System.Collections.Generic.List<object>.AddWithResize(x20, x23);
            L_1F99BC8:
            if (MEM64(x21 + 0x88) != 0) {
                x22 = (x22 + 1);
                x8 = MEM64(x21 + 0x88);
                goto L_1F99B0C;
            }
            L_1F99BD4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F99BD8:
            goto MEM64(MEM64(this) + 0x1E8); // indirect jump / switch
        }

        // RVA: 0x1F99C04 Offset: 0x1F99C04
        public void .ctor()
        {
            if ((*(0x3B0B099) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<RepairItem>));
                goto L_1F99C44;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<RepairItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList<RepairItem>));
            *(0x3B0B099) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<RepairItem>));
            L_1F99C44:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<RepairItem>..ctor()));
                goto L_1F99C5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<RepairItem>..ctor()));
            L_1F99C5C:
            Pixelfactor.IP.UI.ScrollList<object>.ctor(this); // tail call
            return;
        }
    }
}
