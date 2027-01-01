// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Test
// TypeDefIndex: 439
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Test
{
    public class GodModeAdvancedOptions : MonoBehaviour
    {
        // ---- Fields ----
        public Toggle UnitUpdateEnabledToggle; // 0x18
        public Toggle NpcUpdateEnabledToggle; // 0x20
        public Toggle NpcPathfindingEnabledToggle; // 0x28
        public Toggle NpcTargettingEnabledToggle; // 0x30
        public Toggle ScanningEnabledToggle; // 0x38
        public Toggle CollisionEnabledToggle; // 0x40
        public Toggle FactionUpdateEnabledToggle; // 0x48
        public Toggle FactionAIUpdateEnabledToggle; // 0x50
        public Toggle FleetUpdateEnabledToggle; // 0x58

        // ---- Methods ----

        // RVA: 0x21965C8 Offset: 0x21965C8
        private void Awake()
        {
            if ((*(0x3B0C22A) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2196690;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.GodModeAdvancedOptions.<>c.<Awake>b__9_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.GodModeAdvancedOptions.<>c.<Awake>b__9_1()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.GodModeAdvancedOptions.<>c.<Awake>b__9_2()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.GodModeAdvancedOptions.<>c.<Awake>b__9_3()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.GodModeAdvancedOptions.<>c.<Awake>b__9_4()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.GodModeAdvancedOptions.<>c.<Awake>b__9_5()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.GodModeAdvancedOptions.<>c.<Awake>b__9_6()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.GodModeAdvancedOptions.<>c.<Awake>b__9_7()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.GodModeAdvancedOptions.<>c.<Awake>b__9_8()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Test.GodModeAdvancedOptions.<>c));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction<bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Events.UnityEvent<bool>.AddListener()));
            *(0x3B0C22A) = 1;
            L_2196690:
            if (this.UnitUpdateEnabledToggle == 0) goto L_2197000;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.Test.GodModeAdvancedOptions.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.Screens.Test.GodModeAdvancedOptions.<>c);
                x20 = MEM64(this.UnitUpdateEnabledToggle + 0x110);
                x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.GodModeAdvancedOptions.<>c));
                goto L_21966B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.Test.GodModeAdvancedOptions.<>c));
            x0 = typeof(Pixelfactor.IP.UI.Screens.Test.GodModeAdvancedOptions.<>c);
            x20 = MEM64(this.UnitUpdateEnabledToggle + 0x110);
            x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.GodModeAdvancedOptions.<>c));
            L_21966B8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                x24 = &slot(typeof(UnityEngine.Events.UnityAction<bool>));
                goto L_2196720;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x24 = &slot(typeof(UnityEngine.Events.UnityAction<bool>));
                goto L_21966DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x24 = &slot(typeof(UnityEngine.Events.UnityAction<bool>));
            L_21966DC:
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_2197000;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Test.GodModeAdvancedOptions.<>c.<Awake>b__9_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x8), x0);
            x21 = x0;
            L_2196720:
            if (x20 == 0) goto L_2197000;
            UnityEngine.Events.UnityEvent<bool>.AddListener(x20, x21);
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = this.UnitUpdateEnabledToggle;
                x25 = &slot(methodof(UnityEngine.Events.UnityEvent<bool>.AddListener()));
                x26 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_2196758;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = this.UnitUpdateEnabledToggle;
            x25 = &slot(methodof(UnityEngine.Events.UnityEvent<bool>.AddListener()));
            x26 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_2196758:
            if (*(0x3B07B16) != 0) {
                x27 = 0x3b07000;
                goto L_2196778;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x27 = 0x3b07000;
            L_2196778:
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x0 = MEM64(x26);
                goto L_219678C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x0 = MEM64(x26);
            L_219678C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2197000;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_2197000;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) == 0) goto L_2197000;
            if (x20 == 0) goto L_2197000;
            UnityEngine.UI.Toggle.set_isOn(x20, MEM8(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) + 0x24));
            if (MEM8(x27 + 0xB16) != 0) {
                x20 = this.NpcUpdateEnabledToggle;
                goto L_21967DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x27 + 0xB16) = 1;
            x20 = this.NpcUpdateEnabledToggle;
            L_21967DC:
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x0 = MEM64(x26);
                goto L_21967F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x0 = MEM64(x26);
            L_21967F0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2197000;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_2197000;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) == 0) goto L_2197000;
            if (x20 == 0) goto L_2197000;
            UnityEngine.UI.Toggle.set_isOn(x20, MEM8(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) + 0x2E));
            if (this.NpcUpdateEnabledToggle == 0) goto L_2197000;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                x20 = MEM64(this.NpcUpdateEnabledToggle + 0x110);
                goto L_2196840;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            x20 = MEM64(this.NpcUpdateEnabledToggle + 0x110);
            L_2196840:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21968A0;
            }
            if (MEM32(x0 + 0xE0) != 0) goto L_219685C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            L_219685C:
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_2197000;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Test.GodModeAdvancedOptions.<>c.<Awake>b__9_1()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x10), x0);
            x21 = x0;
            L_21968A0:
            if (x20 == 0) goto L_2197000;
            UnityEngine.Events.UnityEvent<bool>.AddListener(x20, x21);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x20 = this.NpcPathfindingEnabledToggle;
                goto L_21968C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x20 = this.NpcPathfindingEnabledToggle;
            L_21968C8:
            if (MEM8(x27 + 0xB16) != 0) goto L_21968E4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x27 + 0xB16) = 1;
            L_21968E4:
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x0 = MEM64(x26);
                goto L_21968F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x0 = MEM64(x26);
            L_21968F8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2197000;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_2197000;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) == 0) goto L_2197000;
            if (x20 == 0) goto L_2197000;
            UnityEngine.UI.Toggle.set_isOn(x20, MEM8(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) + 0x2F));
            if (this.NpcPathfindingEnabledToggle == 0) goto L_2197000;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                x20 = MEM64(this.NpcPathfindingEnabledToggle + 0x110);
                goto L_2196948;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            x20 = MEM64(this.NpcPathfindingEnabledToggle + 0x110);
            L_2196948:
            if (MEM64(MEM64(x0 + 0xB8) + 0x18) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x18);
                goto L_21969A8;
            }
            if (MEM32(x0 + 0xE0) != 0) goto L_2196964;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            L_2196964:
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_2197000;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Test.GodModeAdvancedOptions.<>c.<Awake>b__9_2()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x18) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x18), x0);
            x21 = x0;
            L_21969A8:
            if (x20 == 0) goto L_2197000;
            UnityEngine.Events.UnityEvent<bool>.AddListener(x20, x21);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x20 = this.NpcTargettingEnabledToggle;
                goto L_21969D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x20 = this.NpcTargettingEnabledToggle;
            L_21969D0:
            if (MEM8(x27 + 0xB16) != 0) goto L_21969EC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x27 + 0xB16) = 1;
            L_21969EC:
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x0 = MEM64(x26);
                goto L_2196A00;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x0 = MEM64(x26);
            L_2196A00:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2197000;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_2197000;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) == 0) goto L_2197000;
            if (x20 == 0) goto L_2197000;
            UnityEngine.UI.Toggle.set_isOn(x20, MEM8(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) + 0x1B));
            if (this.NpcTargettingEnabledToggle == 0) goto L_2197000;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                x20 = MEM64(this.NpcTargettingEnabledToggle + 0x110);
                goto L_2196A50;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            x20 = MEM64(this.NpcTargettingEnabledToggle + 0x110);
            L_2196A50:
            if (MEM64(MEM64(x0 + 0xB8) + 0x20) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x20);
                goto L_2196AB0;
            }
            if (MEM32(x0 + 0xE0) != 0) goto L_2196A6C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            L_2196A6C:
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_2197000;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Test.GodModeAdvancedOptions.<>c.<Awake>b__9_3()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x20), x0);
            x21 = x0;
            L_2196AB0:
            if (x20 == 0) goto L_2197000;
            UnityEngine.Events.UnityEvent<bool>.AddListener(x20, x21);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x20 = this.ScanningEnabledToggle;
                goto L_2196AD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x20 = this.ScanningEnabledToggle;
            L_2196AD8:
            if (MEM8(x27 + 0xB16) != 0) goto L_2196AF4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x27 + 0xB16) = 1;
            L_2196AF4:
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x0 = MEM64(x26);
                goto L_2196B08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x0 = MEM64(x26);
            L_2196B08:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2197000;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_2197000;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) == 0) goto L_2197000;
            if (x20 == 0) goto L_2197000;
            UnityEngine.UI.Toggle.set_isOn(x20, MEM8(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) + 0x31));
            if (this.ScanningEnabledToggle == 0) goto L_2197000;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                x20 = MEM64(this.ScanningEnabledToggle + 0x110);
                goto L_2196B58;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            x20 = MEM64(this.ScanningEnabledToggle + 0x110);
            L_2196B58:
            if (MEM64(MEM64(x0 + 0xB8) + 0x28) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x28);
                goto L_2196BB8;
            }
            if (MEM32(x0 + 0xE0) != 0) goto L_2196B74;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            L_2196B74:
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_2197000;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Test.GodModeAdvancedOptions.<>c.<Awake>b__9_4()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x28) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x28), x0);
            x21 = x0;
            L_2196BB8:
            if (x20 == 0) goto L_2197000;
            UnityEngine.Events.UnityEvent<bool>.AddListener(x20, x21);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x20 = this.CollisionEnabledToggle;
                goto L_2196BE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x20 = this.CollisionEnabledToggle;
            L_2196BE0:
            if (MEM8(x27 + 0xB16) != 0) goto L_2196BFC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x27 + 0xB16) = 1;
            L_2196BFC:
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x0 = MEM64(x26);
                goto L_2196C10;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x0 = MEM64(x26);
            L_2196C10:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2197000;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_2197000;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) == 0) goto L_2197000;
            if (x20 == 0) goto L_2197000;
            UnityEngine.UI.Toggle.set_isOn(x20, MEM8(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) + 0x32));
            if (this.CollisionEnabledToggle == 0) goto L_2197000;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                x20 = MEM64(this.CollisionEnabledToggle + 0x110);
                goto L_2196C60;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            x20 = MEM64(this.CollisionEnabledToggle + 0x110);
            L_2196C60:
            if (MEM64(MEM64(x0 + 0xB8) + 0x30) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x30);
                goto L_2196CC0;
            }
            if (MEM32(x0 + 0xE0) != 0) goto L_2196C7C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            L_2196C7C:
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_2197000;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Test.GodModeAdvancedOptions.<>c.<Awake>b__9_5()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x30) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x30), x0);
            x21 = x0;
            L_2196CC0:
            if (x20 == 0) goto L_2197000;
            UnityEngine.Events.UnityEvent<bool>.AddListener(x20, x21);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x20 = this.FactionUpdateEnabledToggle;
                goto L_2196CE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x20 = this.FactionUpdateEnabledToggle;
            L_2196CE8:
            if (MEM8(x27 + 0xB16) != 0) goto L_2196D04;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x27 + 0xB16) = 1;
            L_2196D04:
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x0 = MEM64(x26);
                goto L_2196D18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x0 = MEM64(x26);
            L_2196D18:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2197000;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_2197000;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) == 0) goto L_2197000;
            if (x20 == 0) goto L_2197000;
            UnityEngine.UI.Toggle.set_isOn(x20, MEM8(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) + 0x1E));
            if (this.FactionUpdateEnabledToggle == 0) goto L_2197000;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                x20 = MEM64(this.FactionUpdateEnabledToggle + 0x110);
                goto L_2196D68;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            x20 = MEM64(this.FactionUpdateEnabledToggle + 0x110);
            L_2196D68:
            if (MEM64(MEM64(x0 + 0xB8) + 0x38) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x38);
                goto L_2196DC8;
            }
            if (MEM32(x0 + 0xE0) != 0) goto L_2196D84;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            L_2196D84:
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_2197000;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Test.GodModeAdvancedOptions.<>c.<Awake>b__9_6()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x38) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x38), x0);
            x21 = x0;
            L_2196DC8:
            if (x20 == 0) goto L_2197000;
            UnityEngine.Events.UnityEvent<bool>.AddListener(x20, x21);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x20 = this.FactionAIUpdateEnabledToggle;
                goto L_2196DF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x20 = this.FactionAIUpdateEnabledToggle;
            L_2196DF0:
            if (MEM8(x27 + 0xB16) != 0) goto L_2196E0C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x27 + 0xB16) = 1;
            L_2196E0C:
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x0 = MEM64(x26);
                goto L_2196E20;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x0 = MEM64(x26);
            L_2196E20:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2197000;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_2197000;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) == 0) goto L_2197000;
            if (x20 == 0) goto L_2197000;
            UnityEngine.UI.Toggle.set_isOn(x20, MEM8(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) + 0x1D));
            if (this.FactionAIUpdateEnabledToggle == 0) goto L_2197000;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                x20 = MEM64(this.FactionAIUpdateEnabledToggle + 0x110);
                goto L_2196E70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            x20 = MEM64(this.FactionAIUpdateEnabledToggle + 0x110);
            L_2196E70:
            if (MEM64(MEM64(x0 + 0xB8) + 0x40) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x40);
                goto L_2196ED0;
            }
            if (MEM32(x0 + 0xE0) != 0) goto L_2196E8C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            L_2196E8C:
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_2197000;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Test.GodModeAdvancedOptions.<>c.<Awake>b__9_7()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x40) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x40), x0);
            x21 = x0;
            L_2196ED0:
            if (x20 == 0) goto L_2197000;
            UnityEngine.Events.UnityEvent<bool>.AddListener(x20, x21);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x20 = this.FleetUpdateEnabledToggle;
                goto L_2196EF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x20 = this.FleetUpdateEnabledToggle;
            L_2196EF8:
            if (MEM8(x27 + 0xB16) != 0) goto L_2196F14;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x27 + 0xB16) = 1;
            L_2196F14:
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x0 = MEM64(x26);
                goto L_2196F28;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x0 = MEM64(x26);
            L_2196F28:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2197000;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_2197000;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) == 0) goto L_2197000;
            if (x20 == 0) goto L_2197000;
            UnityEngine.UI.Toggle.set_isOn(x20, MEM8(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) + 0x33));
            if (this.FleetUpdateEnabledToggle == 0) goto L_2197000;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                x19 = MEM64(this.FleetUpdateEnabledToggle + 0x110);
                goto L_2196F78;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            x19 = MEM64(this.FleetUpdateEnabledToggle + 0x110);
            L_2196F78:
            if (MEM64(MEM64(x0 + 0xB8) + 0x48) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x48);
                goto L_2196FD8;
            }
            if (MEM32(x0 + 0xE0) != 0) goto L_2196F94;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            L_2196F94:
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_2197000;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Test.GodModeAdvancedOptions.<>c.<Awake>b__9_8()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x48) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x48), x0);
            x20 = x0;
            L_2196FD8:
            if (x19 == 0) goto L_2197000;
            UnityEngine.Events.UnityEvent<bool>.AddListener(x19, x20); // tail call
            return;
            L_2197000:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2197004 Offset: 0x2197004
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
