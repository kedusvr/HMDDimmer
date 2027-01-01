using UnityEngine;
using UnityEngine.Rendering;

namespace HMDDimmer
{
    /// <summary>
    /// HMDに描画するメインカメラの最後に、頭を囲む立方体を「乗算」で重ねて暗くする。
    /// CommandBufferはメインカメラにだけ付くので、Camera2などの別カメラには影響しない。
    /// </summary>
    internal class Dimmer
    {
        private const CameraEvent Event = CameraEvent.AfterEverything;
        private CommandBuffer buffer;
        private Material material;
        private Mesh cube;
        private Camera attached;

        public void Enable()
        {
            buffer = new CommandBuffer { name = "HMDDimmer" };
            Camera.onPreRender += OnPreRender;
        }

        public void Disable()
        {
            Camera.onPreRender -= OnPreRender;
            Detach();
        }

        private void Detach()
        {
            if (attached != null) attached.RemoveCommandBuffer(Event, buffer);
            attached = null;
        }

        private void OnPreRender(Camera cam)
        {
            if (cam != Camera.main || !cam.stereoEnabled) return;

            var config = PluginConfig.Instance;
            int percent = Mathf.Clamp(config.Brightness, 10, 100);
            if (!config.Enabled || percent >= 100)
            {
                Detach();
                return;
            }

            if (!Prepare()) return;

            if (attached != cam)
            {
                Detach();
                cam.AddCommandBuffer(Event, buffer);
                attached = cam;
            }

            float b = percent / 100f;
            material.SetColor("_Color", new Color(b, b, b, 1f));
            buffer.Clear();
            buffer.DrawMesh(cube, Matrix4x4.TRS(cam.transform.position, Quaternion.identity, Vector3.one * 4f), material, 0, 0);
        }

        private bool Prepare()
        {
            if (material == null)
            {
                var shader = Shader.Find("Hidden/Internal-Colored");
                if (shader == null)
                {
                    Plugin.Log.Error("Shader not found: Hidden/Internal-Colored");
                    Camera.onPreRender -= OnPreRender;
                    return false;
                }
                material = new Material(shader) { hideFlags = HideFlags.HideAndDontSave };
                material.SetInt("_SrcBlend", (int)BlendMode.Zero);
                material.SetInt("_DstBlend", (int)BlendMode.SrcColor);
                material.SetInt("_Cull", (int)CullMode.Off);
                material.SetInt("_ZWrite", 0);
                material.SetInt("_ZTest", (int)CompareFunction.Always);
            }
            if (cube == null) cube = CreateCube();
            return true;
        }

        private static Mesh CreateCube()
        {
            var v = new Vector3[8];
            var c = new Color[8];
            for (int i = 0; i < 8; i++)
            {
                v[i] = new Vector3((i & 1) - 0.5f, ((i >> 1) & 1) - 0.5f, ((i >> 2) & 1) - 0.5f);
                c[i] = Color.white;
            }
            return new Mesh
            {
                hideFlags = HideFlags.HideAndDontSave,
                vertices = v,
                colors = c,
                triangles = new[]
                {
                    0,2,1, 1,2,3,  4,5,6, 5,7,6,
                    0,1,4, 1,5,4,  2,6,3, 3,6,7,
                    0,4,2, 2,4,6,  1,3,5, 3,7,5
                }
            };
        }
    }
}
