using System.Diagnostics;
using System.Runtime.InteropServices;
using MCR_Engine.InputSystem;
using MCR_Engine.Menus;
using MCR_Engine.Rendering.Output;
using MCR_Engine.Rendering.UI;
using MCR_Engine.TextureSystem;

namespace MCR_Engine.Core;

public class Engine
{
    private readonly Renderer _renderer;
    public Engine()
    {
        Input = new Input();
        FileReader.LoadKeys(Input);
        _renderer = new Renderer(Input);
        TextureManager = new TextureManager();
        Menus = new MenuManager();
        FileReader.LoadTextures(TextureManager);
    }
    public UIManager UI => _renderer.UI;
    public Camera Camera => _renderer.Camera;
    public Input Input { get; }
    public TextureManager TextureManager { get; }
    public MenuManager Menus { get; }
    public int FramesPerSecond => _renderer.FramesPerSecond;
    public static bool TerminalInForeground => IsTerminalInForeground();
    public void Run(IGameProject game)
    {
        try
        {
            ProgramState state = ProgramState.Menu;
            UpdateRenderAction(ProcessAction.Start);
            UpdateInputAction(ProcessAction.Start);
            do
            {
                Thread.Sleep(200);
                state = (state) switch
                {
                    ProgramState.Menu => game.OpenMenu(),
                    ProgramState.Game => game.PlayGame(),
                    ProgramState.Editor => game.OpenEditor(),
                    _ => throw new NotImplementedException($"Unknown ProgramState: {state}")
                };
            } while (state is not ProgramState.Quit);
        }
        catch (Exception e)
        {
            ShowError(e.ToString());
        }
        finally
        {
            UpdateInputAction(ProcessAction.Stop);
            UpdateRenderAction(ProcessAction.Stop);
        }
    }
    public void SetRenderScene(Scene scene)
    {
        scene.Update(0, true);
        _renderer.SetScene = scene;
    }
    public void ShowError(string error, int showMs = 5000) => _renderer.ShowError(error, showMs);
    public void UpdateRenderAction(ProcessAction newAction) => _renderer.ChangeAction(newAction);
    public void UpdateInputAction(ProcessAction newAction) => Input.ChangeAction(newAction);
    public static bool Contains<T>(T searchedType, T[] types) => types.Contains(searchedType);
    [DllImport("user32.dll")]
    private static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")]
    private static extern uint GetWindowThreadProcessId( IntPtr hWnd, out uint processId);
    private static bool IsTerminalInForeground()
    {
        GetWindowThreadProcessId(GetForegroundWindow(), out uint pid);
        return Process.GetProcessById((int)pid).ProcessName.Equals("WindowsTerminal");
    }
}
