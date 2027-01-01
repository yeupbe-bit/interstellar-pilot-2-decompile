// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP
// TypeDefIndex: 53
// ============================================================================
namespace Pixelfactor.IP
{
    public class TimedDeactivator : MonoBehaviour
    {
        // ---- Fields ----
        private float deactivateTime; // 0x18
        public float MaxTime; // 0x1C
        public float MinTime; // 0x20

        // ---- Methods ----

        // RVA: 0x1D6F308 Offset: 0x1D6F308
        private void OnEnable()
        {
            t1 = UnityEngine.Time.get_time();
            t2 = UnityEngine.Random.Range(0, x1);
            this.deactivateTime = (t1 + t2);
            return;
        }

        // RVA: 0x1D6F344 Offset: 0x1D6F344
        private void Update()
        {
            t1 = UnityEngine.Time.get_time();
            if (t1 <= this.deactivateTime) goto L_1D6F380;
            t2 = UnityEngine.Component.get_gameObject(this);
            if (t2 == 0) {
                x0 = t2;
                goto L_1D6F388;
            }
            UnityEngine.GameObject.SetActive(t2, 0); // tail call
            return;
            L_1D6F380:
            return;
            L_1D6F388:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D6F38C Offset: 0x1D6F38C
        public void .ctor()
        {
            this.MaxTime = *(0x2B41780);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
