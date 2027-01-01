// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.MultiCargoPicker
// TypeDefIndex: 667
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.MultiCargoPicker
{
    public class MultiCargoPickerListItem : ScrollListItem<MultiCargoPickerItem>
    {
        // ---- Fields ----
        public Image CargoIconImage; // 0x38
        public TextMeshProUGUI NameLabel; // 0x40

        // ---- Methods ----

        // RVA: 0x21E8E2C Offset: 0x21E8E2C
        public override void Refresh()
        {
            if ((*(0x3B0C57F) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x22 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<MultiCargoPickerItem>.Refresh()));
                goto L_21E8E78;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<MultiCargoPickerItem>.Refresh()));
            *(0x3B0C57F) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x22 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<MultiCargoPickerItem>.Refresh()));
            L_21E8E78:
            Pixelfactor.IP.UI.ScrollListItem<object>.Refresh(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.CargoIconImage;
                goto L_21E8E98;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.CargoIconImage;
            L_21E8E98:
            if (*(0x3B067FB) != 0) goto L_21E8EB8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21E8EB8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21E8ECC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21E8ECC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21E8F3C;
            if (MEM64(this + 0x18) == 0) goto L_21E8F3C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210);
                goto L_21E8F3C;
            }
            t1 = Pixelfactor.IP.Engine.EngineResources.GetCargoSpriteOrDefault(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210), MEM64(MEM64(this + 0x18) + 0x18));
            if (x20 == 0) {
                x0 = t1;
                goto L_21E8F3C;
            }
            UnityEngine.UI.Image.set_sprite(x20, t1);
            t2 = Pixelfactor.IP.UI.Screens.MultiCargoPicker.MultiCargoPickerListItem.GetNameText(this);
            if (this.NameLabel == 0) {
                x0 = t2;
                goto L_21E8F3C;
            }
            goto MEM64(MEM64(this.NameLabel) + 0x558); // indirect jump / switch
            L_21E8F3C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21E8F40 Offset: 0x21E8F40
        private string GetNameText()
        {
            if ((*(0x3B0C580) & 1) != 0) {
                x0 = this;
                x20 = this;
                goto L_21E8FB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string[]));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            IL2CPP_RUNTIME_CLASS_INIT(" " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(")" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" (" /* string literal */);
            *(0x3B0C580) = 1;
            L_21E8FB8:
            local_8 = 0;
            if (MEM64(this + 0x18) == 0) goto L_21E9218;
            local_8 = MEM64(MEM64(this + 0x18) + 0x10);
            if ((MEM64(MEM64(this + 0x18) + 0x10) & 0xff) == 0) {
                x8 = MEM64(this + 0x18);
                goto L_21E9068;
            }
            il2cpp_helper_0xB0E9F0(typeof(string[]));
            if (MEM64(this + 0x18) == 0) goto L_21E9218;
            if (MEM64(MEM64(this + 0x18) + 0x18) == 0) goto L_21E9218;
            if (x0 == 0) goto L_21E9218;
            if (MEM64(MEM64(MEM64(this + 0x18) + 0x18) + 0x30) == 0) {
                x19 = x0;
                x21 = MEM64(MEM64(MEM64(this + 0x18) + 0x18) + 0x30);
                goto L_21E901C;
            }
            il2cpp_helper_0xB0EA84(MEM64(MEM64(MEM64(this + 0x18) + 0x18) + 0x30));
            if (x0 == 0) goto L_21E9220;
            x19 = x0;
            x21 = MEM64(MEM64(MEM64(this + 0x18) + 0x18) + 0x30);
            L_21E901C:
            if (MEM32(x19 + 0x18) == 0) goto L_21E921C;
            MEM64(x19 + 0x20) = x21;
            IL2CPP_WRITE_BARRIER((x19 + 0x20), x21);
            if (" (" /* string literal */ == 0) {
                x1 = " (" /* string literal */;
                goto L_21E9078;
            }
            il2cpp_helper_0xB0EA84(" (" /* string literal */);
            if (x0 == 0) goto L_21E9220;
            x1 = " (" /* string literal */;
            x8 = " (" /* string literal */;
            goto L_21E907C;
            L_21E9068:
            if (MEM64(x8 + 0x18) == 0) goto L_21E9218;
            x0 = MEM64(MEM64(x8 + 0x18) + 0x30);
            goto L_21E9208;
            L_21E9078:
            x8 = 0;
            L_21E907C:
            if (MEM32(x19 + 0x18) <= 1) goto L_21E921C;
            MEM64(x19 + 0x28) = x8;
            IL2CPP_WRITE_BARRIER((x19 + 0x28), x1);
            if (MEM64(this + 0x18) == 0) goto L_21E9218;
            local_8 = MEM64(MEM64(this + 0x18) + 0x10);
            t1 = System.Nullable<int>.get_Value((sp + 8));
            if (MEM32(typeof(Pixelfactor.IP.Engine.TextFormattingHelper) + 0xE0) != 0) {
                x21 = t1;
                goto L_21E90D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            x21 = t1;
            L_21E90D8:
            t2 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatCargoAmount(x21);
            if (t2 == 0) {
                x0 = t2;
                x21 = t2;
                goto L_21E9100;
            }
            il2cpp_helper_0xB0EA84(t2);
            if (x0 == 0) goto L_21E9220;
            x21 = t2;
            L_21E9100:
            if (MEM32(x19 + 0x18) <= 2) goto L_21E921C;
            MEM64(x19 + 0x30) = x21;
            IL2CPP_WRITE_BARRIER((x19 + 0x30), x21);
            if (" " /* string literal */ == 0) {
                x1 = " " /* string literal */;
                goto L_21E9150;
            }
            il2cpp_helper_0xB0EA84(" " /* string literal */);
            if (x0 == 0) goto L_21E9220;
            x1 = " " /* string literal */;
            x8 = " " /* string literal */;
            goto L_21E9154;
            L_21E9150:
            x8 = 0;
            L_21E9154:
            if (MEM32(x19 + 0x18) <= 3) goto L_21E921C;
            MEM64(x19 + 0x38) = x8;
            IL2CPP_WRITE_BARRIER((x19 + 0x38), x1);
            if (MEM64(this + 0x18) == 0) goto L_21E9218;
            if (MEM64(MEM64(this + 0x18) + 0x20) == 0) {
                x20 = MEM64(MEM64(this + 0x18) + 0x20);
                goto L_21E9190;
            }
            il2cpp_helper_0xB0EA84(MEM64(MEM64(this + 0x18) + 0x20));
            if (x0 == 0) goto L_21E9220;
            x20 = MEM64(MEM64(this + 0x18) + 0x20);
            L_21E9190:
            if (MEM32(x19 + 0x18) <= 4) goto L_21E921C;
            MEM64(x19 + 0x40) = x20;
            IL2CPP_WRITE_BARRIER((x19 + 0x40), x20);
            if (")" /* string literal */ == 0) {
                x1 = ")" /* string literal */;
                goto L_21E91E0;
            }
            il2cpp_helper_0xB0EA84(")" /* string literal */);
            if (x0 == 0) goto L_21E9220;
            x1 = ")" /* string literal */;
            x8 = ")" /* string literal */;
            goto L_21E91E4;
            L_21E91E0:
            x8 = 0;
            L_21E91E4:
            if (MEM32(x19 + 0x18) <= 5) goto L_21E921C;
            MEM64(x19 + 0x48) = x8;
            IL2CPP_WRITE_BARRIER((x19 + 0x48), x1);
            t3 = System.String.Concat(x19);
            x0 = t3;
            L_21E9208:
            return x0;
            L_21E9218:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21E921C:
            il2cpp_helper_0xB0EBC8(x0);
            L_21E9220:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x21E922C Offset: 0x21E922C
        public void .ctor()
        {
            if ((*(0x3B0C581) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<MultiCargoPickerItem>..ctor()));
                goto L_21E9260;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<MultiCargoPickerItem>..ctor()));
            *(0x3B0C581) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<MultiCargoPickerItem>..ctor()));
            L_21E9260:
            Pixelfactor.IP.UI.ScrollListItem<object>.ctor(this); // tail call
            return;
        }
    }
}
