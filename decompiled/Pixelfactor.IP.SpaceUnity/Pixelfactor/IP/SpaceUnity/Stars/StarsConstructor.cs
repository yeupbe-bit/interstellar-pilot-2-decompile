// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SpaceUnity.dll
// Namespace: Pixelfactor.IP.SpaceUnity.Stars
// TypeDefIndex: 11666
// ============================================================================
namespace Pixelfactor.IP.SpaceUnity.Stars
{
    public static class StarsConstructor
    {
        // ---- Methods ----

        // RVA: 0x1E61B04 Offset: 0x1E61B04
        public static void InstantiateStars(List<string> starsTexturePaths, StaticStars staticStars, Random random)
        {
            if ((*(0x3B0A3DE) & 1) != 0) {
                x0 = starsTexturePaths;
                x1 = staticStars;
                x19 = staticStars;
                x2 = random;
                x20 = starsTexturePaths;
                x21 = random;
                goto L_1E61B84;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<string>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<string>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Resources.Load<Texture2D>()));
            IL2CPP_RUNTIME_CLASS_INIT("Missing stars texture.. no resource found at path \"" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("\"" /* string literal */);
            *(0x3B0A3DE) = 1;
            L_1E61B84:
            if (starsTexturePaths == 0) goto L_1E61C90;
            if (random == 0) goto L_1E61C90;
            t1 = INDIRECT_CALL(MEM64(MEM64(random) + 0x198))(random, 0, MEM32(starsTexturePaths + 0x18), MEM64(MEM64(random) + 0x1A0), x4, x5, x6, x7);
            t2 = System.Collections.Generic.List<object>.get_Item(starsTexturePaths, t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_1E61C90;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(t2) + 0x168))(t2, MEM64(MEM64(t2) + 0x170), x2, x3, x4, x5, x6, x7);
            t4 = UnityEngine.Resources.Load<object>(t3);
            if (staticStars == 0) {
                x0 = t4;
                goto L_1E61C90;
            }
            MEM64(staticStars + 0x18) = t4;
            IL2CPP_WRITE_BARRIER((staticStars + 0x18), t4);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t3;
                x21 = MEM64((staticStars + 0x18));
                goto L_1E61C14;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t3;
            x21 = MEM64((staticStars + 0x18));
            L_1E61C14:
            t5 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t5 & 1) == 0) goto L_1E61C78;
            t6 = System.String.Concat("Missing stars texture.. no resource found at path \"" /* string literal */, x20, "\"" /* string literal */);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = t6;
                goto L_1E61C6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = t6;
            L_1E61C6C:
            UnityEngine.Debug.LogWarning(x20);
            L_1E61C78:
            Imphenzia.SpaceForUnity.StaticStars.UpdateMaterial(staticStars); // tail call
            return;
            L_1E61C90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
