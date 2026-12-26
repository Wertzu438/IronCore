using MCR_Engine.ObjectSystem;
using MCR_Engine.Rendering.Output;
using MCR_Engine.TextureSystem;

namespace MCR_Engine.Core;
public class Scene
{
    private readonly Pixel[,] _pixels;
    private readonly RGB[,] _backgroundTexture;
    private readonly Camera _camera;
    private double _backgroundScroll;
    public Scene(Camera camera, int width, int height, TextureManager manager, string backgroundName)
    {
        if (width <= 0 || height <= 0)
            throw new ArgumentException("Width and Height must be positive");
        _backgroundTexture = manager.GetNonNullableBaseTexture(backgroundName);
        _camera = camera;
        _pixels = Create(width, height);
        Objects = new Objects(this);
        _backgroundScroll = 0;
    }
    public Objects Objects { get; private set; }
    public int Width => _pixels.GetLength(0);
    public int Height => _pixels.GetLength(1);
    private int BackgroundWidth => _backgroundTexture.GetLength(0);
    private int BackgroundHeight => _backgroundTexture.GetLength(1);
    public void Update(float deltaTime, bool renderAll = false)
    {
        int xStart, yStart, xEnd, yEnd;
        lock (_camera)
        {
            (xStart, xEnd, yStart, yEnd) = GetVisibleArea(renderAll);
        }
        Objects.Update(deltaTime);
        int backgroundWidth = BackgroundWidth, backgroundHeight = BackgroundHeight;
        for (int y = yStart; y < yEnd; y++)
        {
            for (int x = xStart; x < xEnd; x++)
            {
                RGB? rgb = null;
                GameObject? gameObject = Objects.GetObjectMapPixel(x, y);
                if (gameObject is not null && gameObject.Visible)
                {
                    rgb = gameObject.GetColor(x - gameObject.X, y - gameObject.Y);
                }
                rgb ??= _backgroundTexture[(x + (int)(_backgroundScroll += deltaTime / 40000)) % backgroundWidth, y % backgroundHeight];
                _pixels[x, y].SetNewRGB((RGB)rgb);
            }
        }
    }
    public void SetSpriteSnapshot(Objects objects)
    {
        if (ReferenceEquals(objects, Objects))
            throw new ArgumentException("Sprites cannot be the same.");
        Objects = objects;
    }
    public bool ValidPixelCoordinates(int x, int y) => x >= 0 && y >= 0 && x < Width && y < Height;
    internal Pixel GetPixel(int x, int y)
    {
        if (!ValidPixelCoordinates(x, y))
            throw new InvalidDataException("X or Y invalide");
        return _pixels[x, y];
    }
    private Pixel[,] Create(int width, int height)
    {
        Pixel[,] newMap = new Pixel[width, height];
        for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
                newMap[x, y] = new Pixel(_backgroundTexture[x % BackgroundWidth, y % BackgroundHeight]);
        return newMap;
    }
    private (int xStart, int xEnd, int yStart, int yEnd) GetVisibleArea(bool renderAll)
    {
        int xStart, xEnd, yStart, yEnd;
        if (renderAll)
        {
            xStart = 0; yStart = 0;
            xEnd = Width; yEnd = Height;
        }
        else
        {
            xStart = Math.Max(0, _camera.XOffset - 2); xEnd = Math.Min(_camera.GetRenderBorderX(xStart) + 4, Width);
            yStart = Math.Max(0, _camera.YOffset - 2); yEnd = Math.Min(_camera.GetRenderBorderY(yStart) + 4, Height);
        }
        return (xStart, xEnd, yStart, yEnd);
    }
}