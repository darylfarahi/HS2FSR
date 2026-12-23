using System.IO;
using BepInEx;
using BepInEx.Configuration;
using UnityEngine;

namespace AiShoujoFSR
{
    public enum Quality { Off, UltraQuality, Quality, Balanced, Performance }

    [BepInPlugin("local.hs2.fsr", "HS2 FSR", "0.1.0")]
    public class Plugin : BaseUnityPlugin
    {
        internal static ConfigEntry<Quality> Mode;
        internal static ConfigEntry<float> Sharpness;
        internal static Material Fsr;
        Presenter presenter;

        void Awake()
        {
            Mode = Config.Bind("FSR", "Mode", Quality.Quality, "Resolusi render 3D");
            Sharpness = Config.Bind("FSR", "Sharpness", 0.8f, new ConfigDescription(
                "Ketajaman", new AcceptableValueRange<float>(0f, 1f)));

            var path = Path.Combine(Path.GetDirectoryName(Info.Location), "fsr1.unity3d");
            var bundle = File.Exists(path) ? AssetBundle.LoadFromFile(path) : null;
            var shader = bundle != null ? bundle.LoadAsset<Shader>("Assets/AiShoujoFSR1.shader") : null;
            if (bundle != null) bundle.Unload(false);
            if (shader == null || !shader.isSupported)
            {
                Logger.LogWarning("fsr1.unity3d tidak ada/tidak cocok: memakai upscale bilinear (BUKAN FSR).");
                return;
            }
            Fsr = new Material(shader) { hideFlags = HideFlags.HideAndDontSave };
            Logger.LogInfo("FSR 1.0 aktif.");
        }

        void Update()
        {
            var cam = Camera.main;
            if (presenter != null && presenter.Source != null && presenter.Source.cam == cam) return;
            if (presenter != null) Destroy(presenter.gameObject);
            if (cam == null) return;

            var go = new GameObject("FSR Presenter");
            DontDestroyOnLoad(go);
            var output = go.AddComponent<Camera>();
            output.cullingMask = 0;
            output.clearFlags = CameraClearFlags.Nothing;
            output.allowHDR = false;
            output.allowMSAA = false;
            presenter = go.AddComponent<Presenter>();
            presenter.Source = cam.GetComponent<LowRes>() ?? cam.gameObject.AddComponent<LowRes>();
            output.depth = cam.depth + 0.5f;
        }
    }

    // Menempel di kamera utama: render ke texture kecil.
    class LowRes : MonoBehaviour
    {
        internal Camera cam;
        internal RenderTexture target;
        internal bool Active;

        void Awake() { cam = GetComponent<Camera>(); }

        void OnPreCull()
        {
            Active = false;
            // Jangan ganggu screenshot atau render lain yang sudah punya target.
            if (Plugin.Mode.Value == Quality.Off || cam.targetTexture != null) return;

            float[] scale = { 1f, 1.3f, 1.5f, 1.7f, 2f };
            float s = scale[(int)Plugin.Mode.Value];
            int w = Mathf.RoundToInt(Screen.width / s), h = Mathf.RoundToInt(Screen.height / s);
            if (target == null || target.width != w || target.height != h)
            {
                Release();
                target = new RenderTexture(w, h, 24, RenderTextureFormat.ARGB32);
                target.filterMode = FilterMode.Bilinear;
                target.wrapMode = TextureWrapMode.Clamp;
            }
            cam.targetTexture = target;
            Active = true;
        }

        internal void Restore()
        {
            if (cam != null && target != null && cam.targetTexture == target) cam.targetTexture = null;
        }

        void Release()
        {
            Restore();
            if (target != null) { target.Release(); Destroy(target); target = null; }
        }

        void OnDestroy() { Release(); }
    }

    // Kamera kosong yang jalan setelah kamera utama: upscale ke layar.
    class Presenter : MonoBehaviour
    {
        internal LowRes Source;

        // Dikembalikan sebelum frame berikutnya supaya raycast/klik memakai ukuran layar.
        void OnPreCull() { if (Source != null) Source.Restore(); }

        void OnRenderImage(RenderTexture src, RenderTexture dst)
        {
            if (Source == null || !Source.Active || Source.target == null)
            {
                Graphics.Blit(src, dst);
                return;
            }

            var m = Plugin.Fsr;
            var input = Source.target;
            if (m == null) { Graphics.Blit(input, dst); return; }
            var gamma = Temp(input.width, input.height);
            var upscaled = Temp(Screen.width, Screen.height);
            m.SetFloat("_Linear", QualitySettings.activeColorSpace == ColorSpace.Linear ? 1f : 0f);
            m.SetFloat("_Sharpness", (1f - Plugin.Sharpness.Value) * 2f);
            m.SetVector("_OutputSize", new Vector4(Screen.width, Screen.height));
            Graphics.Blit(input, gamma, m, 0);
            Graphics.Blit(gamma, upscaled, m, 1);
            Graphics.Blit(upscaled, dst, m, 2);
            RenderTexture.ReleaseTemporary(gamma);
            RenderTexture.ReleaseTemporary(upscaled);
        }

        static RenderTexture Temp(int w, int h)
        {
            var rt = RenderTexture.GetTemporary(w, h, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear);
            rt.wrapMode = TextureWrapMode.Clamp;
            return rt;
        }

        void OnDestroy() { if (Source != null) { Source.Restore(); Destroy(Source); } }
    }
}
