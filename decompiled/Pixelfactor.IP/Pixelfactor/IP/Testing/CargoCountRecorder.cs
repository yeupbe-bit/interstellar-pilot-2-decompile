// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Testing
// TypeDefIndex: 945
// ============================================================================
namespace Pixelfactor.IP.Testing
{
    public class CargoCountRecorder : MonoBehaviour
    {
        // ---- Fields ----
        private StreamWriter writer; // 0x18
        public float WriteInterval; // 0x20
        public string FilePath; // 0x28
        private float nextWriteTime; // 0x30

        // ---- Methods ----

        // RVA: 0x1EBF394 Offset: 0x1EBF394
        private void Start()
        {
        }

        // RVA: 0x1EBF398 Offset: 0x1EBF398
        private void CreateWriter()
        {
            if ((*(0x3B0A811) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.IO.Path));
                goto L_1EBF3D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IO.Path));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IO.StreamWriter));
            *(0x3B0A811) = 1;
            x21 = &slot(typeof(System.IO.Path));
            L_1EBF3D8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.FilePath;
                goto L_1EBF3EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.FilePath;
            L_1EBF3EC:
            t1 = System.IO.Path.GetDirectoryName(x20);
            t2 = System.IO.Directory.Exists(t1);
            if ((t2 & 1) != 0) goto L_1EBF42C;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.FilePath;
                goto L_1EBF418;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.FilePath;
            L_1EBF418:
            t3 = System.IO.Path.GetDirectoryName(x20);
            System.IO.Directory.CreateDirectory(t3);
            L_1EBF42C:
            t4 = System.IO.File.Exists(this.FilePath);
            if ((t4 & 1) == 0) {
                x20 = &slot(typeof(System.IO.StreamWriter));
                goto L_1EBF450;
            }
            System.IO.File.Delete(this.FilePath);
            x20 = &slot(typeof(System.IO.StreamWriter));
            L_1EBF450:
            t5 = System.IO.File.OpenWrite(this.FilePath);
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1EBF498;
            System.IO.StreamWriter.ctor(x0, t5);
            this.writer = x0;
            IL2CPP_WRITE_BARRIER((this + 0x18), x0); // tail call
            return;
            L_1EBF498:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EBF49C Offset: 0x1EBF49C
        private void Update()
        {
            if ((*(0x3B0A812) & 1) != 0) {
                x19 = this;
                goto L_1EBF4C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0A812) = 1;
            L_1EBF4C8:
            t1 = UnityEngine.Time.get_time();
            if (t1 <= this.nextWriteTime) goto L_1EBF520;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.EngineASX);
                goto L_1EBF4F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x0 = typeof(Pixelfactor.IP.Engine.EngineASX);
            L_1EBF4F8:
            if (MEM8(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1EBF520;
            Pixelfactor.IP.Testing.CargoCountRecorder.WriteCargoCounts(x0, this.writer);
            t2 = UnityEngine.Time.get_time();
            this.nextWriteTime = (t2 + this.WriteInterval);
            L_1EBF520:
            return;
        }

        // RVA: 0x1EBF7D0 Offset: 0x1EBF7D0
        private void OnDestroy()
        {
            if (this.writer == 0) goto L_1EBF7E0;
            System.IO.TextWriter.Dispose(this.writer); // tail call
            return;
            L_1EBF7E0:
            return;
        }

        // RVA: 0x1EBF52C Offset: 0x1EBF52C
        public void WriteCargoCounts(StreamWriter writer)
        {
            if ((*(0x3B0A813) & 1) != 0) {
                x1 = writer;
                x19 = writer;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EBF5C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(double));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoClass>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoClass>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoClass>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoClass>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT("{0},{1},{2}" /* string literal */);
            *(0x3B0A813) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EBF5C8:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1EBF5E0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1EBF5E0:
            if (*(0x3B067FB) != 0) goto L_1EBF600;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1EBF600:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1EBF614;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1EBF614:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1EBF748;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x360) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x360);
                goto L_1EBF748;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x360));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x20 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoClass>.Dispose()));
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoClass>.MoveNext()));
            x26 = &slot(typeof(double));
            x27 = &slot(typeof(int));
            x28 = &slot("{0},{1},{2}" /* string literal */);
            L_1EBF674:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1EBF714;
            }
            if (0x3b06000 == 0) {
                x0 = t2;
                goto L_1EBF740;
            }
            if (*(0x3B0604A) == 0) {
                x0 = t2;
                goto L_1EBF674;
            }
            if (*(0x3B06025) != 0) {
                x0 = t2;
                goto L_1EBF674;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.GetCargoCount(x20, 0x3b06000);
            local_8 = MEM64(x20 + 0x600);
            il2cpp_helper_0xB0EA88(MEM64(x26));
            local_4c = t3;
            il2cpp_helper_0xB0EA88(MEM64(x27));
            t4 = System.String.Format(MEM64(x28), x0, *(0x3B06030), x0);
            if (writer == 0) {
                x0 = t4;
                x1 = t4;
                goto L_1EBF744;
            }
            t5 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x258))(writer, t4, MEM64(MEM64(writer) + 0x260), x3, x4, x5, x6, x7);
            x0 = t5;
            goto L_1EBF674;
            L_1EBF714:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1EBF720:
            return;
            L_1EBF740:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EBF744:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EBF748:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1EBF768;
            L_1EBF768:
            if (x1 != 1) {
                x19 = x0;
                goto L_1EBF7A0;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t6) == 0) goto L_1EBF720;
            il2cpp_helper_0xAF5570(MEM64(t6));
            x19 = x0;
            L_1EBF7A0:
            x20 = 0;
            goto L_1EBF7AC;
            L_1EBF7AC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1EBF7C4;
            _Unwind_Resume(x19);
            L_1EBF7C4:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1EBF7E4 Offset: 0x1EBF7E4
        public void .ctor()
        {
            if ((*(0x3B0A814) & 1) != 0) {
                x19 = this;
                x20 = &slot("C:\\temp\\asx\\cargo_counts.csv" /* string literal */);
                goto L_1EBF818;
            }
            IL2CPP_RUNTIME_CLASS_INIT("C:\\temp\\asx\\cargo_counts.csv" /* string literal */);
            *(0x3B0A814) = 1;
            x20 = &slot("C:\\temp\\asx\\cargo_counts.csv" /* string literal */);
            L_1EBF818:
            this.WriteInterval = 0x42700000;
            this.FilePath = MEM64(x20);
            IL2CPP_WRITE_BARRIER((this + 0x28), MEM64(x20));
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
