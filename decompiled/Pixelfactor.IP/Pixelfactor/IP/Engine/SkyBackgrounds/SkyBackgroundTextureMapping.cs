// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.SkyBackgrounds
// TypeDefIndex: 1641
// ============================================================================
namespace Pixelfactor.IP.Engine.SkyBackgrounds
{
    public class SkyBackgroundTextureMapping : MonoBehaviour
    {
        // ---- Fields ----
        public List<SkyBackgroundTextureMappingItem> Items; // 0x18

        // ---- Methods ----

        // RVA: 0x2025840 Offset: 0x2025840
        internal string GetTextureName(string activeSceneResourceName)
        {
            if ((*(0x3B0B50F) & 1) != 0) {
                x1 = activeSceneResourceName;
                x19 = this;
                x20 = activeSceneResourceName;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.SkyBackgrounds.SkyBackgroundTextureMapping.<>c__DisplayClass1_0));
                goto L_20258DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.FirstOrDefault<string>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<SkyBackgroundTextureMappingItem, string>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<SkyBackgroundTextureMappingItem>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<SkyBackgroundTextureMappingItem, string>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<SkyBackgroundTextureMappingItem, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SkyBackgrounds.SkyBackgroundTextureMapping.<>c.<GetTextureName>b__1_1()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SkyBackgrounds.SkyBackgroundTextureMapping.<>c__DisplayClass1_0.<GetTextureName>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SkyBackgrounds.SkyBackgroundTextureMapping.<>c__DisplayClass1_0));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SkyBackgrounds.SkyBackgroundTextureMapping.<>c));
            *(0x3B0B50F) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.SkyBackgrounds.SkyBackgroundTextureMapping.<>c__DisplayClass1_0));
            L_20258DC:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_2025A34;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = activeSceneResourceName;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), activeSceneResourceName);
            if (MEM64((x0 + 0x10)) == 0) goto L_2025A20;
            il2cpp_helper_0xB0EBB0(typeof(System.Func<SkyBackgroundTextureMappingItem, bool>));
            if (x0 == 0) goto L_2025A34;
            System.Func<object, bool>.ctor(x0, x0, methodof(Pixelfactor.IP.Engine.SkyBackgrounds.SkyBackgroundTextureMapping.<>c__DisplayClass1_0.<GetTextureName>b__0()));
            t1 = System.Linq.Enumerable.Where<object>(this.Items, x0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.SkyBackgrounds.SkyBackgroundTextureMapping.<>c) + 0xE0) != 0) {
                x19 = t1;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.SkyBackgrounds.SkyBackgroundTextureMapping.<>c));
                x8 = typeof(Pixelfactor.IP.Engine.SkyBackgrounds.SkyBackgroundTextureMapping.<>c);
                goto L_2025980;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.SkyBackgrounds.SkyBackgroundTextureMapping.<>c));
            x19 = t1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.SkyBackgrounds.SkyBackgroundTextureMapping.<>c));
            x8 = typeof(Pixelfactor.IP.Engine.SkyBackgrounds.SkyBackgroundTextureMapping.<>c);
            L_2025980:
            if (MEM64(MEM64(x8 + 0xB8) + 0x8) != 0) {
                x20 = MEM64(MEM64(x8 + 0xB8) + 0x8);
                goto L_20259EC;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x20 = &slot(typeof(System.Func<SkyBackgroundTextureMappingItem, string>));
                goto L_20259A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x20 = &slot(typeof(System.Func<SkyBackgroundTextureMappingItem, string>));
            x8 = MEM64(x22);
            L_20259A8:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_2025A34;
            System.Func<object, object>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.Engine.SkyBackgrounds.SkyBackgroundTextureMapping.<>c.<GetTextureName>b__1_1()));
            MEM64(MEM64(MEM64(x22) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x22) + 0xB8) + 0x8), x0);
            x20 = x0;
            L_20259EC:
            System.Linq.Enumerable.Select<object, object>(x19, x20);
            return System.Linq.Enumerable.FirstOrDefault<object>(x0); // tail call
            L_2025A20:
            return 0;
            L_2025A34:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2025A40 Offset: 0x2025A40
        public void .ctor()
        {
            if ((*(0x3B0B510) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<SkyBackgroundTextureMappingItem>));
                goto L_2025A80;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SkyBackgroundTextureMappingItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<SkyBackgroundTextureMappingItem>));
            *(0x3B0B510) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<SkyBackgroundTextureMappingItem>));
            L_2025A80:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2025AC4;
            System.Collections.Generic.List<object>.ctor(x0);
            this.Items = x0;
            IL2CPP_WRITE_BARRIER((this + 0x18), x0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_2025AC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
