using JumpOn.Entities;
using MCR_Engine.Core;
using MCR_Engine.ObjectSystem;
using MCR_Engine.TextureSystem;

namespace JumpOn.Interactables;

public class Ladder : Interactable
{
    private const string TextureName = "ladderPart";
    public Ladder(int x, int y, Textures textures, int length) : base(x, y, GetTexture(textures, length), false)
    {
        if (length <= 0)
            throw new ArgumentException("partsCount <= 0");
    }
    private Ladder(int x, int y, Texture texture) : base(x, y, texture, false)
    { }
    public override GameObject? Clone(Objects objects) => new Ladder(X, Y, Texture);
    protected override bool IsObjectInteracting(GameObject gameObject) => gameObject is Entity && base.IsObjectInteracting(gameObject);
    public void CenterEntity(Entity entity)
    {
        int offset = (Width - entity.Width) / 2;
        if (offset < 0)
            throw new ArgumentException("offset < 0");
        entity.X = X + offset;
    }
    private static Texture GetTexture(Textures textures, int length) => new Texture(TextureName, textures, height: length);
    public static bool IsEntityOnTopOfLadder(Entity entity)
    {
        if (!entity.IsBordersCollision(out GameObject? sprite, [typeof(Ladder)]))
            return false;
        Ladder ladder = (Ladder)sprite!;
        int distance = ladder.Y - (entity.Y + entity.Height);
        return distance == -1;
    }
}