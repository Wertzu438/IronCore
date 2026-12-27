using JumpOn.Collectables;
using JumpOn.Entities;
using JumpOn.Entities.LivingEntities;
using MCR_Engine.Core;
using MCR_Engine.ObjectSystem;
using MCR_Engine.TextureSystem;

namespace JumpOn.CheckPoints;

public class CheckPoint : Collectable
{
    private const string ActiveTextureName = "checkPoint_2", InactiveTextureName = "checkPoint_1";
    private CheckPointManager? _checkPoints;
    public CheckPoint(int x, int y, TextureManager textures) : base(x, y, GetTexture(textures))
    { }
    private CheckPoint(int x, int y, Texture texture, bool collected) : base(x, y, texture)
    {
        Collected = collected;
    }
    public CheckPointManager CheckPoints
    {
        set
        {
            if (_checkPoints is not null)
                throw new InvalidOperationException("CheckPoints cannot be set twice.");
            _checkPoints = value ?? throw new NullReferenceException("CheckPoints cannot be null.");
        }   
    }
    public override bool IsCollected
    {
        get => base.IsCollected;
        protected set => Collected |= value;
    }
    public override void TickUpdate()
    {
        if (!IsPlayerTouching(out Player? player))
            return;
        Collected = true;
        Texture.ChangeTexture(ActiveTextureName);
        (_checkPoints ?? throw new NullReferenceException("Checkpoints was null.")).MakeSnapshot(this);
    }
    public override GameObject? Clone(Objects objects) => new CheckPoint(X, Y, Texture, Collected);
    private static Texture GetTexture(TextureManager textures) => new Texture(InactiveTextureName, textures);
}