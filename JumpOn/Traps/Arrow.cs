using MCR_Engine.Core;
using MCR_Engine.ObjectSystem;
using MCR_Engine.ObjectSystem.BaseObjectTypes;
using MCR_Engine.TextureSystem;

namespace JumpOn.Traps;

public class Arrow : MovingObject
{
    private const string TextureName = "arrow";
    public Arrow(int x, int y, TextureManager textures, Direction direction) : base(x, y, 1, CreateTexture(textures, direction), false)
    {
        if (direction is not (Direction.Left or Direction.Right))
            throw new ArgumentException("Direction must be either Left or Right");
    }
    public override GameObject? Clone(Objects objects) => null;
    private static Texture CreateTexture(TextureManager textures, Direction direction) => new Texture(TextureName, textures, mirror: direction == Direction.Left);
}
