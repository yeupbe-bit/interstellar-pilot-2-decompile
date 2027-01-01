// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 134
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public static class GestureRecognizerExtensions
    {
        // ---- Methods ----

        // RVA: 0x1E70274 Offset: 0x1E70274
        public static bool IsRightMouseButton(GestureRecognizer gestureRecognizer)
        {
            if ((*(0x3B0A47B) & 1) != 0) {
                x0 = gestureRecognizer;
                x19 = gestureRecognizer;
                goto L_1E702C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.ObjectModel.ReadOnlyCollection<GestureTouch>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.ObjectModel.ReadOnlyCollection<GestureTouch>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(DigitalRubyShared.TapGestureRecognizer));
            *(0x3B0A47B) = 1;
            L_1E702C8:
            if (gestureRecognizer == 0) goto L_1E70304;
            if (MEM8(MEM64(gestureRecognizer) + 0x12C) < MEM8(typeof(DigitalRubyShared.TapGestureRecognizer) + 0x12C)) goto L_1E70304;
            if (MEM64((MEM64(MEM64(gestureRecognizer) + 0xC8) + MEM8(typeof(DigitalRubyShared.TapGestureRecognizer) + 0x12C)) - 0x8) == typeof(DigitalRubyShared.TapGestureRecognizer)) {
                x19 = (MEM64((MEM64(MEM64(gestureRecognizer) + 0xC8) + MEM8(typeof(DigitalRubyShared.TapGestureRecognizer) + 0x12C)) - 0x8) == typeof(DigitalRubyShared.TapGestureRecognizer) ? gestureRecognizer : 0);
                goto L_1E70318;
            }
            L_1E70304:
            x0 = 0;
            L_1E70308:
            return x0;
            L_1E70318:
            if (x19 == 0) goto L_1E70390;
            if (MEM64(x19 + 0x118) == 0) {
                x0 = MEM64(x19 + 0x118);
                goto L_1E70308;
            }
            t1 = System.Collections.ObjectModel.ReadOnlyCollection<GestureTouch>.get_Count(MEM64(x19 + 0x118));
            if (t1 < 1) goto L_1E70304;
            if (MEM64(x19 + 0x118) == 0) {
                x0 = MEM64(x19 + 0x118);
                goto L_1E70390;
            }
            System.Collections.ObjectModel.ReadOnlyCollection<GestureTouch>.get_Item(MEM64(x19 + 0x118), 0);
            if (local_20 == 0) {
                x0 = local_20;
                goto L_1E70308;
            }
            if (MEM64(local_20) != typeof(int)) goto L_1E70304;
            il2cpp_helper_0xB0EA8C(local_20);
            x0 = (MEM32(x0) == 1 ? 1 : 0);
            goto L_1E70308;
            L_1E70390:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
