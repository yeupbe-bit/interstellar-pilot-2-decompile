// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 248
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class SectorDisplayIcons : MonoBehaviour
    {
        // ---- Fields ----
        public Image UnitUnderAttackImage; // 0x18
        public Image RestrictedNavigationImage; // 0x20
        public Image PlanetImage; // 0x28
        public Image AsteroidIconImage; // 0x30
        public Image OwnedShipsImage; // 0x38
        public Image OwnedStationsImage; // 0x40
        public Image HostileShipsImage; // 0x48
        public Image HostilesStationsImage; // 0x50
        private Sector sector; // 0x58
        public bool ShowSectorTypeImages; // 0x60
        public bool ShowImages; // 0x61

        // ---- Methods ----

        // RVA: 0x20A8170 Offset: 0x20A8170
        public void Refresh()
        {
            Pixelfactor.IP.UI.SectorDisplayIcons.RefreshStatic(this);
            Pixelfactor.IP.UI.SectorDisplayIcons.RefreshShipsInSectorImages(this);
            Pixelfactor.IP.UI.SectorDisplayIcons.RefreshRestrictedNavigationImage(this); // tail call
            return;
        }

        // RVA: 0x20A8190 Offset: 0x20A8190
        public void RefreshStatic()
        {
            if ((*(0x3B0B945) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20A81C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0B945) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20A81C8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.OwnedShipsImage;
                goto L_20A81DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.OwnedShipsImage;
            L_20A81DC:
            if (*(0x3B067FB) != 0) {
                x22 = 0x3b06000;
                goto L_20A81FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x22 = 0x3b06000;
            L_20A81FC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_20A8210;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_20A8210:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20A8398;
            if (x20 == 0) goto L_20A8398;
            t1 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x2A8))(x20, MEM64(MEM64(x20) + 0x2B0), x2, x3, x4, x5, x6, x7);
            if (MEM8(x22 + 0x7FB) != 0) {
                x20 = this.OwnedStationsImage;
                goto L_20A8264;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            x20 = this.OwnedStationsImage;
            L_20A8264:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_20A8278;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_20A8278:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20A8398;
            if (x20 == 0) goto L_20A8398;
            t2 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x2A8))(x20, MEM64(MEM64(x20) + 0x2B0), x2, x3, x4, x5, x6, x7);
            if (MEM8(x22 + 0x7FB) != 0) {
                x20 = this.HostileShipsImage;
                goto L_20A82CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            x20 = this.HostileShipsImage;
            L_20A82CC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_20A82E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_20A82E0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20A8398;
            if (x20 == 0) goto L_20A8398;
            t3 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x2A8))(x20, MEM64(MEM64(x20) + 0x2B0), x2, x3, x4, x5, x6, x7);
            if (MEM8(x22 + 0x7FB) != 0) {
                x20 = this.HostilesStationsImage;
                goto L_20A8334;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            x20 = this.HostilesStationsImage;
            L_20A8334:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_20A8348;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_20A8348:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20A8398;
            if (x20 == 0) goto L_20A8398;
            t4 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x2A8))(x20, MEM64(MEM64(x20) + 0x2B0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.UI.SectorDisplayIcons.RefreshAsteroidImage(this);
            Pixelfactor.IP.UI.SectorDisplayIcons.RefreshPlanetImage(this); // tail call
            return;
            L_20A8398:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20A8824 Offset: 0x20A8824
        private void RefreshRestrictedNavigationImage()
        {
            if ((*(0x3B0B946) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_20A8890;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Contains()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Missing navigation image" /* string literal */);
            *(0x3B0B946) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_20A8890:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.RestrictedNavigationImage;
                goto L_20A88A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.RestrictedNavigationImage;
            L_20A88A4:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) goto L_20A88F8;
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = &slot("Missing navigation image" /* string literal */);
                goto L_20A88D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = &slot("Missing navigation image" /* string literal */);
            L_20A88D8:
            UnityEngine.Debug.LogError(MEM64(x20), this); // tail call
            return;
            L_20A88F8:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.sector;
                goto L_20A890C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.sector;
            L_20A890C:
            t2 = UnityEngine.Object.op_Equality(x20, 0);
            if (this.RestrictedNavigationImage == 0) {
                x0 = t2;
                goto L_20A8A84;
            }
            t3 = UnityEngine.Component.get_gameObject(this.RestrictedNavigationImage);
            if ((t2 & 1) == 0) {
                x20 = t3;
                goto L_20A894C;
            }
            if (t3 == 0) {
                x0 = t3;
                goto L_20A8A84;
            }
            goto L_20A8A6C;
            L_20A894C:
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20A8964;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20A8964:
            if (*(0x3B067FB) != 0) {
                x24 = 0x3b06000;
                goto L_20A8984;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x24 = 0x3b06000;
            L_20A8984:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_20A8998;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_20A8998:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20A8A84;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = t4;
                goto L_20A89C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = t4;
            L_20A89C4:
            t5 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t5 & 1) == 0) goto L_20A8A5C;
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_20A89E8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_20A89E8:
            if (MEM8(x24 + 0x7FB) != 0) goto L_20A8A04;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x24 + 0x7FB) = 1;
            L_20A8A04:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_20A8A18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_20A8A18:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20A8A84;
            }
            t6 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t6 == 0) {
                x0 = t6;
                goto L_20A8A84;
            }
            if (this.sector == 0) {
                x0 = t6;
                goto L_20A8A84;
            }
            if (MEM64(t6 + 0xF0) == 0) {
                x0 = MEM64(t6 + 0xF0);
                goto L_20A8A84;
            }
            t7 = System.Collections.Generic.HashSet<int>.Contains(MEM64(t6 + 0xF0), MEM32(this.sector + 0x70));
            if (x20 != 0) {
                x0 = t7;
                goto L_20A8A64;
            }
            x0 = t7;
            goto L_20A8A84;
            L_20A8A5C:
            if (x20 == 0) {
                x0 = 0;
                goto L_20A8A84;
            }
            x0 = 0;
            L_20A8A64:
            L_20A8A6C:
            UnityEngine.GameObject.SetActive(x20, (x0 & 1)); // tail call
            return;
            L_20A8A84:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20A839C Offset: 0x20A839C
        public void RefreshVolatile()
        {
            Pixelfactor.IP.UI.SectorDisplayIcons.RefreshShipsInSectorImages(this);
            Pixelfactor.IP.UI.SectorDisplayIcons.RefreshRestrictedNavigationImage(this); // tail call
            return;
        }

        // RVA: 0x20A85AC Offset: 0x20A85AC
        private void RefreshPlanetImage()
        {
            if ((*(0x3B0B947) & 1) != 0) {
                x19 = this;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_20A8618;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.FirstOrDefault<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Unit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.SectorDisplayIcons.<>c.<RefreshPlanetImage>b__15_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.SectorDisplayIcons.<>c));
            *(0x3B0B947) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_20A8618:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.PlanetImage;
                goto L_20A862C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.PlanetImage;
            L_20A862C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_20A880C;
            if (this.ShowImages == 0) goto L_20A8690;
            if (this.ShowSectorTypeImages == 0) goto L_20A8690;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.sector;
                goto L_20A8664;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.sector;
            L_20A8664:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_20A8690;
            if (this.sector == 0) {
                x0 = t2;
                goto L_20A8820;
            }
            x20 = (MEM8(this.sector + 0x118) != 0 ? 1 : 0);
            goto L_20A8694;
            L_20A8690:
            x20 = 0;
            L_20A8694:
            if (this.PlanetImage == 0) {
                x0 = this.PlanetImage;
                goto L_20A8820;
            }
            t3 = UnityEngine.Component.get_gameObject(this.PlanetImage);
            if (t3 == 0) {
                x0 = t3;
                goto L_20A8820;
            }
            UnityEngine.GameObject.SetActive(t3, x20);
            if (x20 == 0) goto L_20A880C;
            if (this.sector == 0) {
                x0 = this.sector;
                goto L_20A8820;
            }
            t4 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(this.sector, 0x100);
            if (t4 == 0) goto L_20A880C;
            if (MEM32(typeof(Pixelfactor.IP.UI.SectorDisplayIcons.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.SectorDisplayIcons.<>c);
                x20 = t4;
                x24 = &slot(typeof(Pixelfactor.IP.UI.SectorDisplayIcons.<>c));
                goto L_20A86F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.SectorDisplayIcons.<>c));
            x0 = typeof(Pixelfactor.IP.UI.SectorDisplayIcons.<>c);
            x20 = t4;
            x24 = &slot(typeof(Pixelfactor.IP.UI.SectorDisplayIcons.<>c));
            L_20A86F0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_20A8758;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<Unit, bool>));
                goto L_20A8714;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x24);
            x21 = &slot(typeof(System.Func<Unit, bool>));
            L_20A8714:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_20A8820;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.SectorDisplayIcons.<>c.<RefreshPlanetImage>b__15_0()));
            MEM64(MEM64(MEM64(x24) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x24) + 0xB8) + 0x8), x0);
            x21 = x0;
            L_20A8758:
            t5 = System.Linq.Enumerable.FirstOrDefault<object>(x20, x21);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t5;
                goto L_20A8788;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t5;
            L_20A8788:
            t6 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t6 & 1) == 0) goto L_20A880C;
            if (x20 == 0) {
                x0 = t6;
                goto L_20A8820;
            }
            if (MEM64(x20 + 0xE0) == 0) {
                x0 = t6;
                goto L_20A8820;
            }
            if (MEM64(MEM64(x20 + 0xE0) + 0xF0) == 0) {
                x0 = t6;
                goto L_20A8820;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(MEM64(MEM64(x20 + 0xE0) + 0xF0) + 0x18);
                goto L_20A87C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(MEM64(MEM64(x20 + 0xE0) + 0xF0) + 0x18);
            L_20A87C4:
            t7 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t7 & 1) == 0) goto L_20A880C;
            if (MEM64(x20 + 0xE0) == 0) {
                x0 = t7;
                goto L_20A8820;
            }
            if (MEM64(MEM64(x20 + 0xE0) + 0xF0) == 0) {
                x0 = t7;
                goto L_20A8820;
            }
            if (this.PlanetImage == 0) {
                x0 = this.PlanetImage;
                goto L_20A8820;
            }
            UnityEngine.UI.Image.set_sprite(this.PlanetImage, MEM64(MEM64(MEM64(x20 + 0xE0) + 0xF0) + 0x18)); // tail call
            return;
            L_20A880C:
            return;
            L_20A8820:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20A83B4 Offset: 0x20A83B4
        private void RefreshAsteroidImage()
        {
            if ((*(0x3B0B948) & 1) != 0) {
                x19 = this;
                goto L_20A8408;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<AsteroidCluster>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.First<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B948) = 1;
            L_20A8408:
            if (this.ShowImages == 0) goto L_20A849C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.sector;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_20A842C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.sector;
            x22 = &slot(typeof(UnityEngine.Object));
            L_20A842C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_20A849C;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.AsteroidIconImage;
                goto L_20A8454;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.AsteroidIconImage;
            L_20A8454:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_20A849C;
            if (this.ShowSectorTypeImages == 0) goto L_20A849C;
            if (this.sector == 0) {
                x0 = this.sector;
                goto L_20A85A8;
            }
            t3 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(this.sector, 0x200);
            if (t3 == 0) {
                x20 = t3;
                goto L_20A84C8;
            }
            x20 = t3;
            x21 = (MEM32(t3 + 0x20) > 0 ? 1 : 0);
            goto L_20A84CC;
            L_20A849C:
            if (this.AsteroidIconImage == 0) {
                x0 = this.AsteroidIconImage;
                goto L_20A85A8;
            }
            t4 = UnityEngine.Component.get_gameObject(this.AsteroidIconImage);
            if (t4 == 0) {
                x0 = t4;
                goto L_20A85A8;
            }
            UnityEngine.GameObject.SetActive(t4, 0); // tail call
            return;
            L_20A84C8:
            x21 = 0;
            L_20A84CC:
            if (this.AsteroidIconImage == 0) {
                x0 = this.AsteroidIconImage;
                goto L_20A85A8;
            }
            t5 = UnityEngine.Component.get_gameObject(this.AsteroidIconImage);
            if (t5 == 0) {
                x0 = t5;
                goto L_20A85A8;
            }
            UnityEngine.GameObject.SetActive(t5, x21);
            if (x21 == 0) goto L_20A8598;
            t6 = System.Linq.Enumerable.First<object>(x20);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t6;
                goto L_20A851C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t6;
            L_20A851C:
            t7 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t7 & 1) == 0) goto L_20A8598;
            if (x20 == 0) {
                x0 = t7;
                goto L_20A85A8;
            }
            t8 = UnityEngine.Component.GetComponent<object>(x20);
            if (t8 == 0) {
                x0 = t8;
                goto L_20A85A8;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(t8 + 0x20);
                goto L_20A8564;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(t8 + 0x20);
            L_20A8564:
            t9 = UnityEngine.Object.op_Implicit(x20);
            if ((t9 & 1) == 0) goto L_20A8598;
            if (x20 == 0) {
                x0 = t9;
                goto L_20A85A8;
            }
            if (this.AsteroidIconImage == 0) {
                x0 = this.AsteroidIconImage;
                goto L_20A85A8;
            }
            UnityEngine.UI.Image.set_sprite(this.AsteroidIconImage, MEM64(x20 + 0x28)); // tail call
            return;
            L_20A8598:
            return;
            L_20A85A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20A8A88 Offset: 0x20A8A88
        private void RefreshShipsInSectorImages()
        {
            if ((*(0x3B0B949) & 1) != 0) {
                x19 = this;
                goto L_20A8ABC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B949) = 1;
            L_20A8ABC:
            local_38 = 0;
            local_2c = 0;
            local_20 = 0;
            local_1c = 0;
            local_8 = 0;
            local_10 = 0;
            if (this.ShowImages == 0) {
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_20A8B74;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.sector;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_20A8AF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.sector;
            x22 = &slot(typeof(UnityEngine.Object));
            L_20A8AF4:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_20A8B74;
            t2 = Pixelfactor.IP.UI.SectorDisplayIcons.ContainsPlayerShipsAndOutputHighestCombatRatingShip(this.sector, (sp + 0x38), (sp + 0x2c));
            if ((t2 & 1) == 0) goto L_20A8B74;
            if (0 == 0) {
                x0 = 0;
                goto L_20A8DFC;
            }
            t3 = Pixelfactor.IP.Engine.UnitClass.GetThumbnailIconSprite(0);
            if (this.OwnedShipsImage == 0) {
                x0 = t3;
                goto L_20A8DFC;
            }
            UnityEngine.UI.Image.set_sprite(this.OwnedShipsImage, t3);
            if (this.OwnedShipsImage == 0) {
                x0 = this.OwnedShipsImage;
                goto L_20A8DFC;
            }
            t4 = UnityEngine.Component.get_gameObject(this.OwnedShipsImage);
            if (t4 == 0) {
                x0 = t4;
                goto L_20A8DFC;
            }
            UnityEngine.GameObject.SetActive(t4, 1);
            x20 = (0 != 0 ? 1 : 0);
            goto L_20A8B98;
            L_20A8B74:
            if (this.OwnedShipsImage == 0) {
                x0 = this.OwnedShipsImage;
                goto L_20A8DFC;
            }
            t5 = UnityEngine.Component.get_gameObject(this.OwnedShipsImage);
            if (t5 == 0) {
                x0 = t5;
                goto L_20A8DFC;
            }
            UnityEngine.GameObject.SetActive(t5, 0);
            x20 = 0;
            L_20A8B98:
            if (this.ShowImages == 0) goto L_20A8C38;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.sector;
                goto L_20A8BB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.sector;
            L_20A8BB4:
            t6 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t6 & 1) == 0) goto L_20A8C38;
            t7 = Pixelfactor.IP.UI.SectorDisplayIcons.ContainsPlayerStationsAndOutputHighestCombatRatingShip(this.sector, (sp + 0x20), (sp + 0x1c));
            if ((t7 & 1) == 0) goto L_20A8C38;
            if (0 == 0) {
                x0 = 0;
                goto L_20A8DFC;
            }
            t8 = Pixelfactor.IP.Engine.UnitClass.GetThumbnailIconSprite(0);
            if (this.OwnedStationsImage == 0) {
                x0 = t8;
                goto L_20A8DFC;
            }
            UnityEngine.UI.Image.set_sprite(this.OwnedStationsImage, t8);
            if (this.OwnedStationsImage == 0) {
                x0 = this.OwnedStationsImage;
                goto L_20A8DFC;
            }
            t9 = UnityEngine.Component.get_gameObject(this.OwnedStationsImage);
            if (t9 == 0) {
                x0 = t9;
                goto L_20A8DFC;
            }
            UnityEngine.GameObject.SetActive(t9, 1);
            x20 = (x20 | (0 != 0 ? 1 : 0));
            goto L_20A8C58;
            L_20A8C38:
            if (this.OwnedStationsImage == 0) {
                x0 = this.OwnedStationsImage;
                goto L_20A8DFC;
            }
            t10 = UnityEngine.Component.get_gameObject(this.OwnedStationsImage);
            if (t10 == 0) {
                x0 = t10;
                goto L_20A8DFC;
            }
            UnityEngine.GameObject.SetActive(t10, 0);
            L_20A8C58:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.UnitUnderAttackImage;
                goto L_20A8C6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.UnitUnderAttackImage;
            L_20A8C6C:
            t11 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t11 & 1) == 0) goto L_20A8CA0;
            if (this.UnitUnderAttackImage == 0) {
                x0 = this.UnitUnderAttackImage;
                goto L_20A8DFC;
            }
            t12 = UnityEngine.Component.get_gameObject(this.UnitUnderAttackImage);
            if (t12 == 0) {
                x0 = t12;
                goto L_20A8DFC;
            }
            UnityEngine.GameObject.SetActive(t12, x20);
            L_20A8CA0:
            if (this.ShowImages == 0) goto L_20A8D24;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.sector;
                goto L_20A8CBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.sector;
            L_20A8CBC:
            t13 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t13 & 1) == 0) goto L_20A8D24;
            t14 = Pixelfactor.IP.UI.SectorDisplayIcons.ContainsDiscoveredShipsHostileToPlayer(this.sector, (sp + 0x10));
            if ((t14 & 1) == 0) goto L_20A8D24;
            if (0 == 0) {
                x0 = 0;
                goto L_20A8DFC;
            }
            t15 = Pixelfactor.IP.Engine.UnitClass.GetThumbnailIconSprite(0);
            if (this.HostileShipsImage == 0) {
                x0 = t15;
                goto L_20A8DFC;
            }
            UnityEngine.UI.Image.set_sprite(this.HostileShipsImage, t15);
            if (this.HostileShipsImage == 0) {
                x0 = this.HostileShipsImage;
                goto L_20A8DFC;
            }
            t16 = UnityEngine.Component.get_gameObject(this.HostileShipsImage);
            if (t16 == 0) {
                x0 = t16;
                goto L_20A8DFC;
            }
            x0 = t16;
            x1 = 1;
            goto L_20A8D3C;
            L_20A8D24:
            if (this.HostileShipsImage == 0) {
                x0 = this.HostileShipsImage;
                goto L_20A8DFC;
            }
            t17 = UnityEngine.Component.get_gameObject(this.HostileShipsImage);
            if (t17 == 0) {
                x0 = t17;
                goto L_20A8DFC;
            }
            x0 = t17;
            x1 = 0;
            L_20A8D3C:
            UnityEngine.GameObject.SetActive(x0, x1);
            if (this.ShowImages == 0) goto L_20A8DC8;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.sector;
                goto L_20A8D60;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.sector;
            L_20A8D60:
            t18 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t18 & 1) == 0) goto L_20A8DC8;
            t19 = Pixelfactor.IP.UI.SectorDisplayIcons.ContainsDiscoveredStationsHostileToPlayer(this.sector, (sp + 8));
            if ((t19 & 1) == 0) goto L_20A8DC8;
            if (0 == 0) {
                x0 = 0;
                goto L_20A8DFC;
            }
            t20 = Pixelfactor.IP.Engine.UnitClass.GetThumbnailIconSprite(0);
            if (this.HostilesStationsImage == 0) {
                x0 = t20;
                goto L_20A8DFC;
            }
            UnityEngine.UI.Image.set_sprite(this.HostilesStationsImage, t20);
            if (this.HostilesStationsImage == 0) {
                x0 = this.HostilesStationsImage;
                goto L_20A8DFC;
            }
            t21 = UnityEngine.Component.get_gameObject(this.HostilesStationsImage);
            if (t21 == 0) {
                x0 = t21;
                goto L_20A8DFC;
            }
            x0 = t21;
            x1 = 1;
            goto L_20A8DE0;
            L_20A8DC8:
            if (this.HostilesStationsImage == 0) {
                x0 = this.HostilesStationsImage;
                goto L_20A8DFC;
            }
            t22 = UnityEngine.Component.get_gameObject(this.HostilesStationsImage);
            if (t22 == 0) {
                x0 = t22;
                goto L_20A8DFC;
            }
            x0 = t22;
            x1 = 0;
            L_20A8DE0:
            UnityEngine.GameObject.SetActive(x0, x1);
            return;
            L_20A8DFC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20A99CC Offset: 0x20A99CC
        public static bool ContainsDiscoveredStationsHostileToPlayer(Sector sector, out UnitClass unitClass)
        {
            if ((*(0x3B0B94A) & 1) != 0) {
                x19 = unitClass;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x22 = sector;
                goto L_20A9A54;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B94A) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20A9A54:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            MEM64(unitClass) = 0;
            IL2CPP_WRITE_BARRIER(unitClass, 0);
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_20A9A7C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_20A9A7C:
            if (*(0x3B067FB) != 0) {
                x26 = 0x3b06000;
                goto L_20A9A9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x26 = 0x3b06000;
            L_20A9A9C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20A9AB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20A9AB0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20A9CE4;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = t1;
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_20A9AE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = t1;
            x24 = &slot(typeof(UnityEngine.Object));
            L_20A9AE4:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_20A9C98;
            if (x21 == 0) {
                x0 = t2;
                goto L_20A9CE4;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x23 = MEM64(x21 + 0xA0);
                goto L_20A9B10;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x23 = MEM64(x21 + 0xA0);
            L_20A9B10:
            t3 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t3 & 1) == 0) goto L_20A9C98;
            if (MEM64(x21 + 0xA0) == 0) {
                x0 = MEM64(x21 + 0xA0);
                goto L_20A9CE4;
            }
            t4 = Pixelfactor.IP.Engine.Factions.FactionIntel.SectorHasRecentHostileStations(MEM64(x21 + 0xA0), sector);
            if ((t4 & 1) == 0) goto L_20A9C84;
            if (sector == 0) {
                x0 = t4;
                goto L_20A9CE4;
            }
            t5 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(sector, 2);
            if (t5 == 0) goto L_20A9C98;
            t6 = System.Collections.Generic.HashSet<object>.GetEnumerator(t5);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t6;
            x25 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            x27 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            x28 = 1;
            L_20A9B8C:
            t7 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_20A9C8C;
            }
            if (sector == 0) {
                x0 = t7;
                goto L_20A9CE0;
            }
            if (MEM8(sector + 0x30) == 0) {
                x0 = t7;
                goto L_20A9B8C;
            }
            if (MEM64(x21 + 0xA0) == 0) {
                x0 = MEM64(x21 + 0xA0);
                goto L_20A9CE8;
            }
            t8 = Pixelfactor.IP.Engine.Factions.FactionIntel.IsUnitDiscovered(MEM64(x21 + 0xA0), sector, 0);
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_20A9B8C;
            }
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_20A9BD8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_20A9BD8:
            if (MEM8(x26 + 0x7FB) != 0) goto L_20A9BEC;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x26 + 0x7FB) = x28;
            L_20A9BEC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20A9C00;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20A9C00:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20A9CEC;
            }
            t9 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            t10 = Pixelfactor.IP.Engine.Unit.IsHostileToOrAlwaysHostileToTwoWay(sector, t9);
            if ((t10 & 1) == 0) {
                x0 = t10;
                goto L_20A9B8C;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x23 = MEM64(unitClass);
                goto L_20A9C3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x23 = MEM64(unitClass);
            L_20A9C3C:
            t11 = UnityEngine.Object.op_Equality(x23, 0);
            if ((t11 & 1) != 0) {
                x8 = MEM64(sector + 0xE0);
                goto L_20A9C70;
            }
            if (MEM64(sector + 0xE0) == 0) {
                x0 = t11;
                goto L_20A9CF0;
            }
            if (MEM64(unitClass) == 0) {
                x0 = t11;
                goto L_20A9CF4;
            }
            if (MEM32(MEM64(sector + 0xE0) + 0xC0) <= MEM32(MEM64(unitClass) + 0xC0)) {
                x0 = t11;
                goto L_20A9B8C;
            }
            x8 = MEM64(sector + 0xE0);
            L_20A9C70:
            MEM64(unitClass) = x8;
            IL2CPP_WRITE_BARRIER(unitClass, x8);
            goto L_20A9B8C;
            L_20A9C84:
            x0 = 0;
            goto L_20A9CBC;
            L_20A9C8C:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            L_20A9C98:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x19 = MEM64(unitClass);
                goto L_20A9CAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x19 = MEM64(unitClass);
            L_20A9CAC:
            t12 = UnityEngine.Object.op_Inequality(x19, 0);
            x0 = t12;
            L_20A9CBC:
            return (x0 & 1);
            L_20A9CE0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20A9CE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20A9CE8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20A9CEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20A9CF0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20A9CF4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20A9D2C;
            L_20A9D2C:
            if (x1 != 1) {
                x20 = x0;
                goto L_20A9D60;
            }
            t13 = __cxa_begin_catch(x0);
            t14 = __cxa_end_catch(t13);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t13) == 0) goto L_20A9C98;
            il2cpp_helper_0xAF5570(MEM64(t13));
            x20 = x0;
            L_20A9D60:
            x21 = 0;
            goto L_20A9D6C;
            L_20A9D6C:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_20A9D84;
            _Unwind_Resume(x20);
            L_20A9D84:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20A9520 Offset: 0x20A9520
        public static bool ContainsDiscoveredShipsHostileToPlayer(Sector sector, out UnitClass unitClass)
        {
            if ((*(0x3B0B94B) & 1) != 0) {
                x19 = unitClass;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x22 = sector;
                goto L_20A95C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B94B) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20A95C4:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            MEM64(unitClass) = 0;
            IL2CPP_WRITE_BARRIER(unitClass, 0);
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_20A95EC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_20A95EC:
            if (*(0x3B067FB) != 0) {
                x26 = 0x3b06000;
                goto L_20A960C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x26 = 0x3b06000;
            L_20A960C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20A9620;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20A9620:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20A9918;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = t1;
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_20A9654;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = t1;
            x24 = &slot(typeof(UnityEngine.Object));
            L_20A9654:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_20A98C8;
            if (x21 == 0) {
                x0 = t2;
                goto L_20A9918;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x23 = MEM64(x21 + 0xA0);
                goto L_20A9680;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x23 = MEM64(x21 + 0xA0);
            L_20A9680:
            t3 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t3 & 1) == 0) goto L_20A98C8;
            if (MEM64(x21 + 0xA0) == 0) {
                x0 = MEM64(x21 + 0xA0);
                goto L_20A9918;
            }
            t4 = Pixelfactor.IP.Engine.Factions.FactionIntel.SectorHasRecentHostileShips(MEM64(x21 + 0xA0), sector, 0);
            if ((t4 & 1) == 0) goto L_20A98B4;
            if (sector == 0) {
                x0 = t4;
                goto L_20A9918;
            }
            t5 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(sector, 1);
            t6 = Pixelfactor.IP.Engine.Sector.get_IsActive(sector);
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x22 = t6;
                x23 = t5;
                x25 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_20A96F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x22 = t6;
            x23 = t5;
            x25 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_20A96F8:
            if (*(0x3B07B16) != 0) goto L_20A9718;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_20A9718:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_20A972C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_20A972C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20A9918;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_20A9918;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x120) == 0) goto L_20A9918;
            if (x23 == 0) goto L_20A98C8;
            t7 = System.Collections.Generic.HashSet<object>.GetEnumerator(x23);
            local_20 = local_8;
            local_30 = local_18;
            f8 = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x120)[((x22 & 1) != 0 ? 0x24 : 0x18)]);
            x0 = t7;
            x25 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            x27 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            x28 = &slot(methodof(System.Nullable<float>..ctor()));
            L_20A97A4:
            t8 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_20A98BC;
            }
            if (x22 == 0) {
                x0 = t8;
                goto L_20A9914;
            }
            if (MEM8(x22 + 0x30) == 0) {
                x0 = t8;
                goto L_20A97A4;
            }
            local_8 = 0;
            System.Nullable<float>.ctor((sp + 8), MEM64(x28));
            if (MEM64(x21 + 0xA0) == 0) goto L_20A991C;
            t9 = Pixelfactor.IP.Engine.Factions.FactionIntel.IsUnitDiscovered(MEM64(x21 + 0xA0), x22, 0);
            if ((t9 & 1) == 0) {
                x0 = t9;
                goto L_20A97A4;
            }
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_20A9808;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_20A9808:
            if (MEM8(x26 + 0x7FB) != 0) goto L_20A981C;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x26 + 0x7FB) = x29;
            L_20A981C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20A9830;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20A9830:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20A9920;
            }
            t10 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            t11 = Pixelfactor.IP.Engine.Unit.IsHostileToOrAlwaysHostileToTwoWay(x22, t10);
            if ((t11 & 1) == 0) {
                x0 = t11;
                goto L_20A97A4;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x23 = MEM64(unitClass);
                goto L_20A986C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x23 = MEM64(unitClass);
            L_20A986C:
            t12 = UnityEngine.Object.op_Equality(x23, 0);
            if ((t12 & 1) != 0) {
                x8 = MEM64(x22 + 0xE0);
                goto L_20A98A0;
            }
            if (MEM64(x22 + 0xE0) == 0) {
                x0 = t12;
                goto L_20A9924;
            }
            if (MEM64(unitClass) == 0) {
                x0 = t12;
                goto L_20A9928;
            }
            if (MEM32(MEM64(x22 + 0xE0) + 0x54) <= MEM32(MEM64(unitClass) + 0x54)) {
                x0 = t12;
                goto L_20A97A4;
            }
            x8 = MEM64(x22 + 0xE0);
            L_20A98A0:
            MEM64(unitClass) = x8;
            IL2CPP_WRITE_BARRIER(unitClass, x8);
            goto L_20A97A4;
            L_20A98B4:
            x0 = 0;
            goto L_20A98EC;
            L_20A98BC:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            L_20A98C8:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x19 = MEM64(unitClass);
                goto L_20A98DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x19 = MEM64(unitClass);
            L_20A98DC:
            t13 = UnityEngine.Object.op_Inequality(x19, 0);
            x0 = t13;
            L_20A98EC:
            return (x0 & 1);
            L_20A9914:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20A9918:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20A991C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20A9920:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20A9924:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20A9928:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20A9964;
            L_20A9964:
            if (x1 != 1) {
                x20 = x0;
                goto L_20A999C;
            }
            t14 = __cxa_begin_catch(x0);
            t15 = __cxa_end_catch(t14);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t14) == 0) goto L_20A98C8;
            il2cpp_helper_0xAF5570(MEM64(t14));
            x20 = x0;
            L_20A999C:
            x21 = 0;
            goto L_20A99A8;
            L_20A99A8:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_20A99C0;
            _Unwind_Resume(x20);
            L_20A99C0:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20A9190 Offset: 0x20A9190
        public static bool ContainsPlayerStationsAndOutputHighestCombatRatingShip(Sector sector, out UnitClass unitClass, out bool isPlayerStationUnderAttack)
        {
            if ((*(0x3B0B94C) & 1) != 0) {
                x19 = unitClass;
                x2 = isPlayerStationUnderAttack;
                x20 = isPlayerStationUnderAttack;
                x21 = sector;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20A9220;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B94C) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20A9220:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            MEM64(unitClass) = 0;
            IL2CPP_WRITE_BARRIER(unitClass, 0);
            MEM8(isPlayerStationUnderAttack) = 0;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_20A924C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_20A924C:
            if (*(0x3B067FB) != 0) goto L_20A926C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20A926C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_20A9280;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_20A9280:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20A9484;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (sector == 0) {
                x0 = t1;
                goto L_20A9484;
            }
            if (MEM64(sector + 0x90) == 0) {
                x0 = MEM64(sector + 0x90);
                goto L_20A9484;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(sector + 0x90));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = t1;
                x23 = t2;
                x25 = &slot(typeof(UnityEngine.Object));
                goto L_20A92CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = t1;
            x23 = t2;
            x25 = &slot(typeof(UnityEngine.Object));
            L_20A92CC:
            t3 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t3 & 1) == 0) goto L_20A9434;
            if (MEM64(sector + 0x90) == 0) {
                x0 = MEM64(sector + 0x90);
                goto L_20A9484;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(sector + 0x90));
            if (t4 == 0) {
                x0 = t4;
                goto L_20A9484;
            }
            t5 = Pixelfactor.IP.Engine.Factions.Faction.GetUnitsByType(t4, 2);
            if (t5 == 0) goto L_20A9434;
            t6 = System.Collections.Generic.List<object>.GetEnumerator(t5);
            local_20 = local_8;
            local_30 = local_18;
            f8 = ?;
            x0 = t6;
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            x27 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            x28 = 1;
            L_20A9340:
            t7 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_20A9428;
            }
            if (x23 == 0) {
                x0 = t7;
                goto L_20A9480;
            }
            if (MEM8(x23 + 0x30) == 0) {
                x0 = t7;
                goto L_20A9340;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x24 = MEM64(x23 + 0x20);
                goto L_20A9374;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x24 = MEM64(x23 + 0x20);
            L_20A9374:
            t8 = UnityEngine.Object.op_Equality(x24, sector);
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_20A9340;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_20A9398;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_20A9398:
            t9 = UnityEngine.Object.op_Inequality(x23, x22);
            if ((t9 & 1) == 0) {
                x0 = t9;
                goto L_20A9340;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x24 = MEM64(unitClass);
                goto L_20A93C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x24 = MEM64(unitClass);
            L_20A93C0:
            t10 = UnityEngine.Object.op_Equality(x24, 0);
            if ((t10 & 1) != 0) {
                x8 = MEM64(x23 + 0xE0);
                goto L_20A93F4;
            }
            if (MEM64(x23 + 0xE0) == 0) {
                x0 = t10;
                goto L_20A948C;
            }
            if (MEM64(unitClass) == 0) {
                x0 = t10;
                goto L_20A9488;
            }
            if (MEM32(MEM64(x23 + 0xE0) + 0xC0) <= MEM32(MEM64(unitClass) + 0xC0)) {
                x0 = t10;
                goto L_20A9404;
            }
            x8 = MEM64(x23 + 0xE0);
            L_20A93F4:
            MEM64(unitClass) = x8;
            IL2CPP_WRITE_BARRIER(unitClass, x8);
            L_20A9404:
            if (MEM8(isPlayerStationUnderAttack) != 0) goto L_20A9340;
            t11 = Pixelfactor.IP.Engine.Unit.IsUnderAttack(x23, 0);
            if ((t11 & 1) == 0) {
                x0 = t11;
                goto L_20A9340;
            }
            MEM8(isPlayerStationUnderAttack) = x28;
            x0 = t11;
            goto L_20A9340;
            L_20A9428:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_20A9434:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x19 = MEM64(unitClass);
                goto L_20A9448;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x19 = MEM64(unitClass);
            L_20A9448:
            t12 = UnityEngine.Object.op_Inequality(x19, 0);
            return (t12 & 1);
            L_20A9480:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20A9484:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20A9488:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20A948C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20A94BC;
            L_20A94BC:
            if (x1 != 1) {
                x20 = x0;
                goto L_20A94F0;
            }
            t13 = __cxa_begin_catch(x0);
            t14 = __cxa_end_catch(t13);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t13) == 0) goto L_20A9434;
            il2cpp_helper_0xAF5570(MEM64(t13));
            x20 = x0;
            L_20A94F0:
            x21 = 0;
            goto L_20A94FC;
            L_20A94FC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_20A9514;
            _Unwind_Resume(x20);
            L_20A9514:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20A8E00 Offset: 0x20A8E00
        public static bool ContainsPlayerShipsAndOutputHighestCombatRatingShip(Sector sector, out UnitClass unitClass, out bool isPlayerShipUnderAttack)
        {
            if ((*(0x3B0B94D) & 1) != 0) {
                x19 = unitClass;
                x2 = isPlayerShipUnderAttack;
                x20 = isPlayerShipUnderAttack;
                x21 = sector;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20A8E90;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B94D) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20A8E90:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            MEM64(unitClass) = 0;
            IL2CPP_WRITE_BARRIER(unitClass, 0);
            MEM8(isPlayerShipUnderAttack) = 0;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_20A8EBC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_20A8EBC:
            if (*(0x3B067FB) != 0) goto L_20A8EDC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20A8EDC:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_20A8EF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_20A8EF0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20A90F4;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (sector == 0) {
                x0 = t1;
                goto L_20A90F4;
            }
            if (MEM64(sector + 0x90) == 0) {
                x0 = MEM64(sector + 0x90);
                goto L_20A90F4;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(sector + 0x90));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = t1;
                x23 = t2;
                x25 = &slot(typeof(UnityEngine.Object));
                goto L_20A8F3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = t1;
            x23 = t2;
            x25 = &slot(typeof(UnityEngine.Object));
            L_20A8F3C:
            t3 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t3 & 1) == 0) goto L_20A90A4;
            if (MEM64(sector + 0x90) == 0) {
                x0 = MEM64(sector + 0x90);
                goto L_20A90F4;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(sector + 0x90));
            if (t4 == 0) {
                x0 = t4;
                goto L_20A90F4;
            }
            t5 = Pixelfactor.IP.Engine.Factions.Faction.GetUnitsByType(t4, 1);
            if (t5 == 0) goto L_20A90A4;
            t6 = System.Collections.Generic.List<object>.GetEnumerator(t5);
            local_20 = local_8;
            local_30 = local_18;
            f8 = ?;
            x0 = t6;
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            x27 = 1;
            x28 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            L_20A8FB0:
            t7 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_20A9098;
            }
            if (x23 == 0) {
                x0 = t7;
                goto L_20A90F0;
            }
            if (MEM8(x23 + 0x30) == 0) {
                x0 = t7;
                goto L_20A8FB0;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x24 = MEM64(x23 + 0x20);
                goto L_20A8FE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x24 = MEM64(x23 + 0x20);
            L_20A8FE4:
            t8 = UnityEngine.Object.op_Equality(x24, sector);
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_20A8FB0;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_20A9008;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_20A9008:
            t9 = UnityEngine.Object.op_Inequality(x23, x22);
            if ((t9 & 1) == 0) {
                x0 = t9;
                goto L_20A8FB0;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x24 = MEM64(unitClass);
                goto L_20A9030;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x24 = MEM64(unitClass);
            L_20A9030:
            t10 = UnityEngine.Object.op_Equality(x24, 0);
            if ((t10 & 1) != 0) {
                x8 = MEM64(x23 + 0xE0);
                goto L_20A9064;
            }
            if (MEM64(x23 + 0xE0) == 0) {
                x0 = t10;
                goto L_20A90FC;
            }
            if (MEM64(unitClass) == 0) {
                x0 = t10;
                goto L_20A90F8;
            }
            if (MEM32(MEM64(x23 + 0xE0) + 0x54) <= MEM32(MEM64(unitClass) + 0x54)) {
                x0 = t10;
                goto L_20A9074;
            }
            x8 = MEM64(x23 + 0xE0);
            L_20A9064:
            MEM64(unitClass) = x8;
            IL2CPP_WRITE_BARRIER(unitClass, x8);
            L_20A9074:
            if (MEM8(isPlayerShipUnderAttack) != 0) goto L_20A8FB0;
            t11 = Pixelfactor.IP.Engine.Unit.IsUnderAttack(x23, 0);
            if ((t11 & 1) == 0) {
                x0 = t11;
                goto L_20A8FB0;
            }
            MEM8(isPlayerShipUnderAttack) = x27;
            x0 = t11;
            goto L_20A8FB0;
            L_20A9098:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_20A90A4:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x19 = MEM64(unitClass);
                goto L_20A90B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x19 = MEM64(unitClass);
            L_20A90B8:
            t12 = UnityEngine.Object.op_Inequality(x19, 0);
            return (t12 & 1);
            L_20A90F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20A90F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20A90F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20A90FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20A912C;
            L_20A912C:
            if (x1 != 1) {
                x20 = x0;
                goto L_20A9160;
            }
            t13 = __cxa_begin_catch(x0);
            t14 = __cxa_end_catch(t13);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t13) == 0) goto L_20A90A4;
            il2cpp_helper_0xAF5570(MEM64(t13));
            x20 = x0;
            L_20A9160:
            x21 = 0;
            goto L_20A916C;
            L_20A916C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_20A9184;
            _Unwind_Resume(x20);
            L_20A9184:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20A9D90 Offset: 0x20A9D90
        public Sector get_Sector()
        {
            return this.sector;
        }

        // RVA: 0x20A9D98 Offset: 0x20A9D98
        public void set_Sector(Sector value)
        {
            this.sector = value;
            IL2CPP_WRITE_BARRIER((this + 0x58), value); // tail call
            return;
        }

        // RVA: 0x20A9DA0 Offset: 0x20A9DA0
        public void .ctor()
        {
            this.ShowSectorTypeImages = 0x101;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
