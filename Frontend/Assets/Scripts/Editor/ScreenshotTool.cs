using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace ThreeDEducation.EditorTools
{
    /// <summary>Рендерит вид с Main Camera в PNG-файл — способ "увидеть" сцену без открытия GUI Editor.</summary>
    public static class ScreenshotTool
    {
        [MenuItem("3D Education/Capture Main Scene Screenshot")]
        public static void CaptureMainScene()
        {
            EditorSceneManager.OpenScene("Assets/Scenes/MainScene/MainScene.unity");

            var camera = Camera.main;
            if (camera == null)
            {
                Debug.LogError("ScreenshotTool: Main Camera не найдена на сцене");
                return;
            }

            // ScreenSpaceOverlay Canvas не попадает в camera.Render() — временно переключаем
            // на ScreenSpaceCamera только для снимка, сцену не сохраняем.
            var canvas = Object.FindFirstObjectByType<Canvas>();
            if (canvas != null && canvas.renderMode == RenderMode.ScreenSpaceOverlay)
            {
                canvas.renderMode = RenderMode.ScreenSpaceCamera;
                canvas.worldCamera = camera;
                canvas.planeDistance = 1f;
            }

            const int width = 1280;
            const int height = 720;

            var renderTexture = new RenderTexture(width, height, 24);
            camera.targetTexture = renderTexture;

            var screenshot = new Texture2D(width, height, TextureFormat.RGB24, false);
            camera.Render();

            RenderTexture.active = renderTexture;
            screenshot.ReadPixels(new Rect(0, 0, width, height), 0, 0);
            screenshot.Apply();

            camera.targetTexture = null;
            RenderTexture.active = null;
            Object.DestroyImmediate(renderTexture);

            var bytes = screenshot.EncodeToPNG();
            const string outputPath = "Screenshots/main_scene_capture.png";
            Directory.CreateDirectory("Screenshots");
            File.WriteAllBytes(outputPath, bytes);

            Debug.Log($"ScreenshotTool: сохранено в {Path.GetFullPath(outputPath)}");
        }
    }
}
