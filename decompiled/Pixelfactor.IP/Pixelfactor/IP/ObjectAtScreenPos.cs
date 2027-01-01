// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP
// TypeDefIndex: 32
// ============================================================================
namespace Pixelfactor.IP
{
    public class ObjectAtScreenPos : MonoBehaviour
    {
        // ---- Fields ----
        public ObjectAtScreenPos.CoorindateMode Coordinates; // 0x18
        public Vector3 ScreenPos; // 0x1C

        // ---- Methods ----

        // RVA: 0x1D6B610 Offset: 0x1D6B610
        private void Update()
        {
            if ((*(0x3B09CD5) & 1) != 0) {
                x20 = this;
                goto L_1D6B648;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B09CD5) = 1;
            L_1D6B648:
            if (this.Coordinates == 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1D6B6E8;
            }
            if (this.Coordinates != 1) goto L_1D6B7CC;
            t1 = UnityEngine.Component.get_gameObject(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1D6B7E4;
            }
            t2 = UnityEngine.GameObject.get_transform(t1);
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x19 = t2;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1D6B690;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x19 = t2;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1D6B690:
            if (*(0x3B07B16) != 0) goto L_1D6B6B0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1D6B6B0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1D6B6C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1D6B6C4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1D6B7E4;
            t3 = Pixelfactor.IP.ObjectAtScreenPos.GetPos(this);
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0) == 0) {
                x0 = t3;
                goto L_1D6B7E4;
            }
            x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0);
            goto L_1D6B7A0;
            L_1D6B6E8:
            t4 = UnityEngine.Component.get_gameObject(this);
            if (t4 == 0) {
                x0 = t4;
                goto L_1D6B7E4;
            }
            t5 = UnityEngine.GameObject.get_transform(t4);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = t5;
                goto L_1D6B718;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = t5;
            L_1D6B718:
            if (*(0x3B07B16) != 0) goto L_1D6B738;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1D6B738:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1D6B74C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1D6B74C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1D6B7E4;
            Pixelfactor.IP.ObjectAtScreenPos.GetPos(this);
            t6 = UnityEngine.Screen.get_width();
            t7 = UnityEngine.Screen.get_height();
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0) == 0) {
                x0 = t7;
                goto L_1D6B7E4;
            }
            x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0);
            L_1D6B7A0:
            t8 = UnityEngine.Camera.ScreenToWorldPoint(x0, 0);
            if (x19 == 0) {
                x0 = t8;
                goto L_1D6B7E4;
            }
            UnityEngine.Transform.set_position(x19, 0); // tail call
            return;
            L_1D6B7CC:
            return;
            L_1D6B7E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D6B7E8 Offset: 0x1D6B7E8
        private Vector3 GetPos()
        {
            if (this.Coordinates == 1) {
                f10 = this.ScreenPos;
                f8 = MEM32(this + 0x24);
                f9 = MEM32(this + 0x20);
                goto L_1D6B814;
            }
            if (this.Coordinates != 0) {
                f10 = this.ScreenPos;
                f8 = MEM32(this + 0x24);
                f9 = MEM32(this + 0x20);
                x0 = this;
                goto L_1D6B824;
            }
            f0 = ?;
            f10 = this.ScreenPos;
            f8 = MEM32(this + 0x24);
            f9 = MEM32(this + 0x20);
            goto L_1D6B820;
            L_1D6B814:
            t1 = UnityEngine.Screen.get_height();
            f0 = (float)(t1);
            x0 = t1;
            L_1D6B820:
            f9 = (f0 - f9);
            L_1D6B824:
            return x0;
        }

        // RVA: 0x1D6B840 Offset: 0x1D6B840
        public void .ctor()
        {
            this.Coordinates = 1;
            if (*(0x3B0666F) != 0) {
                x19 = this;
                goto L_1D6B870;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            L_1D6B870:
            this.ScreenPos = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            MEM32(this + 0x24) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
