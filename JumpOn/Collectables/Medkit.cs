using JumpOn.Entities;
using JumpOn.Entities.LivingEntities;
using JumpOn.UI.InfoBoxes;
using MCR_Engine.Core;
using MCR_Engine.InputSystem;
using MCR_Engine.ObjectSystem;
using MCR_Engine.TextureSystem;

namespace JumpOn.Collectables;

public class Medkit : Collectable
{
    private const string KeyName = "E", TextureName = "medkit";
    private const double HealAmount = 2;
    private readonly Key _interactingKey;
    private readonly MobileInfoBox _infoBox;
    public Medkit(int x, int y, TextureManager textures, Input input, MobileInfoBox infoBox) : base(x, y, GetTexture(textures))
    {
        _interactingKey = input.Get(KeyName);
        _infoBox = infoBox;
    }
    private Medkit(int x, int y, Texture texture, Key interactingKey, MobileInfoBox infoBox, bool collected) : base(x, y, texture)
    {
        _infoBox = infoBox;
        _interactingKey = interactingKey;
        Collected = collected;
        ChangeVisibility(!Collected);
    }
    public override void TickUpdate()
    {
        bool interacting = IsPlayerTouching(out Player? player) && !Collected;
        UpdateInfoBox(interacting);
        if (!(interacting && _interactingKey.Pressed))
            return;
        player!.Heal(HealAmount);
        IsCollected = true;
    }
    public override GameObject? Clone(Objects objects) => new Medkit(X, Y, Texture, _interactingKey, _infoBox, Collected);
    private void UpdateInfoBox(bool interacting)
    {
        if (interacting)
        {
            _infoBox.Show(this, X + 5, Y - 2, 14, 1, [[$"!{KeyName} - Nehmen"]]);
        }
        else if (_infoBox.UsedBy == this)
        {
            _infoBox.UsedBy = null;
        }
    }
    private static Texture GetTexture(TextureManager textures) => new Texture(TextureName, textures);
}