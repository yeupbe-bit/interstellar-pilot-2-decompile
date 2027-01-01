// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 187
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class MissionObjectivesGrid : ScrollList<MissionObjective>
    {
        // ---- Fields ----
        public Color CompletedTextColor; // 0xF8
        public Color DefaultTextColor; // 0x108
        public Color FailedTextColor; // 0x118
        public Mission Mission; // 0x128

        // ---- Methods ----

        // RVA: 0x1F8FF28 Offset: 0x1F8FF28
        protected override bool DetermineIsStale()
        {
            return 0;
        }

        // RVA: 0x1F8FF30 Offset: 0x1F8FF30
        protected override void OnRefreshing()
        {
            if ((*(0x3B0B035) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                x22 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<MissionObjective>.OnRefreshing()));
                goto L_1F8FFAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<MissionObjective>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<MissionObjective, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<MissionObjective>.OnRefreshing()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.MissionObjectivesGrid.<>c.<OnRefreshing>b__5_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.MissionObjectivesGrid.<>c));
            *(0x3B0B035) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            x22 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<MissionObjective>.OnRefreshing()));
            L_1F8FFAC:
            Pixelfactor.IP.UI.ScrollList<object>.OnRefreshing(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.Mission;
                goto L_1F8FFCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.Mission;
            L_1F8FFCC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F900A8;
            if (this.Mission == 0) {
                x0 = t1;
                goto L_1F900B8;
            }
            if (MEM32(typeof(Pixelfactor.IP.UI.MissionObjectivesGrid.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.MissionObjectivesGrid.<>c);
                x20 = MEM64(this.Mission + 0x60);
                x23 = &slot(typeof(Pixelfactor.IP.UI.MissionObjectivesGrid.<>c));
                goto L_1F90008;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.MissionObjectivesGrid.<>c));
            x0 = typeof(Pixelfactor.IP.UI.MissionObjectivesGrid.<>c);
            x20 = MEM64(this.Mission + 0x60);
            x23 = &slot(typeof(Pixelfactor.IP.UI.MissionObjectivesGrid.<>c));
            L_1F90008:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1F90070;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<MissionObjective, bool>));
                goto L_1F9002C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x21 = &slot(typeof(System.Func<MissionObjective, bool>));
            L_1F9002C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F900B8;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.MissionObjectivesGrid.<>c.<OnRefreshing>b__5_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x8), x0);
            x21 = x0;
            L_1F90070:
            t2 = System.Linq.Enumerable.Where<object>(x20, x21);
            goto MEM64(MEM64(this) + 0x1E8); // indirect jump / switch
            L_1F900A8:
            return;
            L_1F900B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F900BC Offset: 0x1F900BC
        public void .ctor()
        {
            if ((*(0x3B0B036) & 1) != 0) {
                x19 = this;
                x20 = (this + 0x108);
                x21 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<MissionObjective>));
                goto L_1F90104;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<MissionObjective>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList<MissionObjective>));
            *(0x3B0B036) = 1;
            x20 = (this + 0x108);
            x21 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<MissionObjective>));
            L_1F90104:
            this.CompletedTextColor = *(0x2B421B0);
            MEM64(x20) = ?;
            MEM64(x20 + 0x8) = *(0x2B42000);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<MissionObjective>..ctor()));
                goto L_1F90138;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<MissionObjective>..ctor()));
            L_1F90138:
            Pixelfactor.IP.UI.ScrollList<object>.ctor(this); // tail call
            return;
        }
    }
}
