using System.Collections.Generic;
using UnityEngine;

namespace BlacksmithStory.SwordCrafting
{
    public class BlueprintDrawingDesk : MonoBehaviour
    {
        private enum DrawingTool
        {
            Pencil,
            Eraser,
            Line,
            Rectangle,
            Ellipse
        }

        [Header("Canvas")]
        [SerializeField] private int textureWidth = 512;
        [SerializeField] private int textureHeight = 384;
        [SerializeField] private int brushSize = 5;
        [SerializeField] private int eraserSize = 18;
        [SerializeField] private Color paperColor = Color.white;
        [SerializeField] private Color inkColor = Color.black;

        [Header("Quality Evaluation")]
        [SerializeField] private float emptyBlueprintFallbackScore = 50f;
        [SerializeField] private float minimumInkCoverage = 0.003f;

        public static bool IsAnyDeskOpen { get; private set; }

        private Texture2D blueprintTexture;
        private Rect windowRect = new Rect(80f, 60f, 760f, 560f);
        private Rect canvasRect;
        private DrawingTool selectedTool = DrawingTool.Pencil;
        private bool isOpen;
        private bool isDrawing;
        private Vector2Int previousPixel;
        private Vector2Int strokeStartPixel;
        private Color[] shapePreviewPixels;
        private readonly List<Color[]> undoStack = new List<Color[]>();
        private int blueprintRevision;

        public bool HasBlueprintInk { get { return GetInkCoverage() >= minimumInkCoverage; } }
        public Texture2D BlueprintTexture { get { return blueprintTexture; } }
        public int BlueprintRevision { get { return blueprintRevision; } }

        private void Awake()
        {
            EnsureTexture();
        }

        private void OnDisable()
        {
            if (isOpen)
            {
                CloseDesk();
            }
        }

        public void ToggleDesk()
        {
            if (isOpen)
            {
                CloseDesk();
            }
            else
            {
                OpenDesk();
            }
        }

        public void OpenDesk()
        {
            EnsureTexture();
            isOpen = true;
            IsAnyDeskOpen = true;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        public void CloseDesk()
        {
            isOpen = false;
            isDrawing = false;
            IsAnyDeskOpen = false;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        public float CalculateCompletionScore(MetalWorkpiece metalWorkpiece)
        {
            EnsureTexture();
            if (metalWorkpiece == null || !HasBlueprintInk)
            {
                return emptyBlueprintFallbackScore;
            }

            bool[] blueprintMask = BuildBlueprintMask();
            bool[] metalMask = BuildMetalMask(metalWorkpiece);

            int unionCount = 0;
            int overlapCount = 0;
            for (int index = 0; index < blueprintMask.Length; index++)
            {
                bool blueprintInk = blueprintMask[index];
                bool metalInk = metalMask[index];
                if (!blueprintInk && !metalInk)
                {
                    continue;
                }

                unionCount++;
                if (blueprintInk && metalInk)
                {
                    overlapCount++;
                }
            }

            if (unionCount == 0)
            {
                return emptyBlueprintFallbackScore;
            }

            return Mathf.Clamp01(overlapCount / (float)unionCount) * 100f;
        }

        private void OnGUI()
        {
            if (!isOpen)
            {
                return;
            }

            windowRect = GUI.Window(GetInstanceID(), windowRect, DrawWindow, "Blueprint Paint Desk");
        }

        private void DrawWindow(int windowId)
        {
            EnsureTexture();

            GUILayout.BeginHorizontal();
            DrawToolToggle(DrawingTool.Pencil, "Pencil");
            DrawToolToggle(DrawingTool.Eraser, "Eraser");
            DrawToolToggle(DrawingTool.Line, "Line");
            DrawToolToggle(DrawingTool.Rectangle, "Rectangle");
            DrawToolToggle(DrawingTool.Ellipse, "Ellipse");
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            GUILayout.Label("Brush", GUILayout.Width(45f));
            brushSize = Mathf.RoundToInt(GUILayout.HorizontalSlider(brushSize, 1f, 24f, GUILayout.Width(150f)));
            GUILayout.Label(brushSize.ToString(), GUILayout.Width(25f));
            GUILayout.Label("Eraser", GUILayout.Width(45f));
            eraserSize = Mathf.RoundToInt(GUILayout.HorizontalSlider(eraserSize, 4f, 48f, GUILayout.Width(150f)));
            GUILayout.Label(eraserSize.ToString(), GUILayout.Width(25f));

            if (GUILayout.Button("Undo", GUILayout.Width(70f)))
            {
                UndoLastStroke();
            }

            if (GUILayout.Button("Clear", GUILayout.Width(70f)))
            {
                PushUndoState();
                ClearTexture();
            }

            if (GUILayout.Button("Close", GUILayout.Width(70f)))
            {
                CloseDesk();
            }
            GUILayout.EndHorizontal();

            GUILayout.Label("Draw with black ink. Use the eraser to remove white areas; this sketch is compared with the final metal shape.");

            canvasRect = GUILayoutUtility.GetRect(textureWidth, textureHeight, GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true));
            GUI.Box(canvasRect, GUIContent.none);
            GUI.DrawTexture(canvasRect, blueprintTexture, ScaleMode.StretchToFill, false);
            DrawCanvasInput(canvasRect);

            GUI.DragWindow(new Rect(0f, 0f, windowRect.width, 24f));
        }

        private void DrawToolToggle(DrawingTool tool, string label)
        {
            bool isSelected = selectedTool == tool;
            if (GUILayout.Toggle(isSelected, label, "Button", GUILayout.Height(28f)) && !isSelected)
            {
                selectedTool = tool;
            }
        }

        private void DrawCanvasInput(Rect drawRect)
        {
            Event currentEvent = Event.current;
            if (currentEvent == null)
            {
                return;
            }

            bool isMouseOverCanvas = drawRect.Contains(currentEvent.mousePosition);

            if (currentEvent.type == EventType.MouseDown && currentEvent.button == 0 && isMouseOverCanvas)
            {
                PushUndoState();
                isDrawing = true;
                strokeStartPixel = ToTexturePixel(drawRect, currentEvent.mousePosition);
                previousPixel = strokeStartPixel;
                shapePreviewPixels = null;
                DrawAtPixel(strokeStartPixel, selectedTool == DrawingTool.Eraser);
                currentEvent.Use();
                return;
            }

            if (currentEvent.type == EventType.MouseDrag && isDrawing)
            {
                Vector2Int currentPixel = ToTexturePixel(drawRect, currentEvent.mousePosition);
                if (selectedTool == DrawingTool.Pencil || selectedTool == DrawingTool.Eraser)
                {
                    DrawLine(previousPixel, currentPixel, selectedTool == DrawingTool.Eraser);
                    previousPixel = currentPixel;
                    ApplyBlueprintTexture();
                }
                else
                {
                    RestoreShapePreview();
                    shapePreviewPixels = blueprintTexture.GetPixels();
                    DrawShapePreview(strokeStartPixel, currentPixel);
                    ApplyBlueprintTexture();
                }

                currentEvent.Use();
                return;
            }

            if (currentEvent.type == EventType.MouseUp && currentEvent.button == 0 && isDrawing)
            {
                Vector2Int currentPixel = ToTexturePixel(drawRect, currentEvent.mousePosition);
                if (selectedTool != DrawingTool.Pencil && selectedTool != DrawingTool.Eraser)
                {
                    RestoreShapePreview();
                    DrawShapePreview(strokeStartPixel, currentPixel);
                    ApplyBlueprintTexture();
                    shapePreviewPixels = null;
                }

                isDrawing = false;
                currentEvent.Use();
            }
        }

        private void DrawShapePreview(Vector2Int fromPixel, Vector2Int toPixel)
        {
            switch (selectedTool)
            {
                case DrawingTool.Line:
                    DrawLine(fromPixel, toPixel, false);
                    break;
                case DrawingTool.Rectangle:
                    DrawRectangle(fromPixel, toPixel);
                    break;
                case DrawingTool.Ellipse:
                    DrawEllipse(fromPixel, toPixel);
                    break;
            }
        }

        private void DrawAtPixel(Vector2Int centerPixel, bool erase)
        {
            int radius = Mathf.Max(1, (erase ? eraserSize : brushSize) / 2);
            Color drawColor = erase ? paperColor : inkColor;
            for (int y = -radius; y <= radius; y++)
            {
                for (int x = -radius; x <= radius; x++)
                {
                    if (x * x + y * y > radius * radius)
                    {
                        continue;
                    }

                    SetPixelSafe(centerPixel.x + x, centerPixel.y + y, drawColor);
                }
            }
        }

        private void DrawLine(Vector2Int fromPixel, Vector2Int toPixel, bool erase)
        {
            int distance = Mathf.Max(Mathf.Abs(toPixel.x - fromPixel.x), Mathf.Abs(toPixel.y - fromPixel.y));
            if (distance == 0)
            {
                DrawAtPixel(toPixel, erase);
                return;
            }

            for (int step = 0; step <= distance; step++)
            {
                float t = step / (float)distance;
                Vector2Int pixel = new Vector2Int(
                    Mathf.RoundToInt(Mathf.Lerp(fromPixel.x, toPixel.x, t)),
                    Mathf.RoundToInt(Mathf.Lerp(fromPixel.y, toPixel.y, t)));
                DrawAtPixel(pixel, erase);
            }
        }

        private void DrawRectangle(Vector2Int fromPixel, Vector2Int toPixel)
        {
            Vector2Int a = new Vector2Int(Mathf.Min(fromPixel.x, toPixel.x), Mathf.Min(fromPixel.y, toPixel.y));
            Vector2Int b = new Vector2Int(Mathf.Max(fromPixel.x, toPixel.x), Mathf.Max(fromPixel.y, toPixel.y));
            DrawLine(new Vector2Int(a.x, a.y), new Vector2Int(b.x, a.y), false);
            DrawLine(new Vector2Int(b.x, a.y), new Vector2Int(b.x, b.y), false);
            DrawLine(new Vector2Int(b.x, b.y), new Vector2Int(a.x, b.y), false);
            DrawLine(new Vector2Int(a.x, b.y), new Vector2Int(a.x, a.y), false);
        }

        private void DrawEllipse(Vector2Int fromPixel, Vector2Int toPixel)
        {
            Vector2 center = ((Vector2)fromPixel + (Vector2)toPixel) * 0.5f;
            float radiusX = Mathf.Max(1f, Mathf.Abs(toPixel.x - fromPixel.x) * 0.5f);
            float radiusY = Mathf.Max(1f, Mathf.Abs(toPixel.y - fromPixel.y) * 0.5f);
            int steps = Mathf.CeilToInt(Mathf.Max(radiusX, radiusY) * 6f);
            Vector2Int previous = Vector2Int.RoundToInt(center + new Vector2(radiusX, 0f));

            for (int step = 1; step <= steps; step++)
            {
                float angle = step / (float)steps * Mathf.PI * 2f;
                Vector2 point = center + new Vector2(Mathf.Cos(angle) * radiusX, Mathf.Sin(angle) * radiusY);
                Vector2Int current = Vector2Int.RoundToInt(point);
                DrawLine(previous, current, false);
                previous = current;
            }
        }

        private bool[] BuildBlueprintMask()
        {
            Color[] pixels = blueprintTexture.GetPixels();
            bool[] mask = new bool[pixels.Length];
            for (int index = 0; index < pixels.Length; index++)
            {
                mask[index] = IsInkPixel(pixels[index]);
            }

            return mask;
        }

        private bool[] BuildMetalMask(MetalWorkpiece metalWorkpiece)
        {
            bool[] mask = new bool[textureWidth * textureHeight];
            float[,] heightMap = metalWorkpiece.HeightMap;
            if (heightMap == null || metalWorkpiece.GridWidth <= 1 || metalWorkpiece.GridLength <= 1)
            {
                return mask;
            }

            for (int gridX = 0; gridX < metalWorkpiece.GridWidth; gridX++)
            {
                for (int gridZ = 0; gridZ < metalWorkpiece.GridLength; gridZ++)
                {
                    float normalizedX = gridX / (float)(metalWorkpiece.GridWidth - 1);
                    float normalizedZ = gridZ / (float)(metalWorkpiece.GridLength - 1);
                    float normalizedHeight = metalWorkpiece.GetNormalizedHeight(gridX, gridZ);
                    Vector2Int pixel = ToEvaluationPixel(normalizedX, normalizedZ);
                    int radius = Mathf.RoundToInt(Mathf.Lerp(2f, 18f, normalizedHeight));
                    FillEvaluationCircle(mask, pixel, radius);
                }
            }

            return mask;
        }

        private void FillEvaluationCircle(bool[] mask, Vector2Int centerPixel, int radius)
        {
            for (int y = -radius; y <= radius; y++)
            {
                for (int x = -radius; x <= radius; x++)
                {
                    if (x * x + y * y > radius * radius)
                    {
                        continue;
                    }

                    int pixelX = centerPixel.x + x;
                    int pixelY = centerPixel.y + y;
                    if (pixelX < 0 || pixelX >= textureWidth || pixelY < 0 || pixelY >= textureHeight)
                    {
                        continue;
                    }

                    mask[pixelY * textureWidth + pixelX] = true;
                }
            }
        }

        private Vector2Int ToEvaluationPixel(float normalizedX, float normalizedZ)
        {
            int pixelX = Mathf.RoundToInt(Mathf.Lerp(textureWidth * 0.12f, textureWidth * 0.88f, normalizedX));
            int pixelY = Mathf.RoundToInt(Mathf.Lerp(textureHeight * 0.28f, textureHeight * 0.72f, normalizedZ));
            return new Vector2Int(pixelX, pixelY);
        }

        private Vector2Int ToTexturePixel(Rect drawRect, Vector2 mousePosition)
        {
            float normalizedX = Mathf.Clamp01((mousePosition.x - drawRect.x) / Mathf.Max(drawRect.width, 0.0001f));
            float normalizedY = Mathf.Clamp01(1f - (mousePosition.y - drawRect.y) / Mathf.Max(drawRect.height, 0.0001f));
            return new Vector2Int(
                Mathf.RoundToInt(normalizedX * (textureWidth - 1)),
                Mathf.RoundToInt(normalizedY * (textureHeight - 1)));
        }

        private float GetInkCoverage()
        {
            EnsureTexture();
            Color[] pixels = blueprintTexture.GetPixels();
            int inkCount = 0;
            for (int index = 0; index < pixels.Length; index++)
            {
                if (IsInkPixel(pixels[index]))
                {
                    inkCount++;
                }
            }

            return inkCount / (float)pixels.Length;
        }

        private bool IsInkPixel(Color color)
        {
            return color.grayscale < 0.6f;
        }

        private void PushUndoState()
        {
            EnsureTexture();
            undoStack.Add(blueprintTexture.GetPixels());
            if (undoStack.Count > 20)
            {
                undoStack.RemoveAt(0);
            }
        }

        private void UndoLastStroke()
        {
            if (undoStack.Count == 0)
            {
                return;
            }

            int lastIndex = undoStack.Count - 1;
            blueprintTexture.SetPixels(undoStack[lastIndex]);
            undoStack.RemoveAt(lastIndex);
            ApplyBlueprintTexture();
        }

        private void RestoreShapePreview()
        {
            if (shapePreviewPixels == null)
            {
                return;
            }

            blueprintTexture.SetPixels(shapePreviewPixels);
        }

        private void EnsureTexture()
        {
            textureWidth = Mathf.Max(32, textureWidth);
            textureHeight = Mathf.Max(32, textureHeight);
            if (blueprintTexture != null)
            {
                return;
            }

            blueprintTexture = new Texture2D(textureWidth, textureHeight, TextureFormat.RGBA32, false);
            blueprintTexture.filterMode = FilterMode.Point;
            ClearTexture();
        }

        private void ClearTexture()
        {
            EnsureTexture();
            Color[] pixels = new Color[textureWidth * textureHeight];
            for (int index = 0; index < pixels.Length; index++)
            {
                pixels[index] = paperColor;
            }

            blueprintTexture.SetPixels(pixels);
            ApplyBlueprintTexture();
        }

        private void SetPixelSafe(int x, int y, Color color)
        {
            if (x < 0 || x >= textureWidth || y < 0 || y >= textureHeight)
            {
                return;
            }

            blueprintTexture.SetPixel(x, y, color);
        }

        private void ApplyBlueprintTexture()
        {
            if (blueprintTexture == null)
            {
                return;
            }

            blueprintTexture.Apply();
            blueprintRevision++;
        }
    }
}
