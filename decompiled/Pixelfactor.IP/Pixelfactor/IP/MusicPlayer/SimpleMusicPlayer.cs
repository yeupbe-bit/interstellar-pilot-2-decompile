// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.MusicPlayer
// TypeDefIndex: 1020
// ============================================================================
namespace Pixelfactor.IP.MusicPlayer
{
    public class SimpleMusicPlayer : MonoBehaviour
    {
        // ---- Fields ----
        public float FadeOutDuration; // 0x18
        private float fadeOutStartTime; // 0x1C
        private Nullable<float> customFadeOutDuration; // 0x20
        private float maxVolume; // 0x28
        private PlayingTrack playingTrack; // 0x30
        private List<Track> queuedTracks; // 0x38

        // ---- Methods ----

        // RVA: 0x1F019CC Offset: 0x1F019CC
        public PlayingTrack get_PlayingTrack()
        {
            return this.playingTrack;
        }

        // RVA: 0x1F019D4 Offset: 0x1F019D4
        private void set_PlayingTrack(PlayingTrack value)
        {
            if (this.playingTrack == value) goto L_1F019E8;
            MEM64((this + 0x30)) = value;
            IL2CPP_WRITE_BARRIER((this + 0x30), value); // tail call
            return;
            L_1F019E8:
            return;
        }

        // RVA: 0x1F019EC Offset: 0x1F019EC
        public float get_Volume()
        {
            return this;
        }

        // RVA: 0x1F019F4 Offset: 0x1F019F4
        public void set_Volume(float value)
        {
            this.maxVolume = f0;
        }

        // RVA: 0x1F01A94 Offset: 0x1F01A94
        public List<Track> get_QueuedTracks()
        {
            return this.queuedTracks;
        }

        // RVA: 0x1F01A9C Offset: 0x1F01A9C
        public void EnqueueTrack(string audioSourceResourceName, TrackFinishMode finishMode = 0, bool loop = False)
        {
            if ((*(0x3B0AA93) & 1) != 0) {
                x1 = audioSourceResourceName;
                x19 = loop;
                x2 = finishMode;
                x20 = this;
                x21 = finishMode;
                x22 = audioSourceResourceName;
                x24 = &slot(typeof(Pixelfactor.IP.MusicPlayer.Track));
                x3 = loop;
                goto L_1F01AE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.MusicPlayer.Track));
            *(0x3B0AA93) = 1;
            x24 = &slot(typeof(Pixelfactor.IP.MusicPlayer.Track));
            L_1F01AE4:
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_1F01B34;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = audioSourceResourceName;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), audioSourceResourceName);
            MEM32(x0 + 0x18) = finishMode;
            MEM8(x0 + 0x1C) = (loop & 1);
            Pixelfactor.IP.MusicPlayer.SimpleMusicPlayer.EnqueueTrack(this, x0); // tail call
            return;
            L_1F01B34:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F01B40 Offset: 0x1F01B40
        public void EnqueueTrack(Track track)
        {
            if ((*(0x3B0AA94) & 1) != 0) {
                x1 = track;
                x19 = track;
                x20 = this;
                goto L_1F01B70;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Track>.Add()));
            *(0x3B0AA94) = 1;
            L_1F01B70:
            if (this.queuedTracks == 0) {
                x0 = this.queuedTracks;
                goto L_1F01BE8;
            }
            MEM32(this.queuedTracks + 0x1C) = (MEM32(this.queuedTracks + 0x1C) + 1);
            if (MEM64(this.queuedTracks + 0x10) == 0) {
                x0 = this.queuedTracks;
                goto L_1F01BE8;
            }
            if (MEM64(this.queuedTracks + 0x18) >= MEM32(MEM64(this.queuedTracks + 0x10) + 0x18)) {
                x9 = methodof(System.Collections.Generic.List<Track>.Add());
                goto L_1F01BCC;
            }
            MEM32(this.queuedTracks + 0x18) = (MEM64(this.queuedTracks + 0x18) + 1);
            MEM64((MEM64(this.queuedTracks + 0x10) + MEM64(this.queuedTracks + 0x18)) + 0x20) = track;
            IL2CPP_WRITE_BARRIER(((MEM64(this.queuedTracks + 0x10) + MEM64(this.queuedTracks + 0x18)) + 0x20), track); // tail call
            return;
            L_1F01BCC:
            System.Collections.Generic.List<object>.AddWithResize(((MEM64(this.queuedTracks + 0x10) + MEM64(this.queuedTracks + 0x18)) + 0x20), track); // tail call
            return;
            L_1F01BE8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F01BEC Offset: 0x1F01BEC
        public void InsertInQueue(Track track)
        {
            if ((*(0x3B0AA95) & 1) != 0) {
                x1 = track;
                x19 = track;
                x20 = this;
                goto L_1F01C1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Track>.Insert()));
            *(0x3B0AA95) = 1;
            L_1F01C1C:
            if (this.queuedTracks == 0) {
                x0 = this.queuedTracks;
                goto L_1F01C44;
            }
            System.Collections.Generic.List<object>.Insert(this.queuedTracks, 0, track); // tail call
            return;
            L_1F01C44:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F01C48 Offset: 0x1F01C48
        public void StopPlayingTrack()
        {
            MEM64((this + 0x30) - 0x10) = 0;
            if (this.playingTrack == 0) goto L_1F01CAC;
            Pixelfactor.IP.MusicPlayer.SimpleMusicPlayer.DestroyCurrentTrackAudioSource(this);
            if (this.playingTrack == 0) goto L_1F01CB8;
            if (MEM64(this.playingTrack + 0x18) == 0) {
                x1 = MEM64(this.playingTrack + 0x18);
                goto L_1F01CB8;
            }
            if (MEM32(MEM64(this.playingTrack + 0x18) + 0x18) != 1) {
                x19 = (this + 0x30);
                goto L_1F01C94;
            }
            Pixelfactor.IP.MusicPlayer.SimpleMusicPlayer.EnqueueTrack(this, MEM64(this.playingTrack + 0x18));
            if (this.playingTrack == 0) goto L_1F01CAC;
            x19 = (this + 0x30);
            L_1F01C94:
            MEM64(x19) = 0;
            IL2CPP_WRITE_BARRIER(x19, 0); // tail call
            return;
            L_1F01CAC:
            return;
            L_1F01CB8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F01D88 Offset: 0x1F01D88
        public void ClearAllTracksWithFadeOut(Nullable<float> fadeOutDuration)
        {
            if ((*(0x3B0AA96) & 1) != 0) {
                x0 = this;
                x1 = fadeOutDuration;
                x19 = this;
                x20 = fadeOutDuration;
                goto L_1F01DB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Track>.Clear()));
            *(0x3B0AA96) = 1;
            L_1F01DB8:
            if (this.queuedTracks == 0) goto L_1F01E18;
            MEM32(this.queuedTracks + 0x18) = 0;
            MEM32(this.queuedTracks + 0x1C) = (MEM32(this.queuedTracks + 0x1C) + 1);
            if (MEM32(this.queuedTracks + 0x18) < 1) {
                x2 = MEM32(this.queuedTracks + 0x18);
                goto L_1F01DE4;
            }
            System.Array.Clear(MEM64(this.queuedTracks + 0x10), 0, MEM32(this.queuedTracks + 0x18));
            L_1F01DE4:
            if (this.playingTrack == 0) goto L_1F01E0C;
            if (MEM32(this.playingTrack + 0x20) != 0) goto L_1F01E0C;
            this.customFadeOutDuration = fadeOutDuration;
            MEM32(this.playingTrack + 0x20) = 1;
            t1 = UnityEngine.Time.get_realtimeSinceStartup();
            this.fadeOutStartTime = t1;
            L_1F01E0C:
            return;
            L_1F01E18:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F01E48 Offset: 0x1F01E48
        public void FadeOutIfPlaying()
        {
            if (this.playingTrack == 0) goto L_1F01E74;
            if (MEM32(this.playingTrack + 0x20) != 0) goto L_1F01E74;
            MEM32(this.playingTrack + 0x20) = 1;
            t1 = UnityEngine.Time.get_realtimeSinceStartup();
            this.fadeOutStartTime = t1;
            L_1F01E74:
            return;
        }

        // RVA: 0x1F01E7C Offset: 0x1F01E7C
        private void Update()
        {
            if (this.playingTrack == 0) {
                x19 = this;
                goto L_1F01ECC;
            }
            if (MEM32(this.playingTrack + 0x20) == 1) goto L_1F01ED8;
            if (MEM32(this.playingTrack + 0x20) != 0) goto L_1F01EC4;
            t1 = Pixelfactor.IP.MusicPlayer.SimpleMusicPlayer.ClearPlayingTrackIfInvalid(this);
            if ((t1 & 1) != 0) goto L_1F01EC4;
            if (this.playingTrack == 0) {
                x0 = t1;
                goto L_1F01F1C;
            }
            if (MEM64(this.playingTrack + 0x10) == 0) {
                x0 = MEM64(this.playingTrack + 0x10);
                goto L_1F01F1C;
            }
            t2 = UnityEngine.AudioSource.get_isPlaying(MEM64(this.playingTrack + 0x10));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F01EE4;
            }
            L_1F01EC4:
            return;
            L_1F01ECC:
            Pixelfactor.IP.MusicPlayer.SimpleMusicPlayer.CheckQueuedTracks(this); // tail call
            return;
            L_1F01ED8:
            Pixelfactor.IP.MusicPlayer.SimpleMusicPlayer.UpdateFadeOut(this); // tail call
            return;
            L_1F01EE4:
            if (this.playingTrack == 0) goto L_1F01F1C;
            if (MEM64(this.playingTrack + 0x18) == 0) goto L_1F01F1C;
            if (MEM8(MEM64(this.playingTrack + 0x18) + 0x1C) == 0) goto L_1F01F10;
            if (MEM64(this.playingTrack + 0x10) == 0) {
                x0 = MEM64(this.playingTrack + 0x10);
                goto L_1F01F1C;
            }
            UnityEngine.AudioSource.Play(MEM64(this.playingTrack + 0x10)); // tail call
            return;
            L_1F01F10:
            Pixelfactor.IP.MusicPlayer.SimpleMusicPlayer.StopPlayingTrack(this); // tail call
            return;
            L_1F01F1C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F01F20 Offset: 0x1F01F20
        private bool ClearPlayingTrackIfInvalid()
        {
            if ((*(0x3B0AA97) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F01F4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AA97) = 1;
            L_1F01F4C:
            if (this.playingTrack == 0) goto L_1F01FB4;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = (this + 0x30);
                x20 = MEM64(this.playingTrack + 0x10);
                goto L_1F01F70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = (this + 0x30);
            x20 = MEM64(this.playingTrack + 0x10);
            L_1F01F70:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F01FA4;
            if (MEM64(x19) == 0) goto L_1F01F9C;
            MEM64(x19) = 0;
            IL2CPP_WRITE_BARRIER(x19, 0);
            L_1F01F9C:
            x0 = 1;
            goto L_1F01FA8;
            L_1F01FA4:
            x0 = 0;
            L_1F01FA8:
            return x0;
            L_1F01FB4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F01FB8 Offset: 0x1F01FB8
        private void UpdateFadeOut()
        {
            if ((*(0x3B0AA98) & 1) != 0) {
                x19 = this;
                goto L_1F01FF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.GetValueOrDefault()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_HasValue()));
            *(0x3B0AA98) = 1;
            L_1F01FF0:
            t1 = UnityEngine.Time.get_realtimeSinceStartup();
            if ((t1 - this.fadeOutStartTime) <= MEM32(this[(this.customFadeOutDuration == 0 ? 0x18 : 0x24)])) goto L_1F02030;
            Pixelfactor.IP.MusicPlayer.SimpleMusicPlayer.StopPlayingTrack(this); // tail call
            return;
            L_1F02030:
            Pixelfactor.IP.MusicPlayer.SimpleMusicPlayer.FadeOutTrackVolume(this, x1); // tail call
            return;
        }

        // RVA: 0x1F0220C Offset: 0x1F0220C
        private void FadeOutTrackVolume(float elapsedTime)
        {
            if ((*(0x3B0AA99) & 1) != 0) {
                f8 = f0;
                x0 = this;
                x1 = elapsedTime;
                x19 = this;
                goto L_1F0224C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.GetValueOrDefault()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_HasValue()));
            *(0x3B0AA99) = 1;
            f8 = f0;
            L_1F0224C:
            if (this.playingTrack == 0) goto L_1F022A8;
            if (MEM64(this.playingTrack + 0x10) == 0) {
                x0 = MEM64(this.playingTrack + 0x10);
                goto L_1F022A8;
            }
            UnityEngine.AudioSource.set_volume(MEM64(this.playingTrack + 0x10), 0); // tail call
            return;
            L_1F022A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F01E1C Offset: 0x1F01E1C
        private void StartFadeOut()
        {
            if (this.playingTrack == 0) goto L_1F01E40;
            MEM32(this.playingTrack + 0x20) = 1;
            t1 = UnityEngine.Time.get_realtimeSinceStartup();
            this.fadeOutStartTime = t1;
            L_1F01E40:
            return;
        }

        // RVA: 0x1F0203C Offset: 0x1F0203C
        private void CheckQueuedTracks()
        {
            if ((*(0x3B0AA9A) & 1) != 0) {
                x19 = this;
                goto L_1F020B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Track>.RemoveAt()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Track>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Track>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("MusicPlayer could not load up audiosource from prefab: " /* string literal */);
            *(0x3B0AA9A) = 1;
            L_1F020B4:
            if (this.queuedTracks == 0) {
                x0 = this.queuedTracks;
                goto L_1F02208;
            }
            if (MEM32(this.queuedTracks + 0x18) < 1) goto L_1F021A0;
            t1 = System.Collections.Generic.List<object>.get_Item(this.queuedTracks, 0);
            if (this.queuedTracks == 0) {
                x0 = t1;
                goto L_1F02208;
            }
            System.Collections.Generic.List<object>.RemoveAt(this.queuedTracks, 0);
            if (t1 == 0) goto L_1F02208;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = t1;
                x21 = MEM64(t1 + 0x10);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F02128;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = t1;
            x21 = MEM64(t1 + 0x10);
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F02128:
            t2 = Pixelfactor.IP.Engine.EngineASX.LoadMusicAudioSource(x21);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x22 = t2;
                goto L_1F0214C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x22 = t2;
            L_1F0214C:
            t3 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t3 & 1) == 0) goto L_1F021B0;
            t4 = Pixelfactor.IP.MusicPlayer.SimpleMusicPlayer.PlayTrack(this, x20, x22);
            if (this.playingTrack == t4) {
                x0 = t4;
                x8 = this.playingTrack;
                goto L_1F02194;
            }
            MEM64((this + 0x30)) = t4;
            IL2CPP_WRITE_BARRIER((this + 0x30), t4);
            x8 = MEM64((this + 0x30));
            L_1F02194:
            if (x8 == 0) goto L_1F02208;
            MEM32(x8 + 0x20) = 0;
            goto L_1F021F4;
            L_1F021A0:
            return;
            L_1F021B0:
            t5 = System.String.Concat("MusicPlayer could not load up audiosource from prefab: " /* string literal */, x21);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = t5;
                goto L_1F021E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = t5;
            L_1F021E8:
            UnityEngine.Debug.LogWarning(x20);
            L_1F021F4:
            Pixelfactor.IP.MusicPlayer.SimpleMusicPlayer.SetTrackVolumeToMax(this); // tail call
            return;
            L_1F02208:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F01CBC Offset: 0x1F01CBC
        private void DestroyCurrentTrackAudioSource()
        {
            if ((*(0x3B0AA9B) & 1) != 0) {
                x19 = this;
                goto L_1F01CE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AA9B) = 1;
            L_1F01CE8:
            if (this.playingTrack == 0) goto L_1F01D78;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.playingTrack + 0x10);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F01D0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.playingTrack + 0x10);
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F01D0C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F01D78;
            if (this.playingTrack == 0) {
                x0 = t1;
                goto L_1F01D84;
            }
            if (MEM64(this.playingTrack + 0x10) == 0) {
                x0 = MEM64(this.playingTrack + 0x10);
                goto L_1F01D84;
            }
            t2 = UnityEngine.Component.get_gameObject(MEM64(this.playingTrack + 0x10));
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t2;
                goto L_1F01D50;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t2;
            L_1F01D50:
            UnityEngine.Object.Destroy(x20);
            if (this.playingTrack == 0) {
                x0 = this.playingTrack;
                goto L_1F01D84;
            }
            MEM64(this.playingTrack + 0x10) = 0;
            IL2CPP_WRITE_BARRIER((this.playingTrack + 0x10), 0); // tail call
            return;
            L_1F01D78:
            return;
            L_1F01D84:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F022AC Offset: 0x1F022AC
        private PlayingTrack PlayTrack(Track track, AudioSource prefab)
        {
            if ((*(0x3B0AA9C) & 1) != 0) {
                x1 = track;
                x19 = track;
                x2 = prefab;
                x20 = this;
                x21 = prefab;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F02304;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Object.Instantiate<AudioSource>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.MusicPlayer.PlayingTrack));
            *(0x3B0AA9C) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F02304:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x22 = &slot(methodof(UnityEngine.Object.Instantiate<AudioSource>()));
                goto L_1F0231C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x22 = &slot(methodof(UnityEngine.Object.Instantiate<AudioSource>()));
            L_1F0231C:
            t1 = UnityEngine.Object.Instantiate<object>(prefab);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F02418;
            }
            t2 = UnityEngine.Component.get_transform(t1);
            t3 = UnityEngine.Component.get_transform(this);
            if (t2 == 0) {
                x0 = t3;
                goto L_1F02418;
            }
            UnityEngine.Transform.SetParent(t2, t3);
            t4 = UnityEngine.Component.get_transform(t1);
            if (*(0x3B0666F) != 0) {
                x0 = t4;
                x21 = t1;
                x22 = t4;
                goto L_1F0238C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            x21 = t1;
            x22 = t4;
            L_1F0238C:
            if (x22 == 0) goto L_1F02418;
            UnityEngine.Transform.set_localPosition(x22, 0);
            UnityEngine.AudioSource.set_volume(x21, 0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.MusicPlayer.PlayingTrack));
            if (x0 == 0) goto L_1F02418;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = x21;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), x21);
            MEM64(x0 + 0x18) = track;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), track);
            return x0;
            L_1F02418:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F019FC Offset: 0x1F019FC
        private void SetTrackVolumeToMax()
        {
            if ((*(0x3B0AA9D) & 1) != 0) {
                x19 = this;
                goto L_1F01A28;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AA9D) = 1;
            L_1F01A28:
            if (this.playingTrack == 0) goto L_1F01A84;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.playingTrack + 0x10);
                goto L_1F01A4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.playingTrack + 0x10);
            L_1F01A4C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F01A84;
            if (this.playingTrack == 0) {
                x0 = t1;
                goto L_1F01A90;
            }
            if (MEM64(this.playingTrack + 0x10) == 0) {
                x0 = MEM64(this.playingTrack + 0x10);
                goto L_1F01A90;
            }
            UnityEngine.AudioSource.set_volume(MEM64(this.playingTrack + 0x10), 0); // tail call
            return;
            L_1F01A84:
            return;
            L_1F01A90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F0241C Offset: 0x1F0241C
        public void .ctor()
        {
            if ((*(0x3B0AA9E) & 1) != 0) {
                x0 = this;
                x19 = this;
                x20 = &slot(typeof(System.Collections.Generic.List<Track>));
                x21 = &slot(methodof(System.Nullable<float>..ctor()));
                goto L_1F02474;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Track>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Track>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            *(0x3B0AA9E) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<Track>));
            x21 = &slot(methodof(System.Nullable<float>..ctor()));
            L_1F02474:
            this.FadeOutDuration = 0x40000000;
            local_8 = 0;
            System.Nullable<float>.ctor((sp + 8), MEM64(x21));
            this.maxVolume = 0x3f800000;
            this.customFadeOutDuration = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1F024EC;
            System.Collections.Generic.List<object>.ctor(x0);
            this.queuedTracks = x0;
            IL2CPP_WRITE_BARRIER((this + 0x38), x0);
            UnityEngine.MonoBehaviour.ctor(this);
            return;
            L_1F024EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
