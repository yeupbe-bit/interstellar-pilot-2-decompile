// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Test
// TypeDefIndex: 422
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Test
{
    public class ButtonKillSectorHostilesAsPlayer : MonoBehaviour
    {
        // ---- Fields ----
        private Button button; // 0x18

        // ---- Methods ----

        // RVA: 0x219212C Offset: 0x219212C
        private void Awake()
        {
            if ((*(0x3B0C200) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(UnityEngine.Component.GetComponent<Button>()));
                goto L_2192178;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.ButtonKillSectorHostilesAsPlayer.OnClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Button>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0C200) = 1;
            x21 = &slot(methodof(UnityEngine.Component.GetComponent<Button>()));
            L_2192178:
            t1 = UnityEngine.Component.GetComponent<object>(this);
            this.button = t1;
            IL2CPP_WRITE_BARRIER((this + 0x18), t1);
            if (MEM64((this + 0x18)) == 0) goto L_21921F0;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21921F0;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.ButtonKillSectorHostilesAsPlayer.OnClick()));
            if (MEM64(MEM64((this + 0x18)) + 0xF8) == 0) goto L_21921F0;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(MEM64((this + 0x18)) + 0xF8), x0); // tail call
            return;
            L_21921F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21921F4 Offset: 0x21921F4
        public void OnClick()
        {
            if ((*(0x3B0C201) & 1) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2192224;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0C201) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2192224:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_2192234;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_2192234:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_2192254;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_2192254:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_2192268;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_2192268:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21922DC;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM8(x21 + 0x7FB) != 0) {
                x19 = t1;
                goto L_219229C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            x19 = t1;
            L_219229C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21922B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21922B0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21922DC;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            return Pixelfactor.IP.Testing.TestHelper.KillActiveSectorHostiles(x19, t2); // tail call
            L_21922DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21922E0 Offset: 0x21922E0
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
