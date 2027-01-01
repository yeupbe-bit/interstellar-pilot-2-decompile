// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Dialog
// TypeDefIndex: 2105
// ============================================================================
namespace Pixelfactor.IP.Engine.Dialog
{
    public class DialogEventHandler : MonoBehaviour, IDialogEventHandler
    {
        // ---- Fields ----
        public DialogEvent Event; // 0x18
        public List<string> Messages; // 0x20

        // ---- Methods ----

        // RVA: 0x21181B8 Offset: 0x21181B8
        public string GetMessage(Nullable<DialogRequestArguments> dialogRequestArguments)
        {
            if ((*(0x3B0BD26) & 1) != 0) {
                x19 = this;
                x20 = &slot(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<string>()));
                goto L_21181EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<string>()));
            *(0x3B0BD26) = 1;
            x20 = &slot(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<string>()));
            L_21181EC:
            return Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(this.Messages); // tail call
        }

        // RVA: 0x2118200 Offset: 0x2118200
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
