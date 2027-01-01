// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.CargoPicker
// TypeDefIndex: 832
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.CargoPicker
{
    public class CargoPickerListItem : ScrollListItem<CargoPickerItem>
    {
        // ---- Fields ----
        public Image CargoIconImage; // 0x38
        public TextMeshProUGUI NameLabel; // 0x40

        // ---- Methods ----

        // RVA: 0x1E9FFC4 Offset: 0x1E9FFC4
        public override void Refresh()
        {
            if ((*(0x3B0A6AE) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x22 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<CargoPickerItem>.Refresh()));
                goto L_1EA0010;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<CargoPickerItem>.Refresh()));
            *(0x3B0A6AE) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x22 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<CargoPickerItem>.Refresh()));
            L_1EA0010:
            Pixelfactor.IP.UI.ScrollListItem<object>.Refresh(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.CargoIconImage;
                goto L_1EA0030;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.CargoIconImage;
            L_1EA0030:
            if (*(0x3B067FB) != 0) goto L_1EA0050;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1EA0050:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1EA0064;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1EA0064:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1EA00D4;
            if (MEM64(this + 0x18) == 0) goto L_1EA00D4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210);
                goto L_1EA00D4;
            }
            t1 = Pixelfactor.IP.Engine.EngineResources.GetCargoSpriteOrDefault(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210), MEM64(MEM64(this + 0x18) + 0x10));
            if (x20 == 0) {
                x0 = t1;
                goto L_1EA00D4;
            }
            UnityEngine.UI.Image.set_sprite(x20, t1);
            t2 = Pixelfactor.IP.UI.Screens.CargoPicker.CargoPickerListItem.GetNameText(this);
            if (this.NameLabel == 0) {
                x0 = t2;
                goto L_1EA00D4;
            }
            goto MEM64(MEM64(this.NameLabel) + 0x558); // indirect jump / switch
            L_1EA00D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA00D8 Offset: 0x1EA00D8
        private string GetNameText()
        {
            if ((*(0x3B0A6AF) & 1) != 0) {
                x20 = this;
                x21 = &slot(typeof(string[]));
                goto L_1EA0140;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string[]));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            IL2CPP_RUNTIME_CLASS_INIT(" " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(")" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" (" /* string literal */);
            *(0x3B0A6AF) = 1;
            x21 = &slot(typeof(string[]));
            L_1EA0140:
            il2cpp_helper_0xB0E9F0(MEM64(x21));
            if (MEM64(this + 0x18) == 0) goto L_1EA034C;
            if (MEM64(MEM64(this + 0x18) + 0x10) == 0) goto L_1EA034C;
            if (x0 == 0) goto L_1EA034C;
            if (MEM64(MEM64(MEM64(this + 0x18) + 0x10) + 0x30) == 0) {
                x19 = x0;
                x21 = MEM64(MEM64(MEM64(this + 0x18) + 0x10) + 0x30);
                goto L_1EA0180;
            }
            il2cpp_helper_0xB0EA84(MEM64(MEM64(MEM64(this + 0x18) + 0x10) + 0x30));
            if (x0 == 0) goto L_1EA0350;
            x19 = x0;
            x21 = MEM64(MEM64(MEM64(this + 0x18) + 0x10) + 0x30);
            L_1EA0180:
            if (MEM32(x19 + 0x18) == 0) goto L_1EA0348;
            MEM64(x19 + 0x20) = x21;
            IL2CPP_WRITE_BARRIER((x19 + 0x20), x21);
            if (" (" /* string literal */ == 0) {
                x1 = " (" /* string literal */;
                goto L_1EA01CC;
            }
            il2cpp_helper_0xB0EA84(" (" /* string literal */);
            if (x0 == 0) goto L_1EA0350;
            x1 = " (" /* string literal */;
            x8 = " (" /* string literal */;
            goto L_1EA01D0;
            L_1EA01CC:
            x8 = 0;
            L_1EA01D0:
            if (MEM32(x19 + 0x18) <= 1) goto L_1EA0348;
            MEM64(x19 + 0x28) = x8;
            IL2CPP_WRITE_BARRIER((x19 + 0x28), x1);
            if (MEM64(this + 0x18) == 0) goto L_1EA034C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.TextFormattingHelper) + 0xE0) != 0) {
                x21 = MEM32(MEM64(this + 0x18) + 0x1C);
                goto L_1EA020C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            x21 = MEM32(MEM64(this + 0x18) + 0x1C);
            L_1EA020C:
            t1 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatCargoAmount(x21);
            if (t1 == 0) {
                x0 = t1;
                x21 = t1;
                goto L_1EA0234;
            }
            il2cpp_helper_0xB0EA84(t1);
            if (x0 == 0) goto L_1EA0350;
            x21 = t1;
            L_1EA0234:
            if (MEM32(x19 + 0x18) <= 2) goto L_1EA0348;
            MEM64(x19 + 0x30) = x21;
            IL2CPP_WRITE_BARRIER((x19 + 0x30), x21);
            if (" " /* string literal */ == 0) {
                x1 = " " /* string literal */;
                goto L_1EA0284;
            }
            il2cpp_helper_0xB0EA84(" " /* string literal */);
            if (x0 == 0) goto L_1EA0350;
            x1 = " " /* string literal */;
            x8 = " " /* string literal */;
            goto L_1EA0288;
            L_1EA0284:
            x8 = 0;
            L_1EA0288:
            if (MEM32(x19 + 0x18) <= 3) goto L_1EA0348;
            MEM64(x19 + 0x38) = x8;
            IL2CPP_WRITE_BARRIER((x19 + 0x38), x1);
            if (MEM64(this + 0x18) == 0) goto L_1EA034C;
            if (MEM64(MEM64(this + 0x18) + 0x20) == 0) {
                x20 = MEM64(MEM64(this + 0x18) + 0x20);
                goto L_1EA02C4;
            }
            il2cpp_helper_0xB0EA84(MEM64(MEM64(this + 0x18) + 0x20));
            if (x0 == 0) goto L_1EA0350;
            x20 = MEM64(MEM64(this + 0x18) + 0x20);
            L_1EA02C4:
            if (MEM32(x19 + 0x18) <= 4) goto L_1EA0348;
            MEM64(x19 + 0x40) = x20;
            IL2CPP_WRITE_BARRIER((x19 + 0x40), x20);
            if (")" /* string literal */ == 0) {
                x1 = ")" /* string literal */;
                goto L_1EA0314;
            }
            il2cpp_helper_0xB0EA84(")" /* string literal */);
            if (x0 == 0) goto L_1EA0350;
            x1 = ")" /* string literal */;
            x8 = ")" /* string literal */;
            goto L_1EA0318;
            L_1EA0314:
            x8 = 0;
            L_1EA0318:
            if (MEM32(x19 + 0x18) <= 5) goto L_1EA0348;
            MEM64(x19 + 0x48) = x8;
            IL2CPP_WRITE_BARRIER((x19 + 0x48), x1);
            return System.String.Concat(x19); // tail call
            L_1EA0348:
            il2cpp_helper_0xB0EBC8(x0);
            L_1EA034C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EA0350:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x1EA035C Offset: 0x1EA035C
        public void .ctor()
        {
            if ((*(0x3B0A6B0) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<CargoPickerItem>..ctor()));
                goto L_1EA0390;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<CargoPickerItem>..ctor()));
            *(0x3B0A6B0) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<CargoPickerItem>..ctor()));
            L_1EA0390:
            Pixelfactor.IP.UI.ScrollListItem<object>.ctor(this); // tail call
            return;
        }
    }
}
