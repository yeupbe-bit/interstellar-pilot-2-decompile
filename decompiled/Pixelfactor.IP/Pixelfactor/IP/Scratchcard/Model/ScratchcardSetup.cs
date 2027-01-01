// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Scratchcard.Model
// TypeDefIndex: 979
// ============================================================================
namespace Pixelfactor.IP.Scratchcard.Model
{
    public class ScratchcardSetup : MonoBehaviour
    {
        // ---- Fields ----
        public ScratchcardPrize[] Prizes; // 0x18
        public int CostPerCard; // 0x20

        // ---- Methods ----

        // RVA: 0x1ED2498 Offset: 0x1ED2498
        public int get_NumTickets()
        {
            if ((*(0x3B0A8A8) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(Pixelfactor.IP.Scratchcard.Model.ScratchcardSetup.<>c));
                goto L_1ED24F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Sum<ScratchcardPrize>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ScratchcardPrize, int>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Scratchcard.Model.ScratchcardSetup.<>c.<get_NumTickets>b__3_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Scratchcard.Model.ScratchcardSetup.<>c));
            *(0x3B0A8A8) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Scratchcard.Model.ScratchcardSetup.<>c));
            L_1ED24F4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                x19 = this.Prizes;
                goto L_1ED250C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            x19 = this.Prizes;
            L_1ED250C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1ED2574;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x20 = &slot(typeof(System.Func<ScratchcardPrize, int>));
                goto L_1ED2530;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x22);
            x20 = &slot(typeof(System.Func<ScratchcardPrize, int>));
            L_1ED2530:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1ED2598;
            System.Func<object, int>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Scratchcard.Model.ScratchcardSetup.<>c.<get_NumTickets>b__3_0()));
            MEM64(MEM64(MEM64(x22) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x22) + 0xB8) + 0x8), x0);
            x20 = x0;
            L_1ED2574:
            return System.Linq.Enumerable.Sum<object>(x19, x20); // tail call
            L_1ED2598:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ED27F0 Offset: 0x1ED27F0
        public int get_TotalFund()
        {
            t1 = Pixelfactor.IP.Scratchcard.Model.ScratchcardSetup.get_NumTickets(this);
            return (this.CostPerCard * t1);
        }

        // RVA: 0x1ED280C Offset: 0x1ED280C
        public int get_TotalWinnings()
        {
            if ((*(0x3B0A8A9) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(Pixelfactor.IP.Scratchcard.Model.ScratchcardSetup.<>c));
                goto L_1ED2868;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Sum<ScratchcardPrize>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ScratchcardPrize, int>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Scratchcard.Model.ScratchcardSetup.<>c.<get_TotalWinnings>b__7_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Scratchcard.Model.ScratchcardSetup.<>c));
            *(0x3B0A8A9) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Scratchcard.Model.ScratchcardSetup.<>c));
            L_1ED2868:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                x19 = this.Prizes;
                goto L_1ED2880;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            x19 = this.Prizes;
            L_1ED2880:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1ED28E8;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x20 = &slot(typeof(System.Func<ScratchcardPrize, int>));
                goto L_1ED28A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x22);
            x20 = &slot(typeof(System.Func<ScratchcardPrize, int>));
            L_1ED28A4:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1ED290C;
            System.Func<object, int>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Scratchcard.Model.ScratchcardSetup.<>c.<get_TotalWinnings>b__7_0()));
            MEM64(MEM64(MEM64(x22) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x22) + 0xB8) + 0x10), x0);
            x20 = x0;
            L_1ED28E8:
            return System.Linq.Enumerable.Sum<object>(x19, x20); // tail call
            L_1ED290C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ED2910 Offset: 0x1ED2910
        public int get_Profit()
        {
            t1 = Pixelfactor.IP.Scratchcard.Model.ScratchcardSetup.get_NumTickets(this);
            t2 = Pixelfactor.IP.Scratchcard.Model.ScratchcardSetup.get_TotalWinnings(this);
            return ((-t2) + (this.CostPerCard * t1));
        }

        // RVA: 0x1ED2944 Offset: 0x1ED2944
        public void .ctor()
        {
            this.CostPerCard = 0x3e8;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
