// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Scratchcard.UI
// TypeDefIndex: 972
// ============================================================================
namespace Pixelfactor.IP.Scratchcard.UI
{
    public class ScratchcardScreen : EngineScreen
    {
        // ---- Fields ----
        public GameObject ScratchcardPanelRoot; // 0xB8
        public GameObject ScratchcardRoot; // 0xC0
        public Faction Faction; // 0xC8
        public ScratchcardDrawer ScratchcardDrawer; // 0xD0
        public ScratchcardGenerator ScratchcardGenerator; // 0xD8
        public ScratchcardSetup ScratchcardSetup; // 0xE0
        public ScratchcardPrizeItem PrizeItemPrefab; // 0xE8
        public GameObject PrizeItemsRoot; // 0xF0
        public int SlotCount; // 0xF8
        public int MatchingSlotsToWin; // 0xFC
        public Text ResultLabel; // 0x100
        public ScratchcardOverlay Overlay; // 0x108
        public float RequiredScratchAmount; // 0x110
        private ScratchcardPrize currentPrizeResult; // 0x118
        private List<ScratchcardPrizeItem> prizeItems; // 0x120
        public Button BuyTicketButton; // 0x128
        public SineRotator ScratchcardRotator; // 0x130
        public float DelayBeforeRestartAfterGame; // 0x138
        private float timeOfGameEnd; // 0x13C

        // ---- Methods ----

        // RVA: 0x1ED1408 Offset: 0x1ED1408
        protected override void awake()
        {
            Pixelfactor.IP.UI.EngineScreen.awake(this);
        }

        // RVA: 0x1ED14B0 Offset: 0x1ED14B0
        public void GenerateScratchcard()
        {
            local_0 = 0;
            local_8 = 0;
            Pixelfactor.IP.Scratchcard.UI.ScratchcardScreen.GeneratePrizeResult(this, (sp + 8), sp);
            Pixelfactor.IP.Scratchcard.UI.ScratchcardScreen.CreateScratchcardPrizes(this, x1, 0);
            return;
        }

        // RVA: 0x1ED0C64 Offset: 0x1ED0C64
        public void Play()
        {
            Pixelfactor.IP.Scratchcard.UI.ScratchcardScreen.GenerateScratchcard(this);
            Pixelfactor.IP.Scratchcard.UI.ScratchcardScreen.Reset(this);
            Pixelfactor.IP.Scratchcard.UI.ScratchcardScreen.DeductStake(this);
            if (this.Overlay == 0) {
                x0 = this.Overlay;
                goto L_1ED0D08;
            }
            UnityEngine.Behaviour.set_enabled(this.Overlay, 1);
            if (this.BuyTicketButton == 0) {
                x0 = this.BuyTicketButton;
                goto L_1ED0D08;
            }
            t1 = UnityEngine.Component.get_gameObject(this.BuyTicketButton);
            if (t1 == 0) {
                x0 = t1;
                goto L_1ED0D08;
            }
            UnityEngine.GameObject.SetActive(t1, 0);
            if (this.PrizeItemsRoot == 0) {
                x0 = this.PrizeItemsRoot;
                goto L_1ED0D08;
            }
            t2 = UnityEngine.GameObject.get_gameObject(this.PrizeItemsRoot);
            if (t2 == 0) {
                x0 = t2;
                goto L_1ED0D08;
            }
            UnityEngine.GameObject.SetActive(t2, 1);
            if (this.ScratchcardRotator == 0) {
                x0 = this.ScratchcardRotator;
                goto L_1ED0D08;
            }
            Pixelfactor.IP.SineRotator.Reset(this.ScratchcardRotator);
            if (this.ScratchcardRotator == 0) {
                x0 = this.ScratchcardRotator;
                goto L_1ED0D08;
            }
            t3 = UnityEngine.Component.get_gameObject(this.ScratchcardRotator);
            if (t3 == 0) {
                x0 = t3;
                goto L_1ED0D08;
            }
            UnityEngine.GameObject.SetActive(t3, 0); // tail call
            return;
            L_1ED0D08:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ED14E4 Offset: 0x1ED14E4
        private void GeneratePrizeResult(out ScratchcardPrize prizeResult, out ScratchcardPrize[] prizes)
        {
            if ((*(0x3B0A89C) & 1) != 0) {
                x1 = prizeResult;
                x19 = this;
                x2 = prizes;
                x20 = prizeResult;
                x21 = prizes;
                x23 = &slot(typeof(System.Random));
                goto L_1ED1524;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Random));
            *(0x3B0A89C) = 1;
            x23 = &slot(typeof(System.Random));
            L_1ED1524:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1ED15B0;
            System.Random.ctor(x0);
            if (this.ScratchcardDrawer == 0) goto L_1ED15B0;
            t1 = Pixelfactor.IP.Scratchcard.Model.ScratchcardDrawer.Draw(x0, this.ScratchcardSetup, x0);
            MEM64(prizeResult) = t1;
            IL2CPP_WRITE_BARRIER(prizeResult, t1);
            if (this.ScratchcardSetup == 0) goto L_1ED15B0;
            if (this.ScratchcardGenerator == 0) goto L_1ED15B0;
            t2 = Pixelfactor.IP.Scratchcard.Model.ScratchcardGenerator.Generate(x0, x0, MEM64(prizeResult), MEM64(this.ScratchcardSetup + 0x18), this.SlotCount, this.MatchingSlotsToWin);
            MEM64(prizes) = t2;
            IL2CPP_WRITE_BARRIER(prizes, t2);
            this.currentPrizeResult = MEM64(prizeResult);
            IL2CPP_WRITE_BARRIER((this + 0x118), MEM64(prizeResult)); // tail call
            return;
            L_1ED15B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ED1424 Offset: 0x1ED1424
        private void Reset()
        {
            if (this.PrizeItemsRoot == 0) {
                x0 = this.PrizeItemsRoot;
                goto L_1ED14AC;
            }
            t1 = UnityEngine.GameObject.get_gameObject(this.PrizeItemsRoot);
            if (t1 == 0) {
                x0 = t1;
                goto L_1ED14AC;
            }
            UnityEngine.GameObject.SetActive(t1, 0);
            Pixelfactor.IP.Scratchcard.UI.ScratchcardScreen.PrepareOverlay(this);
            if (this.ScratchcardRotator == 0) {
                x0 = this.ScratchcardRotator;
                goto L_1ED14AC;
            }
            t2 = UnityEngine.Component.get_gameObject(this.ScratchcardRotator);
            if (t2 == 0) {
                x0 = t2;
                goto L_1ED14AC;
            }
            UnityEngine.GameObject.SetActive(t2, 1);
            if (this.ResultLabel == 0) {
                x0 = this.ResultLabel;
                goto L_1ED14AC;
            }
            t3 = UnityEngine.Component.get_gameObject(this.ResultLabel);
            if (t3 == 0) {
                x0 = t3;
                goto L_1ED14AC;
            }
            UnityEngine.GameObject.SetActive(t3, 0);
            if (this.Overlay == 0) {
                x0 = this.Overlay;
                goto L_1ED14AC;
            }
            UnityEngine.Behaviour.set_enabled(this.Overlay, 0); // tail call
            return;
            L_1ED14AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ED1E54 Offset: 0x1ED1E54
        private void PrepareOverlay()
        {
            if (this.Overlay == 0) {
                x0 = this.Overlay;
                goto L_1ED1E8C;
            }
            t1 = UnityEngine.Component.get_gameObject(this.Overlay);
            if (t1 == 0) {
                x0 = t1;
                goto L_1ED1E8C;
            }
            UnityEngine.GameObject.SetActive(t1, 1);
            if (this.Overlay == 0) {
                x0 = this.Overlay;
                goto L_1ED1E8C;
            }
            Pixelfactor.IP.Scratchcard.UI.ScratchcardOverlay.Reset(this.Overlay); // tail call
            return;
            L_1ED1E8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ED1E90 Offset: 0x1ED1E90
        protected override void update()
        {
            if ((*(0x3B0A89D) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1ED1EC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A89D) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1ED1EC4:
            Pixelfactor.IP.UI.Screens.ScreenBase.update(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.currentPrizeResult;
                goto L_1ED1EE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.currentPrizeResult;
            L_1ED1EE4:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1ED1F20;
            if (this.Overlay == 0) {
                x0 = this.Overlay;
                goto L_1ED1F6C;
            }
            t2 = Pixelfactor.IP.Scratchcard.UI.ScratchcardOverlay.get_Progress(this.Overlay);
            if (t2 <= this.RequiredScratchAmount) goto L_1ED1F60;
            Pixelfactor.IP.Scratchcard.UI.ScratchcardScreen.OnScratchcardRubbed(this); // tail call
            return;
            L_1ED1F20:
            if (this.PrizeItemsRoot == 0) {
                x0 = this.PrizeItemsRoot;
                goto L_1ED1F6C;
            }
            t3 = UnityEngine.GameObject.get_activeSelf(this.PrizeItemsRoot);
            if ((t3 & 1) == 0) goto L_1ED1F60;
            t4 = RealTime.get_time();
            if ((t4 - this.timeOfGameEnd) <= this.DelayBeforeRestartAfterGame) goto L_1ED1F60;
            Pixelfactor.IP.Scratchcard.UI.ScratchcardScreen.Reset(this); // tail call
            return;
            L_1ED1F60:
            return;
            L_1ED1F6C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ED1F70 Offset: 0x1ED1F70
        private void OnScratchcardRubbed()
        {
            t1 = RealTime.get_time();
            this.timeOfGameEnd = t1;
            Pixelfactor.IP.Scratchcard.UI.ScratchcardScreen.RecordStats(this);
            Pixelfactor.IP.Scratchcard.UI.ScratchcardScreen.ApplyWinnings(this, this.currentPrizeResult);
            Pixelfactor.IP.Scratchcard.UI.ScratchcardScreen.PopulateResultText(this, this.currentPrizeResult);
            if (this.ResultLabel == 0) {
                x0 = this.ResultLabel;
                goto L_1ED200C;
            }
            t2 = UnityEngine.Component.get_gameObject(this.ResultLabel);
            if (t2 == 0) {
                x0 = t2;
                goto L_1ED200C;
            }
            UnityEngine.GameObject.SetActive(t2, 1);
            Pixelfactor.IP.Scratchcard.UI.ScratchcardScreen.HighlightWinIfNeeded(this);
            this.currentPrizeResult = 0;
            IL2CPP_WRITE_BARRIER((this + 0x118), 0);
            if (this.BuyTicketButton == 0) {
                x0 = this.BuyTicketButton;
                goto L_1ED200C;
            }
            t3 = UnityEngine.Component.get_gameObject(this.BuyTicketButton);
            if (t3 == 0) {
                x0 = t3;
                goto L_1ED200C;
            }
            UnityEngine.GameObject.SetActive(t3, 1); // tail call
            return;
            L_1ED200C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ED2010 Offset: 0x1ED2010
        private void RecordStats()
        {
            if ((*(0x3B0A89E) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1ED2044;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A89E) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1ED2044:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.Faction;
                goto L_1ED2058;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.Faction;
            L_1ED2058:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1ED20CC;
            if (this.Faction == 0) {
                x0 = t1;
                goto L_1ED20D8;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this.Faction + 0x140);
                goto L_1ED2088;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this.Faction + 0x140);
            L_1ED2088:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1ED20CC;
            if (this.Faction == 0) {
                x0 = t2;
                goto L_1ED20D8;
            }
            if (MEM64(this.Faction + 0x140) == 0) {
                x0 = t2;
                goto L_1ED20D8;
            }
            if (this.currentPrizeResult == 0) {
                x0 = t2;
                goto L_1ED20D8;
            }
            MEM32(MEM64(this.Faction + 0x140) + 0x28) = (MEM32(MEM64(this.Faction + 0x140) + 0x28) > MEM32(this.currentPrizeResult + 0x18) ? MEM32(MEM64(this.Faction + 0x140) + 0x28) : MEM32(this.currentPrizeResult + 0x18));
            MEM32(MEM64(this.Faction + 0x140) + 0x2C) = (MEM32(MEM64(this.Faction + 0x140) + 0x2C) + 1);
            L_1ED20CC:
            return;
            L_1ED20D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ED2190 Offset: 0x1ED2190
        private void HighlightWinIfNeeded()
        {
            if ((*(0x3B0A89F) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1ED21F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ScratchcardPrizeItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ScratchcardPrizeItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ScratchcardPrizeItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ScratchcardPrizeItem>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A89F) = 1;
            L_1ED21F8:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.currentPrizeResult == 0) goto L_1ED22C0;
            if (MEM32(this.currentPrizeResult + 0x18) < 1) goto L_1ED22A4;
            if (this.prizeItems == 0) {
                x0 = this.prizeItems;
                goto L_1ED22C0;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.prizeItems);
            x0 = t1;
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<ScratchcardPrizeItem>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<ScratchcardPrizeItem>.MoveNext()));
            x25 = &slot(typeof(UnityEngine.Object));
            L_1ED2248:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1ED2298;
            }
            if (0x3b0a000 == 0) {
                x0 = t2;
                goto L_1ED22BC;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x20 = 0x3b0a000;
                x21 = *(0x3B0A028);
                x22 = this.currentPrizeResult;
                goto L_1ED2278;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x20 = 0x3b0a000;
            x21 = *(0x3B0A028);
            x22 = this.currentPrizeResult;
            L_1ED2278:
            t3 = UnityEngine.Object.op_Equality(x21, x22);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1ED2248;
            }
            Pixelfactor.IP.Scratchcard.UI.ScratchcardPrizeItem.HighlightWin(x20);
            goto L_1ED2248;
            L_1ED2298:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1ED22A4:
            return;
            L_1ED22BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1ED22C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1ED22D4;
            L_1ED22D4:
            if (x1 != 1) {
                x19 = x0;
                goto L_1ED2308;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) == 0) goto L_1ED22A4;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x19 = x0;
            L_1ED2308:
            x20 = 0;
            goto L_1ED2314;
            L_1ED2314:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1ED232C;
            _Unwind_Resume(x19);
            L_1ED232C:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1ED2160 Offset: 0x1ED2160
        private void PopulateResultText(ScratchcardPrize prize)
        {
            t1 = Pixelfactor.IP.Scratchcard.UI.ScratchcardScreen.GetResultText(this, prize);
            if (this.ResultLabel == 0) {
                x0 = t1;
                goto L_1ED218C;
            }
            goto MEM64(MEM64(this.ResultLabel) + 0x5E8); // indirect jump / switch
            L_1ED218C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ED2348 Offset: 0x1ED2348
        private string GetResultText(ScratchcardPrize prize)
        {
            if ((*(0x3B0A8A0) & 1) != 0) {
                x0 = this;
                x1 = prize;
                x19 = prize;
                goto L_1ED238C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT("You did not win this time... better luck next time!" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Congratulations, you won {0:N0} credits!" /* string literal */);
            *(0x3B0A8A0) = 1;
            L_1ED238C:
            if (prize == 0) goto L_1ED23EC;
            if (MEM32(prize + 0x18) < 1) goto L_1ED23D4;
            local_c = MEM32(prize + 0x18);
            il2cpp_helper_0xB0EA88(typeof(int));
            t1 = System.String.Format("Congratulations, you won {0:N0} credits!" /* string literal */, x0);
            x0 = t1;
            goto L_1ED23E0;
            L_1ED23D4:
            x0 = "You did not win this time... better luck next time!" /* string literal */;
            L_1ED23E0:
            return x0;
            L_1ED23EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ED15B4 Offset: 0x1ED15B4
        private void CreateScratchcardPrizes(ScratchcardPrize winningPrize, ScratchcardPrize[] prizes)
        {
            if ((*(0x3B0A8A1) & 1) != 0) {
                x0 = this;
                x1 = winningPrize;
                x19 = prizes;
                x2 = prizes;
                x20 = this;
                goto L_1ED160C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ScratchcardPrizeItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ScratchcardPrizeItem>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.InstantiateAndGetComponent<ScratchcardPrizeItem>()));
            *(0x3B0A8A1) = 1;
            L_1ED160C:
            if (this.prizeItems == 0) goto L_1ED1820;
            MEM32(this.prizeItems + 0x18) = 0;
            MEM32(this.prizeItems + 0x1C) = (MEM32(this.prizeItems + 0x1C) + 1);
            if (MEM32(this.prizeItems + 0x18) < 1) goto L_1ED1638;
            System.Array.Clear(MEM64(this.prizeItems + 0x10), 0, MEM32(this.prizeItems + 0x18));
            L_1ED1638:
            Pixelfactor.IP.UnityObjectHelper.DestroyChildren(this.PrizeItemsRoot, 1);
            if (prizes == 0) goto L_1ED1820;
            if (MEM64(prizes + 0x18) < 1) goto L_1ED1804;
            x21 = &slot(typeof(UnityEngine.Vector3));
            x22 = &slot(typeof(UnityEngine.Quaternion));
            x25 = 0;
            x26 = 0x3b06000;
            x27 = &slot(methodof(System.Collections.Generic.List<ScratchcardPrizeItem>.Add()));
            x28 = (prizes + 0x20);
            x8 = (MEM64(prizes + 0x18) & 0xffffffff);
            L_1ED1684:
            if (x25 >= x8) goto L_1ED1824;
            t1 = Pixelfactor.IP.UnityObjectHelper.InstantiateAndGetComponent<object>(this.PrizeItemPrefab, 0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1ED1820;
            }
            MEM64(t1 + 0x28) = MEM64(x28[x25]);
            IL2CPP_WRITE_BARRIER((t1 + 0x28), MEM64(x28[x25]));
            Pixelfactor.IP.Scratchcard.UI.ScratchcardPrizeItem.Refresh(t1);
            t2 = UnityEngine.Component.get_transform(t1);
            if (this.PrizeItemsRoot == 0) {
                x0 = t2;
                goto L_1ED1820;
            }
            t3 = UnityEngine.GameObject.get_transform(this.PrizeItemsRoot);
            if (t2 == 0) {
                x0 = t3;
                goto L_1ED1820;
            }
            UnityEngine.Transform.SetParent(t2, t3, 1);
            t4 = UnityEngine.Component.get_transform(t1);
            if (local_bb17 != 0) {
                x0 = t4;
                x23 = t1;
                x24 = t4;
                goto L_1ED1728;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            local_bb17 = 1;
            x23 = t1;
            x24 = t4;
            L_1ED1728:
            if (x24 == 0) goto L_1ED1820;
            UnityEngine.Transform.set_localScale(x24, 0);
            t5 = UnityEngine.Component.get_transform(x23);
            if (MEM8(x26 + 0x670) != 0) {
                x0 = t5;
                x24 = t5;
                goto L_1ED1770;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x22);
            MEM8(x26 + 0x670) = 1;
            x24 = t5;
            L_1ED1770:
            if (x24 == 0) goto L_1ED1820;
            UnityEngine.Transform.set_localRotation(x24, 0);
            if (this.prizeItems == 0) {
                x0 = this.prizeItems;
                goto L_1ED1820;
            }
            MEM32(this.prizeItems + 0x1C) = (MEM32(this.prizeItems + 0x1C) + 1);
            if (MEM64(this.prizeItems + 0x10) == 0) {
                x0 = this.prizeItems;
                goto L_1ED1820;
            }
            if (MEM64(this.prizeItems + 0x18) >= MEM32(MEM64(this.prizeItems + 0x10) + 0x18)) {
                x0 = this.prizeItems;
                x9 = MEM64(x27);
                goto L_1ED17E0;
            }
            MEM32(this.prizeItems + 0x18) = (MEM64(this.prizeItems + 0x18) + 1);
            MEM64((MEM64(this.prizeItems + 0x10) + MEM64(this.prizeItems + 0x18)) + 0x20) = x23;
            IL2CPP_WRITE_BARRIER(((MEM64(this.prizeItems + 0x10) + MEM64(this.prizeItems + 0x18)) + 0x20), x23);
            goto L_1ED17F4;
            L_1ED17E0:
            System.Collections.Generic.List<object>.AddWithResize(x0, x23);
            L_1ED17F4:
            if ((x25 + 1) < MEM32(prizes + 0x18)) {
                x25 = (x25 + 1);
                x8 = MEM32(prizes + 0x18);
                goto L_1ED1684;
            }
            L_1ED1804:
            return;
            L_1ED1820:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1ED1824:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x1ED1828 Offset: 0x1ED1828
        private void DeductStake()
        {
            t1 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (this.ScratchcardSetup == 0) {
                x0 = t1;
                goto L_1ED1890;
            }
            t2 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t2 == 0) {
                x0 = t2;
                goto L_1ED1890;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_PlayerRootUnit(t2);
            if (t1 == 0) {
                x0 = t3;
                goto L_1ED1890;
            }
            Pixelfactor.IP.Engine.EngineASX.AddCreditsToPlayerFactionWithMsg(t1, (-MEM32(this.ScratchcardSetup + 0x20)), 13, 0, t3, 0); // tail call
            return;
            L_1ED1890:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ED20DC Offset: 0x1ED20DC
        private void ApplyWinnings(ScratchcardPrize winningPrize)
        {
            if (winningPrize == 0) {
                x0 = this;
                x1 = winningPrize;
                goto L_1ED215C;
            }
            if (MEM32(winningPrize + 0x18) < 1) goto L_1ED2150;
            t1 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            t2 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t2 == 0) {
                x0 = t2;
                goto L_1ED215C;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_PlayerRootUnit(t2);
            if (t1 == 0) {
                x0 = t3;
                goto L_1ED215C;
            }
            Pixelfactor.IP.Engine.EngineASX.AddCreditsToPlayerFactionWithMsg(t1, MEM32(winningPrize + 0x18), 13, 0, t3, 0); // tail call
            return;
            L_1ED2150:
            return;
            L_1ED215C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ED23F0 Offset: 0x1ED23F0
        public void .ctor()
        {
            if ((*(0x3B0A8A2) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(System.Collections.Generic.List<ScratchcardPrizeItem>));
                goto L_1ED2430;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ScratchcardPrizeItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ScratchcardPrizeItem>));
            *(0x3B0A8A2) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<ScratchcardPrizeItem>));
            L_1ED2430:
            this.RequiredScratchAmount = 0x3f4c;
            this.SlotCount = *(0x2B42330);
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1ED2494;
            System.Collections.Generic.List<object>.ctor(x0);
            this.prizeItems = x0;
            IL2CPP_WRITE_BARRIER((this + 0x120), x0);
            this.DelayBeforeRestartAfterGame = 0x40800000;
            Pixelfactor.IP.UI.EngineScreen.ctor(this); // tail call
            return;
            L_1ED2494:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
