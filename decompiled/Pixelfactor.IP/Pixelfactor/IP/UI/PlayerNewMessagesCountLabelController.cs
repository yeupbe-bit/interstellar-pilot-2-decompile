// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 196
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class PlayerNewMessagesCountLabelController : MonoBehaviour
    {
        // ---- Fields ----
        public TextMeshProUGUI Label; // 0x18
        public bool IncludeParenthesis; // 0x20
        private int lastUnreadMessageCount; // 0x24

        // ---- Methods ----

        // RVA: 0x1F977EC Offset: 0x1F977EC
        private void Awake()
        {
            if (this.Label == 0) {
                x0 = this.Label;
                goto L_1F97814;
            }
            UnityEngine.Behaviour.set_enabled(this.Label, 0);
            Pixelfactor.IP.UI.PlayerNewMessagesCountLabelController.RefreshLabel(this); // tail call
            return;
            L_1F97814:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F979F4 Offset: 0x1F979F4
        private void Update()
        {
            Pixelfactor.IP.UI.PlayerNewMessagesCountLabelController.RefreshLabel(this); // tail call
            return;
        }

        // RVA: 0x1F979F8 Offset: 0x1F979F8
        private void OnDisable()
        {
            this.lastUnreadMessageCount = -1;
            if (this.Label == 0) {
                x0 = this.Label;
                goto L_1F97A20;
            }
            UnityEngine.Behaviour.set_enabled(this.Label, 0); // tail call
            return;
            L_1F97A20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F97818 Offset: 0x1F97818
        private void RefreshLabel()
        {
            if ((*(0x3B0B07F) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F97874;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("({0})" /* string literal */);
            *(0x3B0B07F) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F97874:
            local_c = 0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F97888;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F97888:
            if (*(0x3B067FB) != 0) goto L_1F978A8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F978A8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F978C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F978C4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F978E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            L_1F978E0:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F9793C;
            if (x20 == 0) {
                x0 = t1;
                goto L_1F979F0;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = MEM64(x20 + 0x4B0);
                goto L_1F9790C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = MEM64(x20 + 0x4B0);
            L_1F9790C:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1F9793C;
            if (MEM64(x20 + 0x4B0) == 0) {
                x0 = MEM64(x20 + 0x4B0);
                goto L_1F979F0;
            }
            t3 = Pixelfactor.IP.Engine.GamePlayer.get_UnreadMessageCount(MEM64(x20 + 0x4B0));
            local_c = t3;
            x20 = t3;
            goto L_1F97940;
            L_1F9793C:
            x20 = 0;
            L_1F97940:
            if (x20 == this.lastUnreadMessageCount) goto L_1F979E0;
            if (this.Label == 0) {
                x0 = this.Label;
                goto L_1F979F0;
            }
            UnityEngine.Behaviour.set_enabled(this.Label, (x20 > 0 ? 1 : 0));
            if (x20 < 1) goto L_1F979DC;
            if (this.IncludeParenthesis == 0) {
                x21 = this.Label;
                goto L_1F979B0;
            }
            local_8 = x20;
            il2cpp_helper_0xB0EA88(typeof(int));
            t4 = System.String.Format("({0})" /* string literal */, x0);
            x0 = t4;
            x21 = this.Label;
            goto L_1F979BC;
            L_1F979B0:
            t5 = System.Int32.ToString((sp + 12));
            x0 = t5;
            L_1F979BC:
            if (x21 == 0) {
                x1 = x0;
                goto L_1F979F0;
            }
            t6 = INDIRECT_CALL(MEM64(MEM64(x21) + 0x558))(x21, x0, MEM64(MEM64(x21) + 0x560), x3, x4, x5, x6, x7);
            L_1F979DC:
            this.lastUnreadMessageCount = x20;
            L_1F979E0:
            return;
            L_1F979F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F97A24 Offset: 0x1F97A24
        public void .ctor()
        {
            this.IncludeParenthesis = 1;
            this.lastUnreadMessageCount = -1;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
