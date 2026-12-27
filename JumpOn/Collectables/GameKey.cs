using MCR_Engine.Core;
using MCR_Engine.ObjectSystem;
using MCR_Engine.TextureSystem;

namespace JumpOn.Collectables;

public class GameKey : Collectable
{
    private const string TextureName = "key";
    public GameKey(int x, int y, TextureManager textures) : base(x, y, GetTexture(textures))
    { }
    private GameKey(int x, int y, Texture texture, bool collected) : base(x, y, texture)
    {
        Collected = collected;
        ChangeVisibility(!Collected);
    }
    public override void TickUpdate()
    {
        if (IsPlayerTouching(out _) && !Collected)
        {
            IsCollected = true;
        }
    }
    public override GameObject? Clone(Objects objects) => new GameKey(X, Y, Texture, Collected);
    private static Texture GetTexture(TextureManager textures) => new Texture(TextureName, textures);
}