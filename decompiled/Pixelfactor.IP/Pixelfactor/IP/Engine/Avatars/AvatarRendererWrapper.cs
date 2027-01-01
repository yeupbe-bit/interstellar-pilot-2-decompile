// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Avatars
// TypeDefIndex: 2284
// ============================================================================
namespace Pixelfactor.IP.Engine.Avatars
{
    public class AvatarRendererWrapper : MonoBehaviour
    {
        // ---- Fields ----
        private Person person; // 0x18
        public AvatarRenderer AvatarRenderer; // 0x20

        // ---- Methods ----

        // RVA: 0x214A284 Offset: 0x214A284
        public void SetPerson(Person person)
        {
            if ((*(0x3B0BF33) & 1) != 0) {
                x1 = person;
                x19 = this;
                x20 = person;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_214A2CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BF33) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_214A2CC:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = (this + 0x18);
                x22 = this.person;
                goto L_214A2E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = (this + 0x18);
            x22 = this.person;
            L_214A2E4:
            t1 = UnityEngine.Object.op_Inequality(person, x22);
            if ((t1 & 1) == 0) goto L_214A380;
            MEM64(x21) = person;
            IL2CPP_WRITE_BARRIER(x21, person);
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_214A320;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_214A320:
            if (*(0x3B07B16) != 0) goto L_214A340;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_214A340:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_214A354;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_214A354:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_214A390;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x88) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x88);
                goto L_214A390;
            }
            Pixelfactor.IP.Engine.Core.AvatarController.UpdateAvatarRenderer(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x88), this.AvatarRenderer, this.person); // tail call
            return;
            L_214A380:
            return;
            L_214A390:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x214A394 Offset: 0x214A394
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
