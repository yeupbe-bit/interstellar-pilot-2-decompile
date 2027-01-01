// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.WorldObjectTemplates
// TypeDefIndex: 1510
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.WorldObjectTemplates
{
    public class WorldObjectTemplateSeederSectorParams : MonoBehaviour
    {
        // ---- Fields ----
        public float MinDistanceMultiplier; // 0x18
        public float MaxDistanceMultiplier; // 0x1C
        public WorldObjectTemplateSeederSectorParams_PositionType DistanceType; // 0x20
        public float MinSectorSecurity; // 0x24
        public float MaxSectorSecurity; // 0x28
        public SecurityTypePreference SecurityTypePreference; // 0x2C
        public float SecurityTypePreferenceMultiplier; // 0x30
        public float BorderSectorPreference; // 0x34
        public const int MaxSectorPositionFindIterations = 8;
        public float RequiredDeploymentRadius; // 0x38

        // ---- Methods ----

        // RVA: 0x2004BE0 Offset: 0x2004BE0
        internal bool GetSectorAndPosition(float templateRadius, out Sector sector, out Vector3 sectorPosition)
        {
            if ((*(0x3B0B41D) & 1) != 0) {
                f8 = f0;
                x19 = sector;
                x2 = sector;
                x20 = templateRadius;
                x21 = this;
                x3 = sectorPosition;
                goto L_2004C3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B41D) = 1;
            f8 = f0;
            L_2004C3C:
            local_0 = 0;
            local_8 = 0;
            MEM64(templateRadius) = 0;
            IL2CPP_WRITE_BARRIER(templateRadius, 0);
            if (*(0x3B0666F) != 0) {
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_2004C78;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_2004C78:
            MEM64(sector) = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            MEM32(sector + 0x8) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            t1 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.WorldObjectTemplates.WorldObjectTemplateSeederSectorParams.GetSector(this);
            MEM64(templateRadius) = t1;
            IL2CPP_WRITE_BARRIER(templateRadius, t1);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x22 = MEM64(templateRadius);
                goto L_2004CC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x22 = MEM64(templateRadius);
            L_2004CC4:
            t2 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t2 & 1) == 0) goto L_2004D18;
            t3 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.WorldObjectTemplates.WorldObjectTemplateSeederSectorParams.GetSectorPositionOrNull(this, MEM64(templateRadius), x2);
            local_0 = t3;
            local_8 = x1;
            if ((t3 & 0xff) == 0) goto L_2004D18;
            System.Nullable<Vector3>.get_Value(sp);
            MEM64(sector) = f0;
            MEM64(sector + 0x8) = f1;
            MEM32(sector + 0x8) = f2;
            x0 = 1;
            goto L_2004D1C;
            L_2004D18:
            x0 = 0;
            L_2004D1C:
            return x0;
        }

        // RVA: 0x2004F98 Offset: 0x2004F98
        private Nullable<Vector3> GetSectorPositionOrNull(float templateRadius, Sector sector)
        {
            if ((*(0x3B0B41E) & 1) != 0) {
                f8 = f0;
                x19 = templateRadius;
                x2 = sector;
                x20 = this;
                goto L_200501C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
            *(0x3B0B41E) = 1;
            f8 = f0;
            L_200501C:
            local_0 = 0;
            local_8 = 0;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            x23 = &slot(methodof(System.Nullable<Vector3>..ctor()));
            x24 = &slot(methodof(System.Nullable<Vector3>.get_Value()));
            x25 = &slot(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
            x26 = 8;
            x27 = 0x3b07000;
            x28 = 1;
            L_200504C:
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.WorldObjectTemplates.WorldObjectTemplateSeederSectorParams.GetSectorPositionFromParams(this, templateRadius);
            if ((this.RequiredDeploymentRadius > f8 ? this.RequiredDeploymentRadius : f8) <= 0) goto L_2005100;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                f10 = f1;
                f11 = (this.RequiredDeploymentRadius > f8 ? this.RequiredDeploymentRadius : f8);
                f12 = f2;
                f9 = f0;
                goto L_2005088;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            f10 = f1;
            f11 = (this.RequiredDeploymentRadius > f8 ? this.RequiredDeploymentRadius : f8);
            f12 = f2;
            f9 = f0;
            L_2005088:
            if (MEM8(x27 + 0xB16) != 0) goto L_200509C;
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x27 + 0xB16) = x28;
            L_200509C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_20050B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_20050B0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_200515C;
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x22 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2C4);
                goto L_20050D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x22 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2C4);
            L_20050D0:
            t1 = Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder.FindSectorPositionOrNull(templateRadius, x22, 4, 0, x4);
            local_0 = t1;
            local_8 = x1;
            if ((t1 & 0xff) != 0) goto L_2005110;
            L_2005100:
            if ((t1 & 0xff) != 0) {
                x26 = (x26 - 1);
                goto L_200504C;
            }
            local_10 = 0;
            local_18 = 0;
            goto L_200512C;
            L_2005110:
            t2 = System.Nullable<Vector3>.get_Value(sp);
            local_10 = 0;
            local_18 = 0;
            System.Nullable<Vector3>.ctor((sp + 0x10), MEM64(x23));
            L_200512C:
            return 0;
            L_200515C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2005160 Offset: 0x2005160
        private Vector3 GetSectorPositionFromParams(Sector sector)
        {
            if ((*(0x3B0B41F) & 1) != 0) {
                x0 = this;
                x1 = sector;
                x19 = this;
                x20 = sector;
                goto L_200519C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0B41F) = 1;
            L_200519C:
            if (this.DistanceType == 2) goto L_20051EC;
            if (this.DistanceType == 1) goto L_20051D0;
            if (this.DistanceType != 0) goto L_20052BC;
            UnityEngine.Random.Range(0, x1);
            t1 = Pixelfactor.IP.Engine.SectorExtensions.GetRandomSectorPositionWithinGateDistance(sector, 0);
            x0 = t1;
            goto L_20052F4;
            L_20051D0:
            UnityEngine.Random.Range(0, x1);
            t2 = Pixelfactor.IP.Engine.SectorExtensions.GetRandomSectorPositionWithinBounds(sector, 0);
            x0 = t2;
            goto L_20052F4;
            L_20051EC:
            if (sector == 0) goto L_200530C;
            t3 = Pixelfactor.IP.Engine.Sector.GetActualGateDistance(sector);
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                f8 = t3;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_2005218;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            f8 = t3;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_2005218:
            if (*(0x3B07B16) != 0) goto L_2005238;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_2005238:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_200524C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_200524C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_200530C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_200530C;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8) == 0) goto L_200530C;
            Pixelfactor.IP.Geometry.RandomXZUnitVector();
            t4 = UnityEngine.Random.Range(0, x1);
            goto L_20052F4;
            L_20052BC:
            if (*(0x3B0666F) != 0) goto L_20052DC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            L_20052DC:
            L_20052F4:
            return x0;
            L_200530C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2004D3C Offset: 0x2004D3C
        public Sector GetSector()
        {
            if ((*(0x3B0B420) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x20 = this;
                goto L_2004DBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B420) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2004DBC:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_2004DD4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_2004DD4:
            if (*(0x3B067FB) != 0) goto L_2004DF4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2004DF4:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_2004E08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_2004E08:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2004F1C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8);
                goto L_2004F1C;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8));
            local_20 = local_8;
            local_30 = local_18;
            f9 = 0;
            x0 = t1;
            x19 = 0;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            x24 = &slot(typeof(UnityEngine.Object));
            L_2004E60:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2004EEC;
            }
            if (0x3b06000 == 0) {
                x0 = t2;
                goto L_2004F18;
            }
            Pixelfactor.IP.Engine.Sector.RefreshSecurityLevel(0x3b06000);
            if (ptr_36F0868 < this.MinSectorSecurity) goto L_2004E60;
            if (ptr_36F0868 > this.MaxSectorSecurity) goto L_2004E60;
            t3 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.WorldObjectTemplates.WorldObjectTemplateSeederSectorParams.GetSectorScore(this, 0x3b06000);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                f8 = t3;
                x21 = 0x3b06000;
                goto L_2004EC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            f8 = t3;
            x21 = 0x3b06000;
            L_2004EC0:
            t4 = UnityEngine.Object.op_Equality(x19, 0);
            f9 = ((((f8 > f9 ? 1 : 0) | t4) & 1) != 0 ? f8 : f9);
            x0 = t4;
            x19 = ((((f8 > f9 ? 1 : 0) | t4) & 1) != 0 ? x21 : x19);
            goto L_2004E60;
            L_2004EEC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_2004EF8:
            return x19;
            L_2004F18:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2004F1C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2004F34;
            L_2004F34:
            if (x1 != 1) {
                x20 = x0;
                goto L_2004F68;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t5) == 0) goto L_2004EF8;
            il2cpp_helper_0xAF5570(MEM64(t5));
            x20 = x0;
            L_2004F68:
            x21 = 0;
            goto L_2004F74;
            L_2004F74:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_2004F8C;
            _Unwind_Resume(x20);
            L_2004F8C:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2005310 Offset: 0x2005310
        private float GetSectorScore(Sector sector)
        {
            if (this.BorderSectorPreference <= 0) {
                x0 = this;
                goto L_2005378;
            }
            if (sector == 0) {
                x1 = sector;
                goto L_2005388;
            }
            t1 = Pixelfactor.IP.Engine.Sector.IsSectorAnUncontrolledBorderSector(sector, 0);
            if ((t1 & 1) == 0) {
                f8 = 0;
                x19 = sector;
                x20 = this;
                goto L_2005368;
            }
            f8 = ((this.BorderSectorPreference * 0x428c0000) + 0);
            L_2005368:
            t2 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.WorldObjectTemplates.WorldObjectTemplateSeederSectorParams.GetScoreBasedOnAdjustedSecurityType(this, sector);
            L_2005378:
            return x0;
            L_2005388:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x200538C Offset: 0x200538C
        public float GetScoreBasedOnAdjustedSecurityType(Sector sector)
        {
            if (sector == 0) {
                x0 = this;
                x1 = sector;
                goto L_20053DC;
            }
            t1 = Pixelfactor.IP.Engine.Sector.get_AdjustedSecurityLevel(sector);
            if (this.SecurityTypePreference == 2) {
                f0 = t1;
                x19 = this;
                goto L_20053C8;
            }
            if (this.SecurityTypePreference != 1) {
                f1 = 0;
                goto L_20053D0;
            }
            f1 = (t1 * this.SecurityTypePreferenceMultiplier);
            goto L_20053D0;
            L_20053C8:
            f1 = this.SecurityTypePreferenceMultiplier;
            L_20053D0:
            return x0;
            L_20053DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20053E0 Offset: 0x20053E0
        public void .ctor()
        {
            this.MaxDistanceMultiplier = 0x3f4c;
            this.MaxSectorSecurity = 0x3f800000;
            this.SecurityTypePreferenceMultiplier = 0x3e4c;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
