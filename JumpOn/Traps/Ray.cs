using JumpOn.Interactables;
using MCR_Engine.Core;
using MCR_Engine.ObjectSystem;
using MCR_Engine.ObjectSystem.BaseObjectTypes;
using MCR_Engine.TextureSystem;

namespace JumpOn.Traps;

public class Ray : NonSolidObject
{
    private const string TextureName = "laserPart";
    public Ray(int x, int y, TextureManager textures) : base(x, y, 1, CreateTexture(textures), false) { }
    public override GameObject? Clone(Objects objects) => null;
    public override void Initialize()
    {
        base.Initialize();
        ChangeHeight();
    }
    public override void TickUpdate()
    {
        ChangeHeight();
    }
    private void ChangeHeight()
    {
        GameObject? obj = GetNearestObject(Direction.Down, [typeof(SolidObject), typeof(Ladder)]);
        int newHeight;
        if (obj is not null)
        {
            newHeight = obj.Y - Y + 1;
        }
        else newHeight = Objects.MapHeight - Y + 1;
        if (newHeight == Texture.Height)
            return;
        Texture.ChangeTexture(TextureName, height: newHeight);
    }
    private static Texture CreateTexture(TextureManager textures) => new Texture(TextureName, textures, height: 1);
}