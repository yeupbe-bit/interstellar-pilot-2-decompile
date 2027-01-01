// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 147
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class HudTargetController : MonoBehaviour
    {
        // ---- Fields ----
        public Transform HudTargetTransform; // 0x18
        public Sprite SmallBracketsSprite; // 0x20
        public Sprite SmallBracketsCargoSprite; // 0x28
        public Sprite SmallBracketsShipSprite; // 0x30
        private int activeTargetsCount; // 0x38
        public float CurrentTargetAlpha; // 0x3C
        public HudCurrentTargetUI CurrentTargetUI; // 0x40
        private float drawSize; // 0x48
        private EngineASX engine; // 0x50
        private HudScreen hud; // 0x58
        public int InitialPoolSize; // 0x60
        private Unit lastTarget; // 0x68
        public float MaxTargetBracketsDist; // 0x70
        public float MinTargetBracketsDist; // 0x74
        private List<HudTargetUI> pool; // 0x78
        public float SmallBracketsUnimportantDrawDist; // 0x80
        public float CargoSmallBracketstDrawDist; // 0x84
        public float TargetBracketSizeLerpRate; // 0x88
        public float TargetSpriteMaxAlpha; // 0x8C
        public float TargetSpriteMinAlpha; // 0x90
        public float TargetSpriteMinWormholeAlpha; // 0x94
        public float TargetSpriteMinAlphaDist; // 0x98
        public HudTargetUI TargetUIPrefab; // 0xA0
        public float TargetWaypointBracketDefaultWorldRadius; // 0xA8
        public float TargetWaypointBracketsSizeMultiplier; // 0xAC
        public float RepopulateSmallWidgetsFrequency; // 0xB0
        private float nextRepopulateSmallWidgetsTime; // 0xB4
        public int MaxSmallWidgets; // 0xB8
        private PriorityQueue<Unit, float> possibleTargetPriorityQueue; // 0xC0
        public float SmallBracketsPriorityDistanceWeight; // 0xC8
        public float SmallBracketsPriorityDistanceReferenceValue; // 0xCC
        public float SmallBracketsPriorityHostileWeight; // 0xD0
        public float SmallBracketsPriorityWormholeWeight; // 0xD4
        public float SmallBracketsPriorityWaypointWeight; // 0xD8
        public float SmallBracketsPriorityPlayerOwnedWeight; // 0xDC

        // ---- Methods ----

        // RVA: 0x1E73174 Offset: 0x1E73174
        public HudScreen get_Hud()
        {
            return this.hud;
        }

        // RVA: 0x1E7317C Offset: 0x1E7317C
        public EngineASX get_Engine()
        {
            return this.engine;
        }

        // RVA: 0x1E73184 Offset: 0x1E73184
        public static bool GetWidgetPos(Vector3 worldPos, out Vector3 targetScreenPos)
        {
            if ((*(0x3B0A498) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x1 = targetScreenPos;
                x19 = worldPos;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1E731D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Hud.HudScreen));
            *(0x3B0A498) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1E731D8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1E731E8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1E731E8:
            if (*(0x3B07B16) != 0) goto L_1E73208;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1E73208:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1E7321C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1E7321C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1E732C0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0);
                goto L_1E732C0;
            }
            UnityEngine.Camera.WorldToViewportPoint(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0), 0);
            MEM64(worldPos) = f0;
            MEM64(worldPos + 0x8) = f1;
            MEM32(worldPos + 0x8) = f2;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.Hud.HudScreen) + 0xE0) != 0) goto L_1E73264;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.Hud.HudScreen));
            L_1E73264:
            t1 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.IsViewportPositionInScreen(worldPos);
            t2 = UnityEngine.Screen.get_width();
            MEM32(worldPos) = (MEM32(worldPos) * (float)(t2));
            t3 = UnityEngine.Screen.get_height();
            MEM32(worldPos + 0x4) = (MEM32(worldPos + 0x4) * (float)(t3));
            MEM32(worldPos + 0x8) = 0;
            return (t1 & 1);
            L_1E732C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E7330C Offset: 0x1E7330C
        public static bool GetWorldPos(Vector3 worldPos, out Vector3 targetScreenPos)
        {
            if ((*(0x3B0A499) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x1 = targetScreenPos;
                x19 = worldPos;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1E73360;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Hud.HudScreen));
            *(0x3B0A499) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1E73360:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1E73370;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1E73370:
            if (*(0x3B07B16) != 0) goto L_1E73390;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1E73390:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1E733A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1E733A4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1E73420;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0);
                goto L_1E73420;
            }
            UnityEngine.Camera.WorldToViewportPoint(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0), 0);
            MEM64(worldPos) = f0;
            MEM64(worldPos + 0x8) = f1;
            MEM32(worldPos + 0x8) = f2;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.Hud.HudScreen) + 0xE0) != 0) goto L_1E733EC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.Hud.HudScreen));
            L_1E733EC:
            t1 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.IsViewportPositionInScreen(worldPos);
            Pixelfactor.IP.UI.HudTargetController.ViewportPosToCamRect(worldPos);
            MEM32(worldPos + 0x8) = 0;
            return (t1 & 1);
            L_1E73420:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E732C4 Offset: 0x1E732C4
        public static void ViewportPosToScreenPos(ref Vector3 viewpointPos)
        {
            t1 = UnityEngine.Screen.get_width();
            MEM32(viewpointPos) = (MEM32(viewpointPos) * (float)(t1));
            t2 = UnityEngine.Screen.get_height();
            MEM32(viewpointPos + 0x4) = (MEM32(viewpointPos + 0x4) * (float)(t2));
            return;
        }

        // RVA: 0x1E73424 Offset: 0x1E73424
        public static void ViewportPosToCamRect(ref Vector3 viewpointPos)
        {
            t1 = UnityEngine.Screen.get_width();
            t2 = UnityEngine.Screen.get_height();
            MEM64(viewpointPos) = ((((MEM32(viewpointPos) + ?) + (MEM32(viewpointPos) + ?)) * (float)(t1)) / (float)(t2));
            MEM64(viewpointPos + 0x8) = ((MEM32(viewpointPos + 0x4) + ?) + (MEM32(viewpointPos + 0x4) + ?));
            MEM32(viewpointPos + 0x8) = 0;
            return;
        }

        // RVA: 0x1E7348C Offset: 0x1E7348C
        public HudTargetUI AddToPool()
        {
            if ((*(0x3B0A49A) & 1) != 0) {
                x19 = this;
                goto L_1E734E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.GetComponent<HudTargetUI>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<HudTargetUI>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Object.Instantiate<GameObject>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A49A) = 1;
            L_1E734E0:
            if (this.TargetUIPrefab == 0) {
                x0 = this.TargetUIPrefab;
                goto L_1E73694;
            }
            t1 = UnityEngine.Component.get_gameObject(this.TargetUIPrefab);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = &slot(methodof(UnityEngine.Object.Instantiate<GameObject>()));
                goto L_1E73518;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = &slot(methodof(UnityEngine.Object.Instantiate<GameObject>()));
            L_1E73518:
            t2 = UnityEngine.Object.Instantiate<object>(x20);
            if (t2 == 0) {
                x0 = t2;
                goto L_1E73694;
            }
            t3 = UnityEngine.GameObject.GetComponent<object>(t2);
            if (t3 == 0) {
                x0 = t3;
                goto L_1E73694;
            }
            t4 = UnityEngine.Component.get_transform(t3);
            if (t4 == 0) {
                x0 = t4;
                goto L_1E73694;
            }
            UnityEngine.Transform.SetParent(t4, this.HudTargetTransform, 1);
            t5 = UnityEngine.Component.get_transform(t3);
            if (*(0x3B07B17) != 0) {
                x0 = t5;
                x20 = t3;
                x21 = t5;
                goto L_1E7358C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B07B17) = 1;
            x20 = t3;
            x21 = t5;
            L_1E7358C:
            if (x21 == 0) goto L_1E73694;
            UnityEngine.Transform.set_localScale(x21, 0);
            t6 = UnityEngine.Component.get_transform(x20);
            if (*(0x3B0666F) != 0) {
                x0 = t6;
                x21 = t6;
                x22 = &slot(typeof(UnityEngine.Vector3));
                goto L_1E735E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            x21 = t6;
            x22 = &slot(typeof(UnityEngine.Vector3));
            L_1E735E4:
            if (x21 == 0) goto L_1E73694;
            UnityEngine.Transform.set_position(x21, 0);
            MEM64(x20 + 0x40) = this;
            IL2CPP_WRITE_BARRIER((x20 + 0x40), this);
            if (this.pool == 0) {
                x0 = this.pool;
                goto L_1E73694;
            }
            MEM32(this.pool + 0x1C) = (MEM32(this.pool + 0x1C) + 1);
            if (MEM64(this.pool + 0x10) == 0) {
                x0 = this.pool;
                goto L_1E73694;
            }
            if (MEM64(this.pool + 0x18) >= MEM32(MEM64(this.pool + 0x10) + 0x18)) {
                x0 = this.pool;
                x9 = methodof(System.Collections.Generic.List<HudTargetUI>.Add());
                goto L_1E7366C;
            }
            MEM32(this.pool + 0x18) = (MEM64(this.pool + 0x18) + 1);
            MEM64((MEM64(this.pool + 0x10) + MEM64(this.pool + 0x18)) + 0x20) = x20;
            IL2CPP_WRITE_BARRIER(((MEM64(this.pool + 0x10) + MEM64(this.pool + 0x18)) + 0x20), x20);
            goto L_1E73680;
            L_1E7366C:
            System.Collections.Generic.List<object>.AddWithResize(x0, x20);
            L_1E73680:
            return x20;
            L_1E73694:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E73698 Offset: 0x1E73698
        public int get_ActiveTargetsCount()
        {
            return this.activeTargetsCount;
        }

        // RVA: 0x1E736A0 Offset: 0x1E736A0
        public HudTargetUI GetActiveTarget(int index)
        {
            if ((*(0x3B0A49B) & 1) != 0) {
                x1 = index;
                x19 = index;
                x20 = this;
                goto L_1E736D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<HudTargetUI>.get_Item()));
            *(0x3B0A49B) = 1;
            L_1E736D0:
            if (this.pool == 0) {
                x0 = this.pool;
                goto L_1E736F4;
            }
            return System.Collections.Generic.List<object>.get_Item(this.pool, index); // tail call
            L_1E736F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E736F8 Offset: 0x1E736F8
        public void ClearActiveTargets()
        {
            if ((*(0x3B0A49C) & 1) != 0) {
                x19 = this;
                goto L_1E73724;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<HudTargetUI>.get_Item()));
            *(0x3B0A49C) = 1;
            L_1E73724:
            if (this.activeTargetsCount < 1) goto L_1E7377C;
            x20 = 0;
            x21 = &slot(methodof(System.Collections.Generic.List<HudTargetUI>.get_Item()));
            L_1E7373C:
            if (this.pool == 0) {
                x0 = this.pool;
                goto L_1E7378C;
            }
            t1 = System.Collections.Generic.List<object>.get_Item(this.pool, x20);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E7378C;
            }
            t2 = UnityEngine.Component.get_gameObject(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_1E7378C;
            }
            UnityEngine.GameObject.SetActive(t2, 0);
            if ((x20 + 1) < this.activeTargetsCount) {
                x20 = (x20 + 1);
                goto L_1E7373C;
            }
            L_1E7377C:
            this.activeTargetsCount = 0;
            return;
            L_1E7378C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E73790 Offset: 0x1E73790
        public HudTargetUI GetOrAddToPool()
        {
            if ((*(0x3B0A49D) & 1) != 0) {
                x19 = this;
                goto L_1E737C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<HudTargetUI>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<HudTargetUI>.get_Item()));
            *(0x3B0A49D) = 1;
            L_1E737C8:
            if (this.pool == 0) {
                x0 = this.pool;
                goto L_1E73808;
            }
            if (this.activeTargetsCount >= MEM32(this.pool + 0x18)) goto L_1E737F8;
            return System.Collections.Generic.List<object>.get_Item(this.pool, this.activeTargetsCount); // tail call
            L_1E737F8:
            return Pixelfactor.IP.UI.HudTargetController.AddToPool(this); // tail call
            L_1E73808:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E7380C Offset: 0x1E7380C
        private bool ShouldShowForUnit(Unit unit)
        {
            if ((*(0x3B0A49E) & 1) != 0) {
                x1 = unit;
                x19 = unit;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1E73840;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A49E) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1E73840:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1E73850;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1E73850:
            t1 = UnityEngine.Object.op_Inequality(unit, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1E738AC;
            }
            if (unit == 0) {
                x0 = t1;
                goto L_1E738C0;
            }
            if (MEM8(unit + 0x30) == 0) {
                x0 = t1;
                x8 = MEM8(unit + 0x30);
                goto L_1E738B0;
            }
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = MEM64(unit + 0x70);
                goto L_1E73884;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = MEM64(unit + 0x70);
            L_1E73884:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1E738AC;
            }
            t3 = Pixelfactor.IP.Engine.Unit.get_IsDocked(unit);
            x0 = t3;
            x8 = (t3 ^ 1);
            goto L_1E738B0;
            L_1E738AC:
            x8 = 0;
            L_1E738B0:
            return (x8 & 1);
            L_1E738C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E738C4 Offset: 0x1E738C4
        public float GetSmallBracketsPriority(Unit unit, float distance)
        {
            if ((*(0x3B0A49F) & 1) != 0) {
                f8 = f0;
                x19 = this;
                x2 = distance;
                x20 = unit;
                goto L_1E73910;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0A49F) = 1;
            f8 = f0;
            L_1E73910:
            t1 = Pixelfactor.IP.UI.HudTargetController.GetSmallBracketsPriorityFromUnitType(this, unit);
            if (unit == 0) goto L_1E73A54;
            t2 = Pixelfactor.IP.Engine.Unit.get_IsOwnedByPlayer(unit);
            if ((t2 & 1) == 0) {
                f8 = (t1 - ((f8 / this.SmallBracketsPriorityDistanceReferenceValue) * this.SmallBracketsPriorityDistanceWeight));
                x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_1E73950;
            }
            f8 = ((t1 - ((f8 / this.SmallBracketsPriorityDistanceReferenceValue) * this.SmallBracketsPriorityDistanceWeight)) + this.SmallBracketsPriorityPlayerOwnedWeight);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_1E73950:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1E73960;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1E73960:
            t3 = Pixelfactor.IP.Engine.UnitExtensions.IsPlayerMissionPathTargetOrFirstWaypoint(unit);
            if ((t3 & 1) != 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E73998;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E73988;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E73988:
            t4 = Pixelfactor.IP.Engine.UnitExtensions.IsPlayerCustomPathTargetOrFirstWaypointOrPathMarker(unit);
            if ((t4 & 1) == 0) goto L_1E739A4;
            L_1E73998:
            f8 = (f8 + 0x447a0000);
            L_1E739A4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1E739B4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1E739B4:
            if (*(0x3B067FB) != 0) goto L_1E739D4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1E739D4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1E739E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1E739E8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1E73A54;
            }
            t5 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            t6 = Pixelfactor.IP.Engine.Unit.IsHostileTo(unit, t5);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_1E73A38;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1E73A20;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1E73A20:
            t7 = Pixelfactor.IP.Engine.UnitExtensions.IsStationOrShip(unit);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_1E73A38;
            }
            f8 = (f8 + this.SmallBracketsPriorityHostileWeight);
            x0 = t7;
            L_1E73A38:
            return x0;
            L_1E73A54:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E73A58 Offset: 0x1E73A58
        private float GetSmallBracketsPriorityFromUnitType(Unit unit)
        {
            if (unit == 0) {
                x0 = this;
                x1 = unit;
                goto L_1E73AE0;
            }
            t1 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if (t1 <= 8) {
                x0 = t1;
                x19 = this;
                x20 = unit;
                goto L_1E73A98;
            }
            if (t1 == 0x10) {
                x0 = t1;
                goto L_1E73AAC;
            }
            if (t1 != 0x800) {
                x0 = t1;
                goto L_1E73AB4;
            }
            x0 = t1;
            goto L_1E73AD4;
            L_1E73A98:
            if (t1 == 0x800) goto L_1E73AD0;
            if (x0 == 2) goto L_1E73AC0;
            if (x0 != 1) goto L_1E73AB4;
            L_1E73AAC:
            goto L_1E73AD4;
            L_1E73AB4:
            goto L_1E73AD4;
            L_1E73AC0:
            return Pixelfactor.IP.UI.HudTargetController.GetSmallBracketsStationPriority(x0, unit); // tail call
            L_1E73AD0:
            L_1E73AD4:
            return x0;
            L_1E73AE0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E73AE4 Offset: 0x1E73AE4
        private float GetSmallBracketsStationPriority(Unit unit)
        {
            if (unit == 0) {
                x0 = this;
                x1 = unit;
                goto L_1E73B48;
            }
            if (MEM64(unit + 0xE0) == 0) goto L_1E73B48;
            return this;
            L_1E73B48:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x1E73B4C Offset: 0x1E73B4C
        public bool ShouldShowSmallTargetBrackets(Unit unit, float distance)
        {
            if ((*(0x3B0A4A0) & 1) != 0) {
                f8 = f0;
                x1 = unit;
                x19 = this;
                x2 = distance;
                x20 = unit;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_1E73BA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0A4A0) = 1;
            f8 = f0;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_1E73BA8:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1E73BB8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1E73BB8:
            t1 = Pixelfactor.IP.Engine.UnitExtensions.IsPlayerMissionPathTargetOrFirstWaypoint(unit);
            if ((t1 & 1) != 0) goto L_1E73BE8;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1E73BD8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1E73BD8:
            t2 = Pixelfactor.IP.Engine.UnitExtensions.IsPlayerCustomPathTargetOrFirstWaypointOrPathMarker(unit);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1E73C00;
            }
            L_1E73BE8:
            x0 = 1;
            L_1E73BEC:
            return x0;
            L_1E73C00:
            if (unit == 0) goto L_1E73DB8;
            t3 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if (t3 <= 8) {
                x21 = &slot(typeof(UnityEngine.Object));
                x8 = t3;
                goto L_1E73D24;
            }
            if (t3 == 0x40) {
                x0 = 1;
                goto L_1E73BEC;
            }
            if (t3 == 0x800) {
                x0 = 1;
                goto L_1E73BEC;
            }
            if (t3 != 0x80) {
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1E73D70;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x21 = &slot(typeof(UnityEngine.Object));
                x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1E73C58;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x21 = &slot(typeof(UnityEngine.Object));
            x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1E73C58:
            if (*(0x3B07B16) != 0) goto L_1E73C78;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1E73C78:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1E73C8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1E73C8C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1E73DB8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1E73DB8;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x100) == 0) goto L_1E73DB8;
            if (MEM8(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x100) + 0x18) == 0) goto L_1E73DA0;
            if (this.engine == 0) goto L_1E73DB8;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = MEM64(this.engine + 0x4B0);
                goto L_1E73CCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = MEM64(this.engine + 0x4B0);
            L_1E73CCC:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) goto L_1E73DA0;
            if (this.SmallBracketsUnimportantDrawDist <= f8) goto L_1E73DA0;
            if (this.engine == 0) {
                x0 = t4;
                goto L_1E73DB8;
            }
            if (MEM64(this.engine + 0x4B0) == 0) {
                x0 = MEM64(this.engine + 0x4B0);
                goto L_1E73DB8;
            }
            t5 = Pixelfactor.IP.Engine.GamePlayer.get_Faction(MEM64(this.engine + 0x4B0));
            return Pixelfactor.IP.Engine.Unit.IsHostileTo(unit, t5); // tail call
            L_1E73D24:
            if ((x8 - 1) > 7) goto L_1E73D70;
            goto (0x1e73bec + MEM8(0x2b42084[(x8 - 1)])); // indirect jump / switch
            L_1E73D70:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(unit + 0x70);
                goto L_1E73D84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(unit + 0x70);
            L_1E73D84:
            t6 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t6 & 1) == 0) goto L_1E73DA0;
            f0 = this.SmallBracketsUnimportantDrawDist;
            goto L_1E73DAC;
            L_1E73DA0:
            x0 = 0;
            goto L_1E73BEC;
            L_1E73DAC:
            x0 = (f0 > f8 ? 1 : 0);
            goto L_1E73BEC;
            L_1E73DB8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E73DBC Offset: 0x1E73DBC
        private void Awake()
        {
            if ((*(0x3B0A4A1) & 1) != 0) {
                x19 = this;
                x20 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<HudScreen>()));
                goto L_1E73DF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<HudScreen>()));
            *(0x3B0A4A1) = 1;
            x20 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<HudScreen>()));
            L_1E73DF0:
            t1 = UnityEngine.Component.get_gameObject(this);
            t2 = Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<object>(t1);
            this.hud = t2;
            IL2CPP_WRITE_BARRIER((this + 0x58), t2); // tail call
            return;
        }

        // RVA: 0x1E73E1C Offset: 0x1E73E1C
        private void Start()
        {
            if ((*(0x3B0A4A2) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E73E68;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.HudTargetController.Hud_PlayerTargetChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Hud.HudScreen.PlayerTargetChangedHandler));
            *(0x3B0A4A2) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E73E68:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1E73E78;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1E73E78:
            if (*(0x3B067FB) != 0) goto L_1E73E98;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1E73E98:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.Hud.HudScreen.PlayerTargetChangedHandler));
                goto L_1E73EB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.Hud.HudScreen.PlayerTargetChangedHandler));
            L_1E73EB4:
            this.engine = MEM64(MEM64(x0 + 0xB8) + 0x10);
            IL2CPP_WRITE_BARRIER((this + 0x50), MEM64(MEM64(x0 + 0xB8) + 0x10));
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E73F14;
            Pixelfactor.IP.UI.Screens.Hud.HudScreen.PlayerTargetChangedHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.HudTargetController.Hud_PlayerTargetChanged()));
            if (MEM64((this + 0x50) + 0x8) == 0) goto L_1E73F14;
            Pixelfactor.IP.UI.Screens.Hud.HudScreen.add_CurrentTargetChanged(MEM64((this + 0x50) + 0x8), x0); // tail call
            return;
            L_1E73F14:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E73F18 Offset: 0x1E73F18
        private void FillPool()
        {
            if (this.InitialPoolSize < 1) goto L_1E73F4C;
            x19 = this;
            x20 = 0;
            L_1E73F34:
            Pixelfactor.IP.UI.HudTargetController.AddToPool(this);
            if ((x20 + 1) < this.InitialPoolSize) {
                x20 = (x20 + 1);
                goto L_1E73F34;
            }
            L_1E73F4C:
            return;
        }

        // RVA: 0x1E73F58 Offset: 0x1E73F58
        private void Hud_PlayerTargetChanged(HudScreen sender, Unit oldTarget)
        {
            this.drawSize = 0;
            Pixelfactor.IP.UI.HudTargetController.RepopulateSmallWidgets(this);
            Pixelfactor.IP.UI.HudTargetController.DeactivateUnusedPoolItems(this, this.activeTargetsCount); // tail call
            return;
        }

        // RVA: 0x1E7436C Offset: 0x1E7436C
        public void Tick()
        {
            if ((*(0x3B0A4A3) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1E74398;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A4A3) = 1;
            L_1E74398:
            if (this.engine == 0) goto L_1E74400;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.engine + 0x4B0);
                goto L_1E743BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.engine + 0x4B0);
            L_1E743BC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1E743F4;
            Pixelfactor.IP.UI.HudTargetController.UpdateSmallTargetWidgets(this);
            Pixelfactor.IP.UI.HudTargetController.UpdateCurrentTargetWidget(this);
            if (this.CurrentTargetUI == 0) {
                x0 = this.CurrentTargetUI;
                goto L_1E74400;
            }
            Pixelfactor.IP.UI.HudCurrentTargetUI.Tick(this.CurrentTargetUI); // tail call
            return;
            L_1E743F4:
            return;
            L_1E74400:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E74404 Offset: 0x1E74404
        private void UpdateSmallTargetWidgets()
        {
            t1 = RealTime.get_time();
            if (t1 <= this.nextRepopulateSmallWidgetsTime) {
                x19 = this;
                x20 = this.activeTargetsCount;
                goto L_1E74444;
            }
            Pixelfactor.IP.UI.HudTargetController.RepopulateSmallWidgets(this);
            t2 = RealTime.get_time();
            this.nextRepopulateSmallWidgetsTime = (t2 + this.RepopulateSmallWidgetsFrequency);
            x20 = this.activeTargetsCount;
            L_1E74444:
            Pixelfactor.IP.UI.HudTargetController.DeactivateUnusedPoolItems(this, x20);
            Pixelfactor.IP.UI.HudTargetController.RefreshActiveSmallWidgets(this); // tail call
            return;
        }

        // RVA: 0x1E7485C Offset: 0x1E7485C
        private void RefreshActiveSmallWidgets()
        {
            if ((*(0x3B0A4A4) & 1) != 0) {
                x19 = this;
                goto L_1E74890;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<HudTargetUI>.get_Item()));
            *(0x3B0A4A4) = 1;
            L_1E74890:
            local_8 = 0;
            local_0 = 0;
            if (*(0x3B0666F) != 0) goto L_1E748B8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            L_1E748B8:
            local_0 = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            local_8 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            if (this.activeTargetsCount < 1) goto L_1E749B4;
            x20 = 0;
            x23 = &slot(methodof(System.Collections.Generic.List<HudTargetUI>.get_Item()));
            L_1E748F0:
            if (this.pool == 0) {
                x0 = this.pool;
                goto L_1E749C8;
            }
            t1 = System.Collections.Generic.List<object>.get_Item(this.pool, x20);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E749C8;
            }
            t2 = Pixelfactor.IP.UI.HudTargetController.ShouldShowForUnit(t1, MEM64(t1 + 0x50));
            if ((t2 & 1) == 0) goto L_1E749A4;
            if (MEM64(t1 + 0x50) == 0) {
                x0 = t2;
                goto L_1E749C8;
            }
            t3 = UnityEngine.Component.get_transform(MEM64(t1 + 0x50));
            if (t3 == 0) {
                x0 = t3;
                goto L_1E749C8;
            }
            UnityEngine.Transform.get_position(t3);
            t4 = Pixelfactor.IP.UI.HudTargetController.GetWidgetPos(sp, x1);
            t5 = UnityEngine.Component.get_gameObject(t1);
            if (t5 == 0) {
                x0 = t5;
                goto L_1E749C8;
            }
            if ((t4 & 1) == 0) {
                x0 = t5;
                goto L_1E74998;
            }
            UnityEngine.GameObject.SetActive(t5, 1);
            t6 = UnityEngine.Component.get_transform(t1);
            if (t6 == 0) {
                x0 = t6;
                goto L_1E749C8;
            }
            UnityEngine.Transform.set_position(t6, 0);
            t7 = INDIRECT_CALL(MEM64(MEM64(t1) + 0x1A8))(t1, MEM64(MEM64(t1) + 0x1B0), x2, x3, x4, x5, x6, x7);
            goto L_1E749A4;
            L_1E74998:
            UnityEngine.GameObject.SetActive(x0, 0);
            L_1E749A4:
            if ((x20 + 1) < this.activeTargetsCount) {
                x20 = (x20 + 1);
                goto L_1E748F0;
            }
            L_1E749B4:
            return;
            L_1E749C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E73F84 Offset: 0x1E73F84
        private void RepopulateSmallWidgets()
        {
            if ((*(0x3B0A4A5) & 1) != 0) {
                x19 = this;
                goto L_1E74018;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<HudScannerUnit>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<HudScannerUnit>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueueItem<Unit, float>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<Unit, float>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<Unit, float>.Dequeue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<Unit, float>.Enqueue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<Unit, float>.get_Count()));
            *(0x3B0A4A5) = 1;
            L_1E74018:
            local_18 = 0;
            local_10 = 0;
            local_8 = 0;
            local_0 = 0;
            this.activeTargetsCount = 0;
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1E742B0;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(this.engine);
            if (this.possibleTargetPriorityQueue == 0) {
                x0 = t1;
                goto L_1E742B0;
            }
            Pixelfactor.IP.PriorityQueue<object, float>.Clear(this.possibleTargetPriorityQueue);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x25 = &slot(typeof(UnityEngine.Object));
                goto L_1E74074;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x25 = &slot(typeof(UnityEngine.Object));
            L_1E74074:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1E741AC;
            if (this.hud == 0) {
                x0 = t2;
                goto L_1E742B0;
            }
            if (MEM64(this.hud + 0x128) == 0) {
                x0 = t2;
                goto L_1E742B0;
            }
            if (MEM64(MEM64(this.hud + 0x128) + 0x18) == 0) {
                x0 = t2;
                goto L_1E742B0;
            }
            if (MEM32(MEM64(MEM64(this.hud + 0x128) + 0x18) + 0x18) < 1) goto L_1E741AC;
            x20 = MEM64(MEM64(this.hud + 0x128) + 0x18);
            x21 = 0;
            x26 = &slot(methodof(System.Collections.Generic.List<HudScannerUnit>.get_Item()));
            x27 = &slot(methodof(Pixelfactor.IP.PriorityQueue<Unit, float>.Enqueue()));
            L_1E740C0:
            t3 = System.Collections.Generic.List<HudScannerUnit>.get_Item(x20, x21);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x22 = t3;
                x23 = x1;
                goto L_1E740E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x22 = t3;
            x23 = x1;
            L_1E740E8:
            t4 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t4 & 1) == 0) goto L_1E7419C;
            if (this.hud == 0) {
                x0 = t4;
                goto L_1E742B0;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x24 = MEM64(this.hud + 0x178);
                goto L_1E74118;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x24 = MEM64(this.hud + 0x178);
            L_1E74118:
            t5 = UnityEngine.Object.op_Inequality(x22, x24);
            if ((t5 & 1) == 0) goto L_1E7419C;
            t6 = Pixelfactor.IP.UI.HudTargetController.ShouldShowForUnit(t5, x22);
            if ((t6 & 1) == 0) goto L_1E7419C;
            t7 = Pixelfactor.IP.UI.HudTargetController.ShouldShowSmallTargetBrackets(this, x22, x2);
            if ((t7 & 1) == 0) goto L_1E7419C;
            if (x22 == 0) {
                x0 = t7;
                goto L_1E742B0;
            }
            t8 = UnityEngine.Component.get_transform(x22);
            if (t8 == 0) {
                x0 = t8;
                goto L_1E742B0;
            }
            t9 = UnityEngine.Transform.get_position(t8);
            t10 = Pixelfactor.IP.UI.HudTargetController.GetWidgetPos((sp + 0x10), x1);
            if ((t10 & 1) == 0) goto L_1E7419C;
            Pixelfactor.IP.UI.HudTargetController.GetSmallBracketsPriority(this, x22, x2);
            if (this.possibleTargetPriorityQueue == 0) {
                x0 = this.possibleTargetPriorityQueue;
                goto L_1E742B0;
            }
            Pixelfactor.IP.PriorityQueue<object, float>.Enqueue(this.possibleTargetPriorityQueue, x22, MEM64(x27));
            L_1E7419C:
            if ((x21 + 1) < MEM32(x20 + 0x18)) {
                x21 = (x21 + 1);
                goto L_1E740C0;
            }
            L_1E741AC:
            if (this.possibleTargetPriorityQueue == 0) {
                x0 = this.possibleTargetPriorityQueue;
                goto L_1E742B0;
            }
            x0 = this.possibleTargetPriorityQueue;
            x22 = &slot(methodof(Pixelfactor.IP.PriorityQueue<Unit, float>.Dequeue()));
            L_1E741BC:
            if (MEM32(x0 + 0x28) < 1) goto L_1E742B4;
            if (this.activeTargetsCount >= this.MaxSmallWidgets) goto L_1E742B4;
            t11 = Pixelfactor.IP.PriorityQueue<object, float>.Dequeue(x0);
            t12 = Pixelfactor.IP.UI.HudTargetController.GetOrAddToPool(this);
            if (t11 == 0) {
                x0 = t12;
                goto L_1E742B0;
            }
            t13 = UnityEngine.Component.get_transform(t11);
            if (t13 == 0) {
                x0 = t13;
                goto L_1E742B0;
            }
            UnityEngine.Transform.get_position(t13);
            t14 = Pixelfactor.IP.UI.HudTargetController.GetWidgetPos(sp, x1);
            if (t12 == 0) {
                x0 = t14;
                goto L_1E742B0;
            }
            t15 = UnityEngine.Component.get_transform(t12);
            if (t15 == 0) {
                x0 = t15;
                goto L_1E742B0;
            }
            UnityEngine.Transform.set_position(t15, 0);
            Pixelfactor.IP.UI.HudTargetUIBase.set_Unit(t12, t11);
            t16 = UnityEngine.Component.get_gameObject(t12);
            if (t16 == 0) {
                x0 = t16;
                goto L_1E742B0;
            }
            UnityEngine.GameObject.SetActive(t16, 1);
            Pixelfactor.IP.UI.HudTargetUI.RefreshBracketsColor(t12);
            t17 = INDIRECT_CALL(MEM64(MEM64(t12) + 0x1A8))(t12, MEM64(MEM64(t12) + 0x1B0), x2, x3, x4, x5, x6, x7);
            t18 = Pixelfactor.IP.UI.HudTargetController.GetBracketsSprite(this, t11);
            if (MEM64(t12 + 0x58) == 0) {
                x0 = t18;
                goto L_1E742B0;
            }
            UnityEngine.UI.Image.set_sprite(MEM64(t12 + 0x58), t18);
            this.activeTargetsCount = (this.activeTargetsCount + 1);
            if (this.possibleTargetPriorityQueue != 0) {
                x0 = this.possibleTargetPriorityQueue;
                goto L_1E741BC;
            }
            x0 = this.possibleTargetPriorityQueue;
            L_1E742B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E742B4:
            return;
        }

        // RVA: 0x1E74B04 Offset: 0x1E74B04
        private Sprite GetBracketsSprite(Unit unit)
        {
            if (unit == 0) {
                x0 = this;
                x1 = unit;
                goto L_1E74B4C;
            }
            t1 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if (t1 == 1) {
                x19 = this;
                goto L_1E74B34;
            }
            if (t1 != 4) goto L_1E74B3C;
            x8 = (this + 0x28);
            goto L_1E74B40;
            L_1E74B34:
            x8 = (this + 0x30);
            goto L_1E74B40;
            L_1E74B3C:
            x8 = (this + 0x20);
            L_1E74B40:
            return MEM64(x8);
            L_1E74B4C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E742D4 Offset: 0x1E742D4
        private void DeactivateUnusedPoolItems(int oldActiveCount)
        {
            if ((*(0x3B0A4A6) & 1) != 0) {
                x1 = oldActiveCount;
                x19 = oldActiveCount;
                x20 = this;
                goto L_1E74308;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<HudTargetUI>.get_Item()));
            *(0x3B0A4A6) = 1;
            L_1E74308:
            if (this.activeTargetsCount >= oldActiveCount) goto L_1E74358;
            x21 = this.activeTargetsCount;
            x22 = &slot(methodof(System.Collections.Generic.List<HudTargetUI>.get_Item()));
            L_1E7431C:
            if (this.pool == 0) {
                x0 = this.pool;
                goto L_1E74368;
            }
            t1 = System.Collections.Generic.List<object>.get_Item(this.pool, x21);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E74368;
            }
            t2 = UnityEngine.Component.get_gameObject(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_1E74368;
            }
            UnityEngine.GameObject.SetActive(t2, 0);
            if (oldActiveCount != (x21 + 1)) {
                x21 = (x21 + 1);
                goto L_1E7431C;
            }
            L_1E74358:
            return;
            L_1E74368:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E74B50 Offset: 0x1E74B50
        private void OnDisable()
        {
            Pixelfactor.IP.UI.HudTargetController.ClearActiveTargets(this); // tail call
            return;
        }

        // RVA: 0x1E74460 Offset: 0x1E74460
        private void UpdateCurrentTargetWidget()
        {
            if ((*(0x3B0A4A7) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1E744B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A4A7) = 1;
            L_1E744B0:
            local_18 = 0;
            local_10 = 0;
            local_8 = 0;
            local_0 = 0;
            if (*(0x3B0666F) != 0) {
                x23 = 0x3b06000;
                goto L_1E744E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            x23 = 0x3b06000;
            L_1E744E0:
            local_10 = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            local_18 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            if (this.hud == 0) goto L_1E74858;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.hud + 0x178);
                x21 = (this + 0x68);
                x22 = this.lastTarget;
                x24 = &slot(typeof(UnityEngine.Vector3));
                x25 = &slot(typeof(UnityEngine.Object));
                goto L_1E7452C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.hud + 0x178);
            x21 = (this + 0x68);
            x22 = this.lastTarget;
            x24 = &slot(typeof(UnityEngine.Vector3));
            x25 = &slot(typeof(UnityEngine.Object));
            L_1E7452C:
            t1 = UnityEngine.Object.op_Inequality(x20, x22);
            if ((t1 & 1) == 0) goto L_1E74554;
            this.lastTarget = x20;
            IL2CPP_WRITE_BARRIER(x21, x20);
            this.drawSize = 0;
            L_1E74554:
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_1E74564;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_1E74564:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1E74804;
            t3 = Pixelfactor.IP.UI.HudTargetController.ShouldShowForUnit(t2, x20);
            if ((t3 & 1) == 0) goto L_1E74804;
            if (x20 == 0) {
                x0 = t3;
                goto L_1E74858;
            }
            t4 = UnityEngine.Component.get_transform(x20);
            if (t4 == 0) {
                x0 = t4;
                goto L_1E74858;
            }
            t5 = UnityEngine.Transform.get_position(t4);
            t6 = Pixelfactor.IP.UI.HudTargetController.GetWidgetPos((sp + 0x10), x1);
            if ((t6 & 1) == 0) goto L_1E7484C;
            if (this.CurrentTargetUI == 0) {
                x0 = this.CurrentTargetUI;
                goto L_1E74858;
            }
            t7 = UnityEngine.Component.get_transform(this.CurrentTargetUI);
            if (t7 == 0) {
                x0 = t7;
                goto L_1E74858;
            }
            UnityEngine.Transform.set_position(t7, 0);
            if (MEM8(x23 + 0x66F) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1E74600;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            MEM8(x23 + 0x66F) = 1;
            f10 = f2;
            f8 = f0;
            f9 = f1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1E74600:
            local_0 = MEM64(MEM64(MEM64(x24) + 0xB8));
            local_8 = MEM32(MEM64(MEM64(x24) + 0xB8) + 0x8);
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1E74628;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1E74628:
            if (*(0x3B07B16) != 0) goto L_1E74648;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1E74648:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1E7465C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1E7465C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1E74858;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0);
                goto L_1E74858;
            }
            t8 = UnityEngine.Component.get_transform(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0));
            if (t8 == 0) {
                x0 = t8;
                goto L_1E74858;
            }
            UnityEngine.Transform.get_right(t8);
            if (MEM64(x20 + 0xE0) == 0) {
                x0 = MEM64(x20 + 0xE0);
                goto L_1E74858;
            }
            t9 = Pixelfactor.IP.Engine.UnitClass.get_ShieldRingRadius(MEM64(x20 + 0xE0));
            if (MEM64(x20 + 0xE0) == 0) goto L_1E74858;
            if (MEM64(MEM64(x20 + 0xE0) + 0x40) == 0) goto L_1E74858;
            Pixelfactor.IP.UI.HudTargetController.GetWidgetPos(sp, x1);
            if (this.CurrentTargetUI == 0) {
                x0 = this.CurrentTargetUI;
                goto L_1E74858;
            }
            t10 = UnityEngine.Component.get_transform(this.CurrentTargetUI);
            if (t10 == 0) {
                x0 = t10;
                goto L_1E74858;
            }
            UnityEngine.Transform.InverseTransformPoint(t10, 0);
            if (*(0x3B067B8) != 0) {
                f8 = f0;
                f9 = f1;
                goto L_1E7472C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B067B8) = 1;
            f8 = f0;
            f9 = f1;
            L_1E7472C:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) goto L_1E74744;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            L_1E74744:
            t11 = RealTime.get_deltaTime();
            this.drawSize = (this.drawSize + ((((sqrt((((f8 * f8) + (f9 * f9)) + 0)) + sqrt((((f8 * f8) + (f9 * f9)) + 0))) >= 0 ? ((sqrt((((f8 * f8) + (f9 * f9)) + 0)) + sqrt((((f8 * f8) + (f9 * f9)) + 0))) > this.MaxTargetBracketsDist ? this.MaxTargetBracketsDist : (sqrt((((f8 * f8) + (f9 * f9)) + 0)) + sqrt((((f8 * f8) + (f9 * f9)) + 0)))) : this.MinTargetBracketsDist) - this.drawSize) * max(((this.TargetBracketSizeLerpRate * t11) >= 0 ? min((this.TargetBracketSizeLerpRate * t11), ?) : 0), 0)));
            if (this.CurrentTargetUI == 0) goto L_1E74858;
            Pixelfactor.IP.UI.Extensions.RectTransformExtensions.SetWidth(MEM64(this.CurrentTargetUI + 0x90), 0);
            if (this.CurrentTargetUI == 0) goto L_1E74858;
            Pixelfactor.IP.UI.Extensions.RectTransformExtensions.SetHeight(MEM64(this.CurrentTargetUI + 0x90), 0);
            if (this.CurrentTargetUI == 0) {
                x0 = this.CurrentTargetUI;
                goto L_1E74858;
            }
            Pixelfactor.IP.UI.HudTargetUIBase.set_Unit(this.CurrentTargetUI, x20);
            if (this.CurrentTargetUI == 0) {
                x0 = this.CurrentTargetUI;
                goto L_1E74858;
            }
            t12 = INDIRECT_CALL(MEM64(MEM64(this.CurrentTargetUI) + 0x198))(this.CurrentTargetUI, MEM64(MEM64(this.CurrentTargetUI) + 0x1A0), x2, x3, x4, x5, x6, x7);
            x20 = 1;
            goto L_1E74808;
            L_1E74804:
            x20 = 0;
            L_1E74808:
            if (this.CurrentTargetUI == 0) {
                x0 = this.CurrentTargetUI;
                goto L_1E74858;
            }
            t13 = UnityEngine.Component.get_gameObject(this.CurrentTargetUI);
            if (t13 == 0) {
                x0 = t13;
                goto L_1E74858;
            }
            UnityEngine.GameObject.SetActive(t13, x20);
            return;
            L_1E7484C:
            this.drawSize = 0;
            x20 = 0;
            goto L_1E74808;
            L_1E74858:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E74B54 Offset: 0x1E74B54
        public void .ctor()
        {
            if ((*(0x3B0A4A8) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(System.Collections.Generic.List<HudTargetUI>));
                goto L_1E74BB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<HudTargetUI>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<HudTargetUI>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<Unit, float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.PriorityQueue<Unit, float>));
            *(0x3B0A4A8) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<HudTargetUI>));
            L_1E74BB0:
            this.CurrentTargetAlpha = 0x3f800000;
            this.InitialPoolSize = 10;
            this.MaxTargetBracketsDist = *(0x2B42070);
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1E74CB8;
            System.Collections.Generic.List<object>.ctor(x0, 0x14);
            this.pool = x0;
            IL2CPP_WRITE_BARRIER((this + 0x78), x0);
            MEM64((this + 0x78) + 0x18) = 0x6666666666663f66;
            MEM32((this + 0x78) + 0x20) = 0x447a0000;
            MEM32((this + 0x78) + 0x38) = 0x3e4c;
            MEM64((this + 0x78) + 0x8) = *(0x2B42030);
            MEM64((this + 0x78) + 0x30) = *(0x2B42078);
            MEM32((this + 0x78) + 0x40) = 0x1e;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.PriorityQueue<Unit, float>));
            if (x0 == 0) goto L_1E74CB8;
            Pixelfactor.IP.PriorityQueue<object, float>.ctor(x0, 0x1e);
            this.possibleTargetPriorityQueue = x0;
            IL2CPP_WRITE_BARRIER((this + 0xC0), x0);
            this.SmallBracketsPriorityDistanceWeight = *(0x2B42040);
            this.SmallBracketsPriorityWaypointWeight = 0x41203e4c;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_1E74CB8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
