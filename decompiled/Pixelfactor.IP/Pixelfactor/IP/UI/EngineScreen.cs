// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 121
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class EngineScreen : ScreenBase
    {
        // ---- Fields ----
        private EngineASX engine; // 0xA8
        public bool LegacyPauseWhenShown; // 0xB0
        public bool ShowDockHeader; // 0xB1

        // ---- Methods ----

        // RVA: 0x1E6C9C4 Offset: 0x1E6C9C4
        protected override void awake()
        {
            if ((*(0x3B0A451) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E6CA10;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(": \"LegacyPauseWhenShown\" is no longer used. Use PauseWhenShown instead" /* string literal */);
            *(0x3B0A451) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E6CA10:
            Pixelfactor.IP.UI.Screens.ScreenBase.awake(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1E6CA2C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1E6CA2C:
            if (*(0x3B067FB) != 0) goto L_1E6CA4C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1E6CA4C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1E6CA60;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1E6CA60:
            this.engine = MEM64(MEM64(x0 + 0xB8) + 0x10);
            IL2CPP_WRITE_BARRIER((this + 0xA8), MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM8((this + 0xA8) + 0x8) == 0) goto L_1E6CAD4;
            t1 = UnityEngine.Object.get_name(this);
            t2 = System.String.Concat(t1, ": \"LegacyPauseWhenShown\" is no longer used. Use PauseWhenShown instead" /* string literal */);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x19 = t2;
                goto L_1E6CAC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x19 = t2;
            L_1E6CAC0:
            UnityEngine.Debug.LogError(x19); // tail call
            return;
            L_1E6CAD4:
            return;
        }

        // RVA: 0x1E62684 Offset: 0x1E62684
        public EngineASX get_Eng()
        {
            if ((*(0x3B0A452) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1E626C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A452) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1E626C4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = (this + 0xA8);
                x20 = this.engine;
                goto L_1E626D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = (this + 0xA8);
            x20 = this.engine;
            L_1E626D8:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) goto L_1E6274C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E62704;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E62704:
            if (*(0x3B067FB) != 0) goto L_1E62724;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1E62724:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1E62738;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1E62738:
            MEM64(x19) = MEM64(MEM64(x0 + 0xB8) + 0x10);
            IL2CPP_WRITE_BARRIER(x19, MEM64(MEM64(x0 + 0xB8) + 0x10));
            L_1E6274C:
            return MEM64(x19);
        }

        // RVA: 0x1E6CD18 Offset: 0x1E6CD18
        public void set_Eng(EngineASX value)
        {
            this.engine = value;
            IL2CPP_WRITE_BARRIER((this + 0xA8), value); // tail call
            return;
        }

        // RVA: 0x1E6CD20 Offset: 0x1E6CD20
        public DockUI get_DockUI()
        {
            if ((*(0x3B0A453) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1E6CD54;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A453) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1E6CD54:
            t1 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = t1;
                goto L_1E6CD74;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = t1;
            L_1E6CD74:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) {
                x0 = 0;
                goto L_1E6CDA0;
            }
            t3 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_1E6CDAC;
            }
            x0 = MEM64(t3 + 0x438);
            L_1E6CDA0:
            return x0;
            L_1E6CDAC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6CDB0 Offset: 0x1E6CDB0
        public virtual bool ShouldShowDockHeader()
        {
            if ((*(0x3B0A454) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E6CDF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A454) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E6CDF0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1E6CE00;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1E6CE00:
            if (*(0x3B067FB) != 0) goto L_1E6CE20;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1E6CE20:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1E6CE34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1E6CE34:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1E6CE90;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0);
                goto L_1E6CE5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0);
            L_1E6CE5C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1E6CE80;
            x0 = (this.ShowDockHeader != 0 ? 1 : 0);
            goto L_1E6CE84;
            L_1E6CE80:
            x0 = 0;
            L_1E6CE84:
            return x0;
            L_1E6CE90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6CD08 Offset: 0x1E6CD08
        public void .ctor()
        {
            this.ShowDockHeader = 1;
            Pixelfactor.IP.UI.Screens.ScreenBase.ctor(this); // tail call
            return;
        }
    }
}
