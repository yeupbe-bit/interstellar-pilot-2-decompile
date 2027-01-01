// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 250
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public static class SelectableExtensions
    {
        // ---- Methods ----

        // RVA: 0x20AA1B8 Offset: 0x20AA1B8
        public static void SetTextColor(Selectable selectable, Color color)
        {
            if ((*(0x3B0B953) & 1) != 0) {
                f10 = f1;
                f11 = f0;
                f8 = f3;
                f9 = f2;
                x0 = selectable;
                x1 = color;
                x19 = selectable;
                goto L_20AA208;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentInChildren<TextMeshProUGUI>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B953) = 1;
            f10 = f1;
            f11 = f0;
            f8 = f3;
            f9 = f2;
            L_20AA208:
            if (selectable == 0) goto L_20AA2A0;
            t1 = UnityEngine.Component.GetComponentInChildren<object>(selectable);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t1;
                goto L_20AA240;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t1;
            L_20AA240:
            t2 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t2 & 1) == 0) goto L_20AA28C;
            if (x19 == 0) {
                x0 = t2;
                goto L_20AA2A0;
            }
            goto MEM64(MEM64(x19) + 0x2A8); // indirect jump / switch
            L_20AA28C:
            return;
            L_20AA2A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20AA2A4 Offset: 0x20AA2A4
        public static void SetTextColorFromActiveState(Selectable selectable, bool active)
        {
            if ((*(0x3B0B954) & 1) != 0) {
                x0 = selectable;
                x1 = active;
                x19 = selectable;
                x20 = active;
                goto L_20AA2F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentInChildren<TextMeshProUGUI>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B954) = 1;
            L_20AA2F0:
            if (selectable == 0) goto L_20AA414;
            t1 = UnityEngine.Component.GetComponentInChildren<object>(selectable);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t1;
                goto L_20AA328;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t1;
            L_20AA328:
            t2 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t2 & 1) == 0) goto L_20AA3C0;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_20AA354;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_20AA354:
            if (*(0x3B07B16) != 0) goto L_20AA374;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_20AA374:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_20AA388;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_20AA388:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20AA414;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_20AA414;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xC0) == 0) goto L_20AA414;
            if ((active & 1) == 0) {
                x11 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xC0);
                x8 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268);
                goto L_20AA3D0;
            }
            if (x19 != 0) {
                x10 = (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xC0) + 0x98);
                x11 = (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xC0) + 0x9c);
                x8 = (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xC0) + 0x90);
                x9 = (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xC0) + 0x94);
                goto L_20AA3E4;
            }
            goto L_20AA414;
            L_20AA3C0:
            return;
            L_20AA3D0:
            if (x19 == 0) goto L_20AA414;
            x10 = (x11 + 0x88);
            x11 = (x11 + 0x8c);
            x8 = (x11 + 0x80);
            x9 = (x11 + 0x84);
            L_20AA3E4:
            goto MEM64(MEM64(x19) + 0x2A8); // indirect jump / switch
            L_20AA414:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20AA418 Offset: 0x20AA418
        public static void SetTextColorFromActiveState(Graphic graphic, bool active)
        {
            if ((*(0x3B0B955) & 1) != 0) {
                x0 = graphic;
                x1 = active;
                x19 = graphic;
                x20 = active;
                goto L_20AA464;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentInChildren<TextMeshProUGUI>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B955) = 1;
            L_20AA464:
            if (graphic == 0) goto L_20AA588;
            t1 = UnityEngine.Component.GetComponentInChildren<object>(graphic);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t1;
                goto L_20AA49C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t1;
            L_20AA49C:
            t2 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t2 & 1) == 0) goto L_20AA534;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_20AA4C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_20AA4C8:
            if (*(0x3B07B16) != 0) goto L_20AA4E8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_20AA4E8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_20AA4FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_20AA4FC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20AA588;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_20AA588;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xC0) == 0) goto L_20AA588;
            if ((active & 1) == 0) {
                x11 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xC0);
                x8 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268);
                goto L_20AA544;
            }
            if (x19 != 0) {
                x10 = (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xC0) + 0x98);
                x11 = (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xC0) + 0x9c);
                x8 = (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xC0) + 0x90);
                x9 = (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xC0) + 0x94);
                goto L_20AA558;
            }
            goto L_20AA588;
            L_20AA534:
            return;
            L_20AA544:
            if (x19 == 0) goto L_20AA588;
            x10 = (x11 + 0x88);
            x11 = (x11 + 0x8c);
            x8 = (x11 + 0x80);
            x9 = (x11 + 0x84);
            L_20AA558:
            goto MEM64(MEM64(x19) + 0x2A8); // indirect jump / switch
            L_20AA588:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
