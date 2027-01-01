// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 200
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class RepairItem
    {
        // ---- Fields ----
        public ComponentBase Component; // 0x10

        // ---- Methods ----

        // RVA: 0x1F97F80 Offset: 0x1F97F80
        public override string ToString()
        {
            if ((*(0x3B0B082) & 1) != 0) {
                x19 = this;
                x20 = &slot("RepairItem. Component: " /* string literal */);
                goto L_1F97FB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT("RepairItem. Component: " /* string literal */);
            *(0x3B0B082) = 1;
            x20 = &slot("RepairItem. Component: " /* string literal */);
            L_1F97FB4:
            if (this.Component == 0) {
                x19 = MEM64(x20);
                goto L_1F97FD4;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this.Component) + 0x168))(this.Component, MEM64(MEM64(this.Component) + 0x170), x2, x3, x4, x5, x6, x7);
            x19 = MEM64(x20);
            goto L_1F97FD8;
            L_1F97FD4:
            L_1F97FD8:
            return System.String.Concat(x19, 0); // tail call
        }

        // RVA: 0x1F97FEC Offset: 0x1F97FEC
        public override bool Equals(object obj)
        {
            if ((*(0x3B0B083) & 1) != 0) {
                x0 = this;
                x1 = obj;
                x19 = this;
                x20 = obj;
                goto L_1F98028;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.RepairItem));
            *(0x3B0B083) = 1;
            L_1F98028:
            if (obj == 0) goto L_1F98064;
            if (MEM8(MEM64(obj) + 0x12C) < MEM8(typeof(Pixelfactor.IP.UI.RepairItem) + 0x12C)) goto L_1F98064;
            if (MEM64((MEM64(MEM64(obj) + 0xC8) + MEM8(typeof(Pixelfactor.IP.UI.RepairItem) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.UI.RepairItem)) {
                x8 = (MEM64((MEM64(MEM64(obj) + 0xC8) + MEM8(typeof(Pixelfactor.IP.UI.RepairItem) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.UI.RepairItem) ? obj : 0);
                goto L_1F98074;
            }
            L_1F98064:
            return 0;
            L_1F98074:
            if (x8 == 0) goto L_1F980B0;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = this.Component;
                x20 = MEM64(x8 + 0x10);
                goto L_1F98098;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = this.Component;
            x20 = MEM64(x8 + 0x10);
            L_1F98098:
            return UnityEngine.Object.op_Equality(x20, x19); // tail call
            L_1F980B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F980B4 Offset: 0x1F980B4
        public override int GetHashCode()
        {
            if ((*(0x3B0B084) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F980E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B084) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F980E8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.Component;
                goto L_1F980FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.Component;
            L_1F980FC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F9812C;
            if (this.Component == 0) {
                x0 = this.Component;
                goto L_1F98140;
            }
            goto MEM64(MEM64(this.Component) + 0x158); // indirect jump / switch
            L_1F9812C:
            return System.Object.GetHashCode(this); // tail call
            L_1F98140:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F98144 Offset: 0x1F98144
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
