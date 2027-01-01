// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator
// TypeDefIndex: 580
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator
{
    public class PatrolOrderCreatorScreen : EngineScreen
    {
        // ---- Fields ----
        public Button UniverseMapButton; // 0xB8
        public SectorMapForm SectorMapForm; // 0xC0
        public PatrolOrderCreatorForm PatrolOrderCreatorForm; // 0xC8
        private PatrolOrderCreatorScreen.OnPatrolRouteConfirmedHandler OnPatrolRouteConfirmed; // 0xD0
        public SectorMapWaypointItem SectorMapWaypointItemPrefab; // 0xD8

        // ---- Methods ----

        // RVA: 0x21D2D80 Offset: 0x21D2D80
        public void add_OnPatrolRouteConfirmed(PatrolOrderCreatorScreen.OnPatrolRouteConfirmedHandler value)
        {
            if ((*(0x3B0C46C) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_21D2DB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.PatrolOrderCreatorScreen.OnPatrolRouteConfirmedHandler));
            *(0x3B0C46C) = 1;
            L_21D2DB4:
            x20 = (this + 0xD0);
            x21 = this.OnPatrolRouteConfirmed;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.PatrolOrderCreatorScreen.OnPatrolRouteConfirmedHandler));
            L_21D2DC0:
            t1 = System.Delegate.Combine(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_21D2DE8;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_21D2E14;
            }
            x8 = t1;
            L_21D2DE8:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_21D2DC0;
            }
            return;
            L_21D2E14:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x21D2E1C Offset: 0x21D2E1C
        public void remove_OnPatrolRouteConfirmed(PatrolOrderCreatorScreen.OnPatrolRouteConfirmedHandler value)
        {
            if ((*(0x3B0C46D) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_21D2E50;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.PatrolOrderCreatorScreen.OnPatrolRouteConfirmedHandler));
            *(0x3B0C46D) = 1;
            L_21D2E50:
            x20 = (this + 0xD0);
            x21 = this.OnPatrolRouteConfirmed;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.PatrolOrderCreatorScreen.OnPatrolRouteConfirmedHandler));
            L_21D2E5C:
            t1 = System.Delegate.Remove(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_21D2E84;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_21D2EB0;
            }
            x8 = t1;
            L_21D2E84:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_21D2E5C;
            }
            return;
            L_21D2EB0:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x21D2EB8 Offset: 0x21D2EB8
        protected override void awake()
        {
            if ((*(0x3B0C46E) & 1) != 0) {
                x19 = this;
                goto L_21D2F70;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.PatrolOrderCreatorList.DeleteSectorTargetHandler));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<SectorMapSelectionItem, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.PatrolOrderCreatorScreen.ConfirmButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.PatrolOrderCreatorScreen.IsLoopToggleValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.PatrolOrderCreatorScreen.PatrolOrderCreatorList_DeletePatrolNodeEvent()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.PatrolOrderCreatorScreen.<awake>b__8_1()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.PatrolOrderCreatorScreen.UniverseMapButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.PatrolOrderCreatorScreen.<>c.<awake>b__8_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.PatrolOrderCreatorScreen.<>c));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction<bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Events.UnityEvent<bool>.AddListener()));
            *(0x3B0C46E) = 1;
            L_21D2F70:
            Pixelfactor.IP.UI.EngineScreen.awake(this);
            if (this.PatrolOrderCreatorForm == 0) goto L_21D31C8;
            if (MEM64(this.PatrolOrderCreatorForm + 0x20) == 0) goto L_21D31C8;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21D31C8;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.PatrolOrderCreatorScreen.ConfirmButtonClick()));
            if (MEM64(MEM64(this.PatrolOrderCreatorForm + 0x20) + 0xF8) == 0) goto L_21D31C8;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(MEM64(this.PatrolOrderCreatorForm + 0x20) + 0xF8), x0);
            if (this.SectorMapForm == 0) goto L_21D31C8;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.PatrolOrderCreatorScreen.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.PatrolOrderCreatorScreen.<>c);
                x20 = MEM64(this.SectorMapForm + 0x58);
                x23 = &slot(typeof(UnityEngine.Events.UnityAction));
                x25 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.PatrolOrderCreatorScreen.<>c));
                goto L_21D2FFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.PatrolOrderCreatorScreen.<>c));
            x0 = typeof(Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.PatrolOrderCreatorScreen.<>c);
            x20 = MEM64(this.SectorMapForm + 0x58);
            x23 = &slot(typeof(UnityEngine.Events.UnityAction));
            x25 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.PatrolOrderCreatorScreen.<>c));
            L_21D2FFC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                x24 = &slot(typeof(System.Func<SectorMapSelectionItem, bool>));
                goto L_21D3064;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x24 = &slot(typeof(System.Func<SectorMapSelectionItem, bool>));
                goto L_21D3020;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x25);
            x24 = &slot(typeof(System.Func<SectorMapSelectionItem, bool>));
            L_21D3020:
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_21D31C8;
            System.Func<SectorMapSelectionItem, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.PatrolOrderCreatorScreen.<>c.<awake>b__8_0()));
            MEM64(MEM64(MEM64(x25) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x25) + 0xB8) + 0x8), x0);
            x21 = x0;
            L_21D3064:
            if (x20 == 0) goto L_21D31C8;
            MEM64(x20 + 0xE0) = x21;
            IL2CPP_WRITE_BARRIER((x20 + 0xE0), x21);
            if (this.SectorMapForm == 0) goto L_21D31C8;
            if (MEM64(this.SectorMapForm + 0x58) == 0) goto L_21D31C8;
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_21D31C8;
            System.Func<SectorMapSelectionItem, bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.PatrolOrderCreatorScreen.<awake>b__8_1()));
            if (MEM64(MEM64(this.SectorMapForm + 0x58) + 0xC0) == 0) goto L_21D31C8;
            MEM64(MEM64(MEM64(this.SectorMapForm + 0x58) + 0xC0) + 0x98) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(this.SectorMapForm + 0x58) + 0xC0) + 0x98), x0);
            if (this.PatrolOrderCreatorForm == 0) goto L_21D31C8;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.PatrolOrderCreatorList.DeleteSectorTargetHandler));
            if (x0 == 0) goto L_21D31C8;
            Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.PatrolOrderCreatorList.DeleteSectorTargetHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.PatrolOrderCreatorScreen.PatrolOrderCreatorList_DeletePatrolNodeEvent()));
            if (MEM64(this.PatrolOrderCreatorForm + 0x18) == 0) goto L_21D31C8;
            Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.PatrolOrderCreatorList.add_DeletePatrolNodeEvent(MEM64(this.PatrolOrderCreatorForm + 0x18), x0);
            if (this.UniverseMapButton == 0) goto L_21D31C8;
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_21D31C8;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.PatrolOrderCreatorScreen.UniverseMapButtonClick()));
            if (MEM64(this.UniverseMapButton + 0xF8) == 0) goto L_21D31C8;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.UniverseMapButton + 0xF8), x0);
            if (this.PatrolOrderCreatorForm == 0) goto L_21D31C8;
            if (MEM64(this.PatrolOrderCreatorForm + 0x28) == 0) goto L_21D31C8;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_21D31C8;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.PatrolOrderCreatorScreen.IsLoopToggleValueChanged()));
            if (MEM64(MEM64(this.PatrolOrderCreatorForm + 0x28) + 0x110) == 0) goto L_21D31C8;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(MEM64(this.PatrolOrderCreatorForm + 0x28) + 0x110), x0); // tail call
            return;
            L_21D31C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21D31CC Offset: 0x21D31CC
        public SectorMapWaypointItem CreateSectorMapWaypointItemWidget(SectorTarget sectorTarget, SectorTarget previousNodeTarget, SectorTarget nextNodeTarget, int nodeIndex, bool isLastNode)
        {
            if ((*(0x3B0C46F) & 1) != 0) {
                x0 = this;
                x1 = sectorTarget;
                x19 = isLastNode;
                x2 = previousNodeTarget;
                x20 = nodeIndex;
                x21 = nextNodeTarget;
                x22 = previousNodeTarget;
                x23 = sectorTarget;
                x24 = this;
                x3 = nextNodeTarget;
                x4 = nodeIndex;
                x5 = isLastNode;
                goto L_21D3214;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.CreateAndActivateItemWidget<SectorMapWaypointItem>()));
            *(0x3B0C46F) = 1;
            L_21D3214:
            if (this.SectorMapForm == 0) goto L_21D32A4;
            if (MEM64(this.SectorMapForm + 0x58) == 0) {
                x0 = MEM64(this.SectorMapForm + 0x58);
                goto L_21D32A4;
            }
            t1 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.CreateAndActivateItemWidget<object>(MEM64(this.SectorMapForm + 0x58), this.SectorMapWaypointItemPrefab, MEM64(MEM64(this.SectorMapForm + 0x58) + 0x70));
            if (t1 == 0) {
                x0 = t1;
                goto L_21D32A4;
            }
            MEM64(t1 + 0x60) = sectorTarget;
            IL2CPP_WRITE_BARRIER((t1 + 0x60), sectorTarget);
            MEM64(t1 + 0x68) = previousNodeTarget;
            IL2CPP_WRITE_BARRIER((t1 + 0x68), previousNodeTarget);
            MEM64(t1 + 0x70) = nextNodeTarget;
            IL2CPP_WRITE_BARRIER((t1 + 0x70), nextNodeTarget);
            MEM32(t1 + 0x78) = nodeIndex;
            MEM8(t1 + 0x50) = (isLastNode & 1);
            t2 = INDIRECT_CALL(MEM64(MEM64(t1) + 0x178))(t1, MEM64(MEM64(t1) + 0x180), x2, x3, x4, x5, x6, x7);
            return t1;
            L_21D32A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21D32A8 Offset: 0x21D32A8
        private void PatrolOrderCreatorList_DeletePatrolNodeEvent(PatrolOrderCreatorListItem sender, SectorTarget sectorTarget)
        {
        }

        // RVA: 0x21D336C Offset: 0x21D336C
        protected override void update()
        {
            if ((*(0x3B0C470) & 1) != 0) {
                x19 = this;
                goto L_21D33A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorTarget>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<SectorTarget>.get_ActiveItems()));
            *(0x3B0C470) = 1;
            L_21D33A4:
            Pixelfactor.IP.UI.Screens.ScreenBase.update(this);
            if (this.PatrolOrderCreatorForm == 0) goto L_21D3430;
            if (MEM64(this.PatrolOrderCreatorForm + 0x18) == 0) goto L_21D3430;
            if (MEM64(MEM64(this.PatrolOrderCreatorForm + 0x18) + 0x40) == 0) goto L_21D3430;
            if (MEM64(this.PatrolOrderCreatorForm + 0x20) == 0) {
                x0 = MEM64(this.PatrolOrderCreatorForm + 0x20);
                goto L_21D3430;
            }
            UnityEngine.UI.Selectable.set_interactable(MEM64(this.PatrolOrderCreatorForm + 0x20), (MEM32(MEM64(MEM64(this.PatrolOrderCreatorForm + 0x18) + 0x40) + 0x18) > 1 ? 1 : 0));
            if (this.PatrolOrderCreatorForm == 0) goto L_21D3430;
            if (MEM64(this.PatrolOrderCreatorForm + 0x18) == 0) goto L_21D3430;
            if (MEM64(MEM64(this.PatrolOrderCreatorForm + 0x18) + 0x40) == 0) goto L_21D3430;
            if (MEM64(this.PatrolOrderCreatorForm + 0x28) == 0) {
                x0 = MEM64(this.PatrolOrderCreatorForm + 0x28);
                goto L_21D3430;
            }
            UnityEngine.UI.Selectable.set_interactable(MEM64(this.PatrolOrderCreatorForm + 0x28), (MEM32(MEM64(MEM64(this.PatrolOrderCreatorForm + 0x18) + 0x40) + 0x18) > 1 ? 1 : 0));
            if (this.SectorMapForm == 0) {
                x0 = this.SectorMapForm;
                goto L_21D3430;
            }
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapForm.Tick(this.SectorMapForm); // tail call
            return;
            L_21D3430:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21D3434 Offset: 0x21D3434
        private void IsLoopToggleValueChanged(bool value)
        {
        }

        // RVA: 0x21D3468 Offset: 0x21D3468
        protected override void refresh()
        {
            if ((*(0x3B0C471) & 1) != 0) {
                x19 = this;
                goto L_21D3494;
            }
            IL2CPP_RUNTIME_CLASS_INIT("Create Patrol Order - " /* string literal */);
            *(0x3B0C471) = 1;
            L_21D3494:
            Pixelfactor.IP.UI.Screens.ScreenBase.refresh(this);
            if (this.SectorMapForm == 0) goto L_21D3504;
            if (MEM64(this.SectorMapForm + 0x38) == 0) goto L_21D3504;
            t1 = System.String.Concat("Create Patrol Order - " /* string literal */, MEM64(MEM64(this.SectorMapForm + 0x38) + 0xB0));
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapForm.set_Title(this.SectorMapForm, t1);
            if (this.SectorMapForm == 0) {
                x0 = this.SectorMapForm;
                goto L_21D3504;
            }
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapForm.Refresh(this.SectorMapForm);
            if (this.PatrolOrderCreatorForm == 0) {
                x0 = this.PatrolOrderCreatorForm;
                goto L_21D3504;
            }
            Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.PatrolOrderCreatorForm.Refresh(this.PatrolOrderCreatorForm);
            Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.PatrolOrderCreatorScreen.Redraw(this); // tail call
            return;
            L_21D3504:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21D3508 Offset: 0x21D3508
        private void ConfirmButtonClick()
        {
            if ((*(0x3B0C472) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21D3538;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<SectorTarget>.get_ActiveItems()));
            *(0x3B0C472) = 1;
            L_21D3538:
            if (this.OnPatrolRouteConfirmed == 0) goto L_21D3594;
            if (this.PatrolOrderCreatorForm == 0) goto L_21D35A4;
            if (MEM64(this.PatrolOrderCreatorForm + 0x18) == 0) goto L_21D35A4;
            t1 = Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.PatrolOrderCreatorScreen.get_IsLoop(this);
            t2 = Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.PatrolOrderCreatorScreen.get_Repeat(this);
            goto MEM64(this.OnPatrolRouteConfirmed + 0x18); // indirect jump / switch
            L_21D3594:
            return;
            L_21D35A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21D35F0 Offset: 0x21D35F0
        public void AddPatrolNode(SectorTarget sectorTarget)
        {
            if ((*(0x3B0C473) & 1) != 0) {
                x0 = this;
                x1 = sectorTarget;
                x19 = this;
                x20 = sectorTarget;
                goto L_21D3620;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<SectorTarget>.Add()));
            *(0x3B0C473) = 1;
            L_21D3620:
            if (this.PatrolOrderCreatorForm == 0) goto L_21D3654;
            if (MEM64(this.PatrolOrderCreatorForm + 0x18) == 0) {
                x0 = MEM64(this.PatrolOrderCreatorForm + 0x18);
                goto L_21D3654;
            }
            Pixelfactor.IP.UI.ScrollList<object>.Add(MEM64(this.PatrolOrderCreatorForm + 0x18), sectorTarget);
            Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.PatrolOrderCreatorScreen.Redraw(this); // tail call
            return;
            L_21D3654:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21D32B0 Offset: 0x21D32B0
        public void RemovePatrolNode(SectorTarget sectorTarget)
        {
            if ((*(0x3B0C474) & 1) != 0) {
                x0 = this;
                x1 = sectorTarget;
                x19 = this;
                x20 = sectorTarget;
                goto L_21D32F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<SectorTarget>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorTarget>.Remove()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<SectorTarget>.get_ActiveItems()));
            *(0x3B0C474) = 1;
            L_21D32F8:
            if (this.PatrolOrderCreatorForm == 0) goto L_21D3368;
            if (MEM64(this.PatrolOrderCreatorForm + 0x18) == 0) goto L_21D3368;
            t1 = System.Linq.Enumerable.ToList<object>(MEM64(MEM64(this.PatrolOrderCreatorForm + 0x18) + 0x40));
            if (t1 == 0) {
                x0 = t1;
                goto L_21D3368;
            }
            t2 = System.Collections.Generic.List<object>.Remove(t1, sectorTarget);
            if (this.PatrolOrderCreatorForm == 0) {
                x0 = t2;
                goto L_21D3368;
            }
            if (MEM64(this.PatrolOrderCreatorForm + 0x18) == 0) {
                x0 = MEM64(this.PatrolOrderCreatorForm + 0x18);
                goto L_21D3368;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(MEM64(this.PatrolOrderCreatorForm + 0x18)) + 0x1E8))(MEM64(this.PatrolOrderCreatorForm + 0x18), t1, MEM64(MEM64(MEM64(this.PatrolOrderCreatorForm + 0x18)) + 0x1F0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.PatrolOrderCreatorScreen.Redraw(this); // tail call
            return;
            L_21D3368:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21D3438 Offset: 0x21D3438
        public void Redraw()
        {
            if (this.SectorMapForm == 0) {
                x0 = this;
                goto L_21D3464;
            }
            if (MEM64(this.SectorMapForm + 0x40) == 0) {
                x0 = MEM64(this.SectorMapForm + 0x40);
                goto L_21D3464;
            }
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapSceneDrawer.RebuildMap(MEM64(this.SectorMapForm + 0x40));
            Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.PatrolOrderCreatorScreen.AddPatrolNodeItemsToSectorMap(this); // tail call
            return;
            L_21D3464:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21D3658 Offset: 0x21D3658
        private void AddPatrolNodeItemsToSectorMap()
        {
            if ((*(0x3B0C475) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21D36B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorTarget>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorTarget>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<SectorTarget>.get_ActiveItems()));
            *(0x3B0C475) = 1;
            L_21D36B8:
            if (this.PatrolOrderCreatorForm == 0) goto L_21D384C;
            if (MEM64(this.PatrolOrderCreatorForm + 0x18) == 0) goto L_21D384C;
            if (MEM64(MEM64(this.PatrolOrderCreatorForm + 0x18) + 0x40) == 0) goto L_21D384C;
            if (MEM32(MEM64(MEM64(this.PatrolOrderCreatorForm + 0x18) + 0x40) + 0x18) < 1) goto L_21D3830;
            x20 = MEM64(MEM64(this.PatrolOrderCreatorForm + 0x18) + 0x40);
            x21 = 0;
            x27 = &slot(methodof(System.Collections.Generic.List<SectorTarget>.get_Item()));
            x28 = &slot(typeof(UnityEngine.Object));
            L_21D36F0:
            t1 = System.Collections.Generic.List<object>.get_Item(x20, x21);
            if (x21 == 0) {
                x22 = t1;
                goto L_21D3720;
            }
            x1 = (x21 - 1);
            x2 = MEM64(x27);
            x22 = t1;
            L_21D3710:
            t2 = System.Collections.Generic.List<object>.get_Item(x20, x1);
            x23 = t2;
            goto L_21D373C;
            L_21D3720:
            t3 = Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.PatrolOrderCreatorScreen.get_IsLoop(this);
            if ((t3 & 1) == 0) goto L_21D3738;
            if (MEM32(x20 + 0x18) >= 2) {
                x8 = MEM32(x20 + 0x18);
                goto L_21D3824;
            }
            L_21D3738:
            x23 = 0;
            L_21D373C:
            if (x21 >= (MEM32(x20 + 0x18) - 1)) goto L_21D375C;
            x0 = x20;
            x1 = (x21 + 1);
            x2 = MEM64(x27);
            goto L_21D3780;
            L_21D375C:
            t4 = Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.PatrolOrderCreatorScreen.get_IsLoop(this);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_21D3790;
            }
            if (MEM32(x20 + 0x18) < 1) {
                x0 = t4;
                goto L_21D3790;
            }
            x0 = x20;
            x1 = 0;
            x2 = MEM64(x27);
            L_21D3780:
            t5 = System.Collections.Generic.List<object>.get_Item(x0, x1);
            if (x22 != 0) {
                x0 = t5;
                x24 = t5;
                goto L_21D3798;
            }
            x0 = t5;
            goto L_21D384C;
            L_21D3790:
            if (x22 == 0) goto L_21D384C;
            x24 = 0;
            L_21D3798:
            if (this.SectorMapForm == 0) goto L_21D384C;
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x25 = MEM64(x22 + 0x30);
                x26 = MEM64(this.SectorMapForm + 0x38);
                goto L_21D37B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x25 = MEM64(x22 + 0x30);
            x26 = MEM64(this.SectorMapForm + 0x38);
            L_21D37B8:
            t6 = UnityEngine.Object.op_Equality(x25, x26);
            if ((t6 & 1) == 0) goto L_21D3810;
            t7 = Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.PatrolOrderCreatorScreen.CreateSectorMapWaypointItemWidget(this, x22, x23, x24, x21, (x21 == (MEM32(x20 + 0x18) - 1) ? 1 : 0));
            if (this.SectorMapForm == 0) {
                x0 = t7;
                goto L_21D384C;
            }
            if (MEM64(this.SectorMapForm + 0x58) == 0) {
                x0 = MEM64(this.SectorMapForm + 0x58);
                x1 = t7;
                goto L_21D384C;
            }
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.AddItem(MEM64(this.SectorMapForm + 0x58), t7);
            L_21D3810:
            if ((x21 + 1) < MEM32(x20 + 0x18)) {
                x21 = (x21 + 1);
                goto L_21D36F0;
            }
            goto L_21D3830;
            L_21D3824:
            x1 = (x8 - 1);
            x2 = MEM64(x27);
            goto L_21D3710;
            L_21D3830:
            return;
            L_21D384C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21D3850 Offset: 0x21D3850
        public void SelectSector(Sector sector)
        {
            if (this.PatrolOrderCreatorForm == 0) {
                x0 = this;
                x1 = sector;
                goto L_21D3894;
            }
            if (MEM64(this.PatrolOrderCreatorForm + 0x18) == 0) {
                x0 = MEM64(this.PatrolOrderCreatorForm + 0x18);
                goto L_21D3894;
            }
            MEM64(MEM64(this.PatrolOrderCreatorForm + 0x18) + 0xF8) = sector;
            IL2CPP_WRITE_BARRIER((MEM64(this.PatrolOrderCreatorForm + 0x18) + 0xF8), sector);
            if (this.SectorMapForm == 0) {
                x0 = this.SectorMapForm;
                goto L_21D3894;
            }
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapForm.set_Sector(this.SectorMapForm, sector); // tail call
            return;
            L_21D3894:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21D35A8 Offset: 0x21D35A8
        public bool get_IsLoop()
        {
            if (this.PatrolOrderCreatorForm == 0) {
                x0 = this;
                goto L_21D35C8;
            }
            if (MEM64(this.PatrolOrderCreatorForm + 0x28) == 0) goto L_21D35C8;
            return MEM8(MEM64(this.PatrolOrderCreatorForm + 0x28) + 0x118);
            L_21D35C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21D35CC Offset: 0x21D35CC
        public bool get_Repeat()
        {
            if (this.PatrolOrderCreatorForm == 0) {
                x0 = this;
                goto L_21D35EC;
            }
            if (MEM64(this.PatrolOrderCreatorForm + 0x30) == 0) goto L_21D35EC;
            return MEM8(MEM64(this.PatrolOrderCreatorForm + 0x30) + 0x118);
            L_21D35EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21D3898 Offset: 0x21D3898
        private void UniverseMapButtonClick()
        {
            if ((*(0x3B0C476) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21D38E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<UniverseMapScreen>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.PatrolOrderCreatorScreen.<UniverseMapButtonClick>b__24_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.PatrolOrderCreatorScreen.<UniverseMapButtonClick>b__24_1()));
            *(0x3B0C476) = 1;
            L_21D38E0:
            if (*(0x3B067FC) != 0) goto L_21D3900;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21D3900:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21D3994;
            il2cpp_helper_0xB0EBB0(typeof(System.Action<UniverseMapScreen>));
            if (x0 == 0) goto L_21D3994;
            System.Action<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.PatrolOrderCreatorScreen.<UniverseMapButtonClick>b__24_0()));
            il2cpp_helper_0xB0EBB0(typeof(System.Action<UniverseMapScreen>));
            if (x0 == 0) goto L_21D3994;
            System.Action<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.PatrolOrderCreatorScreen.<UniverseMapButtonClick>b__24_1()));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowCustomUniverseMapScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), x0, x0); // tail call
            return;
            L_21D3994:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21D3998 Offset: 0x21D3998
        protected override bool onNavigatingBack()
        {
            if ((*(0x3B0C477) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21D39F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorTarget>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.PatrolOrderCreatorScreen.<onNavigatingBack>b__25_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<SectorTarget>.get_ActiveItems()));
            IL2CPP_RUNTIME_CLASS_INIT("Cancel patrol order creation?" /* string literal */);
            *(0x3B0C477) = 1;
            L_21D39F4:
            if (this.PatrolOrderCreatorForm == 0) goto L_21D3ACC;
            if (MEM64(this.PatrolOrderCreatorForm + 0x18) == 0) goto L_21D3ACC;
            if (MEM64(MEM64(this.PatrolOrderCreatorForm + 0x18) + 0x40) == 0) goto L_21D3ACC;
            if (MEM32(MEM64(MEM64(this.PatrolOrderCreatorForm + 0x18) + 0x40) + 0x18) == 0) goto L_21D3AB8;
            if (*(0x3B067FC) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler));
                goto L_21D3A3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler));
            L_21D3A3C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21D3ACC;
            Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.PatrolOrderCreatorScreen.<onNavigatingBack>b__25_0()));
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21D3ACC;
            Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), "Cancel patrol order creation?" /* string literal */, 2, x0, 4, 0, 0x202);
            return 0;
            L_21D3AB8:
            return Pixelfactor.IP.UI.Screens.ScreenBase.onNavigatingBack(this); // tail call
            L_21D3ACC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21D3AD0 Offset: 0x21D3AD0
        public void .ctor()
        {
            Pixelfactor.IP.UI.EngineScreen.ctor(this); // tail call
            return;
        }

        // RVA: 0x21D3AD8 Offset: 0x21D3AD8
        private bool <awake>b__8_1(SectorMapSelectionItem SectorMapSelectionItem)
        {
            if ((*(0x3B0C478) & 1) != 0) {
                x0 = this;
                x1 = SectorMapSelectionItem;
                x19 = this;
                x20 = SectorMapSelectionItem;
                goto L_21D3B20;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorTarget>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<SectorTarget>.get_ActiveItems()));
            IL2CPP_RUNTIME_CLASS_INIT("Maximum number of waypoints reached" /* string literal */);
            *(0x3B0C478) = 1;
            L_21D3B20:
            if (this.PatrolOrderCreatorForm == 0) goto L_21D3BE0;
            if (MEM64(this.PatrolOrderCreatorForm + 0x18) == 0) goto L_21D3BE0;
            if (MEM64(MEM64(this.PatrolOrderCreatorForm + 0x18) + 0x40) == 0) goto L_21D3BE0;
            if (MEM32(MEM64(MEM64(this.PatrolOrderCreatorForm + 0x18) + 0x40) + 0x18) < 0x40) goto L_21D3BA8;
            if (*(0x3B067FC) != 0) goto L_21D3B64;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21D3B64:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_21D3BE0;
            }
            Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), "Maximum number of waypoints reached" /* string literal */, 1, 0, 1, 0, 0x202);
            goto L_21D3BD0;
            L_21D3BA8:
            if (MEM64(x19 + 0xC0) == 0) goto L_21D3BE0;
            t1 = Pixelfactor.IP.Engine.SectorTarget.FromSectorPosition(MEM64(MEM64(x19 + 0xC0) + 0x38), 0);
            Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.PatrolOrderCreatorScreen.AddPatrolNode(x19, t1);
            L_21D3BD0:
            return 0;
            L_21D3BE0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21D3BE4 Offset: 0x21D3BE4
        private void <UniverseMapButtonClick>b__24_0(UniverseMapScreen setup)
        {
            if ((*(0x3B0C479) & 1) != 0) {
                x0 = this;
                x1 = setup;
                x19 = setup;
                x20 = this;
                goto L_21D3C2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<UniverseMapScreen, Sector>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.PatrolOrderCreatorScreen.<UniverseMapButtonClick>b__24_2()));
            IL2CPP_RUNTIME_CLASS_INIT("Create Patrol Order - Select sector..." /* string literal */);
            *(0x3B0C479) = 1;
            L_21D3C2C:
            if (setup == 0) goto L_21D3CC8;
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.set_Title(setup, "Create Patrol Order - Select sector..." /* string literal */);
            MEM8(setup + 0xB1) = 0;
            MEM8(setup + 0x118) = 0;
            if (this.SectorMapForm == 0) goto L_21D3CC8;
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.SelectSector(setup, MEM64(this.SectorMapForm + 0x38));
            if (this.SectorMapForm == 0) goto L_21D3CC8;
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.CenterOnSector(setup, MEM64(this.SectorMapForm + 0x38));
            il2cpp_helper_0xB0EBB0(typeof(System.Action<UniverseMapScreen, Sector>));
            if (x0 == 0) goto L_21D3CC8;
            System.Action<object, object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.PatrolOrderCreatorScreen.<UniverseMapButtonClick>b__24_2()));
            MEM64(setup + 0x120) = x0;
            IL2CPP_WRITE_BARRIER((setup + 0x120), x0); // tail call
            return;
            L_21D3CC8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21D3CCC Offset: 0x21D3CCC
        private void <UniverseMapButtonClick>b__24_2(UniverseMapScreen mapScreen, Sector sector)
        {
            Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.PatrolOrderCreatorScreen.SelectSector(this, sector);
            if (this.SectorMapForm == 0) goto L_21D3D64;
            if (*(0x3B0666F) != 0) {
                x19 = mapScreen;
                x20 = this;
                x21 = MEM64(this.SectorMapForm + 0x58);
                goto L_21D3D14;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            x21 = MEM64(this.SectorMapForm + 0x58);
            L_21D3D14:
            if (x21 == 0) goto L_21D3D64;
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.CenterOnSectorPosition(x21, 0);
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this);
            if (mapScreen == 0) goto L_21D3D64;
            Pixelfactor.IP.UI.Screens.ScreenBase.NavigateBack(mapScreen); // tail call
            return;
            L_21D3D64:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21D3D68 Offset: 0x21D3D68
        private void <UniverseMapButtonClick>b__24_1(UniverseMapScreen screen)
        {
            if ((*(0x3B0C47A) & 1) != 0) {
                x0 = this;
                x1 = screen;
                x19 = this;
                x20 = screen;
                goto L_21D3E1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Distinct<Sector>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<SectorTarget, Sector>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<SectorTarget, Sector>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Sector>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Sector>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<SectorTarget>.get_ActiveItems()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.PatrolOrderCreatorScreen.<>c.<UniverseMapButtonClick>b__24_3()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.PatrolOrderCreatorScreen.<>c));
            *(0x3B0C47A) = 1;
            L_21D3E1C:
            if (this.PatrolOrderCreatorForm == 0) goto L_21D4100;
            if (MEM64(this.PatrolOrderCreatorForm + 0x18) == 0) goto L_21D4100;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.PatrolOrderCreatorScreen.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.PatrolOrderCreatorScreen.<>c);
                x19 = MEM64(MEM64(this.PatrolOrderCreatorForm + 0x18) + 0x40);
                x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.PatrolOrderCreatorScreen.<>c));
                goto L_21D3E4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.PatrolOrderCreatorScreen.<>c));
            x0 = typeof(Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.PatrolOrderCreatorScreen.<>c);
            x19 = MEM64(MEM64(this.PatrolOrderCreatorForm + 0x18) + 0x40);
            x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.PatrolOrderCreatorScreen.<>c));
            L_21D3E4C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21D3EB4;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<SectorTarget, Sector>));
                goto L_21D3E70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x21 = &slot(typeof(System.Func<SectorTarget, Sector>));
            L_21D3E70:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) {
                x22 = MEM64(MEM64(x0 + 0xB8));
                goto L_21D4100;
            }
            System.Func<object, object>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.PatrolOrderCreatorScreen.<>c.<UniverseMapButtonClick>b__24_3()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x10), x0);
            x21 = x0;
            L_21D3EB4:
            t1 = System.Linq.Enumerable.Select<object, object>(x19, x21);
            t2 = System.Linq.Enumerable.Distinct<object>(t1);
            if (t2 == 0) {
                x0 = t2;
                x22 = &slot(methodof(System.Linq.Enumerable.Distinct<Sector>()));
                goto L_21D4100;
            }
            if (MEM16(MEM64(t2) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Sector>);
                x19 = t2;
                goto L_21D3F1C;
            }
            x0 = t2;
            x1 = typeof(System.Collections.Generic.IEnumerable<Sector>);
            x10 = (MEM64(MEM64(t2) + 0xB0) + 8);
            x19 = t2;
            x8 = MEM64(t2);
            x9 = MEM16(MEM64(t2) + 0x12A);
            L_21D3F04:
            if (MEM64(x10 - 0x8) == x1) goto L_21D3F2C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21D3F04;
            }
            L_21D3F1C:
            il2cpp_helper_0xB00148(x19);
            goto L_21D3F38;
            L_21D3F2C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21D3F38:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t3 == 0) {
                x0 = t3;
                x19 = t3;
                x22 = &slot(typeof(System.IDisposable));
                goto L_21D4104;
            }
            x0 = t3;
            x19 = t3;
            x22 = &slot(typeof(System.IDisposable));
            x23 = &slot(typeof(System.Collections.IEnumerator));
            x24 = &slot(typeof(System.Collections.Generic.IEnumerator<Sector>));
            x25 = &slot(typeof(UnityEngine.Object));
            L_21D3F6C:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_21D3F9C;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21D3F84:
            if (MEM64(x10 - 0x8) == x1) goto L_21D3FAC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21D3F84;
            }
            L_21D3F9C:
            il2cpp_helper_0xB00148(x19);
            goto L_21D3FB8;
            L_21D3FAC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21D3FB8:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_21D4078;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_21D3FF8;
            }
            x0 = t4;
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21D3FE0:
            if (MEM64(x10 - 0x8) == x1) goto L_21D4008;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21D3FE0;
            }
            L_21D3FF8:
            il2cpp_helper_0xB00148(x19);
            goto L_21D4014;
            L_21D4008:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21D4014:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (screen == 0) {
                x0 = t5;
                x1 = t5;
                goto L_21D40F4;
            }
            t6 = Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.GetSectorItem(screen, t5);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = t6;
                goto L_21D4048;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = t6;
            L_21D4048:
            t7 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_21D3F6C;
            }
            if (x21 == 0) {
                x0 = t7;
                goto L_21D40F8;
            }
            if (MEM64(x21 + 0x68) == 0) {
                x0 = MEM64(x21 + 0x68);
                goto L_21D40FC;
            }
            UnityEngine.Behaviour.set_enabled(MEM64(x21 + 0x68), 1);
            goto L_21D3F6C;
            L_21D4078:
            x20 = 0;
            L_21D407C:
            if (x19 == 0) goto L_21D40D8;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_21D40B0;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21D4098:
            if (MEM64(x10 - 0x8) == x1) goto L_21D40C0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21D4098;
            }
            L_21D40B0:
            il2cpp_helper_0xB00148(x19);
            goto L_21D40CC;
            L_21D40C0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21D40CC:
            t8 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21D40D8:
            if (x20 != 0) goto L_21D4108;
            return;
            L_21D40F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21D40F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21D40FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21D4100:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21D4104:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21D4108:
            il2cpp_helper_0xAF5570(x20);
            goto L_21D4134;
            L_21D4134:
            if (x1 != 1) goto L_21D414C;
            t9 = __cxa_begin_catch(x0);
            t10 = __cxa_end_catch(t9);
            x0 = t10;
            x20 = MEM64(t9);
            goto L_21D407C;
            L_21D414C:
            local_8 = x0;
            if (x19 == 0) {
                x20 = 0;
                goto L_21D41B0;
            }
            x20 = 0;
            L_21D4158:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_21D4188;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21D4170:
            if (MEM64(x10 - 0x8) == x1) goto L_21D4198;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21D4170;
            }
            L_21D4188:
            il2cpp_helper_0xB00148(x19);
            goto L_21D41A4;
            L_21D4198:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21D41A4:
            t11 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21D41B0:
            if (x20 != 0) goto L_21D41BC;
            _Unwind_Resume(x0);
            L_21D41BC:
            il2cpp_helper_0xAF5570(x20);
            local_8 = x0;
            if (x19 != 0) goto L_21D4158;
            goto L_21D41B0;
        }

        // RVA: 0x21D41D4 Offset: 0x21D41D4
        private void <onNavigatingBack>b__25_0(MessageBoxScreen screen, MessageBoxResult result)
        {
            if (result != 1) goto L_21D4250;
            if (*(0x3B067FC) != 0) {
                x0 = this;
                x1 = screen;
                x19 = this;
                x2 = result;
                goto L_21D4208;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21D4208:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21D425C;
            t1 = INDIRECT_CALL(MEM64(MEM64(this) + 0x178))(this, MEM64(MEM64(this) + 0x180), x2, x3, x4, x5, x6, x7);
            if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58) == 0) {
                x0 = t1;
                goto L_21D425C;
            }
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateBackTo(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), t1); // tail call
            return;
            L_21D4250:
            return;
            L_21D425C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
