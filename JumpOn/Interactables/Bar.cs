using JumpOn.Entities;
using MCR_Engine.ObjectSystem;
using MCR_Engine.TextureSystem;

namespace JumpOn.Interactables;

public class Bar : Interactable
{
    private const string TextureName = "barPart";
    public Bar(int x, int y, TextureManager manager, int length) : base(x, y, GetTexture(manager, length), false)
    {
        if (length <= 0)
            throw new ArgumentException("partsCount <= 0");
    }
    private Bar(int x, int y, Texture texture) : base(x, y, texture, false)
    { }
    public override GameObject? Clone(Objects objects) => new Bar(X, Y, Texture);
    public void HangOnIt(Entity entity)
    {
        if (!entity.Alive)
            return;
        entity.Y = Y;
    }
    private static Texture GetTexture(TextureManager manager, int length) => new Texture(TextureName, manager, width: length);
}