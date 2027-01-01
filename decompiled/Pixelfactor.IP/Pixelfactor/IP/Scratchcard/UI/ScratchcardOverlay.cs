// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Scratchcard.UI
// TypeDefIndex: 970
// ============================================================================
namespace Pixelfactor.IP.Scratchcard.UI
{
    public class ScratchcardOverlay : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
    {
        // ---- Fields ----
        public RawImage RawImage; // 0x18
        public Button Button; // 0x20
        private bool isPointerDown; // 0x28
        private Texture2D texture; // 0x30
        private Color[] textureColors; // 0x38
        private int erasedPixelsCount; // 0x40
        public int ScratchRadius; // 0x44
        private bool hasInit; // 0x48
        private Texture2D originalTexture; // 0x50

        // ---- Methods ----

        // RVA: 0x1ED0D14 Offset: 0x1ED0D14
        private void Awake()
        {
            if ((*(0x3B0A899) & 1) != 0) {
                x19 = this;
                goto L_1ED0D50;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<RectTransform>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Texture2D));
            *(0x3B0A899) = 1;
            L_1ED0D50:
            if (this.hasInit != 0) goto L_1ED0E58;
            t1 = UnityEngine.Component.GetComponent<object>(this);
            if (this.RawImage == 0) {
                x0 = t1;
                goto L_1ED0E68;
            }
            if (MEM64(this.RawImage + 0xD0) == 0) {
                x1 = MEM64(this.RawImage + 0xD0);
                x21 = &slot(typeof(UnityEngine.Texture2D));
                goto L_1ED0DB4;
            }
            if (MEM64(MEM64(this.RawImage + 0xD0)) != typeof(UnityEngine.Texture2D)) {
                x1 = MEM64(this.RawImage + 0xD0);
                x21 = &slot(typeof(UnityEngine.Texture2D));
                x8 = typeof(UnityEngine.Texture2D);
                goto L_1ED0DA8;
            }
            this.originalTexture = MEM64(this.RawImage + 0xD0);
            if (MEM64(MEM64(this.RawImage + 0xD0)) == typeof(UnityEngine.Texture2D)) {
                x1 = MEM64(this.RawImage + 0xD0);
                x20 = (this + 0x50);
                x21 = &slot(typeof(UnityEngine.Texture2D));
                goto L_1ED0DBC;
            }
            x1 = MEM64(this.RawImage + 0xD0);
            x21 = &slot(typeof(UnityEngine.Texture2D));
            x8 = typeof(UnityEngine.Texture2D);
            L_1ED0DA8:
            il2cpp_helper_0xB0EE7C(x1);
            L_1ED0DB4:
            this.originalTexture = x1;
            x20 = (this + 0x50);
            L_1ED0DBC:
            IL2CPP_WRITE_BARRIER(x20, x1);
            if (MEM64(x20) == 0) {
                x0 = MEM64(x20);
                goto L_1ED0E68;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(MEM64(x20)) + 0x178))(MEM64(x20), MEM64(MEM64(MEM64(x20)) + 0x180), x2, x3, x4, x5, x6, x7);
            if (MEM64(x20) == 0) {
                x0 = t2;
                goto L_1ED0E68;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(MEM64(x20)) + 0x198))(MEM64(x20), MEM64(MEM64(MEM64(x20)) + 0x1A0), x2, x3, x4, x5, x6, x7);
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1ED0E68;
            UnityEngine.Texture2D.ctor(x0, t2, t3, 4, 0);
            this.texture = x0;
            IL2CPP_WRITE_BARRIER((this + 0x30), x0);
            Pixelfactor.IP.Scratchcard.UI.ScratchcardOverlay.ResetColors(this);
            if (this.RawImage == 0) {
                x0 = this.RawImage;
                goto L_1ED0E68;
            }
            UnityEngine.UI.RawImage.set_texture(this.RawImage, this.texture);
            this.hasInit = 1;
            L_1ED0E58:
            return;
            L_1ED0E68:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ED0E6C Offset: 0x1ED0E6C
        private void ResetColors()
        {
            if (this.originalTexture == 0) {
                x0 = this.originalTexture;
                goto L_1ED0E98;
            }
            t1 = UnityEngine.Texture2D.GetPixels(this.originalTexture);
            this.textureColors = t1;
            IL2CPP_WRITE_BARRIER((this + 0x38), t1); // tail call
            return;
            L_1ED0E98:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ED0E9C Offset: 0x1ED0E9C
        public void Reset()
        {
            if (this.hasInit != 0) {
                x19 = this;
                goto L_1ED0EB4;
            }
            Pixelfactor.IP.Scratchcard.UI.ScratchcardOverlay.Awake(this);
            L_1ED0EB4:
            Pixelfactor.IP.Scratchcard.UI.ScratchcardOverlay.ResetColors(this);
            this.erasedPixelsCount = 0;
        }

        // RVA: 0x1ED0ECC Offset: 0x1ED0ECC
        private void ApplyTexture()
        {
            if (this.texture == 0) {
                x0 = this.texture;
                goto L_1ED0EFC;
            }
            UnityEngine.Texture2D.SetPixels(this.texture, this.textureColors);
            if (this.texture == 0) {
                x0 = this.texture;
                goto L_1ED0EFC;
            }
            UnityEngine.Texture2D.Apply(this.texture); // tail call
            return;
            L_1ED0EFC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ED0F00 Offset: 0x1ED0F00
        private void Update()
        {
            if ((*(0x3B0A89A) & 1) != 0) {
                x19 = this;
                goto L_1ED0F50;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<RectTransform>()));
            *(0x3B0A89A) = 1;
            L_1ED0F50:
            local_0 = 0;
            local_8 = 0;
            if (this.isPointerDown == 0) goto L_1ED1250;
            t1 = UnityEngine.Component.GetComponent<object>(this);
            UnityEngine.Input.get_mousePosition();
            t2 = UnityEngine.Component.get_transform(this);
            if (t2 == 0) {
                x0 = t2;
                goto L_1ED1280;
            }
            UnityEngine.Transform.get_position(t2);
            t3 = UnityEngine.Component.get_transform(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_1ED1280;
            }
            UnityEngine.Transform.get_lossyScale(t3);
            t4 = UnityEngine.Component.get_transform(this);
            if (t4 == 0) {
                x0 = t4;
                goto L_1ED1280;
            }
            t5 = UnityEngine.Transform.get_lossyScale(t4);
            if (t1 == 0) {
                x0 = t5;
                goto L_1ED1280;
            }
            UnityEngine.RectTransform.get_rect(t1);
            local_0 = f0;
            local_8 = f1;
            local_8 = f2;
            local_10 = f3;
            t6 = UnityEngine.Rect.get_width(sp);
            if (this.texture == 0) {
                x0 = this.texture;
                goto L_1ED1280;
            }
            t7 = INDIRECT_CALL(MEM64(MEM64(this.texture) + 0x178))(this.texture, MEM64(MEM64(this.texture) + 0x180), x2, x3, x4, x5, x6, x7);
            UnityEngine.RectTransform.get_rect(t1);
            local_0 = f0;
            local_8 = f1;
            local_8 = f2;
            local_10 = f3;
            t8 = UnityEngine.Rect.get_height(sp);
            if (this.texture == 0) {
                x0 = this.texture;
                goto L_1ED1280;
            }
            t9 = INDIRECT_CALL(MEM64(MEM64(this.texture) + 0x198))(this.texture, MEM64(MEM64(this.texture) + 0x1A0), x2, x3, x4, x5, x6, x7);
            if (this.texture == 0) {
                x0 = t9;
                goto L_1ED1280;
            }
            t10 = INDIRECT_CALL(MEM64(MEM64(this.texture) + 0x198))(this.texture, MEM64(MEM64(this.texture) + 0x1A0), x2, x3, x4, x5, x6, x7);
            if (((((((f0 - f0) / f0) / t6) * (float)(t7)) == 0x7f800000 ? -0x80000000 : ((int)(((((f0 - f0) / f0) / t6) * (float)(t7))))) - this.ScratchRadius) >= (this.ScratchRadius + (((((f0 - f0) / f0) / t6) * (float)(t7)) == 0x7f800000 ? -0x80000000 : ((int)(((((f0 - f0) / f0) / t6) * (float)(t7))))))) goto L_1ED1248;
            local_1c = (this.ScratchRadius << 1);
            f10 = (float)((t10 - ((((-((f1 - f1) / f1)) / t8) * (float)(t9)) == 0x7f800000 ? -0x80000000 : ((int)((((-((f1 - f1) / f1)) / t8) * (float)(t9)))))));
            f8 = (float)((((((f0 - f0) / f0) / t6) * (float)(t7)) == 0x7f800000 ? -0x80000000 : ((int)(((((f0 - f0) / f0) / t6) * (float)(t7))))));
            f9 = (float)(this.ScratchRadius);
            x21 = ((((((f0 - f0) / f0) / t6) * (float)(t7)) == 0x7f800000 ? -0x80000000 : ((int)(((((f0 - f0) / f0) / t6) * (float)(t7))))) - this.ScratchRadius);
            x22 = (this.ScratchRadius + (((((f0 - f0) / f0) / t6) * (float)(t7)) == 0x7f800000 ? -0x80000000 : ((int)(((((f0 - f0) / f0) / t6) * (float)(t7))))));
            x25 = ((t10 - ((((-((f1 - f1) / f1)) / t8) * (float)(t9)) == 0x7f800000 ? -0x80000000 : ((int)((((-((f1 - f1) / f1)) / t8) * (float)(t9)))))) - this.ScratchRadius);
            x26 = (this.ScratchRadius + (t10 - ((((-((f1 - f1) / f1)) / t8) * (float)(t9)) == 0x7f800000 ? -0x80000000 : ((int)((((-((f1 - f1) / f1)) / t8) * (float)(t9)))))));
            x8 = this.ScratchRadius;
            L_1ED10F8:
            if (x25 >= x26) goto L_1ED123C;
            f11 = ((f8 - (float)(x21)) * (f8 - (float)(x21)));
            L_1ED1114:
            if ((((x29 | x21) >> 31) & 1) != 0) {
                x8 = (x29 | x21);
                goto L_1ED1230;
            }
            if (this.texture == 0) {
                x0 = this.texture;
                goto L_1ED1280;
            }
            t11 = INDIRECT_CALL(MEM64(MEM64(this.texture) + 0x178))(this.texture, MEM64(MEM64(this.texture) + 0x180), x2, x3, x4, x5, x6, x7);
            if (x21 >= t11) goto L_1ED1230;
            if (this.texture == 0) {
                x0 = this.texture;
                goto L_1ED1280;
            }
            t12 = INDIRECT_CALL(MEM64(MEM64(this.texture) + 0x198))(this.texture, MEM64(MEM64(this.texture) + 0x1A0), x2, x3, x4, x5, x6, x7);
            if (x29 >= t12) goto L_1ED1230;
            if (this.texture == 0) {
                x0 = this.texture;
                goto L_1ED1280;
            }
            t13 = INDIRECT_CALL(MEM64(MEM64(this.texture) + 0x178))(this.texture, MEM64(MEM64(this.texture) + 0x180), x2, x3, x4, x5, x6, x7);
            if ((x21 + (t13 * x29)) < 1) goto L_1ED1230;
            if (this.textureColors == 0) {
                x0 = t13;
                goto L_1ED1280;
            }
            if ((x21 + (t13 * x29)) >= MEM32(this.textureColors + 0x18)) {
                x8 = this.textureColors;
                goto L_1ED1230;
            }
            if ((x21 + (t13 * x29)) >= MEM32(this.textureColors + 0x18)) {
                x0 = t13;
                goto L_1ED1284;
            }
            if (MEM32((this.textureColors + (int)((x21 + (t13 * x29)))) + 0x2C) <= 0) {
                x8 = (this.textureColors + (int)((x21 + (t13 * x29))));
                goto L_1ED1230;
            }
            if (*(0x3B067AE) != 0) {
                f12 = (float)(x29);
                x20 = MEM64((this.textureColors + (int)((x21 + (t13 * x29)))) + 0x20);
                x23 = MEM32((this.textureColors + (int)((x21 + (t13 * x29)))) + 0x28);
                x24 = (int)((x21 + (t13 * x29)));
                x27 = (x21 + (t13 * x29));
                goto L_1ED11D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B067AE) = 1;
            f12 = (float)(x29);
            x20 = MEM64((this.textureColors + (int)((x21 + (t13 * x29)))) + 0x20);
            x23 = MEM32((this.textureColors + (int)((x21 + (t13 * x29)))) + 0x28);
            x24 = (int)((x21 + (t13 * x29)));
            x27 = (x21 + (t13 * x29));
            L_1ED11D4:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f12 = (f10 - f12);
                x0 = typeof(System.Math);
                x8 = MEM32(typeof(System.Math) + 0xE0);
                goto L_1ED11F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f12 = (f10 - f12);
            L_1ED11F0:
            if (sqrt((f11 + (f12 * f12))) >= 0) goto L_1ED1230;
            if (this.textureColors == 0) goto L_1ED1280;
            if (x27 >= MEM32(this.textureColors + 0x18)) goto L_1ED1284;
            MEM64((this.textureColors + x24) + 0x20) = x20;
            MEM32((this.textureColors + x24) + 0x28) = x23;
            MEM32((this.textureColors + x24) + 0x2C) = 0;
            this.erasedPixelsCount = (this.erasedPixelsCount + 1);
            x8 = (this.erasedPixelsCount + 1);
            L_1ED1230:
            if (x27 != MEM32(this.textureColors + 0x18)) {
                x28 = (x28 - 1);
                goto L_1ED1114;
            }
            L_1ED123C:
            if ((x21 + 1) != x22) {
                x21 = (x21 + 1);
                goto L_1ED10F8;
            }
            L_1ED1248:
            Pixelfactor.IP.Scratchcard.UI.ScratchcardOverlay.ApplyTexture(this);
            L_1ED1250:
            return;
            L_1ED1280:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1ED1284:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x1ED1288 Offset: 0x1ED1288
        public float get_Progress()
        {
            if (this.texture == 0) {
                x0 = this.texture;
                goto L_1ED12E4;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this.texture) + 0x178))(this.texture, MEM64(MEM64(this.texture) + 0x180), x2, x3, x4, x5, x6, x7);
            if (this.texture == 0) {
                x0 = t1;
                goto L_1ED12E4;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this.texture) + 0x198))(this.texture, MEM64(MEM64(this.texture) + 0x1A0), x2, x3, x4, x5, x6, x7);
            return t2;
            L_1ED12E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ED12E8 Offset: 0x1ED12E8
        public void OnPointerDown(PointerEventData eventData)
        {
            this.isPointerDown = 1;
            return;
        }

        // RVA: 0x1ED12F4 Offset: 0x1ED12F4
        public void OnPointerUp(PointerEventData eventData)
        {
            this.isPointerDown = 0;
            return;
        }

        // RVA: 0x1ED12FC Offset: 0x1ED12FC
        public void .ctor()
        {
            this.ScratchRadius = 0x2d;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
