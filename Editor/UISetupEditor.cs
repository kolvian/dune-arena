using UnityEngine;
using UnityEngine.UI;
using UnityEditor;

namespace DuneArena.Editor
{
    /// <summary>
    /// Editor script to auto-generate the game UI with proper styling.
    /// </summary>
    public class UISetupEditor : MonoBehaviour
    {
        private const int SpiceTextFontSize = 24;
        private const int PowerTextFontSize = 24;
        private const int GameModeFontSize = 28;
        private const int InstructionsFontSize = 18;
        private const int ButtonFontSize = 14;

        private static readonly Color SpiceColor = new Color(1f, 0.55f, 0f);
        private static readonly Color PowerColor = new Color(1f, 0.84f, 0f);
        private static readonly Color PanelBackgroundColor = new Color(0f, 0f, 0f, 0.7f);
        private static readonly Color ButtonNormalColor = new Color(0.4f, 0.26f, 0.13f);
        private static readonly Color ButtonTextColor = Color.white;

        [MenuItem("Dune Arena/Setup Game UI")]
        public static void SetupGameUI()
        {
            CleanupExistingUI();

            Canvas canvas = CreateCanvas();
            GameObject canvasObject = canvas.gameObject;

            CreateResourcePanel(canvasObject);
            CreateHUDElements(canvasObject);
            CreateBuildMenuPanel(canvasObject);

            Debug.Log("Dune Arena UI setup complete!");
        }

        private static void CleanupExistingUI()
        {
            Canvas existingCanvas = Object.FindFirstObjectByType<Canvas>();
            if (existingCanvas != null && existingCanvas.gameObject.name == "GameCanvas")
            {
                DestroyImmediate(existingCanvas.gameObject);
            }
        }

        private static Canvas CreateCanvas()
        {
            GameObject canvasObject = new GameObject("GameCanvas");
            Canvas canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;

            CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;

            canvasObject.AddComponent<GraphicRaycaster>();

            return canvas;
        }

        private static void CreateResourcePanel(GameObject parent)
        {
            GameObject panel = CreatePanel(parent, "ResourcePanel",
                new Vector2(0, 1), new Vector2(0, 1),
                new Vector2(20, -20), new Vector2(220, 90));

            Image panelImage = panel.GetComponent<Image>();
            panelImage.color = PanelBackgroundColor;

            Text spiceText = CreateText(panel, "SpiceText", "Spice: 100",
                new Vector2(0, 1), new Vector2(0, 1),
                new Vector2(15, -15), new Vector2(190, 30),
                SpiceTextFontSize, SpiceColor, TextAnchor.MiddleLeft);

            Text powerText = CreateText(panel, "PowerText", "Power: 0",
                new Vector2(0, 1), new Vector2(0, 1),
                new Vector2(15, -50), new Vector2(190, 30),
                PowerTextFontSize, PowerColor, TextAnchor.MiddleLeft);

            UI.ResourceDisplayUI resourceDisplay = panel.AddComponent<UI.ResourceDisplayUI>();

            SerializedObject serializedDisplay = new SerializedObject(resourceDisplay);
            serializedDisplay.FindProperty("spiceText").objectReferenceValue = spiceText;
            serializedDisplay.FindProperty("powerText").objectReferenceValue = powerText;
            serializedDisplay.ApplyModifiedProperties();
        }

        private static void CreateHUDElements(GameObject parent)
        {
            GameObject hudPanel = CreatePanel(parent, "HUDPanel",
                new Vector2(0, 0), new Vector2(1, 1),
                Vector2.zero, Vector2.zero);

            Image hudImage = hudPanel.GetComponent<Image>();
            hudImage.color = Color.clear;
            hudImage.raycastTarget = false;

            Text gameModeText = CreateText(hudPanel, "GameModeText", "Play Mode",
                new Vector2(0.5f, 1), new Vector2(0.5f, 1),
                new Vector2(0, -20), new Vector2(300, 40),
                GameModeFontSize, Color.white, TextAnchor.MiddleCenter);

            Text instructionsText = CreateText(hudPanel, "InstructionsText", "Press B to enter Build Mode",
                new Vector2(0.5f, 0), new Vector2(0.5f, 0),
                new Vector2(0, 80), new Vector2(600, 30),
                InstructionsFontSize, new Color(0.8f, 0.8f, 0.8f), TextAnchor.MiddleCenter);

            Button buildButton = CreateButton(hudPanel, "BuildModeButton", "Build",
                new Vector2(1, 1), new Vector2(1, 1),
                new Vector2(-80, -30), new Vector2(120, 40));

            UI.HUDController hudController = hudPanel.AddComponent<UI.HUDController>();

            SerializedObject serializedHUD = new SerializedObject(hudController);
            serializedHUD.FindProperty("gameModeText").objectReferenceValue = gameModeText;
            serializedHUD.FindProperty("instructionsText").objectReferenceValue = instructionsText;
            serializedHUD.FindProperty("buildModeButton").objectReferenceValue = buildButton;
            serializedHUD.ApplyModifiedProperties();
        }

        private static void CreateBuildMenuPanel(GameObject parent)
        {
            GameObject panel = CreatePanel(parent, "BuildMenuPanel",
                new Vector2(0, 0), new Vector2(1, 0),
                new Vector2(0, 0), new Vector2(0, 120));

            RectTransform panelRect = panel.GetComponent<RectTransform>();
            panelRect.anchorMin = new Vector2(0, 0);
            panelRect.anchorMax = new Vector2(1, 0);
            panelRect.offsetMin = new Vector2(20, 20);
            panelRect.offsetMax = new Vector2(-20, 120);

            Image panelImage = panel.GetComponent<Image>();
            panelImage.color = PanelBackgroundColor;

            HorizontalLayoutGroup layout = panel.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = 15;
            layout.padding = new RectOffset(20, 20, 15, 15);
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = true;

            Button harvesterBtn = CreateBuildingButton(panel, "HarvesterButton", "Harvester\nFree");
            Button windTrapBtn = CreateBuildingButton(panel, "WindTrapButton", "Wind Trap\n50 Spice");
            Button refineryBtn = CreateBuildingButton(panel, "RefineryButton", "Refinery\n100 Spice, 5 Power");
            Button barracksBtn = CreateBuildingButton(panel, "BarracksButton", "Barracks\n150 Spice, 10 Power");

            UI.BuildMenuUI buildMenu = panel.AddComponent<UI.BuildMenuUI>();

            SerializedObject serializedMenu = new SerializedObject(buildMenu);
            serializedMenu.FindProperty("menuPanel").objectReferenceValue = panel;
            serializedMenu.FindProperty("harvesterButton").objectReferenceValue = harvesterBtn;
            serializedMenu.FindProperty("windTrapButton").objectReferenceValue = windTrapBtn;
            serializedMenu.FindProperty("refineryButton").objectReferenceValue = refineryBtn;
            serializedMenu.FindProperty("barracksButton").objectReferenceValue = barracksBtn;

            serializedMenu.FindProperty("harvesterText").objectReferenceValue = harvesterBtn.GetComponentInChildren<Text>();
            serializedMenu.FindProperty("windTrapText").objectReferenceValue = windTrapBtn.GetComponentInChildren<Text>();
            serializedMenu.FindProperty("refineryText").objectReferenceValue = refineryBtn.GetComponentInChildren<Text>();
            serializedMenu.FindProperty("barracksText").objectReferenceValue = barracksBtn.GetComponentInChildren<Text>();
            serializedMenu.ApplyModifiedProperties();

            panel.SetActive(false);
        }

        private static GameObject CreatePanel(GameObject parent, string name,
            Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPosition, Vector2 sizeDelta)
        {
            GameObject panel = new GameObject(name);
            panel.transform.SetParent(parent.transform, false);

            RectTransform rect = panel.AddComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = sizeDelta;
            rect.pivot = anchorMin;

            Image image = panel.AddComponent<Image>();
            image.color = PanelBackgroundColor;

            return panel;
        }

        private static Text CreateText(GameObject parent, string name, string content,
            Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPosition, Vector2 sizeDelta,
            int fontSize, Color color, TextAnchor alignment)
        {
            GameObject textObject = new GameObject(name);
            textObject.transform.SetParent(parent.transform, false);

            RectTransform rect = textObject.AddComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = sizeDelta;
            rect.pivot = anchorMin;

            Text text = textObject.AddComponent<Text>();
            text.text = content;
            text.font = UnityEngine.Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = fontSize;
            text.color = color;
            text.alignment = alignment;
            text.raycastTarget = false;

            return text;
        }

        private static Button CreateButton(GameObject parent, string name, string label,
            Vector2 anchor, Vector2 pivot, Vector2 anchoredPosition, Vector2 sizeDelta)
        {
            GameObject buttonObject = new GameObject(name);
            buttonObject.transform.SetParent(parent.transform, false);

            RectTransform rect = buttonObject.AddComponent<RectTransform>();
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = pivot;
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = sizeDelta;

            Image image = buttonObject.AddComponent<Image>();
            image.color = ButtonNormalColor;

            Button button = buttonObject.AddComponent<Button>();
            ColorBlock colors = button.colors;
            colors.normalColor = ButtonNormalColor;
            colors.highlightedColor = new Color(0.5f, 0.35f, 0.2f);
            colors.pressedColor = new Color(0.3f, 0.2f, 0.1f);
            colors.selectedColor = ButtonNormalColor;
            button.colors = colors;

            GameObject textObject = new GameObject("Text");
            textObject.transform.SetParent(buttonObject.transform, false);

            RectTransform textRect = textObject.AddComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;

            Text text = textObject.AddComponent<Text>();
            text.text = label;
            text.font = UnityEngine.Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = ButtonFontSize;
            text.color = ButtonTextColor;
            text.alignment = TextAnchor.MiddleCenter;

            return button;
        }

        private static Button CreateBuildingButton(GameObject parent, string name, string label)
        {
            GameObject buttonObject = new GameObject(name);
            buttonObject.transform.SetParent(parent.transform, false);

            Image image = buttonObject.AddComponent<Image>();
            image.color = ButtonNormalColor;

            Button button = buttonObject.AddComponent<Button>();
            ColorBlock colors = button.colors;
            colors.normalColor = ButtonNormalColor;
            colors.highlightedColor = new Color(0.5f, 0.35f, 0.2f);
            colors.pressedColor = new Color(0.3f, 0.2f, 0.1f);
            colors.selectedColor = ButtonNormalColor;
            colors.disabledColor = new Color(0.3f, 0.3f, 0.3f);
            button.colors = colors;

            GameObject textObject = new GameObject("Text");
            textObject.transform.SetParent(buttonObject.transform, false);

            RectTransform textRect = textObject.AddComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = new Vector2(5, 5);
            textRect.offsetMax = new Vector2(-5, -5);

            Text text = textObject.AddComponent<Text>();
            text.text = label;
            text.font = UnityEngine.Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = ButtonFontSize;
            text.color = ButtonTextColor;
            text.alignment = TextAnchor.MiddleCenter;

            return button;
        }
    }
}
