// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.TopPilots
// TypeDefIndex: 415
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.TopPilots
{
    public class TopPilotsListItem : ScrollListItem<Person>
    {
        // ---- Fields ----
        public TextMeshProUGUI KillsLabel; // 0x38
        public TextMeshProUGUI NameLabel; // 0x40
        public TextMeshProUGUI FactionLabel; // 0x48
        public TextMeshProUGUI LastKnownLocationLabel; // 0x50

        // ---- Methods ----

        // RVA: 0x21910E4 Offset: 0x21910E4
        public override void Refresh()
        {
            if ((*(0x3B0C1F3) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                x22 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<Person>.Refresh()));
                goto L_2191160;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<Person>.Refresh()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            IL2CPP_RUNTIME_CLASS_INIT("-" /* string literal */);
            *(0x3B0C1F3) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            x22 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<Person>.Refresh()));
            L_2191160:
            Pixelfactor.IP.UI.ScrollListItem<object>.Refresh(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this + 0x18);
                goto L_2191180;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this + 0x18);
            L_2191180:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_219123C;
            if (MEM64(this + 0x18) == 0) {
                x0 = MEM64(this + 0x18);
                goto L_219137C;
            }
            t2 = Pixelfactor.IP.Engine.Person.GetNameAndTitleOrFullRank(MEM64(this + 0x18), 0);
            if (this.NameLabel == 0) {
                x0 = t2;
                goto L_219137C;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(this.NameLabel) + 0x558))(this.NameLabel, t2, MEM64(MEM64(this.NameLabel) + 0x560), x3, x4, x5, x6, x7);
            if (MEM64(this + 0x18) == 0) {
                x0 = t3;
                goto L_219137C;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.FactionLabel;
                x21 = MEM64(MEM64(this + 0x18) + 0x88);
                goto L_21911E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.FactionLabel;
            x21 = MEM64(MEM64(this + 0x18) + 0x88);
            L_21911E8:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_219124C;
            }
            if (MEM64(this + 0x18) == 0) {
                x0 = t4;
                goto L_219137C;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.FactionExtensions) + 0xE0) != 0) {
                x21 = MEM64(MEM64(this + 0x18) + 0x88);
                goto L_2191220;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            x21 = MEM64(MEM64(this + 0x18) + 0x88);
            L_2191220:
            t5 = Pixelfactor.IP.Engine.FactionExtensions.GetDescriptiveFactionName(x21, 0);
            if (x20 != 0) {
                x1 = t5;
                goto L_219125C;
            }
            x0 = t5;
            x1 = t5;
            goto L_219137C;
            L_219123C:
            return;
            L_219124C:
            if (x20 == 0) {
                x1 = "-" /* string literal */;
                goto L_219137C;
            }
            x1 = "-" /* string literal */;
            L_219125C:
            t6 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x558))(x20, x1, MEM64(MEM64(x20) + 0x560), x3, x4, x5, x6, x7);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = this.FactionLabel;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_219128C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = this.FactionLabel;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_219128C:
            if (*(0x3B067FB) != 0) goto L_21912AC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21912AC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21912C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21912C0:
            if (MEM64(this + 0x18) == 0) goto L_219137C;
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_219137C;
            }
            t7 = Pixelfactor.IP.Engine.EngineASX.GetFactionHostilityColorForPlayerTarget(MEM64(MEM64(x0 + 0xB8) + 0x10), MEM64(MEM64(this + 0x18) + 0x88));
            if (x20 == 0) {
                x0 = t7;
                goto L_219137C;
            }
            t8 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x2A8))(x20, MEM64(MEM64(x20) + 0x2B0), x2, x3, x4, x5, x6, x7);
            if (MEM64(this + 0x18) == 0) {
                x0 = t8;
                goto L_219137C;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.TextFormattingHelper) + 0xE0) != 0) {
                x20 = this.KillsLabel;
                x21 = MEM32(MEM64(this + 0x18) + 0x50);
                goto L_2191320;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            x20 = this.KillsLabel;
            x21 = MEM32(MEM64(this + 0x18) + 0x50);
            L_2191320:
            t9 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatNumber(x21);
            if (x20 == 0) {
                x0 = t9;
                goto L_219137C;
            }
            t10 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x558))(x20, t9, MEM64(MEM64(x20) + 0x560), x3, x4, x5, x6, x7);
            t11 = Pixelfactor.IP.UI.Screens.TopPilots.TopPilotsListItem.GetLastKnownLocationText(t10, MEM64(this + 0x18));
            if (this.LastKnownLocationLabel == 0) {
                x0 = t11;
                goto L_219137C;
            }
            goto MEM64(MEM64(this.LastKnownLocationLabel) + 0x558); // indirect jump / switch
            L_219137C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2191380 Offset: 0x2191380
        private string GetLastKnownLocationText(Person item)
        {
            if ((*(0x3B0C1F4) & 1) != 0) {
                x0 = this;
                x1 = item;
                x19 = item;
                goto L_21913FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Bounty.BountyScreenItem));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<double>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<FactionIntel.DiscoveredUnitData>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<FactionIntel.DiscoveredUnitData>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("-" /* string literal */);
            *(0x3B0C1F4) = 1;
            L_21913FC:
            local_70 = 0;
            local_50 = f0;
            local_58 = f0;
            local_40 = f0;
            if (item == 0) goto L_21915A0;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(item + 0x68);
                goto L_219142C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(item + 0x68);
            L_219142C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_219157C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2191458;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2191458:
            if (*(0x3B067FB) != 0) goto L_2191478;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2191478:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_219148C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_219148C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21915A0;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t2 == 0) {
                x0 = t2;
                goto L_21915A0;
            }
            if (MEM64(t2 + 0xA0) == 0) {
                x0 = MEM64(t2 + 0xA0);
                goto L_21915A0;
            }
            t3 = Pixelfactor.IP.Engine.Factions.FactionIntel.GetDiscoveryData(MEM64(t2 + 0xA0), MEM64(item + 0x68), 0);
            local_40 = local_8;
            local_48 = local_18;
            local_60 = local_28;
            local_70 = local_38;
            if (local_8 == 0) goto L_219157C;
            t4 = System.Nullable<FactionIntel.DiscoveredUnitData>.get_Value((sp + 0x40));
            t5 = System.Nullable<FactionIntel.DiscoveredUnitData>.get_Value((sp + 0x40));
            t6 = System.Nullable<FactionIntel.DiscoveredUnitData>.get_Value((sp + 0x40));
            local_8 = 0;
            local_10 = 0;
            System.Nullable<double>.ctor((sp + 8), methodof(System.Nullable<double>..ctor()));
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.Bounty.BountyScreenItem) + 0xE0) != 0) goto L_2191558;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.Bounty.BountyScreenItem));
            L_2191558:
            t7 = Pixelfactor.IP.UI.Screens.Bounty.BountyScreenItem.GetLastKnownLocationText(item, x20, 0);
            t8 = System.String.IsNullOrWhiteSpace(t7);
            if ((t8 & 1) == 0) {
                x19 = t7;
                goto L_2191588;
            }
            L_219157C:
            x19 = "-" /* string literal */;
            L_2191588:
            return x19;
            L_21915A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21915A4 Offset: 0x21915A4
        public void .ctor()
        {
            if ((*(0x3B0C1F5) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<Person>..ctor()));
                goto L_21915D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<Person>..ctor()));
            *(0x3B0C1F5) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<Person>..ctor()));
            L_21915D8:
            Pixelfactor.IP.UI.ScrollListItem<object>.ctor(this); // tail call
            return;
        }
    }
}
