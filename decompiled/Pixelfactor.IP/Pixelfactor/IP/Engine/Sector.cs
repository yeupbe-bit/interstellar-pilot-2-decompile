// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1129
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class Sector : MonoBehaviour
    {
        // ---- Fields ----
        internal HashSet<Faction> factionsWithShipsInSector; // 0x18
        internal float lastCompiledFactionsWithShipsInSector; // 0x20
        public double AsteroidRespawnCooldownTime; // 0x28
        public float LightDirectionFudge; // 0x30
        private double lastTimeChangedControl; // 0x38
        private HashSet<Faction> factionsHeadquarteredInThisSector; // 0x40
        private int jumpDistanceToNearestControlledSector; // 0x48
        private Quaternion backgroundRotation; // 0x4C
        public SectorType SectorType; // 0x5C
        public int RandomSeed; // 0x60
        private Dictionary<UnitType, HashSet<Unit>> unitsByType; // 0x68
        private static Dictionary<Sector, int> connectingSectors; // 0x0
        private static Queue<Sector.ConnectingSceneNode> connectingSceneNodeQueue; // 0x8
        public int UniqueId; // 0x70
        public Quaternion LightRotation; // 0x74
        public string Description; // 0x88
        private EngineASX engine; // 0x90
        public float GateDistanceMultiplier; // 0x98
        private bool hasInit; // 0x9C
        public Vector3 MapPosition; // 0xA0
        public string Name; // 0xB0
        private List<SectorNeighbour> neighbors; // 0xB8
        public float SecurityLevel; // 0xC0
        public float UnclampedSecurityLevel; // 0xC4
        public string ThumbnailImageName; // 0xC8
        public Color SkyTintColor; // 0xD0
        public float SkyExposure; // 0xE0
        public Color AmbientLightColor; // 0xE4
        public Color DirectionLightColor; // 0xF4
        public float DirectionLightIntensity; // 0x104
        public AsteroidType AsteroidType; // 0x108
        private Faction controllingFaction; // 0x110
        private bool hasPlanets; // 0x118
        private bool hasGasClouds; // 0x119
        private bool hasAsteroidClusters; // 0x11A
        private float distanceFromUniverseCenter; // 0x11C
        private float distanceFromUniverseCenter01; // 0x120
        private float lastTimeMineDeployed; // 0x124

        // ---- Methods ----

        // RVA: 0x1F24224 Offset: 0x1F24224
        public HashSet<Faction> get_FactionsWithShipsInSector()
        {
            return this.factionsWithShipsInSector;
        }

        // RVA: 0x1F2422C Offset: 0x1F2422C
        public Faction get_ControllingFaction()
        {
            return this.controllingFaction;
        }

        // RVA: 0x1F24234 Offset: 0x1F24234
        public void ChangeControllingFaction(Faction faction, bool setTimeOfChange)
        {
            if ((*(0x3B0ABCF) & 1) != 0) {
                x1 = faction;
                x19 = this;
                x2 = setTimeOfChange;
                x20 = setTimeOfChange;
                x23 = faction;
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_1F24284;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ABCF) = 1;
            x24 = &slot(typeof(UnityEngine.Object));
            L_1F24284:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = this.controllingFaction;
                goto L_1F24298;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = this.controllingFaction;
            L_1F24298:
            t1 = UnityEngine.Object.op_Inequality(x21, faction);
            if ((t1 & 1) == 0) goto L_1F243FC;
            MEM64((this + 0x110)) = faction;
            IL2CPP_WRITE_BARRIER((this + 0x110), faction);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = MEM64((this + 0x110));
                x22 = (this + 0x110);
                goto L_1F242D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = MEM64((this + 0x110));
            x22 = (this + 0x110);
            L_1F242D4:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1F242FC;
            if (x21 == 0) {
                x0 = t2;
                goto L_1F24410;
            }
            Pixelfactor.IP.Engine.Factions.Faction.OnSectorNotControlled(x21, this);
            L_1F242FC:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x23 = MEM64(x22);
                goto L_1F24310;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x23 = MEM64(x22);
            L_1F24310:
            t3 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t3 & 1) == 0) goto L_1F24338;
            if (MEM64(x22) == 0) {
                x0 = MEM64(x22);
                goto L_1F24410;
            }
            Pixelfactor.IP.Engine.Factions.Faction.OnSectorControlled(MEM64(x22), this);
            L_1F24338:
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F24350;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F24350:
            if (*(0x3B067FB) != 0) {
                x23 = 0x3b06000;
                goto L_1F24370;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x23 = 0x3b06000;
            L_1F24370:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1F24384;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1F24384:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F24410;
            }
            Pixelfactor.IP.Engine.EngineASX.NotifySectorControlChanged(MEM64(MEM64(x0 + 0xB8) + 0x10), this, x21, this.controllingFaction);
            if ((setTimeOfChange & 1) == 0) goto L_1F243FC;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1F243B8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1F243B8:
            if (MEM8(x23 + 0x7FB) != 0) goto L_1F243D4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_1F243D4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1F243E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1F243E8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F24410;
            this.lastTimeChangedControl = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x600);
            L_1F243FC:
            return;
            L_1F24410:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F2109C Offset: 0x1F2109C
        public bool get_IsActive()
        {
            if ((*(0x3B0ABD0) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F210D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ABD0) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F210D0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.engine;
                goto L_1F210E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.engine;
            L_1F210E4:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F2112C;
            if (this.engine == 0) {
                x0 = t1;
                goto L_1F2113C;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this.engine + 0x2C8);
                goto L_1F21114;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this.engine + 0x2C8);
            L_1F21114:
            return UnityEngine.Object.op_Equality(this, x20); // tail call
            L_1F2112C:
            return 0;
            L_1F2113C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F24414 Offset: 0x1F24414
        public List<SectorNeighbour> get_Neighbours()
        {
            return this.neighbors;
        }

        // RVA: 0x1F2441C Offset: 0x1F2441C
        public EngineASX get_Engine()
        {
            return this.engine;
        }

        // RVA: 0x1F24424 Offset: 0x1F24424
        private void set_Engine(EngineASX value)
        {
            if ((*(0x3B0ABD1) & 1) != 0) {
                x1 = value;
                x19 = this;
                x21 = value;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1F24460;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ABD1) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1F24460:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = (this + 0x90);
                x22 = this.engine;
                goto L_1F24478;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = (this + 0x90);
            x22 = this.engine;
            L_1F24478:
            t1 = UnityEngine.Object.op_Inequality(x22, value);
            if ((t1 & 1) == 0) goto L_1F2453C;
            MEM64(x20) = value;
            IL2CPP_WRITE_BARRIER(x20, value);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = MEM64(x20);
                goto L_1F244B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = MEM64(x20);
            L_1F244B0:
            t2 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t2 & 1) == 0) goto L_1F244D8;
            if (x22 == 0) {
                x0 = t2;
                goto L_1F2454C;
            }
            Pixelfactor.IP.Engine.EngineASX.DeregisterSector(x22, this);
            L_1F244D8:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(x20);
                goto L_1F244EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(x20);
            L_1F244EC:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_1F2453C;
            if (((this.UniqueId >> 31) & 1) == 0) goto L_1F2451C;
            if (MEM64(x20) == 0) {
                x0 = MEM64(x20);
                goto L_1F2454C;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.GetUniqueSectorId(MEM64(x20));
            this.UniqueId = t4;
            L_1F2451C:
            if (MEM64(x20) == 0) {
                x0 = MEM64(x20);
                goto L_1F2454C;
            }
            Pixelfactor.IP.Engine.EngineASX.RegisterSector(MEM64(x20), this); // tail call
            return;
            L_1F2453C:
            return;
            L_1F2454C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F24550 Offset: 0x1F24550
        public void Init()
        {
            if ((*(0x3B0ABD2) & 1) != 0) {
                x19 = this;
                goto L_1F2457C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0ABD2) = 1;
            L_1F2457C:
            if (this.hasInit == 0) goto L_1F24590;
            return;
            L_1F24590:
            this.hasInit = 1;
            if (this.RandomSeed != 1) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F245B4;
            }
            Pixelfactor.IP.Engine.Sector.AssignRandomSeed(this);
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F245B4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F245C4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F245C4:
            if (*(0x3B067FB) != 0) goto L_1F245E4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F245E4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F245F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F245F8:
            Pixelfactor.IP.Engine.Sector.set_Engine(this, MEM64(MEM64(x0 + 0xB8) + 0x10)); // tail call
            return;
        }

        // RVA: 0x1F24610 Offset: 0x1F24610
        public void AssignRandomSeed()
        {
            if ((*(0x3B0ABD3) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.Sector));
                goto L_1F24644;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Sector));
            *(0x3B0ABD3) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.Sector));
            L_1F24644:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F24654;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F24654:
            t1 = UnityEngine.Random.Range(0, 0x7fffffff);
            this.RandomSeed = t1;
            return;
        }

        // RVA: 0x1F24674 Offset: 0x1F24674
        private static int GetRandomSeed()
        {
            return UnityEngine.Random.Range(0, 0x7fffffff); // tail call
        }

        // RVA: 0x1F24684 Offset: 0x1F24684
        internal string GetSectorSecurityLevelDescription()
        {
            if ((*(0x3B0ABD4) & 1) != 0) {
                x19 = this;
                goto L_1F246E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT("Very insecure" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("None" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Secure" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Very secure" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Insecure" /* string literal */);
            *(0x3B0ABD4) = 1;
            L_1F246E0:
            if (this.SecurityLevel <= 0) goto L_1F24708;
            if (this.SecurityLevel <= *(0x2B42320)) {
                f0 = this.SecurityLevel;
                goto L_1F24714;
            }
            x8 = &slot("Very secure" /* string literal */);
            goto L_1F24750;
            L_1F24708:
            x8 = &slot("None" /* string literal */);
            goto L_1F24750;
            L_1F24714:
            if (f0 <= *(0x2B42588)) goto L_1F24730;
            x8 = &slot("Secure" /* string literal */);
            goto L_1F24750;
            L_1F24730:
            x8 = (f0 > *(0x2ADDBE0) ? &slot("Insecure" /* string literal */) : &slot("Very insecure" /* string literal */));
            L_1F24750:
            return MEM64(x8);
        }

        // RVA: 0x1F24760 Offset: 0x1F24760
        public Wormhole GetConnectingGate(Sector neighboringSector, bool includeUnstable = False)
        {
            if ((*(0x3B0ABD5) & 1) != 0) {
                x1 = neighboringSector;
                x19 = includeUnstable;
                x2 = includeUnstable;
                x20 = neighboringSector;
                x21 = this;
                goto L_1F247D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorNeighbour>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ABD5) = 1;
            L_1F247D0:
            local_20 = f0;
            local_28 = f0;
            if (this.neighbors == 0) {
                x0 = this.neighbors;
                goto L_1F24890;
            }
            t1 = System.Collections.Generic.List<SectorNeighbour>.GetEnumerator(this.neighbors);
            local_20 = local_0;
            local_28 = local_8;
            x0 = t1;
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.MoveNext()));
            x25 = &slot(typeof(UnityEngine.Object));
            L_1F24814:
            t2 = System.Collections.Generic.List.Enumerator<SectorNeighbour>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F24860;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x22 = 0x3b0a000;
                goto L_1F24838;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x22 = 0x3b0a000;
            L_1F24838:
            t3 = UnityEngine.Object.op_Equality(x22, neighboringSector);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F24814;
            }
            if ((includeUnstable & 1) != 0) {
                x0 = t3;
                goto L_1F24864;
            }
            if (this == 0) {
                x0 = t3;
                goto L_1F2488C;
            }
            if (this.LightDirectionFudge != 0) {
                x0 = t3;
                goto L_1F24814;
            }
            x0 = t3;
            goto L_1F24864;
            L_1F24860:
            x21 = 0;
            L_1F24864:
            System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose((sp + 0x20));
            L_1F24870:
            return x21;
            L_1F2488C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F24890:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F248A0;
            L_1F248A0:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F248D4;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose((sp + 0x20));
            if (MEM64(t4) != 0) {
                x20 = MEM64(t4);
                goto L_1F248DC;
            }
            x21 = 0;
            goto L_1F24870;
            L_1F248D4:
            x20 = 0;
            goto L_1F248E8;
            L_1F248DC:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_1F248E8:
            System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1F24900;
            _Unwind_Resume(x19);
            L_1F24900:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F2490C Offset: 0x1F2490C
        public Nullable<SectorNeighbour> GetNeighbour(Wormhole wormhole)
        {
            if ((*(0x3B0ABD6) & 1) != 0) {
                x1 = wormhole;
                x19 = x8;
                x20 = wormhole;
                x21 = this;
                goto L_1F2498C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorNeighbour>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<SectorNeighbour>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ABD6) = 1;
            x19 = x8;
            L_1F2498C:
            local_28 = 0;
            local_30 = 0;
            local_40 = f0;
            local_48 = f0;
            local_20 = 0;
            if (this.neighbors == 0) {
                x0 = this.neighbors;
                goto L_1F24A94;
            }
            t1 = System.Collections.Generic.List<SectorNeighbour>.GetEnumerator(this.neighbors);
            local_40 = local_0;
            local_48 = local_8;
            x0 = t1;
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.MoveNext()));
            x25 = &slot(methodof(System.Nullable<SectorNeighbour>..ctor()));
            x26 = &slot(typeof(UnityEngine.Object));
            L_1F249E0:
            t2 = System.Collections.Generic.List.Enumerator<SectorNeighbour>.MoveNext((sp + 0x40));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F24A64;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x22 = 0x3b0a000;
                goto L_1F24A04;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x22 = 0x3b0a000;
            L_1F24A04:
            t3 = UnityEngine.Object.op_Equality(this, wormhole);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F249E0;
            }
            local_8 = 0;
            local_10 = 0;
            local_0 = 0;
            System.Nullable<SectorNeighbour>.ctor(sp, x22);
            local_20 = 0;
            local_30 = 0;
            System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose((sp + 0x40));
            MEM64(x19 + 0x10) = 0;
            MEM64(x19) = 0;
            goto L_1F24A78;
            L_1F24A64:
            System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose((sp + 0x40));
            L_1F24A70:
            MEM64(x19) = 0;
            MEM64(x19 + 0x8) = 0;
            MEM64(x19 + 0x10) = 0;
            L_1F24A78:
            return x0;
            L_1F24A94:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F24AA4;
            L_1F24AA4:
            if (x1 != 1) {
                x20 = x0;
                goto L_1F24AD8;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose((sp + 0x40));
            if (MEM64(t4) == 0) goto L_1F24A70;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x20 = x0;
            L_1F24AD8:
            x21 = 0;
            goto L_1F24AE4;
            L_1F24AE4:
            System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose((sp + 0x40));
            if (x21 != 0) goto L_1F24AFC;
            _Unwind_Resume(x20);
            L_1F24AFC:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F24B08 Offset: 0x1F24B08
        public void AddNeighbor(Sector targetSector, Wormhole connectingGate)
        {
            if ((*(0x3B0ABD7) & 1) != 0) {
                x1 = targetSector;
                x19 = connectingGate;
                x2 = connectingGate;
                x20 = targetSector;
                x21 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F24B58;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorNeighbour>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ABD7) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F24B58:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1F24B68;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1F24B68:
            t1 = UnityEngine.Object.op_Equality(targetSector, 0);
            if ((t1 & 1) != 0) goto L_1F24C60;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1F24B8C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1F24B8C:
            t2 = UnityEngine.Object.op_Equality(connectingGate, 0);
            if ((t2 & 1) != 0) goto L_1F24C84;
            Pixelfactor.IP.Engine.Sector.RemoveNeighbor(this, targetSector, connectingGate);
            local_0 = targetSector;
            local_8 = 0;
            IL2CPP_WRITE_BARRIER(sp, targetSector);
            local_8 = connectingGate;
            IL2CPP_WRITE_BARRIER((sp + 8), connectingGate);
            if (this.neighbors == 0) goto L_1F24C5C;
            MEM32(this.neighbors + 0x1C) = (MEM32(this.neighbors + 0x1C) + 1);
            if (MEM64(this.neighbors + 0x10) == 0) {
                x1 = targetSector;
                x2 = connectingGate;
                goto L_1F24C5C;
            }
            if (MEM64(this.neighbors + 0x18) >= MEM32(MEM64(this.neighbors + 0x10) + 0x18)) {
                x21 = this.neighbors;
                x9 = methodof(System.Collections.Generic.List<SectorNeighbour>.Add());
                goto L_1F24C34;
            }
            MEM32(this.neighbors + 0x18) = (MEM64(this.neighbors + 0x18) + 1);
            MEM64((MEM64(this.neighbors + 0x10) + MEM64(this.neighbors + 0x18)) + 0x20) = targetSector;
            MEM64(((MEM64(this.neighbors + 0x10) + MEM64(this.neighbors + 0x18)) + 0x20) + 0x8) = connectingGate;
            IL2CPP_WRITE_BARRIER(((MEM64(this.neighbors + 0x10) + MEM64(this.neighbors + 0x18)) + 0x20), 0);
            goto L_1F24C48;
            L_1F24C34:
            System.Collections.Generic.List<SectorNeighbour>.AddWithResize(x21, x1);
            L_1F24C48:
            return;
            L_1F24C5C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F24C60:
            il2cpp_helper_0xB0E95C(typeof(System.NullReferenceException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            x0 = &slot("scene" /* string literal */);
            x19 = x0;
            goto L_1F24CA4;
            L_1F24C84:
            il2cpp_helper_0xB0E95C(typeof(System.NullReferenceException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            x0 = &slot("connectingGate" /* string literal */);
            x19 = x0;
            L_1F24CA4:
            il2cpp_helper_0xB0E95C(x0);
            System.NullReferenceException.ctor(x19, x0);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.Engine.Sector.AddNeighbor()));
            il2cpp_helper_0xB0EA70(x19);
        }

        // RVA: 0x1F24CD0 Offset: 0x1F24CD0
        public bool RemoveNeighbor(Sector neighboringSector, Wormhole connectingGate)
        {
            if ((*(0x3B0ABD8) & 1) != 0) {
                x1 = neighboringSector;
                x19 = connectingGate;
                x2 = connectingGate;
                x20 = neighboringSector;
                x21 = this;
                goto L_1F24D34;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorNeighbour>.RemoveAt()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorNeighbour>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorNeighbour>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ABD8) = 1;
            L_1F24D34:
            if (this.neighbors == 0) {
                x0 = this.neighbors;
                goto L_1F24DE4;
            }
            x0 = this.neighbors;
            x22 = 0;
            x24 = &slot(methodof(System.Collections.Generic.List<SectorNeighbour>.RemoveAt()));
            x25 = &slot(methodof(System.Collections.Generic.List<SectorNeighbour>.get_Item()));
            x26 = &slot(typeof(UnityEngine.Object));
            L_1F24D58:
            if (x22 >= MEM32(x0 + 0x18)) goto L_1F24DE8;
            t1 = System.Collections.Generic.List<SectorNeighbour>.get_Item(x0, x22);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x23 = t1;
                goto L_1F24D88;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x23 = t1;
            L_1F24D88:
            t2 = UnityEngine.Object.op_Equality(x23, neighboringSector);
            if ((t2 & 1) == 0) goto L_1F24DD8;
            if (this.neighbors == 0) {
                x0 = this.neighbors;
                goto L_1F24DE4;
            }
            System.Collections.Generic.List<SectorNeighbour>.get_Item(this.neighbors, x22);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x23 = x1;
                goto L_1F24DC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x23 = x1;
            L_1F24DC4:
            t3 = UnityEngine.Object.op_Equality(x23, connectingGate);
            if ((t3 & 1) != 0) goto L_1F24DF0;
            L_1F24DD8:
            if (this.neighbors != 0) {
                x0 = this.neighbors;
                x22 = (x22 + 1);
                goto L_1F24D58;
            }
            x0 = this.neighbors;
            L_1F24DE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F24DE8:
            x0 = 0;
            goto L_1F24E08;
            L_1F24DF0:
            if (this.neighbors == 0) {
                x0 = this.neighbors;
                goto L_1F24DE4;
            }
            System.Collections.Generic.List<SectorNeighbour>.RemoveAt(this.neighbors, x22);
            x0 = 1;
            L_1F24E08:
            return x0;
        }

        // RVA: 0x1F24E50 Offset: 0x1F24E50
        public int CalculateSectorJumpDistance(Sector target)
        {
            if ((*(0x3B0ABD9) & 1) != 0) {
                x1 = target;
                x19 = target;
                x20 = this;
                x21 = 0x3b0a000;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.Sector));
                goto L_1F24F2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<Sector, int>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<Sector, int>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<Sector, int>.ContainsKey()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorNeighbour>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<Sector.ConnectingSceneNode>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<Sector.ConnectingSceneNode>.Dequeue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<Sector.ConnectingSceneNode>.Enqueue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<Sector.ConnectingSceneNode>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Sector));
            *(0x3B0ABD9) = 1;
            x21 = 0x3b0a000;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.Sector));
            L_1F24F2C:
            local_50 = 0;
            local_58 = 0;
            local_30 = f0;
            local_38 = f0;
            local_20 = 0;
            local_28 = 0;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1F24F50;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1F24F50:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_1F2524C;
            }
            System.Collections.Generic.Dictionary<object, int>.Clear(MEM64(MEM64(x0 + 0xB8)));
            if (MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8);
                goto L_1F2524C;
            }
            System.Collections.Generic.Queue<Sector.ConnectingSceneNode>.Clear(MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8));
            local_58 = this;
            IL2CPP_WRITE_BARRIER(((sp + 0x50) + 8), this);
            local_50 = 0;
            if (MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8);
                goto L_1F2524C;
            }
            System.Collections.Generic.Queue<Sector.ConnectingSceneNode>.Enqueue(MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8), 0);
            x20 = ((sp + 0x20) + 8);
            x24 = &slot(methodof(System.Collections.Generic.List<SectorNeighbour>.GetEnumerator()));
            x25 = &slot(methodof(System.Collections.Generic.Queue<Sector.ConnectingSceneNode>.Enqueue()));
            x26 = &slot(methodof(System.Collections.Generic.Queue<Sector.ConnectingSceneNode>.Dequeue()));
            x27 = &slot(typeof(UnityEngine.Object));
            x28 = &slot(methodof(System.Collections.Generic.Dictionary<Sector, int>.ContainsKey()));
            L_1F24FF8:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1F2500C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1F2500C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F2524C;
            if (MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x20) < 1) goto L_1F25224;
            if (MEM32(x0 + 0xE0) != 0) {
                x8 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1F25040;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            if (MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) == 0) goto L_1F2524C;
            x8 = MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8);
            L_1F25040:
            t1 = System.Collections.Generic.Queue<Sector.ConnectingSceneNode>.Dequeue(x8);
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x21 = t1;
                x22 = x1;
                goto L_1F25064;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x21 = t1;
            x22 = x1;
            L_1F25064:
            t2 = UnityEngine.Object.op_Equality(x22, target);
            if ((t2 & 1) != 0) goto L_1F25228;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1F2508C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1F2508C:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_1F2524C;
            }
            t3 = System.Collections.Generic.Dictionary<object, int>.ContainsKey(MEM64(MEM64(x0 + 0xB8)), x22);
            if ((t3 & 1) != 0) goto L_1F24FF8;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1F250BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1F250BC:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_1F2524C;
            }
            System.Collections.Generic.Dictionary<object, int>.Add(MEM64(MEM64(x0 + 0xB8)), x22, x21);
            if (x22 == 0) goto L_1F2524C;
            if (MEM64(x22 + 0xB8) == 0) {
                x0 = MEM64(x22 + 0xB8);
                goto L_1F2524C;
            }
            t4 = System.Collections.Generic.List<SectorNeighbour>.GetEnumerator(MEM64(x22 + 0xB8));
            local_30 = local_0;
            local_38 = local_8;
            x0 = t4;
            x22 = (x21 + 1);
            L_1F25104:
            t5 = System.Collections.Generic.List.Enumerator<SectorNeighbour>.MoveNext((sp + 0x30));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1F2519C;
            }
            if (local_48 == 0) {
                x0 = t5;
                goto L_1F251B4;
            }
            if (MEM8(local_48 + 0x30) != 0) {
                x0 = t5;
                goto L_1F25104;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1F2513C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1F2513C:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_1F251BC;
            }
            t6 = System.Collections.Generic.Dictionary<object, int>.ContainsKey(MEM64(MEM64(x0 + 0xB8)), x21);
            if ((t6 & 1) != 0) {
                x0 = t6;
                goto L_1F25104;
            }
            local_28 = x21;
            IL2CPP_WRITE_BARRIER(x20, x21);
            local_20 = x22;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1F25180;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1F25180:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1F251C4;
            }
            System.Collections.Generic.Queue<Sector.ConnectingSceneNode>.Enqueue(MEM64(MEM64(x0 + 0xB8) + 0x8), x22);
            goto L_1F25104;
            L_1F2519C:
            System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose((sp + 0x30));
            goto L_1F24FF8;
            L_1F251B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F2524C;
            L_1F251BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F2524C;
            L_1F251C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F25250;
            L_1F25224:
            x21 = -1;
            L_1F25228:
            return x21;
            L_1F2524C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F25250:
            x22 = 0;
            goto L_1F2525C;
            L_1F2525C:
            System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose((sp + 0x30));
            if (x22 != 0) goto L_1F2527C;
            _Unwind_Resume(x21);
            L_1F2527C:
            il2cpp_helper_0xAF5570(x22);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F252B0 Offset: 0x1F252B0
        public int GetJumpDistanceTo(Sector scene)
        {
            if (this.engine == 0) {
                x0 = this.engine;
                x1 = scene;
                goto L_1F252D4;
            }
            return Pixelfactor.IP.Engine.EngineASX.GetSectorJumpCount(this.engine, this, scene); // tail call
            L_1F252D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F252D8 Offset: 0x1F252D8
        public int GetJumpDistanceToAdjustedForDisconnected(Sector scene)
        {
            if (this.engine == 0) {
                x0 = this.engine;
                x1 = scene;
                goto L_1F2530C;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.GetSectorJumpCount(this.engine, this, scene);
            return (t1 < 0 ? 0x3e7 : t1);
            L_1F2530C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F25310 Offset: 0x1F25310
        public bool IsNeighbourOfIgnoringUnstable(Sector sourceSector)
        {
            if ((*(0x3B0ABDA) & 1) != 0) {
                x0 = this;
                x1 = sourceSector;
                x19 = this;
                x20 = sourceSector;
                x21 = 0x3b0a000;
                goto L_1F25378;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorNeighbour>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ABDA) = 1;
            x21 = 0x3b0a000;
            L_1F25378:
            local_20 = f0;
            local_28 = f0;
            if (sourceSector == 0) goto L_1F2544C;
            if (MEM64(sourceSector + 0xB8) == 0) {
                x0 = MEM64(sourceSector + 0xB8);
                goto L_1F2544C;
            }
            t1 = System.Collections.Generic.List<SectorNeighbour>.GetEnumerator(MEM64(sourceSector + 0xB8));
            local_20 = local_0;
            local_28 = local_8;
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.MoveNext()));
            x23 = &slot(typeof(UnityEngine.Object));
            L_1F253C0:
            t2 = System.Collections.Generic.List.Enumerator<SectorNeighbour>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F25414;
            }
            if (local_38 == 0) {
                x0 = t2;
                goto L_1F25448;
            }
            if (MEM8(local_38 + 0x30) != 0) {
                x0 = t2;
                goto L_1F253C0;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1F253F4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1F253F4:
            t3 = UnityEngine.Object.op_Equality(sourceSector, this);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F253C0;
            }
            x0 = t3;
            x19 = 1;
            x20 = 4;
            goto L_1F2541C;
            L_1F25414:
            x19 = 0;
            x20 = 5;
            L_1F2541C:
            System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose((sp + 0x20));
            L_1F25428:
            return (x19 & (x20 == 4 ? 1 : 0));
            L_1F25448:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F2544C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F2545C;
            L_1F2545C:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F25490;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose((sp + 0x20));
            if (MEM64(t4) != 0) {
                x20 = MEM64(t4);
                goto L_1F25498;
            }
            x19 = 0;
            x20 = MEM64(t4);
            goto L_1F25428;
            L_1F25490:
            x20 = 0;
            goto L_1F254A4;
            L_1F25498:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_1F254A4:
            System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1F254BC;
            _Unwind_Resume(x19);
            L_1F254BC:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F254C8 Offset: 0x1F254C8
        public bool IsNeighbourOfIncludingUnstable(Sector sourceSector)
        {
            if ((*(0x3B0ABDB) & 1) != 0) {
                x0 = this;
                x1 = sourceSector;
                x19 = this;
                x20 = sourceSector;
                x21 = 0x3b0a000;
                goto L_1F25530;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorNeighbour>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ABDB) = 1;
            x21 = 0x3b0a000;
            L_1F25530:
            local_20 = f0;
            local_28 = f0;
            if (sourceSector == 0) goto L_1F255F0;
            if (MEM64(sourceSector + 0xB8) == 0) {
                x0 = MEM64(sourceSector + 0xB8);
                goto L_1F255F0;
            }
            t1 = System.Collections.Generic.List<SectorNeighbour>.GetEnumerator(MEM64(sourceSector + 0xB8));
            local_20 = local_0;
            local_28 = local_8;
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.MoveNext()));
            x23 = &slot(typeof(UnityEngine.Object));
            L_1F25578:
            t2 = System.Collections.Generic.List.Enumerator<SectorNeighbour>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F255BC;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1F2559C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1F2559C:
            t3 = UnityEngine.Object.op_Equality(sourceSector, this);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F25578;
            }
            x0 = t3;
            x19 = 1;
            x20 = 4;
            goto L_1F255C4;
            L_1F255BC:
            x19 = 0;
            x20 = 5;
            L_1F255C4:
            System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose((sp + 0x20));
            L_1F255D0:
            return (x19 & (x20 == 4 ? 1 : 0));
            L_1F255F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F255FC;
            L_1F255FC:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F25630;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose((sp + 0x20));
            if (MEM64(t4) != 0) {
                x20 = MEM64(t4);
                goto L_1F25638;
            }
            x19 = 0;
            x20 = MEM64(t4);
            goto L_1F255D0;
            L_1F25630:
            x20 = 0;
            goto L_1F25644;
            L_1F25638:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_1F25644:
            System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1F2565C;
            _Unwind_Resume(x19);
            L_1F2565C:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F25668 Offset: 0x1F25668
        public void UpdateAllUnitsVisibility()
        {
            Pixelfactor.IP.Engine.Sector.UpdateUnitsVisibility(this, 1);
            Pixelfactor.IP.Engine.Sector.UpdateUnitsVisibility(this, 4);
            Pixelfactor.IP.Engine.Sector.UpdateUnitsVisibility(this, 2);
            Pixelfactor.IP.Engine.Sector.UpdateUnitsVisibility(this, 0x100);
            Pixelfactor.IP.Engine.Sector.UpdateUnitsVisibility(this, 0x10);
            Pixelfactor.IP.Engine.Sector.UpdateUnitsVisibility(this, 0x200);
            Pixelfactor.IP.Engine.Sector.UpdateUnitsVisibility(this, 0x20);
            Pixelfactor.IP.Engine.Sector.UpdateUnitsVisibility(this, 8);
            Pixelfactor.IP.Engine.Sector.UpdateUnitsVisibility(this, 0x80);
        }

        // RVA: 0x1F258A8 Offset: 0x1F258A8
        public void RefreshSectorUnitsActive()
        {
            if ((*(0x3B0ABDC) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F25934;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<UnitType, HashSet<Unit>>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ABDC) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F25934:
            local_30 = 0;
            local_38 = 0;
            local_20 = 0;
            local_28 = 0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F2594C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F2594C:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_1F2596C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_1F2596C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F25980;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F25980:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F25AF8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0xC8) == 0) goto L_1F25AF8;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0xC8) + 0x18) < 1) goto L_1F25ADC;
            x21 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            x22 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0xC8);
            x23 = 0;
            x24 = &slot(methodof(System.Collections.Generic.Dictionary<UnitType, HashSet<Unit>>.TryGetValue()));
            x25 = &slot(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            x26 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            x27 = &slot(typeof(UnityEngine.Object));
            x8 = (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0xC8) + 0x18) & 0xffffffff);
            L_1F259D0:
            if (x23 >= x8) goto L_1F25AFC;
            if (this.unitsByType == 0) {
                x0 = this.unitsByType;
                goto L_1F25AF8;
            }
            t1 = System.Collections.Generic.Dictionary<Int32Enum, object>.TryGetValue(this.unitsByType, MEM32((x22 + x23) + 0x20), (sp + 0x38));
            if (0 == 0) {
                x0 = t1;
                goto L_1F25A80;
            }
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1F25A80;
            }
            t2 = System.Collections.Generic.HashSet<object>.GetEnumerator(0);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t2;
            L_1F25A20:
            t3 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F25A74;
            }
            if (MEM32(MEM64(x27) + 0xE0) != 0) goto L_1F25A44;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            L_1F25A44:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1F25A20;
            }
            if (x20 == 0) {
                x0 = t4;
                goto L_1F25A94;
            }
            Pixelfactor.IP.Engine.SectorObject.RefreshIsInActiveSector(x20);
            Pixelfactor.IP.Engine.Unit.UpdateIsActive(x20);
            goto L_1F25A20;
            L_1F25A74:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            L_1F25A80:
            if ((x23 + 1) < MEM32(x22 + 0x18)) {
                x23 = (x23 + 1);
                x8 = MEM32(x22 + 0x18);
                goto L_1F259D0;
            }
            goto L_1F25ADC;
            L_1F25A94:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F25AF8;
            L_1F25ADC:
            return;
            L_1F25AF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F25AFC:
            il2cpp_helper_0xB0EBC8(x0);
            x19 = x0;
            x20 = 0;
            goto L_1F25B10;
            L_1F25B10:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1F25B28;
            _Unwind_Resume(x19);
            L_1F25B28:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F256E8 Offset: 0x1F256E8
        private void UpdateUnitsVisibility(UnitType unitType)
        {
            if ((*(0x3B0ABDD) & 1) != 0) {
                x19 = unitType;
                x20 = this;
                goto L_1F25750;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ABDD) = 1;
            L_1F25750:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            t1 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(this, unitType);
            if (t1 == 0) goto L_1F25804;
            t2 = System.Collections.Generic.HashSet<object>.GetEnumerator(t1);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t2;
            x20 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F257A4:
            t3 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F257F8;
            }
            if (x23 == 0) {
                x0 = t3;
                goto L_1F25818;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = MEM64(x23 + 0x70);
                goto L_1F257D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = MEM64(x23 + 0x70);
            L_1F257D0:
            t4 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1F257A4;
            }
            if (MEM64(x23 + 0x70) == 0) {
                x0 = MEM64(x23 + 0x70);
                goto L_1F2581C;
            }
            Pixelfactor.IP.Engine.ActiveUnit.UpdateVisibility(MEM64(x23 + 0x70), 1);
            goto L_1F257A4;
            L_1F257F8:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            L_1F25804:
            return;
            L_1F25818:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F2581C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F25834;
            L_1F25834:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F25870;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t5) == 0) goto L_1F25804;
            il2cpp_helper_0xAF5570(MEM64(t5));
            x19 = x0;
            L_1F25870:
            x20 = 0;
            goto L_1F2587C;
            L_1F2587C:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1F2589C;
            _Unwind_Resume(x19);
            L_1F2589C:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F25D3C Offset: 0x1F25D3C
        public bool UnitsIntersecting(Unit u1, Unit u2, out float dist)
        {
            if (u1 == 0) {
                x0 = this;
                x1 = u1;
                x2 = u2;
                x3 = dist;
                goto L_1F25E60;
            }
            t1 = UnityEngine.Component.get_transform(u1);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F25E60;
            }
            t2 = UnityEngine.Transform.get_position(t1);
            if (u2 == 0) {
                x0 = t2;
                goto L_1F25E60;
            }
            t3 = UnityEngine.Component.get_transform(u2);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F25E60;
            }
            UnityEngine.Transform.get_position(t3);
            if (*(0x3B06710) != 0) {
                f10 = f2;
                f11 = f0;
                f12 = f1;
                f13 = f2;
                f8 = f0;
                f9 = f1;
                x19 = dist;
                x20 = u2;
                x21 = u1;
                goto L_1F25DD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06710) = 1;
            f10 = f2;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            f8 = f0;
            f9 = f1;
            L_1F25DD0:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f11 = (f8 - f11);
                f8 = (f10 - f13);
                f9 = (f9 - f12);
                goto L_1F25DF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f11 = (f8 - f11);
            f8 = (f10 - f13);
            f9 = (f9 - f12);
            L_1F25DF4:
            MEM32(dist) = sqrt(((f8 * f8) + ((f11 * f11) + (f9 * f9))));
            if (MEM64(u1 + 0xE0) == 0) {
                x0 = MEM64(u1 + 0xE0);
                goto L_1F25E60;
            }
            t4 = Pixelfactor.IP.Engine.UnitClass.get_ShieldRingRadius(MEM64(u1 + 0xE0));
            if (MEM64(u2 + 0xE0) == 0) {
                x0 = MEM64(u2 + 0xE0);
                goto L_1F25E60;
            }
            t5 = Pixelfactor.IP.Engine.UnitClass.get_ShieldRingRadius(MEM64(u2 + 0xE0));
            return (MEM32(dist) < 0 ? 1 : 0);
            L_1F25E60:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F25E64 Offset: 0x1F25E64
        public void SeparateUnit(Unit unit, Unit staticUnit)
        {
            local_c = 0;
            t1 = Pixelfactor.IP.Engine.Sector.UnitsIntersecting(this, unit, staticUnit, (sp + 12));
            if ((t1 & 1) == 0) goto L_1F25E94;
            Pixelfactor.IP.Engine.Sector.SeparateUnit(t1, unit, staticUnit, x3);
            L_1F25E94:
            return;
        }

        // RVA: 0x1F2607C Offset: 0x1F2607C
        public void SeparateOverlappingShips()
        {
            if ((*(0x3B0ABDE) & 1) != 0) {
                x21 = this;
                goto L_1F26148;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0ABDE) = 1;
            L_1F26148:
            local_b8 = 0;
            local_c0 = 0;
            local_b0 = 0;
            local_98 = 0;
            local_a0 = 0;
            local_88 = 0;
            local_90 = 0;
            local_78 = 0;
            local_80 = 0;
            local_70 = 0;
            t1 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(this, 1);
            if (t1 == 0) goto L_1F26924;
            local_18 = this;
            t2 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(this, 2);
            if (t2 == 0) {
                x19 = t1;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x22 = &slot(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
                x26 = &slot(methodof(UnityEngine.Component.GetComponent<Unit>()));
                x27 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
                x28 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F26540;
            }
            local_10 = t1;
            t3 = System.Collections.Generic.HashSet<object>.GetEnumerator(t2);
            local_b0 = local_58;
            local_c0 = local_68;
            x0 = t3;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            x22 = 1;
            x26 = &slot(methodof(UnityEngine.Component.GetComponent<Unit>()));
            x27 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            x28 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F261DC:
            t4 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0xb0));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1F26518;
            }
            if (this == 0) {
                x0 = t4;
                goto L_1F2695C;
            }
            t5 = UnityEngine.Component.get_transform(this);
            if (t5 == 0) {
                x0 = t5;
                goto L_1F26960;
            }
            UnityEngine.Transform.get_position(t5);
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                f10 = f2;
                f11 = this.RandomSeed;
                f8 = f0;
                f9 = f1;
                x0 = MEM64(x28);
                goto L_1F26230;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            f10 = f2;
            f11 = this.RandomSeed;
            f8 = f0;
            f9 = f1;
            x0 = MEM64(x28);
            L_1F26230:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x23 = MEM64(MEM64(x0 + 0xB8));
                goto L_1F2624C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x23 = MEM64(MEM64(x0 + 0xB8));
            L_1F2624C:
            if (*(0x3B07B16) != 0) goto L_1F26268;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            *(0x3B07B16) = x22;
            L_1F26268:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F2627C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F2627C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F26964;
            t6 = UnityEngine.LayerMask.op_Implicit(MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2AC));
            t7 = UnityEngine.Physics.OverlapSphereNonAlloc(x23, t6, 0, x3);
            if (MEM32(local_b0 + 0xE0) != 0) {
                x23 = t7;
                x24 = MEM64(this + 0x50);
                goto L_1F262CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            x23 = t7;
            x24 = MEM64(this + 0x50);
            L_1F262CC:
            t8 = UnityEngine.Object.op_Equality(x24, 0);
            if ((t8 & 1) != 0) {
                x0 = t8;
                goto L_1F261DC;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) goto L_1F262F8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_1F262F8:
            t9 = Pixelfactor.IP.Engine.UnitExtensions.IsMinorStation(this);
            if (x23 < 1) {
                x0 = t9;
                goto L_1F261DC;
            }
            if (((t9 ^ 1) & 1) == 0) {
                x0 = t9;
                goto L_1F261DC;
            }
            x19 = 0;
            L_1F26318:
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x0 = MEM64(x28);
                goto L_1F2632C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x0 = MEM64(x28);
            L_1F2632C:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_1F2694C;
            if (x19 >= MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18)) goto L_1F26958;
            if (MEM64((MEM64(MEM64(x0 + 0xB8)) + x19) + 0x20) == 0) {
                x0 = MEM64((MEM64(MEM64(x0 + 0xB8)) + x19) + 0x20);
                goto L_1F26950;
            }
            t10 = UnityEngine.Component.GetComponent<object>(MEM64((MEM64(MEM64(x0 + 0xB8)) + x19) + 0x20));
            if (t10 == 0) {
                x0 = t10;
                goto L_1F26954;
            }
            if (MEM8(t10 + 0x30) == 0) {
                x0 = t10;
                goto L_1F26508;
            }
            t11 = Pixelfactor.IP.Engine.Unit.get_IsDocked(t10);
            if ((t11 & 1) != 0) {
                x0 = t11;
                goto L_1F26508;
            }
            if (MEM32(local_b0 + 0xE0) != 0) {
                x24 = t10;
                x25 = MEM64(t10 + 0x50);
                goto L_1F2638C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            x24 = t10;
            x25 = MEM64(t10 + 0x50);
            L_1F2638C:
            t12 = UnityEngine.Object.op_Inequality(x25, 0);
            if ((t12 & 1) == 0) {
                x0 = t12;
                goto L_1F26508;
            }
            t13 = Pixelfactor.IP.Engine.Unit.get_IsPlayerCurrentUnit(x24);
            if ((t13 & 1) != 0) {
                x0 = t13;
                goto L_1F26508;
            }
            if (MEM64(this + 0x50) == 0) {
                x0 = MEM64(this + 0x50);
                goto L_1F26978;
            }
            UnityEngine.Collider.get_bounds(MEM64(this + 0x50));
            local_90 = local_58;
            local_a0 = local_68;
            if (MEM64(x24 + 0x50) == 0) {
                x0 = MEM64(x24 + 0x50);
                goto L_1F2697C;
            }
            t14 = UnityEngine.Collider.get_bounds(MEM64(x24 + 0x50));
            local_40 = local_58;
            local_50 = local_68;
            t15 = UnityEngine.Bounds.Intersects((sp + 0x90), (sp + 0x40));
            if ((t15 & 1) == 0) {
                x0 = t15;
                goto L_1F26508;
            }
            t16 = INDIRECT_CALL(MEM64(MEM64(x24) + 0x1B8))(x24, MEM64(MEM64(x24) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (MEM64(x24 + 0xE0) == 0) {
                x0 = t16;
                goto L_1F2698C;
            }
            if (MEM64(MEM64(x24 + 0xE0) + 0x40) == 0) {
                x0 = t16;
                goto L_1F26980;
            }
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                f10 = f2;
                f11 = MEM32(MEM64(MEM64(x24 + 0xE0) + 0x40) + 0x34);
                f8 = f0;
                f9 = f1;
                goto L_1F2644C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            f10 = f2;
            f11 = MEM32(MEM64(MEM64(x24 + 0xE0) + 0x40) + 0x34);
            f8 = f0;
            f9 = f1;
            L_1F2644C:
            if (*(0x3B07B16) != 0) goto L_1F26468;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            *(0x3B07B16) = x22;
            L_1F26468:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F2647C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F2647C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F26984;
            if (MEM32(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder) + 0xE0) != 0) {
                x25 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2D4);
                goto L_1F264A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
            x25 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2D4);
            L_1F264A4:
            t17 = Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder.FindSectorPositionOrNull(this, x25, 4, 0, x4);
            local_80 = t17;
            local_88 = x1;
            if ((t17 & 0xff) == 0) {
                x0 = t17;
                goto L_1F26508;
            }
            t18 = UnityEngine.Component.get_transform(x24);
            t19 = System.Nullable<Vector3>.get_Value((sp + 0x80));
            if (t18 == 0) {
                x0 = t19;
                goto L_1F26988;
            }
            UnityEngine.Transform.set_localPosition(t18, 0);
            L_1F26508:
            if (x23 != (x19 + 1)) {
                x19 = (x19 + 1);
                goto L_1F26318;
            }
            goto L_1F261DC;
            L_1F26518:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0xb0));
            x19 = (x19 + 1);
            x21 = (sp + 0xb0);
            x22 = &slot(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            goto L_1F26544;
            L_1F26540:
            x21 = (sp + 0xb0);
            L_1F26544:
            System.Collections.Generic.HashSet<object>.GetEnumerator(x19);
            local_b0 = local_58;
            local_c0 = local_68;
            L_1F26564:
            t20 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext(x21);
            if ((t20 & 1) == 0) goto L_1F26910;
            if (MEM32(local_b0 + 0xE0) != 0) goto L_1F26588;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            L_1F26588:
            t21 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t21 & 1) == 0) goto L_1F26564;
            if (x22 == 0) {
                x0 = t21;
                goto L_1F2696C;
            }
            t22 = Pixelfactor.IP.Engine.Unit.get_IsPlayerCurrentUnit(x22);
            if ((t22 & 1) != 0) goto L_1F26564;
            t23 = Pixelfactor.IP.Engine.Unit.get_IsDocked(x22);
            if ((t23 & 1) != 0) goto L_1F26564;
            if (MEM8(x22 + 0x30) == 0) goto L_1F26564;
            if (MEM32(local_b0 + 0xE0) != 0) {
                x23 = MEM64(x22 + 0x50);
                goto L_1F265DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            x23 = MEM64(x22 + 0x50);
            L_1F265DC:
            t24 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t24 & 1) == 0) goto L_1F26564;
            t25 = UnityEngine.Component.get_transform(x22);
            if (t25 == 0) {
                x0 = t25;
                goto L_1F26994;
            }
            UnityEngine.Transform.get_position(t25);
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                f10 = f2;
                f11 = MEM32(x22 + 0x60);
                f8 = f0;
                f9 = f1;
                x0 = MEM64(x28);
                goto L_1F2662C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            f10 = f2;
            f11 = MEM32(x22 + 0x60);
            f8 = f0;
            f9 = f1;
            x0 = MEM64(x28);
            L_1F2662C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x23 = MEM64(MEM64(x0 + 0xB8));
                goto L_1F26648;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x23 = MEM64(MEM64(x0 + 0xB8));
            L_1F26648:
            if (*(0x3B07B16) != 0) goto L_1F26668;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            *(0x3B07B16) = 1;
            L_1F26668:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F2667C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F2667C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F26998;
            t26 = UnityEngine.LayerMask.op_Implicit(MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2AC));
            t27 = UnityEngine.Physics.OverlapSphereNonAlloc(x23, t26, 0, x3);
            if (t27 < 1) {
                x23 = t27;
                goto L_1F26564;
            }
            x19 = 0;
            x23 = t27;
            L_1F266C4:
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x0 = MEM64(x28);
                goto L_1F266D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x0 = MEM64(x28);
            L_1F266D8:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_1F26970;
            if (x19 >= MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18)) goto L_1F26968;
            if (MEM64((MEM64(MEM64(x0 + 0xB8)) + x19) + 0x20) == 0) {
                x0 = MEM64((MEM64(MEM64(x0 + 0xB8)) + x19) + 0x20);
                goto L_1F26974;
            }
            t28 = UnityEngine.Component.GetComponent<object>(MEM64((MEM64(MEM64(x0 + 0xB8)) + x19) + 0x20));
            if (MEM32(local_b0 + 0xE0) != 0) {
                x24 = t28;
                goto L_1F26718;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            x24 = t28;
            L_1F26718:
            t29 = UnityEngine.Object.op_Inequality(x24, 0);
            if ((t29 & 1) == 0) goto L_1F26900;
            if (MEM32(local_b0 + 0xE0) != 0) goto L_1F2673C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            L_1F2673C:
            t30 = UnityEngine.Object.op_Inequality(x24, x22);
            if ((t30 & 1) == 0) goto L_1F26900;
            if (x24 == 0) {
                x0 = t30;
                goto L_1F26990;
            }
            if (MEM8(x24 + 0x30) == 0) goto L_1F26900;
            t31 = Pixelfactor.IP.Engine.Unit.get_IsDocked(x24);
            if ((t31 & 1) != 0) goto L_1F26900;
            if (MEM32(local_b0 + 0xE0) != 0) {
                x25 = MEM64(x24 + 0x50);
                goto L_1F26780;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            x25 = MEM64(x24 + 0x50);
            L_1F26780:
            t32 = UnityEngine.Object.op_Inequality(x25, 0);
            if ((t32 & 1) == 0) goto L_1F26900;
            t33 = Pixelfactor.IP.Engine.Unit.get_IsPlayerCurrentUnit(x24);
            if ((t33 & 1) != 0) goto L_1F26900;
            if (MEM64(x22 + 0x50) == 0) {
                x0 = MEM64(x22 + 0x50);
                goto L_1F2699C;
            }
            UnityEngine.Collider.get_bounds(MEM64(x22 + 0x50));
            local_90 = local_58;
            local_a0 = local_68;
            if (MEM64(x24 + 0x50) == 0) {
                x0 = MEM64(x24 + 0x50);
                goto L_1F269A0;
            }
            t34 = UnityEngine.Collider.get_bounds(MEM64(x24 + 0x50));
            local_20 = local_58;
            local_30 = local_68;
            t35 = UnityEngine.Bounds.Intersects((sp + 0x90), (sp + 0x20));
            if ((t35 & 1) == 0) goto L_1F26900;
            t36 = INDIRECT_CALL(MEM64(MEM64(x22) + 0x1B8))(x22, MEM64(MEM64(x22) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (MEM64(x22 + 0xE0) == 0) {
                x0 = t36;
                goto L_1F269A4;
            }
            if (MEM64(MEM64(x22 + 0xE0) + 0x40) == 0) {
                x0 = t36;
                goto L_1F269A8;
            }
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                f10 = f2;
                f11 = MEM32(MEM64(MEM64(x22 + 0xE0) + 0x40) + 0x34);
                f8 = f0;
                f9 = f1;
                goto L_1F26840;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            f10 = f2;
            f11 = MEM32(MEM64(MEM64(x22 + 0xE0) + 0x40) + 0x34);
            f8 = f0;
            f9 = f1;
            L_1F26840:
            if (*(0x3B07B16) != 0) goto L_1F26860;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            *(0x3B07B16) = 1;
            L_1F26860:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F26874;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F26874:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F269AC;
            if (MEM32(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder) + 0xE0) != 0) {
                x24 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2D4);
                goto L_1F2689C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
            x24 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2D4);
            L_1F2689C:
            t37 = Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder.FindSectorPositionOrNull(this, x24, 4, 0, x4);
            local_70 = t37;
            local_78 = x1;
            if ((t37 & 0xff) == 0) goto L_1F26900;
            t38 = UnityEngine.Component.get_transform(x22);
            t39 = System.Nullable<Vector3>.get_Value((sp + 0x70));
            if (t38 == 0) {
                x0 = t39;
                goto L_1F269B0;
            }
            UnityEngine.Transform.set_localPosition(t38, 0);
            L_1F26900:
            if (x23 != (x19 + 1)) {
                x19 = (x19 + 1);
                goto L_1F266C4;
            }
            goto L_1F26564;
            L_1F26910:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose(x21);
            L_1F26924:
            return;
            L_1F2694C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F26950:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F26954:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F26958:
            il2cpp_helper_0xB0EBC8(x0);
            L_1F2695C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F26960:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F26964:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F26968:
            il2cpp_helper_0xB0EBC8(x0);
            L_1F2696C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F26970:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F26974:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F26978:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F2697C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F26980:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F26984:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F26988:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F2698C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F26990:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F26994:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F26998:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F2699C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F269A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F269A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F269A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F269AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F269B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F26B00;
            L_1F26B00:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F26B40;
            }
            t40 = __cxa_begin_catch(x0);
            __cxa_end_catch(t40);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose(x21);
            if (MEM64(t40) == 0) goto L_1F26924;
            il2cpp_helper_0xAF5570(MEM64(t40));
            x19 = x0;
            L_1F26B40:
            x20 = 0;
            goto L_1F26B4C;
            L_1F26B4C:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose(x21);
            if (x20 == 0) goto L_1F26BE8;
            il2cpp_helper_0xAF5570(x20);
            goto L_1F26B78;
            L_1F26B78:
            if (x1 != 1) goto L_1F26BC0;
            t41 = __cxa_begin_catch(x0);
            t42 = __cxa_end_catch(t41);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0xb0));
            if (MEM64(t41) == 0) {
                x21 = (sp + 0xb0);
                x22 = &slot(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
                x23 = MEM64(t41);
                goto L_1F26544;
            }
            il2cpp_helper_0xAF5570(MEM64(t41));
            L_1F26BC0:
            x19 = x0;
            x23 = 0;
            goto L_1F26BD0;
            L_1F26BD0:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0xb0));
            if (x23 != 0) goto L_1F26BF0;
            L_1F26BE8:
            _Unwind_Resume(x19);
            L_1F26BF0:
            il2cpp_helper_0xAF5570(x23);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F25EA0 Offset: 0x1F25EA0
        public void SeparateUnit(Unit unit, Unit staticUnit, float dist)
        {
            if (unit == 0) {
                x0 = this;
                x1 = unit;
                x2 = staticUnit;
                x3 = dist;
                goto L_1F26078;
            }
            if (MEM64(unit + 0xE0) == 0) {
                x0 = MEM64(unit + 0xE0);
                goto L_1F26078;
            }
            t1 = Pixelfactor.IP.Engine.UnitClass.get_ShieldRingRadius(MEM64(unit + 0xE0));
            if (staticUnit == 0) goto L_1F26078;
            if (MEM64(staticUnit + 0xE0) == 0) {
                x0 = MEM64(staticUnit + 0xE0);
                goto L_1F26078;
            }
            t2 = Pixelfactor.IP.Engine.UnitClass.get_ShieldRingRadius(MEM64(staticUnit + 0xE0));
            if ((t1 + t2) <= f0) goto L_1F25FD4;
            t3 = UnityEngine.Component.get_transform(unit);
            t4 = UnityEngine.Component.get_transform(unit);
            if (t4 == 0) {
                x0 = t4;
                goto L_1F26078;
            }
            UnityEngine.Transform.get_position(t4);
            t5 = UnityEngine.Component.get_transform(staticUnit);
            if (t5 == 0) {
                x0 = t5;
                goto L_1F26078;
            }
            UnityEngine.Transform.get_position(t5);
            if (*(0x3B0670F) != 0) {
                f10 = f1;
                f11 = f2;
                f12 = f0;
                f13 = f1;
                f14 = f2;
                f15 = (t1 + t2);
                f8 = f0;
                f9 = f0;
                x19 = t3;
                goto L_1F25F74;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0670F) = 1;
            f10 = f1;
            f11 = f2;
            f12 = f0;
            f13 = f1;
            f14 = f2;
            f15 = (t1 + t2);
            f8 = f0;
            f9 = f0;
            x19 = t3;
            L_1F25F74:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f10 = (f10 - f13);
                f12 = (f9 - f12);
                f9 = (f11 - f14);
                x0 = typeof(System.Math);
                goto L_1F25F98;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f10 = (f10 - f13);
            f12 = (f9 - f12);
            f9 = (f11 - f14);
            L_1F25F98:
            if (sqrt(((f9 * f9) + ((f12 * f12) + (f10 * f10)))) <= *(0x2ADDC54)) goto L_1F25FF0;
            if (x19 != 0) {
                f0 = (f12 / sqrt(((f9 * f9) + ((f12 * f12) + (f10 * f10)))));
                f1 = (f10 / sqrt(((f9 * f9) + ((f12 * f12) + (f10 * f10)))));
                f2 = (f9 / sqrt(((f9 * f9) + ((f12 * f12) + (f10 * f10)))));
                goto L_1F2602C;
            }
            goto L_1F26078;
            L_1F25FD4:
            return;
            L_1F25FF0:
            if (*(0x3B0666F) != 0) goto L_1F26010;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            L_1F26010:
            if (x19 == 0) goto L_1F26078;
            f0 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            f1 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x4);
            f2 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            L_1F2602C:
            UnityEngine.Transform.Translate(x19, 0, 0); // tail call
            return;
            L_1F26078:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F26BFC Offset: 0x1F26BFC
        public float GetActualGateDistance()
        {
            if ((*(0x3B0ABDF) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F26C40;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ABDF) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F26C40:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = (this + 0x90);
                x21 = this.engine;
                goto L_1F26C58;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = (this + 0x90);
            x21 = this.engine;
            L_1F26C58:
            t1 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1F26CCC;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F26C84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F26C84:
            if (*(0x3B067FB) != 0) goto L_1F26CA4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F26CA4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F26CB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F26CB8:
            MEM64(x20) = MEM64(MEM64(x0 + 0xB8) + 0x10);
            IL2CPP_WRITE_BARRIER(x20, MEM64(MEM64(x0 + 0xB8) + 0x10));
            L_1F26CCC:
            if (MEM64(x20) == 0) goto L_1F26CF8;
            if (MEM64(MEM64(x20) + 0x678) == 0) goto L_1F26CF8;
            return x0;
            L_1F26CF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F26CFC Offset: 0x1F26CFC
        public float GetActualGateDistance(WorldBase world)
        {
            if (world == 0) {
                x0 = this;
                x1 = world;
                goto L_1F26D18;
            }
            return this;
            L_1F26D18:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x1F26D1C Offset: 0x1F26D1C
        private void OnDestroy()
        {
            Pixelfactor.IP.Engine.Sector.set_Engine(this, 0); // tail call
            return;
        }

        // RVA: 0x1F26D24 Offset: 0x1F26D24
        public int GetCountOfUnitType(UnitType unitType)
        {
            if ((*(0x3B0ABE0) & 1) != 0) {
                x19 = unitType;
                x20 = this;
                goto L_1F26D54;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.get_Count()));
            *(0x3B0ABE0) = 1;
            L_1F26D54:
            t1 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(this, unitType);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F26D68;
            }
            x0 = MEM32(t1 + 0x20);
            L_1F26D68:
            return x0;
        }

        // RVA: 0x1F26D74 Offset: 0x1F26D74
        public int GetCountOfStationPurpose(StationPurpose stationPurpose)
        {
            if ((*(0x3B0ABE1) & 1) != 0) {
                x19 = this;
                x20 = stationPurpose;
                goto L_1F26DE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ABE1) = 1;
            L_1F26DE0:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            t1 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(this, 2);
            if (t1 == 0) goto L_1F26E9C;
            t2 = System.Collections.Generic.HashSet<object>.GetEnumerator(t1);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t2;
            x19 = 0;
            x22 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            x24 = &slot(typeof(UnityEngine.Object));
            L_1F26E38:
            t3 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F26E8C;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = 0x3b0a000;
                goto L_1F26E5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = 0x3b0a000;
            L_1F26E5C:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1F26E38;
            }
            if (x21 == 0) {
                x0 = t4;
                goto L_1F26EBC;
            }
            if (MEM64(x21 + 0xE0) == 0) {
                x0 = t4;
                goto L_1F26EC0;
            }
            x0 = t4;
            x19 = (MEM32(MEM64(x21 + 0xE0) + 0x38) == stationPurpose ? (x19 + 1) : x19);
            goto L_1F26E38;
            L_1F26E8C:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            goto L_1F26EA0;
            L_1F26E9C:
            x19 = 0;
            L_1F26EA0:
            return x19;
            L_1F26EBC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F26EC0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F26ED4;
            L_1F26ED4:
            if (x1 != 1) {
                x20 = x0;
                goto L_1F26F08;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t5) == 0) goto L_1F26EA0;
            il2cpp_helper_0xAF5570(MEM64(t5));
            x20 = x0;
            L_1F26F08:
            x21 = 0;
            goto L_1F26F14;
            L_1F26F14:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_1F26F2C;
            _Unwind_Resume(x20);
            L_1F26F2C:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F26F38 Offset: 0x1F26F38
        internal void AutoNameGameObject()
        {
            if ((*(0x3B0ABE2) & 1) != 0) {
                x19 = this;
                x21 = &slot("Sector_{0}_{1}" /* string literal */);
                x22 = &slot(typeof(int));
                goto L_1F26F84;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT("Sector_{0}_{1}" /* string literal */);
            *(0x3B0ABE2) = 1;
            x21 = &slot("Sector_{0}_{1}" /* string literal */);
            x22 = &slot(typeof(int));
            L_1F26F84:
            t1 = UnityEngine.Component.get_gameObject(this);
            local_c = this.UniqueId;
            il2cpp_helper_0xB0EA88(MEM64(x22));
            t2 = System.String.Format(MEM64(x21), x0, this.Name);
            if (t1 == 0) {
                x0 = t2;
                goto L_1F26FE4;
            }
            UnityEngine.Object.set_name(t1, t2);
            return;
            L_1F26FE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F26FE8 Offset: 0x1F26FE8
        public bool get_IsValid()
        {
            if ((*(0x3B0ABE3) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F2701C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ABE3) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F2701C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = this.engine;
                goto L_1F27030;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = this.engine;
            L_1F27030:
            return UnityEngine.Object.op_Inequality(x19, 0); // tail call
        }

        // RVA: 0x1F27048 Offset: 0x1F27048
        public Vector3 ToLocalPosition(Vector3 worldPosition)
        {
            t1 = UnityEngine.Component.get_transform(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F27090;
            }
            t2 = UnityEngine.Transform.get_position(t1);
            return t2;
            L_1F27090:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F27094 Offset: 0x1F27094
        public Vector3 ToWorldPosition(Vector3 sectorPosition)
        {
            t1 = UnityEngine.Component.get_transform(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F270DC;
            }
            t2 = UnityEngine.Transform.get_localPosition(t1);
            return t2;
            L_1F270DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F270E0 Offset: 0x1F270E0
        public override string ToString()
        {
            if ((*(0x3B0ABE4) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F2713C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("[Sector \"{0}\" ID:{1}]" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Sector" /* string literal */);
            *(0x3B0ABE4) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F2713C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F2714C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F2714C:
            t1 = UnityEngine.Object.op_Inequality(this, 0);
            if ((t1 & 1) == 0) goto L_1F271A0;
            local_c = this.UniqueId;
            il2cpp_helper_0xB0EA88(typeof(int));
            t2 = System.String.Format("[Sector \"{0}\" ID:{1}]" /* string literal */, x0, this.Name);
            x0 = t2;
            goto L_1F271AC;
            L_1F271A0:
            x0 = "Sector" /* string literal */;
            L_1F271AC:
            return x0;
        }

        // RVA: 0x1F25C44 Offset: 0x1F25C44
        public HashSet<Unit> GetUnitsByType(UnitType unitType)
        {
            if ((*(0x3B0ABE5) & 1) != 0) {
                x1 = unitType;
                x19 = unitType;
                x20 = this;
                goto L_1F25C78;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<UnitType, HashSet<Unit>>.TryGetValue()));
            *(0x3B0ABE5) = 1;
            L_1F25C78:
            local_8 = 0;
            if (this.unitsByType == 0) {
                x0 = this.unitsByType;
                goto L_1F25CB8;
            }
            t1 = System.Collections.Generic.Dictionary<Int32Enum, object>.TryGetValue(this.unitsByType, unitType, (sp + 8));
            return ((t1 & 1) != 0 ? 0 : 0);
            L_1F25CB8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F271BC Offset: 0x1F271BC
        internal void RemoveUnit(Unit unit)
        {
            if ((*(0x3B0ABE6) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = unit;
                x20 = this;
                goto L_1F271FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<UnitType, HashSet<Unit>>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.Remove()));
            *(0x3B0ABE6) = 1;
            L_1F271FC:
            local_8 = 0;
            if (unit == 0) goto L_1F27264;
            t1 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if (this.unitsByType == 0) {
                x0 = t1;
                goto L_1F27264;
            }
            t2 = System.Collections.Generic.Dictionary<Int32Enum, object>.TryGetValue(this.unitsByType, t1, (sp + 8));
            if ((t2 & 1) == 0) goto L_1F27254;
            if (0 == 0) {
                x0 = 0;
                goto L_1F27264;
            }
            System.Collections.Generic.HashSet<object>.Remove(0, unit);
            L_1F27254:
            return;
            L_1F27264:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F27268 Offset: 0x1F27268
        internal void AddUnit(Unit unit)
        {
            if ((*(0x3B0ABE7) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = unit;
                x20 = this;
                goto L_1F272CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<UnitType, HashSet<Unit>>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<UnitType, HashSet<Unit>>.set_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.HashSet<Unit>));
            *(0x3B0ABE7) = 1;
            L_1F272CC:
            local_8 = 0;
            if (unit == 0) goto L_1F27394;
            t1 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if (this.unitsByType == 0) {
                x0 = t1;
                goto L_1F27394;
            }
            t2 = System.Collections.Generic.Dictionary<Int32Enum, object>.TryGetValue(this.unitsByType, t1, (sp + 8));
            if ((t2 & 1) != 0) goto L_1F27368;
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.HashSet<Unit>));
            if (x0 == 0) goto L_1F27394;
            System.Collections.Generic.HashSet<object>.ctor(x0, 0x10);
            local_8 = x0;
            t3 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if (this.unitsByType == 0) {
                x0 = t3;
                goto L_1F27394;
            }
            System.Collections.Generic.Dictionary<Int32Enum, object>.set_Item(this.unitsByType, t3, x0);
            L_1F27368:
            if (x0 == 0) goto L_1F27394;
            System.Collections.Generic.HashSet<object>.Add(x0, unit);
            return;
            L_1F27394:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F27398 Offset: 0x1F27398
        public Quaternion get_BackgroundRotation()
        {
            return this;
        }

        // RVA: 0x1F273A4 Offset: 0x1F273A4
        public void set_BackgroundRotation(Quaternion value)
        {
            this.backgroundRotation = f0;
            MEM64(this + 0x54) = f1;
            MEM64(this + 0x54) = f2;
            this.SectorType = f3;
            return;
        }

        // RVA: 0x1F273B0 Offset: 0x1F273B0
        public void RefreshSectorContentType()
        {
            t1 = Pixelfactor.IP.Engine.Sector.GetCountOfUnitType(this, 0x200);
            this.hasAsteroidClusters = (t1 > 0 ? 1 : 0);
            t2 = Pixelfactor.IP.Engine.Sector.GetCountOfUnitType(this, 0x100);
            this.hasPlanets = (t2 > 0 ? 1 : 0);
            t3 = Pixelfactor.IP.Engine.Sector.GetCountOfUnitType(this, 0x400);
            this.hasGasClouds = (t3 > 0 ? 1 : 0);
            return;
        }

        // RVA: 0x1F27458 Offset: 0x1F27458
        public bool get_HasPlanets()
        {
            return this.hasPlanets;
        }

        // RVA: 0x1F27460 Offset: 0x1F27460
        public void set_HasPlanets(bool value)
        {
            this.hasPlanets = (value & 1);
            return;
        }

        // RVA: 0x1F2746C Offset: 0x1F2746C
        public bool get_HasGasClouds()
        {
            return this.hasGasClouds;
        }

        // RVA: 0x1F27474 Offset: 0x1F27474
        public void set_HasGasClouds(bool value)
        {
            this.hasGasClouds = (value & 1);
            return;
        }

        // RVA: 0x1F27480 Offset: 0x1F27480
        public bool get_HasAsteroidClusters()
        {
            return this.hasAsteroidClusters;
        }

        // RVA: 0x1F27488 Offset: 0x1F27488
        public void set_HasAsteroidClusters(bool value)
        {
            this.hasAsteroidClusters = (value & 1);
            return;
        }

        // RVA: 0x1F27494 Offset: 0x1F27494
        public bool get_IsDeepSpace()
        {
            if (this.hasPlanets == 0) {
                x0 = this;
                goto L_1F274A4;
            }
            return 0;
            L_1F274A4:
            return (MEM8(x0 + 0x11A) == 0 ? 1 : 0);
        }

        // RVA: 0x1F27420 Offset: 0x1F27420
        public bool DetermineHasPlanets()
        {
            t1 = Pixelfactor.IP.Engine.Sector.GetCountOfUnitType(this, 0x100);
            return (t1 > 0 ? 1 : 0);
        }

        // RVA: 0x1F2743C Offset: 0x1F2743C
        private bool DetermineHasGasClouds()
        {
            t1 = Pixelfactor.IP.Engine.Sector.GetCountOfUnitType(this, 0x400);
            return (t1 > 0 ? 1 : 0);
        }

        // RVA: 0x1F27404 Offset: 0x1F27404
        public bool DetermineHasAsteroidClusters()
        {
            t1 = Pixelfactor.IP.Engine.Sector.GetCountOfUnitType(this, 0x200);
            return (t1 > 0 ? 1 : 0);
        }

        // RVA: 0x1F274B4 Offset: 0x1F274B4
        public void RefreshSecurityLevel()
        {
            t1 = Pixelfactor.IP.Engine.Sector.CalculateUnclampedSecurityLevel(this);
            this.SecurityLevel = (t1 >= 0 ? min(t1, ?) : 0);
            this.ThumbnailImageName = t1;
            return;
        }

        // RVA: 0x1F274E0 Offset: 0x1F274E0
        public float CalculateUnclampedSecurityLevel()
        {
            if ((*(0x3B0ABE8) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F27518;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0ABE8) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F27518:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F27528;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F27528:
            if (*(0x3B07B16) != 0) goto L_1F27548;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F27548:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F2755C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F2755C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F275BC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F275BC;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xE0) == 0) goto L_1F275BC;
            t1 = Pixelfactor.IP.Engine.Sector.GetSecurityFromUnitsOfType(this, 2, x2);
            t2 = Pixelfactor.IP.Engine.Sector.GetSecurityFromUnitsOfType(this, 1, x2);
            return x0;
            L_1F275BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F275C0 Offset: 0x1F275C0
        public float GetSecurityFromUnitsOfType(UnitType unitType, float multiplier)
        {
            if ((*(0x3B0ABE9) & 1) != 0) {
                f9 = f0;
                x19 = unitType;
                x2 = multiplier;
                x20 = this;
                goto L_1F27634;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Sector));
            *(0x3B0ABE9) = 1;
            f9 = f0;
            L_1F27634:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            t1 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(this, unitType);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F276E4;
            }
            t2 = System.Collections.Generic.HashSet<object>.GetEnumerator(t1);
            f8 = 0;
            x0 = t2;
            x20 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            x22 = &slot(typeof(Pixelfactor.IP.Engine.Sector));
            L_1F2767C:
            t3 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 8));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F276D4;
            }
            if (unitType == 0) {
                x0 = t3;
                goto L_1F27708;
            }
            t4 = Pixelfactor.IP.Engine.Sector.GetSecurityFromFactionMultiplier(t3, MEM64(unitType + 0xA8));
            if (t4 == 0) goto L_1F2767C;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                f10 = t4;
                goto L_1F276B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            f10 = t4;
            L_1F276B8:
            t5 = Pixelfactor.IP.Engine.Unit.get_CombatRating(unitType);
            f8 = (f8 + (f10 * (t5 * f9)));
            goto L_1F2767C;
            L_1F276D4:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 8));
            goto L_1F276E8;
            L_1F276E4:
            f8 = 0;
            L_1F276E8:
            return x0;
            L_1F27708:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F2771C;
            L_1F2771C:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F27758;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t6) == 0) goto L_1F276E8;
            il2cpp_helper_0xAF5570(MEM64(t6));
            x19 = x0;
            L_1F27758:
            x20 = 0;
            goto L_1F27764;
            L_1F27764:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1F27784;
            _Unwind_Resume(x19);
            L_1F27784:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F27790 Offset: 0x1F27790
        private float GetSecurityFromFactionMultiplier(Faction faction)
        {
            if ((*(0x3B0ABEA) & 1) != 0) {
                x1 = faction;
                x19 = faction;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F277C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ABEA) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F277C8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F277D8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F277D8:
            t1 = UnityEngine.Object.op_Equality(faction, 0);
            if ((t1 & 1) != 0) {
                f8 = 0;
                x0 = t1;
                goto L_1F27844;
            }
            if (faction == 0) {
                x0 = t1;
                goto L_1F27858;
            }
            if (MEM32(faction + 0x1B4) == 0) {
                f8 = 0;
                x0 = t1;
                goto L_1F27844;
            }
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                f8 = 0;
                x20 = MEM64(faction + 0x68);
                goto L_1F27810;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            f8 = 0;
            x20 = MEM64(faction + 0x68);
            L_1F27810:
            t2 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t2 & 1) != 0) {
                x0 = t2;
                goto L_1F27844;
            }
            if (MEM32(faction + 0x1B4) != 4) {
                x0 = t2;
                goto L_1F27838;
            }
            f8 = ?;
            x0 = t2;
            goto L_1F27844;
            L_1F27838:
            if (MEM64(faction + 0x68) == 0) goto L_1F27858;
            f8 = MEM32(MEM64(faction + 0x68) + 0x40);
            L_1F27844:
            return x0;
            L_1F27858:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F2785C Offset: 0x1F2785C
        private static float GetUnitSecurityRating(float combatRatingToSecurityLevelMultiplier, Unit station)
        {
            if (combatRatingToSecurityLevelMultiplier == 0) {
                x0 = combatRatingToSecurityLevelMultiplier;
                x1 = station;
                goto L_1F27884;
            }
            t1 = Pixelfactor.IP.Engine.Unit.get_CombatRating(combatRatingToSecurityLevelMultiplier);
            return x0;
            L_1F27884:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F27888 Offset: 0x1F27888
        public bool IsSectorANeighbourOfControllingFaction(Faction faction, bool includeUnstable = False)
        {
            if ((*(0x3B0ABEB) & 1) != 0) {
                x1 = faction;
                x19 = includeUnstable;
                x2 = includeUnstable;
                x20 = faction;
                x21 = this;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1F27900;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorNeighbour>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ABEB) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1F27900:
            local_20 = f0;
            local_28 = f0;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = this.controllingFaction;
                goto L_1F2791C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = this.controllingFaction;
            L_1F2791C:
            t1 = UnityEngine.Object.op_Equality(x22, faction);
            if ((t1 & 1) == 0) goto L_1F27938;
            x0 = 0;
            goto L_1F279EC;
            L_1F27938:
            if (this.neighbors == 0) {
                x0 = this.neighbors;
                goto L_1F27A0C;
            }
            t2 = System.Collections.Generic.List<SectorNeighbour>.GetEnumerator(this.neighbors);
            local_20 = local_0;
            local_28 = local_8;
            x0 = t2;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.MoveNext()));
            L_1F2796C:
            t3 = System.Collections.Generic.List.Enumerator<SectorNeighbour>.MoveNext((sp + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F279CC;
            }
            if ((includeUnstable & 1) != 0) {
                x0 = t3;
                x8 = local_30;
                goto L_1F27994;
            }
            if (local_38 == 0) {
                x0 = t3;
                goto L_1F27A08;
            }
            if (MEM8(local_38 + 0x30) != 0) {
                x0 = t3;
                goto L_1F2796C;
            }
            x0 = t3;
            x8 = local_30;
            L_1F27994:
            if (x8 == 0) goto L_1F27A04;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(x8 + 0x110);
                goto L_1F279AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(x8 + 0x110);
            L_1F279AC:
            t4 = UnityEngine.Object.op_Equality(x21, faction);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1F2796C;
            }
            x0 = t4;
            x19 = 1;
            x20 = 6;
            goto L_1F279D4;
            L_1F279CC:
            x19 = 0;
            x20 = 7;
            L_1F279D4:
            System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose((sp + 0x20));
            L_1F279E0:
            x0 = (x19 & (x20 == 6 ? 1 : 0));
            L_1F279EC:
            return x0;
            L_1F27A04:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F27A08:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F27A0C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F27A20;
            L_1F27A20:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F27A54;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose((sp + 0x20));
            if (MEM64(t5) != 0) {
                x20 = MEM64(t5);
                goto L_1F27A5C;
            }
            x19 = 0;
            x20 = MEM64(t5);
            goto L_1F279E0;
            L_1F27A54:
            x20 = 0;
            goto L_1F27A68;
            L_1F27A5C:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_1F27A68:
            System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1F27A80;
            _Unwind_Resume(x19);
            L_1F27A80:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F27A8C Offset: 0x1F27A8C
        public bool IsSectorAnUncontrolledBorderSector(bool includeUnstable = False)
        {
            if ((*(0x3B0ABEC) & 1) != 0) {
                x1 = includeUnstable;
                x19 = includeUnstable;
                x20 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F27AFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorNeighbour>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ABEC) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F27AFC:
            local_20 = f0;
            local_28 = f0;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.controllingFaction;
                goto L_1F27B18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.controllingFaction;
            L_1F27B18:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_1F27B34;
            x0 = 0;
            goto L_1F27BE8;
            L_1F27B34:
            if (this.neighbors == 0) {
                x0 = this.neighbors;
                goto L_1F27C04;
            }
            t2 = System.Collections.Generic.List<SectorNeighbour>.GetEnumerator(this.neighbors);
            local_20 = local_0;
            local_28 = local_8;
            x0 = t2;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.MoveNext()));
            L_1F27B68:
            t3 = System.Collections.Generic.List.Enumerator<SectorNeighbour>.MoveNext((sp + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F27BC8;
            }
            if ((includeUnstable & 1) != 0) {
                x0 = t3;
                x8 = local_30;
                goto L_1F27B90;
            }
            if (local_38 == 0) {
                x0 = t3;
                goto L_1F27C00;
            }
            if (MEM8(local_38 + 0x30) != 0) {
                x0 = t3;
                goto L_1F27B68;
            }
            x0 = t3;
            x8 = local_30;
            L_1F27B90:
            if (x8 == 0) goto L_1F27BFC;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(x8 + 0x110);
                goto L_1F27BA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(x8 + 0x110);
            L_1F27BA8:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1F27B68;
            }
            x0 = t4;
            x19 = 1;
            x20 = 6;
            goto L_1F27BD0;
            L_1F27BC8:
            x19 = 0;
            x20 = 7;
            L_1F27BD0:
            System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose((sp + 0x20));
            L_1F27BDC:
            x0 = (x19 & (x20 == 6 ? 1 : 0));
            L_1F27BE8:
            return x0;
            L_1F27BFC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F27C00:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F27C04:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F27C18;
            L_1F27C18:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F27C4C;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose((sp + 0x20));
            if (MEM64(t5) != 0) {
                x20 = MEM64(t5);
                goto L_1F27C54;
            }
            x19 = 0;
            x20 = MEM64(t5);
            goto L_1F27BDC;
            L_1F27C4C:
            x20 = 0;
            goto L_1F27C60;
            L_1F27C54:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_1F27C60:
            System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1F27C78;
            _Unwind_Resume(x19);
            L_1F27C78:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F27C84 Offset: 0x1F27C84
        public bool IsSectorAControlledBorderSector(Faction faction, bool includeUnstable = False)
        {
            if ((*(0x3B0ABED) & 1) != 0) {
                x1 = faction;
                x19 = includeUnstable;
                x2 = includeUnstable;
                x20 = faction;
                x21 = this;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1F27CFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorNeighbour>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ABED) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1F27CFC:
            local_20 = f0;
            local_28 = f0;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = this.controllingFaction;
                goto L_1F27D18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = this.controllingFaction;
            L_1F27D18:
            t1 = UnityEngine.Object.op_Inequality(x22, faction);
            if ((t1 & 1) == 0) goto L_1F27D34;
            x0 = 0;
            goto L_1F27DE8;
            L_1F27D34:
            if (this.neighbors == 0) {
                x0 = this.neighbors;
                goto L_1F27E08;
            }
            t2 = System.Collections.Generic.List<SectorNeighbour>.GetEnumerator(this.neighbors);
            local_20 = local_0;
            local_28 = local_8;
            x0 = t2;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.MoveNext()));
            L_1F27D68:
            t3 = System.Collections.Generic.List.Enumerator<SectorNeighbour>.MoveNext((sp + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F27DC8;
            }
            if ((includeUnstable & 1) != 0) {
                x0 = t3;
                x8 = local_30;
                goto L_1F27D90;
            }
            if (local_38 == 0) {
                x0 = t3;
                goto L_1F27E04;
            }
            if (MEM8(local_38 + 0x30) != 0) {
                x0 = t3;
                goto L_1F27D68;
            }
            x0 = t3;
            x8 = local_30;
            L_1F27D90:
            if (x8 == 0) goto L_1F27E00;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(x8 + 0x110);
                goto L_1F27DA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(x8 + 0x110);
            L_1F27DA8:
            t4 = UnityEngine.Object.op_Inequality(x21, faction);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1F27D68;
            }
            x0 = t4;
            x19 = 1;
            x20 = 6;
            goto L_1F27DD0;
            L_1F27DC8:
            x19 = 0;
            x20 = 7;
            L_1F27DD0:
            System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose((sp + 0x20));
            L_1F27DDC:
            x0 = (x19 & (x20 == 6 ? 1 : 0));
            L_1F27DE8:
            return x0;
            L_1F27E00:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F27E04:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F27E08:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F27E1C;
            L_1F27E1C:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F27E50;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose((sp + 0x20));
            if (MEM64(t5) != 0) {
                x20 = MEM64(t5);
                goto L_1F27E58;
            }
            x19 = 0;
            x20 = MEM64(t5);
            goto L_1F27DDC;
            L_1F27E50:
            x20 = 0;
            goto L_1F27E64;
            L_1F27E58:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_1F27E64:
            System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1F27E7C;
            _Unwind_Resume(x19);
            L_1F27E7C:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F27E88 Offset: 0x1F27E88
        public Sector CalculateNearestControlledSector(int maxJumpDistance, out int jumpDistance)
        {
            if ((*(0x3B0ABEE) & 1) != 0) {
                x1 = maxJumpDistance;
                x19 = jumpDistance;
                x2 = jumpDistance;
                x20 = this;
                x21 = maxJumpDistance;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F27EFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Sector, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SectorFinder));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.Sector.<>c.<CalculateNearestControlledSector>b__108_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Sector.<>c));
            *(0x3B0ABEE) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F27EFC:
            MEM32(jumpDistance) = -1;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x22 = this.controllingFaction;
                goto L_1F27F18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x22 = this.controllingFaction;
            L_1F27F18:
            t1 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t1 & 1) == 0) goto L_1F27F48;
            MEM32(jumpDistance) = 0;
            return this;
            L_1F27F48:
            if (MEM32(typeof(Pixelfactor.IP.Engine.Sector.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.Sector.<>c);
                x24 = &slot(typeof(Pixelfactor.IP.Engine.Sector.<>c));
                goto L_1F27F64;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Sector.<>c));
            x0 = typeof(Pixelfactor.IP.Engine.Sector.<>c);
            x24 = &slot(typeof(Pixelfactor.IP.Engine.Sector.<>c));
            L_1F27F64:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x22 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1F27FCC;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x22 = &slot(typeof(System.Func<Sector, bool>));
                goto L_1F27F88;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x24);
            x22 = &slot(typeof(System.Func<Sector, bool>));
            L_1F27F88:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1F2800C;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Engine.Sector.<>c.<CalculateNearestControlledSector>b__108_0()));
            MEM64(MEM64(MEM64(x24) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x24) + 0xB8) + 0x8), x0);
            x22 = x0;
            L_1F27FCC:
            if (MEM32(typeof(Pixelfactor.IP.Engine.SectorFinder) + 0xE0) != 0) goto L_1F27FE4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.SectorFinder));
            L_1F27FE4:
            return Pixelfactor.IP.Engine.SectorFinder.FindNearestSectorWithinJumpDistanceOfSimple(this, maxJumpDistance, 0, x22, jumpDistance); // tail call
            L_1F2800C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F285F4 Offset: 0x1F285F4
        public int get_JumpDistanceToNearestControlledSector()
        {
            return this.jumpDistanceToNearestControlledSector;
        }

        // RVA: 0x1F285FC Offset: 0x1F285FC
        public void set_JumpDistanceToNearestControlledSector(int value)
        {
            this.jumpDistanceToNearestControlledSector = value;
            return;
        }

        // RVA: 0x1F28604 Offset: 0x1F28604
        public void RefreshJumpDistanceToNearestControlledSector()
        {
            t1 = Pixelfactor.IP.Engine.Sector.CalculateJumpDistanceToNearestControlledSector(this);
            this.jumpDistanceToNearestControlledSector = t1;
            return;
        }

        // RVA: 0x1F2861C Offset: 0x1F2861C
        public int CalculateJumpDistanceToNearestControlledSector()
        {
            if ((*(0x3B0ABEF) & 1) != 0) {
                x19 = this;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1F286D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorNeighbour>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ABEF) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1F286D0:
            local_40 = f0;
            local_48 = f0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.controllingFaction;
                goto L_1F286F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.controllingFaction;
            L_1F286F4:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F28710;
            x20 = 0;
            goto L_1F28938;
            L_1F28710:
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F28728;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F28728:
            if (*(0x3B067FB) != 0) {
                x26 = 0x3b06000;
                goto L_1F28748;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x26 = 0x3b06000;
            L_1F28748:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1F2875C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1F2875C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F28968;
            if (MEM32(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x178) == 0) goto L_1F28934;
            if (this.neighbors == 0) {
                x0 = this.neighbors;
                goto L_1F28968;
            }
            t2 = System.Collections.Generic.List<SectorNeighbour>.GetEnumerator(this.neighbors);
            local_40 = local_0;
            local_48 = local_8;
            x0 = t2;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.MoveNext()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            x27 = &slot(methodof(System.Collections.Generic.List<Sector>.GetEnumerator()));
            x28 = &slot(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose()));
            L_1F287BC:
            t3 = System.Collections.Generic.List.Enumerator<SectorNeighbour>.MoveNext((sp + 0x40));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F28820;
            }
            if (local_58 == 0) {
                x0 = t3;
                goto L_1F2895C;
            }
            if (MEM8(local_58 + 0x30) != 0) {
                x0 = t3;
                goto L_1F287BC;
            }
            if (local_50 == 0) {
                x0 = t3;
                goto L_1F28960;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(local_50 + 0x110);
                goto L_1F287F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(local_50 + 0x110);
            L_1F287F8:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1F287BC;
            }
            System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose((sp + 0x40));
            x20 = 1;
            goto L_1F28938;
            L_1F28820:
            System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose((sp + 0x40));
            L_1F2882C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1F2883C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1F2883C:
            if (MEM8(x26 + 0x7FB) != 0) goto L_1F28858;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x26 + 0x7FB) = 1;
            L_1F28858:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1F2886C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1F2886C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F28968;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8);
                goto L_1F28968;
            }
            t5 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8));
            local_20 = local_0;
            local_30 = local_10;
            x0 = t5;
            x20 = -1;
            L_1F288A0:
            t6 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_1F28924;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1F288C4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1F288C4:
            t7 = UnityEngine.Object.op_Inequality(x21, this);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_1F288A0;
            }
            if (x21 == 0) {
                x0 = t7;
                goto L_1F28964;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = MEM64(x21 + 0x110);
                goto L_1F288F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = MEM64(x21 + 0x110);
            L_1F288F0:
            t8 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_1F288A0;
            }
            t9 = Pixelfactor.IP.Engine.Sector.GetJumpDistanceTo(x21, this);
            if (((t9 >> 31) & 1) != 0) {
                x0 = t9;
                goto L_1F288A0;
            }
            x0 = t9;
            x20 = (t9 < x20 ? t9 : x20);
            goto L_1F288A0;
            L_1F28924:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            goto L_1F28938;
            L_1F28934:
            x20 = -1;
            L_1F28938:
            return x20;
            L_1F2895C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F28960:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F28964:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F28968:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F28994;
            L_1F28994:
            if (x1 != 1) {
                x21 = x0;
                goto L_1F289C8;
            }
            t10 = __cxa_begin_catch(x0);
            t11 = __cxa_end_catch(t10);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t10) == 0) goto L_1F28938;
            il2cpp_helper_0xAF5570(MEM64(t10));
            x21 = x0;
            L_1F289C8:
            x19 = 0;
            goto L_1F289D4;
            L_1F289D4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x19 == 0) goto L_1F28A3C;
            il2cpp_helper_0xAF5570(x19);
            if (x1 != 1) {
                x21 = x0;
                goto L_1F28A20;
            }
            t12 = __cxa_begin_catch(x0);
            t13 = __cxa_end_catch(t12);
            System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose((sp + 0x40));
            if (MEM64(t12) == 0) {
                x20 = MEM64(t12);
                goto L_1F2882C;
            }
            il2cpp_helper_0xAF5570(MEM64(t12));
            x21 = x0;
            L_1F28A20:
            x20 = 0;
            goto L_1F28A2C;
            L_1F28A2C:
            System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose((sp + 0x40));
            if (x20 != 0) goto L_1F28A44;
            L_1F28A3C:
            _Unwind_Resume(x21);
            L_1F28A44:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F28A50 Offset: 0x1F28A50
        public float get_AdjustedSecurityLevel()
        {
            return this;
        }

        // RVA: 0x1F28AA8 Offset: 0x1F28AA8
        public float get_AdjustedSecurityLevel01()
        {
            return this;
        }

        // RVA: 0x1F28A80 Offset: 0x1F28A80
        public float get_FringeSectorRating()
        {
            return this;
        }

        // RVA: 0x1F28AE0 Offset: 0x1F28AE0
        public float get_DistanceFromUniverseCenter()
        {
            return this;
        }

        // RVA: 0x1F28AE8 Offset: 0x1F28AE8
        public void set_DistanceFromUniverseCenter(float value)
        {
            this.distanceFromUniverseCenter = f0;
            return;
        }

        // RVA: 0x1F28AF0 Offset: 0x1F28AF0
        public float get_DistanceFromUniverseCenter01()
        {
            return this;
        }

        // RVA: 0x1F28AF8 Offset: 0x1F28AF8
        public void set_DistanceFromUniverseCenter01(float value)
        {
            this.distanceFromUniverseCenter01 = f0;
            return;
        }

        // RVA: 0x1F28B00 Offset: 0x1F28B00
        public IEnumerable<Faction> get_FactionsHeadquartered()
        {
            return this.factionsHeadquarteredInThisSector;
        }

        // RVA: 0x1F28B08 Offset: 0x1F28B08
        internal bool RemoveHeadquarateredFaction(Faction faction)
        {
            if ((*(0x3B0ABF0) & 1) != 0) {
                x1 = faction;
                x19 = faction;
                x20 = this;
                goto L_1F28B38;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Faction>.Remove()));
            *(0x3B0ABF0) = 1;
            L_1F28B38:
            if (this.factionsHeadquarteredInThisSector == 0) {
                x0 = this.factionsHeadquarteredInThisSector;
                goto L_1F28B5C;
            }
            return System.Collections.Generic.HashSet<object>.Remove(this.factionsHeadquarteredInThisSector, faction); // tail call
            L_1F28B5C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F28B60 Offset: 0x1F28B60
        internal bool AddHeadquarateredFaction(Faction faction)
        {
            if ((*(0x3B0ABF1) & 1) != 0) {
                x1 = faction;
                x19 = faction;
                x20 = this;
                goto L_1F28B90;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Faction>.Add()));
            *(0x3B0ABF1) = 1;
            L_1F28B90:
            if (this.factionsHeadquarteredInThisSector == 0) {
                x0 = this.factionsHeadquarteredInThisSector;
                goto L_1F28BB4;
            }
            return System.Collections.Generic.HashSet<object>.Add(this.factionsHeadquarteredInThisSector, faction); // tail call
            L_1F28BB4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F28BB8 Offset: 0x1F28BB8
        public double get_LastTimeChangedControl()
        {
            return this;
        }

        // RVA: 0x1F28BC0 Offset: 0x1F28BC0
        public void set_LastTimeChangedControl(double value)
        {
            this.lastTimeChangedControl = f0;
            return;
        }

        // RVA: 0x1F28BC8 Offset: 0x1F28BC8
        public bool get_HasCustomAppearanceSettings()
        {
            if ((*(0x3B0ABF2) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                x22 = &slot(methodof(UnityEngine.Component.GetComponent<CustomSectorAppearance>()));
                goto L_1F28C14;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<CustomSectorAppearance>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ABF2) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            x22 = &slot(methodof(UnityEngine.Component.GetComponent<CustomSectorAppearance>()));
            L_1F28C14:
            t1 = UnityEngine.Component.GetComponent<object>(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = t1;
                goto L_1F28C38;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = t1;
            L_1F28C38:
            return UnityEngine.Object.op_Inequality(x19, 0); // tail call
        }

        // RVA: 0x1F28C54 Offset: 0x1F28C54
        public void GenerateSpaceBackgroundWithNewSeed()
        {
            if ((*(0x3B0ABF3) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(System.DateTime));
                goto L_1F28C8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.DateTime));
            *(0x3B0ABF3) = 1;
            x20 = &slot(typeof(System.DateTime));
            L_1F28C8C:
            local_8 = 0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F28CA0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F28CA0:
            t1 = System.DateTime.get_Now();
            local_8 = t1;
            t2 = System.DateTime.get_Ticks((sp + 8));
            this.RandomSeed = t2;
            Pixelfactor.IP.Engine.Sector.GenerateSpaceBackground(this);
            return;
        }

        // RVA: 0x1F28CD4 Offset: 0x1F28CD4
        public void GenerateSpaceBackground()
        {
            if ((*(0x3B0ABF4) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                x22 = &slot(methodof(UnityEngine.Component.GetComponent<CustomSectorAppearance>()));
                goto L_1F28D44;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<CustomSectorAppearance>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Random));
            *(0x3B0ABF4) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            x22 = &slot(methodof(UnityEngine.Component.GetComponent<CustomSectorAppearance>()));
            L_1F28D44:
            t1 = UnityEngine.Component.GetComponent<object>(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = t1;
                goto L_1F28D68;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = t1;
            L_1F28D68:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F28E24;
            }
            il2cpp_helper_0xB0EBB0(typeof(System.Random));
            if (x0 == 0) goto L_1F28F00;
            System.Random.ctor(x0, this.RandomSeed);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = x0;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F28DBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = x0;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F28DBC:
            if (*(0x3B067FB) != 0) goto L_1F28DDC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F28DDC:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1F28DF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1F28DF0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F28F00;
            if (x20 == 0) goto L_1F28F00;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0xB8) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0xB8);
                goto L_1F28F00;
            }
            Pixelfactor.IP.SpaceUnity.SpaceConstructor.Generate(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0xB8), x19, MEM64(x20 + 0x18)); // tail call
            return;
            L_1F28E24:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1F28E34;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1F28E34:
            if (*(0x3B067FB) != 0) goto L_1F28E54;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F28E54:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1F28E68;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1F28E68:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F28F00;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x19 = MEM32(x19 + 0x60);
                x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0xB8);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F28E94;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x19 = MEM32(x19 + 0x60);
            x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0xB8);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F28E94:
            if (*(0x3B07B16) != 0) goto L_1F28EB4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F28EB4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F28EC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F28EC8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F28F00;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F28F00;
            if (x20 == 0) goto L_1F28F00;
            Pixelfactor.IP.SpaceUnity.SpaceConstructor.Generate(x20, x19, MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x48)); // tail call
            return;
            L_1F28F00:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F28F04 Offset: 0x1F28F04
        public void RemoveCustomSectorAppearanceSettings()
        {
            if ((*(0x3B0ABF5) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                x22 = &slot(methodof(UnityEngine.Component.GetComponent<CustomSectorAppearance>()));
                goto L_1F28F50;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<CustomSectorAppearance>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ABF5) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            x22 = &slot(methodof(UnityEngine.Component.GetComponent<CustomSectorAppearance>()));
            L_1F28F50:
            t1 = UnityEngine.Component.GetComponent<object>(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = t1;
                goto L_1F28F74;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = t1;
            L_1F28F74:
            t2 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t2 & 1) == 0) goto L_1F28FB0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F28F98;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F28F98:
            UnityEngine.Object.DestroyImmediate(x19); // tail call
            return;
            L_1F28FB0:
            return;
        }

        // RVA: 0x1F28FC0 Offset: 0x1F28FC0
        public CustomSectorAppearance CreateCustomSectorAppearanceSettings()
        {
            if ((*(0x3B0ABF6) & 1) != 0) {
                x19 = this;
                goto L_1F28FF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.AddComponent<CustomSectorAppearance>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SpaceUnity.SpaceConstructorParams));
            *(0x3B0ABF6) = 1;
            L_1F28FF8:
            t1 = UnityEngine.Component.get_gameObject(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F29064;
            }
            t2 = UnityEngine.GameObject.AddComponent<object>(t1);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SpaceUnity.SpaceConstructorParams));
            if (x0 == 0) goto L_1F29064;
            Pixelfactor.IP.SpaceUnity.SpaceConstructorParams.ctor(x0);
            if (t2 == 0) goto L_1F29064;
            MEM64(t2 + 0x18) = x0;
            IL2CPP_WRITE_BARRIER((t2 + 0x18), x0);
            return t2;
            L_1F29064:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F29068 Offset: 0x1F29068
        public CustomSectorAppearance GetOrCreateCustomAppearanceSettings()
        {
            if ((*(0x3B0ABF7) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                x22 = &slot(methodof(UnityEngine.Component.GetComponent<CustomSectorAppearance>()));
                goto L_1F290B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<CustomSectorAppearance>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0ABF7) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            x22 = &slot(methodof(UnityEngine.Component.GetComponent<CustomSectorAppearance>()));
            L_1F290B4:
            t1 = UnityEngine.Component.GetComponent<object>(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = t1;
                goto L_1F290D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = t1;
            L_1F290D8:
            t2 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F29100;
            return Pixelfactor.IP.Engine.Sector.CreateCustomSectorAppearanceSettings(this); // tail call
            L_1F29100:
            return x20;
        }

        // RVA: 0x1F29114 Offset: 0x1F29114
        public void RegisterMineDeployment()
        {
            t1 = UnityEngine.Time.get_time();
            this.lastTimeMineDeployed = t1;
            return;
        }

        // RVA: 0x1F29130 Offset: 0x1F29130
        public bool get_HasRecentMineDeployment()
        {
            t1 = UnityEngine.Time.get_time();
            return ((t1 - this.lastTimeMineDeployed) < 0 ? 1 : 0);
        }

        // RVA: 0x1F2915C Offset: 0x1F2915C
        public void .ctor()
        {
            if ((*(0x3B0ABF8) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.HashSet<Faction>));
                goto L_1F291EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<UnitType, HashSet<Unit>>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<UnitType, HashSet<Unit>>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Faction>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.HashSet<Faction>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorNeighbour>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<SectorNeighbour>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string));
            IL2CPP_RUNTIME_CLASS_INIT("Scene" /* string literal */);
            *(0x3B0ABF8) = 1;
            x21 = &slot(typeof(System.Collections.Generic.HashSet<Faction>));
            L_1F291EC:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F2942C;
            System.Collections.Generic.HashSet<object>.ctor(x0, 0x1e);
            this.factionsWithShipsInSector = x0;
            IL2CPP_WRITE_BARRIER((this + 0x18), x0);
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F2942C;
            System.Collections.Generic.HashSet<object>.ctor(x0, 8);
            this.factionsHeadquarteredInThisSector = x0;
            IL2CPP_WRITE_BARRIER((this + 0x40), x0);
            MEM32((this + 0x40) + 0x8) = -1;
            if (*(0x3B06670) != 0) {
                x20 = -1;
                x22 = 0x3b06000;
                x24 = &slot(typeof(System.Collections.Generic.Dictionary<UnitType, HashSet<Unit>>));
                goto L_1F29280;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Quaternion));
            *(0x3B06670) = 1;
            x20 = -1;
            x22 = 0x3b06000;
            x24 = &slot(typeof(System.Collections.Generic.Dictionary<UnitType, HashSet<Unit>>));
            L_1F29280:
            this.RandomSeed = x20;
            this.backgroundRotation = MEM64(MEM64(typeof(UnityEngine.Quaternion) + 0xB8));
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_1F2942C;
            System.Collections.Generic.Dictionary<Int32Enum, object>.ctor(x0);
            this.unitsByType = x0;
            IL2CPP_WRITE_BARRIER((this + 0x68), x0);
            MEM32((this + 0x68) + 0x8) = -1;
            if (MEM8(x22 + 0x670) != 0) {
                x23 = &slot(typeof(UnityEngine.Quaternion));
                x24 = &slot(typeof(string));
                goto L_1F292FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Quaternion));
            MEM8(x22 + 0x670) = 1;
            x23 = &slot(typeof(UnityEngine.Quaternion));
            x24 = &slot(typeof(string));
            L_1F292FC:
            this.LightRotation = MEM64(MEM64(MEM64(x23) + 0xB8));
            this.Description = MEM64(MEM64(MEM64(x24) + 0xB8));
            IL2CPP_WRITE_BARRIER((this + 0x88), MEM64(MEM64(MEM64(x24) + 0xB8)));
            MEM32((this + 0x88) + 0x10) = 0x3f800000;
            if (*(0x3B0666F) != 0) {
                x21 = &slot(typeof(System.Collections.Generic.List<SectorNeighbour>));
                x22 = &slot("Scene" /* string literal */);
                goto L_1F29360;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<SectorNeighbour>));
            x22 = &slot("Scene" /* string literal */);
            L_1F29360:
            this.MapPosition = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            MEM32(this + 0xA8) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            this.Name = MEM64(x22);
            IL2CPP_WRITE_BARRIER((this + 0xB0), MEM64(x22));
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F2942C;
            System.Collections.Generic.List<SectorNeighbour>.ctor(x0, 3);
            this.neighbors = x0;
            IL2CPP_WRITE_BARRIER((this + 0xB8), x0);
            this.SecurityLevel = f0;
            MEM64(this + 0x100) = 0x3f803f5e;
            MEM64(this + 0xF0) = *(0x2B425E0);
            this.SkyTintColor = *(0x2B42000);
            MEM64(this + 0xD8) = *(0x2B425D0);
            MEM64((this + 0x11c)) = ?;
            this.lastTimeMineDeployed = -0x3d380000;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_1F2942C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F29430 Offset: 0x1F29430
        private static void .cctor()
        {
            if ((*(0x3B0ABF9) & 1) != 0) {
                x20 = &slot(typeof(System.Collections.Generic.Dictionary<Sector, int>));
                goto L_1F29490;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<Sector, int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<Sector, int>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<Sector.ConnectingSceneNode>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Queue<Sector.ConnectingSceneNode>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Sector));
            *(0x3B0ABF9) = 1;
            x20 = &slot(typeof(System.Collections.Generic.Dictionary<Sector, int>));
            L_1F29490:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1F2951C;
            System.Collections.Generic.Dictionary<object, int>.ctor(x0, 0x64);
            MEM64(MEM64(typeof(Pixelfactor.IP.Engine.Sector) + 0xB8)) = x0;
            IL2CPP_WRITE_BARRIER(MEM64(typeof(Pixelfactor.IP.Engine.Sector) + 0xB8), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Queue<Sector.ConnectingSceneNode>));
            if (x0 == 0) goto L_1F2951C;
            System.Collections.Generic.Queue<Sector.ConnectingSceneNode>.ctor(x0);
            MEM64(MEM64(typeof(Pixelfactor.IP.Engine.Sector) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(typeof(Pixelfactor.IP.Engine.Sector) + 0xB8) + 0x8), x0); // tail call
            return;
            L_1F2951C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
