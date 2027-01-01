// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.Avatars.dll
// Namespace: Pixelfactor.IP.Avatars
// TypeDefIndex: 11542
// ============================================================================
namespace Pixelfactor.IP.Avatars
{
    public class AvatarColourSettings : MonoBehaviour
    {
        // ---- Fields ----
        public List<AvatarChannelColours> ChannelColours2; // 0x18
        private static List<AvatarSettingsChannelColour> channelColoursCache; // 0x0

        // ---- Methods ----

        // RVA: 0x1D64620 Offset: 0x1D64620
        internal Color GetRandomColourChannelColour(AvatarAssetColourChannel colourChannel, AvatarLayerGenderFlags genderFlags, Random random)
        {
            if ((*(0x3B09C99) & 1) != 0) {
                x1 = colourChannel;
                x19 = random;
                x2 = genderFlags;
                x21 = genderFlags;
                x22 = this;
                x23 = colourChannel;
                x24 = &slot(typeof(Pixelfactor.IP.Avatars.AvatarColourSettings.<>c__DisplayClass2_0));
                x3 = random;
                goto L_1D646E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Avatars.AvatarColourSettings));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandomWeighted<AvatarSettingsChannelColour>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.FirstOrDefault<AvatarChannelColours>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<AvatarSettingsChannelColour>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<AvatarChannelColours, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<AvatarSettingsChannelColour, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AvatarSettingsChannelColour>.AddRange()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AvatarSettingsChannelColour>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Avatars.AvatarColourSettings.<>c__DisplayClass2_0.<GetRandomColourChannelColour>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Avatars.AvatarColourSettings.<>c__DisplayClass2_0.<GetRandomColourChannelColour>b__1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Avatars.AvatarColourSettings.<>c__DisplayClass2_0));
            *(0x3B09C99) = 1;
            x24 = &slot(typeof(Pixelfactor.IP.Avatars.AvatarColourSettings.<>c__DisplayClass2_0));
            L_1D646E0:
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_1D6486C;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = colourChannel;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), colourChannel);
            MEM32((x0 + 0x10) + 0x8) = genderFlags;
            il2cpp_helper_0xB0EBB0(typeof(System.Func<AvatarChannelColours, bool>));
            if (x0 == 0) goto L_1D6486C;
            System.Func<object, bool>.ctor(x0, x0, methodof(Pixelfactor.IP.Avatars.AvatarColourSettings.<>c__DisplayClass2_0.<GetRandomColourChannelColour>b__0()));
            t1 = System.Linq.Enumerable.FirstOrDefault<object>(this.ChannelColours2, x0);
            if (MEM32(typeof(Pixelfactor.IP.Avatars.AvatarColourSettings) + 0xE0) != 0) {
                x0 = t1;
                x20 = x0;
                x22 = t1;
                x24 = &slot(typeof(Pixelfactor.IP.Avatars.AvatarColourSettings));
                x8 = typeof(Pixelfactor.IP.Avatars.AvatarColourSettings);
                goto L_1D64780;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Avatars.AvatarColourSettings));
            x20 = x0;
            x22 = t1;
            x24 = &slot(typeof(Pixelfactor.IP.Avatars.AvatarColourSettings));
            x8 = typeof(Pixelfactor.IP.Avatars.AvatarColourSettings);
            L_1D64780:
            if (MEM64(MEM64(x8 + 0xB8)) == 0) goto L_1D6486C;
            MEM32(MEM64(MEM64(x8 + 0xB8)) + 0x18) = 0;
            MEM32(MEM64(MEM64(x8 + 0xB8)) + 0x1C) = (MEM32(MEM64(MEM64(x8 + 0xB8)) + 0x1C) + 1);
            if (MEM32(MEM64(MEM64(x8 + 0xB8)) + 0x18) < 1) {
                x2 = MEM32(MEM64(MEM64(x8 + 0xB8)) + 0x18);
                x21 = MEM64(MEM64(x8 + 0xB8));
                goto L_1D647BC;
            }
            System.Array.Clear(MEM64(MEM64(MEM64(x8 + 0xB8)) + 0x10), 0, MEM32(MEM64(MEM64(x8 + 0xB8)) + 0x18));
            x21 = MEM64(MEM64(MEM64(x24) + 0xB8));
            L_1D647BC:
            if (x22 == 0) goto L_1D6486C;
            il2cpp_helper_0xB0EBB0(typeof(System.Func<AvatarSettingsChannelColour, bool>));
            if (x0 == 0) goto L_1D6486C;
            System.Func<object, bool>.ctor(x0, x20, methodof(Pixelfactor.IP.Avatars.AvatarColourSettings.<>c__DisplayClass2_0.<GetRandomColourChannelColour>b__1()));
            t2 = System.Linq.Enumerable.Where<object>(MEM64(x22 + 0x20), x0);
            if (x21 == 0) {
                x0 = t2;
                goto L_1D6486C;
            }
            System.Collections.Generic.List<object>.AddRange(x21, t2);
            t3 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandomWeighted<object>(MEM64(MEM64(MEM64(x24) + 0xB8)), random, -1);
            if (t3 == 0) {
                x0 = t3;
                goto L_1D6486C;
            }
            return t3;
            L_1D6486C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D64878 Offset: 0x1D64878
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }

        // RVA: 0x1D64880 Offset: 0x1D64880
        private static void .cctor()
        {
            if ((*(0x3B09C9A) & 1) != 0) {
                x20 = &slot(typeof(System.Collections.Generic.List<AvatarSettingsChannelColour>));
                goto L_1D648C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Avatars.AvatarColourSettings));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AvatarSettingsChannelColour>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<AvatarSettingsChannelColour>));
            *(0x3B09C9A) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<AvatarSettingsChannelColour>));
            L_1D648C8:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1D64918;
            System.Collections.Generic.List<object>.ctor(x0, 10);
            MEM64(MEM64(typeof(Pixelfactor.IP.Avatars.AvatarColourSettings) + 0xB8)) = x0;
            IL2CPP_WRITE_BARRIER(MEM64(typeof(Pixelfactor.IP.Avatars.AvatarColourSettings) + 0xB8), x0); // tail call
            return;
            L_1D64918:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
