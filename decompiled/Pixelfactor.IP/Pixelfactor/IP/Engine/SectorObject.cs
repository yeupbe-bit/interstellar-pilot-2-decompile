// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1136
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class SectorObject : MonoBehaviour
    {
        // ---- Fields ----
        private bool isInActiveSector; // 0x18
        private Sector sector; // 0x20

        // ---- Methods ----

        // RVA: 0x1F2D8B4 Offset: 0x1F2D8B4
        public Sector get_Sector()
        {
            return this.sector;
        }

        // RVA: 0x1F2D8BC Offset: 0x1F2D8BC
        public void set_Sector(Sector value)
        {
        }

        // RVA: 0x1F2D99C Offset: 0x1F2D99C
        public void SetSectorAndLocation(Sector newSector, Vector3 localPosition, Quaternion localRotation, bool updateGameObjectParent)
        {
            if ((*(0x3B0AC24) & 1) != 0) {
                f10 = f4;
                f11 = f3;
                f12 = f2;
                f13 = f1;
                f14 = f0;
                f8 = f6;
                f9 = f5;
                x1 = newSector;
                x19 = this;
                x2 = localPosition;
                x21 = localPosition;
                x22 = newSector;
                x24 = &slot(typeof(UnityEngine.Object));
                x3 = localRotation;
                x4 = updateGameObjectParent;
                goto L_1F2DA0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AC24) = 1;
            f10 = f4;
            f11 = f3;
            f12 = f2;
            f13 = f1;
            f14 = f0;
            f8 = f6;
            f9 = f5;
            x24 = &slot(typeof(UnityEngine.Object));
            L_1F2DA0C:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = this.sector;
                x23 = (this + 0x20);
                goto L_1F2DA24;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = this.sector;
            x23 = (this + 0x20);
            L_1F2DA24:
            t1 = UnityEngine.Object.op_Inequality(x20, newSector);
            if ((t1 & 1) == 0) goto L_1F2DAE8;
            MEM64(x23) = newSector;
            IL2CPP_WRITE_BARRIER(x23, newSector);
            if ((localPosition & 1) == 0) {
                x20 = MEM64(x23);
                goto L_1F2DA60;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this) + 0x1A8))(this, MEM64(MEM64(this) + 0x1B0), x2, x3, x4, x5, x6, x7);
            x20 = MEM64(x23);
            L_1F2DA60:
            t3 = UnityEngine.Component.get_transform(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F2DB0C;
            }
            UnityEngine.Transform.set_localPosition(t3, 0);
            t4 = UnityEngine.Component.get_transform(this);
            if (t4 == 0) {
                x0 = t4;
                goto L_1F2DB0C;
            }
            UnityEngine.Transform.set_localRotation(t4, 0);
            Pixelfactor.IP.Engine.SectorObject.RefreshIsInActiveSector(this);
            goto MEM64(MEM64(this) + 0x198); // indirect jump / switch
            L_1F2DAE8:
            return;
            L_1F2DB0C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F2D8C4 Offset: 0x1F2D8C4
        public void SetSector(Sector value, bool updateGameObjectParent)
        {
            if ((*(0x3B0AC25) & 1) != 0) {
                x1 = value;
                x19 = this;
                x2 = updateGameObjectParent;
                x20 = updateGameObjectParent;
                x21 = value;
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_1F2D908;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AC25) = 1;
            x24 = &slot(typeof(UnityEngine.Object));
            L_1F2D908:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = (this + 0x20);
                x23 = this.sector;
                goto L_1F2D920;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = (this + 0x20);
            x23 = this.sector;
            L_1F2D920:
            t1 = UnityEngine.Object.op_Inequality(x23, value);
            if ((t1 & 1) == 0) goto L_1F2D988;
            this.sector = value;
            IL2CPP_WRITE_BARRIER(x22, value);
            Pixelfactor.IP.Engine.SectorObject.RefreshIsInActiveSector(this);
            if ((updateGameObjectParent & 1) == 0) {
                x23 = this.sector;
                goto L_1F2D964;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this) + 0x1A8))(this, MEM64(MEM64(this) + 0x1B0), x2, x3, x4, x5, x6, x7);
            x23 = this.sector;
            L_1F2D964:
            goto MEM64(MEM64(this) + 0x198); // indirect jump / switch
            L_1F2D988:
            return;
        }

        // RVA: 0x1F2DB10 Offset: 0x1F2DB10
        public virtual bool get_IsStatic()
        {
            return 0;
        }

        // RVA: 0x1F2DB18 Offset: 0x1F2DB18
        public virtual float GetSpeed()
        {
            return this;
        }

        // RVA: 0x1F2DB20 Offset: 0x1F2DB20
        protected virtual void OnSectorChanged(Sector oldSector)
        {
            return;
        }

        // RVA: 0x1F2DB24 Offset: 0x1F2DB24
        protected virtual void OnUpdateParent()
        {
            if ((*(0x3B0AC26) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F2DB58;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AC26) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F2DB58:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F2DB68;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F2DB68:
            t1 = UnityEngine.Object.op_Inequality(this, 0);
            if ((t1 & 1) == 0) goto L_1F2DBD4;
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.sector;
                goto L_1F2DB90;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.sector;
            L_1F2DB90:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            t3 = UnityEngine.Component.get_transform(this);
            if ((t2 & 1) == 0) {
                x0 = t3;
                x20 = t3;
                goto L_1F2DBE0;
            }
            if (this.sector == 0) {
                x0 = this.sector;
                goto L_1F2DC00;
            }
            t4 = UnityEngine.Component.get_transform(this.sector);
            if (t3 == 0) {
                x0 = t4;
                goto L_1F2DC00;
            }
            x20 = t3;
            goto L_1F2DBE8;
            L_1F2DBD4:
            return;
            L_1F2DBE0:
            if (x20 == 0) goto L_1F2DC00;
            L_1F2DBE8:
            UnityEngine.Transform.SetParent(x20, 0, 1); // tail call
            return;
            L_1F2DC00:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F2DC04 Offset: 0x1F2DC04
        public bool get_IsInActiveSector()
        {
            return this.isInActiveSector;
        }

        // RVA: 0x1F2DC0C Offset: 0x1F2DC0C
        private void set_IsInActiveSector(bool value)
        {
            this.isInActiveSector = (value & 1);
            return;
        }

        // RVA: 0x1F25B34 Offset: 0x1F25B34
        public void RefreshIsInActiveSector()
        {
            if ((*(0x3B0AC27) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F25B78;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AC27) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F25B78:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.sector;
                goto L_1F25B8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.sector;
            L_1F25B8C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F25C28;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = this.sector;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F25BBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = this.sector;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F25BBC:
            if (*(0x3B067FB) != 0) goto L_1F25BDC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F25BDC:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1F25BF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1F25BF0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F25C40;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
                goto L_1F25C10;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
            L_1F25C10:
            t2 = UnityEngine.Object.op_Equality(x20, x21);
            x8 = (t2 & 1);
            goto L_1F25C2C;
            L_1F25C28:
            x8 = 0;
            L_1F25C2C:
            this.isInActiveSector = x8;
            return;
            L_1F25C40:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F2DC18 Offset: 0x1F2DC18
        public virtual Vector3 get_SectorPosition()
        {
            t1 = UnityEngine.Component.get_transform(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F2DC34;
            }
            return UnityEngine.Transform.get_localPosition(t1); // tail call
            L_1F2DC34:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F2DC38 Offset: 0x1F2DC38
        public virtual bool get_IsValid()
        {
            if ((*(0x3B0AC28) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F2DC6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AC28) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F2DC6C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = this.sector;
                goto L_1F2DC80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = this.sector;
            L_1F2DC80:
            return UnityEngine.Object.op_Inequality(x19, 0); // tail call
        }

        // RVA: 0x1F2DC98 Offset: 0x1F2DC98
        public virtual bool get_ShouldZeroPositionY()
        {
            return 0;
        }

        // RVA: 0x1F2DCA0 Offset: 0x1F2DCA0
        public void ZeroPositionY()
        {
            t1 = UnityEngine.Component.get_transform(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F2DCF4;
            }
            UnityEngine.Transform.get_localPosition(t1);
            t2 = UnityEngine.Component.get_transform(this);
            if (t2 == 0) {
                x0 = t2;
                goto L_1F2DCF4;
            }
            UnityEngine.Transform.set_localPosition(t2, 0); // tail call
            return;
            L_1F2DCF4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F2DCF8 Offset: 0x1F2DCF8
        public virtual float get_ObjectRadius()
        {
            return this;
        }

        // RVA: 0x1F2DD00 Offset: 0x1F2DD00
        public virtual bool ShouldTreatAtStatic()
        {
            goto MEM64(MEM64(this) + 0x178); // indirect jump / switch
        }

        // RVA: 0x1F2DD0C Offset: 0x1F2DD0C
        public virtual Vector3 get_Velocity()
        {
            if (*(0x3B0666F) != 0) {
                x0 = this;
                goto L_1F2DD30;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            L_1F2DD30:
            return x0;
        }

        // RVA: 0x1F2DD50 Offset: 0x1F2DD50
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
