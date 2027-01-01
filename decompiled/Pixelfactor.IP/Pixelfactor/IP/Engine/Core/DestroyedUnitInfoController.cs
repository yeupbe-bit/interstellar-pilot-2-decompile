// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Core
// TypeDefIndex: 2166
// ============================================================================
namespace Pixelfactor.IP.Engine.Core
{
    public class DestroyedUnitInfoController
    {
        // ---- Fields ----
        public const double MaxAgeSeconds = 1800;
        private Dictionary<int, DestroyedUnitInfo> destroyedUnitInfoByUnitId; // 0x10
        private Dictionary<int, List<DestroyedUnitInfo>> destroyedUnitInfoBySectorId; // 0x18

        // ---- Methods ----

        // RVA: 0x212B490 Offset: 0x212B490
        public void Trim()
        {
            if ((*(0x3B0BDFA) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(System.Collections.Generic.Queue<int>));
                goto L_212B564;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, DestroyedUnitInfo>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, DestroyedUnitInfo>.Remove()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, DestroyedUnitInfo>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary.Enumerator<int, DestroyedUnitInfo>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary.Enumerator<int, DestroyedUnitInfo>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary.Enumerator<int, DestroyedUnitInfo>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.KeyValuePair<int, DestroyedUnitInfo>.get_Key()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<int>.Dequeue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<int>.Enqueue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<int>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Queue<int>));
            *(0x3B0BDFA) = 1;
            x20 = &slot(typeof(System.Collections.Generic.Queue<int>));
            L_212B564:
            local_50 = 0;
            local_30 = f0;
            local_38 = f0;
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_212B790;
            System.Collections.Generic.Queue<int>.ctor(x0);
            if (this.destroyedUnitInfoByUnitId == 0) {
                x0 = this.destroyedUnitInfoByUnitId;
                goto L_212B790;
            }
            t1 = System.Collections.Generic.Dictionary<int, object>.GetEnumerator(this.destroyedUnitInfoByUnitId);
            local_30 = local_8;
            local_38 = local_18;
            local_50 = local_28;
            x0 = t1;
            x20 = x0;
            x21 = &slot(methodof(System.Collections.Generic.Dictionary.Enumerator<int, DestroyedUnitInfo>.MoveNext()));
            x22 = &slot(methodof(System.Collections.Generic.Queue<int>.Enqueue()));
            x23 = &slot(methodof(System.Collections.Generic.Queue<int>.Dequeue()));
            x24 = &slot(methodof(System.Collections.Generic.Dictionary<int, DestroyedUnitInfo>.get_Item()));
            x25 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x26 = &slot(methodof(System.Collections.Generic.Dictionary<int, DestroyedUnitInfo>.Remove()));
            x27 = &slot(methodof(System.Collections.Generic.Dictionary.Enumerator<int, DestroyedUnitInfo>.Dispose()));
            L_212B5F8:
            t2 = System.Collections.Generic.Dictionary.Enumerator<int, object>.MoveNext((sp + 0x30));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_212B61C;
            }
            System.Collections.Generic.Queue<int>.Enqueue(x20, local_40);
            goto L_212B5F8;
            L_212B61C:
            System.Collections.Generic.Dictionary.Enumerator<int, object>.Dispose((sp + 0x30));
            goto L_212B6A4;
            L_212B6A4:
            if (MEM32(x20 + 0x20) <= 0) goto L_212B774;
            t3 = System.Collections.Generic.Queue<int>.Dequeue(x20);
            if (this.destroyedUnitInfoByUnitId == 0) {
                x0 = t3;
                goto L_212B790;
            }
            t4 = System.Collections.Generic.Dictionary<int, object>.get_Item(this.destroyedUnitInfoByUnitId, t3);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = t3;
                x22 = t4;
                goto L_212B6F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = t3;
            x22 = t4;
            L_212B6F0:
            if (*(0x3B067FB) != 0) goto L_212B710;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_212B710:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_212B724;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_212B724:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_212B790;
            if (x22 == 0) goto L_212B790;
            if ((MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x600) - MEM64(x22 + 0x28)) <= *(0x2B44E38)) goto L_212B6A4;
            Pixelfactor.IP.Engine.Core.DestroyedUnitInfoController.RemoveDestroyedInSector(this, x22);
            if (this.destroyedUnitInfoByUnitId == 0) {
                x0 = this.destroyedUnitInfoByUnitId;
                goto L_212B790;
            }
            System.Collections.Generic.Dictionary<int, object>.Remove(this.destroyedUnitInfoByUnitId, x21);
            goto L_212B6A4;
            L_212B774:
            return;
            L_212B790:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x212B794 Offset: 0x212B794
        private void RemoveDestroyedInSector(DestroyedUnitInfo destroyedUnitInfo)
        {
            if ((*(0x3B0BDFB) & 1) != 0) {
                x0 = this;
                x1 = destroyedUnitInfo;
                x19 = destroyedUnitInfo;
                x20 = this;
                goto L_212B7D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, List<DestroyedUnitInfo>>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<DestroyedUnitInfo>.Remove()));
            *(0x3B0BDFB) = 1;
            L_212B7D4:
            local_8 = 0;
            if (destroyedUnitInfo == 0) goto L_212B834;
            if (MEM64(destroyedUnitInfo + 0x30) == 0) goto L_212B834;
            if (this.destroyedUnitInfoBySectorId == 0) {
                x0 = this.destroyedUnitInfoBySectorId;
                goto L_212B834;
            }
            t1 = System.Collections.Generic.Dictionary<int, object>.TryGetValue(this.destroyedUnitInfoBySectorId, MEM32(MEM64(destroyedUnitInfo + 0x30) + 0x70), (sp + 8));
            if ((t1 & 1) == 0) goto L_212B824;
            if (0 == 0) {
                x0 = 0;
                goto L_212B834;
            }
            System.Collections.Generic.List<object>.Remove(0, destroyedUnitInfo);
            L_212B824:
            return;
            L_212B834:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x212B838 Offset: 0x212B838
        private void AddDestroyedInSector(DestroyedUnitInfo destroyedUnitInfo)
        {
            if ((*(0x3B0BDFC) & 1) != 0) {
                x0 = this;
                x1 = destroyedUnitInfo;
                x19 = destroyedUnitInfo;
                x20 = this;
                goto L_212B89C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, List<DestroyedUnitInfo>>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, List<DestroyedUnitInfo>>.set_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<DestroyedUnitInfo>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<DestroyedUnitInfo>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<DestroyedUnitInfo>));
            *(0x3B0BDFC) = 1;
            L_212B89C:
            local_8 = 0;
            if (destroyedUnitInfo == 0) goto L_212B9A4;
            if (MEM64(destroyedUnitInfo + 0x30) == 0) goto L_212B9A4;
            if (this.destroyedUnitInfoBySectorId == 0) {
                x0 = this.destroyedUnitInfoBySectorId;
                goto L_212B9A4;
            }
            t1 = System.Collections.Generic.Dictionary<int, object>.TryGetValue(this.destroyedUnitInfoBySectorId, MEM32(MEM64(destroyedUnitInfo + 0x30) + 0x70), (sp + 8));
            if ((t1 & 1) != 0) goto L_212B928;
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<DestroyedUnitInfo>));
            if (x0 == 0) goto L_212B9A4;
            System.Collections.Generic.List<object>.ctor(x0, 0x14);
            local_8 = x0;
            if (MEM64(destroyedUnitInfo + 0x30) == 0) goto L_212B9A4;
            if (this.destroyedUnitInfoBySectorId == 0) {
                x0 = this.destroyedUnitInfoBySectorId;
                goto L_212B9A4;
            }
            System.Collections.Generic.Dictionary<int, object>.set_Item(this.destroyedUnitInfoBySectorId, MEM32(MEM64(destroyedUnitInfo + 0x30) + 0x70), x0);
            L_212B928:
            if (x0 == 0) goto L_212B9A4;
            MEM32(x0 + 0x1C) = (MEM32(x0 + 0x1C) + 1);
            if (MEM64(x0 + 0x10) == 0) goto L_212B9A4;
            if (MEM64(x0 + 0x18) >= MEM32(MEM64(x0 + 0x10) + 0x18)) {
                x9 = methodof(System.Collections.Generic.List<DestroyedUnitInfo>.Add());
                goto L_212B980;
            }
            MEM32(x0 + 0x18) = (MEM64(x0 + 0x18) + 1);
            MEM64((MEM64(x0 + 0x10) + MEM64(x0 + 0x18)) + 0x20) = destroyedUnitInfo;
            IL2CPP_WRITE_BARRIER(((MEM64(x0 + 0x10) + MEM64(x0 + 0x18)) + 0x20), destroyedUnitInfo);
            goto L_212B994;
            L_212B980:
            System.Collections.Generic.List<object>.AddWithResize(x0, destroyedUnitInfo);
            L_212B994:
            return;
            L_212B9A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x212B9A8 Offset: 0x212B9A8
        public bool TryGetByUnitId(int unitUniqueId, out DestroyedUnitInfo destroyedUnitInfo)
        {
            if ((*(0x3B0BDFD) & 1) != 0) {
                x1 = unitUniqueId;
                x19 = destroyedUnitInfo;
                x2 = destroyedUnitInfo;
                x20 = unitUniqueId;
                x21 = this;
                goto L_212B9E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, DestroyedUnitInfo>.TryGetValue()));
            *(0x3B0BDFD) = 1;
            L_212B9E0:
            if (this.destroyedUnitInfoByUnitId == 0) {
                x0 = this.destroyedUnitInfoByUnitId;
                goto L_212BA0C;
            }
            return System.Collections.Generic.Dictionary<int, object>.TryGetValue(this.destroyedUnitInfoByUnitId, unitUniqueId, destroyedUnitInfo); // tail call
            L_212BA0C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x212BA10 Offset: 0x212BA10
        public List<DestroyedUnitInfo> GetDestroyedInSector(Sector sector)
        {
            if ((*(0x3B0BDFE) & 1) != 0) {
                x0 = this;
                x1 = sector;
                x19 = sector;
                x20 = this;
                goto L_212BA44;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, List<DestroyedUnitInfo>>.TryGetValue()));
            *(0x3B0BDFE) = 1;
            L_212BA44:
            local_8 = 0;
            if (sector == 0) goto L_212BA88;
            if (this.destroyedUnitInfoBySectorId == 0) {
                x0 = this.destroyedUnitInfoBySectorId;
                goto L_212BA88;
            }
            t1 = System.Collections.Generic.Dictionary<int, object>.TryGetValue(this.destroyedUnitInfoBySectorId, MEM32(sector + 0x70), (sp + 8));
            return ((t1 & 1) != 0 ? 0 : 0);
            L_212BA88:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x212BA8C Offset: 0x212BA8C
        public void RegisterDestroyedUnit(Unit unit, Unit attacker, Faction attackerFaction)
        {
            if ((*(0x3B0BDFF) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = this;
                x2 = attacker;
                x20 = unit;
                x21 = attackerFaction;
                x22 = attacker;
                x3 = attackerFaction;
                goto L_212BB08;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Core.DestroyedUnitInfo));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, DestroyedUnitInfo>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0BDFF) = 1;
            L_212BB08:
            if (unit == 0) goto L_212BC88;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x23 = MEM64(unit + 0x20);
                goto L_212BB28;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x23 = MEM64(unit + 0x20);
            L_212BB28:
            t1 = UnityEngine.Object.op_Equality(x23, 0);
            if ((t1 & 1) != 0) goto L_212BC68;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) goto L_212BB54;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_212BB54:
            t2 = Pixelfactor.IP.Engine.UnitExtensions.IsStationOrShip(unit);
            if ((t2 & 1) == 0) goto L_212BC68;
            t3 = INDIRECT_CALL(MEM64(MEM64(unit) + 0x1B8))(unit, MEM64(MEM64(unit) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                x23 = MEM64(unit + 0x20);
                x24 = MEM64(unit + 0xE0);
                x25 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_212BBA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            f10 = f2;
            f8 = f0;
            f9 = f1;
            x23 = MEM64(unit + 0x20);
            x24 = MEM64(unit + 0xE0);
            x25 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_212BBA0:
            if (*(0x3B067FB) != 0) goto L_212BBC0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_212BBC0:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_212BBD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_212BBD4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_212BC88;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.Core.DestroyedUnitInfo));
            if (x0 == 0) goto L_212BC88;
            Pixelfactor.IP.Engine.Core.DestroyedUnitInfo.ctor(x0, x24, x23, attacker, attackerFaction, x5, x6);
            if (this.destroyedUnitInfoByUnitId == 0) {
                x0 = this.destroyedUnitInfoByUnitId;
                goto L_212BC88;
            }
            System.Collections.Generic.Dictionary<int, object>.Add(this.destroyedUnitInfoByUnitId, MEM32(unit + 0xD8), x0);
            Pixelfactor.IP.Engine.Core.DestroyedUnitInfoController.AddDestroyedInSector(this, x0); // tail call
            return;
            L_212BC68:
            return;
            L_212BC88:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x212BD30 Offset: 0x212BD30
        public void .ctor()
        {
            if ((*(0x3B0BE00) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.Dictionary<int, DestroyedUnitInfo>));
                goto L_212BD88;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, DestroyedUnitInfo>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, List<DestroyedUnitInfo>>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<int, DestroyedUnitInfo>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<int, List<DestroyedUnitInfo>>));
            *(0x3B0BE00) = 1;
            x21 = &slot(typeof(System.Collections.Generic.Dictionary<int, DestroyedUnitInfo>));
            L_212BD88:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_212BE0C;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0, 0x64);
            this.destroyedUnitInfoByUnitId = x0;
            IL2CPP_WRITE_BARRIER((this + 0x10), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, List<DestroyedUnitInfo>>));
            if (x0 == 0) goto L_212BE0C;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0, 0x14);
            this.destroyedUnitInfoBySectorId = x0;
            IL2CPP_WRITE_BARRIER((this + 0x18), x0);
            System.Object.ctor(this); // tail call
            return;
            L_212BE0C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
