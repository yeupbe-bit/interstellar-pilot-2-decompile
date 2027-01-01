// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Cargos
// TypeDefIndex: 2261
// ============================================================================
namespace Pixelfactor.IP.Engine.Cargos
{
    public class CargoUpdater
    {
        // ---- Fields ----
        private int cargoIndex; // 0x10
        private int sectorIndex; // 0x14
        private List<Unit> cargoUnits; // 0x18

        // ---- Methods ----

        // RVA: 0x21426C0 Offset: 0x21426C0
        public void Update()
        {
            if ((*(0x3B0BEE5) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2142704;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.get_Count()));
            *(0x3B0BEE5) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2142704:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_2142714;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_2142714:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_2142734;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_2142734:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_2142748;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_2142748:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_214280C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) == 0) goto L_214280C;
            if (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) + 0x18) == 0) goto L_21427DC;
            if (((this.sectorIndex >> 31) & 1) != 0) {
                x22 = this.sectorIndex;
                goto L_21427EC;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x22 = this.sectorIndex;
                goto L_2142778;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x22 = this.sectorIndex;
            L_2142778:
            if (MEM8(x21 + 0x7FB) != 0) goto L_2142794;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_2142794:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21427A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21427A8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_214280C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) == 0) goto L_214280C;
            if (x22 >= MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) + 0x18)) goto L_21427F8;
            Pixelfactor.IP.Engine.Cargos.CargoUpdater.UpdateCargoInCurrentSector(this); // tail call
            return;
            L_21427DC:
            return;
            L_21427EC:
            goto L_21427FC;
            L_21427F8:
            L_21427FC:
            Pixelfactor.IP.Engine.Cargos.CargoUpdater.ChangeSectorIndex(this, 0); // tail call
            return;
            L_214280C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21428F4 Offset: 0x21428F4
        private void ChangeSectorIndex(int index)
        {
            if ((*(0x3B0BEE6) & 1) != 0) {
                x0 = this;
                x1 = index;
                x19 = this;
                x20 = index;
                x21 = 0x3b0b000;
                goto L_214298C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.get_Item()));
            *(0x3B0BEE6) = 1;
            x21 = 0x3b0b000;
            L_214298C:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            this.cargoIndex = -1;
            if (this.sectorIndex == index) goto L_2142B70;
            this.sectorIndex = index;
            if (this.cargoUnits == 0) goto L_2142B94;
            MEM32(this.cargoUnits + 0x18) = 0;
            MEM32(this.cargoUnits + 0x1C) = (MEM32(this.cargoUnits + 0x1C) + 1);
            if (MEM32(this.cargoUnits + 0x18) < 1) {
                x2 = MEM32(this.cargoUnits + 0x18);
                goto L_21429DC;
            }
            System.Array.Clear(MEM64(this.cargoUnits + 0x10), 0, MEM32(this.cargoUnits + 0x18));
            x20 = this.sectorIndex;
            L_21429DC:
            if (((x20 >> 31) & 1) != 0) goto L_2142B70;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21429F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21429F8:
            if (*(0x3B067FB) != 0) {
                x22 = 0x3b06000;
                goto L_2142A18;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x22 = 0x3b06000;
            L_2142A18:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2142A2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2142A2C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2142B94;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) == 0) goto L_2142B94;
            if (x20 >= MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) + 0x18)) goto L_2142B70;
            if (MEM32(x0 + 0xE0) != 0) goto L_2142A58;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_2142A58:
            if (MEM8(x22 + 0x7FB) != 0) goto L_2142A74;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_2142A74:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2142A88;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2142A88:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2142B94;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8);
                goto L_2142B94;
            }
            t1 = System.Collections.Generic.List<object>.get_Item(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8), this.sectorIndex);
            if (t1 == 0) {
                x0 = t1;
                goto L_2142B94;
            }
            t2 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(t1, 4);
            if (t2 == 0) goto L_2142B70;
            t3 = System.Collections.Generic.HashSet<object>.GetEnumerator(t2);
            x0 = t3;
            x20 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            x22 = &slot(methodof(System.Collections.Generic.List<Unit>.Add()));
            L_2142AF0:
            t4 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 8));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_2142B64;
            }
            if (this.cargoUnits == 0) {
                x0 = this.cargoUnits;
                goto L_2142B84;
            }
            MEM32(this.cargoUnits + 0x1C) = (MEM32(this.cargoUnits + 0x1C) + 1);
            if (MEM64(this.cargoUnits + 0x10) == 0) {
                x0 = this.cargoUnits;
                x1 = 0;
                goto L_2142B8C;
            }
            if (MEM64(this.cargoUnits + 0x18) >= MEM32(MEM64(this.cargoUnits + 0x10) + 0x18)) {
                x0 = this.cargoUnits;
                x1 = 0;
                x9 = MEM64(x22);
                goto L_2142B50;
            }
            MEM32(this.cargoUnits + 0x18) = (MEM64(this.cargoUnits + 0x18) + 1);
            MEM64((MEM64(this.cargoUnits + 0x10) + MEM64(this.cargoUnits + 0x18)) + 0x20) = 0;
            IL2CPP_WRITE_BARRIER(((MEM64(this.cargoUnits + 0x10) + MEM64(this.cargoUnits + 0x18)) + 0x20), 0);
            goto L_2142AF0;
            L_2142B50:
            System.Collections.Generic.List<object>.AddWithResize(x0, x1);
            goto L_2142AF0;
            L_2142B64:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 8));
            L_2142B70:
            return;
            L_2142B84:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2142B8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            x21 = x20;
            L_2142B94:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2142BA4;
            L_2142BA4:
            if (x1 != 1) {
                x19 = x0;
                goto L_2142BD8;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t5) == 0) goto L_2142B70;
            il2cpp_helper_0xAF5570(MEM64(t5));
            x19 = x0;
            L_2142BD8:
            x20 = 0;
            goto L_2142BE4;
            L_2142BE4:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_2142BFC;
            _Unwind_Resume(x19);
            L_2142BFC:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2142810 Offset: 0x2142810
        private void UpdateCargoInCurrentSector()
        {
            if ((*(0x3B0BEE7) & 1) != 0) {
                x19 = this;
                goto L_2142854;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BEE7) = 1;
            L_2142854:
            this.cargoIndex = (this.cargoIndex + 1);
            if (this.cargoUnits == 0) goto L_21428D4;
            if ((this.cargoIndex + 1) >= MEM32(this.cargoUnits + 0x18)) goto L_21428D4;
            t1 = System.Collections.Generic.List<object>.get_Item(this.cargoUnits, (this.cargoIndex + 1));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t1;
                goto L_21428A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t1;
            L_21428A4:
            t2 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t2 & 1) == 0) goto L_21428E4;
            if (x19 == 0) {
                x0 = t2;
                goto L_21428F0;
            }
            if (MEM64(x19 + 0x80) == 0) {
                x0 = MEM64(x19 + 0x80);
                goto L_21428F0;
            }
            Pixelfactor.IP.Engine.Cargo.UpdateExpiry(MEM64(x19 + 0x80)); // tail call
            return;
            L_21428D4:
            MEM32(x19 + 0x10) = -1;
            MEM32(x19 + 0x14) = (MEM32(x19 + 0x14) + 1);
            L_21428E4:
            return;
            L_21428F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2142C08 Offset: 0x2142C08
        public void .ctor()
        {
            if ((*(0x3B0BEE8) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(System.Collections.Generic.List<Unit>));
                goto L_2142C48;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Unit>));
            *(0x3B0BEE8) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<Unit>));
            L_2142C48:
            this.cargoIndex = f0;
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_2142C98;
            System.Collections.Generic.List<object>.ctor(x0, 0x14);
            this.cargoUnits = x0;
            IL2CPP_WRITE_BARRIER((this + 0x18), x0);
            System.Object.ctor(this); // tail call
            return;
            L_2142C98:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
