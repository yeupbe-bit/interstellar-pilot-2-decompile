// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.SectorMap
// TypeDefIndex: 533
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.SectorMap
{
    public class SectorMapUnitItem : SectorMapItem
    {
        // ---- Fields ----
        public Unit Unit; // 0x30
        public bool UpdateImageSpriteEnabled; // 0x38
        private bool <ShowLabel>k__BackingField; // 0x39
        private bool <ShowSprite>k__BackingField; // 0x3A

        // ---- Methods ----

        // RVA: 0x21C2990 Offset: 0x21C2990
        public bool get_ShowLabel()
        {
            return this.<ShowLabel>k__BackingField;
        }

        // RVA: 0x21C2998 Offset: 0x21C2998
        public void set_ShowLabel(bool value)
        {
            this.<ShowLabel>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x21C29A4 Offset: 0x21C29A4
        public bool get_ShowSprite()
        {
            return this.<ShowSprite>k__BackingField;
        }

        // RVA: 0x21C29AC Offset: 0x21C29AC
        public void set_ShowSprite(bool value)
        {
            this.<ShowSprite>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x21C29B8 Offset: 0x21C29B8
        public override void Refresh()
        {
            if ((*(0x3B0C3CE) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_21C29EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C3CE) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_21C29EC:
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapItem.Reposition(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.Unit;
                goto L_21C2A08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.Unit;
            L_21C2A08:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_21C2A50;
            if (this.Unit == 0) {
                x0 = this.Unit;
                goto L_21C2A5C;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_IsPlayerCurrentUnit(this.Unit);
            MEM8(this + 0x18) = ((-t2) & 1);
            if (this.UpdateImageSpriteEnabled == 0) goto L_21C2A50;
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapUnitItem.UpdateImageSprite(this); // tail call
            return;
            L_21C2A50:
            return;
            L_21C2A5C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C0280 Offset: 0x21C0280
        public string GetLabelText()
        {
            if ((*(0x3B0C3CF) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(string));
                x24 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_21C0350;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string[]));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UnitNamer));
            IL2CPP_RUNTIME_CLASS_INIT("<b>" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("</b>" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("</b><br>" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("CustomWaypoint" /* string literal */);
            *(0x3B0C3CF) = 1;
            x21 = &slot(typeof(string));
            x24 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_21C0350:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(x21) + 0xB8));
                x21 = this.Unit;
                goto L_21C0370;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = MEM64(MEM64(MEM64(x21) + 0xB8));
            x21 = this.Unit;
            L_21C0370:
            t1 = Pixelfactor.IP.Engine.UnitExtensions.IsPlayerCustomPathTarget(x21);
            if ((t1 & 1) == 0) goto L_21C0398;
            t2 = Pixelfactor.IP.UnityRichTextHelper.InlineSprite("CustomWaypoint" /* string literal */);
            x20 = t2;
            L_21C0398:
            if (this.Unit == 0) {
                x0 = this.Unit;
                goto L_21C0968;
            }
            t3 = Pixelfactor.IP.Engine.Unit.get_IsOwnedByPlayer(this.Unit);
            if ((t3 & 1) == 0) {
                x28 = &slot(typeof(Pixelfactor.IP.UnitNamer));
                goto L_21C0518;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = this.Unit;
                x23 = &slot(typeof(UnityEngine.Object));
                x28 = &slot(typeof(Pixelfactor.IP.UnitNamer));
                goto L_21C03D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = this.Unit;
            x23 = &slot(typeof(UnityEngine.Object));
            x28 = &slot(typeof(Pixelfactor.IP.UnitNamer));
            L_21C03D0:
            t4 = Pixelfactor.IP.Engine.UnitExtensions.GetFleet(x21);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = t4;
                goto L_21C03F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = t4;
            L_21C03F4:
            t5 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t5 & 1) == 0) goto L_21C0518;
            if (x21 == 0) {
                x0 = t5;
                goto L_21C0968;
            }
            if (MEM64(x21 + 0x128) == 0) {
                x0 = t5;
                goto L_21C0968;
            }
            if (MEM64(this + 0x28) == 0) {
                x0 = t5;
                goto L_21C0968;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = MEM64(MEM64(this + 0x28) + 0xC0);
                x26 = MEM32(MEM64(x21 + 0x128) + 0x18);
                goto L_21C0434;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = MEM64(MEM64(this + 0x28) + 0xC0);
            x26 = MEM32(MEM64(x21 + 0x128) + 0x18);
            L_21C0434:
            t6 = UnityEngine.Object.op_Inequality(x22, 0);
            if (x26 >= 2) {
                x0 = t6;
                x25 = &slot(typeof(string[]));
                x27 = &slot("<b>" /* string literal */);
                goto L_21C0564;
            }
            if ((t6 & 1) == 0) {
                x27 = &slot("<b>" /* string literal */);
                goto L_21C0618;
            }
            if (MEM64(this + 0x28) == 0) {
                x0 = t6;
                goto L_21C0968;
            }
            if (MEM64(MEM64(this + 0x28) + 0xC0) == 0) {
                x0 = MEM64(MEM64(this + 0x28) + 0xC0);
                goto L_21C0968;
            }
            t7 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMapCurrentTargetController.SelectedFleet(MEM64(MEM64(this + 0x28) + 0xC0));
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = t7;
                x25 = &slot(typeof(string[]));
                x27 = &slot("<b>" /* string literal */);
                goto L_21C0494;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = t7;
            x25 = &slot(typeof(string[]));
            x27 = &slot("<b>" /* string literal */);
            L_21C0494:
            t8 = UnityEngine.Object.op_Equality(x21, x22);
            if ((t8 & 1) == 0) goto L_21C0618;
            il2cpp_helper_0xB0E9F0(MEM64(x25));
            if (x0 == 0) goto L_21C0968;
            if (x20 == 0) {
                x21 = x0;
                goto L_21C04D4;
            }
            il2cpp_helper_0xB0EA84(x20);
            if (x0 == 0) goto L_21C0970;
            x21 = x0;
            L_21C04D4:
            if (MEM32(x21 + 0x18) == 0) goto L_21C096C;
            MEM64(x21 + 0x20) = x20;
            IL2CPP_WRITE_BARRIER((x21 + 0x20), x20);
            if (MEM64(x27) == 0) {
                x1 = MEM64(x27);
                goto L_21C06A0;
            }
            il2cpp_helper_0xB0EA84(MEM64(x27));
            if (x0 == 0) goto L_21C0970;
            x1 = MEM64(x27);
            x8 = MEM64(x27);
            goto L_21C06A4;
            L_21C0518:
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x19 = this.Unit;
                goto L_21C052C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x19 = this.Unit;
            L_21C052C:
            t9 = Pixelfactor.IP.UnitNamer.GetNameAndFactionShortNameInParenthesisForPlayer(x19, 1);
            return System.String.Concat(x20, t9); // tail call
            L_21C0564:
            if ((x0 & 1) == 0) goto L_21C0640;
            if (MEM64(x19 + 0x28) == 0) goto L_21C0968;
            if (MEM64(MEM64(x19 + 0x28) + 0xC0) == 0) {
                x0 = MEM64(MEM64(x19 + 0x28) + 0xC0);
                goto L_21C0968;
            }
            t10 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMapCurrentTargetController.SelectedFleet(MEM64(MEM64(x19 + 0x28) + 0xC0));
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = t10;
                goto L_21C0594;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = t10;
            L_21C0594:
            t11 = UnityEngine.Object.op_Equality(x21, x22);
            if ((t11 & 1) == 0) goto L_21C0640;
            il2cpp_helper_0xB0E9F0(MEM64(x25));
            if (x0 == 0) goto L_21C0968;
            if (x20 == 0) {
                x21 = x0;
                goto L_21C05D4;
            }
            il2cpp_helper_0xB0EA84(x20);
            if (x0 == 0) goto L_21C0970;
            x21 = x0;
            L_21C05D4:
            if (MEM32(x21 + 0x18) == 0) goto L_21C096C;
            MEM64(x21 + 0x20) = x20;
            IL2CPP_WRITE_BARRIER((x21 + 0x20), x20);
            if (MEM64(x27) == 0) {
                x1 = MEM64(x27);
                goto L_21C074C;
            }
            il2cpp_helper_0xB0EA84(MEM64(x27));
            if (x0 == 0) goto L_21C0970;
            x1 = MEM64(x27);
            x8 = MEM64(x27);
            goto L_21C0750;
            L_21C0618:
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x19 = MEM64(x19 + 0x30);
                goto L_21C062C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x19 = MEM64(x19 + 0x30);
            L_21C062C:
            t12 = Pixelfactor.IP.UnitNamer.GetNameAndFactionShortNameInParenthesisForPlayer(x19, 1);
            x0 = t12;
            goto L_21C0670;
            L_21C0640:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x19 = MEM64(x19 + 0x30);
                goto L_21C0654;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x19 = MEM64(x19 + 0x30);
            L_21C0654:
            t13 = Pixelfactor.IP.Engine.UnitExtensions.GetFleet(x19);
            if (t13 == 0) {
                x0 = t13;
                goto L_21C0968;
            }
            t14 = Pixelfactor.IP.Engine.Fleet.GetFriendlyName(t13, 1);
            x0 = t14;
            L_21C0670:
            return System.String.Concat(x20, MEM64(x27), x0, local_b0); // tail call
            L_21C06A0:
            x8 = 0;
            L_21C06A4:
            if (MEM32(x21 + 0x18) <= 1) goto L_21C096C;
            MEM64(x21 + 0x28) = x8;
            IL2CPP_WRITE_BARRIER((x21 + 0x28), x1);
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x20 = MEM64(x19 + 0x30);
                goto L_21C06D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x20 = MEM64(x19 + 0x30);
            L_21C06D0:
            t15 = Pixelfactor.IP.UnitNamer.GetNameAndFactionShortNameInParenthesisForPlayer(x20, 1);
            if (t15 == 0) {
                x0 = t15;
                x20 = t15;
                goto L_21C06FC;
            }
            il2cpp_helper_0xB0EA84(t15);
            if (x0 == 0) goto L_21C0970;
            x20 = t15;
            L_21C06FC:
            if (MEM32(x21 + 0x18) <= 2) goto L_21C096C;
            MEM64(x21 + 0x30) = x20;
            IL2CPP_WRITE_BARRIER((x21 + 0x30), x20);
            if ("</b><br>" /* string literal */ == 0) {
                x1 = "</b><br>" /* string literal */;
                goto L_21C080C;
            }
            il2cpp_helper_0xB0EA84("</b><br>" /* string literal */);
            if (x0 == 0) goto L_21C0970;
            x1 = "</b><br>" /* string literal */;
            x8 = "</b><br>" /* string literal */;
            goto L_21C0810;
            L_21C074C:
            x8 = 0;
            L_21C0750:
            if (MEM32(x21 + 0x18) <= 1) goto L_21C096C;
            MEM64(x21 + 0x28) = x8;
            IL2CPP_WRITE_BARRIER((x21 + 0x28), x1);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = MEM64(x19 + 0x30);
                goto L_21C077C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = MEM64(x19 + 0x30);
            L_21C077C:
            t16 = Pixelfactor.IP.Engine.UnitExtensions.GetFleet(x20);
            if (t16 == 0) {
                x0 = t16;
                goto L_21C0968;
            }
            t17 = Pixelfactor.IP.Engine.Fleet.GetFriendlyName(t16, 1);
            if (t17 == 0) {
                x0 = t17;
                x20 = t17;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21C07BC;
            }
            il2cpp_helper_0xB0EA84(t17);
            if (x0 == 0) goto L_21C0970;
            x20 = t17;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21C07BC:
            if (MEM32(x21 + 0x18) <= 2) goto L_21C096C;
            MEM64(x21 + 0x30) = x20;
            IL2CPP_WRITE_BARRIER((x21 + 0x30), x20);
            if ("</b><br>" /* string literal */ == 0) {
                x1 = "</b><br>" /* string literal */;
                goto L_21C0854;
            }
            il2cpp_helper_0xB0EA84("</b><br>" /* string literal */);
            if (x0 == 0) goto L_21C0970;
            x1 = "</b><br>" /* string literal */;
            x8 = "</b><br>" /* string literal */;
            goto L_21C0858;
            L_21C080C:
            x8 = 0;
            L_21C0810:
            if (MEM32(x21 + 0x18) <= 3) goto L_21C096C;
            MEM64(x21 + 0x38) = x8;
            IL2CPP_WRITE_BARRIER((x21 + 0x38), x1);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x19 = MEM64(x19 + 0x30);
                goto L_21C083C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x19 = MEM64(x19 + 0x30);
            L_21C083C:
            t18 = Pixelfactor.IP.Engine.UnitExtensions.GetFleet(x19);
            x0 = t18;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            goto L_21C087C;
            L_21C0854:
            x8 = 0;
            L_21C0858:
            if (MEM32(x21 + 0x18) <= 3) goto L_21C096C;
            MEM64(x21 + 0x38) = x8;
            IL2CPP_WRITE_BARRIER((x21 + 0x38), x1);
            t19 = Pixelfactor.IP.Engine.UnitExtensions.GetFleet(MEM64(x19 + 0x30));
            x0 = t19;
            L_21C087C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = x0;
                goto L_21C0894;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = x0;
            L_21C0894:
            if (*(0x3B067FB) != 0) goto L_21C08B4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21C08B4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_21C08C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_21C08C8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21C0968;
            }
            t20 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x20 = t20;
                goto L_21C08FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x20 = t20;
            L_21C08FC:
            t21 = Pixelfactor.IP.UI.Screens.OrdersHelper.GetOrdersTextAndFleetStatus(x19, x20);
            if (t21 == 0) {
                x0 = t21;
                x19 = t21;
                goto L_21C0928;
            }
            il2cpp_helper_0xB0EA84(t21);
            if (x0 == 0) goto L_21C0970;
            x19 = t21;
            L_21C0928:
            if (MEM32(x21 + 0x18) <= 4) goto L_21C096C;
            MEM64(x21 + 0x40) = x19;
            IL2CPP_WRITE_BARRIER((x21 + 0x40), x19);
            return System.String.Concat(x21); // tail call
            L_21C0968:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21C096C:
            il2cpp_helper_0xB0EBC8(x0);
            L_21C0970:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x21C2A60 Offset: 0x21C2A60
        public void UpdateImageSprite()
        {
            if ((*(0x3B0C3D0) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21C2A98;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0C3D0) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21C2A98:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this + 0x20);
                goto L_21C2AAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this + 0x20);
            L_21C2AAC:
            if (*(0x3B067FB) != 0) goto L_21C2ACC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21C2ACC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21C2AE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21C2AE0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21C2B4C;
            if (this.Unit == 0) goto L_21C2B4C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210);
                goto L_21C2B4C;
            }
            t1 = Pixelfactor.IP.Engine.EngineResources.GetUnitClassThumbnailIconSpriteOrDefault(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210), MEM64(this.Unit + 0xE0));
            if (x20 == 0) {
                x0 = t1;
                goto L_21C2B4C;
            }
            UnityEngine.UI.Image.set_sprite(x20, t1);
            t2 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMapUnitItem.GetImageSpriteColor(this);
            if (MEM64(this + 0x20) == 0) {
                x0 = t2;
                goto L_21C2B4C;
            }
            goto MEM64(MEM64(MEM64(this + 0x20)) + 0x2A8); // indirect jump / switch
            L_21C2B4C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C2B50 Offset: 0x21C2B50
        private Color GetImageSpriteColor()
        {
            if ((*(0x3B0C3D1) & 1) != 0) {
                x19 = this;
                goto L_21C2B90;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C3D1) = 1;
            L_21C2B90:
            if (this.Unit == 0) {
                x0 = this.Unit;
                goto L_21C2D10;
            }
            t1 = Pixelfactor.IP.Engine.Unit.get_ShowWithOwnershipColours(this.Unit);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_21C2C64;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21C2BBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21C2BBC:
            if (*(0x3B067FB) != 0) {
                x22 = 0x3b06000;
                goto L_21C2BDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x22 = 0x3b06000;
            L_21C2BDC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21C2BF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21C2BF0:
            if (this.Unit == 0) goto L_21C2D10;
            if (MEM8(x22 + 0x7FB) != 0) {
                x19 = MEM64(this.Unit + 0xA8);
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21C2C20;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x22 + 0x7FB) = 1;
            x0 = MEM64(x20);
            x19 = MEM64(this.Unit + 0xA8);
            x21 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            L_21C2C20:
            if (MEM32(x0 + 0xE0) != 0) goto L_21C2C30;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x20);
            L_21C2C30:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21C2D10;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (x21 == 0) {
                x0 = t2;
                goto L_21C2D10;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.GetFactionHostilityColor(x21, x19, t2);
            f8 = f0;
            x0 = t3;
            goto L_21C2CF8;
            L_21C2C64:
            if (MEM64(x19 + 0x30) == 0) goto L_21C2D10;
            if (MEM64(MEM64(x19 + 0x30) + 0xE0) == 0) goto L_21C2D10;
            if (MEM32(MEM64(MEM64(x19 + 0x30) + 0xE0) + 0xE0) == 0x800) {
                f8 = ?;
                x8 = MEM64(MEM64(x19 + 0x30) + 0xE0);
                goto L_21C2C8C;
            }
            if (MEM32(MEM64(MEM64(x19 + 0x30) + 0xE0) + 0xE0) != 0x400) {
                f8 = ?;
                goto L_21C2CEC;
            }
            f8 = ?;
            x8 = MEM64(MEM64(x19 + 0x30) + 0xE0);
            L_21C2C8C:
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(x8 + 0x40);
                goto L_21C2CA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(x8 + 0x40);
            L_21C2CA8:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_21C2CF8;
            }
            if (MEM64(x19 + 0x30) == 0) {
                x0 = t4;
                goto L_21C2D10;
            }
            if (MEM64(MEM64(x19 + 0x30) + 0xE0) == 0) {
                x0 = t4;
                goto L_21C2D10;
            }
            if (MEM64(MEM64(MEM64(x19 + 0x30) + 0xE0) + 0x40) == 0) {
                x0 = t4;
                goto L_21C2D10;
            }
            f8 = MEM32(MEM64(MEM64(MEM64(x19 + 0x30) + 0xE0) + 0x40) + 0x58);
            x0 = t4;
            goto L_21C2CF8;
            L_21C2CEC:
            L_21C2CF8:
            return x0;
            L_21C2D10:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C2D14 Offset: 0x21C2D14
        protected override Vector3 GetRotation()
        {
            if (this.Unit == 0) {
                x0 = this.Unit;
                goto L_21C2D48;
            }
            t1 = UnityEngine.Component.get_transform(this.Unit);
            if (t1 == 0) {
                x0 = t1;
                goto L_21C2D48;
            }
            t2 = UnityEngine.Transform.get_eulerAngles(t1);
            return t2;
            L_21C2D48:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C2D4C Offset: 0x21C2D4C
        protected override Vector3 GetWorldPosition()
        {
            if (this.Unit == 0) {
                x0 = this.Unit;
                goto L_21C2D70;
            }
            t1 = UnityEngine.Component.get_transform(this.Unit);
            if (t1 == 0) {
                x0 = t1;
                goto L_21C2D70;
            }
            return UnityEngine.Transform.get_position(t1); // tail call
            L_21C2D70:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C2D74 Offset: 0x21C2D74
        protected override Nullable<Vector2> GetSize()
        {
            if ((*(0x3B0C3D2) & 1) != 0) {
                x19 = this;
                goto L_21C2DA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector2>..ctor()));
            *(0x3B0C3D2) = 1;
            L_21C2DA4:
            if (MEM64(this + 0x28) == 0) {
                x0 = MEM64(this + 0x28);
                goto L_21C2DE8;
            }
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.GetUnitDrawSizes(MEM64(this + 0x28), this.Unit);
            local_0 = 0;
            local_8 = 0;
            System.Nullable<Vector2>.ctor(sp, methodof(System.Nullable<Vector2>..ctor()));
            return 0;
            L_21C2DE8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C2DEC Offset: 0x21C2DEC
        public override float get_MinDrawSize()
        {
            if ((*(0x3B0C3D3) & 1) != 0) {
                x19 = this;
                goto L_21C2E18;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C3D3) = 1;
            L_21C2E18:
            if (this.Unit == 0) {
                x0 = this.Unit;
                goto L_21C2EBC;
            }
            t1 = Pixelfactor.IP.Engine.Unit.get_IsPlayerCurrentUnitOrRoot(this.Unit);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_21C2E3C;
            }
            if (MEM64(this + 0x28) == 0) {
                x0 = t1;
                goto L_21C2EBC;
            }
            x0 = t1;
            x8 = (MEM64(this + 0x28) + 0xb8);
            goto L_21C2EAC;
            L_21C2E3C:
            if (this.Unit == 0) goto L_21C2EBC;
            if (MEM64(this.Unit + 0xE0) == 0) goto L_21C2EBC;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this.Unit + 0xE0) + 0x40);
                goto L_21C2E68;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(this.Unit + 0xE0) + 0x40);
            L_21C2E68:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_21C2EA0;
            }
            if (this.Unit == 0) {
                x0 = t2;
                goto L_21C2EBC;
            }
            if (MEM64(this.Unit + 0xE0) == 0) {
                x0 = t2;
                goto L_21C2EBC;
            }
            if (MEM64(MEM64(this.Unit + 0xE0) + 0x40) == 0) {
                x0 = t2;
                goto L_21C2EBC;
            }
            if (MEM32(MEM64(MEM64(this.Unit + 0xE0) + 0x40) + 0x70) >= 0) {
                x0 = t2;
                x8 = (MEM64(MEM64(this.Unit + 0xE0) + 0x40) + 0x70);
                goto L_21C2EAC;
            }
            x0 = t2;
            L_21C2EA0:
            if (MEM64(this + 0x28) == 0) goto L_21C2EBC;
            x8 = (MEM64(this + 0x28) + 0xbc);
            L_21C2EAC:
            return x0;
            L_21C2EBC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C2EC0 Offset: 0x21C2EC0
        protected override bool ShouldShowSprite()
        {
            if ((*(0x3B0C3D4) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_21C2EF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C3D4) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_21C2EF4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.Unit;
                goto L_21C2F08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.Unit;
            L_21C2F08:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_21C2F2C;
            x0 = (this.<ShowSprite>k__BackingField != 0 ? 1 : 0);
            goto L_21C2F30;
            L_21C2F2C:
            x0 = 0;
            L_21C2F30:
            return x0;
        }

        // RVA: 0x21C2F3C Offset: 0x21C2F3C
        protected virtual string GetLabel()
        {
            if ((*(0x3B0C3D5) & 1) != 0) {
                x19 = this;
                goto L_21C2F98;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Wormhole>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT("Wormhole" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("To " /* string literal */);
            *(0x3B0C3D5) = 1;
            L_21C2F98:
            if (this.Unit == 0) {
                x0 = this.Unit;
                goto L_21C3098;
            }
            t1 = Pixelfactor.IP.Engine.Unit.get_UnitType(this.Unit);
            if (t1 != 8) goto L_21C304C;
            if (this.Unit == 0) {
                x0 = this.Unit;
                goto L_21C3098;
            }
            t2 = UnityEngine.Component.GetComponent<object>(this.Unit);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t2;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_21C2FE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t2;
            x21 = &slot(typeof(UnityEngine.Object));
            L_21C2FE8:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_21C304C;
            if (x20 == 0) {
                x0 = t3;
                goto L_21C3098;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = MEM64(x20 + 0x18);
                goto L_21C3014;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = MEM64(x20 + 0x18);
            L_21C3014:
            t4 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t4 & 1) == 0) goto L_21C3080;
            if (x19 == 0) {
                x0 = t4;
                goto L_21C3098;
            }
            return System.String.Concat("To " /* string literal */, MEM64(x19 + 0xB0)); // tail call
            L_21C304C:
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x19 = MEM64(x19 + 0x30);
                goto L_21C3068;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x19 = MEM64(x19 + 0x30);
            L_21C3068:
            return Pixelfactor.IP.Engine.UnitExtensions.GetFriendlyName(x19, 0); // tail call
            L_21C3080:
            return "Wormhole" /* string literal */;
            L_21C3098:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C309C Offset: 0x21C309C
        public void .ctor()
        {
            this.UpdateImageSpriteEnabled = 1;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
