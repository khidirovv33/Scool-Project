using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using ThreeDEducation.CameraControl;
using ThreeDEducation.Core;
using ThreeDEducation.Earth;
using ThreeDEducation.Geography;
using ThreeDEducation.UI;

namespace ThreeDEducation.EditorTools
{
    /// <summary>
    /// Программная сборка MainScene: Земля, камера, свет, страны-маркеры, Search/Information панели, Bootstrap.
    /// Строится через код (не руками в редакторе), чтобы результат был воспроизводим и проверяем без GUI.
    /// </summary>
    public static class SceneBuilder
    {
        private class CountrySeed
        {
            public int Id;
            public string Name;
            public double Latitude;
            public double Longitude;

            public CountrySeed(int id, string name, double latitude, double longitude)
            {
                Id = id;
                Name = name;
                Latitude = latitude;
                Longitude = longitude;
            }
        }

        // Соответствует порядку сидирования в DbInitializer.cs (Backend) на свежей БД.
        private static readonly CountrySeed[] Countries =
        {
            new CountrySeed(1, "Tajikistan", 38.861, 71.276),
            new CountrySeed(2, "Uzbekistan", 41.377, 64.585),
            new CountrySeed(3, "Kazakhstan", 48.0196, 66.9237),
            new CountrySeed(4, "Kyrgyzstan", 41.20438, 74.766098),
            new CountrySeed(5, "Afghanistan", 33.93911, 67.709953),
            new CountrySeed(6, "China", 35.86166, 104.195397)
        };

        private const float EarthRadius = 1f;

        [MenuItem("3D Education/Build Main Scene")]
        public static void BuildMainScene()
        {
            EnsureTmpEssentialResources();

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var earth = BuildEarth();
            BuildSunLight();
            var cameraController = BuildCamera(earth.transform);
            BuildCountryMarkers(earth.transform);

            var canvas = BuildCanvas();
            var informationPanel = BuildInformationPanel(canvas.transform, cameraController);
            var searchPanel = BuildSearchPanel(canvas.transform, cameraController, informationPanel);
            var loginPanel = BuildLoginPanel(canvas.transform);

            BuildEventSystem();
            BuildGameManager(informationPanel, searchPanel, loginPanel);

            System.IO.Directory.CreateDirectory("Assets/Scenes/MainScene");
            EditorSceneManager.SaveScene(scene, "Assets/Scenes/MainScene/MainScene.unity");
            AssetDatabase.SaveAssets();

            Debug.Log("SceneBuilder: MainScene собрана и сохранена в Assets/Scenes/MainScene/MainScene.unity");
        }

        private static void EnsureTmpEssentialResources()
        {
            if (TMP_Settings.instance == null)
            {
                EditorApplication.ExecuteMenuItem("Window/TextMeshPro/Import TMP Essential Resources");
            }
        }

        private static GameObject BuildEarth()
        {
            var earth = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            earth.name = "Earth";
            earth.transform.position = Vector3.zero;
            earth.transform.localScale = Vector3.one * (EarthRadius * 2f);

            System.IO.Directory.CreateDirectory("Assets/Materials");
            var material = new Material(Shader.Find("Standard"))
            {
                color = new Color(0.16f, 0.35f, 0.55f)
            };
            AssetDatabase.CreateAsset(material, "Assets/Materials/EarthMaterial.mat");
            earth.GetComponent<Renderer>().sharedMaterial = material;

            return earth;
        }

        private static void BuildSunLight()
        {
            var lightGo = new GameObject("Sun Light");
            var light = lightGo.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.2f;
            lightGo.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

            var dayNight = lightGo.AddComponent<DayNightController>();
            AssignSerializedField(dayNight, "sunLight", light);
        }

        private static CameraController BuildCamera(Transform earthTransform)
        {
            var cameraGo = new GameObject("Main Camera");
            cameraGo.tag = "MainCamera";
            var cameraComponent = cameraGo.AddComponent<Camera>();
            cameraComponent.clearFlags = CameraClearFlags.SolidColor;
            cameraComponent.backgroundColor = new Color(0.01f, 0.01f, 0.03f); // космос: почти чёрный, не дефолтный дневной skybox
            cameraGo.AddComponent<AudioListener>();
            cameraGo.transform.position = new Vector3(0f, 0f, -8f);

            var controller = cameraGo.AddComponent<CameraController>();
            AssignSerializedField(controller, "earthCenter", earthTransform);

            return controller;
        }

        private static void BuildCountryMarkers(Transform earthTransform)
        {
            var markersRoot = new GameObject("Country Markers");
            markersRoot.transform.SetParent(earthTransform, false);

            foreach (var country in Countries)
            {
                var marker = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                marker.name = $"Country_{country.Name}";
                marker.transform.SetParent(markersRoot.transform, true);
                marker.transform.localScale = Vector3.one * 0.04f;
                marker.transform.position = CoordinateUtility.LatLonToPosition(
                    country.Latitude, country.Longitude, earthTransform.position, EarthRadius * 1.02f);

                var markerComponent = marker.AddComponent<GeoObjectMarker>();
                markerComponent.Initialize(country.Id, "Country");
            }
        }

        private static Canvas BuildCanvas()
        {
            var canvasGo = new GameObject("Canvas");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);

            canvasGo.AddComponent<GraphicRaycaster>();

            return canvas;
        }

        private static void BuildEventSystem()
        {
            var eventSystemGo = new GameObject("EventSystem");
            eventSystemGo.AddComponent<EventSystem>();
            eventSystemGo.AddComponent<StandaloneInputModule>();
        }

        private static InformationPanelController BuildInformationPanel(Transform canvasTransform, CameraController cameraController)
        {
            var panelGo = CreateUIRect("InformationPanel", canvasTransform, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-320f, -20f), new Vector2(300f, 260f));
            var background = panelGo.AddComponent<Image>();
            background.color = new Color(0.08f, 0.08f, 0.1f, 0.85f);

            var nameText = CreateText(panelGo.transform, "NameText", new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -36f), new Vector2(0f, 36f), 22, TextAlignmentOptions.TopLeft);
            var statsText = CreateText(panelGo.transform, "StatsText", new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -110f), new Vector2(0f, 70f), 14, TextAlignmentOptions.TopLeft);
            var descriptionText = CreateText(panelGo.transform, "DescriptionText", new Vector2(0f, 0f), new Vector2(1f, 1f), new Vector2(0f, 30f), new Vector2(0f, 80f), 12, TextAlignmentOptions.TopLeft);

            var closeButtonGo = CreateButton(panelGo.transform, "CloseButton", "X", new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-16f, -16f), new Vector2(24f, 24f));

            var controller = panelGo.AddComponent<InformationPanelController>();
            AssignSerializedField(controller, "panelRoot", panelGo);
            AssignSerializedField(controller, "nameText", nameText);
            AssignSerializedField(controller, "statsText", statsText);
            AssignSerializedField(controller, "descriptionText", descriptionText);
            AssignSerializedField(controller, "cameraController", cameraController);

            closeButtonGo.GetComponent<Button>().onClick.AddListener(controller.Close);

            panelGo.SetActive(false);

            return controller;
        }

        private static SearchPanelController BuildSearchPanel(Transform canvasTransform, CameraController cameraController, InformationPanelController informationPanel)
        {
            var panelGo = CreateUIRect("SearchPanel", canvasTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(20f, -20f), new Vector2(320f, 44f));

            var inputGo = new GameObject("SearchInput", typeof(RectTransform));
            inputGo.transform.SetParent(panelGo.transform, false);
            StretchRect(inputGo.GetComponent<RectTransform>());
            var inputBackground = inputGo.AddComponent<Image>();
            inputBackground.color = new Color(0.1f, 0.1f, 0.12f, 0.9f);

            var textArea = new GameObject("Text Area", typeof(RectTransform));
            textArea.transform.SetParent(inputGo.transform, false);
            StretchRect(textArea.GetComponent<RectTransform>(), 8);

            var placeholder = CreateText(textArea.transform, "Placeholder", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, 14, TextAlignmentOptions.MidlineLeft);
            placeholder.text = "Найти объект...";
            placeholder.color = new Color(1f, 1f, 1f, 0.5f);
            placeholder.fontStyle = FontStyles.Italic;

            var inputText = CreateText(textArea.transform, "Text", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, 14, TextAlignmentOptions.MidlineLeft);

            var inputField = inputGo.AddComponent<TMP_InputField>();
            inputField.textViewport = textArea.GetComponent<RectTransform>();
            inputField.textComponent = inputText;
            inputField.placeholder = placeholder;

            var resultsContainerGo = new GameObject("Results", typeof(RectTransform));
            resultsContainerGo.transform.SetParent(panelGo.transform, false);
            var resultsRect = resultsContainerGo.GetComponent<RectTransform>();
            resultsRect.anchorMin = new Vector2(0f, 0f);
            resultsRect.anchorMax = new Vector2(1f, 0f);
            resultsRect.pivot = new Vector2(0.5f, 1f);
            resultsRect.anchoredPosition = new Vector2(0f, -4f);
            resultsRect.sizeDelta = new Vector2(0f, 200f);
            var layoutGroup = resultsContainerGo.AddComponent<VerticalLayoutGroup>();
            layoutGroup.childForceExpandHeight = false;
            layoutGroup.spacing = 2f;

            var resultItemPrefab = BuildSearchResultItemPrefab();

            var controller = panelGo.AddComponent<SearchPanelController>();
            AssignSerializedField(controller, "searchInput", inputField);
            AssignSerializedField(controller, "resultsContainer", resultsContainerGo.transform);
            AssignSerializedField(controller, "resultItemPrefab", resultItemPrefab);
            AssignSerializedField(controller, "cameraController", cameraController);
            AssignSerializedField(controller, "informationPanel", informationPanel);

            return controller;
        }

        private static LoginPanelController BuildLoginPanel(Transform canvasTransform)
        {
            var rootGo = CreateUIRect("LoginRoot", canvasTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -20f), new Vector2(260f, 160f));

            // -- форма входа --
            var formGo = CreateUIRect("LoginForm", rootGo.transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            StretchRect(formGo.GetComponent<RectTransform>());
            var formBackground = formGo.AddComponent<Image>();
            formBackground.color = new Color(0.08f, 0.08f, 0.1f, 0.9f);

            var emailInput = CreateInputField(formGo.transform, "EmailInput", new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -10f), new Vector2(-16f, 30f), "Email");
            var passwordInput = CreateInputField(formGo.transform, "PasswordInput", new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -46f), new Vector2(-16f, 30f), "Пароль");
            passwordInput.contentType = TMP_InputField.ContentType.Password;

            var errorText = CreateText(formGo.transform, "ErrorText", new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(8f, -82f), new Vector2(-16f, 20f), 11, TextAlignmentOptions.TopLeft);
            errorText.color = new Color(1f, 0.4f, 0.4f);

            var loginButtonGo = CreateButton(formGo.transform, "LoginButton", "Войти", new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(8f, 10f), new Vector2(-16f, 30f));

            // -- состояние "вошли" --
            var loggedInGo = CreateUIRect("LoggedInPanel", rootGo.transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            StretchRect(loggedInGo.GetComponent<RectTransform>());
            var loggedInBackground = loggedInGo.AddComponent<Image>();
            loggedInBackground.color = new Color(0.08f, 0.08f, 0.1f, 0.9f);

            var loggedInLabel = CreateText(loggedInGo.transform, "LoggedInLabel", new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(8f, -10f), new Vector2(-16f, 24f), 13, TextAlignmentOptions.TopLeft);
            var logoutButtonGo = CreateButton(loggedInGo.transform, "LogoutButton", "Выйти", new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(8f, 10f), new Vector2(-16f, 30f));

            loggedInGo.SetActive(false);

            var controller = rootGo.AddComponent<LoginPanelController>();
            AssignSerializedField(controller, "panelRoot", formGo);
            AssignSerializedField(controller, "emailInput", emailInput);
            AssignSerializedField(controller, "passwordInput", passwordInput);
            AssignSerializedField(controller, "errorText", errorText);
            AssignSerializedField(controller, "loginButton", loginButtonGo.GetComponent<Button>());
            AssignSerializedField(controller, "loggedInRoot", loggedInGo);
            AssignSerializedField(controller, "loggedInLabel", loggedInLabel);
            AssignSerializedField(controller, "logoutButton", logoutButtonGo.GetComponent<Button>());

            return controller;
        }

        private static TMP_InputField CreateInputField(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPosition, Vector2 sizeDelta, string placeholderText)
        {
            var go = CreateUIRect(name, parent, anchorMin, anchorMax, anchoredPosition, sizeDelta);
            var background = go.AddComponent<Image>();
            background.color = new Color(1f, 1f, 1f, 0.08f);

            var textArea = new GameObject("Text Area", typeof(RectTransform));
            textArea.transform.SetParent(go.transform, false);
            StretchRect(textArea.GetComponent<RectTransform>(), 6);

            var placeholder = CreateText(textArea.transform, "Placeholder", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, 12, TextAlignmentOptions.MidlineLeft);
            placeholder.text = placeholderText;
            placeholder.color = new Color(1f, 1f, 1f, 0.5f);
            placeholder.fontStyle = FontStyles.Italic;

            var text = CreateText(textArea.transform, "Text", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, 12, TextAlignmentOptions.MidlineLeft);

            var inputField = go.AddComponent<TMP_InputField>();
            inputField.textViewport = textArea.GetComponent<RectTransform>();
            inputField.textComponent = text;
            inputField.placeholder = placeholder;

            return inputField;
        }

        private static SearchResultItem BuildSearchResultItemPrefab()
        {
            var itemGo = new GameObject("SearchResultItem", typeof(RectTransform));
            var rect = itemGo.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(0f, 28f);

            var background = itemGo.AddComponent<Image>();
            background.color = new Color(0.15f, 0.15f, 0.18f, 0.9f);
            var button = itemGo.AddComponent<Button>();

            var nameText = CreateText(itemGo.transform, "NameText", new Vector2(0f, 0f), new Vector2(0.7f, 1f), Vector2.zero, Vector2.zero, 13, TextAlignmentOptions.MidlineLeft);
            var typeText = CreateText(itemGo.transform, "TypeText", new Vector2(0.7f, 0f), new Vector2(1f, 1f), Vector2.zero, Vector2.zero, 11, TextAlignmentOptions.MidlineRight);
            typeText.color = new Color(1f, 1f, 1f, 0.6f);

            var item = itemGo.AddComponent<SearchResultItem>();
            AssignSerializedField(item, "nameText", nameText);
            AssignSerializedField(item, "typeText", typeText);
            AssignSerializedField(item, "button", button);

            System.IO.Directory.CreateDirectory("Assets/Prefabs");
            var prefab = PrefabUtility.SaveAsPrefabAsset(itemGo, "Assets/Prefabs/SearchResultItem.prefab");
            Object.DestroyImmediate(itemGo);

            return prefab.GetComponent<SearchResultItem>();
        }

        private static void BuildGameManager(InformationPanelController informationPanel, SearchPanelController searchPanel, LoginPanelController loginPanel)
        {
            var gameManagerGo = new GameObject("GameManager");
            var objectSelector = gameManagerGo.AddComponent<ObjectSelector>();
            var bootstrap = gameManagerGo.AddComponent<Bootstrap>();

            AssignSerializedField(bootstrap, "objectSelector", objectSelector);
            AssignSerializedField(bootstrap, "informationPanel", informationPanel);
            AssignSerializedField(bootstrap, "searchPanel", searchPanel);
            AssignSerializedField(bootstrap, "loginPanel", loginPanel);
        }

        // ---------- UI helpers ----------

        private static GameObject CreateUIRect(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPosition, Vector2 sizeDelta)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rect = go.GetComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = new Vector2(anchorMax.x, anchorMax.y);
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = sizeDelta;
            return go;
        }

        private static void StretchRect(RectTransform rect, float margin = 0f)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = new Vector2(margin, margin);
            rect.offsetMax = new Vector2(-margin, -margin);
        }

        private static TMP_Text CreateText(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPosition, Vector2 sizeDelta, float fontSize, TextAlignmentOptions alignment)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rect = go.GetComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = sizeDelta;

            var text = go.AddComponent<TextMeshProUGUI>();
            text.fontSize = fontSize;
            text.alignment = alignment;
            text.color = Color.white;
            text.text = string.Empty;

            return text;
        }

        private static GameObject CreateButton(Transform parent, string name, string label, Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPosition, Vector2 sizeDelta)
        {
            var go = CreateUIRect(name, parent, anchorMin, anchorMax, anchoredPosition, sizeDelta);
            var image = go.AddComponent<Image>();
            image.color = new Color(1f, 1f, 1f, 0.15f);
            go.AddComponent<Button>();

            var text = CreateText(go.transform, "Label", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, 14, TextAlignmentOptions.Center);
            text.text = label;

            return go;
        }

        /// <summary>Устанавливает значение приватного [SerializeField] через SerializedObject (стандартный способ для editor-скриптов).</summary>
        private static void AssignSerializedField(Object target, string fieldName, Object value)
        {
            var serializedObject = new SerializedObject(target);
            var property = serializedObject.FindProperty(fieldName);
            if (property == null)
            {
                Debug.LogError($"SceneBuilder: поле '{fieldName}' не найдено на {target.GetType().Name}");
                return;
            }

            property.objectReferenceValue = value;
            serializedObject.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
