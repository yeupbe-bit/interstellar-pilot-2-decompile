// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Dialog
// TypeDefIndex: 2104
// ============================================================================
namespace Pixelfactor.IP.Engine.Dialog
{
    public class CompiledDialogEventHandler : IDialogEventHandler
    {
        // ---- Fields ----
        private List<string> <Messages>k__BackingField; // 0x10
        public DialogEvent DialogEvent; // 0x18

        // ---- Methods ----

        // RVA: 0x21180D8 Offset: 0x21180D8
        public List<string> get_Messages()
        {
            return this.<Messages>k__BackingField;
        }

        // RVA: 0x21180E0 Offset: 0x21180E0
        public void set_Messages(List<string> value)
        {
            this.<Messages>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x10), value); // tail call
            return;
        }

        // RVA: 0x21180E8 Offset: 0x21180E8
        public string GetMessage(Nullable<DialogRequestArguments> dialogRequestArguments)
        {
            if ((*(0x3B0BD24) & 1) != 0) {
                x19 = this;
                x20 = &slot(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<string>()));
                goto L_211811C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<string>()));
            *(0x3B0BD24) = 1;
            x20 = &slot(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<string>()));
            L_211811C:
            return Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(this.<Messages>k__BackingField); // tail call
        }

        // RVA: 0x2118130 Offset: 0x2118130
        public void .ctor()
        {
            if ((*(0x3B0BD25) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<string>));
                goto L_2118170;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<string>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<string>));
            *(0x3B0BD25) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<string>));
            L_2118170:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21181B4;
            System.Collections.Generic.List<object>.ctor(x0);
            this.<Messages>k__BackingField = x0;
            IL2CPP_WRITE_BARRIER((this + 0x10), x0);
            System.Object.ctor(this); // tail call
            return;
            L_21181B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
