using MCR_Engine.Core;

namespace MCR_Engine.TextureSystem;

public class Texture
{
    private const int TextureNotFoundWidth = 4, TextureNotFoundHeight = 4;
    private RGB?[,] _baseTextureMap;
    private RGB?[,] _textureMap;
    public Texture(string name, Textures manager, int? width = null, int? height = null, bool mirror = false)
    {
        Manager = manager;
        (_baseTextureMap, _textureMap) = GetNewTexture(name, width, height, mirror);
    }
    public Texture(string name, Textures manager, Direction direction, int amount)
    {
        Manager = manager;
        int width = manager.GetTextureWidth(name) * (direction == Direction.Right ? amount : 1);
        int height = manager.GetTextureHeight(name) * (direction == Direction.Down ? amount : 1);
        (_baseTextureMap, _textureMap) = GetNewTexture(name, width, height, false);
    }
    public int Width => _textureMap.GetLength(0);
    public int Height => _textureMap.GetLength(1);
    public Textures Manager { get; }
    public RGB? GetPixelColor(int x, int y)
    {
        if (x < 0 || x >= Width || y < 0 || y >= Height)
            throw new ArgumentOutOfRangeException();
        return _textureMap[x, y];
    }
    public void Mirror()
    {
        _baseTextureMap = Textures.MirrorLeftRight(_baseTextureMap);
        _textureMap = Textures.MirrorLeftRight(_textureMap);
    }
    public void Change(string name, int? width = null, int? height = null, bool mirror = false) => (_baseTextureMap, _textureMap) = GetNewTexture(name, width, height, mirror);
    private (RGB?[,] baseTextureMap, RGB?[,] textureMap) GetNewTexture(string name, int? width, int? height, bool mirror)
    {
        RGB?[,] baseTextureMap, textureMap;
        try
        {
            baseTextureMap = mirror ? Textures.MirrorLeftRight(Manager.Get(name)) : Manager.Get(name);
            width ??= baseTextureMap.GetLength(0); height ??= baseTextureMap.GetLength(1);
            textureMap = new RGB?[(int)width, (int)height];
            int baseWidth = baseTextureMap.GetLength(0), baseHeight = baseTextureMap.GetLength(1);
            for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
                textureMap[x, y] = baseTextureMap[x % baseWidth, y % baseHeight];
        }
        catch (KeyNotFoundException)
        {
            textureMap = baseTextureMap = Textures.DebuggingTexture(TextureNotFoundWidth, TextureNotFoundHeight);
        }
        return (baseTextureMap, textureMap);
    }
}