// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Hud.TargetInfo
// TypeDefIndex: 713
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Hud.TargetInfo
{
    public class TargetMissileLockController : MonoBehaviour
    {
        // ---- Fields ----
        public GameObject ToggleObject; // 0x18
        public Unit TargetUnit; // 0x20

        // ---- Methods ----

        // RVA: 0x1E7870C Offset: 0x1E7870C
        private void Update()
        {
            if ((*(0x3B0A4CC) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E78750;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0A4CC) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E78750:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1E78764;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1E78764:
            if (MEM8(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1E78854;
            if (this.ToggleObject == 0) {
                x0 = this.ToggleObject;
                goto L_1E78864;
            }
            t1 = UnityEngine.GameObject.get_gameObject(this.ToggleObject);
            if (this.TargetUnit == 0) {
                x20 = t1;
                goto L_1E78830;
            }
            if (MEM8(this.TargetUnit + 0x30) == 0) {
                x20 = t1;
                goto L_1E78830;
            }
            if (MEM8(this.TargetUnit + 0x18) == 0) {
                x20 = t1;
                goto L_1E78830;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x20 = t1;
                x21 = this.TargetUnit;
                goto L_1E787B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x20 = t1;
            x21 = this.TargetUnit;
            L_1E787B4:
            t2 = Pixelfactor.IP.Engine.UnitExtensions.IsStationOrShip(x21);
            if ((t2 & 1) == 0) goto L_1E78830;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1E787D4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1E787D4:
            if (*(0x3B067FB) != 0) goto L_1E787F4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1E787F4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1E78808;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1E78808:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1E78864;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x6F8) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x6F8);
                goto L_1E78864;
            }
            t3 = Pixelfactor.IP.Engine.MissileLockController.HasMissileLock(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x6F8), this.TargetUnit);
            if (x20 != 0) {
                x0 = t3;
                goto L_1E78838;
            }
            x0 = t3;
            goto L_1E78864;
            L_1E78830:
            if (x20 == 0) {
                x0 = 0;
                goto L_1E78864;
            }
            x0 = 0;
            L_1E78838:
            UnityEngine.GameObject.SetActive(x20, (x0 & 1)); // tail call
            return;
            L_1E78854:
            return;
            L_1E78864:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E78868 Offset: 0x1E78868
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
