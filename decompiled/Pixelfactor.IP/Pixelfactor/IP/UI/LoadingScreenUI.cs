// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 163
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class LoadingScreenUI : MonoBehaviour
    {
        // ---- Fields ----
        private bool isDestroying; // 0x18
        public LoadingWidgetUI LoadingWidget; // 0x20
        private static LoadingScreenUI instance; // 0x0

        // ---- Methods ----

        // RVA: 0x1F86EF8 Offset: 0x1F86EF8
        public static LoadingScreenUI get_Instance()
        {
            if ((*(0x3B0AFDC) & 1) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.UI.LoadingScreenUI));
                goto L_1F86F28;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.LoadingScreenUI));
            *(0x3B0AFDC) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.UI.LoadingScreenUI));
            L_1F86F28:
            return MEM64(MEM64(MEM64(x20) + 0xB8));
        }

        // RVA: 0x1F86F40 Offset: 0x1F86F40
        private void Awake()
        {
            if ((*(0x3B0AFDD) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.UI.LoadingScreenUI));
                goto L_1F86F74;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.LoadingScreenUI));
            *(0x3B0AFDD) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.UI.LoadingScreenUI));
            L_1F86F74:
            MEM64(MEM64(MEM64(x20) + 0xB8)) = this;
            IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), this); // tail call
            return;
        }

        // RVA: 0x1F86F98 Offset: 0x1F86F98
        private void OnDestroy()
        {
            if ((*(0x3B0AFDE) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                x21 = &slot(typeof(Pixelfactor.IP.UI.LoadingScreenUI));
                goto L_1F86FE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.LoadingScreenUI));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AFDE) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            x21 = &slot(typeof(Pixelfactor.IP.UI.LoadingScreenUI));
            L_1F86FE4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(x21) + 0xB8));
                goto L_1F87000;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = MEM64(MEM64(MEM64(x21) + 0xB8));
            L_1F87000:
            t1 = UnityEngine.Object.op_Equality(x20, this);
            if ((t1 & 1) == 0) goto L_1F8703C;
            MEM64(MEM64(MEM64(x21) + 0xB8)) = 0;
            IL2CPP_WRITE_BARRIER(MEM64(MEM64(x21) + 0xB8), 0); // tail call
            return;
            L_1F8703C:
            return;
        }

        // RVA: 0x1F8704C Offset: 0x1F8704C
        private void Start()
        {
            if ((*(0x3B0AFDF) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F87090;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AFDF) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F87090:
            UnityEngine.Time.set_timeScale(0);
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F870AC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F870AC:
            if (*(0x3B07B16) != 0) {
                x22 = 0x3b07000;
                goto L_1F870CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x22 = 0x3b07000;
            L_1F870CC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F870E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F870E8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1F87104;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
            L_1F87104:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F87194;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F87128;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F87128:
            if (MEM8(x22 + 0xB16) != 0) goto L_1F87144;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            L_1F87144:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F87158;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F87158:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F871A4;
            t2 = UnityEngine.Component.get_gameObject(this);
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x158) == 0) {
                x0 = t2;
                goto L_1F871A4;
            }
            Pixelfactor.IP.UI.ScreenScaler.ScaleScreen(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x158), t2); // tail call
            return;
            L_1F87194:
            return;
            L_1F871A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F871A8 Offset: 0x1F871A8
        private void Update()
        {
            if ((*(0x3B0AFE0) & 1) != 0) {
                x19 = this;
                goto L_1F871F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AFE0) = 1;
            L_1F871F4:
            if (this.isDestroying == 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F87258;
            }
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F87204:
            if (this.LoadingWidget == 0) {
                x0 = this.LoadingWidget;
                goto L_1F873B0;
            }
            t1 = UnityEngine.Component.get_gameObject(this.LoadingWidget);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = t1;
                goto L_1F8722C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = t1;
            L_1F8722C:
            t2 = Pixelfactor.IP.Engine.EngineASX.get_IsLoading();
            if (x19 == 0) {
                x0 = t2;
                goto L_1F873B0;
            }
            UnityEngine.GameObject.SetActive(x19, (t2 & 1)); // tail call
            return;
            L_1F87258:
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x23 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F87270;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x23 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F87270:
            if (*(0x3B07B16) != 0) {
                x24 = 0x3b07000;
                goto L_1F87290;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x24 = 0x3b07000;
            L_1F87290:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1F872A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1F872A4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F873B0;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x378);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F872CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x378);
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F872CC:
            t3 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t3 & 1) == 0) goto L_1F8733C;
            L_1F872E0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F872F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F872F4:
            if (MEM8(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F87204;
            MEM8(x19 + 0x18) = 1;
            t4 = UnityEngine.Component.get_gameObject(x19);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t4;
                goto L_1F8732C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t4;
            L_1F8732C:
            UnityEngine.Object.Destroy(x20);
            goto L_1F87204;
            L_1F8733C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1F8734C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1F8734C:
            if (MEM8(x24 + 0xB16) != 0) goto L_1F87368;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x24 + 0xB16) = 1;
            L_1F87368:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1F8737C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1F8737C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F873B0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x378) == 0) goto L_1F873B0;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x378) + 0x18) != 0) goto L_1F87204;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x378) + 0x30) == 0) goto L_1F872E0;
            t5 = UnityEngine.AsyncOperation.get_isDone(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x378) + 0x30));
            if ((t5 & 1) == 0) goto L_1F87204;
            goto L_1F872E0;
            L_1F873B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F873F0 Offset: 0x1F873F0
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
