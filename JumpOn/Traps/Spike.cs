using JumpOn.Entities;
using JumpOn.Entities.LivingEntities;
using MCR_Engine.Core;
using MCR_Engine.ObjectSystem;
using MCR_Engine.TextureSystem;

namespace JumpOn.Traps;

public class Spike : Trap
{
    private const double EntityDamage = 2.2;
    private const string TextureName = "spike";
    public Spike(int x, int y, TextureManager textureManager, int partsCount) : base(x, y, GetTexture(textureManager, partsCount), false) { }
    private Spike(int x, int y, Texture texture) : base(x, y, texture, false) { }
    protected override double Damage => EntityDamage;
    public override GameObject? Clone(Objects objects) => new Spike(X, Y, Texture);
    protected override bool IsSomeoneInTrap(out Entity? entity)
    {
        entity = null;
        if (IsExactCollision(out GameObject? sprite, [typeof(Player)]))
            entity = sprite as Entity;
        else return false;
        return true;
    }
    private static Texture GetTexture(TextureManager manager, int partsCount)
    {
        Texture texture = new Texture(TextureName, manager);
        texture.ChangeSize(texture.BaseWidth * partsCount, null);
        return texture;
    }
}