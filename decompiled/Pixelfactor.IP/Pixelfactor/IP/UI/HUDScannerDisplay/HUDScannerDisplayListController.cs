// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.HUDScannerDisplay
// TypeDefIndex: 895
// ============================================================================
namespace Pixelfactor.IP.UI.HUDScannerDisplay
{
    public class HUDScannerDisplayListController : MonoBehaviour
    {
        // ---- Fields ----
        public bool ReverseScannerListOrder; // 0x18
        private static List<HUDScannerItem> itemCache; // 0x0
        public HudScreen HUD; // 0x20
        private float nextListRefreshTime; // 0x28
        public float ListRefreshFrequency; // 0x2C
        public HUDScannerDisplayList ScannerDisplayList; // 0x30
        public HUDScannerDisplayFilterToggles FilterToggles; // 0x38
        private static HashSet<SectorObject> missionPathObjects; // 0x8

        // ---- Methods ----

        // RVA: 0x1EB4D10 Offset: 0x1EB4D10
        private void Start()
        {
            if ((*(0x3B0A794) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.Hud.HudScreen.PlayerTargetChangedHandler));
                goto L_1EB4D7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.HUDScannerDisplay.HUDScannerDisplayListController.HUD_CurrentTargetChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.HUDScannerDisplay.HUDScannerDisplayListController.OnFilterToggleValueChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Hud.HudScreen.PlayerTargetChangedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction<bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Events.UnityEvent<bool>.AddListener()));
            *(0x3B0A794) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.Hud.HudScreen.PlayerTargetChangedHandler));
            L_1EB4D7C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1EB4FC4;
            Pixelfactor.IP.UI.Screens.Hud.HudScreen.PlayerTargetChangedHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.HUDScannerDisplay.HUDScannerDisplayListController.HUD_CurrentTargetChanged()));
            if (this.HUD == 0) goto L_1EB4FC4;
            Pixelfactor.IP.UI.Screens.Hud.HudScreen.add_CurrentTargetChanged(this.HUD, x0);
            if (this.FilterToggles == 0) goto L_1EB4FC4;
            if (MEM64(this.FilterToggles + 0x18) == 0) goto L_1EB4FC4;
            if (MEM64(MEM64(this.FilterToggles + 0x18) + 0x20) == 0) goto L_1EB4FC4;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_1EB4FC4;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.HUDScannerDisplay.HUDScannerDisplayListController.OnFilterToggleValueChanged()));
            if (MEM64(MEM64(MEM64(this.FilterToggles + 0x18) + 0x20) + 0x110) == 0) goto L_1EB4FC4;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(MEM64(MEM64(this.FilterToggles + 0x18) + 0x20) + 0x110), x0);
            if (this.FilterToggles == 0) goto L_1EB4FC4;
            if (MEM64(this.FilterToggles + 0x28) == 0) goto L_1EB4FC4;
            if (MEM64(MEM64(this.FilterToggles + 0x28) + 0x20) == 0) goto L_1EB4FC4;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_1EB4FC4;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.HUDScannerDisplay.HUDScannerDisplayListController.OnFilterToggleValueChanged()));
            if (MEM64(MEM64(MEM64(this.FilterToggles + 0x28) + 0x20) + 0x110) == 0) goto L_1EB4FC4;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(MEM64(MEM64(this.FilterToggles + 0x28) + 0x20) + 0x110), x0);
            if (this.FilterToggles == 0) goto L_1EB4FC4;
            if (MEM64(this.FilterToggles + 0x30) == 0) goto L_1EB4FC4;
            if (MEM64(MEM64(this.FilterToggles + 0x30) + 0x20) == 0) goto L_1EB4FC4;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_1EB4FC4;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.HUDScannerDisplay.HUDScannerDisplayListController.OnFilterToggleValueChanged()));
            if (MEM64(MEM64(MEM64(this.FilterToggles + 0x30) + 0x20) + 0x110) == 0) goto L_1EB4FC4;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(MEM64(MEM64(this.FilterToggles + 0x30) + 0x20) + 0x110), x0);
            if (this.FilterToggles == 0) goto L_1EB4FC4;
            if (MEM64(this.FilterToggles + 0x38) == 0) goto L_1EB4FC4;
            if (MEM64(MEM64(this.FilterToggles + 0x38) + 0x20) == 0) goto L_1EB4FC4;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_1EB4FC4;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.HUDScannerDisplay.HUDScannerDisplayListController.OnFilterToggleValueChanged()));
            if (MEM64(MEM64(MEM64(this.FilterToggles + 0x38) + 0x20) + 0x110) == 0) goto L_1EB4FC4;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(MEM64(MEM64(this.FilterToggles + 0x38) + 0x20) + 0x110), x0);
            if (this.FilterToggles == 0) goto L_1EB4FC4;
            if (MEM64(this.FilterToggles + 0x20) == 0) goto L_1EB4FC4;
            if (MEM64(MEM64(this.FilterToggles + 0x20) + 0x20) == 0) goto L_1EB4FC4;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_1EB4FC4;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.HUDScannerDisplay.HUDScannerDisplayListController.OnFilterToggleValueChanged()));
            if (MEM64(MEM64(MEM64(this.FilterToggles + 0x20) + 0x20) + 0x110) == 0) goto L_1EB4FC4;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(MEM64(MEM64(this.FilterToggles + 0x20) + 0x20) + 0x110), x0);
            if (this.FilterToggles == 0) goto L_1EB4FC4;
            if (MEM64(this.FilterToggles + 0x40) == 0) goto L_1EB4FC4;
            if (MEM64(MEM64(this.FilterToggles + 0x40) + 0x20) == 0) goto L_1EB4FC4;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_1EB4FC4;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.HUDScannerDisplay.HUDScannerDisplayListController.OnFilterToggleValueChanged()));
            if (MEM64(MEM64(MEM64(this.FilterToggles + 0x40) + 0x20) + 0x110) == 0) goto L_1EB4FC4;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(MEM64(MEM64(this.FilterToggles + 0x40) + 0x20) + 0x110), x0); // tail call
            return;
            L_1EB4FC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB4FC8 Offset: 0x1EB4FC8
        public void Close()
        {
            if ((*(0x3B0A795) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(UnityEngine.Component.GetComponent<InGameMenuBase>()));
                goto L_1EB5008;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<InGameMenuBase>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A795) = 1;
            x21 = &slot(methodof(UnityEngine.Component.GetComponent<InGameMenuBase>()));
            L_1EB5008:
            t1 = UnityEngine.Component.GetComponent<object>(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1EB507C;
            }
            if (MEM64(t1 + 0x20) == 0) {
                x0 = t1;
                goto L_1EB507C;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t1;
                x20 = MEM64(MEM64(t1 + 0x20) + 0x20);
                goto L_1EB5040;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t1;
            x20 = MEM64(MEM64(t1 + 0x20) + 0x20);
            L_1EB5040:
            t2 = UnityEngine.Object.op_Equality(x20, x19);
            if ((t2 & 1) == 0) goto L_1EB5070;
            if (MEM64(x19 + 0x20) == 0) {
                x0 = MEM64(x19 + 0x20);
                goto L_1EB507C;
            }
            Pixelfactor.IP.UI.InGameMenuControllerUI.set_CurrentGameMenu(MEM64(x19 + 0x20), 0); // tail call
            return;
            L_1EB5070:
            return;
            L_1EB507C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB5080 Offset: 0x1EB5080
        public bool get_IsOpen()
        {
            t1 = UnityEngine.Component.get_gameObject(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1EB509C;
            }
            return UnityEngine.GameObject.get_activeInHierarchy(t1); // tail call
            L_1EB509C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB50A0 Offset: 0x1EB50A0
        private void OnFilterToggleValueChanged(bool value)
        {
            Pixelfactor.IP.UI.HUDScannerDisplay.HUDScannerDisplayListController.RefreshItems(this);
            if (this.ScannerDisplayList == 0) {
                x0 = this.ScannerDisplayList;
                goto L_1EB50C8;
            }
            goto MEM64(MEM64(this.ScannerDisplayList) + 0x208); // indirect jump / switch
            L_1EB50C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB5118 Offset: 0x1EB5118
        private void ScannerDisplayList_SelectedItemChanged(ScrollList<HUDScannerItem> sender, HUDScannerItem oldItem, HUDScannerItem newItem)
        {
            if (newItem == 0) goto L_1EB5154;
            t1 = Pixelfactor.IP.UI.HUDScannerDisplay.HUDScannerDisplayListController.IsUnitValidTarget(this, MEM64(newItem + 0x10));
            if ((t1 & 1) == 0) goto L_1EB5154;
            if (this.HUD == 0) {
                x0 = this.HUD;
                goto L_1EB5160;
            }
            Pixelfactor.IP.UI.Screens.Hud.HudScreen.set_CurrentTarget(this.HUD, MEM64(newItem + 0x10)); // tail call
            return;
            L_1EB5154:
            return;
            L_1EB5160:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB5228 Offset: 0x1EB5228
        private void HUD_CurrentTargetChanged(HudScreen sender, Unit oldTarget)
        {
            t1 = UnityEngine.Component.get_gameObject(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1EB525C;
            }
            t2 = UnityEngine.GameObject.get_activeSelf(t1);
            if ((t2 & 1) == 0) goto L_1EB5254;
            Pixelfactor.IP.UI.HUDScannerDisplay.HUDScannerDisplayListController.SyncSelectedListItemWithHud(this); // tail call
            return;
            L_1EB5254:
            return;
            L_1EB525C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB5260 Offset: 0x1EB5260
        private void SyncSelectedListItemWithHud()
        {
            if ((*(0x3B0A796) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1EB52E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<HUDScannerItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<HUDScannerItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<HUDScannerItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<HUDScannerItem>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<HUDScannerItem>.get_ActiveItems()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<HUDScannerItem>.set_FirstSelectedItem()));
            *(0x3B0A796) = 1;
            L_1EB52E4:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.ScannerDisplayList == 0) goto L_1EB53F4;
            if (MEM64(this.ScannerDisplayList + 0x40) == 0) {
                x0 = MEM64(this.ScannerDisplayList + 0x40);
                goto L_1EB53F4;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.ScannerDisplayList + 0x40));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x23 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<HUDScannerItem>.set_FirstSelectedItem()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<HUDScannerItem>.Dispose()));
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<HUDScannerItem>.MoveNext()));
            x26 = &slot(typeof(UnityEngine.Object));
            L_1EB5340:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1EB53B0;
            }
            if (0x3b0a000 == 0) {
                x0 = t2;
                goto L_1EB53EC;
            }
            if (this.HUD == 0) {
                x0 = t2;
                goto L_1EB53F0;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x20 = 0x3b0a000;
                x21 = *(0x3B0A010);
                x22 = MEM64(this.HUD + 0x178);
                goto L_1EB5378;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x20 = 0x3b0a000;
            x21 = *(0x3B0A010);
            x22 = MEM64(this.HUD + 0x178);
            L_1EB5378:
            t3 = UnityEngine.Object.op_Equality(x21, x22);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1EB5340;
            }
            if (this.ScannerDisplayList == 0) {
                x0 = this.ScannerDisplayList;
                goto L_1EB53F8;
            }
            Pixelfactor.IP.UI.ScrollList<object>.set_FirstSelectedItem(this.ScannerDisplayList, x20);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            goto L_1EB53D0;
            L_1EB53B0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1EB53BC:
            if (this.ScannerDisplayList == 0) {
                x0 = this.ScannerDisplayList;
                goto L_1EB53F4;
            }
            Pixelfactor.IP.UI.ScrollList<object>.set_FirstSelectedItem(this.ScannerDisplayList, 0);
            L_1EB53D0:
            return;
            L_1EB53EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EB53F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EB53F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EB53F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1EB5410;
            L_1EB5410:
            if (x1 != 1) {
                x20 = x0;
                goto L_1EB5444;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t4) == 0) goto L_1EB53BC;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x20 = x0;
            L_1EB5444:
            x21 = 0;
            goto L_1EB5450;
            L_1EB5450:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_1EB5468;
            _Unwind_Resume(x20);
            L_1EB5468:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1EB5474 Offset: 0x1EB5474
        public void Tick()
        {
            if ((*(0x3B0A797) & 1) != 0) {
                x19 = this;
                goto L_1EB54A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<HUDScannerItem>.TickVisibleItems()));
            *(0x3B0A797) = 1;
            L_1EB54A0:
            t1 = UnityEngine.Component.get_gameObject(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1EB5518;
            }
            t2 = UnityEngine.GameObject.get_activeSelf(t1);
            if ((t2 & 1) == 0) goto L_1EB550C;
            t3 = UnityEngine.Time.get_time();
            if (t3 <= this.nextListRefreshTime) goto L_1EB54EC;
            Pixelfactor.IP.UI.HUDScannerDisplay.HUDScannerDisplayListController.RefreshItems(this);
            t4 = UnityEngine.Time.get_time();
            this.nextListRefreshTime = (t4 + this.ListRefreshFrequency);
            L_1EB54EC:
            if (this.ScannerDisplayList == 0) {
                x0 = this.ScannerDisplayList;
                goto L_1EB5518;
            }
            Pixelfactor.IP.UI.ScrollList<object>.TickVisibleItems(this.ScannerDisplayList); // tail call
            return;
            L_1EB550C:
            return;
            L_1EB5518:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB551C Offset: 0x1EB551C
        private void SetNextAutoRefreshTime()
        {
            t1 = UnityEngine.Time.get_time();
            this.nextListRefreshTime = (t1 + this.ListRefreshFrequency);
            return;
        }

        // RVA: 0x1EB5540 Offset: 0x1EB5540
        private SectorObject GetCustomPathObject()
        {
            if ((*(0x3B0A798) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EB5580;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<WorldNavpoint>.get_Item()));
            *(0x3B0A798) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EB5580:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1EB5590;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1EB5590:
            if (*(0x3B067FB) != 0) {
                x20 = 0x3b06000;
                goto L_1EB55B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x20 = 0x3b06000;
            L_1EB55B0:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1EB55C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1EB55C4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1EB569C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0);
                goto L_1EB569C;
            }
            t1 = Pixelfactor.IP.Engine.GamePlayer.get_WaypointController(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0));
            if (t1 == 0) {
                x0 = t1;
                goto L_1EB569C;
            }
            if (MEM64(t1 + 0x18) == 0) {
                x0 = MEM64(t1 + 0x18);
                goto L_1EB569C;
            }
            t2 = Pixelfactor.IP.Engine.PlayerWaypointPath.get_HasPath(MEM64(t1 + 0x18));
            if ((t2 & 1) == 0) {
                x0 = 0;
                goto L_1EB568C;
            }
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1EB5610;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1EB5610:
            if (MEM8(x20 + 0x7FB) != 0) goto L_1EB562C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x20 + 0x7FB) = 1;
            L_1EB562C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1EB5640;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1EB5640:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1EB569C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0);
                goto L_1EB569C;
            }
            t3 = Pixelfactor.IP.Engine.GamePlayer.get_WaypointController(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0));
            if (t3 == 0) {
                x0 = t3;
                goto L_1EB569C;
            }
            if (MEM64(t3 + 0x18) == 0) {
                x0 = t3;
                goto L_1EB569C;
            }
            if (MEM64(MEM64(t3 + 0x18) + 0x68) == 0) {
                x0 = MEM64(MEM64(t3 + 0x18) + 0x68);
                goto L_1EB569C;
            }
            System.Collections.Generic.List<WorldNavpoint>.get_Item(MEM64(MEM64(t3 + 0x18) + 0x68), 0);
            x0 = local_20;
            L_1EB568C:
            return x0;
            L_1EB569C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB56A0 Offset: 0x1EB56A0
        private void AddMissionPathObjectsToHashSet(HashSet<SectorObject> hastSet)
        {
            if ((*(0x3B0A799) & 1) != 0) {
                x1 = hastSet;
                x19 = hastSet;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EB5738;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<PlayerWaypointPath>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<PlayerWaypointPath>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<PlayerWaypointPath>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<SectorObject>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PlayerWaypointPath>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<WorldNavpoint>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A799) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EB5738:
            local_38 = 0;
            local_40 = 0;
            local_30 = 0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1EB5750;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1EB5750:
            if (*(0x3B067FB) != 0) goto L_1EB5770;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1EB5770:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1EB5784;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1EB5784:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1EB58C8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0);
                goto L_1EB58C8;
            }
            t1 = Pixelfactor.IP.Engine.GamePlayer.get_WaypointController(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0));
            if (t1 == 0) {
                x0 = t1;
                goto L_1EB58C8;
            }
            if (MEM64(t1 + 0x30) == 0) {
                x0 = MEM64(t1 + 0x30);
                goto L_1EB58C8;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(t1 + 0x30));
            local_30 = local_8;
            local_40 = local_18;
            x0 = t2;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<PlayerWaypointPath>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<PlayerWaypointPath>.MoveNext()));
            x24 = &slot(methodof(System.Collections.Generic.List<WorldNavpoint>.get_Item()));
            x25 = &slot(typeof(UnityEngine.Object));
            x26 = &slot(methodof(System.Collections.Generic.HashSet<SectorObject>.Add()));
            L_1EB57F8:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x30));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1EB5890;
            }
            if (x20 == 0) {
                x0 = t3;
                goto L_1EB58B8;
            }
            t4 = Pixelfactor.IP.Engine.PlayerWaypointPath.get_HasPath(x20);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1EB57F8;
            }
            if (MEM64(x20 + 0x68) == 0) {
                x0 = MEM64(x20 + 0x68);
                goto L_1EB58BC;
            }
            System.Collections.Generic.List<WorldNavpoint>.get_Item(MEM64(x20 + 0x68), 0);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = 0x3b06000;
                goto L_1EB584C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = 0x3b06000;
            L_1EB584C:
            t5 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1EB57F8;
            }
            if (MEM64(x20 + 0x68) == 0) {
                x0 = MEM64(x20 + 0x68);
                goto L_1EB58C0;
            }
            t6 = System.Collections.Generic.List<WorldNavpoint>.get_Item(MEM64(x20 + 0x68), 0);
            if (hastSet == 0) {
                x0 = t6;
                goto L_1EB58C4;
            }
            t7 = System.Collections.Generic.HashSet<object>.Add(hastSet, local_20);
            x0 = t7;
            goto L_1EB57F8;
            L_1EB5890:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            L_1EB589C:
            return;
            L_1EB58B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EB58BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EB58C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EB58C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EB58C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1EB58F4;
            L_1EB58F4:
            if (x1 != 1) {
                x19 = x0;
                goto L_1EB5928;
            }
            t8 = __cxa_begin_catch(x0);
            t9 = __cxa_end_catch(t8);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            if (MEM64(t8) == 0) goto L_1EB589C;
            il2cpp_helper_0xAF5570(MEM64(t8));
            x19 = x0;
            L_1EB5928:
            x20 = 0;
            goto L_1EB5934;
            L_1EB5934:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            if (x20 != 0) goto L_1EB594C;
            _Unwind_Resume(x19);
            L_1EB594C:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1EB5958 Offset: 0x1EB5958
        private HUDScannerScanResult GetItems()
        {
            if ((*(0x3B0A79A) & 1) != 0) {
                x19 = this;
                x20 = 0x3b0a000;
                x24 = &slot(typeof(Pixelfactor.IP.UI.HUDScannerDisplay.HUDScannerDisplayListController));
                goto L_1EB5A6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderByDescending<HUDScannerItem, float>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderBy<HUDScannerItem, float>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<HUDScannerItem>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<HudScannerUnit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<HudScannerUnit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<HudScannerUnit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<HUDScannerItem, float>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.HUDScannerDisplay.HUDScannerDisplayListController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.HUDScannerDisplay.HUDScannerItem));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<SectorObject>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<SectorObject>.Contains()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<HUDScannerItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<HUDScannerItem>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<HudScannerUnit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.HUDScannerDisplay.HUDScannerDisplayListController.<>c.<GetItems>b__20_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.HUDScannerDisplay.HUDScannerDisplayListController.<>c.<GetItems>b__20_1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.HUDScannerDisplay.HUDScannerDisplayListController.<>c));
            *(0x3B0A79A) = 1;
            x20 = 0x3b0a000;
            x24 = &slot(typeof(Pixelfactor.IP.UI.HUDScannerDisplay.HUDScannerDisplayListController));
            L_1EB5A6C:
            local_40 = f0;
            local_48 = f0;
            local_60 = 0;
            local_68 = 0;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_1EB5A8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_1EB5A8C:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_1EB606C;
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) = 0;
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) = (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) + 1);
            if (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) < 1) {
                x2 = MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18);
                goto L_1EB5ABC;
            }
            System.Array.Clear(MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10), 0, MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18));
            L_1EB5ABC:
            if (this.FilterToggles == 0) {
                x0 = this.FilterToggles;
                goto L_1EB606C;
            }
            t1 = Pixelfactor.IP.UI.HUDScannerDisplay.HUDScannerDisplayFilterToggles.IsShowingAll(this.FilterToggles);
            if (this.HUD == 0) {
                x0 = t1;
                goto L_1EB606C;
            }
            t2 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this.HUD);
            if (t2 == 0) {
                x0 = t2;
                goto L_1EB606C;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(t2);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t3;
                x22 = t1;
                goto L_1EB5B0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t3;
            x22 = t1;
            L_1EB5B0C:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_1EB5E68;
            if (x20 == 0) {
                x0 = t4;
                goto L_1EB606C;
            }
            t5 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x1C8))(x20, MEM64(MEM64(x20) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t5 & 1) == 0) goto L_1EB5E68;
            if (this.HUD == 0) {
                x0 = t5;
                goto L_1EB606C;
            }
            if (MEM64(this.HUD + 0x128) == 0) {
                x0 = t5;
                goto L_1EB606C;
            }
            t6 = Pixelfactor.IP.UI.HUDScannerDisplay.HUDScannerDisplayListController.GetCustomPathObject(t5);
            local_8 = t6;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x23 = MEM64(MEM64(this.HUD + 0x128) + 0x18);
                x8 = MEM64(x24);
                goto L_1EB5B6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x23 = MEM64(MEM64(this.HUD + 0x128) + 0x18);
            x8 = MEM64(x24);
            L_1EB5B6C:
            if (MEM64(MEM64(x8 + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(x8 + 0xB8) + 0x8);
                goto L_1EB606C;
            }
            System.Collections.Generic.HashSet<object>.Clear(MEM64(MEM64(x8 + 0xB8) + 0x8));
            Pixelfactor.IP.UI.HUDScannerDisplay.HUDScannerDisplayListController.AddMissionPathObjectsToHashSet(x0, MEM64(MEM64(MEM64(x24) + 0xB8) + 0x8));
            if (this.HUD == 0) {
                x0 = this.HUD;
                goto L_1EB606C;
            }
            t7 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this.HUD);
            if (t7 == 0) {
                x0 = t7;
                goto L_1EB606C;
            }
            t8 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(t7);
            local_18 = t8;
            if (x23 == 0) {
                x0 = t8;
                goto L_1EB606C;
            }
            t9 = System.Collections.Generic.List<HudScannerUnit>.GetEnumerator(x23);
            local_14 = (x22 & 1);
            local_40 = local_20;
            local_48 = local_28;
            x0 = t9;
            x20 = 0;
            x21 = 0;
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<HudScannerUnit>.MoveNext()));
            x26 = 0;
            x27 = 0;
            x28 = 0;
            L_1EB5C04:
            t10 = System.Collections.Generic.List.Enumerator<HudScannerUnit>.MoveNext((sp + 0x40));
            if ((t10 & 1) == 0) {
                x0 = t10;
                goto L_1EB5E84;
            }
            t11 = Pixelfactor.IP.UI.HUDScannerDisplay.HUDScannerDisplayListController.IsUnitValidTarget(this, x23);
            if ((t11 & 1) == 0) {
                x0 = t11;
                goto L_1EB5C04;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) goto L_1EB5C40;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            L_1EB5C40:
            t12 = UnityEngine.Object.op_Inequality(t8, 0);
            if ((t12 & 1) == 0) {
                x0 = t12;
                goto L_1EB5C70;
            }
            if (x23 == 0) {
                x0 = t12;
                goto L_1EB6074;
            }
            t13 = Pixelfactor.IP.Engine.Unit.IsHostileTo(x23, t8);
            x0 = t13;
            x24 = (t13 & 1);
            goto L_1EB5C74;
            L_1EB5C70:
            x24 = 0;
            L_1EB5C74:
            if ((x24 & (local_63 == 0 ? 1 : 0)) == 0) goto L_1EB5CBC;
            if (x23 == 0) goto L_1EB6070;
            t14 = Pixelfactor.IP.Engine.Unit.get_UnitType(x23);
            if (t14 == 1) goto L_1EB5CB4;
            t15 = Pixelfactor.IP.Engine.Unit.get_UnitType(x23);
            if (t15 != 2) goto L_1EB5CC0;
            L_1EB5CB4:
            goto L_1EB5CC0;
            L_1EB5CBC:
            if (x23 == 0) goto L_1EB6078;
            L_1EB5CC0:
            t16 = Pixelfactor.IP.Engine.Unit.get_UnitType(x23);
            if ((t16 - 1) > 7) {
                x0 = t16;
                goto L_1EB5CF8;
            }
            goto (0x1eb5cf0 + MEM8(0x2b421e0[(t16 - 1)])); // indirect jump / switch
            L_1EB5CF8:
            if (x0 != 0x10) goto L_1EB5D1C;
            x21 = 1;
            goto L_1EB5D1C;
            L_1EB5D1C:
            t17 = Pixelfactor.IP.UI.HUDScannerDisplay.HUDScannerDisplayListController.IsUnitFiltered(this, x23, x24, (x22 & 1));
            if ((t17 & 1) == 0) {
                x0 = t17;
                goto L_1EB5C04;
            }
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.HUDScannerDisplay.HUDScannerItem));
            if (x0 == 0) goto L_1EB607C;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = x23;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), x23);
            MEM32(x0 + 0x18) = x22;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x24 = x0;
                goto L_1EB5D84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x24 = x0;
            L_1EB5D84:
            t18 = UnityEngine.Object.op_Equality(t6, x23);
            MEM8(x24 + 0x1C) = (t18 & 1);
            if (MEM32(typeof(Pixelfactor.IP.UI.HUDScannerDisplay.HUDScannerDisplayListController) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.HUDScannerDisplay.HUDScannerDisplayListController);
                goto L_1EB5DC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.HUDScannerDisplay.HUDScannerDisplayListController));
            x0 = typeof(Pixelfactor.IP.UI.HUDScannerDisplay.HUDScannerDisplayListController);
            L_1EB5DC0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1EB6080;
            }
            t19 = System.Collections.Generic.HashSet<object>.Contains(MEM64(MEM64(x0 + 0xB8) + 0x8), x23);
            MEM8(x24 + 0x1D) = (t19 & 1);
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.HUDScannerDisplay.HUDScannerDisplayListController) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.HUDScannerDisplay.HUDScannerDisplayListController) + 0xB8));
                goto L_1EB6084;
            }
            MEM32(MEM64(MEM64(typeof(Pixelfactor.IP.UI.HUDScannerDisplay.HUDScannerDisplayListController) + 0xB8)) + 0x1C) = (MEM32(MEM64(MEM64(typeof(Pixelfactor.IP.UI.HUDScannerDisplay.HUDScannerDisplayListController) + 0xB8)) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.HUDScannerDisplay.HUDScannerDisplayListController) + 0xB8)) + 0x10) == 0) {
                x0 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.HUDScannerDisplay.HUDScannerDisplayListController) + 0xB8));
                goto L_1EB6088;
            }
            if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.HUDScannerDisplay.HUDScannerDisplayListController) + 0xB8)) + 0x18) >= MEM32(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.HUDScannerDisplay.HUDScannerDisplayListController) + 0xB8)) + 0x10) + 0x18)) {
                x0 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.HUDScannerDisplay.HUDScannerDisplayListController) + 0xB8));
                x9 = methodof(System.Collections.Generic.List<HUDScannerItem>.Add());
                goto L_1EB5E50;
            }
            MEM32(MEM64(MEM64(typeof(Pixelfactor.IP.UI.HUDScannerDisplay.HUDScannerDisplayListController) + 0xB8)) + 0x18) = (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.HUDScannerDisplay.HUDScannerDisplayListController) + 0xB8)) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.HUDScannerDisplay.HUDScannerDisplayListController) + 0xB8)) + 0x10) + MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.HUDScannerDisplay.HUDScannerDisplayListController) + 0xB8)) + 0x18)) + 0x20) = x24;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.HUDScannerDisplay.HUDScannerDisplayListController) + 0xB8)) + 0x10) + MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.HUDScannerDisplay.HUDScannerDisplayListController) + 0xB8)) + 0x18)) + 0x20), x24);
            goto L_1EB5C04;
            L_1EB5E50:
            System.Collections.Generic.List<object>.AddWithResize(x0, x24);
            goto L_1EB5C04;
            L_1EB5E68:
            x20 = 0;
            x21 = 0;
            x26 = 0;
            x27 = 0;
            x28 = 0;
            goto L_1EB5EA0;
            L_1EB5E84:
            System.Collections.Generic.List.Enumerator<HudScannerUnit>.Dispose((sp + 0x40));
            x24 = &slot(typeof(Pixelfactor.IP.UI.HUDScannerDisplay.HUDScannerDisplayListController));
            L_1EB5EA0:
            local_64 = (((x28 & 0xff) << 16) >> 32);
            local_60 = ((x28 & 0xff) << 16);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                x20 = this.ReverseScannerListOrder;
                x23 = &slot(typeof(Pixelfactor.IP.UI.HUDScannerDisplay.HUDScannerDisplayListController.<>c));
                goto L_1EB5EF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            x20 = this.ReverseScannerListOrder;
            x23 = &slot(typeof(Pixelfactor.IP.UI.HUDScannerDisplay.HUDScannerDisplayListController.<>c));
            L_1EB5EF8:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x19 = MEM64(MEM64(x0 + 0xB8));
                x8 = MEM64(x23);
                goto L_1EB5F18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x19 = MEM64(MEM64(x0 + 0xB8));
            x8 = MEM64(x23);
            L_1EB5F18:
            if (x20 == 0) {
                x22 = &slot(methodof(System.Linq.Enumerable.ToList<HUDScannerItem>()));
                x24 = &slot(typeof(System.Func<HUDScannerItem, float>));
                x9 = MEM64(x8 + 0xB8);
                goto L_1EB5FAC;
            }
            if (MEM64(MEM64(x8 + 0xB8) + 0x8) != 0) {
                x20 = MEM64(MEM64(x8 + 0xB8) + 0x8);
                x22 = &slot(methodof(System.Linq.Enumerable.ToList<HUDScannerItem>()));
                goto L_1EB5F90;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x20 = MEM64(MEM64(x8 + 0xB8) + 0x8);
                x22 = &slot(methodof(System.Linq.Enumerable.ToList<HUDScannerItem>()));
                x24 = &slot(typeof(System.Func<HUDScannerItem, float>));
                goto L_1EB5F4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x20 = MEM64(MEM64(x8 + 0xB8) + 0x8);
            x22 = &slot(methodof(System.Linq.Enumerable.ToList<HUDScannerItem>()));
            x24 = &slot(typeof(System.Func<HUDScannerItem, float>));
            x8 = MEM64(x23);
            L_1EB5F4C:
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) {
                x21 = MEM64(MEM64(x8 + 0xB8));
                goto L_1EB606C;
            }
            System.Func<object, float>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.HUDScannerDisplay.HUDScannerDisplayListController.<>c.<GetItems>b__20_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x8), x0);
            x20 = x0;
            L_1EB5F90:
            t20 = System.Linq.Enumerable.OrderByDescending<object, float>(x19, x20);
            x0 = t20;
            goto L_1EB6024;
            L_1EB5FAC:
            if (MEM64(x9 + 0x10) != 0) {
                x20 = MEM64(x9 + 0x10);
                goto L_1EB600C;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x20 = MEM64(x9 + 0x10);
                goto L_1EB5FC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x20 = MEM64(x9 + 0x10);
            x8 = MEM64(x23);
            L_1EB5FC8:
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) {
                x21 = MEM64(MEM64(x8 + 0xB8));
                goto L_1EB606C;
            }
            System.Func<object, float>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.HUDScannerDisplay.HUDScannerDisplayListController.<>c.<GetItems>b__20_1()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x10), x0);
            x20 = x0;
            L_1EB600C:
            t21 = System.Linq.Enumerable.OrderBy<object, float>(x19, x20);
            x0 = t21;
            L_1EB6024:
            t22 = System.Linq.Enumerable.ToList<object>(x0);
            local_68 = t22;
            IL2CPP_WRITE_BARRIER(((sp + 0x60) + 8), t22);
            return ((x28 & 0xff) << 16);
            L_1EB606C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EB6070:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EB6074:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EB6078:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EB607C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EB6080:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EB6084:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EB6088:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1EB60E0;
            L_1EB60E0:
            if (x1 != 1) {
                x22 = x0;
                goto L_1EB6124;
            }
            t23 = __cxa_begin_catch(x0);
            t24 = __cxa_end_catch(t23);
            System.Collections.Generic.List.Enumerator<HudScannerUnit>.Dispose((sp + 0x40));
            if (MEM64(t23) == 0) {
                x24 = &slot(typeof(Pixelfactor.IP.UI.HUDScannerDisplay.HUDScannerDisplayListController));
                goto L_1EB5EA0;
            }
            il2cpp_helper_0xAF5570(MEM64(t23));
            x22 = x0;
            L_1EB6124:
            x23 = 0;
            goto L_1EB6130;
            L_1EB6130:
            System.Collections.Generic.List.Enumerator<HudScannerUnit>.Dispose((sp + 0x40));
            if (x23 != 0) goto L_1EB6150;
            _Unwind_Resume(x22);
            L_1EB6150:
            il2cpp_helper_0xAF5570(x23);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1EB5164 Offset: 0x1EB5164
        private bool IsUnitValidTarget(Unit unit)
        {
            if ((*(0x3B0A79B) & 1) != 0) {
                x1 = unit;
                x19 = unit;
                x20 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1EB51A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A79B) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1EB51A0:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1EB51B0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1EB51B0:
            t1 = UnityEngine.Object.op_Inequality(unit, 0);
            if ((t1 & 1) == 0) goto L_1EB5210;
            if (unit == 0) {
                x0 = t1;
                goto L_1EB5224;
            }
            if (MEM8(unit + 0x30) == 0) goto L_1EB5210;
            if (this.HUD == 0) {
                x0 = this.HUD;
                goto L_1EB5224;
            }
            t2 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this.HUD);
            if (t2 == 0) {
                x0 = t2;
                goto L_1EB5224;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(t2);
            t4 = Pixelfactor.IP.Engine.Unit.IsTargettable(unit, t3);
            if ((t4 & 1) == 0) goto L_1EB5210;
            x0 = (MEM8(unit + 0x18) != 0 ? 1 : 0);
            goto L_1EB5214;
            L_1EB5210:
            x0 = 0;
            L_1EB5214:
            return x0;
            L_1EB5224:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB615C Offset: 0x1EB615C
        private bool IsUnitFiltered(Unit unit, bool isHostile, bool showAll)
        {
            if (unit == 0) {
                x0 = this;
                x1 = unit;
                x2 = isHostile;
                x3 = showAll;
                goto L_1EB6280;
            }
            t1 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if ((t1 - 1) > 7) {
                x0 = 0;
                x20 = this;
                x21 = showAll;
                x8 = t1;
                goto L_1EB61C4;
            }
            goto (0x1eb61ac + MEM8(0x2b421e8[(t1 - 1)])); // indirect jump / switch
            L_1EB61C4:
            if (x8 != 0x10) goto L_1EB6274;
            if ((showAll & 1) != 0) goto L_1EB6248;
            if (this.FilterToggles == 0) goto L_1EB6280;
            if (MEM64(this.FilterToggles + 0x18) != 0) {
                x8 = MEM64(this.FilterToggles + 0x18);
                goto L_1EB6260;
            }
            goto L_1EB6280;
            L_1EB6248:
            x0 = 1;
            goto L_1EB6274;
            L_1EB6260:
            if (MEM64(x8 + 0x20) == 0) goto L_1EB6280;
            x0 = (MEM8(MEM64(x8 + 0x20) + 0x118) != 0 ? 1 : 0);
            L_1EB6274:
            return x0;
            L_1EB6280:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB50CC Offset: 0x1EB50CC
        public void RefreshItems()
        {
            t1 = Pixelfactor.IP.UI.HUDScannerDisplay.HUDScannerDisplayListController.GetItems(this);
            if (this.ScannerDisplayList == 0) {
                x0 = this.ScannerDisplayList;
                goto L_1EB5114;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this.ScannerDisplayList) + 0x1E8))(this.ScannerDisplayList, x1, MEM64(MEM64(this.ScannerDisplayList) + 0x1F0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.UI.HUDScannerDisplay.HUDScannerDisplayListController.SyncSelectedListItemWithHud(this);
            if (this.FilterToggles == 0) {
                x0 = this.FilterToggles;
                goto L_1EB5114;
            }
            Pixelfactor.IP.UI.HUDScannerDisplay.HUDScannerDisplayFilterToggles.RefreshToggles(this.FilterToggles, (t1 & 0xffffffffffff)); // tail call
            return;
            L_1EB5114:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB628C Offset: 0x1EB628C
        private void OnDisable()
        {
            if ((*(0x3B0A79C) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<HUDScannerItem>));
                goto L_1EB62D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.HUDScannerDisplay.HUDScannerDisplayListController.ScannerDisplayList_SelectedItemChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<HUDScannerItem>.remove_SelectedItemChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<HUDScannerItem>));
            *(0x3B0A79C) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<HUDScannerItem>));
            L_1EB62D8:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1EB6328;
            Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.HUDScannerDisplay.HUDScannerDisplayListController.ScannerDisplayList_SelectedItemChanged()));
            if (this.ScannerDisplayList == 0) goto L_1EB6328;
            Pixelfactor.IP.UI.ScrollList<object>.remove_SelectedItemChanged(this.ScannerDisplayList, x0); // tail call
            return;
            L_1EB6328:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB632C Offset: 0x1EB632C
        public void CleanupOnDisable()
        {
            if (this.ScannerDisplayList == 0) {
                x0 = this.ScannerDisplayList;
                goto L_1EB634C;
            }
            goto MEM64(MEM64(this.ScannerDisplayList) + 0x288); // indirect jump / switch
            L_1EB634C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB29E0 Offset: 0x1EB29E0
        public void Show()
        {
            if ((*(0x3B0A79D) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<HUDScannerItem>));
                goto L_1EB2A3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.HUDScannerDisplay.HUDScannerDisplayListController.ScannerDisplayList_SelectedItemChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<HUDScannerItem>.add_SelectedItemChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<HUDScannerItem>.remove_SelectedItemChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<HUDScannerItem>));
            *(0x3B0A79D) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<HUDScannerItem>));
            L_1EB2A3C:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1EB2B20;
            Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.HUDScannerDisplay.HUDScannerDisplayListController.ScannerDisplayList_SelectedItemChanged()));
            if (this.ScannerDisplayList == 0) goto L_1EB2B20;
            Pixelfactor.IP.UI.ScrollList<object>.remove_SelectedItemChanged(this.ScannerDisplayList, x0);
            t1 = UnityEngine.Component.get_gameObject(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1EB2B20;
            }
            UnityEngine.GameObject.SetActive(t1, 1);
            Pixelfactor.IP.UI.HUDScannerDisplay.HUDScannerDisplayListController.RefreshItems(this);
            if (this.ScannerDisplayList == 0) {
                x0 = this.ScannerDisplayList;
                goto L_1EB2B20;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this.ScannerDisplayList) + 0x208))(this.ScannerDisplayList, MEM64(MEM64(this.ScannerDisplayList) + 0x210), x2, x3, x4, x5, x6, x7);
            t3 = UnityEngine.Time.get_time();
            this.nextListRefreshTime = (t3 + this.ListRefreshFrequency);
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1EB2B20;
            Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.HUDScannerDisplay.HUDScannerDisplayListController.ScannerDisplayList_SelectedItemChanged()));
            if (this.ScannerDisplayList == 0) goto L_1EB2B20;
            Pixelfactor.IP.UI.ScrollList<object>.add_SelectedItemChanged(this.ScannerDisplayList, x0); // tail call
            return;
            L_1EB2B20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EB6350 Offset: 0x1EB6350
        public void .ctor()
        {
            this.ListRefreshFrequency = 0x3f800000;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }

        // RVA: 0x1EB6360 Offset: 0x1EB6360
        private static void .cctor()
        {
            if ((*(0x3B0A79E) & 1) != 0) {
                x20 = &slot(typeof(System.Collections.Generic.List<HUDScannerItem>));
                goto L_1EB63C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.HUDScannerDisplay.HUDScannerDisplayListController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<SectorObject>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.HashSet<SectorObject>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<HUDScannerItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<HUDScannerItem>));
            *(0x3B0A79E) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<HUDScannerItem>));
            L_1EB63C0:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1EB644C;
            System.Collections.Generic.List<object>.ctor(x0, 0x28);
            MEM64(MEM64(typeof(Pixelfactor.IP.UI.HUDScannerDisplay.HUDScannerDisplayListController) + 0xB8)) = x0;
            IL2CPP_WRITE_BARRIER(MEM64(typeof(Pixelfactor.IP.UI.HUDScannerDisplay.HUDScannerDisplayListController) + 0xB8), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.HashSet<SectorObject>));
            if (x0 == 0) goto L_1EB644C;
            System.Collections.Generic.HashSet<object>.ctor(x0);
            MEM64(MEM64(typeof(Pixelfactor.IP.UI.HUDScannerDisplay.HUDScannerDisplayListController) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(typeof(Pixelfactor.IP.UI.HUDScannerDisplay.HUDScannerDisplayListController) + 0xB8) + 0x8), x0); // tail call
            return;
            L_1EB644C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
