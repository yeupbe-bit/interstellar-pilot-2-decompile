// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1171
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class DeployableUnitCargoClass : MonoBehaviour
    {
        // ---- Methods ----

        // RVA: 0x1F38224 Offset: 0x1F38224
        public Unit GetUnitPrefab()
        {
            if ((*(0x3B0ACA0) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                x22 = &slot(methodof(UnityEngine.Component.GetComponent<CargoClass>()));
                goto L_1F3827C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<CargoClass>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.GetComponent<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ACA0) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            x22 = &slot(methodof(UnityEngine.Component.GetComponent<CargoClass>()));
            L_1F3827C:
            t1 = UnityEngine.Component.GetComponent<object>(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = t1;
                goto L_1F382A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = t1;
            L_1F382A0:
            t2 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t2 & 1) == 0) goto L_1F382DC;
            if (x19 == 0) {
                x0 = t2;
                goto L_1F382F0;
            }
            if (MEM64(x19 + 0x58) == 0) {
                x0 = MEM64(x19 + 0x58);
                goto L_1F382F0;
            }
            return UnityEngine.GameObject.GetComponent<object>(MEM64(x19 + 0x58)); // tail call
            L_1F382DC:
            return 0;
            L_1F382F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F382F4 Offset: 0x1F382F4
        public void DeployUnit(Sector sector, Vector3 sectorPosition, Unit deployingUnit)
        {
            if ((*(0x3B0ACA1) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x19 = sectorPosition;
                x2 = sectorPosition;
                x21 = sector;
                x22 = this;
                x23 = &slot(methodof(UnityEngine.Component.GetComponent<CargoClass>()));
                x3 = deployingUnit;
                goto L_1F38364;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<CargoClass>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldHelper));
            *(0x3B0ACA1) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            x23 = &slot(methodof(UnityEngine.Component.GetComponent<CargoClass>()));
            L_1F38364:
            t1 = UnityEngine.Component.GetComponent<object>(this);
            t2 = Pixelfactor.IP.Engine.DeployableUnitCargoClass.GetUnitPrefab(this);
            if (t2 == 0) {
                x0 = t2;
                goto L_1F384A0;
            }
            if (MEM64(t2 + 0xE0) == 0) {
                x0 = t2;
                goto L_1F384A0;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldHelper) + 0xE0) != 0) {
                x20 = t1;
                x22 = t2;
                x23 = &slot(typeof(UnityEngine.Object));
                x24 = MEM32(MEM64(t2 + 0xE0) + 0xE0);
                goto L_1F383B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldHelper));
            x20 = t1;
            x22 = t2;
            x23 = &slot(typeof(UnityEngine.Object));
            x24 = MEM32(MEM64(t2 + 0xE0) + 0xE0);
            L_1F383B0:
            t3 = Pixelfactor.IP.Engine.WorldHelper.SpawnUnitAndInstallComponentsAtSafePosition(x22, sector, 1, (x24 == 2 ? 1 : 0), 0, x5);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = t3;
                goto L_1F383F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = t3;
            L_1F383F4:
            t4 = UnityEngine.Object.op_Inequality(sectorPosition, 0);
            if ((t4 & 1) == 0) goto L_1F38484;
            if (sectorPosition == 0) {
                x0 = t4;
                goto L_1F384A0;
            }
            if (x21 == 0) {
                x0 = t4;
                goto L_1F384A0;
            }
            Pixelfactor.IP.Engine.Unit.set_Faction(x21, MEM64(sectorPosition + 0xA8));
            t5 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(sectorPosition);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = t5;
                goto L_1F3843C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = t5;
            L_1F3843C:
            t6 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t6 & 1) == 0) goto L_1F38484;
            t7 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(sectorPosition);
            if (t7 == 0) {
                x0 = t7;
                goto L_1F384A0;
            }
            return Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.AddToCargoIfFits(t7, x20, -1); // tail call
            L_1F38484:
            return;
            L_1F384A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F38524 Offset: 0x1F38524
        public bool CanDeploy(Sector deploymentSector, Vector3 deploymentPosition, out Unit blockingUnit)
        {
            if ((*(0x3B0ACA2) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x1 = deploymentSector;
                x19 = deploymentPosition;
                x2 = deploymentPosition;
                x20 = deploymentSector;
                x21 = this;
                x3 = blockingUnit;
                goto L_1F385C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ACA2) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            L_1F385C0:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            t1 = Pixelfactor.IP.Engine.DeployableUnitCargoClass.GetUnitPrefab(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F388B0;
            }
            if (MEM64(t1 + 0xE0) == 0) {
                x0 = t1;
                goto L_1F388B0;
            }
            if (MEM64(MEM64(t1 + 0xE0) + 0x40) == 0) {
                x0 = t1;
                goto L_1F388B0;
            }
            MEM64(deploymentPosition) = 0;
            IL2CPP_WRITE_BARRIER(deploymentPosition, 0);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                f11 = MEM32(MEM64(MEM64(t1 + 0xE0) + 0x40) + 0x34);
                x21 = &slot(typeof(UnityEngine.Object));
                x22 = t1;
                goto L_1F38614;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            f11 = MEM32(MEM64(MEM64(t1 + 0xE0) + 0x40) + 0x34);
            x21 = &slot(typeof(UnityEngine.Object));
            x22 = t1;
            L_1F38614:
            t2 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t2 & 1) == 0) goto L_1F38880;
            if (MEM64(x22 + 0xE0) == 0) {
                x0 = t2;
                goto L_1F388B0;
            }
            if (MEM32(MEM64(x22 + 0xE0) + 0xE0) != 2) goto L_1F38880;
            MEM64(deploymentPosition) = 0;
            IL2CPP_WRITE_BARRIER(deploymentPosition, 0);
            if (MEM64(x22 + 0xE0) == 0) goto L_1F388B0;
            if (MEM32(MEM64(x22 + 0xE0) + 0x38) == 0x40) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x24 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
                x25 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
                x26 = &slot(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
                x27 = 0x3b07000;
                goto L_1F38790;
            }
            if (deploymentSector == 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x24 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
                x25 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
                x26 = &slot(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
                x27 = 0x3b07000;
                goto L_1F388B0;
            }
            t3 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(deploymentSector, 2);
            if (t3 == 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x24 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
                x25 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
                x26 = &slot(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
                x27 = 0x3b07000;
                goto L_1F38790;
            }
            t4 = System.Collections.Generic.HashSet<object>.GetEnumerator(t3);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t4;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            x24 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            x25 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            x26 = &slot(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            x27 = 0x3b07000;
            x28 = 1;
            L_1F386BC:
            t5 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1F38784;
            }
            if (MEM64(x22 + 0xE0) == 0) {
                x0 = t5;
                goto L_1F388B4;
            }
            if (MEM32(MEM64(x22 + 0xE0) + 0x38) == 0x40) {
                x0 = t5;
                goto L_1F38758;
            }
            if (x23 == 0) {
                x0 = t5;
                goto L_1F388BC;
            }
            if (MEM64(x23 + 0xE0) == 0) {
                x0 = t5;
                goto L_1F388B8;
            }
            if (MEM32(MEM64(x23 + 0xE0) + 0x38) == 0x40) {
                x0 = t5;
                goto L_1F38758;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F38714;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F38714:
            if (MEM8(x27 + 0xB16) != 0) goto L_1F38728;
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x27 + 0xB16) = x28;
            L_1F38728:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F3873C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F3873C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F388C4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F388C0;
            L_1F38758:
            t6 = Pixelfactor.IP.Engine.DeployableUnitCargoClass.IsUnitBlockingDeployment(x0, x1, x23, x3, x4);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_1F386BC;
            }
            MEM64(deploymentPosition) = x23;
            IL2CPP_WRITE_BARRIER(deploymentPosition, x23);
            goto L_1F38860;
            L_1F38784:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            L_1F38790:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F387A0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F387A0:
            if (MEM8(x27 + 0xB16) != 0) goto L_1F387BC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x27 + 0xB16) = 1;
            L_1F387BC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F387D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F387D0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F388B0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F388B0;
            if (deploymentSector == 0) goto L_1F388B0;
            t7 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(deploymentSector, 8);
            if (t7 == 0) goto L_1F38880;
            t8 = System.Collections.Generic.HashSet<object>.GetEnumerator(t7);
            local_20 = local_8;
            local_30 = local_18;
            f11 = (f11 + MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x2AC));
            x0 = t8;
            L_1F38820:
            t9 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t9 & 1) == 0) {
                x0 = t9;
                goto L_1F38874;
            }
            t10 = Pixelfactor.IP.Engine.DeployableUnitCargoClass.IsUnitBlockingDeployment(t9, x1, deploymentSector, x3, x4);
            if ((t10 & 1) == 0) {
                x0 = t10;
                goto L_1F38820;
            }
            MEM64(deploymentPosition) = deploymentSector;
            IL2CPP_WRITE_BARRIER(deploymentPosition, deploymentSector);
            L_1F38860:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            x0 = 0;
            goto L_1F38884;
            L_1F38874:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            L_1F38880:
            x0 = 1;
            L_1F38884:
            return x0;
            L_1F388B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F388B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F388B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F388BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F388C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F388C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F388F0;
            L_1F388F0:
            if (x1 != 1) {
                x22 = x0;
                goto L_1F38924;
            }
            t11 = __cxa_begin_catch(x0);
            t12 = __cxa_end_catch(t11);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t11) == 0) goto L_1F38790;
            il2cpp_helper_0xAF5570(MEM64(t11));
            x22 = x0;
            L_1F38924:
            x23 = 0;
            goto L_1F38930;
            L_1F38930:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (x23 == 0) goto L_1F3899C;
            il2cpp_helper_0xAF5570(x23);
            L_1F3894C:
            if (x1 != 1) {
                x22 = x0;
                goto L_1F38980;
            }
            t13 = __cxa_begin_catch(x0);
            t14 = __cxa_end_catch(t13);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t13) == 0) goto L_1F38880;
            il2cpp_helper_0xAF5570(MEM64(t13));
            x22 = x0;
            L_1F38980:
            x19 = 0;
            goto L_1F3898C;
            L_1F3898C:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (x19 != 0) goto L_1F389A4;
            L_1F3899C:
            _Unwind_Resume(x22);
            L_1F389A4:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F389B0 Offset: 0x1F389B0
        private bool IsUnitBlockingDeployment(Sector deploymentSector, Vector3 deploymentPosition, Unit unit, float requiredDistance)
        {
            if (deploymentPosition == 0) {
                x0 = this;
                x1 = deploymentSector;
                x2 = deploymentPosition;
                x3 = unit;
                x4 = requiredDistance;
                goto L_1F38A9C;
            }
            t1 = UnityEngine.Component.get_transform(deploymentPosition);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F38A9C;
            }
            UnityEngine.Transform.get_position(t1);
            if (*(0x3B06710) != 0) {
                f10 = f1;
                f11 = f0;
                f12 = f0;
                f13 = f1;
                f14 = f2;
                f8 = f3;
                f9 = f2;
                x19 = deploymentPosition;
                goto L_1F38A24;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06710) = 1;
            f10 = f1;
            f11 = f0;
            f12 = f0;
            f13 = f1;
            f14 = f2;
            f8 = f3;
            f9 = f2;
            L_1F38A24:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                x0 = typeof(System.Math);
                goto L_1F38A3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            L_1F38A3C:
            if (MEM64(deploymentPosition + 0xE0) == 0) goto L_1F38A9C;
            if (MEM64(MEM64(deploymentPosition + 0xE0) + 0x40) == 0) goto L_1F38A9C;
            return ((sqrt((((f14 - f9) * (f14 - f9)) + (((f12 - f11) * (f12 - f11)) + ((f13 - f10) * (f13 - f10))))) - MEM32(MEM64(MEM64(deploymentPosition + 0xE0) + 0x40) + 0x34)) < 0 ? 1 : 0);
            L_1F38A9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F38AA0 Offset: 0x1F38AA0
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
