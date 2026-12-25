using JumpOn.Entities;
using MCR_Engine.Core;
using MCR_Engine.ObjectSystem;
using MCR_Engine.TextureSystem;

namespace JumpOn.Interactables;

public class Bar : Interactable
{
    private const string TextureName = "barPart";
    public Bar(int x, int y, Textures textures, int length) : base(x, y, GetTexture(textures, length), false)
    {
        if (length <= 0)
            throw new ArgumentException("partsCount <= 0");
    }
    private Bar(int x, int y, Texture texture) : base(x, y, texture, false)
    { }
    public override GameObject? Clone(Objects objects) => new Bar(X, Y, Texture);
    protected override bool IsObjectInteracting(GameObject gameObject) => gameObject is Entity && base.IsObjectInteracting(gameObject);
    public int HangOnIt() => Y;
    private static Texture GetTexture(Textures textures, int length) => new Texture(TextureName, textures, width: length);
}