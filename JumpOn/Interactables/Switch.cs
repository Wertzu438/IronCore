using JumpOn.Entities;
using JumpOn.Entities.LivingEntities;
using JumpOn.UI.InfoBoxes;
using MCR_Engine.Core;
using MCR_Engine.InputSystem;
using MCR_Engine.ObjectSystem;
using MCR_Engine.Rendering.Output;
using MCR_Engine.TextureSystem;

namespace JumpOn.Interactables;

public class Switch : Interactable
{
    private const double WaitingIntervalMs = 500;
    private const string TextureName = "switch", KeyName = "E";
    private readonly MobileInfoBox _infoBox;
    private readonly Key _interactingKey;
    private readonly GameObject _connectedObject;
    private readonly Camera _camera;
    private readonly Clock _clock;
    private bool _interactedLastTick;
    private int _lastMsPulled;
    private bool _pulled;
    public Switch(int x, int y, GameObject connectedObject, Input input, Camera camera, MobileInfoBox infoBox, TextureManager textures, Clock clock) : base(x, y, GetTexture(textures), true)
    {
        _infoBox = infoBox;
        _interactingKey = input.Get(KeyName);
        _connectedObject = connectedObject;
        _camera = camera;
        _clock = clock;
        _lastMsPulled = 0;
        _interactedLastTick = false;
        _pulled = false;
    }
    private Switch(int x, int y, Texture texture, GameObject connectedObject, Key interactingKey, Camera camera, MobileInfoBox infoBox, Clock clock) : base(x, y, texture, true)
    {
        _connectedObject = connectedObject;
        _interactingKey = interactingKey;
        _camera = camera;
        _infoBox = infoBox;
        _clock = clock;
        _lastMsPulled = 0;
        _pulled = false;
    }

    public override void TickUpdate()
    {
        UpdateInfoBox(_interactedLastTick);
        base.TickUpdate();
        _interactedLastTick = false;
    }
    public override bool IsLivingEntityInteracting(LivingEntity entity)
    {
        bool playerInteracting = _interactedLastTick = base.IsLivingEntityInteracting(entity) && entity is Player;
        UpdateInfoBox(playerInteracting);
        if (!playerInteracting || !_interactingKey.Pressed || _lastMsPulled + WaitingIntervalMs > _clock.PassedMilliSeconds)
            return false;
        SwipeCameraOnConnectedObject();
        _lastMsPulled = _clock.PassedMilliSeconds;
        _pulled = !_pulled;
        Texture.Mirror();
        return true;
    }
    public override GameObject? Clone(Objects objects) => new Switch(X, Y, Texture, objects.Get(objects.Count - 1), _interactingKey, _camera, _infoBox, _clock);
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
    private async Task SwipeCameraOnConnectedObject()
    {
        if (_camera.CinematicCamera)
            throw new ArgumentException("Cinematic camera not supported");
        await Task.Delay(1);
        _camera.GoToCoordinates(_connectedObject.X + _connectedObject.Width / 2, _connectedObject.Y + _connectedObject.Height / 2);
        _camera.LockPosition = true;
        if (!_camera.CinematicCamera)
            await Task.Delay(100);
        await Task.Delay(200);
        _connectedObject.ChangeVisibility();
        await Task.Delay(200);
        _camera.LockPosition = false;
    }
    private static Texture GetTexture(TextureManager textures) => new Texture(TextureName, textures);
}