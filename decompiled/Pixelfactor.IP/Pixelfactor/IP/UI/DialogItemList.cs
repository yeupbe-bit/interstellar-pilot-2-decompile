// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 107
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class DialogItemList : ScrollList<ICommsStageOption>
    {
        // ---- Fields ----
        public DialogController DialogController; // 0xF8
        public Color ReadTextColor; // 0x100
        public Color UnreadTextColor; // 0x110

        // ---- Methods ----

        // RVA: 0x1E674BC Offset: 0x1E674BC
        public void .ctor()
        {
            if ((*(0x3B0A40D) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<ICommsStageOption>));
                goto L_1E674FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<ICommsStageOption>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList<ICommsStageOption>));
            *(0x3B0A40D) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<ICommsStageOption>));
            L_1E674FC:
            this.ReadTextColor = *(0x2B42000);
            MEM64(this + 0x108) = ?;
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<ICommsStageOption>..ctor()));
                goto L_1E67524;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<ICommsStageOption>..ctor()));
            L_1E67524:
            Pixelfactor.IP.UI.ScrollList<object>.ctor(this); // tail call
            return;
        }
    }
}
