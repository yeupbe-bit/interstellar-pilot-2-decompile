// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1255
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class ShipNames : MonoBehaviour
    {
        // ---- Fields ----
        private ShipName[] names; // 0x18
        private Dictionary<int, ShipName> namesbyId; // 0x20
        public TextAsset NamesFile; // 0x28
        private List<int> unassignedShipNameIds; // 0x30
        private HashSet<int> reservedShipNameIds; // 0x38

        // ---- Methods ----

        // RVA: 0x1F6AB44 Offset: 0x1F6AB44
        public void Load()
        {
            local_68 = MEM64(x23 + 0x28);
            if ((*(0x3B0AEB5) & 1) != 0) {
                x19 = 0x3b0a000;
                x20 = this;
                goto L_1F6AC08;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, ShipName>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<ShipName>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ShipName, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<ShipName>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<ShipName>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<int>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<int>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.ShipNames.<>c.<Load>b__5_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.ShipNames.<>c));
            *(0x3B0AEB5) = 1;
            x19 = 0x3b0a000;
            L_1F6AC08:
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_58 = 0;
            Pixelfactor.IP.Engine.ShipNames.LoadNamesFromFile(this);
            if (this.unassignedShipNameIds == 0) goto L_1F6AF74;
            MEM32(this.unassignedShipNameIds + 0x18) = 0;
            MEM32(this.unassignedShipNameIds + 0x1C) = (MEM32(this.unassignedShipNameIds + 0x1C) + 1);
            if (MEM32(typeof(Pixelfactor.IP.Engine.ShipNames.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.ShipNames.<>c);
                x19 = this.names;
                x24 = &slot(typeof(Pixelfactor.IP.Engine.ShipNames.<>c));
                goto L_1F6AC50;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.ShipNames.<>c));
            x0 = typeof(Pixelfactor.IP.Engine.ShipNames.<>c);
            x19 = this.names;
            x24 = &slot(typeof(Pixelfactor.IP.Engine.ShipNames.<>c));
            L_1F6AC50:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1F6ACB8;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<ShipName, bool>));
                goto L_1F6AC74;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x24);
            x21 = &slot(typeof(System.Func<ShipName, bool>));
            L_1F6AC74:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) {
                x22 = MEM64(MEM64(x0 + 0xB8));
                goto L_1F6AF74;
            }
            System.Func<ShipName, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Engine.ShipNames.<>c.<Load>b__5_0()));
            MEM64(MEM64(MEM64(x24) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x24) + 0xB8) + 0x8), x0);
            x21 = x0;
            x22 = MEM64(MEM64(x0 + 0xB8));
            L_1F6ACB8:
            t1 = System.Linq.Enumerable.Where<ShipName>(x19, x21);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F6AF74;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<ShipName>);
                x19 = t1;
                goto L_1F6AD10;
            }
            x0 = t1;
            x1 = typeof(System.Collections.Generic.IEnumerable<ShipName>);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x19 = t1;
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_1F6ACF8:
            if (MEM64(x10 - 0x8) == x1) goto L_1F6AD20;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F6ACF8;
            }
            L_1F6AD10:
            il2cpp_helper_0xB00148(x19);
            goto L_1F6AD2C;
            L_1F6AD20:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F6AD2C:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t2;
                x19 = t2;
                x22 = &slot(typeof(System.IDisposable));
                goto L_1F6AF78;
            }
            x0 = t2;
            x19 = t2;
            x22 = &slot(typeof(System.IDisposable));
            x24 = &slot(typeof(System.Collections.IEnumerator));
            x25 = &slot(typeof(System.Collections.Generic.IEnumerator<ShipName>));
            x26 = &slot(methodof(System.Collections.Generic.List<int>.Add()));
            x27 = &slot(methodof(System.Collections.Generic.Dictionary<int, ShipName>.Add()));
            x28 = (sp | 4);
            L_1F6AD70:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_1F6ADA0;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1F6AD88:
            if (MEM64(x10 - 0x8) == x1) goto L_1F6ADB0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F6AD88;
            }
            L_1F6ADA0:
            il2cpp_helper_0xB00148(x19);
            goto L_1F6ADBC;
            L_1F6ADB0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F6ADBC:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F6AED4;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x25);
                goto L_1F6ADFC;
            }
            x0 = t3;
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1F6ADE4:
            if (MEM64(x10 - 0x8) == x1) goto L_1F6AE0C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F6ADE4;
            }
            L_1F6ADFC:
            il2cpp_helper_0xB00148(x19);
            goto L_1F6AE18;
            L_1F6AE0C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F6AE18:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            local_40 = MEM64(x28);
            local_4c = MEM64(x28 + 0xC);
            if (this.unassignedShipNameIds == 0) {
                x0 = this.unassignedShipNameIds;
                goto L_1F6AF68;
            }
            MEM32(this.unassignedShipNameIds + 0x1C) = (MEM32(this.unassignedShipNameIds + 0x1C) + 1);
            if (MEM64(this.unassignedShipNameIds + 0x10) == 0) {
                x0 = this.unassignedShipNameIds;
                goto L_1F6AF6C;
            }
            if (MEM64(this.unassignedShipNameIds + 0x18) >= MEM32(MEM64(this.unassignedShipNameIds + 0x10) + 0x18)) {
                x0 = this.unassignedShipNameIds;
                x9 = MEM64(x26);
                goto L_1F6AE80;
            }
            MEM32(this.unassignedShipNameIds + 0x18) = (MEM64(this.unassignedShipNameIds + 0x18) + 1);
            MEM32((MEM64(this.unassignedShipNameIds + 0x10) + MEM64(this.unassignedShipNameIds + 0x18)) + 0x20) = x21;
            goto L_1F6AE94;
            L_1F6AE80:
            System.Collections.Generic.List<int>.AddWithResize(x0, x21);
            L_1F6AE94:
            local_20 = MEM64(x28);
            local_2c = MEM64(x28 + 0xC);
            if (this.namesbyId == 0) {
                x0 = this.namesbyId;
                goto L_1F6AF70;
            }
            local_0 = x21;
            MEM64(x28 + 0xC) = MEM64(x28 + 0xC);
            MEM64(x28) = MEM64(x28);
            System.Collections.Generic.Dictionary<int, ShipName>.Add(this.namesbyId, x21, sp);
            goto L_1F6AD70;
            L_1F6AED4:
            x20 = 0;
            L_1F6AED8:
            if (x19 == 0) goto L_1F6AF34;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1F6AF0C;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1F6AEF4:
            if (MEM64(x10 - 0x8) == x1) goto L_1F6AF1C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F6AEF4;
            }
            L_1F6AF0C:
            il2cpp_helper_0xB00148(x19);
            goto L_1F6AF28;
            L_1F6AF1C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F6AF28:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            x0 = t5;
            L_1F6AF34:
            if (x20 != 0) goto L_1F6AF7C;
            if (MEM64(x23 + 0x28) != MEM64(x23 + 0x28)) goto L_1F6AF84;
            return;
            L_1F6AF68:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F6AF6C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F6AF70:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F6AF74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F6AF78:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F6AF7C:
            il2cpp_helper_0xAF5570(x20);
            L_1F6AF84:
            t6 = __stack_chk_fail(x0);
            x0 = t6;
            goto L_1F6AFA0;
            L_1F6AFA0:
            if (x1 != 1) {
                x21 = x0;
                goto L_1F6AFC4;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            x0 = t8;
            x20 = MEM64(t7);
            goto L_1F6AED8;
            L_1F6AFC4:
            if (x19 == 0) {
                x20 = 0;
                goto L_1F6B024;
            }
            x20 = 0;
            L_1F6AFCC:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1F6AFFC;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1F6AFE4:
            if (MEM64(x10 - 0x8) == x1) goto L_1F6B00C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F6AFE4;
            }
            L_1F6AFFC:
            il2cpp_helper_0xB00148(x19);
            goto L_1F6B018;
            L_1F6B00C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F6B018:
            t9 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1F6B024:
            if (x20 != 0) goto L_1F6B030;
            _Unwind_Resume(x21);
            L_1F6B030:
            il2cpp_helper_0xAF5570(x20);
            if (x19 != 0) {
                x21 = x0;
                goto L_1F6AFCC;
            }
            x21 = x0;
            goto L_1F6B024;
        }

        // RVA: 0x1F6B48C Offset: 0x1F6B48C
        public void ClearAndRandomize(Random random)
        {
            if ((*(0x3B0AEB6) & 1) != 0) {
                x19 = this;
                x20 = random;
                x21 = &slot(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.Shuffle<int>()));
                goto L_1F6B4D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.Shuffle<int>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Clear()));
            *(0x3B0AEB6) = 1;
            x21 = &slot(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.Shuffle<int>()));
            L_1F6B4D4:
            Pixelfactor.Unity.Utils.CollectionExtensions.Shuffle<int>(this.unassignedShipNameIds, random);
            if (this.reservedShipNameIds == 0) {
                x0 = this.reservedShipNameIds;
                goto L_1F6B508;
            }
            System.Collections.Generic.HashSet<int>.Clear(this.reservedShipNameIds); // tail call
            return;
            L_1F6B508:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F6B50C Offset: 0x1F6B50C
        public bool IsReserved(int id)
        {
            if ((*(0x3B0AEB7) & 1) != 0) {
                x1 = id;
                x19 = id;
                x20 = this;
                goto L_1F6B53C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Contains()));
            *(0x3B0AEB7) = 1;
            L_1F6B53C:
            if (this.reservedShipNameIds == 0) {
                x0 = this.reservedShipNameIds;
                goto L_1F6B560;
            }
            return System.Collections.Generic.HashSet<int>.Contains(this.reservedShipNameIds, id); // tail call
            L_1F6B560:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F6B564 Offset: 0x1F6B564
        public int get_ReservedNameCount()
        {
            if ((*(0x3B0AEB8) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F6B590;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.get_Count()));
            *(0x3B0AEB8) = 1;
            L_1F6B590:
            if (this.reservedShipNameIds == 0) goto L_1F6B5A8;
            return MEM32(this.reservedShipNameIds + 0x20);
            L_1F6B5A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F6B5AC Offset: 0x1F6B5AC
        public int get_FreeNameCount()
        {
            if ((*(0x3B0AEB9) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F6B5D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<int>.get_Count()));
            *(0x3B0AEB9) = 1;
            L_1F6B5D8:
            if (this.unassignedShipNameIds == 0) goto L_1F6B5F0;
            return MEM32(this.unassignedShipNameIds + 0x18);
            L_1F6B5F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F6B5F4 Offset: 0x1F6B5F4
        public bool GetAndReserveUniqueShipName(ShipNameNeutraility neutralityFlags, ShipNameUsage usageFlags, out string foundName, out int foundId)
        {
            if ((*(0x3B0AEBA) & 1) != 0) {
                x19 = this;
                x2 = usageFlags;
                x20 = foundId;
                x21 = foundName;
                x22 = usageFlags;
                x23 = neutralityFlags;
                x24 = 0x3b0a000;
                x3 = foundName;
                x4 = foundId;
                goto L_1F6B674;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, ShipName>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<int>.RemoveAt()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<int>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<int>.get_Item()));
            *(0x3B0AEBA) = 1;
            x24 = 0x3b0a000;
            L_1F6B674:
            MEM64(foundName) = 0;
            IL2CPP_WRITE_BARRIER(foundName, 0);
            MEM32(foundId) = -1;
            if (this.names == 0) goto L_1F6B790;
            if (MEM64(this.names + 0x18) == 0) goto L_1F6B728;
            if (this.unassignedShipNameIds == 0) {
                x0 = this.unassignedShipNameIds;
                goto L_1F6B790;
            }
            if (cond_LT) goto L_1F6B728;
            x0 = this.unassignedShipNameIds;
            x24 = (MEM32(this.unassignedShipNameIds + 0x18) - 1);
            x26 = &slot(methodof(System.Collections.Generic.HashSet<int>.Add()));
            x27 = &slot(methodof(System.Collections.Generic.List<int>.RemoveAt()));
            x28 = &slot(methodof(System.Collections.Generic.List<int>.get_Item()));
            L_1F6B6D0:
            t1 = System.Collections.Generic.List<int>.get_Item(x0, x24);
            if (this.namesbyId == 0) {
                x0 = t1;
                goto L_1F6B790;
            }
            System.Collections.Generic.Dictionary<int, ShipName>.get_Item(this.namesbyId, t1);
            if ((local_14 & neutralityFlags) == 0) goto L_1F6B714;
            if ((local_18 & usageFlags) != 0) {
                x25 = t1;
                goto L_1F6B74C;
            }
            L_1F6B714:
            if (((local_18 & usageFlags)) /*MI*/) goto L_1F6B728;
            if (this.unassignedShipNameIds != 0) {
                x0 = this.unassignedShipNameIds;
                x24 = (x24 - 1);
                goto L_1F6B6D0;
            }
            x0 = this.unassignedShipNameIds;
            goto L_1F6B790;
            L_1F6B728:
            x0 = 0;
            L_1F6B72C:
            return x0;
            L_1F6B74C:
            MEM64(foundName) = local_8;
            IL2CPP_WRITE_BARRIER(foundName, local_8);
            MEM32(foundId) = local_0;
            if (this.unassignedShipNameIds == 0) {
                x0 = this.unassignedShipNameIds;
                goto L_1F6B790;
            }
            System.Collections.Generic.List<int>.RemoveAt(this.unassignedShipNameIds, x24);
            if (this.reservedShipNameIds == 0) {
                x0 = this.reservedShipNameIds;
                goto L_1F6B790;
            }
            System.Collections.Generic.HashSet<int>.Add(this.reservedShipNameIds, x25);
            x0 = 1;
            goto L_1F6B72C;
            L_1F6B790:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F6B794 Offset: 0x1F6B794
        public string GetNonUniqueShipName(ShipNameNeutraility neutralityFlags, ShipNameUsage usageFlags)
        {
            if (this.names == 0) {
                x0 = this;
                x1 = neutralityFlags;
                x2 = usageFlags;
                goto L_1F6B830;
            }
            if (MEM64(this.names + 0x18) == 0) goto L_1F6B810;
            t1 = UnityEngine.Random.Range(0, MEM64(this.names + 0x18));
            if (this.names == 0) {
                x0 = t1;
                goto L_1F6B830;
            }
            x0 = t1;
            x10 = t1;
            x19 = usageFlags;
            x20 = neutralityFlags;
            x8 = this.names;
            x9 = MEM32(this.names + 0x18);
            L_1F6B7D4:
            if (x10 >= x9) goto L_1F6B82C;
            if ((MEM32((x8 + (int)(x10)) + 0x34) & neutralityFlags) == 0) {
                x11 = (int)(x10);
                x12 = (x8 + (int)(x10));
                goto L_1F6B7FC;
            }
            if ((MEM32((x8 + (int)(x10)) + 0x38) & usageFlags) != 0) {
                x11 = (int)(x10);
                goto L_1F6B818;
            }
            x11 = (int)(x10);
            x12 = MEM32((x8 + (int)(x10)) + 0x38);
            L_1F6B7FC:
            if (((x10 + 1) == x9 ? 0 : (x10 + 1)) != x0) {
                x10 = ((x10 + 1) == x9 ? 0 : (x10 + 1));
                goto L_1F6B7D4;
            }
            L_1F6B810:
            x0 = 0;
            goto L_1F6B820;
            L_1F6B818:
            x0 = MEM64((x8 + x11) + 0x28);
            L_1F6B820:
            return x0;
            L_1F6B82C:
            il2cpp_helper_0xB0EBC8(x0);
            L_1F6B830:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F6B834 Offset: 0x1F6B834
        public void ReserveShipName(int id)
        {
            if ((*(0x3B0AEBB) & 1) != 0) {
                x19 = id;
                x20 = this;
                goto L_1F6B870;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<int>.Remove()));
            *(0x3B0AEBB) = 1;
            L_1F6B870:
            t1 = Pixelfactor.IP.Engine.ShipNames.IsReserved(this, id);
            if ((t1 & 1) == 0) goto L_1F6B88C;
            return;
            L_1F6B88C:
            if (this.reservedShipNameIds == 0) {
                x0 = this.reservedShipNameIds;
                goto L_1F6B8CC;
            }
            System.Collections.Generic.HashSet<int>.Add(this.reservedShipNameIds, id);
            if (this.unassignedShipNameIds == 0) {
                x0 = this.unassignedShipNameIds;
                goto L_1F6B8CC;
            }
            return System.Collections.Generic.List<int>.Remove(this.unassignedShipNameIds, id); // tail call
            L_1F6B8CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F6B8D0 Offset: 0x1F6B8D0
        public void UnreserveShipName(int id)
        {
            if ((*(0x3B0AEBC) & 1) != 0) {
                x0 = this;
                x1 = id;
                x19 = id;
                x20 = this;
                goto L_1F6B90C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Remove()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<int>.Add()));
            *(0x3B0AEBC) = 1;
            L_1F6B90C:
            if (((id >> 31) & 1) != 0) goto L_1F6B998;
            if (this.names == 0) goto L_1F6B9C0;
            if (MEM32(this.names + 0x18) <= id) goto L_1F6B998;
            t1 = Pixelfactor.IP.Engine.ShipNames.IsReserved(this, id);
            if ((t1 & 1) == 0) goto L_1F6B998;
            if (this.reservedShipNameIds == 0) {
                x0 = this.reservedShipNameIds;
                goto L_1F6B9C0;
            }
            System.Collections.Generic.HashSet<int>.Remove(this.reservedShipNameIds, id);
            if (this.unassignedShipNameIds == 0) {
                x0 = this.unassignedShipNameIds;
                goto L_1F6B9C0;
            }
            MEM32(this.unassignedShipNameIds + 0x1C) = (MEM32(this.unassignedShipNameIds + 0x1C) + 1);
            if (MEM64(this.unassignedShipNameIds + 0x10) == 0) {
                x0 = this.unassignedShipNameIds;
                goto L_1F6B9C0;
            }
            if (MEM64(this.unassignedShipNameIds + 0x18) >= MEM32(MEM64(this.unassignedShipNameIds + 0x10) + 0x18)) {
                x9 = methodof(System.Collections.Generic.List<int>.Add());
                goto L_1F6B9A4;
            }
            MEM32(this.unassignedShipNameIds + 0x18) = (MEM64(this.unassignedShipNameIds + 0x18) + 1);
            MEM32((MEM64(this.unassignedShipNameIds + 0x10) + MEM64(this.unassignedShipNameIds + 0x18)) + 0x20) = id;
            L_1F6B998:
            return;
            L_1F6B9A4:
            System.Collections.Generic.List<int>.AddWithResize(this.unassignedShipNameIds, id); // tail call
            return;
            L_1F6B9C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F6B9C4 Offset: 0x1F6B9C4
        public string GetShipNameById(int id)
        {
            if ((*(0x3B0AEBD) & 1) != 0) {
                x1 = id;
                x19 = id;
                x20 = this;
                goto L_1F6B9F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, ShipName>.TryGetValue()));
            *(0x3B0AEBD) = 1;
            L_1F6B9F8:
            local_0 = f0;
            local_8 = f0;
            if (this.namesbyId == 0) {
                x0 = this.namesbyId;
                goto L_1F6BA3C;
            }
            t1 = System.Collections.Generic.Dictionary<int, ShipName>.TryGetValue(this.namesbyId, id, sp);
            return ((t1 & 1) != 0 ? f0 : 0);
            L_1F6BA3C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F6B048 Offset: 0x1F6B048
        private void LoadNamesFromFile()
        {
            if ((*(0x3B0AEBE) & 1) != 0) {
                x19 = &slot(typeof(UnityEngine.Object));
                x21 = this;
                goto L_1F6B108;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(bool));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ShipName>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ShipName>.ToArray()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ShipName>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ShipName>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Loaded {0} ship names" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Skipping ship name: " /* string literal */);
            *(0x3B0AEBE) = 1;
            x19 = &slot(typeof(UnityEngine.Object));
            L_1F6B108:
            local_20 = f0;
            local_28 = f0;
            local_1c = 0;
            local_14 = 0;
            local_18 = 0;
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x20 = this.NamesFile;
                goto L_1F6B12C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x20 = this.NamesFile;
            L_1F6B12C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F6B464;
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<ShipName>));
            if (x0 == 0) goto L_1F6B488;
            System.Collections.Generic.List<ShipName>.ctor(x0, 0x7d0);
            local_8 = this;
            t2 = Pixelfactor.IP.IO.IOHelper.ReadAndSplitTextLines(this.NamesFile);
            if (t2 == 0) {
                x0 = t2;
                goto L_1F6B488;
            }
            if (MEM32(t2 + 0x18) < 2) {
                x20 = x0;
                goto L_1F6B3A8;
            }
            x0 = t2;
            x19 = 1;
            x20 = x0;
            x21 = t2;
            x22 = ((sp + 0x20) | 8);
            x25 = &slot(typeof(bool));
            x26 = &slot(methodof(System.Collections.Generic.List<ShipName>.Add()));
            x27 = &slot("Skipping ship name: " /* string literal */);
            x28 = &slot(typeof(UnityEngine.Debug));
            x8 = MEM32(t2 + 0x18);
            L_1F6B1C0:
            if (x19 >= x8) goto L_1F6B484;
            if (MEM64((x21 + x19) + 0x20) == 0) {
                x0 = MEM64((x21 + x19) + 0x20);
                goto L_1F6B488;
            }
            t3 = System.String.Split(MEM64((x21 + x19) + 0x20), 0x2c, 0);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F6B488;
            }
            if (MEM32(t3 + 0x18) != 5) {
                x0 = t3;
                x24 = ((x21 + x19) + 0x20);
                goto L_1F6B274;
            }
            local_20 = f0;
            local_28 = f0;
            if (MEM32(t3 + 0x18) == 0) {
                x0 = t3;
                goto L_1F6B484;
            }
            t4 = System.Int32.Parse(MEM64(t3 + 0x20));
            local_20 = t4;
            if (MEM32(t3 + 0x18) <= 1) {
                x0 = t4;
                goto L_1F6B484;
            }
            local_28 = MEM64(t3 + 0x28);
            IL2CPP_WRITE_BARRIER(x22, MEM64(t3 + 0x28));
            local_1c = x29;
            if (MEM32(t3 + 0x18) <= 2) goto L_1F6B484;
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x23 = t3;
                x24 = MEM64(t3 + 0x30);
                goto L_1F6B258;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x23 = t3;
            x24 = MEM64(t3 + 0x30);
            L_1F6B258:
            t5 = System.Boolean.TryParse(x24, (sp + 0x1c));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1F6B2B8;
            }
            x0 = t5;
            x8 = x29;
            goto L_1F6B2C0;
            L_1F6B274:
            if (x19 >= MEM32(x21 + 0x18)) goto L_1F6B484;
            t6 = System.String.Concat(MEM64(x27), MEM64(x24));
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x23 = t6;
                goto L_1F6B2A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x23 = t6;
            L_1F6B2A8:
            UnityEngine.Debug.LogWarning(x23);
            goto L_1F6B398;
            L_1F6B2B8:
            local_1c = 1;
            x8 = 1;
            L_1F6B2C0:
            local_30 = x8;
            local_18 = 0;
            if (MEM32(x23 + 0x18) <= 3) goto L_1F6B484;
            t7 = System.Int32.TryParse(MEM64(x23 + 0x38), (sp + 0x18));
            local_14 = 0;
            local_34 = ((t7 & 1) != 0 ? 0 : (0 + 1));
            if (MEM32(x23 + 0x18) <= 4) {
                x0 = t7;
                goto L_1F6B484;
            }
            t8 = System.Int32.TryParse(MEM64(x23 + 0x40), (sp + 0x14));
            local_38 = ((t8 & 1) != 0 ? 0 : (0 + 1));
            local_40 = t4;
            local_48 = MEM64(t3 + 0x28);
            MEM32(x20 + 0x1C) = (MEM32(x20 + 0x1C) + 1);
            if (MEM64(x20 + 0x10) == 0) {
                x0 = t8;
                goto L_1F6B488;
            }
            if (MEM64(x20 + 0x18) >= MEM32(MEM64(x20 + 0x10) + 0x18)) {
                x10 = MEM64(x26);
                goto L_1F6B378;
            }
            MEM32(x20 + 0x18) = (MEM64(x20 + 0x18) + 1);
            MEM64((MEM64(x20 + 0x10) + MEM64(x20 + 0x18)) + 0x20) = t4;
            MEM64((MEM64(x20 + 0x10) + MEM64(x20 + 0x18)) + 0x28) = MEM64(t3 + 0x28);
            IL2CPP_WRITE_BARRIER(((MEM64(x20 + 0x10) + MEM64(x20 + 0x18)) + 0x28), 0);
            goto L_1F6B398;
            L_1F6B378:
            local_60 = t4;
            local_68 = MEM64(t3 + 0x28);
            System.Collections.Generic.List<ShipName>.AddWithResize(x20, (sp + 0x60));
            L_1F6B398:
            if ((x19 + 1) < MEM32(x21 + 0x18)) {
                x19 = (x19 + 1);
                x8 = MEM32(x21 + 0x18);
                goto L_1F6B1C0;
            }
            L_1F6B3A8:
            t9 = System.Collections.Generic.List<ShipName>.ToArray(x20);
            MEM64(x21 + 0x18) = t9;
            IL2CPP_WRITE_BARRIER((x21 + 0x18), t9);
            if (MEM32(typeof(Pixelfactor.IP.LogWrapper) + 0xE0) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                x20 = (x21 + 0x18);
                goto L_1F6B3EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.LogWrapper));
            x19 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            x20 = (x21 + 0x18);
            L_1F6B3EC:
            t10 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t10 & 1) == 0) goto L_1F6B464;
            if (MEM64(x20) == 0) {
                x0 = t10;
                goto L_1F6B488;
            }
            local_60 = MEM64(MEM64(x20) + 0x18);
            il2cpp_helper_0xB0EA88(typeof(int));
            t11 = System.String.Format("Loaded {0} ship names" /* string literal */, x0);
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x20 = t11;
                goto L_1F6B450;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x20 = t11;
            L_1F6B450:
            Pixelfactor.IP.LogWrapper.Log(x20, x21, 1);
            L_1F6B464:
            return;
            L_1F6B484:
            il2cpp_helper_0xB0EBC8(x0);
            L_1F6B488:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F6BA40 Offset: 0x1F6BA40
        public bool ContainsShipName(string value)
        {
            if ((*(0x3B0AEBF) & 1) != 0) {
                x1 = value;
                x19 = this;
                x20 = value;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.ShipNames.<>c__DisplayClass18_0));
                goto L_1F6BAA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Any<ShipName>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ShipName, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.ShipNames.<>c__DisplayClass18_0.<ContainsShipName>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.ShipNames.<>c__DisplayClass18_0));
            *(0x3B0AEBF) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.ShipNames.<>c__DisplayClass18_0));
            L_1F6BAA0:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1F6BB20;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = value;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), value);
            il2cpp_helper_0xB0EBB0(typeof(System.Func<ShipName, bool>));
            if (x0 == 0) goto L_1F6BB20;
            System.Func<ShipName, bool>.ctor(x0, x0, methodof(Pixelfactor.IP.Engine.ShipNames.<>c__DisplayClass18_0.<ContainsShipName>b__0()));
            return System.Linq.Enumerable.Any<ShipName>(this.names, x0); // tail call
            L_1F6BB20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F6BB2C Offset: 0x1F6BB2C
        public void .ctor()
        {
            if ((*(0x3B0AEC0) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.Dictionary<int, ShipName>));
                goto L_1F6BB9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, ShipName>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<int, ShipName>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.HashSet<int>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<int>));
            *(0x3B0AEC0) = 1;
            x21 = &slot(typeof(System.Collections.Generic.Dictionary<int, ShipName>));
            L_1F6BB9C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F6BC54;
            System.Collections.Generic.Dictionary<int, ShipName>.ctor(x0, 0x7d0);
            this.namesbyId = x0;
            IL2CPP_WRITE_BARRIER((this + 0x20), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<int>));
            if (x0 == 0) goto L_1F6BC54;
            System.Collections.Generic.List<int>.ctor(x0);
            this.unassignedShipNameIds = x0;
            IL2CPP_WRITE_BARRIER((this + 0x30), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.HashSet<int>));
            if (x0 == 0) goto L_1F6BC54;
            System.Collections.Generic.HashSet<int>.ctor(x0);
            this.reservedShipNameIds = x0;
            IL2CPP_WRITE_BARRIER((this + 0x38), x0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_1F6BC54:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
