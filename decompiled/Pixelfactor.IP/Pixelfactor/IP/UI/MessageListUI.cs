// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 172
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class MessageListUI : ScrollList<PlayerActiveMessage>
    {
        // ---- Fields ----
        public MessagesUI MessagesUI; // 0xF8

        // ---- Methods ----

        // RVA: 0x1F8BCF0 Offset: 0x1F8BCF0
        protected override void OnRefreshing()
        {
            if ((*(0x3B0B008) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<PlayerActiveMessage>.OnRefreshing()));
                goto L_1F8BD30;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PlayerActiveMessage>.Sort()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<PlayerActiveMessage>.OnRefreshing()));
            *(0x3B0B008) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<PlayerActiveMessage>.OnRefreshing()));
            L_1F8BD30:
            Pixelfactor.IP.UI.ScrollList<object>.OnRefreshing(this);
            t1 = Pixelfactor.IP.UI.Screens.PlayerMessagesHelper.GetDisplayableMessages();
            if (this.MessagesUI == 0) {
                x0 = t1;
                goto L_1F8BD88;
            }
            if (t1 == 0) {
                x0 = t1;
                goto L_1F8BD88;
            }
            System.Collections.Generic.List<object>.Sort(t1, MEM64(this.MessagesUI + 0xD0));
            goto MEM64(MEM64(this) + 0x1E8); // indirect jump / switch
            L_1F8BD88:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F8BD8C Offset: 0x1F8BD8C
        public void .ctor()
        {
            if ((*(0x3B0B009) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<PlayerActiveMessage>));
                goto L_1F8BDCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<PlayerActiveMessage>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList<PlayerActiveMessage>));
            *(0x3B0B009) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<PlayerActiveMessage>));
            L_1F8BDCC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<PlayerActiveMessage>..ctor()));
                goto L_1F8BDE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<PlayerActiveMessage>..ctor()));
            L_1F8BDE4:
            Pixelfactor.IP.UI.ScrollList<object>.ctor(this); // tail call
            return;
        }
    }
}
