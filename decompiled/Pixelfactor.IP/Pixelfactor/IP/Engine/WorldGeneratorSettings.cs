// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1374
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class WorldGeneratorSettings : MonoBehaviour
    {
        // ---- Fields ----
        public float LineOvershootDistance; // 0x18
        public WorldPopulatorSectorTypeSettings SectorTypeSettings; // 0x20
        public int SeedValue; // 0x28
        private bool snapNodesEnabled; // 0x2C
        private int minNumScenes; // 0x30
        private int maxNumScenes; // 0x34
        private float snakiness; // 0x38
        private float minGateDistanceMultiplier; // 0x3C
        private float maxGateDistanceMultiplier; // 0x40
        private int maxConnections; // 0x44
        private float minAngleBetweenGates; // 0x48
        private float minDistanceBetweenSectors; // 0x4C
        private float maxDistanceBetweenSectors; // 0x50
        private float minSectorSnapRadius; // 0x54
        private float maxSectorSnapRadius; // 0x58
        private float minSectorDistance; // 0x5C
        public List<AsteroidType> AsteroidTypes; // 0x60
        public float AsteroidTypeWeightRandomness; // 0x68

        // ---- Methods ----

        // RVA: 0x1FD1358 Offset: 0x1FD1358
        public int get_MinNumScenes()
        {
            return this.minNumScenes;
        }

        // RVA: 0x1FD1360 Offset: 0x1FD1360
        public void set_MinNumScenes(int value)
        {
            this.minNumScenes = value;
            return;
        }

        // RVA: 0x1FD1368 Offset: 0x1FD1368
        public int get_MaxNumScenes()
        {
            return this.maxNumScenes;
        }

        // RVA: 0x1FD1370 Offset: 0x1FD1370
        public void set_MaxNumScenes(int value)
        {
            this.maxNumScenes = value;
            return;
        }

        // RVA: 0x1FD1378 Offset: 0x1FD1378
        public float get_Snakiness()
        {
            return this;
        }

        // RVA: 0x1FD1380 Offset: 0x1FD1380
        public void set_Snakiness(float value)
        {
            this.snakiness = f0;
            return;
        }

        // RVA: 0x1FD1388 Offset: 0x1FD1388
        public float get_MinSectorSnapRadius()
        {
            return this;
        }

        // RVA: 0x1FD1390 Offset: 0x1FD1390
        public void set_MinSectorSnapRadius(float value)
        {
            this.minSectorSnapRadius = f0;
            return;
        }

        // RVA: 0x1FD1398 Offset: 0x1FD1398
        public float get_MaxSectorSnapRadius()
        {
            return this;
        }

        // RVA: 0x1FD13A0 Offset: 0x1FD13A0
        public void set_MaxSectorSnapRadius(float value)
        {
            this.maxSectorSnapRadius = f0;
            return;
        }

        // RVA: 0x1FD13A8 Offset: 0x1FD13A8
        public float get_MinGateDistanceMultiplier()
        {
            return this;
        }

        // RVA: 0x1FD13B0 Offset: 0x1FD13B0
        public void set_MinGateDistanceMultiplier(float value)
        {
            this.minGateDistanceMultiplier = f0;
            return;
        }

        // RVA: 0x1FD13B8 Offset: 0x1FD13B8
        public float get_MaxGateDistanceMultiplier()
        {
            return this;
        }

        // RVA: 0x1FD13C0 Offset: 0x1FD13C0
        public void set_MaxGateDistanceMultiplier(float value)
        {
            this.maxGateDistanceMultiplier = f0;
            return;
        }

        // RVA: 0x1FD13C8 Offset: 0x1FD13C8
        public int get_MaxConnections()
        {
            return this.maxConnections;
        }

        // RVA: 0x1FD13D0 Offset: 0x1FD13D0
        public void set_MaxConnections(int value)
        {
            this.maxConnections = value;
            return;
        }

        // RVA: 0x1FD13D8 Offset: 0x1FD13D8
        public float get_MinAngleBetweenGates()
        {
            return this;
        }

        // RVA: 0x1FD13E0 Offset: 0x1FD13E0
        public void set_MinAngleBetweenGates(float value)
        {
            this.minAngleBetweenGates = f0;
            return;
        }

        // RVA: 0x1FD13E8 Offset: 0x1FD13E8
        public float get_MaxDistanceBetweenSectors()
        {
            return this;
        }

        // RVA: 0x1FD13F0 Offset: 0x1FD13F0
        public void set_MaxDistanceBetweenSectors(float value)
        {
            this.maxDistanceBetweenSectors = f0;
            return;
        }

        // RVA: 0x1FD13F8 Offset: 0x1FD13F8
        public float get_MinDistanceBetweenSectors()
        {
            return this;
        }

        // RVA: 0x1FD1400 Offset: 0x1FD1400
        public void set_MinDistanceBetweenSectors(float value)
        {
            this.minDistanceBetweenSectors = f0;
            return;
        }

        // RVA: 0x1FD1408 Offset: 0x1FD1408
        public float get_MinSectorDistance()
        {
            return this;
        }

        // RVA: 0x1FD1410 Offset: 0x1FD1410
        public void set_MinSectorDistance(float value)
        {
            this.minSectorDistance = f0;
            return;
        }

        // RVA: 0x1FD1418 Offset: 0x1FD1418
        public bool get_SnapNodesEnabled()
        {
            return this.snapNodesEnabled;
        }

        // RVA: 0x1FD1420 Offset: 0x1FD1420
        public void set_SnapNodesEnabled(bool value)
        {
            this.snapNodesEnabled = (value & 1);
            return;
        }

        // RVA: 0x1FD142C Offset: 0x1FD142C
        public void .ctor()
        {
            this.LineOvershootDistance = 0x42700000;
            this.SeedValue = -1;
            this.snapNodesEnabled = 1;
            this.maxGateDistanceMultiplier = 0x3fa00004;
            this.minNumScenes = *(0x2B42E50);
            this.snakiness = *(0x2B42E58);
            this.maxSectorSnapRadius = 0x43024120;
            this.minAngleBetweenGates = *(0x2B42EB0);
            this.AsteroidTypeWeightRandomness = 0x3e4c;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
