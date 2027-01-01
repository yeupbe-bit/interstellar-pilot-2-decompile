// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Scratchcard.Model
// TypeDefIndex: 974
// ============================================================================
namespace Pixelfactor.IP.Scratchcard.Model
{
    public class ScratchcardDrawer : MonoBehaviour
    {
        // ---- Methods ----

        // RVA: 0x1ED1894 Offset: 0x1ED1894
        public ScratchcardPrize Draw(ScratchcardSetup setup, Random random)
        {
            if ((*(0x3B0A8A3) & 1) != 0) {
                x0 = this;
                x1 = setup;
                x19 = random;
                x2 = random;
                x21 = setup;
                goto L_1ED1924;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderBy<ScratchcardPrize, int>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<ScratchcardPrize>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ScratchcardPrize, int>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ScratchcardPrize>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ScratchcardPrize>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(float[]));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Scratchcard.Model.ScratchcardDrawer.<>c.<Draw>b__0_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Scratchcard.Model.ScratchcardDrawer.<>c));
            *(0x3B0A8A3) = 1;
            L_1ED1924:
            if (setup == 0) goto L_1ED1B0C;
            if (MEM64(setup + 0x18) == 0) goto L_1ED1B0C;
            il2cpp_helper_0xB0E9F0(typeof(float[]));
            if (MEM32(typeof(Pixelfactor.IP.Scratchcard.Model.ScratchcardDrawer.<>c) + 0xE0) != 0) {
                x20 = x0;
                x22 = MEM64(setup + 0x18);
                x25 = &slot(typeof(Pixelfactor.IP.Scratchcard.Model.ScratchcardDrawer.<>c));
                x8 = typeof(Pixelfactor.IP.Scratchcard.Model.ScratchcardDrawer.<>c);
                goto L_1ED196C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Scratchcard.Model.ScratchcardDrawer.<>c));
            x20 = x0;
            x22 = MEM64(setup + 0x18);
            x25 = &slot(typeof(Pixelfactor.IP.Scratchcard.Model.ScratchcardDrawer.<>c));
            x8 = typeof(Pixelfactor.IP.Scratchcard.Model.ScratchcardDrawer.<>c);
            L_1ED196C:
            if (MEM64(MEM64(x8 + 0xB8) + 0x8) != 0) {
                x23 = MEM64(MEM64(x8 + 0xB8) + 0x8);
                goto L_1ED19D8;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x23 = &slot(typeof(System.Func<ScratchcardPrize, int>));
                goto L_1ED1994;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x23 = &slot(typeof(System.Func<ScratchcardPrize, int>));
            x8 = MEM64(x25);
            L_1ED1994:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1ED1B0C;
            System.Func<object, int>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.Scratchcard.Model.ScratchcardDrawer.<>c.<Draw>b__0_0()));
            MEM64(MEM64(MEM64(x25) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x25) + 0xB8) + 0x8), x0);
            x23 = x0;
            L_1ED19D8:
            t1 = System.Linq.Enumerable.OrderBy<object, int>(x22, x23);
            t2 = System.Linq.Enumerable.ToList<object>(t1);
            t3 = Pixelfactor.IP.Scratchcard.Model.ScratchcardSetup.get_NumTickets(setup);
            if (t2 == 0) {
                x0 = t3;
                goto L_1ED1B0C;
            }
            if (MEM32(t2 + 0x18) < 1) {
                x0 = t3;
                x22 = t2;
                x23 = &slot(methodof(System.Collections.Generic.List<ScratchcardPrize>.get_Item()));
                goto L_1ED1A74;
            }
            f8 = (float)(t3);
            x21 = 0;
            x22 = t2;
            x23 = &slot(methodof(System.Collections.Generic.List<ScratchcardPrize>.get_Item()));
            x24 = (x20 + 0x20);
            L_1ED1A30:
            t4 = System.Collections.Generic.List<object>.get_Item(x22, x21);
            if (t4 == 0) {
                x0 = t4;
                goto L_1ED1B0C;
            }
            if (x20 == 0) {
                x0 = t4;
                goto L_1ED1B0C;
            }
            if (x21 >= MEM32(x20 + 0x18)) {
                x0 = t4;
                goto L_1ED1B10;
            }
            MEM32(x24) = ((float)(MEM32(t4 + 0x1C)) / f8);
            if ((x21 + 1) < MEM64(x22 + 0x18)) {
                x21 = (x21 + 1);
                goto L_1ED1A30;
            }
            x0 = t4;
            L_1ED1A74:
            if (random == 0) goto L_1ED1B0C;
            t5 = INDIRECT_CALL(MEM64(MEM64(random) + 0x1B8))(random, MEM64(MEM64(random) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (x20 == 0) {
                x0 = t5;
                goto L_1ED1B0C;
            }
            if (MEM32(x20 + 0x18) == 0) {
                x0 = t5;
                goto L_1ED1B10;
            }
            if (MEM32(x20 + 0x20) <= ((int)(f0))) {
                f0 = ((int)(f0));
                f1 = MEM32(x20 + 0x20);
                x0 = t5;
                x8 = MEM32(x20 + 0x18);
                goto L_1ED1AAC;
            }
            goto L_1ED1AEC;
            L_1ED1AAC:
            x1 = 0;
            x10 = (int)((x8 - 1));
            x11 = 0x100000000;
            x8 = (x8 - 1);
            x9 = 0x100000000;
            L_1ED1AC0:
            if (x1 >= x10) goto L_1ED1AEC;
            if (x8 == x1) goto L_1ED1B10;
            if ((f1 + MEM32((x20 + x11) + 0x20)) <= f0) {
                f1 = (f1 + MEM32((x20 + x11) + 0x20));
                x1 = (x1 + 1);
                x11 = (x11 + x9);
                x12 = (x20 + x11);
                goto L_1ED1AC0;
            }
            L_1ED1AEC:
            return System.Collections.Generic.List<object>.get_Item(x22, (x1 + 1)); // tail call
            L_1ED1B0C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1ED1B10:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x1ED259C Offset: 0x1ED259C
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
