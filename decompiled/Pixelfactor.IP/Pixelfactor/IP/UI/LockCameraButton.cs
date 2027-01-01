// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 165
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class LockCameraButton : MonoBehaviour
    {
        // ---- Fields ----
        private HudScreen hud; // 0x18
        private Button button; // 0x20
        public Image CameraModeImage; // 0x28
        public Sprite LockCameraSprite; // 0x30
        public Sprite FixedCameraSprite; // 0x38
        public Sprite FreeCameraSprite; // 0x40

        // ---- Methods ----

        // RVA: 0x1F87474 Offset: 0x1F87474
        public HudScreen get_Hud()
        {
            return this.hud;
        }

        // RVA: 0x1F8747C Offset: 0x1F8747C
        private void Awake()
        {
            if ((*(0x3B0AFE1) & 1) != 0) {
                x19 = this;
                x20 = &slot(methodof(UnityEngine.Component.GetComponent<Button>()));
                x21 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<HudScreen>()));
                goto L_1F874E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Button>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.LockCameraButton.hudButton_Pressed()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<HudScreen>()));
            *(0x3B0AFE1) = 1;
            x20 = &slot(methodof(UnityEngine.Component.GetComponent<Button>()));
            x21 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<HudScreen>()));
            L_1F874E0:
            t1 = UnityEngine.Component.get_gameObject(this);
            t2 = Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<object>(t1);
            this.hud = t2;
            IL2CPP_WRITE_BARRIER((this + 0x18), t2);
            t3 = UnityEngine.Component.GetComponent<object>(this);
            this.button = t3;
            IL2CPP_WRITE_BARRIER((this + 0x20), t3);
            if (MEM64((this + 0x20)) == 0) goto L_1F87580;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1F87580;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.LockCameraButton.hudButton_Pressed()));
            if (MEM64(MEM64((this + 0x20)) + 0xF8) == 0) goto L_1F87580;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(MEM64((this + 0x20)) + 0xF8), x0); // tail call
            return;
            L_1F87580:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F87584 Offset: 0x1F87584
        private void Start()
        {
            Pixelfactor.IP.UI.LockCameraButton.RefreshCameraModeImageSprite(this); // tail call
            return;
        }

        // RVA: 0x1F8758C Offset: 0x1F8758C
        private void Update()
        {
        }

        // RVA: 0x1F87660 Offset: 0x1F87660
        private void OnEnable()
        {
            Pixelfactor.IP.UI.LockCameraButton.RefreshCameraModeImageSprite(this); // tail call
            return;
        }

        // RVA: 0x1F87588 Offset: 0x1F87588
        private void Refresh()
        {
            Pixelfactor.IP.UI.LockCameraButton.RefreshCameraModeImageSprite(this); // tail call
            return;
        }

        // RVA: 0x1F87590 Offset: 0x1F87590
        private void RefreshCameraModeImageSprite()
        {
            if ((*(0x3B0AFE2) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F875C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AFE2) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F875C4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.hud;
                goto L_1F875D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.hud;
            L_1F875D8:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F875F8;
            return;
            L_1F875F8:
            t2 = Pixelfactor.IP.UI.LockCameraButton.GetCameraModeSprite(this);
            if (this.CameraModeImage == 0) {
                x0 = t2;
                goto L_1F8765C;
            }
            UnityEngine.UI.Image.set_sprite(this.CameraModeImage, t2);
            if (this.CameraModeImage == 0) goto L_1F8765C;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = this.CameraModeImage;
                x20 = MEM64(this.CameraModeImage + 0xD0);
                goto L_1F87634;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = this.CameraModeImage;
            x20 = MEM64(this.CameraModeImage + 0xD0);
            L_1F87634:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            UnityEngine.Behaviour.set_enabled(x19, (t3 & 1)); // tail call
            return;
            L_1F8765C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F87664 Offset: 0x1F87664
        private Sprite GetCameraModeSprite()
        {
            if (this.hud == 0) {
                x0 = this;
                goto L_1F876B0;
            }
            if (MEM32(this.hud + 0x1EC) == 2) {
                x8 = MEM32(this.hud + 0x1EC);
                goto L_1F87698;
            }
            if (MEM32(this.hud + 0x1EC) == 1) {
                x8 = MEM32(this.hud + 0x1EC);
                goto L_1F87690;
            }
            if (MEM32(this.hud + 0x1EC) != 0) goto L_1F876A4;
            x8 = (this + 0x38);
            goto L_1F8769C;
            L_1F87690:
            x8 = (this + 0x30);
            goto L_1F8769C;
            L_1F87698:
            x8 = (this + 0x40);
            L_1F8769C:
            x0 = MEM64(x8);
            goto L_1F876A8;
            L_1F876A4:
            x0 = 0;
            L_1F876A8:
            return x0;
            L_1F876B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F876B4 Offset: 0x1F876B4
        private void hudButton_Pressed()
        {
            if (this.hud == 0) {
                x0 = this.hud;
                goto L_1F876EC;
            }
            if (MEM64(this.hud + 0x1EC) > 2) goto L_1F876E4;
            Pixelfactor.IP.UI.Screens.Hud.HudScreen.set_CameraMode(this.hud, MEM32(0x2b42d84[MEM64(this.hud + 0x1EC)])); // tail call
            return;
            L_1F876E4:
            return;
            L_1F876EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F876F0 Offset: 0x1F876F0
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
