using UnityEngine;
using XFootyTactics.Match;

namespace XFootyTactics.Core
{
    /// <summary>
    /// Bootstraps the match and cup controllers when the application launches.
    /// </summary>
    public static class GameBootstrapper
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Initialise()
        {
            if (Object.FindObjectOfType<MatchController>() != null)
            {
                return;
            }

            var root = new GameObject("X-Football Systems");
            Object.DontDestroyOnLoad(root);
            root.AddComponent<MatchController>();
            root.AddComponent<QuickCupController>();

            EnsureCamera();
            EnsureLighting();
        }

        private static void EnsureCamera()
        {
            if (Camera.main != null)
            {
                return;
            }

            var cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            var camera = cameraObject.AddComponent<Camera>();
            camera.orthographic = false;
            camera.transform.position = new Vector3(0f, 14f, -12f);
            camera.transform.rotation = Quaternion.Euler(45f, 0f, 0f);
        }

        private static void EnsureLighting()
        {
            if (Object.FindObjectOfType<Light>() != null)
            {
                return;
            }

            var lightObject = new GameObject("Directional Light");
            var light = lightObject.AddComponent<Light>();
            light.type = LightType.Directional;
            light.color = new Color(1f, 0.95f, 0.85f);
            light.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
        }
    }
}
