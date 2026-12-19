using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Kibir.EditorTools
{
    /// <summary>Can barını, tuş ipucunu ve konuşma kutusunu oluşturur (yerleşik UI Text kullanır).</summary>
    public static class HudBuilder
    {
        public static void Create(PlayerHealth player, string hint, Color hintColor)
        {
            GameObject canvasObject = new GameObject("HUD");
            Canvas canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(KibirPaths.ScreenWidth, KibirPaths.ScreenHeight);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;

            // Ortadaki 640x360 çerçeve, 16:9 olmayan ekranlarda da kamera görüntüsüyle tam çakışır.
            RectTransform frame = CreateRect("Frame", canvasObject.transform);
            frame.sizeDelta = new Vector2(KibirPaths.ScreenWidth, KibirPaths.ScreenHeight);

            // Çerçeve 104x8, doluluk 100x4: 1 piksel = 1 can.
            CreateBarImage(frame, "Health Bar Frame", KibirPaths.HealthBarFrameSprite, new Vector2(4f, 0f));
            Image fill = CreateBarImage(frame, "Health Bar Fill", KibirPaths.HealthBarFillSprite, new Vector2(6f, -2f));
            fill.type = Image.Type.Filled;
            fill.fillMethod = Image.FillMethod.Horizontal;
            fill.fillOrigin = (int)Image.OriginHorizontal.Left;

            HealthBarHUD hud = frame.gameObject.AddComponent<HealthBarHUD>();
            FieldWriter.SetReference(hud, "player", player);
            FieldWriter.SetReference(hud, "fill", fill);

            CreateHint(frame, hint, hintColor);
            CreateDialogueBox(frame);
        }

        private static Image CreateBarImage(RectTransform frame, string name, string spritePath, Vector2 position)
        {
            Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);
            RectTransform rect = CreateRect(name, frame);
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0f, 1f);
            rect.sizeDelta = new Vector2(sprite.rect.width, sprite.rect.height);
            rect.anchoredPosition = position;

            Image image = rect.gameObject.AddComponent<Image>();
            image.sprite = sprite;
            image.raycastTarget = false;
            return image;
        }

        private static void CreateHint(RectTransform frame, string hint, Color color)
        {
            Text text = CreateText("Hint", frame, new Vector2(40f, 316f), new Vector2(560f, 20f), 11, color);
            text.alignment = TextAnchor.MiddleCenter;
            text.text = hint;
        }

        /// <summary>Alttaki konuşma kutusu: 600x66, zeminin üstüne biner, oyuncuyu kapatmaz.</summary>
        private static void CreateDialogueBox(RectTransform frame)
        {
            RectTransform root = CreateRect("Dialogue Box", frame);
            root.sizeDelta = frame.sizeDelta;

            RectTransform panel = CreatePanel("Panel", root, new Vector2(20f, 3f), new Vector2(600f, 60f), new Color32(196, 60, 70, 255));
            RectTransform inner = CreatePanel("Inner", panel, new Vector2(1f, 1f), new Vector2(598f, 58f), new Color32(16, 5, 18, 245));

            Text speaker = CreateText("Speaker", inner, new Vector2(10f, 40f), new Vector2(300f, 14f), 11, new Color32(255, 205, 110, 255));
            Text body = CreateText("Text", inner, new Vector2(10f, 4f), new Vector2(570f, 36f), 12, new Color32(240, 230, 235, 255));
            Text mark = CreateText("Continue", inner, new Vector2(500f, 3f), new Vector2(90f, 12f), 9, new Color32(255, 205, 110, 255));
            mark.alignment = TextAnchor.LowerRight;
            mark.text = "E: devam";

            DialogueBox box = root.gameObject.AddComponent<DialogueBox>();
            FieldWriter.SetReference(box, "panel", panel.gameObject);
            FieldWriter.SetReference(box, "speaker", speaker);
            FieldWriter.SetReference(box, "body", body);
            FieldWriter.SetReference(box, "continueMark", mark.gameObject);
        }

        /// <param name="corner">Sol alt köşe, üst objenin sol alt köşesine göre piksel.</param>
        private static RectTransform CreatePanel(string name, Transform parent, Vector2 corner, Vector2 size, Color color)
        {
            RectTransform rect = CreateCornerRect(name, parent, corner, size);
            Image image = rect.gameObject.AddComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
            return rect;
        }

        private static Text CreateText(string name, Transform parent, Vector2 corner, Vector2 size, int fontSize, Color color)
        {
            Text text = CreateCornerRect(name, parent, corner, size).gameObject.AddComponent<Text>();
            text.font = BuiltinFont();
            text.fontSize = fontSize;
            text.color = color;
            text.alignment = TextAnchor.UpperLeft;
            text.raycastTarget = false;
            return text;
        }

        private static RectTransform CreateCornerRect(string name, Transform parent, Vector2 corner, Vector2 size)
        {
            RectTransform rect = CreateRect(name, parent);
            rect.anchorMin = rect.anchorMax = rect.pivot = Vector2.zero;
            rect.sizeDelta = size;
            rect.anchoredPosition = corner;
            return rect;
        }

        private static RectTransform CreateRect(string name, Transform parent)
        {
            GameObject child = new GameObject(name, typeof(RectTransform));
            child.transform.SetParent(parent, false);
            return (RectTransform)child.transform;
        }

        private static Font BuiltinFont()
        {
#if UNITY_2022_2_OR_NEWER
            return Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
#else
            return Resources.GetBuiltinResource<Font>("Arial.ttf");
#endif
        }
    }
}
