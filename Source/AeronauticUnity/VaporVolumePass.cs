using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace VortexVapor
{
    // After aeronautic db04669b: shared volume target and depth-aware upsampling.
    public static class VaporVolumePass
    {
        struct Draw { public Mesh Mesh; public Matrix4x4 Matrix; public Material Material; public bool Full; }
        sealed class Pass
        {
            public Camera Camera;
            public CommandBuffer Commands;
            public Material Composite;
            public Mesh Quad;
            public readonly List<Draw> Draws = new List<Draw>();
            public int Frame = -1;
            public int LastDivisor;
            public int Divisor, Width, Height;
        }
        static readonly Dictionary<Camera, Pass> passes = new Dictionary<Camera, Pass>();
        static readonly int volume = Shader.PropertyToID("_WVVolume");
        static readonly int depthFlipId = Shader.PropertyToID("_VaporDepthFlip"), volumeSizeId = Shader.PropertyToID("_WVVolumeSize"),
                            volumeTextureId = Shader.PropertyToID("_WVVolumeTexture");
        const int MaxFailures = 5;
        static int failures;
        static bool failed, shaderSearched;
        public static bool Enabled = true;
        public static bool ProtectThinRopes = true;
        public static Shader CompositeShader;

        public static bool Submit(Camera camera, Mesh mesh, Matrix4x4 matrix, Material material, bool protectRopes)
        {
            if (!Enabled || failed) return false;
            if (CompositeShader == null && !shaderSearched) { shaderSearched = true; CompositeShader = Shader.Find("WingtipVortex/VaporComposite"); }
            if (CompositeShader == null || !CompositeShader.isSupported) return false;
            Pass pass;
            if (!passes.TryGetValue(camera, out pass))
            {
                pass = new Pass { Camera = camera, Commands = new CommandBuffer { name = "Wing vapor volume pass" },
                    Composite = new Material(CompositeShader) };
                passes.Add(camera, pass);
                camera.AddCommandBuffer(CameraEvent.BeforeImageEffects, pass.Commands);
                if (passes.Count == 1) { Camera.onPreCull += ClearStale; Camera.onPostRender += LogTarget; }
                Debug.Log("[VORTEX] wing vapor: shared adaptive depth-aware volume pass on " + camera.name);
            }
            if (pass.Frame != Time.frameCount) { pass.Draws.Clear(); pass.Frame = Time.frameCount; }
            var entry = new Draw { Mesh = mesh, Matrix = matrix, Material = material, Full = protectRopes };
            int existing = -1;
            for (int i = 0; i < pass.Draws.Count && existing < 0; i++) if (pass.Draws[i].Mesh == mesh) existing = i;
            if (existing >= 0) pass.Draws[existing] = entry; else pass.Draws.Add(entry);
            bool full = false;
            if (ProtectThinRopes) for (int i = 0; i < pass.Draws.Count && !full; i++) full = pass.Draws[i].Full;
            int width = Mathf.Max(1, full ? camera.pixelWidth : (camera.pixelWidth + 1) / 2);
            int height = Mathf.Max(1, full ? camera.pixelHeight : (camera.pixelHeight + 1) / 2);
            pass.Divisor = full ? 1 : 2;
            pass.Width = width;
            pass.Height = height;
            var cb = pass.Commands;
            cb.Clear();
            cb.GetTemporaryRT(volume, width, height, 0, FilterMode.Point,
                SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.ARGBHalf) ? RenderTextureFormat.ARGBHalf : RenderTextureFormat.ARGB32);
            cb.SetRenderTarget(volume);
            cb.ClearRenderTarget(false, true, Color.clear);
            Matrix4x4 projection = GL.GetGPUProjectionMatrix(camera.projectionMatrix, true);
            cb.SetViewProjectionMatrices(camera.worldToCameraMatrix, projection);
            cb.SetInvertCulling(projection.m11 * camera.projectionMatrix.m11 < 0);
            cb.SetGlobalFloat(depthFlipId, SystemInfo.graphicsUVStartsAtTop ? 1 : 0);
            foreach (Draw draw in pass.Draws) cb.DrawMesh(draw.Mesh, draw.Matrix, draw.Material, 0, 0);
            cb.SetInvertCulling(false);
            cb.SetGlobalFloat(depthFlipId, 0);
            cb.SetGlobalVector(volumeSizeId, new Vector4(width, height, 1f / width, 1f / height));
            cb.SetGlobalTexture(volumeTextureId, volume);
            Cover(pass, camera);
            cb.SetRenderTarget(BuiltinRenderTextureType.CameraTarget, RenderBufferLoadAction.Load, RenderBufferStoreAction.Store);
            cb.DrawMesh(pass.Quad, Matrix4x4.identity, pass.Composite, 0, 0);
            cb.ReleaseTemporaryRT(volume);
            return true;
        }

        static readonly Vector3[] quadVertices = new Vector3[4];
        static readonly Vector2[] quadUV = new Vector2[4];
        const float CoverMarginPixels = 8f;

        // The composite covers only the screen rectangle the boxes project into; the whole screen when one reaches behind the camera.
        static void Cover(Pass pass, Camera camera)
        {
            float left = 1, right = -1, bottom = 1, top = -1;
            bool whole = false;
            Matrix4x4 view = camera.projectionMatrix * camera.worldToCameraMatrix;
            for (int i = 0; i < pass.Draws.Count && !whole; i++)
            {
                Bounds b = pass.Draws[i].Mesh.bounds;
                Matrix4x4 project = view * pass.Draws[i].Matrix;
                for (int corner = 0; corner < 8 && !whole; corner++)
                {
                    Vector3 p = b.center + Vector3.Scale(b.extents, new Vector3((corner & 1) != 0 ? 1 : -1, (corner & 2) != 0 ? 1 : -1, (corner & 4) != 0 ? 1 : -1));
                    Vector4 clip = project * new Vector4(p.x, p.y, p.z, 1);
                    if (clip.w <= 1e-4f) { whole = true; break; }
                    float x = clip.x / clip.w, y = clip.y / clip.w;
                    left = Mathf.Min(left, x); right = Mathf.Max(right, x);
                    bottom = Mathf.Min(bottom, y); top = Mathf.Max(top, y);
                }
            }
            float mx = 2 * CoverMarginPixels / Mathf.Max(camera.pixelWidth, 1), my = 2 * CoverMarginPixels / Mathf.Max(camera.pixelHeight, 1);
            if (whole) { left = bottom = -1; right = top = 1; }
            else
            {
                // Mirrored top to bottom as well: the camera target can be either way up.
                float low = Mathf.Min(bottom, -top), high = Mathf.Max(top, -bottom);
                bottom = low; top = high;
                left = Mathf.Clamp(left - mx, -1, 1); right = Mathf.Clamp(right + mx, -1, 1);
                bottom = Mathf.Clamp(bottom - my, -1, 1); top = Mathf.Clamp(top + my, -1, 1);
            }
            bool fresh = pass.Quad == null;
            if (fresh)
            {
                pass.Quad = new Mesh { name = "Vapor composite quad" };
                pass.Quad.MarkDynamic();
            }
            quadVertices[0] = new Vector3(left, bottom, 0); quadVertices[1] = new Vector3(right, bottom, 0);
            quadVertices[2] = new Vector3(left, top, 0); quadVertices[3] = new Vector3(right, top, 0);
            for (int k = 0; k < 4; k++) quadUV[k] = new Vector2(quadVertices[k].x * 0.5f + 0.5f, quadVertices[k].y * 0.5f + 0.5f);
            pass.Quad.vertices = quadVertices;
            pass.Quad.uv = quadUV;
            if (fresh) pass.Quad.triangles = new[] { 0, 2, 1, 2, 3, 1 };
        }

        static void ClearStale(Camera camera)
        {
            try
            {
                Pass pass;
                if (passes.TryGetValue(camera, out pass) && pass.Frame != Time.frameCount) { pass.Commands.Clear(); pass.Draws.Clear(); }
            }
            catch (System.Exception e) { Fail(e); }
        }

        // Camera callbacks: after repeated errors the pass is removed and the vapor draws without it.
        static void Fail(System.Exception e)
        {
            failures++;
            Debug.Log("[VORTEX] wing vapor: error in the volume pass (" + failures + "/" + MaxFailures + "): " + e);
            if (failures < MaxFailures) return;
            failed = true;
            try { Teardown(); } catch { }
            Debug.Log("[VORTEX] wing vapor: too many errors, volume pass switched off for this flight");
        }

        static void LogTarget(Camera camera)
        {
            try
            {
                Pass pass;
                if (!passes.TryGetValue(camera, out pass) || pass.Frame != Time.frameCount || pass.LastDivisor == pass.Divisor) return;
                pass.LastDivisor = pass.Divisor;
                Debug.Log("[VORTEX] wing vapor: volume target " + pass.Width + "x" + pass.Height + (pass.Divisor == 1 ? " (thin-rope protection)" : " (half resolution)"));
            }
            catch (System.Exception e) { Fail(e); }
        }

        public static void Release()
        {
            Teardown();
            failures = 0;
            failed = false;
            shaderSearched = false;
        }

        static void Teardown()
        {
            Camera.onPreCull -= ClearStale;
            Camera.onPostRender -= LogTarget;
            foreach (Pass pass in passes.Values)
            {
                if (pass.Camera != null) pass.Camera.RemoveCommandBuffer(CameraEvent.BeforeImageEffects, pass.Commands);
                pass.Commands.Release();
                if (Application.isPlaying) Object.Destroy(pass.Composite); else Object.DestroyImmediate(pass.Composite);
                if (pass.Quad != null) { if (Application.isPlaying) Object.Destroy(pass.Quad); else Object.DestroyImmediate(pass.Quad); }
            }
            passes.Clear();
        }
    }
}
