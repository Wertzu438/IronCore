using MCR_Engine.Core;

namespace MCR_Engine.TextureSystem;

public class Texture
{
    private const int TextureNotFoundWidth = 4, TextureNotFoundHeight = 4;
    private RGB?[,] _baseTextureMap;
    private RGB?[,] _textureMap;
    public Texture(string name, TextureManager manager, int? width = null, int? height = null, bool mirror = false)
    {
        Manager = manager;
        (_baseTextureMap, _textureMap) = GetNewTexture(name, width, height);
        if (mirror)
        {
            Mirror();
        }
    }
    public Texture(string name, TextureManager manager, Direction direction, int amount)
    {
        Manager = manager;
        (_baseTextureMap, _textureMap) = GetNewTexture(name, null, null);
        int width = BaseWidth * (direction == Direction.Right ? amount : 1);
        int height = BaseHeight * (direction == Direction.Down ? amount : 1);
        ChangeSize(width, height);
    }
    public int Width => _textureMap.GetLength(0);
    public int Height => _textureMap.GetLength(1);
    public int BaseWidth => _baseTextureMap.GetLength(0);
    public int BaseHeight => _baseTextureMap.GetLength(1);
    public TextureManager Manager { get; }
    public RGB? GetPixelColor(int x, int y)
    {
        if (x < 0 || x >= Width || y < 0 || y >= Height)
            throw new ArgumentOutOfRangeException();
        return _textureMap[x, y];
    }
    public void Mirror()
    {
        _baseTextureMap = MirrorLeftRight(_baseTextureMap);
        _textureMap = MirrorLeftRight(_textureMap);
    }
    public void ChangeTexture(string name, int? width = null, int? height = null, bool mirror = false)
    {
        (_baseTextureMap, _textureMap) = GetNewTexture(name, width, height);
        if (mirror)
        {
            Mirror();
        }
    }
    public void ChangeSize(int? width, int? height) => _textureMap = GetExpandedBaseTexture(width ??= BaseWidth, height ??= BaseHeight);
    private (RGB?[,] baseTextureMap, RGB?[,] textureMap) GetNewTexture(string name, int? width, int? height)
    {
        RGB?[,] baseTextureMap, textureMap;
        try
        {
            baseTextureMap = _baseTextureMap = Manager.GetBaseTexture(name);
            textureMap = GetExpandedBaseTexture(width ??= baseTextureMap.GetLength(0), height ??= baseTextureMap.GetLength(1));
        }
        catch (KeyNotFoundException)
        {
            textureMap = baseTextureMap = DebuggingTexture(TextureNotFoundWidth, TextureNotFoundHeight);
        }
        return (baseTextureMap, textureMap);
    }
    private RGB?[,] GetExpandedBaseTexture(int width, int height)
    {
        if (width <= 0 || height <= 0)
            throw new ArgumentException("Width and height must be greater than 0");
        RGB?[,] newTextureMap = new RGB?[width, height];
        for (int y = 0; y < height; y++)
        for (int x = 0; x < width; x++)
            newTextureMap[x, y] = _baseTextureMap[x % BaseWidth, y % BaseHeight];
        return newTextureMap;
    }
    private static RGB?[,] MirrorLeftRight(RGB?[,] array)
    {
        int width = array.GetLength(0);
        int height = array.GetLength(1);
        RGB?[,] texture = new RGB?[width, height];
        for (int y = 0; y < height; y++)
        for (int x = 0; x < width; x++)
            texture[width - 1 - x, y] = array[x, y];
        return texture;
    }
    private static RGB?[,] DebuggingTexture(int width, int height)
    {
        RGB?[,] texture = new RGB?[width, height];
        for (int y = 0; y < height; y++)
        for (int x = 0; x < width; x++)
            texture[x, y] = ((x % 2 == 0 && y % 2 == 0) || (x % 2 != 0 && y % 2 != 0)) ? new RGB(0, 0, 0) : new RGB(255, 255, 255);
        return texture;
    }
}