// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.Avatars.dll
// Namespace: Pixelfactor.IP.Avatars
// TypeDefIndex: 11543
// ============================================================================
namespace Pixelfactor.IP.Avatars
{
    public class AvatarData
    {
        // ---- Fields ----
        public List<AvatarDataAsset> DataItems; // 0x10
        private Dictionary<int, Color> colourData; // 0x18

        // ---- Methods ----

        // RVA: 0x1D64974 Offset: 0x1D64974
        public void SetColour(AvatarAssetColourChannel colourChannel, Color colour)
        {
            if ((*(0x3B09C9B) & 1) != 0) {
                f10 = f1;
                f11 = f0;
                f8 = f3;
                f9 = f2;
                x0 = this;
                x1 = colourChannel;
                x19 = colourChannel;
                x2 = colour;
                x20 = this;
                goto L_1D649BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, Color>.set_Item()));
            *(0x3B09C9B) = 1;
            f10 = f1;
            f11 = f0;
            f8 = f3;
            f9 = f2;
            L_1D649BC:
            if (colourChannel == 0) goto L_1D649FC;
            if (this.colourData == 0) {
                x0 = this.colourData;
                goto L_1D649FC;
            }
            System.Collections.Generic.Dictionary<int, Color>.set_Item(this.colourData, MEM32(colourChannel + 0x18), methodof(System.Collections.Generic.Dictionary<int, Color>.set_Item())); // tail call
            return;
            L_1D649FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D64A00 Offset: 0x1D64A00
        public Color GetColour(AvatarAssetColourChannel colourChannel)
        {
            if ((*(0x3B09C9C) & 1) != 0) {
                x0 = this;
                x1 = colourChannel;
                x19 = colourChannel;
                x20 = this;
                goto L_1D64A34;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, Color>.TryGetValue()));
            *(0x3B09C9C) = 1;
            L_1D64A34:
            local_0 = 0;
            local_8 = 0;
            if (colourChannel == 0) goto L_1D64A8C;
            if (this.colourData == 0) {
                x0 = this.colourData;
                goto L_1D64A8C;
            }
            t1 = System.Collections.Generic.Dictionary<int, Color>.TryGetValue(this.colourData, MEM32(colourChannel + 0x18), sp);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1D64A6C;
            }
            x0 = t1;
            goto L_1D64A7C;
            L_1D64A6C:
            L_1D64A7C:
            return x0;
            L_1D64A8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D64A90 Offset: 0x1D64A90
        public void .ctor()
        {
            if ((*(0x3B09C9D) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<AvatarDataAsset>));
                goto L_1D64AE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, Color>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<int, Color>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AvatarDataAsset>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<AvatarDataAsset>));
            *(0x3B09C9D) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<AvatarDataAsset>));
            L_1D64AE8:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1D64B68;
            System.Collections.Generic.List<object>.ctor(x0);
            this.DataItems = x0;
            IL2CPP_WRITE_BARRIER((this + 0x10), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, Color>));
            if (x0 == 0) goto L_1D64B68;
            System.Collections.Generic.Dictionary<int, Color>.ctor(x0, 8);
            this.colourData = x0;
            IL2CPP_WRITE_BARRIER((this + 0x18), x0);
            System.Object.ctor(this); // tail call
            return;
            L_1D64B68:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
