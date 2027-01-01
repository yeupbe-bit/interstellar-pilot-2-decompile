// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 126
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class FactionListItemNew : ScrollListItem<Faction>
    {
        // ---- Fields ----
        public float MinOpinionBarScale; // 0x38
        public Graphic HostileGraphic; // 0x40
        public Text NeutralityLabel; // 0x48
        public TextMeshProUGUI NameLabel; // 0x50
        public Image OpinionBarBackgroundImage; // 0x58
        public Image OpinionBarForegroundImage; // 0x60
        public GameObject OpinionBarRoot; // 0x68
        private float oldOpinion; // 0x70

        // ---- Methods ----

        // RVA: 0x1E6D5B0 Offset: 0x1E6D5B0
        public override void Refresh()
        {
            if ((*(0x3B0A45A) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                x22 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<Faction>.Refresh()));
                goto L_1E6D5FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<Faction>.Refresh()));
            *(0x3B0A45A) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            x22 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<Faction>.Refresh()));
            L_1E6D5FC:
            Pixelfactor.IP.UI.ScrollListItem<object>.Refresh(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = MEM64(this + 0x18);
                goto L_1E6D61C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = MEM64(this + 0x18);
            L_1E6D61C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1E6D674;
            Pixelfactor.IP.UI.FactionListItemNew.RefreshNameText(this);
            Pixelfactor.IP.UI.FactionListItemNew.RefreshNeutralityLabel(this);
            if (MEM64(this + 0x18) == 0) {
                x0 = MEM64(this + 0x18);
                goto L_1E6D6A0;
            }
            t2 = Pixelfactor.IP.Engine.Factions.Faction.get_IsPlayerFaction(MEM64(this + 0x18));
            if (this.OpinionBarRoot == 0) {
                x0 = t2;
                goto L_1E6D6A0;
            }
            UnityEngine.GameObject.SetActive(this.OpinionBarRoot, ((-t2) & 1));
            if ((t2 & 1) == 0) goto L_1E6D684;
            L_1E6D674:
            return;
            L_1E6D684:
            Pixelfactor.IP.UI.FactionListItemNew.RefreshOpinionBar(this);
            Pixelfactor.IP.UI.FactionListItemNew.RefreshOpinionBarColor(this); // tail call
            return;
            L_1E6D6A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6DBB0 Offset: 0x1E6DBB0
        private void Update()
        {
            if ((*(0x3B0A45B) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1E6DBE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A45B) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1E6DBE8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = MEM64(this + 0x18);
                goto L_1E6DBFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = MEM64(this + 0x18);
            L_1E6DBFC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1E6DC44;
            Pixelfactor.IP.UI.FactionListItemNew.RefreshOpinionBarColor(this);
            Pixelfactor.IP.UI.FactionListItemNew.RefreshNeutralityLabel(this);
            t2 = Pixelfactor.IP.UI.FactionListItemNew.GetOpinionOfLocalFaction(this);
            if (t2 == this.oldOpinion) goto L_1E6DC44;
            Pixelfactor.IP.UI.FactionListItemNew.RefreshOpinionBar(this);
            this.oldOpinion = t2;
            L_1E6DC44:
            return;
        }

        // RVA: 0x1E6D6A4 Offset: 0x1E6D6A4
        private void RefreshNameText()
        {
            if ((*(0x3B0A45C) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1E6D6D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            *(0x3B0A45C) = 1;
            L_1E6D6D4:
            if (MEM64(this + 0x18) == 0) goto L_1E6D7A8;
            t1 = Pixelfactor.IP.Engine.Factions.Faction.get_IsFreelancer(MEM64(this + 0x18));
            if (MEM32(typeof(Pixelfactor.IP.Engine.FactionExtensions) + 0xE0) != 0) {
                x20 = this.NameLabel;
                x21 = MEM64(this + 0x18);
                x22 = t1;
                goto L_1E6D70C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            x20 = this.NameLabel;
            x21 = MEM64(this + 0x18);
            x22 = t1;
            L_1E6D70C:
            t2 = Pixelfactor.IP.Engine.FactionExtensions.GetDescriptiveFactionNameIncludingPilotName(x21, (x22 & 1));
            if (x20 == 0) {
                x0 = t2;
                goto L_1E6D7A8;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x558))(x20, t2, MEM64(MEM64(x20) + 0x560), x3, x4, x5, x6, x7);
            if (MEM64(this + 0x18) == 0) {
                x0 = MEM64(this + 0x18);
                goto L_1E6D7A8;
            }
            t4 = Pixelfactor.IP.Engine.Factions.Faction.get_IsPlayerFaction(MEM64(this + 0x18));
            if (MEM64(this + 0x18) == 0) {
                x0 = t4;
                goto L_1E6D7A8;
            }
            if (MEM64(MEM64(this + 0x18) + 0x198) == 0) {
                x0 = MEM64(MEM64(this + 0x18) + 0x198);
                goto L_1E6D7A8;
            }
            if ((t4 & 1) == 0) {
                x0 = MEM64(MEM64(this + 0x18) + 0x198);
                x20 = this.NameLabel;
                goto L_1E6D77C;
            }
            if (this.NameLabel != 0) {
                x20 = this.NameLabel;
                goto L_1E6D788;
            }
            x0 = MEM64(MEM64(this + 0x18) + 0x198);
            goto L_1E6D7A8;
            L_1E6D77C:
            t5 = Pixelfactor.IP.Engine.EngineASX.get_AttitudeNeutralColor(x0);
            if (x20 == 0) {
                x0 = t5;
                goto L_1E6D7A8;
            }
            L_1E6D788:
            goto MEM64(MEM64(x20) + 0x2A8); // indirect jump / switch
            L_1E6D7A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6DA00 Offset: 0x1E6DA00
        private void RefreshOpinionBar()
        {
            if ((*(0x3B0A45D) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.Factions.Faction));
                goto L_1E6DA38;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.Faction));
            *(0x3B0A45D) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.Factions.Faction));
            L_1E6DA38:
            t1 = Pixelfactor.IP.UI.FactionListItemNew.GetOpinionOfLocalFaction(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                f8 = t1;
                goto L_1E6DA54;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            f8 = t1;
            L_1E6DA54:
            t2 = Pixelfactor.IP.Engine.Factions.Faction.ClampOpinion(0);
            t3 = Pixelfactor.IP.UI.FactionListItemNew.CalculateOpinionBarWidth(this, x1);
            if (this.OpinionBarForegroundImage == 0) {
                x0 = this.OpinionBarForegroundImage;
                goto L_1E6DAEC;
            }
            t4 = UnityEngine.UI.Graphic.get_rectTransform(this.OpinionBarForegroundImage);
            Pixelfactor.IP.UI.Extensions.RectTransformExtensions.SetWidth(t4, 0);
            if (this.OpinionBarForegroundImage == 0) {
                x0 = this.OpinionBarForegroundImage;
                goto L_1E6DAEC;
            }
            t5 = UnityEngine.UI.Graphic.get_rectTransform(this.OpinionBarForegroundImage);
            if (t5 == 0) {
                x0 = t5;
                goto L_1E6DAEC;
            }
            UnityEngine.RectTransform.get_pivot(t5);
            if (this.OpinionBarForegroundImage == 0) {
                x0 = this.OpinionBarForegroundImage;
                goto L_1E6DAEC;
            }
            t6 = UnityEngine.UI.Graphic.get_rectTransform(this.OpinionBarForegroundImage);
            if (t6 == 0) {
                x0 = t6;
                goto L_1E6DAEC;
            }
            UnityEngine.RectTransform.set_pivot(t6, 0); // tail call
            return;
            L_1E6DAEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6DC54 Offset: 0x1E6DC54
        private float GetOpinionOfLocalFaction()
        {
            if ((*(0x3B0A45E) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E6DC88;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0A45E) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E6DC88:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = MEM64(this + 0x18);
                goto L_1E6DC9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = MEM64(this + 0x18);
            L_1E6DC9C:
            if (*(0x3B067FB) != 0) goto L_1E6DCBC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1E6DCBC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1E6DCD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1E6DCD0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1E6DD00;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (x19 == 0) {
                x0 = t1;
                goto L_1E6DD00;
            }
            return Pixelfactor.IP.Engine.Factions.Faction.GetOpinion(x19, t1); // tail call
            L_1E6DD00:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6DD04 Offset: 0x1E6DD04
        private float CalculateOpinionBarWidth(float opinion)
        {
            local_0 = 0;
            local_8 = 0;
            if (this.OpinionBarBackgroundImage == 0) {
                x0 = this.OpinionBarBackgroundImage;
                x1 = opinion;
                goto L_1E6DD78;
            }
            t1 = UnityEngine.UI.Graphic.get_rectTransform(this.OpinionBarBackgroundImage);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E6DD78;
            }
            UnityEngine.RectTransform.get_rect(t1);
            local_0 = f0;
            local_8 = f1;
            local_8 = f2;
            local_10 = f3;
            t2 = UnityEngine.Rect.get_width(sp);
            return x0;
            L_1E6DD78:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6DAF0 Offset: 0x1E6DAF0
        public void RefreshOpinionBarColor()
        {
            if ((*(0x3B0A45F) & 1) != 0) {
                x20 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E6DB28;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0A45F) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E6DB28:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = this.OpinionBarForegroundImage;
                goto L_1E6DB3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = this.OpinionBarForegroundImage;
            L_1E6DB3C:
            if (*(0x3B067FB) != 0) goto L_1E6DB5C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1E6DB5C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1E6DB70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1E6DB70:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1E6DBAC;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.GetFactionHostilityColorForPlayerTarget(MEM64(MEM64(x0 + 0xB8) + 0x10), MEM64(this + 0x18));
            if (x19 == 0) {
                x0 = t1;
                goto L_1E6DBAC;
            }
            goto MEM64(MEM64(x19) + 0x2A8); // indirect jump / switch
            L_1E6DBAC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6D7AC Offset: 0x1E6D7AC
        public void RefreshNeutralityLabel()
        {
            if ((*(0x3B0A460) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E6D7FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT("Hostile" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Allied" /* string literal */);
            *(0x3B0A460) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E6D7FC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this + 0x18);
                goto L_1E6D810;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this + 0x18);
            L_1E6D810:
            if (*(0x3B067FB) != 0) {
                x22 = 0x3b06000;
                goto L_1E6D830;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x22 = 0x3b06000;
            L_1E6D830:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1E6D844;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1E6D844:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1E6D9FC;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (x20 == 0) {
                x0 = t1;
                goto L_1E6D9FC;
            }
            t2 = Pixelfactor.IP.Engine.Factions.Faction.GetNeutralityWith(x20, t1);
            if (this.NeutralityLabel == 0) {
                x0 = t2;
                goto L_1E6D9FC;
            }
            t3 = UnityEngine.Component.get_gameObject(this.NeutralityLabel);
            if (t3 == 0) {
                x0 = t3;
                goto L_1E6D9FC;
            }
            UnityEngine.GameObject.SetActive(t3, (t2 != 0 ? 1 : 0));
            if (this.HostileGraphic == 0) {
                x0 = this.HostileGraphic;
                goto L_1E6D9FC;
            }
            UnityEngine.Behaviour.set_enabled(this.HostileGraphic, (t2 == 1 ? 1 : 0));
            if (t2 == 0) goto L_1E6D94C;
            if (this.NeutralityLabel == 0) {
                x0 = this.NeutralityLabel;
                goto L_1E6D9FC;
            }
            if (t2 != 1) {
                x0 = this.NeutralityLabel;
                goto L_1E6D95C;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(this.NeutralityLabel) + 0x5E8))(this.NeutralityLabel, "Allied" /* string literal */, MEM64(MEM64(this.NeutralityLabel) + 0x5F0), x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = this.NeutralityLabel;
                goto L_1E6D8F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = this.NeutralityLabel;
            L_1E6D8F4:
            if (MEM8(x22 + 0x7FB) != 0) goto L_1E6D910;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_1E6D910:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1E6D924;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1E6D924:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1E6D9FC;
            if (x19 == 0) goto L_1E6D9FC;
            x9 = MEM64(x19);
            goto L_1E6D9E0;
            L_1E6D94C:
            return;
            L_1E6D95C:
            t5 = INDIRECT_CALL(MEM64(MEM64(x0) + 0x5E8))(x0, "Hostile" /* string literal */, MEM64(MEM64(x0) + 0x5F0), x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = MEM64(x19 + 0x48);
                goto L_1E6D98C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = MEM64(x19 + 0x48);
            L_1E6D98C:
            if (MEM8(x22 + 0x7FB) != 0) goto L_1E6D9A8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_1E6D9A8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1E6D9BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1E6D9BC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1E6D9FC;
            if (x19 == 0) goto L_1E6D9FC;
            x9 = MEM64(x19);
            L_1E6D9E0:
            goto MEM64(x9 + 0x2A8); // indirect jump / switch
            L_1E6D9FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6DD7C Offset: 0x1E6DD7C
        public void .ctor()
        {
            if ((*(0x3B0A461) & 1) != 0) {
                x19 = this;
                x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<Faction>..ctor()));
                goto L_1E6DDB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<Faction>..ctor()));
            *(0x3B0A461) = 1;
            x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<Faction>..ctor()));
            L_1E6DDB0:
            this.oldOpinion = -0x40800000;
            Pixelfactor.IP.UI.ScrollListItem<object>.ctor(this); // tail call
            return;
        }
    }
}
