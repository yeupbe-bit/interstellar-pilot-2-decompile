// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.UnitInfo
// TypeDefIndex: 398
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.UnitInfo
{
    public class HangarBayItem : ScrollListItem<UnitHangarBay>
    {
        // ---- Fields ----
        public Text TitleLabel; // 0x38

        // ---- Methods ----

        // RVA: 0x2187C2C Offset: 0x2187C2C
        public override void Refresh()
        {
            if ((*(0x3B0C197) & 1) != 0) {
                x19 = &slot(typeof(System.Type));
                x20 = this;
                x21 = &slot(typevar(Pixelfactor.IP.ShipHullType));
                x23 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<UnitHangarBay>.Refresh()));
                goto L_2187CB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Enum));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<UnitHangarBay>.Refresh()));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.ShipHullType));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.ShipHullType));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Type));
            IL2CPP_RUNTIME_CLASS_INIT("Hangar Bay - " /* string literal */);
            *(0x3B0C197) = 1;
            x19 = &slot(typeof(System.Type));
            x21 = &slot(typevar(Pixelfactor.IP.ShipHullType));
            x23 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<UnitHangarBay>.Refresh()));
            L_2187CB4:
            Pixelfactor.IP.UI.ScrollListItem<object>.Refresh(this);
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x19 = this.TitleLabel;
                x21 = MEM64(x21);
                goto L_2187CD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x19 = this.TitleLabel;
            x21 = MEM64(x21);
            L_2187CD8:
            t1 = System.Type.GetTypeFromHandle(x21);
            if (MEM64(this + 0x18) == 0) {
                x0 = t1;
                goto L_2187D88;
            }
            local_c = MEM32(MEM64(this + 0x18) + 0x1C);
            il2cpp_helper_0xB0EA88(typeof(Pixelfactor.IP.ShipHullType));
            if (MEM32(typeof(System.Enum) + 0xE0) != 0) {
                x20 = t1;
                x21 = x0;
                x22 = &slot("Hangar Bay - " /* string literal */);
                goto L_2187D34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Enum));
            x20 = t1;
            x21 = x0;
            x22 = &slot("Hangar Bay - " /* string literal */);
            L_2187D34:
            t2 = System.Enum.GetName(x20, x21);
            t3 = System.String.Concat(MEM64(x22), t2);
            if (x19 == 0) {
                x0 = t3;
                goto L_2187D88;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(x19) + 0x5E8))(x19, t3, MEM64(MEM64(x19) + 0x5F0), x3, x4, x5, x6, x7);
            return;
            L_2187D88:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2187D8C Offset: 0x2187D8C
        public void .ctor()
        {
            if ((*(0x3B0C198) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<UnitHangarBay>..ctor()));
                goto L_2187DC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<UnitHangarBay>..ctor()));
            *(0x3B0C198) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<UnitHangarBay>..ctor()));
            L_2187DC0:
            Pixelfactor.IP.UI.ScrollListItem<object>.ctor(this); // tail call
            return;
        }
    }
}
