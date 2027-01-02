using JumpOn.Entities;
using JumpOn.Entities.Characters;
using JumpOn.UI.InfoBoxes;
using MCR_Engine.Core;
using MCR_Engine.InputSystem;
using MCR_Engine.ObjectSystem;
using MCR_Engine.Rendering.Output;
using MCR_Engine.TextureSystem;

namespace JumpOn.Interactables;

public class Switch : Interactable
{
    private const string TextureName = "switch", KeyName = "E";
    private const double WaitingIntervalMs = 500;
    public event EventHandler<EventArgs>? Pulled;
    private readonly MobileInfoBox _infoBox;
    private readonly Key _interactingKey;
    private readonly Clock _clock;
    private int _lastPulledMs;
    public Switch(int x, int y, Input input, MobileInfoBox infoBox, TextureManager textures, Clock clock) : base(x, y, GetTexture(textures), true)
    {
        _lastPulledMs = clock.PassedMilliSeconds;
        _interactingKey = input.Get(KeyName);
        _infoBox = infoBox;
        _clock = clock;
    }
    private Switch(int x, int y, Texture texture, Key interactingKey, MobileInfoBox infoBox, Clock clock) : base(x, y, texture, true)
    {
        _lastPulledMs = clock.PassedMilliSeconds;
        _interactingKey = interactingKey;
        _infoBox = infoBox;
        _clock = clock;
    }
    public override void TickUpdate()
    {
        if (!IsBordersCollision(out GameObject? obj, [typeof(Player)]) && base.IsLivingEntityInteracting((LivingEntity)obj!))
            UpdateInfoBox(false);
    }
    public override bool IsLivingEntityInteracting(LivingEntity entity)
    {
        bool playerInteracting = IsPlayerInteracting(entity);
        UpdateInfoBox(playerInteracting);
        if (!playerInteracting || !_interactingKey.Pressed || _lastPulledMs + WaitingIntervalMs > _clock.PassedMilliSeconds)
            return false;
        Texture.Mirror();
        _lastPulledMs = _clock.PassedMilliSeconds;
        Pulled?.Invoke(this, EventArgs.Empty);
        return true;
    }
    public override GameObject? Clone(Objects objects) => new Switch(X, Y, Texture, _interactingKey, _infoBox, _clock);
    private void UpdateInfoBox(bool playerInteracting)
    {
        if (playerInteracting)
        {
            _infoBox.Show(this, X + 5, Y - 2, 16, 1, [[$"!{KeyName} - Benutzen"]]);
        }
        else if (_infoBox.UsedBy == this)
        {
            _infoBox.UsedBy = null;
        }
    }
    private bool IsPlayerInteracting(LivingEntity entity) => base.IsLivingEntityInteracting(entity) && entity is Player;
    private static Texture GetTexture(TextureManager textures) => new Texture(TextureName, textures);
}