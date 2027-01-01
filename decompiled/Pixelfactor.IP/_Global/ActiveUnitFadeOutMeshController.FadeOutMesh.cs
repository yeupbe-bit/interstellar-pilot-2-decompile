// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 2297
// ============================================================================
private struct ActiveUnitFadeOutMeshController.FadeOutMesh
{
    // ---- Fields ----
    public MaterialPropertyBlock MaterialPropertyBlock; // 0x0
    public MeshRenderer MeshRenderer; // 0x8
    public float OriginalAlpha; // 0x10

    // ---- Methods ----

    // RVA: 0x214EAD4 Offset: 0x214EAD4
    public void .ctor(MeshRenderer meshRenderer, MaterialPropertyBlock materialPropertyBlock, float originalAlpha)
    {
        this.OriginalAlpha = 0;
        this.MaterialPropertyBlock = 0;
        this.MeshRenderer = meshRenderer;
        IL2CPP_WRITE_BARRIER((this + 0x8), meshRenderer);
        this.MaterialPropertyBlock = materialPropertyBlock;
        IL2CPP_WRITE_BARRIER(this, materialPropertyBlock);
        this.OriginalAlpha = f0;
        return;
    }
}
