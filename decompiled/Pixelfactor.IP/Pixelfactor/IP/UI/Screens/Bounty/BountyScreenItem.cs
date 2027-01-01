// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Bounty
// TypeDefIndex: 866
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Bounty
{
    public class BountyScreenItem : ScrollListItem<FactionBountyItem>
    {
        // ---- Fields ----
        public TextMeshProUGUI WantedByText; // 0x38
        public TextMeshProUGUI RewardCreditsText; // 0x40
        public TextMeshProUGUI PilotNameText; // 0x48
        public TextMeshProUGUI FactionText; // 0x50
        public TextMeshProUGUI LastKnownLocationText; // 0x58
        private static StringBuilder stringBuilder; // 0x0

        // ---- Methods ----

        // RVA: 0x1EA9780 Offset: 0x1EA9780
        private Faction get_LocalFaction()
        {
            if ((*(0x3B0A725) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EA97BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A725) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EA97BC:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1EA97CC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1EA97CC:
            if (*(0x3B067FB) != 0) goto L_1EA97EC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1EA97EC:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1EA9808;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            x20 = &slot(typeof(UnityEngine.Object));
            L_1EA9808:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EA9824;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            L_1EA9824:
            t1 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t1 & 1) == 0) goto L_1EA9850;
            if (x19 == 0) {
                x0 = t1;
                goto L_1EA9860;
            }
            return Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(x19); // tail call
            L_1EA9850:
            return 0;
            L_1EA9860:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA9864 Offset: 0x1EA9864
        private void RefreshWantedByText()
        {
            t1 = Pixelfactor.IP.UI.Screens.Bounty.BountyScreenItem.GetWantedByText(this);
            if (this.WantedByText == 0) {
                x0 = t1;
                goto L_1EA98C0;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this.WantedByText) + 0x558))(this.WantedByText, t1, MEM64(MEM64(this.WantedByText) + 0x560), x3, x4, x5, x6, x7);
            t3 = Pixelfactor.IP.UI.Screens.Bounty.BountyScreenItem.GetWantedByTextColor(this);
            if (this.WantedByText == 0) {
                x0 = t3;
                goto L_1EA98C0;
            }
            goto MEM64(MEM64(this.WantedByText) + 0x2A8); // indirect jump / switch
            L_1EA98C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA98E8 Offset: 0x1EA98E8
        private Color GetWantedByTextColor()
        {
            if (MEM64(this + 0x18) == 0) {
                x0 = this;
                goto L_1EA9900;
            }
            return Pixelfactor.IP.UI.Screens.Bounty.BountyScreenItem.GetFactionColor(this, MEM64(MEM64(this + 0x18) + 0x10)); // tail call
            L_1EA9900:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x1EA9A54 Offset: 0x1EA9A54
        private Color GetPilotFactionTextColor()
        {
            if (MEM64(this + 0x18) == 0) {
                x0 = this;
                goto L_1EA9A74;
            }
            if (MEM64(MEM64(this + 0x18) + 0x18) == 0) goto L_1EA9A74;
            return Pixelfactor.IP.UI.Screens.Bounty.BountyScreenItem.GetFactionColor(this, MEM64(MEM64(MEM64(this + 0x18) + 0x18) + 0x88)); // tail call
            L_1EA9A74:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x1EA9904 Offset: 0x1EA9904
        private Color GetFactionColor(Faction faction)
        {
            if ((*(0x3B0A726) & 1) != 0) {
                x1 = faction;
                x19 = faction;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EA9944;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A726) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EA9944:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1EA9954;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1EA9954:
            if (*(0x3B067FB) != 0) goto L_1EA9974;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1EA9974:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1EA9990;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            x21 = &slot(typeof(UnityEngine.Object));
            L_1EA9990:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EA99AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            L_1EA99AC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1EA9A20;
            }
            t2 = Pixelfactor.IP.UI.Screens.Bounty.BountyScreenItem.get_LocalFaction(t1);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = t2;
                goto L_1EA99DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = t2;
            L_1EA99DC:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1EA9A34;
            }
            if (x21 == 0) {
                x0 = t3;
                goto L_1EA9A50;
            }
            t4 = Pixelfactor.IP.Engine.Factions.Faction.get_IsValidInGame(x21);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1EA9A34;
            }
            if (x20 == 0) {
                x0 = t4;
                goto L_1EA9A50;
            }
            t5 = Pixelfactor.IP.Engine.EngineASX.GetFactionHostilityColor(x20, faction, x21);
            x0 = t5;
            goto L_1EA9A44;
            L_1EA9A20:
            goto L_1EA9A44;
            L_1EA9A34:
            if (x20 == 0) goto L_1EA9A50;
            t6 = Pixelfactor.IP.Engine.EngineASX.get_AttitudeNeutralColor(x20);
            x0 = t6;
            L_1EA9A44:
            return x0;
            L_1EA9A50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA98C4 Offset: 0x1EA98C4
        private string GetWantedByText()
        {
            if (MEM64(this + 0x18) == 0) {
                x0 = this;
                goto L_1EA98E4;
            }
            if (MEM64(MEM64(this + 0x18) + 0x10) == 0) {
                x0 = MEM64(MEM64(this + 0x18) + 0x10);
                goto L_1EA98E4;
            }
            return Pixelfactor.IP.Engine.Factions.Faction.GetLongNameElseShort(MEM64(MEM64(this + 0x18) + 0x10)); // tail call
            L_1EA98E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA9A78 Offset: 0x1EA9A78
        private void RefreshReward()
        {
            if ((*(0x3B0A727) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1EA9AA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            *(0x3B0A727) = 1;
            L_1EA9AA4:
            if (MEM64(this + 0x18) == 0) goto L_1EA9B00;
            if (MEM32(typeof(Pixelfactor.IP.Engine.TextFormattingHelper) + 0xE0) != 0) {
                x19 = this.RewardCreditsText;
                x20 = MEM32(MEM64(this + 0x18) + 0x20);
                goto L_1EA9ACC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            x19 = this.RewardCreditsText;
            x20 = MEM32(MEM64(this + 0x18) + 0x20);
            L_1EA9ACC:
            t1 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatCreditsWithDashForZero(x20, 0);
            if (x19 == 0) {
                x0 = t1;
                goto L_1EA9B00;
            }
            goto MEM64(MEM64(x19) + 0x558); // indirect jump / switch
            L_1EA9B00:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA9B04 Offset: 0x1EA9B04
        public override void Refresh()
        {
            if ((*(0x3B0A728) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<FactionBountyItem>.Refresh()));
                goto L_1EA9B38;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<FactionBountyItem>.Refresh()));
            *(0x3B0A728) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<FactionBountyItem>.Refresh()));
            L_1EA9B38:
            Pixelfactor.IP.UI.ScrollListItem<object>.Refresh(this);
            if (MEM64(this + 0x18) == 0) {
                x0 = MEM64(this + 0x18);
                goto L_1EA9B94;
            }
            t1 = Pixelfactor.IP.Engine.Factions.Bounty.FactionBountyItem.get_IsValid(MEM64(this + 0x18));
            if ((t1 & 1) == 0) goto L_1EA9B88;
            Pixelfactor.IP.UI.Screens.Bounty.BountyScreenItem.RefreshLastKnownLocation(this);
            Pixelfactor.IP.UI.Screens.Bounty.BountyScreenItem.RefreshReward(this);
            Pixelfactor.IP.UI.Screens.Bounty.BountyScreenItem.RefreshWantedByText(this);
            Pixelfactor.IP.UI.Screens.Bounty.BountyScreenItem.RefreshPilotNameText(this);
            Pixelfactor.IP.UI.Screens.Bounty.BountyScreenItem.RefreshPilotFactionText(this); // tail call
            return;
            L_1EA9B88:
            return;
            L_1EA9B94:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA9C14 Offset: 0x1EA9C14
        private void RefreshPilotFactionText()
        {
            if ((*(0x3B0A729) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1EA9C40;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            *(0x3B0A729) = 1;
            L_1EA9C40:
            if (MEM64(this + 0x18) == 0) goto L_1EA9CC8;
            if (MEM64(MEM64(this + 0x18) + 0x18) == 0) goto L_1EA9CC8;
            if (MEM32(typeof(Pixelfactor.IP.Engine.FactionExtensions) + 0xE0) != 0) {
                x20 = this.FactionText;
                x21 = MEM64(MEM64(MEM64(this + 0x18) + 0x18) + 0x88);
                goto L_1EA9C70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            x20 = this.FactionText;
            x21 = MEM64(MEM64(MEM64(this + 0x18) + 0x18) + 0x88);
            L_1EA9C70:
            t1 = Pixelfactor.IP.Engine.FactionExtensions.GetDescriptiveFactionName(x21, 0);
            if (x20 == 0) {
                x0 = t1;
                goto L_1EA9CC8;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x558))(x20, t1, MEM64(MEM64(x20) + 0x560), x3, x4, x5, x6, x7);
            t3 = Pixelfactor.IP.UI.Screens.Bounty.BountyScreenItem.GetPilotFactionTextColor(this);
            if (this.FactionText == 0) {
                x0 = t3;
                goto L_1EA9CC8;
            }
            goto MEM64(MEM64(this.FactionText) + 0x2A8); // indirect jump / switch
            L_1EA9CC8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA9BC8 Offset: 0x1EA9BC8
        private void RefreshPilotNameText()
        {
            if (MEM64(this + 0x18) == 0) {
                x0 = this;
                goto L_1EA9C10;
            }
            if (MEM64(MEM64(this + 0x18) + 0x18) == 0) goto L_1EA9C10;
            t1 = Pixelfactor.IP.Engine.Person.GetNameAndTitleOrFullRank(MEM64(MEM64(this + 0x18) + 0x18), 0);
            if (this.PilotNameText == 0) {
                x0 = t1;
                goto L_1EA9C10;
            }
            goto MEM64(MEM64(this.PilotNameText) + 0x558); // indirect jump / switch
            L_1EA9C10:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA9B98 Offset: 0x1EA9B98
        private void RefreshLastKnownLocation()
        {
            t1 = Pixelfactor.IP.UI.Screens.Bounty.BountyScreenItem.GetLastKnownLocationText(this);
            if (this.LastKnownLocationText == 0) {
                x0 = t1;
                goto L_1EA9BC4;
            }
            goto MEM64(MEM64(this.LastKnownLocationText) + 0x558); // indirect jump / switch
            L_1EA9BC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA9CCC Offset: 0x1EA9CCC
        private string GetLastKnownLocationText()
        {
            if ((*(0x3B0A72A) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1EA9D08;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Bounty.BountyScreenItem));
            IL2CPP_RUNTIME_CLASS_INIT("Unknown" /* string literal */);
            *(0x3B0A72A) = 1;
            L_1EA9D08:
            if (MEM64(this + 0x18) == 0) goto L_1EA9D78;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.Bounty.BountyScreenItem) + 0xE0) != 0) {
                x19 = MEM64(MEM64(this + 0x18) + 0x48);
                x20 = MEM64(MEM64(this + 0x18) + 0x50);
                x21 = MEM64(MEM64(this + 0x18) + 0x40);
                x22 = MEM64(MEM64(this + 0x18) + 0x28);
                x23 = &slot("Unknown" /* string literal */);
                goto L_1EA9D3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.Bounty.BountyScreenItem));
            x19 = MEM64(MEM64(this + 0x18) + 0x48);
            x20 = MEM64(MEM64(this + 0x18) + 0x50);
            x21 = MEM64(MEM64(this + 0x18) + 0x40);
            x22 = MEM64(MEM64(this + 0x18) + 0x28);
            x23 = &slot("Unknown" /* string literal */);
            L_1EA9D3C:
            t1 = Pixelfactor.IP.UI.Screens.Bounty.BountyScreenItem.GetLastKnownLocationText(x22, x21, x19);
            t2 = System.String.IsNullOrWhiteSpace(t1);
            return ((t2 & 1) != 0 ? MEM64(x23) : t1);
            L_1EA9D78:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA9D7C Offset: 0x1EA9D7C
        public static string GetLastKnownLocationText(Sector sector, Unit unit, Nullable<double> time)
        {
            local_10 = time;
            local_18 = x3;
            if ((*(0x3B0A72B) & 1) != 0) {
                x1 = unit;
                x19 = time;
                x2 = time;
                x20 = unit;
                x21 = sector;
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_1EA9E38;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Bounty.BountyScreenItem));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<double>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<double>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(" " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" in " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" ago" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" just now" /* string literal */);
            *(0x3B0A72B) = 1;
            x24 = &slot(typeof(UnityEngine.Object));
            L_1EA9E38:
            local_8 = 0;
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_1EA9E4C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_1EA9E4C:
            t1 = UnityEngine.Object.op_Inequality(sector, 0);
            if ((t1 & 1) == 0) {
                x0 = 0;
                goto L_1EAA160;
            }
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.Bounty.BountyScreenItem) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.Screens.Bounty.BountyScreenItem);
                x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.Bounty.BountyScreenItem));
                goto L_1EA9E84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.Bounty.BountyScreenItem));
            x0 = typeof(Pixelfactor.IP.UI.Screens.Bounty.BountyScreenItem);
            x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.Bounty.BountyScreenItem));
            L_1EA9E84:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_1EAA17C;
            }
            System.Text.StringBuilder.set_Length(MEM64(MEM64(x0 + 0xB8)), 0);
            t2 = Pixelfactor.IP.UI.Screens.Bounty.BountyScreenItem.GetLastKnownSectorName(sector);
            if (MEM64(MEM64(MEM64(x23) + 0xB8)) == 0) {
                x0 = t2;
                goto L_1EAA17C;
            }
            System.Text.StringBuilder.Append(MEM64(MEM64(MEM64(x23) + 0xB8)), t2);
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_1EA9ED4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_1EA9ED4:
            t3 = UnityEngine.Object.op_Inequality(unit, 0);
            if ((t3 & 1) == 0) goto L_1EA9F60;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_1EA9F04;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_1EA9F04:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8));
                x22 = &slot(" in " /* string literal */);
                goto L_1EA9F28;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = MEM64(MEM64(x0 + 0xB8));
            x22 = &slot(" in " /* string literal */);
            L_1EA9F28:
            t4 = Pixelfactor.IP.Engine.UnitExtensions.GetFriendlyName(unit, 0);
            t5 = System.String.Concat(MEM64(x22), t4);
            if (x21 == 0) {
                x0 = t5;
                goto L_1EAA17C;
            }
            System.Text.StringBuilder.Append(x21, t5);
            L_1EA9F60:
            if ((time & 0xff) == 0) goto L_1EAA134;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EA9F80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EA9F80:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_1EA9FA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_1EA9FA0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1EA9FB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1EA9FB4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1EAA17C;
            t6 = System.Nullable<double>.get_Value((sp + 0x10));
            if (MEM8(x21 + 0x7FB) != 0) {
                f8 = t6;
                x19 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x718);
                goto L_1EA9FF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            f8 = t6;
            x19 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x718);
            L_1EA9FF8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1EAA00C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1EAA00C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1EAA17C;
            if (x19 == 0) goto L_1EAA17C;
            t7 = Pixelfactor.IP.Engine.DateAndTimeUtils.GetGameWorldTimespanFromSeconds(x19, 0, x2);
            local_8 = t7;
            t8 = System.TimeSpan.get_TotalMinutes((sp + 8));
            if (t8 <= 0) goto L_1EAA100;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1EAA058;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1EAA058:
            if (MEM8(x21 + 0x7FB) != 0) goto L_1EAA074;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_1EAA074:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1EAA088;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1EAA088:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1EAA17C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x718) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x718);
                goto L_1EAA17C;
            }
            t9 = Pixelfactor.IP.Engine.DateAndTimeUtils.GetShortTimespanDescription(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x718), t7);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x19 = t9;
                x20 = &slot(" " /* string literal */);
                x21 = &slot(" ago" /* string literal */);
                x8 = MEM64(x23);
                goto L_1EAA0D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x19 = t9;
            x20 = &slot(" " /* string literal */);
            x21 = &slot(" ago" /* string literal */);
            x8 = MEM64(x23);
            L_1EAA0D4:
            t10 = System.String.Concat(MEM64(x20), x19, MEM64(x21));
            if (MEM64(MEM64(x8 + 0xB8)) == 0) {
                x0 = t10;
                goto L_1EAA17C;
            }
            x0 = MEM64(MEM64(x8 + 0xB8));
            x1 = t10;
            goto L_1EAA12C;
            L_1EAA100:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1EAA114;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1EAA114:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_1EAA17C;
            }
            x0 = MEM64(MEM64(x0 + 0xB8));
            x1 = " just now" /* string literal */;
            L_1EAA12C:
            System.Text.StringBuilder.Append(x0, x1);
            L_1EAA134:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1EAA148;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1EAA148:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_1EAA17C;
            }
            t11 = INDIRECT_CALL(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8))) + 0x168))(MEM64(MEM64(x0 + 0xB8)), MEM64(MEM64(MEM64(MEM64(x0 + 0xB8))) + 0x170), x2, x3, x4, x5, x6, x7);
            x0 = t11;
            L_1EAA160:
            return x0;
            L_1EAA17C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EAA180 Offset: 0x1EAA180
        public static string GetLastKnownSectorName(Sector sector)
        {
            if ((*(0x3B0A72C) & 1) != 0) {
                x19 = sector;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EAA1D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UnitNamer));
            *(0x3B0A72C) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EAA1D0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1EAA1E0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1EAA1E0:
            if (*(0x3B067FB) != 0) {
                x22 = 0x3b06000;
                goto L_1EAA200;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x22 = 0x3b06000;
            L_1EAA200:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1EAA214;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1EAA214:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1EAA33C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
                goto L_1EAA23C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
            L_1EAA23C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1EAA324;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1EAA260;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1EAA260:
            if (MEM8(x22 + 0x7FB) != 0) goto L_1EAA27C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_1EAA27C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1EAA290;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1EAA290:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EAA33C;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM8(x22 + 0x7FB) != 0) {
                x20 = t2;
                goto L_1EAA2C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            x20 = t2;
            L_1EAA2C4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1EAA2D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1EAA2D8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1EAA33C;
            if (MEM32(typeof(Pixelfactor.IP.UnitNamer) + 0xE0) != 0) {
                x21 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
                goto L_1EAA300;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UnitNamer));
            x21 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
            L_1EAA300:
            return Pixelfactor.IP.UnitNamer.GetSectorNameAndDistanceForFaction(x20, x21, sector, 0); // tail call
            L_1EAA324:
            if (sector == 0) goto L_1EAA33C;
            return MEM64(sector + 0xB0);
            L_1EAA33C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EAA340 Offset: 0x1EAA340
        public void .ctor()
        {
            if ((*(0x3B0A72D) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<FactionBountyItem>..ctor()));
                goto L_1EAA374;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<FactionBountyItem>..ctor()));
            *(0x3B0A72D) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<FactionBountyItem>..ctor()));
            L_1EAA374:
            Pixelfactor.IP.UI.ScrollListItem<object>.ctor(this); // tail call
            return;
        }

        // RVA: 0x1EAA388 Offset: 0x1EAA388
        private static void .cctor()
        {
            if ((*(0x3B0A72E) & 1) != 0) {
                x20 = &slot(typeof(System.Text.StringBuilder));
                goto L_1EAA3C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Bounty.BountyScreenItem));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Text.StringBuilder));
            *(0x3B0A72E) = 1;
            x20 = &slot(typeof(System.Text.StringBuilder));
            L_1EAA3C4:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1EAA408;
            System.Text.StringBuilder.ctor(x0);
            MEM64(MEM64(typeof(Pixelfactor.IP.UI.Screens.Bounty.BountyScreenItem) + 0xB8)) = x0;
            IL2CPP_WRITE_BARRIER(MEM64(typeof(Pixelfactor.IP.UI.Screens.Bounty.BountyScreenItem) + 0xB8), x0); // tail call
            return;
            L_1EAA408:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
