// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator
// TypeDefIndex: 581
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator
{
    public class SectorMapWaypointItem : SectorMapItem
    {
        // ---- Fields ----
        public Color ConnectionColor; // 0x30
        public Color LoopConnectionColor; // 0x40
        private bool <IsLastNode>k__BackingField; // 0x50
        public TextMeshProUGUI Label; // 0x58
        public SectorTarget SectorTarget; // 0x60
        public SectorTarget PreviousNodeSectorTarget; // 0x68
        public SectorTarget NextNodeSectorTarget; // 0x70
        public int NodeIndex; // 0x78
        public Image PreviousNodeConnectionImage; // 0x80
        public Image NextNodeConnectionImage; // 0x88
        public float ConnectionImageLengthMultiplierFudge; // 0x90
        public float ConnectionImageRotationZFudge; // 0x94
        private SectorTarget effectivePreviousNodeSectorTarget; // 0x98
        private SectorTarget effectiveNextNodeSectorTarget; // 0xA0
        public bool ShowSectorPositionInLabel; // 0xA8

        // ---- Methods ----

        // RVA: 0x21D4538 Offset: 0x21D4538
        public bool get_IsFirstNode()
        {
            return (this.NodeIndex == 0 ? 1 : 0);
        }

        // RVA: 0x21D4548 Offset: 0x21D4548
        public bool get_IsLastNode()
        {
            return this.<IsLastNode>k__BackingField;
        }

        // RVA: 0x21D4550 Offset: 0x21D4550
        public void set_IsLastNode(bool value)
        {
            this.<IsLastNode>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x21D455C Offset: 0x21D455C
        protected override Vector3 GetWorldPosition()
        {
            if (this.SectorTarget == 0) {
                x0 = this;
                goto L_21D4584;
            }
            if (MEM64(this.SectorTarget + 0x30) == 0) {
                x0 = MEM64(this.SectorTarget + 0x30);
                goto L_21D4584;
            }
            return Pixelfactor.IP.Engine.Sector.ToWorldPosition(MEM64(this.SectorTarget + 0x30), 0); // tail call
            L_21D4584:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21D4588 Offset: 0x21D4588
        public override void Refresh()
        {
            if ((*(0x3B0C47E) & 1) != 0) {
                x19 = this;
                goto L_21D45E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            IL2CPP_RUNTIME_CLASS_INIT("{0}" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("{0}. {1}" /* string literal */);
            *(0x3B0C47E) = 1;
            L_21D45E8:
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapItem.Refresh(this);
            if (this.ShowSectorPositionInLabel == 0) {
                x20 = this.Label;
                x21 = &slot(typeof(int));
                x8 = this.NodeIndex;
                goto L_21D46C8;
            }
            local_c = (this.NodeIndex + 1);
            il2cpp_helper_0xB0EA88(typeof(int));
            if (this.SectorTarget == 0) goto L_21D46FC;
            if (MEM32(typeof(Pixelfactor.IP.Engine.TextFormattingHelper) + 0xE0) != 0) {
                f10 = MEM32(this.SectorTarget + 0x14);
                f8 = MEM32(this.SectorTarget + 0x1C);
                f9 = MEM32(this.SectorTarget + 0x18);
                x20 = this.Label;
                x21 = x0;
                x22 = &slot("{0}. {1}" /* string literal */);
                goto L_21D4654;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            f10 = MEM32(this.SectorTarget + 0x14);
            f8 = MEM32(this.SectorTarget + 0x1C);
            f9 = MEM32(this.SectorTarget + 0x18);
            x20 = this.Label;
            x21 = x0;
            x22 = &slot("{0}. {1}" /* string literal */);
            L_21D4654:
            t1 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatSectorPosition(0);
            t2 = System.String.Format(MEM64(x22), x21, t1);
            if (x20 == 0) {
                x0 = t2;
                goto L_21D46FC;
            }
            x0 = t2;
            L_21D4684:
            t3 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x558))(x20, x0, MEM64(MEM64(x20) + 0x560), x3, x4, x5, x6, x7);
            Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.SectorMapWaypointItem.RefreshNextNodeConnectionImage(this);
            Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.SectorMapWaypointItem.RefreshPreviousNodeConnectionImage(this);
            return;
            L_21D46C8:
            local_8 = (x8 + 1);
            il2cpp_helper_0xB0EA88(MEM64(x21));
            t4 = System.String.Format("{0}" /* string literal */, x0);
            if (x20 != 0) {
                x0 = t4;
                goto L_21D4684;
            }
            x0 = t4;
            L_21D46FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21D47B8 Offset: 0x21D47B8
        private void RefreshPreviousNodeConnectionImage()
        {
            t1 = Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.SectorMapWaypointItem.CalculateEffectivePreviousNodeSectorTarget(this);
            this.effectivePreviousNodeSectorTarget = t1;
            IL2CPP_WRITE_BARRIER((this + 0x98), t1);
            if (MEM64((this + 0x98) - 0x18) == 0) {
                x0 = MEM64((this + 0x98) - 0x18);
                goto L_21D486C;
            }
            UnityEngine.Behaviour.set_enabled(MEM64((this + 0x98) - 0x18), (MEM64((this + 0x98)) != 0 ? 1 : 0));
            if (MEM64((this + 0x98)) == 0) goto L_21D484C;
            Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.SectorMapWaypointItem.TransformPreviousNodeConnectionImage(this);
            if (this.NodeIndex == 0) {
                x0 = this.PreviousNodeConnectionImage;
                x19 = this;
                x8 = this.NodeIndex;
                goto L_21D4858;
            }
            if (this.PreviousNodeConnectionImage == 0) {
                x0 = this.PreviousNodeConnectionImage;
                goto L_21D486C;
            }
            x0 = this.PreviousNodeConnectionImage;
            x10 = (this + 0x38);
            x11 = (this + 0x3c);
            x8 = (this + 0x30);
            x9 = (this + 0x34);
            L_21D4824:
            goto MEM64(MEM64(x0) + 0x2A8); // indirect jump / switch
            L_21D484C:
            return;
            L_21D4858:
            if (x0 != 0) {
                x10 = (this + 0x48);
                x11 = (this + 0x4c);
                x8 = (this + 0x40);
                x9 = (this + 0x44);
                goto L_21D4824;
            }
            L_21D486C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21D4700 Offset: 0x21D4700
        private void RefreshNextNodeConnectionImage()
        {
            t1 = Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.SectorMapWaypointItem.CalculateEffectiveNextNodeSectorTarget(this);
            this.effectiveNextNodeSectorTarget = t1;
            IL2CPP_WRITE_BARRIER((this + 0xA0), t1);
            if (MEM64((this + 0xA0) - 0x18) == 0) {
                x0 = MEM64((this + 0xA0) - 0x18);
                goto L_21D47B4;
            }
            UnityEngine.Behaviour.set_enabled(MEM64((this + 0xA0) - 0x18), (MEM64((this + 0xA0)) != 0 ? 1 : 0));
            if (MEM64((this + 0xA0)) == 0) goto L_21D4794;
            Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.SectorMapWaypointItem.TransformNextNodeConnectionImage(this);
            if (this.<IsLastNode>k__BackingField == 0) {
                x0 = this.NextNodeConnectionImage;
                x19 = this;
                x8 = this.<IsLastNode>k__BackingField;
                goto L_21D47A0;
            }
            if (this.NextNodeConnectionImage == 0) {
                x0 = this.NextNodeConnectionImage;
                goto L_21D47B4;
            }
            x0 = this.NextNodeConnectionImage;
            x10 = (this + 0x48);
            x11 = (this + 0x4c);
            x8 = (this + 0x40);
            x9 = (this + 0x44);
            L_21D476C:
            goto MEM64(MEM64(x0) + 0x2A8); // indirect jump / switch
            L_21D4794:
            return;
            L_21D47A0:
            if (x0 != 0) {
                x10 = (this + 0x38);
                x11 = (this + 0x3c);
                x8 = (this + 0x30);
                x9 = (this + 0x34);
                goto L_21D476C;
            }
            L_21D47B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21D4870 Offset: 0x21D4870
        private void RefreshEffectivePreviousNodeSectorTarget()
        {
            t1 = Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.SectorMapWaypointItem.CalculateEffectivePreviousNodeSectorTarget(this);
            this.effectivePreviousNodeSectorTarget = t1;
            IL2CPP_WRITE_BARRIER((this + 0x98), t1); // tail call
            return;
        }

        // RVA: 0x21D48C4 Offset: 0x21D48C4
        private void RefreshEffectiveNextNodeSectorTarget()
        {
            t1 = Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.SectorMapWaypointItem.CalculateEffectiveNextNodeSectorTarget(this);
            this.effectiveNextNodeSectorTarget = t1;
            IL2CPP_WRITE_BARRIER((this + 0xA0), t1); // tail call
            return;
        }

        // RVA: 0x21D4918 Offset: 0x21D4918
        private SectorTarget CalculateEffectivePreviousNodeSectorTarget()
        {
            if ((*(0x3B0C47F) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21D4944;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C47F) = 1;
            L_21D4944:
            if (this.PreviousNodeSectorTarget == 0) goto L_21D4990;
            if (this.SectorTarget == 0) goto L_21D49B0;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.PreviousNodeSectorTarget + 0x30);
                x21 = MEM64(this.SectorTarget + 0x30);
                goto L_21D4974;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.PreviousNodeSectorTarget + 0x30);
            x21 = MEM64(this.SectorTarget + 0x30);
            L_21D4974:
            t1 = UnityEngine.Object.op_Equality(x20, x21);
            if ((t1 & 1) == 0) goto L_21D49A0;
            x0 = this.PreviousNodeSectorTarget;
            goto L_21D4994;
            L_21D4990:
            x0 = 0;
            L_21D4994:
            return x0;
            L_21D49A0:
            return Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.SectorMapWaypointItem.CalculateEffectiveSectorTarget(this.SectorTarget, this.PreviousNodeSectorTarget); // tail call
            L_21D49B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21D49B4 Offset: 0x21D49B4
        private SectorTarget CalculateEffectiveNextNodeSectorTarget()
        {
            if ((*(0x3B0C480) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21D49E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C480) = 1;
            L_21D49E0:
            if (this.NextNodeSectorTarget == 0) goto L_21D4A38;
            if (this.SectorTarget == 0) goto L_21D4A48;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.NextNodeSectorTarget + 0x30);
                x21 = MEM64(this.SectorTarget + 0x30);
                goto L_21D4A10;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.NextNodeSectorTarget + 0x30);
            x21 = MEM64(this.SectorTarget + 0x30);
            L_21D4A10:
            t1 = UnityEngine.Object.op_Inequality(x20, x21);
            if ((t1 & 1) == 0) goto L_21D4A38;
            return Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.SectorMapWaypointItem.CalculateEffectiveSectorTarget(this.SectorTarget, this.NextNodeSectorTarget); // tail call
            L_21D4A38:
            return 0;
            L_21D4A48:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21D4A4C Offset: 0x21D4A4C
        public static SectorTarget CalculateEffectiveSectorTarget(SectorTarget from, SectorTarget to)
        {
            if ((*(0x3B0C481) & 1) != 0) {
                x1 = to;
                x19 = to;
                x20 = from;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21D4AB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UniversePathNode>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UniversePathNode>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C481) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21D4AB0:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_21D4AC0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_21D4AC0:
            if (*(0x3B067FB) != 0) {
                x24 = 0x3b06000;
                goto L_21D4AE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x24 = 0x3b06000;
            L_21D4AE0:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_21D4AF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_21D4AF4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21D4C64;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = t1;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_21D4B28;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = t1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_21D4B28:
            t2 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t2 & 1) != 0) goto L_21D4C4C;
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_21D4B4C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_21D4B4C:
            if (MEM8(x24 + 0x7FB) != 0) goto L_21D4B68;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x24 + 0x7FB) = 1;
            L_21D4B68:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_21D4B7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_21D4B7C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21D4C64;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t3 == 0) {
                x0 = t3;
                goto L_21D4C64;
            }
            if (from == 0) {
                x0 = t3;
                goto L_21D4C64;
            }
            if (to == 0) {
                x0 = t3;
                goto L_21D4C64;
            }
            if (MEM64(t3 + 0xA0) == 0) {
                x0 = MEM64(t3 + 0xA0);
                goto L_21D4C64;
            }
            t4 = Pixelfactor.IP.Engine.Factions.FactionIntel.GetUniversePath(MEM64(t3 + 0xA0), MEM64(from + 0x30), MEM64(to + 0x30));
            if (t4 == 0) goto L_21D4C4C;
            if (((MEM32(t4 + 0x10) >> 31) & 1) != 0) goto L_21D4C4C;
            if (MEM64(t4 + 0x18) == 0) {
                x0 = MEM64(t4 + 0x18);
                goto L_21D4C64;
            }
            if (MEM32(MEM64(t4 + 0x18) + 0x18) < 2) goto L_21D4C4C;
            t5 = System.Collections.Generic.List<UniversePathNode>.get_Item(MEM64(t4 + 0x18), 1);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = t5;
                goto L_21D4C00;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = t5;
            L_21D4C00:
            t6 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t6 & 1) == 0) goto L_21D4C4C;
            if (x19 == 0) {
                x0 = t6;
                goto L_21D4C64;
            }
            if (MEM64(x19 + 0x68) == 0) {
                x0 = MEM64(x19 + 0x68);
                goto L_21D4C64;
            }
            t7 = INDIRECT_CALL(MEM64(MEM64(MEM64(x19 + 0x68)) + 0x1B8))(MEM64(x19 + 0x68), MEM64(MEM64(MEM64(x19 + 0x68)) + 0x1C0), x2, x3, x4, x5, x6, x7);
            return Pixelfactor.IP.Engine.SectorTarget.FromSectorPosition(MEM64(MEM64(x19 + 0x68) + 0x20), 0); // tail call
            L_21D4C4C:
            return 0;
            L_21D4C64:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21D4890 Offset: 0x21D4890
        private void TransformPreviousNodeConnectionImage()
        {
            if (this.SectorTarget == 0) {
                x0 = this;
                goto L_21D48C0;
            }
            if (this.effectivePreviousNodeSectorTarget == 0) goto L_21D48C0;
            Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.SectorMapWaypointItem.TransformNodeConnectionImage(this, x1, this.PreviousNodeConnectionImage, x3, x4); // tail call
            return;
            L_21D48C0:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x21D48E4 Offset: 0x21D48E4
        private void TransformNextNodeConnectionImage()
        {
            if (this.SectorTarget == 0) {
                x0 = this;
                goto L_21D4914;
            }
            if (this.effectiveNextNodeSectorTarget == 0) goto L_21D4914;
            Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.SectorMapWaypointItem.TransformNodeConnectionImage(this, x1, this.NextNodeConnectionImage, x3, x4); // tail call
            return;
            L_21D4914:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x21D4C68 Offset: 0x21D4C68
        private void TransformNodeConnectionImage(SectorMap sectorMap, Image image, Vector3 sectorPosition, Vector3 previousSectorPosition)
        {
            if (MEM64(this + 0x28) == 0) {
                x0 = MEM64(this + 0x28);
                x1 = sectorMap;
                x2 = image;
                x3 = sectorPosition;
                x4 = previousSectorPosition;
                goto L_21D4E58;
            }
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.ConvertWorldToScreen(MEM64(this + 0x28), 0);
            if (MEM64(this + 0x28) == 0) {
                x0 = MEM64(this + 0x28);
                goto L_21D4E58;
            }
            t1 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.ConvertWorldToScreen(MEM64(this + 0x28), 0);
            if (image == 0) {
                x0 = t1;
                goto L_21D4E58;
            }
            t2 = atan2f((f1 - f1), (f0 - f0));
            t3 = UnityEngine.Component.get_transform(image);
            t4 = UnityEngine.Quaternion.Internal_FromEulerRad(0);
            if (t3 == 0) {
                x0 = t4;
                goto L_21D4E58;
            }
            UnityEngine.Transform.set_localRotation(t3, 0);
            Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.SectorMapWaypointItem.GetConnectionScaleFromDistance(x0, x1, x2);
            t5 = UnityEngine.UI.Graphic.get_rectTransform(image);
            if (*(0x3B06C10) != 0) {
                f8 = f0;
                f9 = this.ConnectionImageLengthMultiplierFudge;
                x19 = t5;
                goto L_21D4D8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06C10) = 1;
            f8 = f0;
            f9 = this.ConnectionImageLengthMultiplierFudge;
            x19 = t5;
            L_21D4D8C:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f9 = (f8 * f9);
                x0 = typeof(System.Math);
                goto L_21D4DA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f9 = (f8 * f9);
            L_21D4DA8:
            modf((sp + 8));
            if (f9 >= 0) {
                f8 = ((int)(f9));
                goto L_21D4DD8;
            }
            if (f0 != ?) {
                f1 = ?;
                f8 = ((int)(f9));
                goto L_21D4E00;
            }
            f0 = local_8;
            f1 = ?;
            goto L_21D4DEC;
            L_21D4DD8:
            if (f0 != ?) {
                f1 = ?;
                goto L_21D4E0C;
            }
            f0 = local_8;
            f1 = ?;
            L_21D4DEC:
            f0 = ((((int)(f0)) & 1) == 0 ? f0 : (f0 + f1));
            goto L_21D4E14;
            L_21D4E00:
            f0 = ((int)((f8 + f1)));
            goto L_21D4E14;
            L_21D4E0C:
            f0 = ((int)((f8 + f1)));
            L_21D4E14:
            Pixelfactor.IP.UI.Extensions.RectTransformExtensions.SetWidth(x19, 0); // tail call
            return;
            L_21D4E58:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21D4E5C Offset: 0x21D4E5C
        public Vector3 GetConnectionScaleFromDistance(Vector3 p1, Vector3 p2)
        {
            if (*(0x3B06710) != 0) {
                f10 = f2;
                f11 = f3;
                f12 = f1;
                f13 = f0;
                f8 = f5;
                f9 = f4;
                x1 = p1;
                x2 = p2;
                goto L_21D4EA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06710) = 1;
            f10 = f2;
            f11 = f3;
            f12 = f1;
            f13 = f0;
            f8 = f5;
            f9 = f4;
            L_21D4EA4:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f11 = (f13 - f11);
                f8 = (f10 - f8);
                f9 = (f12 - f9);
                x0 = typeof(System.Math);
                goto L_21D4EC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f11 = (f13 - f11);
            f8 = (f10 - f8);
            f9 = (f12 - f9);
            L_21D4EC8:
            return x0;
        }

        // RVA: 0x21D4EFC Offset: 0x21D4EFC
        private void Update()
        {
            if ((*(0x3B0C482) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21D4F3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C482) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21D4F3C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21D4F50;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21D4F50:
            if (MEM8(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21D4FB4;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this + 0x28);
                goto L_21D4F78;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this + 0x28);
            L_21D4F78:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_21D4FB4;
            if (this.effectivePreviousNodeSectorTarget == 0) goto L_21D4F9C;
            Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.SectorMapWaypointItem.TransformPreviousNodeConnectionImage(this);
            L_21D4F9C:
            if (this.effectiveNextNodeSectorTarget == 0) goto L_21D4FB4;
            Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.SectorMapWaypointItem.TransformNextNodeConnectionImage(this); // tail call
            return;
            L_21D4FB4:
            return;
        }

        // RVA: 0x21D4FC0 Offset: 0x21D4FC0
        public override void SetActivated(bool active)
        {
            t1 = UnityEngine.Component.get_gameObject(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_21D4FE4;
            }
            UnityEngine.GameObject.SetActive(t1, (active & 1)); // tail call
            return;
            L_21D4FE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21D4FE8 Offset: 0x21D4FE8
        public void .ctor()
        {
            this.ConnectionImageLengthMultiplierFudge = 0x3f800000;
            this.ConnectionColor = *(0x2B421B0);
            MEM64(this + 0x38) = *(0x2B42000);
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapItem.ctor(this); // tail call
            return;
        }
    }
}
