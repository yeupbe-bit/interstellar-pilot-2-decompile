// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Core
// TypeDefIndex: 2165
// ============================================================================
namespace Pixelfactor.IP.Engine.Core
{
    public class AvatarController : MonoBehaviour
    {
        // ---- Fields ----
        public AvatarGenerator AvatarGenerator; // 0x18
        public AvatarResourceLoader AvatarResourceLoader; // 0x20
        public List<AvatarProfile> HumanAvatarProfiles; // 0x28
        public List<AvatarProfile> AllAvatarProfiles; // 0x30
        public List<AvatarProfile> HumanPunkAvatarProfiles; // 0x38
        public List<AvatarProfile> HumanCleanAvatarProfiles; // 0x40
        private Dictionary<int, AvatarProfile> avatarProfilesById; // 0x48

        // ---- Methods ----

        // RVA: 0x212ADC4 Offset: 0x212ADC4
        public void Init()
        {
            if ((*(0x3B0BDF6) & 1) != 0) {
                x19 = this;
                goto L_212AE7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, AvatarProfile>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, AvatarProfile>.ContainsKey()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<AvatarProfile>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<AvatarProfile>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<AvatarProfile>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AvatarProfile>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AvatarProfile>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT("Duplicate avatar profile id \"{0}\" found" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("No avatar profiles found" /* string literal */);
            *(0x3B0BDF6) = 1;
            L_212AE7C:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.AvatarResourceLoader == 0) {
                x0 = this.AvatarResourceLoader;
                goto L_212AFFC;
            }
            Pixelfactor.IP.Avatars.AvatarResourceLoader.Load(this.AvatarResourceLoader);
            if (this.AllAvatarProfiles == 0) {
                x0 = this.AllAvatarProfiles;
                goto L_212AFFC;
            }
            if (MEM32(this.AllAvatarProfiles + 0x18) != 0) {
                x0 = this.AllAvatarProfiles;
                x23 = &slot(typeof(UnityEngine.Debug));
                goto L_212AED8;
            }
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = &slot("No avatar profiles found" /* string literal */);
                x23 = &slot(typeof(UnityEngine.Debug));
                goto L_212AEC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = &slot("No avatar profiles found" /* string literal */);
            x23 = &slot(typeof(UnityEngine.Debug));
            L_212AEC4:
            UnityEngine.Debug.LogError(MEM64(x20));
            if (this.AllAvatarProfiles == 0) {
                x0 = this.AllAvatarProfiles;
                goto L_212AFFC;
            }
            x0 = this.AllAvatarProfiles;
            L_212AED8:
            t1 = System.Collections.Generic.List<object>.GetEnumerator(x0);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<AvatarProfile>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<AvatarProfile>.MoveNext()));
            x25 = &slot(methodof(System.Collections.Generic.Dictionary<int, AvatarProfile>.ContainsKey()));
            x26 = &slot(typeof(int));
            x27 = &slot("Duplicate avatar profile id \"{0}\" found" /* string literal */);
            x28 = &slot(methodof(System.Collections.Generic.Dictionary<int, AvatarProfile>.Add()));
            L_212AF2C:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_212AFC4;
            }
            if (x20 == 0) {
                x0 = t2;
                goto L_212AFF0;
            }
            if (this.avatarProfilesById == 0) {
                x0 = this.avatarProfilesById;
                goto L_212AFF4;
            }
            t3 = System.Collections.Generic.Dictionary<int, object>.ContainsKey(this.avatarProfilesById, MEM32(x20 + 0x18));
            if ((t3 & 1) == 0) goto L_212AFA8;
            local_8 = MEM32(x20 + 0x18);
            il2cpp_helper_0xB0EA88(MEM64(x26));
            t4 = System.String.Format(MEM64(x27), x0);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = t4;
                goto L_212AF94;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = t4;
            L_212AF94:
            UnityEngine.Debug.LogError(x21, x20);
            goto L_212AF2C;
            L_212AFA8:
            if (this.avatarProfilesById == 0) {
                x0 = this.avatarProfilesById;
                goto L_212AFF8;
            }
            System.Collections.Generic.Dictionary<int, object>.Add(this.avatarProfilesById, MEM32(x20 + 0x18), x20);
            goto L_212AF2C;
            L_212AFC4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_212AFD0:
            return;
            L_212AFF0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_212AFF4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_212AFF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_212AFFC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_212B020;
            L_212B020:
            if (x1 != 1) {
                x19 = x0;
                goto L_212B058;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t5) == 0) goto L_212AFD0;
            il2cpp_helper_0xAF5570(MEM64(t5));
            x19 = x0;
            L_212B058:
            x20 = 0;
            goto L_212B064;
            L_212B064:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_212B07C;
            _Unwind_Resume(x19);
            L_212B07C:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x212B088 Offset: 0x212B088
        public AvatarProfile GetAvatarProfileById(int id)
        {
            if ((*(0x3B0BDF7) & 1) != 0) {
                x19 = id;
                x20 = this;
                x21 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, AvatarProfile>()));
                goto L_212B0C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, AvatarProfile>()));
            *(0x3B0BDF7) = 1;
            x21 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, AvatarProfile>()));
            L_212B0C4:
            return System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.avatarProfilesById, id); // tail call
        }

        // RVA: 0x212B0E0 Offset: 0x212B0E0
        public void UpdateAvatarRenderer(AvatarRenderer avatarRenderer, Person person)
        {
            if ((*(0x3B0BDF8) & 1) != 0) {
                x0 = this;
                x1 = avatarRenderer;
                x19 = person;
                x2 = person;
                x20 = avatarRenderer;
                goto L_212B13C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<AvatarProfile>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Random));
            *(0x3B0BDF8) = 1;
            L_212B13C:
            if (person == 0) goto L_212B2CC;
            il2cpp_helper_0xB0EBB0(typeof(System.Random));
            if (x0 == 0) goto L_212B2D0;
            System.Random.ctor(x0, MEM32(person + 0x20));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = x0;
                x22 = MEM64(person + 0x28);
                goto L_212B188;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = x0;
            x22 = MEM64(person + 0x28);
            L_212B188:
            t1 = UnityEngine.Object.op_Equality(x22, 0);
            if ((t1 & 1) == 0) {
                x23 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x24 = 0x3b07000;
                goto L_212B218;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x23 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x24 = 0x3b07000;
                goto L_212B1B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x23 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            x24 = 0x3b07000;
            L_212B1B8:
            if (MEM8(x24 + 0xB16) != 0) goto L_212B1D4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x24 + 0xB16) = 1;
            L_212B1D4:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_212B1E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_212B1E8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_212B2E8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x88) == 0) goto L_212B2EC;
            t2 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x88) + 0x28), x21);
            x22 = t2;
            L_212B218:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_212B228;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_212B228:
            if (MEM8(x24 + 0xB16) != 0) goto L_212B244;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x24 + 0xB16) = 1;
            L_212B244:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_212B258;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_212B258:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_212B2D4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x88) == 0) goto L_212B2D8;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x88) + 0x18) == 0) {
                x0 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x88) + 0x18);
                goto L_212B2DC;
            }
            t3 = Pixelfactor.IP.Avatars.AvatarGenerator.GenerateRandom(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x88) + 0x18), x22, MEM8(person + 0x91), x21);
            if (avatarRenderer == 0) {
                x0 = t3;
                x1 = t3;
                goto L_212B2E0;
            }
            Pixelfactor.IP.Avatars.AvatarRenderer.SetAvatar(avatarRenderer, t3);
            t4 = UnityEngine.Component.get_gameObject(avatarRenderer);
            if (t4 == 0) {
                x0 = t4;
                goto L_212B2E4;
            }
            UnityEngine.GameObject.SetActive(t4, 1);
            return;
            L_212B2CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_212B2D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_212B2D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_212B2D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_212B2DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_212B2E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_212B2E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_212B2E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_212B2EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_212B324;
            L_212B324:
            if (x1 != 1) {
                x21 = x0;
                goto L_212B3F8;
            }
            t5 = __cxa_begin_catch(x0);
            il2cpp_helper_0xB0E95C(typeof(System.Exception));
            il2cpp_helper_0xB0EEE4(x0);
            if ((x0 & 1) == 0) {
                x21 = t5;
                goto L_212B3D0;
            }
            t6 = __cxa_end_catch(x0);
            if (avatarRenderer == 0) {
                x0 = t6;
                x21 = MEM64(t5);
                goto L_212B3CC;
            }
            t7 = UnityEngine.Component.get_gameObject(avatarRenderer);
            if (t7 == 0) {
                x0 = t7;
                x21 = MEM64(t5);
                goto L_212B3CC;
            }
            UnityEngine.GameObject.SetActive(t7, 0);
            il2cpp_helper_0xB0E95C(typeof(UnityEngine.Debug));
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = MEM64(t5);
                goto L_212B398;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x21 = MEM64(t5);
            L_212B398:
            il2cpp_helper_0xB0E95C("Error showing avatar for pilot" /* string literal */);
            UnityEngine.Debug.LogError(x0, person);
            UnityEngine.Debug.LogError(x21); // tail call
            return;
            L_212B3CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_212B3D0:
            t8 = __cxa_allocate_exception(8);
            MEM64(t8) = MEM64(x21);
            t9 = __cxa_throw(t8);
            __cxa_end_catch(t9);
            x21 = t9;
            L_212B3F8:
            t10 = _Unwind_Resume(x21);
            il2cpp_helper_0x8B290C(t10);
        }

        // RVA: 0x212B404 Offset: 0x212B404
        public void .ctor()
        {
            if ((*(0x3B0BDF9) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.Dictionary<int, AvatarProfile>));
                goto L_212B444;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, AvatarProfile>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<int, AvatarProfile>));
            *(0x3B0BDF9) = 1;
            x21 = &slot(typeof(System.Collections.Generic.Dictionary<int, AvatarProfile>));
            L_212B444:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_212B48C;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0, 8);
            this.avatarProfilesById = x0;
            IL2CPP_WRITE_BARRIER((this + 0x48), x0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_212B48C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
