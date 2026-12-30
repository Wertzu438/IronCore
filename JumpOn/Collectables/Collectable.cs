using JumpOn.Entities;
using JumpOn.Entities.Characters;
using JumpOn.Traps;
using MCR_Engine.Core;
using MCR_Engine.ObjectSystem;
using MCR_Engine.ObjectSystem.BaseObjectTypes;
using MCR_Engine.TextureSystem;

namespace JumpOn.Collectables;

public abstract class Collectable : NonSolidObject
{
    protected bool Collected;
    protected Collectable(int x, int y, Texture texture) : base(x, y, 3, texture)
    {
        Collected = false;
    }
    public virtual bool IsCollected
    {
        get => Collected;
        protected set
        {
            Collected |= value;
            ChangeVisibility(!Collected);
        }
    }
    protected bool IsPlayerTouching(out Player? player)
    {
        if (IsBordersCollision(out GameObject? sprite, [typeof(Player)]))
        {
            player = sprite as Player;
            return true;
        }
        player = null;
        return false;
    }
    public static int CollectedAmount<T>(T[] collectables) where T : Collectable
    {
        int sum = 0;
        foreach (T collectable in collectables)
            if (collectable.IsCollected)
                sum++;
        return sum;
    }
    public static bool AreAllCollected<T>(T[] collectables) where T : Collectable => CollectedAmount(collectables) == collectables.Length;
}