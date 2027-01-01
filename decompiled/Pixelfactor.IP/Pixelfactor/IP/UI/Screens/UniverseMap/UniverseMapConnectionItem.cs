// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.UniverseMap
// TypeDefIndex: 376
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.UniverseMap
{
    public class UniverseMapConnectionItem : MonoBehaviour
    {
        // ---- Fields ----
        public Image Image; // 0x18
        public Image WaypointImage; // 0x20
        public Sector Sector; // 0x28
        public Nullable<SectorNeighbour> Neighbour; // 0x30
        public UniverseMapScreen UniverseMap; // 0x48
        public bool RefreshOnUpdate; // 0x50
        public Wormhole ConnectingGate; // 0x58

        // ---- Methods ----

        // RVA: 0x217BBD8 Offset: 0x217BBD8
        private void Awake()
        {
            if (this.WaypointImage == 0) {
                x0 = this.WaypointImage;
                goto L_217BC0C;
            }
            UnityEngine.Behaviour.set_enabled(this.WaypointImage, 0);
            if (this.Image == 0) {
                x0 = this.Image;
                goto L_217BC0C;
            }
            UnityEngine.Behaviour.set_enabled(this.Image, 0); // tail call
            return;
            L_217BC0C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x217BC10 Offset: 0x217BC10
        public void Build()
        {
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapConnectionItem.SetPositionAndRotation(this);
            if (this.WaypointImage == 0) {
                x0 = this.WaypointImage;
                goto L_217BD2C;
            }
            t1 = UnityEngine.Component.get_transform(this.WaypointImage);
            if (this.Image == 0) {
                x0 = t1;
                goto L_217BD2C;
            }
            t2 = UnityEngine.Component.get_transform(this.Image);
            t3 = UnityEngine.Component.get_transform(this);
            if (*(0x3B07B17) != 0) {
                x0 = t3;
                x19 = this;
                x20 = t1;
                x21 = t2;
                x22 = t3;
                goto L_217BC88;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B07B17) = 1;
            x20 = t1;
            x21 = t2;
            x22 = t3;
            L_217BC88:
            if (x22 == 0) goto L_217BD2C;
            UnityEngine.Transform.set_localScale(x22, 0);
            if (x21 == 0) goto L_217BD2C;
            UnityEngine.Transform.set_localScale(x21, 0);
            if (x20 == 0) goto L_217BD2C;
            UnityEngine.Transform.set_localScale(x20, 0);
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapConnectionItem.ZeroGraphicZ(x0, this.Image);
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapConnectionItem.ZeroGraphicZ(x0, this.WaypointImage);
            if (this.Image == 0) {
                x0 = this.Image;
                goto L_217BD2C;
            }
            UnityEngine.Behaviour.set_enabled(this.Image, 1); // tail call
            return;
            L_217BD2C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x217BD30 Offset: 0x217BD30
        public void SetPositionAndRotation()
        {
            if ((*(0x3B0C11B) & 1) != 0) {
                x19 = this;
                goto L_217BD68;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<SectorNeighbour>.get_Value()));
            *(0x3B0C11B) = 1;
            L_217BD68:
            if (this.UniverseMap == 0) {
                x0 = this.UniverseMap;
                goto L_217BEA0;
            }
            t1 = Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.GetSectorLocalPosition(this.UniverseMap, this.Sector);
            t2 = System.Nullable<SectorNeighbour>.get_Value((this + 0x30));
            if (this.UniverseMap == 0) {
                x0 = t2;
                goto L_217BEA0;
            }
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.GetSectorLocalPosition(this.UniverseMap, t2);
            t3 = UnityEngine.Component.get_transform(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_217BEA0;
            }
            UnityEngine.Transform.set_localPosition(t3, 0);
            if (this.UniverseMap == 0) goto L_217BEA0;
            t4 = atan2f((f1 - f1), (f0 - f0));
            if (this.WaypointImage == 0) {
                x0 = this.WaypointImage;
                goto L_217BEA0;
            }
            t5 = UnityEngine.Component.get_transform(this.WaypointImage);
            if (this.Image == 0) {
                x0 = t5;
                goto L_217BEA0;
            }
            t6 = UnityEngine.Component.get_transform(this.Image);
            t7 = UnityEngine.Quaternion.Internal_FromEulerRad(0);
            if (t6 == 0) {
                x0 = t7;
                goto L_217BEA0;
            }
            UnityEngine.Transform.set_localRotation(t6, 0);
            if (t5 == 0) goto L_217BEA0;
            UnityEngine.Transform.set_localRotation(t5, 0); // tail call
            return;
            L_217BEA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x217BEA4 Offset: 0x217BEA4
        private void ZeroGraphicZ(Graphic graphic)
        {
            if (graphic == 0) {
                x0 = this;
                x1 = graphic;
                goto L_217BF00;
            }
            t1 = UnityEngine.UI.Graphic.get_rectTransform(graphic);
            if (t1 == 0) {
                x0 = t1;
                goto L_217BF00;
            }
            UnityEngine.Transform.get_localPosition(t1);
            t2 = UnityEngine.UI.Graphic.get_rectTransform(graphic);
            if (t2 == 0) {
                x0 = t2;
                goto L_217BF00;
            }
            UnityEngine.Transform.set_localPosition(t2, 0); // tail call
            return;
            L_217BF00:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x217BF40 Offset: 0x217BF40
        private bool IsGateConnectionOnPlayerWaypointPath(Wormhole wormhole)
        {
            if ((*(0x3B0C11C) & 1) != 0) {
                x1 = wormhole;
                x19 = wormhole;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_217BFA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<PlayerWaypointPath>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<PlayerWaypointPath>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<PlayerWaypointPath>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PlayerWaypointPath>.GetEnumerator()));
            *(0x3B0C11C) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_217BFA8:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_217BFC0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_217BFC0:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_217BFE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_217BFE0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_217BFF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_217BFF4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_217C114;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0);
                goto L_217C114;
            }
            t1 = Pixelfactor.IP.Engine.GamePlayer.get_WaypointController(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0));
            if (t1 == 0) {
                x0 = t1;
                goto L_217C114;
            }
            t2 = Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.IsGateConnectionOnPlayerWaypointPath(MEM64(t1 + 0x18), wormhole);
            if ((t2 & 1) == 0) goto L_217C02C;
            x0 = 1;
            goto L_217C104;
            L_217C02C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_217C03C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_217C03C:
            if (MEM8(x21 + 0x7FB) != 0) goto L_217C058;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_217C058:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_217C06C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_217C06C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_217C114;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0);
                goto L_217C114;
            }
            t3 = Pixelfactor.IP.Engine.GamePlayer.get_WaypointController(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0));
            if (t3 == 0) {
                x0 = t3;
                goto L_217C114;
            }
            if (MEM64(t3 + 0x30) == 0) {
                x0 = MEM64(t3 + 0x30);
                goto L_217C114;
            }
            t4 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(t3 + 0x30));
            x0 = t4;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<PlayerWaypointPath>.MoveNext()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<PlayerWaypointPath>.Dispose()));
            L_217C0B8:
            t5 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_217C0E4;
            }
            t6 = Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.IsGateConnectionOnPlayerWaypointPath(0, wormhole);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_217C0B8;
            }
            x0 = t6;
            x19 = 1;
            x20 = 5;
            goto L_217C0EC;
            L_217C0E4:
            x19 = 0;
            x20 = 6;
            L_217C0EC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_217C0F8:
            x0 = ((x20 == 5 ? 1 : 0) & x19);
            L_217C104:
            return x0;
            L_217C114:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_217C11C:
            if (x1 != 1) {
                x20 = x0;
                goto L_217C150;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t7) != 0) {
                x19 = MEM64(t7);
                goto L_217C158;
            }
            x19 = MEM64(t7);
            x20 = 0;
            goto L_217C0F8;
            L_217C150:
            x19 = 0;
            goto L_217C164;
            L_217C158:
            il2cpp_helper_0xAF5570(x19);
            x20 = x0;
            L_217C164:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x19 != 0) goto L_217C17C;
            _Unwind_Resume(x20);
            L_217C17C:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x217C2BC Offset: 0x217C2BC
        public void Refresh()
        {
            if ((*(0x3B0C11D) & 1) != 0) {
                x19 = this;
                x23 = &slot(methodof(System.Nullable<SectorNeighbour>.get_Value()));
                goto L_217C328;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<SectorNeighbour>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<SectorNeighbour>.get_Value()));
            *(0x3B0C11D) = 1;
            x23 = &slot(methodof(System.Nullable<SectorNeighbour>.get_Value()));
            L_217C328:
            local_40 = 0;
            local_48 = 0;
            t1 = System.Nullable<SectorNeighbour>.get_Value((this + 0x30));
            t2 = Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapConnectionItem.IsGateConnectionOnPlayerWaypointPath(t1, x1);
            if (this.WaypointImage == 0) {
                x0 = t2;
                goto L_217C8C0;
            }
            UnityEngine.Behaviour.set_enabled(this.WaypointImage, (t2 & 1));
            if ((t2 & 1) == 0) {
                x20 = t2;
                x21 = (this + 0x30);
                x25 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x26 = 0x3b06000;
                goto L_217C3EC;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = t2;
                x21 = (this + 0x30);
                x22 = this.WaypointImage;
                x25 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x26 = 0x3b06000;
                goto L_217C380;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = t2;
            x21 = (this + 0x30);
            x22 = this.WaypointImage;
            x25 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x26 = 0x3b06000;
            L_217C380:
            if (MEM8(x26 + 0x7FB) != 0) goto L_217C39C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x26 + 0x7FB) = 1;
            L_217C39C:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_217C3B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_217C3B0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_217C8C0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x658) == 0) goto L_217C8C0;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x658) + 0x18) == 0) {
                x0 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x658) + 0x18);
                goto L_217C8C0;
            }
            t3 = Pixelfactor.IP.Engine.PlayerWaypointPath.get_WaypointColor(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x658) + 0x18));
            if (x22 == 0) {
                x0 = t3;
                goto L_217C8C0;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(x22) + 0x2A8))(x22, MEM64(MEM64(x22) + 0x2B0), x2, x3, x4, x5, x6, x7);
            x0 = t4;
            L_217C3EC:
            if (this.ConnectingGate == 0) {
                x1 = this.ConnectingGate;
                goto L_217C8C0;
            }
            if (MEM8(this.ConnectingGate + 0x30) == 0) {
                x1 = this.ConnectingGate;
                x24 = MEM8(this.ConnectingGate + 0x30);
                goto L_217C444;
            }
            if (this.Sector == 0) {
                x0 = this.Sector;
                x1 = this.ConnectingGate;
                goto L_217C8C0;
            }
            t5 = Pixelfactor.IP.Engine.Sector.GetNeighbour(this.Sector, this.ConnectingGate);
            local_30 = local_18;
            local_20 = local_8;
            MEM64(x21 + 0x10) = local_18;
            MEM64(x21) = local_8;
            IL2CPP_WRITE_BARRIER((this + 0x38), 0);
            if (this.Neighbour == 0) goto L_217C894;
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapConnectionItem.SetPositionAndRotation(this);
            x24 = MEM8(this.ConnectingGate + 0x30);
            L_217C444:
            if (this.UniverseMap == 0) goto L_217C8C0;
            if (MEM8(this.UniverseMap + 0xB2) != 0) goto L_217C4F8;
            t6 = System.Nullable<SectorNeighbour>.get_Value(x21);
            local_40 = t6;
            local_48 = x1;
            t7 = Pixelfactor.IP.Engine.SectorNeighbour.get_IsStableConnection((sp + 0x40));
            if ((t7 & 1) == 0) goto L_217C4F8;
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_217C484;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_217C484:
            if (MEM8(x26 + 0x7FB) != 0) goto L_217C4A0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x26 + 0x7FB) = 1;
            L_217C4A0:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_217C4B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_217C4B4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_217C8C0;
            }
            t8 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t8 == 0) {
                x0 = t8;
                goto L_217C8C0;
            }
            t9 = System.Nullable<SectorNeighbour>.get_Value(x21);
            if (MEM64(t8 + 0xA0) == 0) {
                x0 = t9;
                goto L_217C8C0;
            }
            t10 = Pixelfactor.IP.Engine.Factions.FactionIntel.HasWormholeBeenEntered(MEM64(t8 + 0xA0), x1);
            x25 = ((-t10) & 1);
            goto L_217C4FC;
            L_217C4F8:
            x25 = 0;
            L_217C4FC:
            if (x24 == 0) {
                x0 = this.UniverseMap;
                x22 = this.Image;
                goto L_217C530;
            }
            if (this.UniverseMap == 0) {
                x0 = this.UniverseMap;
                goto L_217C8C0;
            }
            if (this.Image == 0) {
                x0 = this.UniverseMap;
                goto L_217C8C0;
            }
            UnityEngine.Behaviour.set_enabled(this.Image, (MEM32(this.UniverseMap + 0x1EC) >= MEM32(this.UniverseMap + 0x1FC) ? 1 : 0));
            goto L_217C594;
            L_217C530:
            if (x0 == 0) goto L_217C8C0;
            t11 = Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.GetConnectionColor(x0, this.Sector, MEM8(x0 + 0x230), x3);
            if (x22 == 0) {
                x0 = t11;
                goto L_217C8C0;
            }
            t12 = INDIRECT_CALL(MEM64(MEM64(x22) + 0x2A8))(x22, MEM64(MEM64(x22) + 0x2B0), x2, x3, x4, x5, x6, x7);
            if (this.UniverseMap == 0) {
                x0 = t12;
                goto L_217C8C0;
            }
            if (this.Image == 0) {
                x0 = this.Image;
                goto L_217C8C0;
            }
            UnityEngine.UI.Image.set_sprite(this.Image, MEM64(this.UniverseMap[(x25 != 0 ? 0x1d0 : 0x1d8)]));
            L_217C594:
            if (this.UniverseMap == 0) {
                x0 = this.UniverseMap;
                goto L_217C8C0;
            }
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.GetSectorLocalPosition(this.UniverseMap, this.Sector);
            local_9c = f0;
            t13 = System.Nullable<SectorNeighbour>.get_Value(x21);
            if (this.UniverseMap == 0) {
                x0 = t13;
                goto L_217C8C0;
            }
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.GetSectorLocalPosition(this.UniverseMap, t13);
            if (x24 == 0) {
                f10 = f1;
                f11 = f2;
                f12 = f0;
                f13 = f1;
                f14 = f2;
                x0 = this.UniverseMap;
                goto L_217C5F4;
            }
            if (this.UniverseMap == 0) {
                x0 = this.UniverseMap;
                goto L_217C8C0;
            }
            f10 = f1;
            f11 = f2;
            f12 = f0;
            f13 = f1;
            f14 = f2;
            f8 = 0x42800000;
            x0 = this.UniverseMap;
            goto L_217C62C;
            L_217C5F4:
            if (x0 == 0) goto L_217C8C0;
            f8 = max((((MEM32(x0 + 0x1EC) / MEM32(x0 + 0x15C)) >= 0 ? min((MEM32(x0 + 0x1EC) / MEM32(x0 + 0x15C)), 0x7f7fffff) : MEM32(x0 + 0xD0)) * ?), ?);
            L_217C62C:
            if (x25 == 0) {
                x22 = &slot(typeof(System.Math));
                x23 = 0x3b06000;
                goto L_217C6EC;
            }
            if (this.Image == 0) goto L_217C8C0;
            t14 = UnityEngine.UI.Graphic.get_rectTransform(this.Image);
            if (*(0x3B06C10) != 0) {
                f15 = MEM32(x0 + 0x1E0);
                f9 = (MEM32(x0 + 0x1EC) / MEM32(x0 + 0x15C));
                x21 = t14;
                x22 = &slot(typeof(System.Math));
                x23 = 0x3b06000;
                goto L_217C680;
            }
            f15 = MEM32(x0 + 0x1E0);
            f9 = (MEM32(x0 + 0x1EC) / MEM32(x0 + 0x15C));
            x21 = t14;
            x22 = &slot(typeof(System.Math));
            x23 = 0x3b06000;
            L_217C66C:
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            MEM8(x23 + 0xC10) = 1;
            L_217C680:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                f9 = (f15 * f9);
                x0 = MEM64(x22);
                goto L_217C694;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            f9 = (f15 * f9);
            L_217C694:
            modf((sp + 0x20));
            if (f9 >= 0) {
                f15 = ((int)(f9));
                goto L_217C6C4;
            }
            if (f0 != ?) {
                f1 = ?;
                f15 = ((int)(f9));
                goto L_217C738;
            }
            f0 = local_8;
            f1 = ?;
            goto L_217C6D8;
            L_217C6C4:
            if (f0 != ?) {
                f1 = ?;
                goto L_217C748;
            }
            f0 = local_8;
            f1 = ?;
            L_217C6D8:
            f0 = ((((int)(f0)) & 1) == 0 ? f0 : (f0 + f1));
            goto L_217C754;
            L_217C6EC:
            t15 = Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.GetConnectionScaleFromDistance(x0, x1, x2);
            if (this.Image == 0) {
                x0 = this.Image;
                goto L_217C8C0;
            }
            t16 = UnityEngine.UI.Graphic.get_rectTransform(this.Image);
            if (this.UniverseMap == 0) {
                x0 = t16;
                goto L_217C8C0;
            }
            if (MEM8(x23 + 0xC10) != 0) {
                f15 = t15;
                f9 = MEM32(this.UniverseMap + 0x1E8);
                x21 = t16;
                goto L_217C680;
            }
            f15 = t15;
            f9 = MEM32(this.UniverseMap + 0x1E8);
            x21 = t16;
            goto L_217C66C;
            L_217C738:
            f0 = ((int)((f15 + f1)));
            goto L_217C754;
            L_217C748:
            f0 = ((int)((f15 + f1)));
            L_217C754:
            Pixelfactor.IP.UI.Extensions.RectTransformExtensions.SetSize(x21, 0, x2);
            if ((x20 & 1) == 0) goto L_217C894;
            if (this.UniverseMap == 0) {
                x0 = this.UniverseMap;
                goto L_217C8C0;
            }
            t17 = Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.GetConnectionScaleFromDistance(this.UniverseMap, x1, x2);
            if (this.WaypointImage == 0) {
                x0 = this.WaypointImage;
                goto L_217C8C0;
            }
            t18 = UnityEngine.UI.Graphic.get_rectTransform(this.WaypointImage);
            if (MEM8(x23 + 0xC10) != 0) {
                f9 = t17;
                x19 = t18;
                goto L_217C7E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            MEM8(x23 + 0xC10) = 1;
            f9 = t17;
            x19 = t18;
            L_217C7E0:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_217C7F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_217C7F0:
            modf((sp + 0x20));
            if (f9 >= 0) {
                f10 = ((int)(f9));
                goto L_217C820;
            }
            if (f0 != ?) {
                f1 = ?;
                f10 = ((int)(f9));
                goto L_217C848;
            }
            f0 = local_8;
            f1 = ?;
            goto L_217C834;
            L_217C820:
            if (f0 != ?) {
                f1 = ?;
                goto L_217C858;
            }
            f0 = local_8;
            f1 = ?;
            L_217C834:
            f0 = ((((int)(f0)) & 1) == 0 ? f0 : (f0 + f1));
            goto L_217C864;
            L_217C848:
            f0 = ((int)((f10 + f1)));
            goto L_217C864;
            L_217C858:
            f0 = ((int)((f10 + f1)));
            L_217C864:
            Pixelfactor.IP.UI.Extensions.RectTransformExtensions.SetSize(x19, 0, x2);
            L_217C894:
            return;
            L_217C8C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x217C9B8 Offset: 0x217C9B8
        public void .ctor()
        {
            this.RefreshOnUpdate = 1;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
