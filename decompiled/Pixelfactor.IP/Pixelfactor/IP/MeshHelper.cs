// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP
// TypeDefIndex: 29
// ============================================================================
namespace Pixelfactor.IP
{
    public static class MeshHelper
    {
        // ---- Methods ----

        // RVA: 0x1D6AC78 Offset: 0x1D6AC78
        public static void CreatePlaneMesh(ref Matrix4x4 vertexTransform, Vector3[] vertices, Vector2[] uv, int[] triangles, ref int vertexStartIndex, ref int uvStartIndex, ref int triangleStartIndex)
        {
            t1 = UnityEngine.Matrix4x4.MultiplyPoint(vertexTransform, 0);
            if (vertices == 0) {
                x0 = t1;
                goto L_1D6AF24;
            }
            if (MEM64(vertexStartIndex) >= MEM32(vertices + 0x18)) {
                x0 = t1;
                goto L_1D6AF20;
            }
            MEM64((vertices + (MEM64(vertexStartIndex) * 12)) + 0x20) = f0;
            MEM64((vertices + (MEM64(vertexStartIndex) * 12)) + 0x28) = f1;
            MEM32((vertices + (MEM64(vertexStartIndex) * 12)) + 0x28) = f2;
            t2 = UnityEngine.Matrix4x4.MultiplyPoint(vertexTransform, 0);
            if ((MEM32(vertexStartIndex) + 1) >= MEM32(vertices + 0x18)) {
                x0 = t2;
                goto L_1D6AF20;
            }
            MEM64((vertices + ((int)((MEM32(vertexStartIndex) + 1)) * 12)) + 0x20) = f0;
            MEM64((vertices + ((int)((MEM32(vertexStartIndex) + 1)) * 12)) + 0x28) = f1;
            MEM32((vertices + ((int)((MEM32(vertexStartIndex) + 1)) * 12)) + 0x28) = f2;
            t3 = UnityEngine.Matrix4x4.MultiplyPoint(vertexTransform, 0);
            if ((MEM32(vertexStartIndex) + 2) >= MEM32(vertices + 0x18)) {
                x0 = t3;
                goto L_1D6AF20;
            }
            MEM64((vertices + ((int)((MEM32(vertexStartIndex) + 2)) * 12)) + 0x20) = f0;
            MEM64((vertices + ((int)((MEM32(vertexStartIndex) + 2)) * 12)) + 0x28) = f1;
            MEM32((vertices + ((int)((MEM32(vertexStartIndex) + 2)) * 12)) + 0x28) = f2;
            t4 = UnityEngine.Matrix4x4.MultiplyPoint(vertexTransform, 0);
            if ((MEM32(vertexStartIndex) + 3) >= MEM32(vertices + 0x18)) {
                x0 = t4;
                goto L_1D6AF20;
            }
            MEM64((vertices + ((int)((MEM32(vertexStartIndex) + 3)) * 12)) + 0x20) = f0;
            MEM64((vertices + ((int)((MEM32(vertexStartIndex) + 3)) * 12)) + 0x28) = f1;
            MEM32((vertices + ((int)((MEM32(vertexStartIndex) + 3)) * 12)) + 0x28) = f2;
            if (uv == 0) {
                x0 = t4;
                goto L_1D6AF24;
            }
            if (MEM64(uvStartIndex) >= MEM32(uv + 0x18)) {
                x0 = t4;
                goto L_1D6AF20;
            }
            MEM64((uv + MEM64(uvStartIndex)) + 0x20) = ?;
            if ((MEM32(uvStartIndex) + 1) >= MEM32(uv + 0x18)) {
                x0 = t4;
                goto L_1D6AF20;
            }
            MEM64((uv + (MEM32(uvStartIndex) + 1)) + 0x20) = *(0x2B3EFB8);
            if ((MEM32(uvStartIndex) + 2) >= MEM32(uv + 0x18)) {
                x0 = t4;
                goto L_1D6AF20;
            }
            MEM64((uv + (MEM32(uvStartIndex) + 2)) + 0x20) = *(0x2ADDDA0);
            if ((MEM32(uvStartIndex) + 3) >= MEM32(uv + 0x18)) {
                x0 = t4;
                goto L_1D6AF20;
            }
            MEM64((uv + (MEM32(uvStartIndex) + 3)) + 0x20) = 0;
            if (triangles == 0) {
                x0 = t4;
                goto L_1D6AF24;
            }
            if (MEM64(triangleStartIndex) >= MEM32(triangles + 0x18)) {
                x0 = t4;
                goto L_1D6AF20;
            }
            MEM32((triangles + MEM64(triangleStartIndex)) + 0x20) = MEM32(vertexStartIndex);
            if ((MEM32(triangleStartIndex) + 1) >= MEM32(triangles + 0x18)) {
                x0 = t4;
                goto L_1D6AF20;
            }
            MEM32((triangles + (MEM32(triangleStartIndex) + 1)) + 0x20) = (MEM32(vertexStartIndex) + 1);
            if ((MEM32(triangleStartIndex) + 2) >= MEM32(triangles + 0x18)) {
                x0 = t4;
                goto L_1D6AF20;
            }
            MEM32((triangles + (MEM32(triangleStartIndex) + 2)) + 0x20) = (MEM32(vertexStartIndex) + 2);
            if ((MEM32(triangleStartIndex) + 3) >= MEM32(triangles + 0x18)) {
                x0 = t4;
                goto L_1D6AF20;
            }
            MEM32((triangles + (MEM32(triangleStartIndex) + 3)) + 0x20) = (MEM32(vertexStartIndex) + 2);
            if ((MEM32(triangleStartIndex) + 4) >= MEM32(triangles + 0x18)) {
                x0 = t4;
                goto L_1D6AF20;
            }
            MEM32((triangles + (MEM32(triangleStartIndex) + 4)) + 0x20) = (MEM32(vertexStartIndex) + 1);
            if ((MEM32(triangleStartIndex) + 5) >= MEM32(triangles + 0x18)) {
                x0 = t4;
                goto L_1D6AF20;
            }
            MEM32((triangles + (MEM32(triangleStartIndex) + 5)) + 0x20) = (MEM32(vertexStartIndex) + 3);
            MEM32(vertexStartIndex) = (MEM32(vertexStartIndex) + 4);
            MEM32(uvStartIndex) = (MEM32(uvStartIndex) + 4);
            MEM32(triangleStartIndex) = (MEM32(triangleStartIndex) + 6);
            return;
            L_1D6AF20:
            il2cpp_helper_0xB0EBC8(x0);
            L_1D6AF24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D6AF28 Offset: 0x1D6AF28
        public static void CreateTriangle(ref Matrix4x4 vertexTransform, Vector3[] vertices, Vector2[] uv, int[] triangles, ref int vertexStartIndex, ref int uvStartIndex, ref int triangleStartIndex)
        {
            t1 = UnityEngine.Matrix4x4.MultiplyPoint(vertexTransform, 0);
            if (vertices == 0) {
                x0 = t1;
                goto L_1D6B114;
            }
            if (MEM64(vertexStartIndex) >= MEM32(vertices + 0x18)) {
                x0 = t1;
                goto L_1D6B110;
            }
            MEM64((vertices + (MEM64(vertexStartIndex) * 12)) + 0x20) = f0;
            MEM64((vertices + (MEM64(vertexStartIndex) * 12)) + 0x28) = f1;
            MEM32((vertices + (MEM64(vertexStartIndex) * 12)) + 0x28) = f2;
            t2 = UnityEngine.Matrix4x4.MultiplyPoint(vertexTransform, 0);
            if ((MEM32(vertexStartIndex) + 1) >= MEM32(vertices + 0x18)) {
                x0 = t2;
                goto L_1D6B110;
            }
            MEM64((vertices + ((int)((MEM32(vertexStartIndex) + 1)) * 12)) + 0x20) = f0;
            MEM64((vertices + ((int)((MEM32(vertexStartIndex) + 1)) * 12)) + 0x28) = f1;
            MEM32((vertices + ((int)((MEM32(vertexStartIndex) + 1)) * 12)) + 0x28) = f2;
            t3 = UnityEngine.Matrix4x4.MultiplyPoint(vertexTransform, 0);
            if ((MEM32(vertexStartIndex) + 2) >= MEM32(vertices + 0x18)) {
                x0 = t3;
                goto L_1D6B110;
            }
            MEM64((vertices + ((int)((MEM32(vertexStartIndex) + 2)) * 12)) + 0x20) = f0;
            MEM64((vertices + ((int)((MEM32(vertexStartIndex) + 2)) * 12)) + 0x28) = f1;
            MEM32((vertices + ((int)((MEM32(vertexStartIndex) + 2)) * 12)) + 0x28) = f2;
            if (uv == 0) {
                x0 = t3;
                goto L_1D6B114;
            }
            if (MEM64(uvStartIndex) >= MEM32(uv + 0x18)) {
                x0 = t3;
                goto L_1D6B110;
            }
            MEM64((uv + MEM64(uvStartIndex)) + 0x20) = 0;
            if ((MEM32(uvStartIndex) + 1) >= MEM32(uv + 0x18)) {
                x0 = t3;
                goto L_1D6B110;
            }
            MEM64((uv + (MEM32(uvStartIndex) + 1)) + 0x20) = *(0x2B3EFB8);
            if ((MEM32(uvStartIndex) + 2) >= MEM32(uv + 0x18)) {
                x0 = t3;
                goto L_1D6B110;
            }
            MEM64((uv + (MEM32(uvStartIndex) + 2)) + 0x20) = *(0x2B41760);
            if (triangles == 0) {
                x0 = t3;
                goto L_1D6B114;
            }
            if (MEM64(triangleStartIndex) >= MEM32(triangles + 0x18)) {
                x0 = t3;
                goto L_1D6B110;
            }
            MEM32((triangles + MEM64(triangleStartIndex)) + 0x20) = MEM32(vertexStartIndex);
            if ((MEM32(triangleStartIndex) + 1) >= MEM32(triangles + 0x18)) {
                x0 = t3;
                goto L_1D6B110;
            }
            MEM32((triangles + (MEM32(triangleStartIndex) + 1)) + 0x20) = (MEM32(vertexStartIndex) + 1);
            if ((MEM32(triangleStartIndex) + 2) >= MEM32(triangles + 0x18)) {
                x0 = t3;
                goto L_1D6B110;
            }
            MEM32((triangles + (MEM32(triangleStartIndex) + 2)) + 0x20) = (MEM32(vertexStartIndex) + 2);
            MEM32(vertexStartIndex) = (MEM32(vertexStartIndex) + 3);
            MEM32(uvStartIndex) = (MEM32(uvStartIndex) + 3);
            MEM32(triangleStartIndex) = (MEM32(triangleStartIndex) + 3);
            return;
            L_1D6B110:
            il2cpp_helper_0xB0EBC8(x0);
            L_1D6B114:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D6B118 Offset: 0x1D6B118
        public static Mesh CreatePlaneMesh()
        {
            if ((*(0x3B09CD3) & 1) != 0) {
                x19 = &slot(typeof(UnityEngine.Mesh));
                goto L_1D6B174;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int[]));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Mesh));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector2[]));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3[]));
            *(0x3B09CD3) = 1;
            x19 = &slot(typeof(UnityEngine.Mesh));
            L_1D6B174:
            local_30 = f0;
            local_38 = f0;
            local_10 = f0;
            local_18 = f0;
            local_8 = 0;
            local_4 = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x19));
            if (x0 == 0) goto L_1D6B2A0;
            UnityEngine.Mesh.ctor(x0);
            il2cpp_helper_0xB0E9F0(typeof(UnityEngine.Vector3[]));
            il2cpp_helper_0xB0E9F0(typeof(UnityEngine.Vector2[]));
            il2cpp_helper_0xB0E9F0(typeof(int[]));
            if (*(0x3B09D95) != 0) {
                x19 = x0;
                x20 = x0;
                x21 = x0;
                x22 = x0;
                goto L_1D6B210;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Matrix4x4));
            *(0x3B09D95) = 1;
            x19 = x0;
            x20 = x0;
            x21 = x0;
            x22 = x0;
            L_1D6B210:
            local_8 = 0;
            local_4 = 0;
            local_10 = MEM64(MEM64(typeof(UnityEngine.Matrix4x4) + 0xB8) + 0x40);
            local_18 = MEM64(MEM64(typeof(UnityEngine.Matrix4x4) + 0xB8) + 0x48);
            local_30 = MEM64(MEM64(typeof(UnityEngine.Matrix4x4) + 0xB8) + 0x60);
            local_38 = MEM64(MEM64(typeof(UnityEngine.Matrix4x4) + 0xB8) + 0x68);
            Pixelfactor.IP.MeshHelper.CreatePlaneMesh((sp + 0x10), x20, x21, x22, (sp + 12), (sp + 8), (sp + 4));
            UnityEngine.Mesh.set_vertices(x19, x20);
            UnityEngine.Mesh.set_uv(x19, x21);
            UnityEngine.Mesh.set_triangles(x19, x22);
            return x19;
            L_1D6B2A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
