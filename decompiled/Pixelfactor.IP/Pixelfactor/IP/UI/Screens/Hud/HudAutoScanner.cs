// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Hud
// TypeDefIndex: 693
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Hud
{
    public class HudAutoScanner : MonoBehaviour
    {
        // ---- Fields ----
        private List<HudScannerUnit> scannedUnitCache; // 0x18
        private HudAutoScanner.ScanCompleteHandler ScanComplete; // 0x20
        private TargetScanResult lastScanResult; // 0x28
        public float AutoSearchTargetsInterval; // 0x40
        public HudScanner HudScanner; // 0x48
        public HudScreen HudScreen; // 0x50
        private double nextAutoSearchTargetsTime; // 0x58

        // ---- Methods ----

        // RVA: 0x21F0880 Offset: 0x21F0880
        public void add_ScanComplete(HudAutoScanner.ScanCompleteHandler value)
        {
            if ((*(0x3B0C5D0) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_21F08B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Hud.HudAutoScanner.ScanCompleteHandler));
            *(0x3B0C5D0) = 1;
            L_21F08B4:
            x20 = (this + 0x20);
            x21 = this.ScanComplete;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.Hud.HudAutoScanner.ScanCompleteHandler));
            L_21F08C0:
            t1 = System.Delegate.Combine(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_21F08E8;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_21F0914;
            }
            x8 = t1;
            L_21F08E8:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_21F08C0;
            }
            return;
            L_21F0914:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x21F091C Offset: 0x21F091C
        public void remove_ScanComplete(HudAutoScanner.ScanCompleteHandler value)
        {
            if ((*(0x3B0C5D1) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_21F0950;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Hud.HudAutoScanner.ScanCompleteHandler));
            *(0x3B0C5D1) = 1;
            L_21F0950:
            x20 = (this + 0x20);
            x21 = this.ScanComplete;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.Hud.HudAutoScanner.ScanCompleteHandler));
            L_21F095C:
            t1 = System.Delegate.Remove(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_21F0984;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_21F09B0;
            }
            x8 = t1;
            L_21F0984:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_21F095C;
            }
            return;
            L_21F09B0:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x21F09B8 Offset: 0x21F09B8
        private void Update()
        {
            if ((*(0x3B0C5D2) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21F09F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C5D2) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21F09F8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_21F0A08;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_21F0A08:
            if (*(0x3B067FB) != 0) goto L_21F0A28;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21F0A28:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21F0A3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21F0A3C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21F0AD0;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_21F0A70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_21F0A70:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_21F0AC4;
            if (x20 == 0) {
                x0 = t2;
                goto L_21F0AD0;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = MEM64(x20 + 0x70);
                goto L_21F0A9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = MEM64(x20 + 0x70);
            L_21F0A9C:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_21F0AC4;
            Pixelfactor.IP.UI.Screens.Hud.HudAutoScanner.UpdateTargetting(this, x20); // tail call
            return;
            L_21F0AC4:
            return;
            L_21F0AD0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21F0AD4 Offset: 0x21F0AD4
        public void UpdateTargetting(Unit playerUnit)
        {
            t1 = UnityEngine.Time.get_realtimeSinceStartupAsDouble();
            if (t1 <= this.nextAutoSearchTargetsTime) {
                x19 = this;
                goto L_21F0B1C;
            }
            Pixelfactor.IP.UI.Screens.Hud.HudAutoScanner.PerformTargetScan(this, playerUnit);
            t2 = UnityEngine.Time.get_realtimeSinceStartupAsDouble();
            this.nextAutoSearchTargetsTime = (t2 + ((int)(this.AutoSearchTargetsInterval)));
            L_21F0B1C:
            Pixelfactor.IP.UI.Screens.Hud.HudAutoScanner.ClearCurrentTargetWhenInvalid(this, x1); // tail call
            return;
        }

        // RVA: 0x21F0CAC Offset: 0x21F0CAC
        private void ClearCurrentTargetWhenInvalid(Unit playerUnit)
        {
            if ((*(0x3B0C5D3) & 1) != 0) {
                x0 = this;
                x1 = playerUnit;
                x19 = this;
                goto L_21F0CD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C5D3) = 1;
            L_21F0CD8:
            if (this.HudScreen == 0) goto L_21F0D30;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.HudScreen + 0x178);
                goto L_21F0CFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.HudScreen + 0x178);
            L_21F0CFC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_21F0D24;
            if (this.HudScreen == 0) {
                x0 = this.HudScreen;
                goto L_21F0D30;
            }
            Pixelfactor.IP.UI.Screens.Hud.HudScreen.ClearTargetIfInvalid(this.HudScreen); // tail call
            return;
            L_21F0D24:
            return;
            L_21F0D30:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21F0B2C Offset: 0x21F0B2C
        private void PerformTargetScan(Unit playerUnit)
        {
            if ((*(0x3B0C5D4) & 1) != 0) {
                x0 = this;
                x1 = playerUnit;
                x19 = this;
                x20 = playerUnit;
                goto L_21F0B6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0C5D4) = 1;
            L_21F0B6C:
            if (playerUnit == 0) goto L_21F0CA8;
            t1 = Pixelfactor.IP.Engine.Unit.get_IsDocked(playerUnit);
            if ((t1 & 1) == 0) goto L_21F0B8C;
            this.lastScanResult = 0;
            MEM64(this + 0x30) = 0;
            MEM64(this + 0x38) = 0;
            goto L_21F0C70;
            L_21F0B8C:
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_21F0BA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_21F0BA4:
            if (*(0x3B07B16) != 0) goto L_21F0BC4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_21F0BC4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21F0BD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21F0BD8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21F0CA8;
            Pixelfactor.IP.UI.Screens.Hud.HudAutoScanner.PerformTargetScan(this, MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2B4), this.scannedUnitCache);
            MEM64(this + 0x38) = local_18;
            this.lastScanResult = local_8;
            if (((local_18 >> 48) & 0xFF) == 0) goto L_21F0C70;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21F0C28;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21F0C28:
            if (*(0x3B067FB) != 0) goto L_21F0C48;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21F0C48:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21F0C5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21F0C5C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21F0CA8;
            }
            Pixelfactor.IP.Engine.EngineASX.NotifyPlayerInCombat(MEM64(MEM64(x0 + 0xB8) + 0x10));
            L_21F0C70:
            if (this.ScanComplete == 0) goto L_21F0C98;
            goto MEM64(this.ScanComplete + 0x18); // indirect jump / switch
            L_21F0C98:
            return;
            L_21F0CA8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21F0DF4 Offset: 0x21F0DF4
        public TargetScanResult PerformTargetScan(LayerMask layerMask, List<HudScannerUnit> cache)
        {
            if ((*(0x3B0C5D5) & 1) != 0) {
                x1 = layerMask;
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x2 = cache;
                x20 = this;
                x22 = cache;
                x23 = x8;
                goto L_21F0E98;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<HudScannerUnit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<HudScannerUnit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<HudScannerUnit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<HudScannerUnit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0C5D5) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x23 = x8;
            L_21F0E98:
            local_50 = f0;
            local_58 = f0;
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_21F0EB0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_21F0EB0:
            if (*(0x3B067FB) != 0) goto L_21F0ED0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21F0ED0:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_21F0EE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_21F0EE4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21F131C;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (this.HudScanner == 0) {
                x0 = t1;
                goto L_21F131C;
            }
            local_8 = x23;
            Pixelfactor.IP.UI.Screens.Hud.HudScanner.PopulateSceneUnitCache(t1, x1, cache);
            if (cache == 0) goto L_21F131C;
            t2 = System.Collections.Generic.List<HudScannerUnit>.GetEnumerator(cache);
            local_20 = 0;
            local_28 = 0;
            local_14 = 0;
            local_18 = 0;
            local_50 = local_30;
            local_58 = local_38;
            x0 = t2;
            x20 = t1;
            x21 = &slot(typeof(UnityEngine.Object));
            x24 = 0;
            x25 = 0;
            x26 = 0;
            x27 = 0;
            x28 = &slot(methodof(System.Collections.Generic.List.Enumerator<HudScannerUnit>.MoveNext()));
            x8 = 0;
            L_21F0F64:
            local_1c = x8;
            L_21F0F68:
            t3 = System.Collections.Generic.List.Enumerator<HudScannerUnit>.MoveNext((sp + 0x50));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_21F129C;
            }
            if (cache == 0) {
                x0 = t3;
                goto L_21F1318;
            }
            t4 = Pixelfactor.IP.Engine.Unit.get_UnitType(cache);
            t5 = Pixelfactor.IP.Engine.Unit.get_UnitType(cache);
            if (t5 == 1) goto L_21F0FD0;
            if (t5 == 2) goto L_21F0FC4;
            if (t5 != 8) goto L_21F0FD8;
            local_24 = 1;
            goto L_21F0FD8;
            L_21F0FC4:
            local_28 = 1;
            goto L_21F0FD8;
            L_21F0FD0:
            local_2c = 1;
            L_21F0FD8:
            t6 = Pixelfactor.IP.Engine.Unit.get_UnitType(cache);
            if (t6 != 4) goto L_21F1048;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x23 = MEM64(cache + 0xA8);
                goto L_21F1000;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x23 = MEM64(cache + 0xA8);
            L_21F1000:
            t7 = UnityEngine.Object.op_Equality(x23, 0);
            if ((t7 & 1) != 0) goto L_21F103C;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x23 = MEM64(cache + 0xA8);
                goto L_21F1028;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x23 = MEM64(cache + 0xA8);
            L_21F1028:
            t8 = UnityEngine.Object.op_Equality(x23, x20);
            if ((t8 & 1) == 0) goto L_21F1040;
            L_21F103C:
            x26 = (x26 + 1);
            L_21F1040:
            x27 = 1;
            goto L_21F1070;
            L_21F1048:
            t9 = Pixelfactor.IP.Engine.Unit.get_UnitType(cache);
            if (t9 == 0x40) goto L_21F1070;
            t10 = Pixelfactor.IP.Engine.Unit.get_UnitType(cache);
            x24 = (t10 != 0 ? (x24 + 1) : x24);
            L_21F1070:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_21F1080;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_21F1080:
            t11 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t11 & 1) == 0) goto L_21F10D0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x23 = MEM64(cache + 0xA8);
                goto L_21F10A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x23 = MEM64(cache + 0xA8);
            L_21F10A8:
            t12 = UnityEngine.Object.op_Inequality(x23, x20);
            if ((t12 & 1) == 0) goto L_21F10D0;
            t13 = Pixelfactor.IP.Engine.Unit.IsHostileTo(cache, x20);
            if ((t13 & 1) != 0) goto L_21F10E8;
            L_21F10D0:
            t14 = Pixelfactor.IP.Engine.Unit.get_IsOwnedByPlayer(cache);
            x0 = t14;
            x25 = ((t14 & 1) == 0 ? x25 : (0 + 1));
            goto L_21F0F68;
            L_21F10E8:
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) goto L_21F1100;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_21F1100:
            t15 = Pixelfactor.IP.Engine.UnitExtensions.IsStationOrShip(cache);
            local_20 = (0 + (t15 & 1));
            t16 = Pixelfactor.IP.Engine.Unit.get_IsArmed(cache);
            if ((t16 & 1) == 0) {
                x0 = t16;
                x8 = 1;
                goto L_21F0F64;
            }
            if ((0 & 1) != 0) goto L_21F11CC;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) goto L_21F1150;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            L_21F1150:
            if (*(0x3B07B16) != 0) goto L_21F1174;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_21F1174:
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.GameController);
                goto L_21F1198;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x0 = typeof(Pixelfactor.IP.Engine.GameController);
            L_21F1198:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21F1320;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_21F1324;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) == 0) goto L_21F1328;
            if (MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) + 0x4C) <= x19) goto L_21F11CC;
            local_18 = 1;
            L_21F11CC:
            t17 = Pixelfactor.IP.Engine.Unit.get_NpcPilot(cache);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x23 = t17;
                goto L_21F11EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x23 = t17;
            L_21F11EC:
            t18 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t18 & 1) == 0) {
                x0 = t18;
                x8 = 1;
                goto L_21F0F64;
            }
            t19 = Pixelfactor.IP.Engine.Unit.get_NpcPilot(cache);
            if (t19 == 0) {
                x0 = t19;
                goto L_21F132C;
            }
            t20 = Pixelfactor.IP.Engine.NpcPilot.get_HasCombatTargetOrGroupInCombat(t19);
            if ((t20 & 1) == 0) {
                x0 = t20;
                x8 = 1;
                goto L_21F0F64;
            }
            t21 = Pixelfactor.IP.Engine.Unit.get_NpcPilot(cache);
            if (t21 == 0) {
                x0 = t21;
                goto L_21F1330;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x23 = MEM64(t21 + 0xC0);
                goto L_21F124C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x23 = MEM64(t21 + 0xC0);
            L_21F124C:
            t22 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t22 & 1) == 0) {
                x0 = t22;
                x8 = 1;
                goto L_21F0F64;
            }
            t23 = Pixelfactor.IP.Engine.Unit.get_NpcPilot(cache);
            if (t23 == 0) {
                x0 = t23;
                goto L_21F1334;
            }
            if (MEM64(t23 + 0xC0) == 0) {
                x0 = MEM64(t23 + 0xC0);
                goto L_21F1338;
            }
            t24 = Pixelfactor.IP.Engine.Unit.get_IsOwnedByPlayer(MEM64(t23 + 0xC0));
            local_14 = ((t24 & 1) == 0 ? 0 : (0 + 1));
            x0 = t24;
            x8 = 1;
            goto L_21F0F64;
            L_21F129C:
            System.Collections.Generic.List.Enumerator<HudScannerUnit>.Dispose((sp + 0x50));
            L_21F12B0:
            MEM32(x23 + 0x8) = x24;
            MEM32(x23 + 0xC) = x29;
            MEM32(x23) = x26;
            MEM32(x23 + 0x4) = (0 + (t15 & 1));
            MEM8(x23 + 0x13) = x27;
            MEM8(x23 + 0x15) = x25;
            MEM8(x23 + 0x10) = 1;
            MEM8(x23 + 0x11) = 1;
            MEM8(x23 + 0x12) = 1;
            MEM8(x23 + 0x14) = x8;
            MEM8(x23 + 0x16) = 1;
            MEM8(x23 + 0x17) = ((t24 & 1) == 0 ? 0 : (0 + 1));
            return x0;
            L_21F1318:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21F131C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21F1320:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21F1324:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21F1328:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21F132C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21F1330:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21F1334:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21F1338:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_21F13D8;
            L_21F13D8:
            if (x1 != 1) {
                x20 = x0;
                goto L_21F1414;
            }
            t25 = __cxa_begin_catch(x0);
            t26 = __cxa_end_catch(t25);
            System.Collections.Generic.List.Enumerator<HudScannerUnit>.Dispose((sp + 0x50));
            if (MEM64(t25) == 0) goto L_21F12B0;
            il2cpp_helper_0xAF5570(MEM64(t25));
            x20 = x0;
            L_21F1414:
            x22 = 0;
            goto L_21F1420;
            L_21F1420:
            System.Collections.Generic.List.Enumerator<HudScannerUnit>.Dispose((sp + 0x50));
            if (x22 != 0) goto L_21F1440;
            _Unwind_Resume(x20);
            L_21F1440:
            il2cpp_helper_0xAF5570(x22);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x21F1BB8 Offset: 0x21F1BB8
        public TargetScanResult get_LastScanResult()
        {
            MEM64(x8 + 0x10) = MEM64(this + 0x38);
            MEM64(x8) = this.lastScanResult;
            return this;
        }

        // RVA: 0x21F1BCC Offset: 0x21F1BCC
        public List<HudScannerUnit> get_ScannedUnitCache()
        {
            return this.scannedUnitCache;
        }

        // RVA: 0x21F1BD4 Offset: 0x21F1BD4
        public bool IsUnitInScanCache(Unit unit)
        {
            if ((*(0x3B0C5D6) & 1) != 0) {
                x1 = unit;
                x19 = unit;
                x20 = this;
                x21 = 0x3b0c000;
                goto L_21F1C3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<HudScannerUnit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<HudScannerUnit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<HudScannerUnit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<HudScannerUnit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C5D6) = 1;
            x21 = 0x3b0c000;
            L_21F1C3C:
            local_20 = f0;
            local_28 = f0;
            if (this.scannedUnitCache == 0) {
                x0 = this.scannedUnitCache;
                goto L_21F1CF8;
            }
            t1 = System.Collections.Generic.List<HudScannerUnit>.GetEnumerator(this.scannedUnitCache);
            local_20 = local_0;
            local_28 = local_8;
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<HudScannerUnit>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<HudScannerUnit>.MoveNext()));
            x23 = &slot(typeof(UnityEngine.Object));
            L_21F1C80:
            t2 = System.Collections.Generic.List.Enumerator<HudScannerUnit>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_21F1CC4;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_21F1CA4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_21F1CA4:
            t3 = UnityEngine.Object.op_Equality(this, unit);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_21F1C80;
            }
            x0 = t3;
            x19 = 1;
            x20 = 4;
            goto L_21F1CCC;
            L_21F1CC4:
            x19 = 0;
            x20 = 5;
            L_21F1CCC:
            System.Collections.Generic.List.Enumerator<HudScannerUnit>.Dispose((sp + 0x20));
            L_21F1CD8:
            return (x19 & (x20 == 4 ? 1 : 0));
            L_21F1CF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_21F1D04;
            L_21F1D04:
            if (x1 != 1) {
                x19 = x0;
                goto L_21F1D38;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<HudScannerUnit>.Dispose((sp + 0x20));
            if (MEM64(t4) != 0) {
                x20 = MEM64(t4);
                goto L_21F1D40;
            }
            x19 = 0;
            x20 = MEM64(t4);
            goto L_21F1CD8;
            L_21F1D38:
            x20 = 0;
            goto L_21F1D4C;
            L_21F1D40:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_21F1D4C:
            System.Collections.Generic.List.Enumerator<HudScannerUnit>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_21F1D64;
            _Unwind_Resume(x19);
            L_21F1D64:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x21F1D70 Offset: 0x21F1D70
        public void ClearTargetCache()
        {
            if ((*(0x3B0C5D7) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21F1D9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<HudScannerUnit>.Clear()));
            *(0x3B0C5D7) = 1;
            L_21F1D9C:
            if (this.scannedUnitCache == 0) goto L_21F1DDC;
            MEM32(this.scannedUnitCache + 0x18) = 0;
            MEM32(this.scannedUnitCache + 0x1C) = (MEM32(this.scannedUnitCache + 0x1C) + 1);
            if (MEM32(this.scannedUnitCache + 0x18) < 1) goto L_21F1DD0;
            System.Array.Clear(MEM64(this.scannedUnitCache + 0x10), 0, MEM32(this.scannedUnitCache + 0x18)); // tail call
            return;
            L_21F1DD0:
            return;
            L_21F1DDC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21F1DE0 Offset: 0x21F1DE0
        public void .ctor()
        {
            if ((*(0x3B0C5D8) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<HudScannerUnit>));
                goto L_21F1E20;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<HudScannerUnit>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<HudScannerUnit>));
            *(0x3B0C5D8) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<HudScannerUnit>));
            L_21F1E20:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21F1E70;
            System.Collections.Generic.List<HudScannerUnit>.ctor(x0, 0x64);
            this.scannedUnitCache = x0;
            IL2CPP_WRITE_BARRIER((this + 0x18), x0);
            this.AutoSearchTargetsInterval = 0x40000000;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_21F1E70:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
