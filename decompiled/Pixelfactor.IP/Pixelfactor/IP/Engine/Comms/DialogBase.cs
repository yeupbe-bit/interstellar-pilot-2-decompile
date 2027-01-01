// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Comms
// TypeDefIndex: 2212
// ============================================================================
namespace Pixelfactor.IP.Engine.Comms
{
    public class DialogBase : MonoBehaviour, ICommsHandler
    {
        // ---- Fields ----
        public bool AllowDialogToShow; // 0x18
        protected EngineASX engine; // 0x20
        public DialogStage EntryDialogStage; // 0x28
        public Person Owner; // 0x30
        public int UniqueId; // 0x38

        // ---- Methods ----

        // RVA: 0x2135DC8 Offset: 0x2135DC8
        public Unit get_OwnerUnit()
        {
            if ((*(0x3B0BE59) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_2135DFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BE59) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_2135DFC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.Owner;
                goto L_2135E10;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.Owner;
            L_2135E10:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = 0;
                goto L_2135E38;
            }
            if (this.Owner == 0) {
                x0 = 0;
                goto L_2135E44;
            }
            x0 = MEM64(this.Owner + 0x68);
            L_2135E38:
            return x0;
            L_2135E44:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2135E48 Offset: 0x2135E48
        public Faction get_OwnerFaction()
        {
            if ((*(0x3B0BE5A) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_2135E7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BE5A) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_2135E7C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.Owner;
                goto L_2135E90;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.Owner;
            L_2135E90:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = 0;
                goto L_2135EB8;
            }
            if (this.Owner == 0) {
                x0 = 0;
                goto L_2135EC4;
            }
            x0 = MEM64(this.Owner + 0x88);
            L_2135EB8:
            return x0;
            L_2135EC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2135EC8 Offset: 0x2135EC8
        public void Awake()
        {
            if ((*(0x3B0BE5B) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2135EFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0BE5B) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2135EFC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_2135F0C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_2135F0C:
            if (*(0x3B067FB) != 0) goto L_2135F2C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2135F2C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_2135F40;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_2135F40:
            this.engine = MEM64(MEM64(x0 + 0xB8) + 0x10);
            IL2CPP_WRITE_BARRIER((this + 0x20), MEM64(MEM64(x0 + 0xB8) + 0x10)); // tail call
            return;
        }

        // RVA: 0x2135F5C Offset: 0x2135F5C
        public DialogStage[] FindStages(bool includeInactive)
        {
            if ((*(0x3B0BE5C) & 1) != 0) {
                x1 = includeInactive;
                x19 = this;
                x20 = includeInactive;
                x22 = &slot(methodof(UnityEngine.Component.GetComponentsInChildren<DialogStage>()));
                goto L_2135F98;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentsInChildren<DialogStage>()));
            *(0x3B0BE5C) = 1;
            x22 = &slot(methodof(UnityEngine.Component.GetComponentsInChildren<DialogStage>()));
            L_2135F98:
            return UnityEngine.Component.GetComponentsInChildren<object>(this, (includeInactive & 1)); // tail call
        }

        // RVA: 0x2135FB4 Offset: 0x2135FB4
        public Person get_OwnerPilot()
        {
            return this.Owner;
        }

        // RVA: 0x2135FBC Offset: 0x2135FBC
        public bool get_IsEnabled()
        {
            return this.AllowDialogToShow;
        }

        // RVA: 0x2135FC4 Offset: 0x2135FC4
        public void set_IsEnabled(bool value)
        {
            this.AllowDialogToShow = (value & 1);
            return;
        }

        // RVA: 0x2135FD0 Offset: 0x2135FD0
        public ICommsStage GetStage()
        {
            return this.EntryDialogStage;
        }

        // RVA: 0x2135FD8 Offset: 0x2135FD8
        public void Hide()
        {
            return;
        }

        // RVA: 0x2135FDC Offset: 0x2135FDC
        public void Show()
        {
            return;
        }

        // RVA: 0x2135FE0 Offset: 0x2135FE0
        public void AutoNameGameObject()
        {
            if ((*(0x3B0BE5D) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(System.Linq.Enumerable.FirstOrDefault<DialogStage>()));
                x22 = &slot(typeof(UnityEngine.Object));
                x23 = &slot(typeof(string));
                goto L_2136068;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.FirstOrDefault<DialogMessage>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.FirstOrDefault<DialogStage>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string));
            IL2CPP_RUNTIME_CLASS_INIT("Dialog_{0}_{1}" /* string literal */);
            *(0x3B0BE5D) = 1;
            x21 = &slot(methodof(System.Linq.Enumerable.FirstOrDefault<DialogStage>()));
            x22 = &slot(typeof(UnityEngine.Object));
            x23 = &slot(typeof(string));
            L_2136068:
            t1 = Pixelfactor.IP.Engine.Comms.DialogBase.FindStages(this, 1);
            t2 = System.Linq.Enumerable.FirstOrDefault<object>(t1);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(x23) + 0xB8));
                x21 = t2;
                goto L_21360A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(MEM64(MEM64(x23) + 0xB8));
            x21 = t2;
            L_21360A0:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_2136128;
            if (x21 == 0) {
                x0 = t3;
                goto L_2136188;
            }
            t4 = System.Linq.Enumerable.FirstOrDefault<object>(MEM64(x21 + 0x58));
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = t4;
                goto L_21360E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = t4;
            L_21360E4:
            t5 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t5 & 1) == 0) goto L_2136128;
            if (x21 == 0) {
                x0 = t5;
                goto L_2136188;
            }
            if (MEM64(x21 + 0x20) == 0) {
                x0 = t5;
                goto L_2136188;
            }
            if (MEM32(MEM64(x21 + 0x20) + 0x10) < 11) {
                x20 = MEM64(x21 + 0x20);
                goto L_2136128;
            }
            t6 = System.String.Substring(MEM64(x21 + 0x20), 0, 10);
            x20 = t6;
            L_2136128:
            local_c = this.UniqueId;
            il2cpp_helper_0xB0EA88(typeof(int));
            t7 = System.String.Format("Dialog_{0}_{1}" /* string literal */, x0, x20);
            UnityEngine.Object.set_name(this, t7);
            return;
            L_2136188:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x213618C Offset: 0x213618C
        public void Init()
        {
            if ((*(0x3B0BE5E) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21361CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentsInChildren<DialogStage>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0BE5E) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21361CC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_21361DC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_21361DC:
            if (*(0x3B067FB) != 0) goto L_21361FC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21361FC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_2136210;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_2136210:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21362A4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678);
                goto L_21362A4;
            }
            Pixelfactor.IP.Engine.WorldBase.RegisterDialog(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678), this);
            t1 = UnityEngine.Component.get_transform(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_21362A4;
            }
            t2 = UnityEngine.Component.GetComponentsInChildren<object>(t1, 0);
            if (t2 == 0) {
                x0 = t2;
                goto L_21362A4;
            }
            if (MEM32(t2 + 0x18) < 1) goto L_2136298;
            x0 = t2;
            x20 = t2;
            x21 = 0;
            x8 = MEM32(t2 + 0x18);
            L_213626C:
            if (x21 >= x8) goto L_21362A8;
            if (MEM64((x20 + x21) + 0x20) == 0) {
                x0 = MEM64((x20 + x21) + 0x20);
                goto L_21362A4;
            }
            Pixelfactor.IP.Engine.Comms.DialogStage.Init(MEM64((x20 + x21) + 0x20), this);
            if ((x21 + 1) < MEM32(x20 + 0x18)) {
                x21 = (x21 + 1);
                x8 = MEM32(x20 + 0x18);
                goto L_213626C;
            }
            L_2136298:
            return;
            L_21362A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21362A8:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x2136564 Offset: 0x2136564
        public void .ctor()
        {
            this.AllowDialogToShow = 1;
            this.UniqueId = -1;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
