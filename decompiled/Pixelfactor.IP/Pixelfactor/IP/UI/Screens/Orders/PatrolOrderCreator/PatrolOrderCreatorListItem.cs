// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator
// TypeDefIndex: 576
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator
{
    public class PatrolOrderCreatorListItem : ScrollListItem<SectorTarget>
    {
        // ---- Fields ----
        public TextMeshProUGUI PositionText; // 0x38
        public Button DeleteButton; // 0x40

        // ---- Methods ----

        // RVA: 0x21D28F4 Offset: 0x21D28F4
        public int get_Index()
        {
            if ((*(0x3B0C466) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21D2938;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorTarget>.IndexOf()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<SectorTarget>.get_ParentList()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<SectorTarget>.get_ActiveItems()));
            *(0x3B0C466) = 1;
            L_21D2938:
            if (MEM64(this + 0x20) == 0) goto L_21D2964;
            if (MEM64(MEM64(this + 0x20) + 0x40) == 0) {
                x0 = MEM64(MEM64(this + 0x20) + 0x40);
                goto L_21D2964;
            }
            return System.Collections.Generic.List<object>.IndexOf(MEM64(MEM64(this + 0x20) + 0x40), MEM64(this + 0x18)); // tail call
            L_21D2964:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21D2968 Offset: 0x21D2968
        protected override void awake()
        {
            if ((*(0x3B0C467) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<SectorTarget>.awake()));
                goto L_21D29B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.PatrolOrderCreatorListItem.DeleteButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<SectorTarget>.awake()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0C467) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<SectorTarget>.awake()));
            L_21D29B4:
            Pixelfactor.IP.UI.ScrollListItem<object>.awake(this);
            if (this.DeleteButton == 0) goto L_21D2A18;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21D2A18;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.PatrolOrderCreatorListItem.DeleteButtonClick()));
            if (MEM64(this.DeleteButton + 0xF8) == 0) goto L_21D2A18;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.DeleteButton + 0xF8), x0); // tail call
            return;
            L_21D2A18:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21D2A1C Offset: 0x21D2A1C
        private void DeleteButtonClick()
        {
            t1 = Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.PatrolOrderCreatorListItem.ParentPatrolOrderCreatorList(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_21D2A58;
            }
            if (MEM64(t1 + 0x100) == 0) goto L_21D2A50;
            goto MEM64(MEM64(t1 + 0x100) + 0x18); // indirect jump / switch
            L_21D2A50:
            return;
            L_21D2A58:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21D2A5C Offset: 0x21D2A5C
        private PatrolOrderCreatorList ParentPatrolOrderCreatorList()
        {
            if ((*(0x3B0C468) & 1) != 0) {
                x19 = this;
                goto L_21D2A94;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.PatrolOrderCreatorList));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<SectorTarget>.get_ParentList()));
            *(0x3B0C468) = 1;
            L_21D2A94:
            if (MEM64(this + 0x20) == 0) {
                x0 = MEM64(this + 0x20);
                goto L_21D2AD0;
            }
            if (MEM8(MEM64(MEM64(this + 0x20)) + 0x12C) < MEM8(typeof(Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.PatrolOrderCreatorList) + 0x12C)) {
                x0 = MEM64(this + 0x20);
                x1 = typeof(Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.PatrolOrderCreatorList);
                goto L_21D2ADC;
            }
            if (MEM64((MEM64(MEM64(MEM64(this + 0x20)) + 0xC8) + MEM8(typeof(Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.PatrolOrderCreatorList) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.PatrolOrderCreatorList)) {
                x0 = MEM64(this + 0x20);
                x1 = typeof(Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.PatrolOrderCreatorList);
                goto L_21D2ADC;
            }
            x0 = MEM64(this + 0x20);
            L_21D2AD0:
            return x0;
            L_21D2ADC:
            il2cpp_helper_0xB0EE7C(x0);
        }

        // RVA: 0x21D2AE0 Offset: 0x21D2AE0
        public override void Refresh()
        {
            if ((*(0x3B0C469) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<SectorTarget>.Refresh()));
                goto L_21D2B14;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<SectorTarget>.Refresh()));
            *(0x3B0C469) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<SectorTarget>.Refresh()));
            L_21D2B14:
            Pixelfactor.IP.UI.ScrollListItem<object>.Refresh(this);
            if (MEM64(this + 0x18) == 0) goto L_21D2B38;
            Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.PatrolOrderCreatorListItem.RefreshText(this); // tail call
            return;
            L_21D2B38:
            return;
        }

        // RVA: 0x21D2B44 Offset: 0x21D2B44
        private void RefreshText()
        {
            if ((*(0x3B0C46A) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(int));
                goto L_21D2BA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            IL2CPP_RUNTIME_CLASS_INIT("{0}. {1} - {2}" /* string literal */);
            *(0x3B0C46A) = 1;
            x21 = &slot(typeof(int));
            L_21D2BA8:
            t1 = Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.PatrolOrderCreatorListItem.get_Index(this);
            local_c = (t1 + 1);
            il2cpp_helper_0xB0EA88(MEM64(x21));
            if (MEM64(this + 0x18) == 0) goto L_21D2D0C;
            if (MEM64(MEM64(this + 0x18) + 0x30) == 0) goto L_21D2D0C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.TextFormattingHelper) + 0xE0) != 0) {
                f10 = MEM32(MEM64(this + 0x18) + 0x14);
                f8 = MEM32(MEM64(this + 0x18) + 0x18);
                f9 = MEM32(MEM64(this + 0x18) + 0x1C);
                x20 = this.PositionText;
                x21 = x0;
                x22 = MEM64(MEM64(MEM64(this + 0x18) + 0x30) + 0xB0);
                x23 = &slot("{0}. {1} - {2}" /* string literal */);
                goto L_21D2C0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            f10 = MEM32(MEM64(this + 0x18) + 0x14);
            f8 = MEM32(MEM64(this + 0x18) + 0x18);
            f9 = MEM32(MEM64(this + 0x18) + 0x1C);
            x20 = this.PositionText;
            x21 = x0;
            x22 = MEM64(MEM64(MEM64(this + 0x18) + 0x30) + 0xB0);
            x23 = &slot("{0}. {1} - {2}" /* string literal */);
            L_21D2C0C:
            t2 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatSectorPosition(0);
            t3 = System.String.Format(MEM64(x23), x21, x22, t2);
            if (x20 == 0) {
                x0 = t3;
                goto L_21D2D0C;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x558))(x20, t3, MEM64(MEM64(x20) + 0x560), x3, x4, x5, x6, x7);
            t5 = Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.PatrolOrderCreatorListItem.ParentPatrolOrderCreatorList(this);
            if (t5 == 0) {
                x0 = t5;
                goto L_21D2D0C;
            }
            if (MEM64(this + 0x18) == 0) {
                x0 = t5;
                goto L_21D2D0C;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.PositionText;
                x21 = MEM64(t5 + 0xF8);
                x22 = MEM64(MEM64(this + 0x18) + 0x30);
                goto L_21D2C94;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.PositionText;
            x21 = MEM64(t5 + 0xF8);
            x22 = MEM64(MEM64(this + 0x18) + 0x30);
            L_21D2C94:
            t6 = UnityEngine.Object.op_Equality(x21, x22);
            if ((t6 & 1) == 0) goto L_21D2CC0;
            if (x20 != 0) goto L_21D2CE0;
            x0 = t6;
            goto L_21D2D0C;
            L_21D2CC0:
            t7 = Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.PatrolOrderCreatorListItem.ParentPatrolOrderCreatorList(this);
            if (t7 == 0) {
                x0 = t7;
                goto L_21D2D0C;
            }
            if (x20 == 0) {
                x0 = t7;
                goto L_21D2D0C;
            }
            L_21D2CE0:
            t8 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x2A8))(x20, MEM64(MEM64(x20) + 0x2B0), x2, x3, x4, x5, x6, x7);
            return;
            L_21D2D0C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21D2D10 Offset: 0x21D2D10
        public void .ctor()
        {
            if ((*(0x3B0C46B) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<SectorTarget>..ctor()));
                goto L_21D2D44;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<SectorTarget>..ctor()));
            *(0x3B0C46B) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<SectorTarget>..ctor()));
            L_21D2D44:
            Pixelfactor.IP.UI.ScrollListItem<object>.ctor(this); // tail call
            return;
        }
    }
}
