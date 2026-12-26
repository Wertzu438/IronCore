using MCR_Engine.Core;

namespace MCR_Engine.TextureSystem;

public class TextureManager
{
    private readonly Dictionary<string, RGB?[,]> _baseTextures;
    public TextureManager()
    {
        _baseTextures = [];
    }
    public int Count => _baseTextures.Count;
    internal RGB?[,] GetBaseTexture(string textureName)
    {
        if (!_baseTextures.TryGetValue(textureName, out RGB?[,]? texture))
            throw new KeyNotFoundException($"Texture {textureName} was not found");
        return texture;
    }
    internal RGB[,] GetNonNullableBaseTexture(string textureName)
    {
        if (!_baseTextures.TryGetValue(textureName, out RGB?[,]? texture))
            throw new KeyNotFoundException($"Texture {textureName} was not found");
        return ConvertNullableTexture(texture);
    }
    internal void AddBaseTexture(string textureName, RGB?[,] texture) => _baseTextures.Add(textureName, texture);
    private static RGB[,] ConvertNullableTexture(RGB?[,] texture)
    {
        int width = texture.GetLength(0), height = texture.GetLength(1);
        RGB[,] newTexture = new RGB[width, height];
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                newTexture[x, y] = (texture[x, y].HasValue ? texture[x, y]!.Value : throw new ArgumentException("Pixel was null"));
            }
        }
        return newTexture;
    }
}