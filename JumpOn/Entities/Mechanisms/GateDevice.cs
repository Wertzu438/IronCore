using JumpOn.Interactables;
using MCR_Engine.Core;
using MCR_Engine.ObjectSystem;
using MCR_Engine.ObjectSystem.BaseObjectTypes;
using MCR_Engine.Rendering.Output;
using MCR_Engine.TextureSystem;

namespace JumpOn.Entities.Mechanisms;

public class GateDevice : NonSolidObject
{
    private const string TextureName = "gateDevice";
    private readonly Action<ProcessAction> _changeInputState;
    private readonly Camera _camera;
    private readonly Gate _gate;
    public GateDevice(int x, int y, TextureManager manager, Camera camera, Action<ProcessAction> changeInputState, bool open = false) : base(x, y, 4, GetTexture(manager))
    {
        Open = open;
        _camera = camera;
        _changeInputState = changeInputState;
        _gate = new Gate(X + 2, y + Texture.Height, manager, this);
    }
    public bool Open { get; private set; }
    public override void Initialize()
    {
        base.Initialize();
        Objects.Add(_gate);
        Switch? lever = (Switch)Objects!.Get(Objects.GetIndex(this) - 1);
        lever.Pulled += OnSwitchPulled;
    }
    public override GameObject? Clone(Objects objects) => new GateDevice(X, Y, Texture.Manager, _camera, _changeInputState, Open);
    private async void OnSwitchPulled(object? sender, EventArgs e)
    {
        if (_gate.CurrentlyMoving || _camera.CinematicCamera)
            return;
        await Task.Delay(100);
        _changeInputState(ProcessAction.Pause);
        _camera.GoToCoordinates(X + Width / 2, Y + Height / 2);
        _camera.LockPosition = true;
        await Task.Delay(500);
        if (Open)
        {
            _gate.CloseGate();
        }
        else _gate.OpenGate();
        await Task.Delay(100);
        _changeInputState(ProcessAction.Start);
        Open = !Open;
        _camera.LockPosition = false;
    }
    private static Texture GetTexture(TextureManager textures) => new Texture(TextureName, textures);
}