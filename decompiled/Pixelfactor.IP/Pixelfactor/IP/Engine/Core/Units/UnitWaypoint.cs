// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Core.Units
// TypeDefIndex: 2194
// ============================================================================
namespace Pixelfactor.IP.Engine.Core.Units
{
    public class UnitWaypoint : MonoBehaviour
    {
        // ---- Fields ----
        private Unit unit; // 0x18
        private PlayerWaypointPath <PlayerWaypointPath>k__BackingField; // 0x20

        // ---- Methods ----

        // RVA: 0x2133218 Offset: 0x2133218
        public void Init()
        {
            if ((*(0x3B0BE39) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(UnityEngine.Component.GetComponent<Unit>()));
                goto L_213324C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Unit>()));
            *(0x3B0BE39) = 1;
            x21 = &slot(methodof(UnityEngine.Component.GetComponent<Unit>()));
            L_213324C:
            t1 = UnityEngine.Component.GetComponent<object>(this);
            this.unit = t1;
            IL2CPP_WRITE_BARRIER((this + 0x18), t1); // tail call
            return;
        }

        // RVA: 0x2133270 Offset: 0x2133270
        public PlayerWaypointPath get_PlayerWaypointPath()
        {
            return this.<PlayerWaypointPath>k__BackingField;
        }

        // RVA: 0x2133278 Offset: 0x2133278
        public void set_PlayerWaypointPath(PlayerWaypointPath value)
        {
            this.<PlayerWaypointPath>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x20), value); // tail call
            return;
        }

        // RVA: 0x2133280 Offset: 0x2133280
        public Unit get_Unit()
        {
            return this.unit;
        }

        // RVA: 0x2133288 Offset: 0x2133288
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
