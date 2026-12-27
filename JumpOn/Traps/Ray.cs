using JumpOn.Interactables;
using MCR_Engine.Core;
using MCR_Engine.ObjectSystem;
using MCR_Engine.ObjectSystem.BaseObjectTypes;
using MCR_Engine.TextureSystem;

namespace JumpOn.Traps;

public class Ray : NonSolidObject
{
    private const string TextureName = "laserPart";
    public Ray(int x, int y, TextureManager textures, int rayHeight) : base(x, y, 1, CreateTexture(textures, rayHeight), false)
    { }
    public override GameObject? Clone(Objects objects) => null;
    public void UpdateHeight()
    {
        GameObject? obj = GetNearestObject(Direction.Down, [typeof(SolidObject), typeof(Ladder)]);
        if (obj == null)
            return;
        int newHeight = obj.Y - Y + 1;
        if (newHeight == Texture.Height)
            return;
        Texture.ChangeTexture(TextureName, height: newHeight);
    }
    private static Texture CreateTexture(TextureManager textures, int rayHeight) => new Texture(TextureName, textures, height: rayHeight);
}