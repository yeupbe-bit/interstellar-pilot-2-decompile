// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1266
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class DialogProfile : MonoBehaviour, IUnique
    {
        // ---- Fields ----
        public List<DialogEventHandlerLegacy> LegacyEventHandlers; // 0x18
        private Dictionary<int, CompiledDialogEventHandler> handlerMap; // 0x20
        private int uniqueId; // 0x28

        // ---- Methods ----

        // RVA: 0x1F70410 Offset: 0x1F70410
        public int get_UniqueId()
        {
            return this.uniqueId;
        }

        // RVA: 0x1F70418 Offset: 0x1F70418
        public void set_UniqueId(int value)
        {
            this.uniqueId = value;
            return;
        }

        // RVA: 0x1F70420 Offset: 0x1F70420
        public void Init()
        {
            if ((*(0x3B0AEEF) & 1) != 0) {
                x19 = this;
                goto L_1F70484;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentsInChildren<DialogEventHandler>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<DialogEventHandlerLegacy>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<string>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<DialogEventHandlerLegacy>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AEEF) = 1;
            L_1F70484:
            if (this.LegacyEventHandlers == 0) {
                x0 = this.LegacyEventHandlers;
                goto L_1F70588;
            }
            x0 = this.LegacyEventHandlers;
            x20 = 0;
            x23 = &slot(methodof(System.Collections.Generic.List<DialogEventHandlerLegacy>.get_Item()));
            x24 = &slot(methodof(UnityEngine.Component.GetComponentsInChildren<DialogEventHandler>()));
            x25 = &slot(typeof(UnityEngine.Object));
            L_1F704A8:
            if (x20 >= MEM32(x0 + 0x18)) goto L_1F70520;
            t1 = System.Collections.Generic.List<object>.get_Item(x0, x20);
            if (t1 == 0) goto L_1F70510;
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = t1;
                x22 = MEM64(t1 + 0x10);
                goto L_1F704DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = t1;
            x22 = MEM64(t1 + 0x10);
            L_1F704DC:
            t2 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t2 & 1) == 0) goto L_1F70510;
            if (MEM64(x21 + 0x18) == 0) {
                x0 = t2;
                x2 = MEM64(x21 + 0x18);
                goto L_1F70588;
            }
            if (MEM32(MEM64(x21 + 0x18) + 0x18) < 1) {
                x2 = MEM64(x21 + 0x18);
                goto L_1F70510;
            }
            Pixelfactor.IP.Engine.DialogProfile.AddMessages(this, MEM64(x21 + 0x10), MEM64(x21 + 0x18));
            L_1F70510:
            if (this.LegacyEventHandlers != 0) {
                x0 = this.LegacyEventHandlers;
                x20 = (x20 + 1);
                goto L_1F704A8;
            }
            x0 = this.LegacyEventHandlers;
            goto L_1F70588;
            L_1F70520:
            t3 = UnityEngine.Component.GetComponentsInChildren<object>(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F70588;
            }
            if (MEM32(t3 + 0x18) < 1) goto L_1F70574;
            x0 = t3;
            x20 = t3;
            x21 = 0;
            x8 = MEM32(t3 + 0x18);
            L_1F70544:
            if (x21 >= x8) goto L_1F7058C;
            if (MEM64((x20 + x21) + 0x20) == 0) goto L_1F70588;
            Pixelfactor.IP.Engine.DialogProfile.AddMessages(this, MEM64(MEM64((x20 + x21) + 0x20) + 0x18), MEM64(MEM64((x20 + x21) + 0x20) + 0x20));
            if ((x21 + 1) < MEM32(x20 + 0x18)) {
                x21 = (x21 + 1);
                x8 = MEM32(x20 + 0x18);
                goto L_1F70544;
            }
            L_1F70574:
            return;
            L_1F70588:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F7058C:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x1F70590 Offset: 0x1F70590
        public void AddMessages(DialogEvent dialogEvent, IEnumerable<string> messages)
        {
            if ((*(0x3B0AEF0) & 1) != 0) {
                x0 = this;
                x1 = dialogEvent;
                x19 = messages;
                x2 = messages;
                x20 = dialogEvent;
                x21 = this;
                goto L_1F705F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Dialog.CompiledDialogEventHandler));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, CompiledDialogEventHandler>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, CompiledDialogEventHandler>.set_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<string>.AddRange()));
            *(0x3B0AEF0) = 1;
            L_1F705F0:
            local_8 = 0;
            if (dialogEvent == 0) goto L_1F706B0;
            if (this.handlerMap == 0) {
                x0 = this.handlerMap;
                goto L_1F706B0;
            }
            t1 = System.Collections.Generic.Dictionary<int, object>.TryGetValue(this.handlerMap, MEM32(dialogEvent + 0x20), (sp + 8));
            if ((t1 & 1) != 0) {
                x0 = t1;
                goto L_1F70678;
            }
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.Dialog.CompiledDialogEventHandler));
            if (x0 == 0) goto L_1F706B0;
            Pixelfactor.IP.Engine.Dialog.CompiledDialogEventHandler.ctor(x0);
            if (this.handlerMap == 0) goto L_1F706B0;
            System.Collections.Generic.Dictionary<int, object>.set_Item(this.handlerMap, MEM32(dialogEvent + 0x20), x0);
            local_8 = x0;
            MEM64(x0 + 0x18) = dialogEvent;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), dialogEvent);
            L_1F70678:
            if (x0 == 0) goto L_1F706B0;
            if (MEM64(x0 + 0x10) == 0) {
                x0 = MEM64(x0 + 0x10);
                goto L_1F706B0;
            }
            System.Collections.Generic.List<object>.AddRange(MEM64(x0 + 0x10), messages);
            return;
            L_1F706B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F706B4 Offset: 0x1F706B4
        public CompiledDialogEventHandler GetDialogEventHandler(DialogEvent dialogEvent)
        {
            if ((*(0x3B0AEF1) & 1) != 0) {
                x1 = dialogEvent;
                x19 = dialogEvent;
                x20 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F70714;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, CompiledDialogEventHandler>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Dialog event is null" /* string literal */);
            *(0x3B0AEF1) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F70714:
            local_8 = 0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F70728;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F70728:
            t1 = UnityEngine.Object.op_Equality(dialogEvent, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1F70770;
            }
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x19 = &slot("Dialog event is null" /* string literal */);
                goto L_1F7075C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x19 = &slot("Dialog event is null" /* string literal */);
            L_1F7075C:
            UnityEngine.Debug.LogError(MEM64(x19));
            x0 = 0;
            goto L_1F707A0;
            L_1F70770:
            if (x19 == 0) goto L_1F707B0;
            if (this.handlerMap == 0) {
                x0 = this.handlerMap;
                goto L_1F707B0;
            }
            t2 = System.Collections.Generic.Dictionary<int, object>.TryGetValue(this.handlerMap, MEM32(x19 + 0x20), (sp + 8));
            x0 = ((t2 & 1) != 0 ? 0 : 0);
            L_1F707A0:
            return x0;
            L_1F707B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F707B4 Offset: 0x1F707B4
        public void .ctor()
        {
            if ((*(0x3B0AEF2) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<DialogEventHandlerLegacy>));
                goto L_1F7080C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, CompiledDialogEventHandler>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<int, CompiledDialogEventHandler>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<DialogEventHandlerLegacy>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<DialogEventHandlerLegacy>));
            *(0x3B0AEF2) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<DialogEventHandlerLegacy>));
            L_1F7080C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F70888;
            System.Collections.Generic.List<object>.ctor(x0);
            this.LegacyEventHandlers = x0;
            IL2CPP_WRITE_BARRIER((this + 0x18), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, CompiledDialogEventHandler>));
            if (x0 == 0) goto L_1F70888;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0);
            this.handlerMap = x0;
            IL2CPP_WRITE_BARRIER((this + 0x20), x0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_1F70888:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
