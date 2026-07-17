using UnityEngine;
using UnityEditor;
using System.IO;
using UnityEngine.SceneManagement;

namespace PixoinsTools
{
    public class PrefabScreenshotTool : EditorWindow
    {
        private const string ScreenshotFolder = "Assets/Editor/Screenshots~";

        [MenuItem("Pixoins Tools/Prefab Screenshot Tool")]
        public static void ShowWindow()
        {
            GetWindow<PrefabScreenshotTool>("Prefab Screenshot Tool");
        }

        private void OnGUI()
        {
            GUILayout.Label("Capture Prefab Screenshot (Transparent)", EditorStyles.boldLabel);

            if (GUILayout.Button("📸 Capture Screenshot"))
            {
                CaptureScreenshot();
            }

            if (GUILayout.Button("📂 Open Screenshot Folder"))
            {
                EditorUtility.RevealInFinder(Path.GetFullPath(ScreenshotFolder));
            }
        }

        private void CaptureScreenshot()
        {
            var prefabStage = UnityEditor.SceneManagement.PrefabStageUtility.GetCurrentPrefabStage();
            if (prefabStage == null)
            {
                EditorUtility.DisplayDialog("Not in Prefab Mode", "Please enter Prefab Mode to use this tool.", "OK");
                return;
            }

            if (Selection.activeGameObject == null)
            {
                EditorUtility.DisplayDialog("No Selection", "Please select a GameObject inside the Prefab.", "OK");
                return;
            }

            var sceneView = SceneView.lastActiveSceneView;
            if (sceneView == null)
            {
                Debug.LogError("No active SceneView found.");
                return;
            }

            var cam = sceneView.camera;

            const int width = 1024;
            const int height = 1024;

            var rt = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32);
            var tex = new Texture2D(width, height, TextureFormat.ARGB32, false);

            var currentRT = RenderTexture.active;
            var originalFlags = cam.clearFlags;
            var originalBG = cam.backgroundColor;
            
            var scene = prefabStage.scene;
            var tempLightGO = new GameObject("TempScreenshotLight");
            var light = tempLightGO.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.2f;
            light.color = Color.white;
            tempLightGO.transform.rotation = Quaternion.Euler(50, -30, 0);
            SceneManager.MoveGameObjectToScene(tempLightGO, scene);
            
            // Force transparent background
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0, 0, 0, 0);

            RenderTexture.active = rt;
            cam.targetTexture = rt;
            cam.Render();

            tex.ReadPixels(new Rect(0, 0, width, height), 0, 0);
            tex.Apply();

            // Restore settings
            cam.targetTexture = null;
            RenderTexture.active = currentRT;
            cam.clearFlags = originalFlags;
            cam.backgroundColor = originalBG;

            Object.DestroyImmediate(rt);
            Object.DestroyImmediate(tempLightGO);

            if (!Directory.Exists(ScreenshotFolder))
                Directory.CreateDirectory(ScreenshotFolder);

            var prefabName = Selection.activeGameObject.name;
            var filePath = Path.Combine(ScreenshotFolder,
                $"{prefabName}_{System.DateTime.Now:yyyy-MM-dd_HH-mm-ss}.png");

            File.WriteAllBytes(filePath, tex.EncodeToPNG());
            AssetDatabase.Refresh();

            Debug.Log($"Screenshot saved to: {filePath}");
        }
    }
}