// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Scratchcard.Model
// TypeDefIndex: 976
// ============================================================================
namespace Pixelfactor.IP.Scratchcard.Model
{
    public class ScratchcardGenerator : MonoBehaviour
    {
        // ---- Methods ----

        // RVA: 0x1ED1B14 Offset: 0x1ED1B14
        public ScratchcardPrize[] Generate(Random random, ScratchcardPrize winningPrize, ScratchcardPrize[] allPrizes, int slotCount = 9, int matchingSlotsToWin = 3)
        {
            if ((*(0x3B0A8A5) & 1) != 0) {
                x19 = allPrizes;
                x2 = winningPrize;
                x20 = winningPrize;
                x21 = random;
                x22 = &slot(typeof(System.Collections.Generic.List<int>));
                x24 = matchingSlotsToWin;
                x25 = slotCount;
                x26 = &slot(typeof(Pixelfactor.IP.Scratchcard.Model.ScratchcardPrize[]));
                x3 = allPrizes;
                x4 = slotCount;
                x5 = matchingSlotsToWin;
                goto L_1ED1BDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Count<ScratchcardPrize>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ScratchcardPrize, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<int>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<int>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<int>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Scratchcard.Model.ScratchcardPrize[]));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Scratchcard.Model.ScratchcardGenerator.<>c__DisplayClass0_0.<Generate>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Scratchcard.Model.ScratchcardGenerator.<>c__DisplayClass0_0));
            *(0x3B0A8A5) = 1;
            x22 = &slot(typeof(System.Collections.Generic.List<int>));
            x26 = &slot(typeof(Pixelfactor.IP.Scratchcard.Model.ScratchcardPrize[]));
            L_1ED1BDC:
            il2cpp_helper_0xB0E9F0(MEM64(x26));
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1ED1E4C;
            System.Collections.Generic.List<int>.ctor(x0);
            if (slotCount < 1) {
                x22 = x0;
                x23 = x0;
                goto L_1ED1C84;
            }
            x22 = x0;
            x23 = x0;
            x26 = 0;
            x27 = &slot(methodof(System.Collections.Generic.List<int>.Add()));
            L_1ED1C24:
            MEM32(x23 + 0x1C) = (MEM32(x23 + 0x1C) + 1);
            if (MEM64(x23 + 0x10) == 0) goto L_1ED1E4C;
            if (MEM64(x23 + 0x18) >= MEM32(MEM64(x23 + 0x10) + 0x18)) {
                x9 = MEM64(x27);
                goto L_1ED1C60;
            }
            MEM32(x23 + 0x18) = (MEM64(x23 + 0x18) + 1);
            MEM32((MEM64(x23 + 0x10) + MEM64(x23 + 0x18)) + 0x20) = x26;
            goto L_1ED1C78;
            L_1ED1C60:
            System.Collections.Generic.List<int>.AddWithResize(x23, x26);
            L_1ED1C78:
            if (slotCount != (x26 + 1)) {
                x26 = (x26 + 1);
                goto L_1ED1C24;
            }
            L_1ED1C84:
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x27 = &slot(typeof(UnityEngine.Object));
                goto L_1ED1C9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x27 = &slot(typeof(UnityEngine.Object));
            L_1ED1C9C:
            t1 = UnityEngine.Object.op_Inequality(winningPrize, 0);
            if ((t1 & 1) == 0) goto L_1ED1CE8;
            if (winningPrize == 0) {
                x0 = t1;
                goto L_1ED1E4C;
            }
            if (MEM32(winningPrize + 0x18) < 1) goto L_1ED1CE8;
            if (matchingSlotsToWin < 1) goto L_1ED1CE8;
            x25 = matchingSlotsToWin;
            L_1ED1CCC:
            Pixelfactor.IP.Scratchcard.Model.ScratchcardGenerator.PopulateRandomSlotAndRemoveFromQueue(random, winningPrize, x22, x23);
            if (matchingSlotsToWin != 1) {
                x25 = (matchingSlotsToWin - 1);
                goto L_1ED1CCC;
            }
            L_1ED1CE8:
            if (MEM32(x23 + 0x18) < 1) goto L_1ED1E2C;
            x28 = &slot(typeof(Pixelfactor.IP.Scratchcard.Model.ScratchcardGenerator.<>c__DisplayClass0_0));
            L_1ED1D00:
            il2cpp_helper_0xB0EBB0(MEM64(x28));
            if (x0 == 0) goto L_1ED1E4C;
            System.Object.ctor(x0);
            if (allPrizes == 0) goto L_1ED1E4C;
            if (random == 0) goto L_1ED1E4C;
            t2 = INDIRECT_CALL(MEM64(MEM64(random) + 0x198))(random, 0, MEM32(allPrizes + 0x18), MEM64(MEM64(random) + 0x1A0), x4, x5, x6, x7);
            if (t2 >= MEM32(allPrizes + 0x18)) {
                x0 = t2;
                goto L_1ED1E50;
            }
            MEM64(x0 + 0x10) = MEM64((allPrizes + t2) + 0x20);
            IL2CPP_WRITE_BARRIER((x0 + 0x10), MEM64((allPrizes + t2) + 0x20));
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x24 = x0;
                x25 = (x0 + 0x10);
                x26 = MEM64((x0 + 0x10));
                goto L_1ED1D70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x24 = x0;
            x25 = (x0 + 0x10);
            x26 = MEM64((x0 + 0x10));
            L_1ED1D70:
            t3 = UnityEngine.Object.op_Inequality(x26, 0);
            if ((t3 & 1) == 0) goto L_1ED1E20;
            if (MEM64(x25) == 0) {
                x0 = t3;
                goto L_1ED1E4C;
            }
            if (MEM32(MEM64(x25) + 0x18) < 1) goto L_1ED1E20;
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x26 = MEM64(x25);
                goto L_1ED1DA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x26 = MEM64(x25);
            L_1ED1DA8:
            t4 = UnityEngine.Object.op_Inequality(winningPrize, x26);
            if ((t4 & 1) == 0) goto L_1ED1E20;
            il2cpp_helper_0xB0EBB0(typeof(System.Func<ScratchcardPrize, bool>));
            if (x0 == 0) goto L_1ED1E4C;
            System.Func<object, bool>.ctor(x0, x24, methodof(Pixelfactor.IP.Scratchcard.Model.ScratchcardGenerator.<>c__DisplayClass0_0.<Generate>b__0()));
            t5 = System.Linq.Enumerable.Count<object>(x22, x0);
            if (t5 >= x29) goto L_1ED1E20;
            Pixelfactor.IP.Scratchcard.Model.ScratchcardGenerator.PopulateRandomSlotAndRemoveFromQueue(random, MEM64(x25), x22, x23);
            L_1ED1E20:
            if (MEM32(x23 + 0x18) >= 1) goto L_1ED1D00;
            L_1ED1E2C:
            return x22;
            L_1ED1E4C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1ED1E50:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x1ED2634 Offset: 0x1ED2634
        private static void PopulateRandomSlotAndRemoveFromQueue(Random random, ScratchcardPrize winningPrize, ScratchcardPrize[] slots, List<int> queue)
        {
            if ((*(0x3B0A8A6) & 1) != 0) {
                x0 = random;
                x1 = winningPrize;
                x19 = queue;
                x2 = slots;
                x20 = winningPrize;
                x21 = slots;
                x22 = random;
                x3 = queue;
                goto L_1ED268C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<int>.RemoveAt()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<int>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<int>.get_Item()));
            *(0x3B0A8A6) = 1;
            L_1ED268C:
            if (queue == 0) goto L_1ED272C;
            if (random == 0) goto L_1ED272C;
            t1 = INDIRECT_CALL(MEM64(MEM64(random) + 0x198))(random, 0, MEM32(queue + 0x18), MEM64(MEM64(random) + 0x1A0), x4, x5, x6, x7);
            t2 = System.Collections.Generic.List<int>.get_Item(queue, t1);
            if (slots == 0) {
                x0 = t2;
                goto L_1ED272C;
            }
            if (winningPrize == 0) {
                x0 = t2;
                x22 = t1;
                x23 = t2;
                goto L_1ED26E8;
            }
            il2cpp_helper_0xB0EA84(winningPrize);
            if (x0 == 0) goto L_1ED2734;
            x22 = t1;
            x23 = t2;
            L_1ED26E8:
            if (x23 >= MEM32(slots + 0x18)) goto L_1ED2730;
            MEM64((slots + x23) + 0x20) = winningPrize;
            IL2CPP_WRITE_BARRIER(((slots + x23) + 0x20), winningPrize);
            System.Collections.Generic.List<int>.RemoveAt(queue, x22); // tail call
            return;
            L_1ED272C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1ED2730:
            il2cpp_helper_0xB0EBC8(x0);
            L_1ED2734:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x1ED2748 Offset: 0x1ED2748
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
