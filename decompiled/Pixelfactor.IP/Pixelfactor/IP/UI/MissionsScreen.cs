// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 230
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class MissionsScreen : EngineScreen
    {
        // ---- Fields ----
        public MissionsScreenItemList MissionList; // 0xB8

        // ---- Methods ----

        // RVA: 0x20A3524 Offset: 0x20A3524
        protected override void refresh()
        {
            if ((*(0x3B0B90C) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_20A3564;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<Mission>.Refresh()));
            *(0x3B0B90C) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_20A3564:
            Pixelfactor.IP.UI.Screens.ScreenBase.refresh(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.MissionList;
                goto L_20A3584;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.MissionList;
            L_20A3584:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_20A35B8;
            if (this.MissionList == 0) {
                x0 = this.MissionList;
                goto L_20A35C4;
            }
            Pixelfactor.IP.UI.ScrollList<object>.Refresh(this.MissionList); // tail call
            return;
            L_20A35B8:
            return;
            L_20A35C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20A35C8 Offset: 0x20A35C8
        public void .ctor()
        {
            Pixelfactor.IP.UI.EngineScreen.ctor(this); // tail call
            return;
        }
    }
}
