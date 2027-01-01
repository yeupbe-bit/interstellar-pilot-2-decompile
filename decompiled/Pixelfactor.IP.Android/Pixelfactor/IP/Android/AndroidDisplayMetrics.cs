// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.Android.dll
// Namespace: Pixelfactor.IP.Android
// TypeDefIndex: 11692
// ============================================================================
namespace Pixelfactor.IP.Android
{
    public static class AndroidDisplayMetrics
    {
        // ---- Fields ----
        private static float <Density>k__BackingField; // 0x0
        private static int <DensityDPI>k__BackingField; // 0x4
        private static int <HeightPixels>k__BackingField; // 0x8
        private static int <WidthPixels>k__BackingField; // 0xC
        private static float <ScaledDensity>k__BackingField; // 0x10
        private static float <XDPI>k__BackingField; // 0x14
        private static float <YDPI>k__BackingField; // 0x18

        // ---- Methods ----

        // RVA: 0x1D633C4 Offset: 0x1D633C4
        public static float get_Density()
        {
            if ((*(0x3B09C7F) & 1) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Android.AndroidDisplayMetrics));
                goto L_1D633F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Android.AndroidDisplayMetrics));
            *(0x3B09C7F) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Android.AndroidDisplayMetrics));
            L_1D633F4:
            return x0;
        }

        // RVA: 0x1D6340C Offset: 0x1D6340C
        private static void set_Density(float value)
        {
            if ((*(0x3B09C80) & 1) != 0) {
                f8 = f0;
                x20 = &slot(typeof(Pixelfactor.IP.Android.AndroidDisplayMetrics));
                goto L_1D63444;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Android.AndroidDisplayMetrics));
            *(0x3B09C80) = 1;
            f8 = f0;
            x20 = &slot(typeof(Pixelfactor.IP.Android.AndroidDisplayMetrics));
            L_1D63444:
            MEM32(MEM64(MEM64(x20) + 0xB8)) = f8;
            return;
        }

        // RVA: 0x1D63460 Offset: 0x1D63460
        public static int get_DensityDPI()
        {
            if ((*(0x3B09C81) & 1) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Android.AndroidDisplayMetrics));
                goto L_1D63490;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Android.AndroidDisplayMetrics));
            *(0x3B09C81) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Android.AndroidDisplayMetrics));
            L_1D63490:
            return MEM32(MEM64(MEM64(x20) + 0xB8) + 0x4);
        }

        // RVA: 0x1D634A8 Offset: 0x1D634A8
        private static void set_DensityDPI(int value)
        {
            if ((*(0x3B09C82) & 1) != 0) {
                x19 = value;
                x21 = &slot(typeof(Pixelfactor.IP.Android.AndroidDisplayMetrics));
                goto L_1D634DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Android.AndroidDisplayMetrics));
            *(0x3B09C82) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Android.AndroidDisplayMetrics));
            L_1D634DC:
            MEM32(MEM64(MEM64(x21) + 0xB8) + 0x4) = value;
            return;
        }

        // RVA: 0x1D634F4 Offset: 0x1D634F4
        public static int get_HeightPixels()
        {
            if ((*(0x3B09C83) & 1) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Android.AndroidDisplayMetrics));
                goto L_1D63524;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Android.AndroidDisplayMetrics));
            *(0x3B09C83) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Android.AndroidDisplayMetrics));
            L_1D63524:
            return MEM32(MEM64(MEM64(x20) + 0xB8) + 0x8);
        }

        // RVA: 0x1D6353C Offset: 0x1D6353C
        private static void set_HeightPixels(int value)
        {
            if ((*(0x3B09C84) & 1) != 0) {
                x19 = value;
                x21 = &slot(typeof(Pixelfactor.IP.Android.AndroidDisplayMetrics));
                goto L_1D63570;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Android.AndroidDisplayMetrics));
            *(0x3B09C84) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Android.AndroidDisplayMetrics));
            L_1D63570:
            MEM32(MEM64(MEM64(x21) + 0xB8) + 0x8) = value;
            return;
        }

        // RVA: 0x1D63588 Offset: 0x1D63588
        public static int get_WidthPixels()
        {
            if ((*(0x3B09C85) & 1) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Android.AndroidDisplayMetrics));
                goto L_1D635B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Android.AndroidDisplayMetrics));
            *(0x3B09C85) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Android.AndroidDisplayMetrics));
            L_1D635B8:
            return MEM32(MEM64(MEM64(x20) + 0xB8) + 0xC);
        }

        // RVA: 0x1D635D0 Offset: 0x1D635D0
        private static void set_WidthPixels(int value)
        {
            if ((*(0x3B09C86) & 1) != 0) {
                x19 = value;
                x21 = &slot(typeof(Pixelfactor.IP.Android.AndroidDisplayMetrics));
                goto L_1D63604;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Android.AndroidDisplayMetrics));
            *(0x3B09C86) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Android.AndroidDisplayMetrics));
            L_1D63604:
            MEM32(MEM64(MEM64(x21) + 0xB8) + 0xC) = value;
            return;
        }

        // RVA: 0x1D6361C Offset: 0x1D6361C
        public static float get_ScaledDensity()
        {
            if ((*(0x3B09C87) & 1) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Android.AndroidDisplayMetrics));
                goto L_1D6364C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Android.AndroidDisplayMetrics));
            *(0x3B09C87) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Android.AndroidDisplayMetrics));
            L_1D6364C:
            return x0;
        }

        // RVA: 0x1D63664 Offset: 0x1D63664
        private static void set_ScaledDensity(float value)
        {
            if ((*(0x3B09C88) & 1) != 0) {
                f8 = f0;
                x20 = &slot(typeof(Pixelfactor.IP.Android.AndroidDisplayMetrics));
                goto L_1D6369C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Android.AndroidDisplayMetrics));
            *(0x3B09C88) = 1;
            f8 = f0;
            x20 = &slot(typeof(Pixelfactor.IP.Android.AndroidDisplayMetrics));
            L_1D6369C:
            MEM32(MEM64(MEM64(x20) + 0xB8) + 0x10) = f8;
            return;
        }

        // RVA: 0x1D636B8 Offset: 0x1D636B8
        public static float get_XDPI()
        {
            if ((*(0x3B09C89) & 1) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Android.AndroidDisplayMetrics));
                goto L_1D636E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Android.AndroidDisplayMetrics));
            *(0x3B09C89) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Android.AndroidDisplayMetrics));
            L_1D636E8:
            return x0;
        }

        // RVA: 0x1D63700 Offset: 0x1D63700
        private static void set_XDPI(float value)
        {
            if ((*(0x3B09C8A) & 1) != 0) {
                f8 = f0;
                x20 = &slot(typeof(Pixelfactor.IP.Android.AndroidDisplayMetrics));
                goto L_1D63738;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Android.AndroidDisplayMetrics));
            *(0x3B09C8A) = 1;
            f8 = f0;
            x20 = &slot(typeof(Pixelfactor.IP.Android.AndroidDisplayMetrics));
            L_1D63738:
            MEM32(MEM64(MEM64(x20) + 0xB8) + 0x14) = f8;
            return;
        }

        // RVA: 0x1D63754 Offset: 0x1D63754
        public static float get_YDPI()
        {
            if ((*(0x3B09C8B) & 1) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Android.AndroidDisplayMetrics));
                goto L_1D63784;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Android.AndroidDisplayMetrics));
            *(0x3B09C8B) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Android.AndroidDisplayMetrics));
            L_1D63784:
            return x0;
        }

        // RVA: 0x1D6379C Offset: 0x1D6379C
        private static void set_YDPI(float value)
        {
            if ((*(0x3B09C8C) & 1) != 0) {
                f8 = f0;
                x20 = &slot(typeof(Pixelfactor.IP.Android.AndroidDisplayMetrics));
                goto L_1D637D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Android.AndroidDisplayMetrics));
            *(0x3B09C8C) = 1;
            f8 = f0;
            x20 = &slot(typeof(Pixelfactor.IP.Android.AndroidDisplayMetrics));
            L_1D637D4:
            MEM32(MEM64(MEM64(x20) + 0xB8) + 0x18) = f8;
            return;
        }

        // RVA: 0x1D637F0 Offset: 0x1D637F0
        public static float get_PhysicalHeight()
        {
            if (*(0x3B09C8E) != 0) goto L_1D63818;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Android.AndroidDisplayMetrics));
            *(0x3B09C8E) = 1;
            L_1D63818:
            if (*(0x3B09C8F) != 0) {
                x20 = MEM32(MEM64(typeof(Pixelfactor.IP.Android.AndroidDisplayMetrics) + 0xB8) + 0x8);
                x8 = MEM64(typeof(Pixelfactor.IP.Android.AndroidDisplayMetrics) + 0xB8);
                goto L_1D63850;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Android.AndroidDisplayMetrics));
            *(0x3B09C8F) = 1;
            x20 = MEM32(MEM64(typeof(Pixelfactor.IP.Android.AndroidDisplayMetrics) + 0xB8) + 0x8);
            x8 = MEM64(typeof(Pixelfactor.IP.Android.AndroidDisplayMetrics) + 0xB8);
            L_1D63850:
            return x0;
        }

        // RVA: 0x1D63868 Offset: 0x1D63868
        public static float get_PhysicalWidth()
        {
            if (*(0x3B09C90) != 0) goto L_1D63890;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Android.AndroidDisplayMetrics));
            *(0x3B09C90) = 1;
            L_1D63890:
            if (*(0x3B09C91) != 0) {
                x20 = MEM32(MEM64(typeof(Pixelfactor.IP.Android.AndroidDisplayMetrics) + 0xB8) + 0xC);
                x8 = MEM64(typeof(Pixelfactor.IP.Android.AndroidDisplayMetrics) + 0xB8);
                goto L_1D638C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Android.AndroidDisplayMetrics));
            *(0x3B09C91) = 1;
            x20 = MEM32(MEM64(typeof(Pixelfactor.IP.Android.AndroidDisplayMetrics) + 0xB8) + 0xC);
            x8 = MEM64(typeof(Pixelfactor.IP.Android.AndroidDisplayMetrics) + 0xB8);
            L_1D638C8:
            return x0;
        }

        // RVA: 0x1D638E0 Offset: 0x1D638E0
        public static void GetMetrics()
        {
            if ((*(0x3B09C8D) & 1) != 0) {
                x19 = 0x3b09000;
                goto L_1D63A18;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.AndroidJavaClass));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.AndroidJavaObject.Call<AndroidJavaObject>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.AndroidJavaObject.GetStatic<AndroidJavaObject>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.AndroidJavaObject.Get<int>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.AndroidJavaObject.Get<float>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.AndroidJavaObject));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Array.Empty<object>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(object[]));
            IL2CPP_RUNTIME_CLASS_INIT("ydpi" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("density" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("getWindowManager" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("getMetrics" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("com.unity3d.player.UnityPlayer" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("android.util.DisplayMetrics" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("heightPixels" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("densityDpi" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("getDefaultDisplay" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("scaledDensity" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("xdpi" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("widthPixels" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("currentActivity" /* string literal */);
            *(0x3B09C8D) = 1;
            x19 = 0x3b09000;
            L_1D63A18:
            t1 = UnityEngine.Application.get_platform();
            if (t1 != 11) goto L_1D640D4;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.AndroidJavaClass));
            if (x0 == 0) {
                x20 = &slot(typeof(UnityEngine.AndroidJavaClass));
                goto L_1D640F4;
            }
            UnityEngine.AndroidJavaClass.ctor(x0, "com.unity3d.player.UnityPlayer" /* string literal */);
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.AndroidJavaClass));
            if (x0 == 0) {
                x19 = x0;
                x20 = x0;
                goto L_1D640F8;
            }
            UnityEngine.AndroidJavaClass.ctor(x0, "android.util.DisplayMetrics" /* string literal */);
            if (MEM64(methodof(System.Array.Empty<object>()) + 0x38) != 0) {
                x19 = x0;
                x20 = x0;
                x21 = methodof(System.Array.Empty<object>());
                x23 = &slot("android.util.DisplayMetrics" /* string literal */);
                x24 = &slot(methodof(System.Array.Empty<object>()));
                x8 = MEM64(methodof(System.Array.Empty<object>()) + 0x38);
                goto L_1D63A9C;
            }
            il2cpp_helper_0xAFFFA8(methodof(System.Array.Empty<object>()));
            x19 = x0;
            x20 = x0;
            x21 = methodof(System.Array.Empty<object>());
            x23 = &slot("android.util.DisplayMetrics" /* string literal */);
            x24 = &slot(methodof(System.Array.Empty<object>()));
            x8 = MEM64(methodof(System.Array.Empty<object>()) + 0x38);
            L_1D63A9C:
            if ((MEM8(MEM64(x8 + 0x10) + 0x132) & 1) != 0) {
                x0 = MEM64(x8 + 0x10);
                goto L_1D63AAC;
            }
            il2cpp_helper_0xAFFF4C(MEM64(x8 + 0x10));
            L_1D63AAC:
            if (MEM32(x0 + 0xE0) != 0) goto L_1D63AB8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_1D63AB8:
            if ((MEM8(MEM64(MEM64(x21 + 0x38) + 0x10) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(x21 + 0x38) + 0x10);
                goto L_1D63ACC;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x21 + 0x38) + 0x10));
            L_1D63ACC:
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.AndroidJavaObject));
            if (x0 == 0) {
                x21 = x0;
                x22 = MEM64(MEM64(x0 + 0xB8));
                goto L_1D64104;
            }
            UnityEngine.AndroidJavaObject.ctor(x0, MEM64(x23), MEM64(MEM64(x0 + 0xB8)));
            t2 = UnityEngine.AndroidJavaObject.GetStatic<object>(x19, "currentActivity" /* string literal */);
            if (MEM64(MEM64(x24) + 0x38) != 0) {
                x21 = x0;
                x22 = t2;
                x23 = MEM64(x24);
                x8 = MEM64(MEM64(x24) + 0x38);
                goto L_1D63B3C;
            }
            il2cpp_helper_0xAFFFA8(MEM64(x24));
            x21 = x0;
            x22 = t2;
            x23 = MEM64(x24);
            x8 = MEM64(MEM64(x24) + 0x38);
            L_1D63B3C:
            if ((MEM8(MEM64(x8 + 0x10) + 0x132) & 1) != 0) {
                x0 = MEM64(x8 + 0x10);
                goto L_1D63B4C;
            }
            il2cpp_helper_0xAFFF4C(MEM64(x8 + 0x10));
            L_1D63B4C:
            if (MEM32(x0 + 0xE0) != 0) goto L_1D63B58;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_1D63B58:
            if ((MEM8(MEM64(MEM64(x23 + 0x38) + 0x10) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(x23 + 0x38) + 0x10);
                goto L_1D63B6C;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x23 + 0x38) + 0x10));
            L_1D63B6C:
            if (x22 == 0) goto L_1D64110;
            t3 = UnityEngine.AndroidJavaObject.Call<object>(x22, "getWindowManager" /* string literal */, MEM64(MEM64(x0 + 0xB8)));
            if (MEM64(MEM64(x24) + 0x38) != 0) {
                x23 = t3;
                x24 = MEM64(x24);
                x25 = &slot(methodof(UnityEngine.AndroidJavaObject.Call<AndroidJavaObject>()));
                x8 = MEM64(MEM64(x24) + 0x38);
                goto L_1D63BB4;
            }
            il2cpp_helper_0xAFFFA8(MEM64(x24));
            x23 = t3;
            x24 = MEM64(x24);
            x25 = &slot(methodof(UnityEngine.AndroidJavaObject.Call<AndroidJavaObject>()));
            x8 = MEM64(MEM64(x24) + 0x38);
            L_1D63BB4:
            if ((MEM8(MEM64(x8 + 0x10) + 0x132) & 1) != 0) {
                x0 = MEM64(x8 + 0x10);
                goto L_1D63BC4;
            }
            il2cpp_helper_0xAFFF4C(MEM64(x8 + 0x10));
            L_1D63BC4:
            if (MEM32(x0 + 0xE0) != 0) goto L_1D63BD0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_1D63BD0:
            if ((MEM8(MEM64(MEM64(x24 + 0x38) + 0x10) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(x24 + 0x38) + 0x10);
                goto L_1D63BE4;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x24 + 0x38) + 0x10));
            L_1D63BE4:
            if (x23 == 0) goto L_1D6411C;
            t4 = UnityEngine.AndroidJavaObject.Call<object>(x23, "getDefaultDisplay" /* string literal */, MEM64(MEM64(x0 + 0xB8)));
            il2cpp_helper_0xB0E9F0(typeof(object[]));
            if (x0 == 0) {
                x24 = x0;
                x26 = t4;
                goto L_1D64128;
            }
            il2cpp_helper_0xB0EA84(x21);
            if (x0 == 0) {
                x24 = x0;
                x26 = t4;
                goto L_1D6412C;
            }
            if (MEM32(x0 + 0x18) == 0) {
                x24 = x0;
                x26 = t4;
                goto L_1D64138;
            }
            MEM64(x0 + 0x20) = x21;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), x21);
            if (t4 == 0) {
                x24 = x0;
                x26 = t4;
                goto L_1D6413C;
            }
            UnityEngine.AndroidJavaObject.Call(t4, "getMetrics" /* string literal */, x0);
            t5 = UnityEngine.AndroidJavaObject.Get<float>(x21, "density" /* string literal */);
            if (*(0x3B09C92) != 0) {
                f8 = t5;
                x25 = &slot(methodof(UnityEngine.AndroidJavaObject.Get<float>()));
                x26 = t4;
                goto L_1D63CB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Android.AndroidDisplayMetrics));
            *(0x3B09C92) = 1;
            f8 = t5;
            x25 = &slot(methodof(UnityEngine.AndroidJavaObject.Get<float>()));
            x26 = t4;
            L_1D63CB8:
            MEM32(MEM64(typeof(Pixelfactor.IP.Android.AndroidDisplayMetrics) + 0xB8)) = f8;
            t6 = UnityEngine.AndroidJavaObject.Get<int>(x21, "densityDpi" /* string literal */);
            if (*(0x3B09C93) != 0) {
                x24 = t6;
                x27 = &slot(typeof(Pixelfactor.IP.Android.AndroidDisplayMetrics));
                goto L_1D63D10;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Android.AndroidDisplayMetrics));
            *(0x3B09C93) = 1;
            x24 = t6;
            x27 = &slot(typeof(Pixelfactor.IP.Android.AndroidDisplayMetrics));
            L_1D63D10:
            MEM32(MEM64(MEM64(x27) + 0xB8) + 0x4) = x24;
            t7 = UnityEngine.AndroidJavaObject.Get<int>(x21, "heightPixels" /* string literal */);
            if (*(0x3B09C94) != 0) {
                x24 = t7;
                goto L_1D63D58;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Android.AndroidDisplayMetrics));
            *(0x3B09C94) = 1;
            x24 = t7;
            L_1D63D58:
            MEM32(MEM64(MEM64(x27) + 0xB8) + 0x8) = x24;
            t8 = UnityEngine.AndroidJavaObject.Get<int>(x21, "widthPixels" /* string literal */);
            if (*(0x3B09C95) != 0) {
                x24 = t8;
                goto L_1D63DA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Android.AndroidDisplayMetrics));
            *(0x3B09C95) = 1;
            x24 = t8;
            L_1D63DA8:
            MEM32(MEM64(MEM64(x27) + 0xB8) + 0xC) = x24;
            t9 = UnityEngine.AndroidJavaObject.Get<float>(x21, "scaledDensity" /* string literal */);
            if (*(0x3B09C96) != 0) {
                f8 = t9;
                goto L_1D63DF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Android.AndroidDisplayMetrics));
            *(0x3B09C96) = 1;
            f8 = t9;
            L_1D63DF0:
            MEM32(MEM64(MEM64(x27) + 0xB8) + 0x10) = f8;
            t10 = UnityEngine.AndroidJavaObject.Get<float>(x21, "xdpi" /* string literal */);
            if (*(0x3B09C97) != 0) {
                f8 = t10;
                goto L_1D63E38;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Android.AndroidDisplayMetrics));
            *(0x3B09C97) = 1;
            f8 = t10;
            L_1D63E38:
            MEM32(MEM64(MEM64(x27) + 0xB8) + 0x14) = f8;
            t11 = UnityEngine.AndroidJavaObject.Get<float>(x21, "ydpi" /* string literal */);
            if (*(0x3B09C98) != 0) {
                f8 = t11;
                goto L_1D63E80;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Android.AndroidDisplayMetrics));
            *(0x3B09C98) = 1;
            f8 = t11;
            L_1D63E80:
            MEM32(MEM64(MEM64(x27) + 0xB8) + 0x18) = f8;
            x24 = 0;
            L_1D63E90:
            if (MEM16(MEM64(x26) + 0x12A) == 0) {
                x1 = local_b0;
                goto L_1D63EC0;
            }
            x1 = local_b0;
            x10 = (MEM64(MEM64(x26) + 0xB0) + 8);
            x8 = MEM64(x26);
            x9 = MEM16(MEM64(x26) + 0x12A);
            L_1D63EA8:
            if (MEM64(x10 - 0x8) == x1) goto L_1D63ED0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D63EA8;
            }
            L_1D63EC0:
            il2cpp_helper_0xB00148(x26);
            goto L_1D63EDC;
            L_1D63ED0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D63EDC:
            t12 = INDIRECT_CALL(MEM64(x0))(x26, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            x0 = t12;
            L_1D63EE8:
            if (x24 != 0) goto L_1D64148;
            if (x23 == 0) {
                x26 = 0;
                goto L_1D63F4C;
            }
            x26 = 0;
            L_1D63EF4:
            if (MEM16(MEM64(x23) + 0x12A) == 0) {
                x1 = local_b0;
                goto L_1D63F24;
            }
            x1 = local_b0;
            x10 = (MEM64(MEM64(x23) + 0xB0) + 8);
            x8 = MEM64(x23);
            x9 = MEM16(MEM64(x23) + 0x12A);
            L_1D63F0C:
            if (MEM64(x10 - 0x8) == x1) goto L_1D63F34;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D63F0C;
            }
            L_1D63F24:
            il2cpp_helper_0xB00148(x23);
            goto L_1D63F40;
            L_1D63F34:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D63F40:
            t13 = INDIRECT_CALL(MEM64(x0))(x23, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            x0 = t13;
            L_1D63F4C:
            if (x26 != 0) goto L_1D64140;
            if (x22 == 0) {
                x23 = 0;
                goto L_1D63FB0;
            }
            x23 = 0;
            L_1D63F58:
            if (MEM16(MEM64(x22) + 0x12A) == 0) {
                x1 = local_b0;
                goto L_1D63F88;
            }
            x1 = local_b0;
            x10 = (MEM64(MEM64(x22) + 0xB0) + 8);
            x8 = MEM64(x22);
            x9 = MEM16(MEM64(x22) + 0x12A);
            L_1D63F70:
            if (MEM64(x10 - 0x8) == x1) goto L_1D63F98;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D63F70;
            }
            L_1D63F88:
            il2cpp_helper_0xB00148(x22);
            goto L_1D63FA4;
            L_1D63F98:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D63FA4:
            t14 = INDIRECT_CALL(MEM64(x0))(x22, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            x0 = t14;
            L_1D63FB0:
            if (x23 != 0) goto L_1D64120;
            x22 = 0;
            L_1D63FB8:
            if (MEM16(MEM64(x21) + 0x12A) == 0) {
                x1 = local_b0;
                goto L_1D63FE8;
            }
            x1 = local_b0;
            x10 = (MEM64(MEM64(x21) + 0xB0) + 8);
            x8 = MEM64(x21);
            x9 = MEM16(MEM64(x21) + 0x12A);
            L_1D63FD0:
            if (MEM64(x10 - 0x8) == x1) goto L_1D63FF8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D63FD0;
            }
            L_1D63FE8:
            il2cpp_helper_0xB00148(x21);
            goto L_1D64004;
            L_1D63FF8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D64004:
            t15 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (x22 != 0) goto L_1D64114;
            x0 = t15;
            x21 = 0;
            L_1D64018:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = local_b0;
                goto L_1D64048;
            }
            x1 = local_b0;
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_1D64030:
            if (MEM64(x10 - 0x8) == x1) goto L_1D64058;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D64030;
            }
            L_1D64048:
            il2cpp_helper_0xB00148(x20);
            goto L_1D64064;
            L_1D64058:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D64064:
            t16 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (x21 != 0) goto L_1D64108;
            x0 = t16;
            x20 = 0;
            L_1D64078:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = local_b0;
                goto L_1D640A8;
            }
            x1 = local_b0;
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D64090:
            if (MEM64(x10 - 0x8) == x1) goto L_1D640B8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D64090;
            }
            L_1D640A8:
            il2cpp_helper_0xB00148(x19);
            goto L_1D640C4;
            L_1D640B8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D640C4:
            t17 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (x20 != 0) goto L_1D640FC;
            L_1D640D4:
            return;
            L_1D640F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D640F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D640FC:
            il2cpp_helper_0xAF5570(x20);
            L_1D64104:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D64108:
            il2cpp_helper_0xAF5570(x21);
            L_1D64110:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D64114:
            il2cpp_helper_0xAF5570(x22);
            L_1D6411C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D64120:
            il2cpp_helper_0xAF5570(x23);
            L_1D64128:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D6412C:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
            L_1D64138:
            il2cpp_helper_0xB0EBC8(x0);
            L_1D6413C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D64140:
            il2cpp_helper_0xAF5570(x26);
            L_1D64148:
            il2cpp_helper_0xAF5570(x24);
            goto L_1D641CC;
            L_1D641CC:
            if (x1 != 1) {
                x25 = x1;
                x27 = x0;
                goto L_1D641FC;
            }
            t18 = __cxa_begin_catch(x0);
            t19 = __cxa_end_catch(t18);
            if (x26 != 0) {
                x0 = t19;
                x24 = MEM64(t18);
                goto L_1D63E90;
            }
            x0 = t19;
            x24 = MEM64(t18);
            goto L_1D63EE8;
            L_1D641FC:
            if (x26 == 0) {
                x24 = 0;
                goto L_1D64264;
            }
            if (MEM16(MEM64(x26) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                x24 = 0;
                goto L_1D6423C;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x26) + 0xB0) + 8);
            x24 = 0;
            x8 = MEM64(x26);
            x9 = MEM16(MEM64(x26) + 0x12A);
            L_1D64224:
            if (MEM64(x10 - 0x8) == x1) goto L_1D6424C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D64224;
            }
            L_1D6423C:
            il2cpp_helper_0xB00148(x26);
            goto L_1D64258;
            L_1D6424C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D64258:
            t20 = INDIRECT_CALL(MEM64(x0))(x26, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            x0 = t20;
            L_1D64264:
            if (x24 != 0) goto L_1D64544;
            if (x25 != 1) goto L_1D64290;
            t21 = __cxa_begin_catch(x27);
            t22 = __cxa_end_catch(t21);
            if (x23 != 0) {
                x0 = t22;
                x26 = MEM64(t21);
                goto L_1D63EF4;
            }
            x0 = t22;
            x26 = MEM64(t21);
            goto L_1D63F4C;
            L_1D64290:
            if (x23 == 0) {
                x26 = 0;
                goto L_1D642F8;
            }
            if (MEM16(MEM64(x23) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                x26 = 0;
                goto L_1D642D0;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x23) + 0xB0) + 8);
            x26 = 0;
            x8 = MEM64(x23);
            x9 = MEM16(MEM64(x23) + 0x12A);
            L_1D642B8:
            if (MEM64(x10 - 0x8) == x1) goto L_1D642E0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D642B8;
            }
            L_1D642D0:
            il2cpp_helper_0xB00148(x23);
            goto L_1D642EC;
            L_1D642E0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D642EC:
            t23 = INDIRECT_CALL(MEM64(x0))(x23, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            x0 = t23;
            L_1D642F8:
            if (x26 != 0) goto L_1D6454C;
            if (x25 != 1) goto L_1D64324;
            t24 = __cxa_begin_catch(x27);
            t25 = __cxa_end_catch(t24);
            if (x22 != 0) {
                x0 = t25;
                x23 = MEM64(t24);
                goto L_1D63F58;
            }
            x0 = t25;
            x23 = MEM64(t24);
            goto L_1D63FB0;
            L_1D64324:
            if (x22 == 0) {
                x23 = 0;
                goto L_1D6438C;
            }
            if (MEM16(MEM64(x22) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                x23 = 0;
                goto L_1D64364;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x22) + 0xB0) + 8);
            x23 = 0;
            x8 = MEM64(x22);
            x9 = MEM16(MEM64(x22) + 0x12A);
            L_1D6434C:
            if (MEM64(x10 - 0x8) == x1) goto L_1D64374;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D6434C;
            }
            L_1D64364:
            il2cpp_helper_0xB00148(x22);
            goto L_1D64380;
            L_1D64374:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D64380:
            t26 = INDIRECT_CALL(MEM64(x0))(x22, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            x0 = t26;
            L_1D6438C:
            if (x23 != 0) goto L_1D64554;
            if (x25 != 1) goto L_1D643B4;
            t27 = __cxa_begin_catch(x27);
            t28 = __cxa_end_catch(t27);
            x0 = t28;
            x22 = MEM64(t27);
            goto L_1D63FB8;
            L_1D643B4:
            x22 = 0;
            L_1D643B8:
            if (MEM16(MEM64(x21) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_1D643F0;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x21) + 0xB0) + 8);
            x8 = MEM64(x21);
            x9 = MEM16(MEM64(x21) + 0x12A);
            L_1D643D8:
            if (MEM64(x10 - 0x8) == x1) goto L_1D64400;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D643D8;
            }
            L_1D643F0:
            il2cpp_helper_0xB00148(x21);
            goto L_1D6440C;
            L_1D64400:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D6440C:
            t29 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (x22 != 0) goto L_1D64564;
            if (x25 != 1) {
                x0 = t29;
                goto L_1D64440;
            }
            t30 = __cxa_begin_catch(x27);
            t31 = __cxa_end_catch(t30);
            x0 = t31;
            x21 = MEM64(t30);
            goto L_1D64018;
            L_1D64440:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                x21 = 0;
                goto L_1D6447C;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x21 = 0;
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_1D64464:
            if (MEM64(x10 - 0x8) == x1) goto L_1D6448C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D64464;
            }
            L_1D6447C:
            il2cpp_helper_0xB00148(x20);
            goto L_1D64498;
            L_1D6448C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D64498:
            t32 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (x21 != 0) goto L_1D6455C;
            if (x25 != 1) {
                x0 = t32;
                goto L_1D644CC;
            }
            t33 = __cxa_begin_catch(x27);
            t34 = __cxa_end_catch(t33);
            x0 = t34;
            x20 = MEM64(t33);
            goto L_1D64078;
            L_1D644CC:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                x20 = 0;
                goto L_1D64508;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x20 = 0;
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1D644F0:
            if (MEM64(x10 - 0x8) == x1) goto L_1D64518;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D644F0;
            }
            L_1D64508:
            il2cpp_helper_0xB00148(x19);
            goto L_1D64524;
            L_1D64518:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D64524:
            t35 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (x20 != 0) goto L_1D6453C;
            _Unwind_Resume(x27);
            L_1D6453C:
            il2cpp_helper_0xAF5570(x20);
            L_1D64544:
            il2cpp_helper_0xAF5570(x24);
            L_1D6454C:
            il2cpp_helper_0xAF5570(x26);
            L_1D64554:
            il2cpp_helper_0xAF5570(x23);
            L_1D6455C:
            il2cpp_helper_0xAF5570(x21);
            L_1D64564:
            il2cpp_helper_0xAF5570(x22);
            x25 = x1;
            x27 = x0;
            goto L_1D643B8;
        }
    }
}
