// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1264
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class DialogEventHandlerLegacy : IDialogEventHandler
    {
        // ---- Fields ----
        public DialogEvent Event; // 0x10
        public List<string> Messages; // 0x18

        // ---- Methods ----

        // RVA: 0x1F703AC Offset: 0x1F703AC
        public string GetMessage(Nullable<DialogRequestArguments> dialogRequestArguments)
        {
            if ((*(0x3B0AEEE) & 1) != 0) {
                x19 = this;
                x20 = &slot(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<string>()));
                goto L_1F703E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<string>()));
            *(0x3B0AEEE) = 1;
            x20 = &slot(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<string>()));
            L_1F703E0:
            return Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(this.Messages); // tail call
        }

        // RVA: 0x1F703F4 Offset: 0x1F703F4
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
