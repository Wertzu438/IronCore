using System.Diagnostics;
using System.Text;
using MCR_Engine.Core;
using MCR_Engine.InputSystem;
using MCR_Engine.Rendering.UI;

namespace MCR_Engine.Rendering.Output;

internal class Renderer : ProcessBase
{
    private const string ANSIForeground = "\e[38;2;", ANSIBackground = "\e[48;2;";
    private readonly StringBuilder _output;
    private readonly StreamWriter _writer;
    private readonly Stopwatch _stopwatch;
    private readonly Thread _thread;
    private RGB _currentForegroundColor;
    private RGB _currentBackgroundColor;
    private float _lastDeltaTime;
    private Pixel[,]? _pairs;
    public Renderer(Input input)
    {
        Camera = new Camera(this, input);
        UI = new UIManager(this);
        _output = new StringBuilder();
        _stopwatch = new Stopwatch();
        _writer =  new StreamWriter(Console.OpenStandardOutput());
        _thread = new Thread(Loop);
        _currentBackgroundColor = default;
        _currentForegroundColor = default;
        _pairs = null;
        _thread.Priority = ThreadPriority.AboveNormal;
        _lastDeltaTime = 0;
    }
    public UIManager UI { get; }
    public Camera Camera { get; }
    public int PixelMapWidth => (_pairs is null ? Console.WindowWidth : _pairs.GetLength(0));
    public int PixelMapHeight => (_pairs is null ? Console.WindowHeight : _pairs.GetLength(1));
    public int FramesPerSecond => (int)(1 / _lastDeltaTime); 
    public Scene SetScene
    {
        set
        {
            Camera.SetFollowedObject(null);
            _pairs = CreateMap(value);
        }
    }
    public void ShowError(string error, int showMs)
    {
        ChangeAction(ProcessAction.Pause);
        Console.ResetColor(); Console.Clear(); _output.Clear();
        _output.AppendLine($"An Error Occurred: \n{error}");
        RenderStringBuilder();
        Thread.Sleep(showMs);
        ChangeAction(ProcessAction.Start);
    }
    public bool ValidPairCoordinates(int x, int y) => x >= 0 && y >= 0 && x < PixelMapWidth && y < PixelMapHeight;
    protected override void StartLoop() => _thread.Start();
    private void Loop()
    {
        while (Action is not ProcessAction.Stop)
        {
            _lastDeltaTime = (float)_stopwatch.ElapsedTicks / Stopwatch.Frequency;
            _stopwatch.Restart();
            if (!Engine.TerminalInForeground)
            {
                Console.ResetColor(); Console.Clear(); 
            }
            while (Action is ProcessAction.Pause || _pairs is null || !Engine.TerminalInForeground)
            {
                State = ProcessState.Paused;
                Thread.Sleep(100);
            }
            State = ProcessState.Running;
            Camera.RecalculateOffset(_lastDeltaTime);
            _output.Clear();
            UI.UpdateMap();
            int startX = Camera.XOffset, startY = Camera.YOffset;
            int maxX = Camera.GetRenderBorderX(startX), maxY = Camera.GetRenderBorderY(startY);
            for (int y = startY; y < maxY; y += 2)
            {
                for (int x = startX; x < maxX; x++)
                {
                    UIPixel? uiPixel = UI.GetUIPixelOutput(x - startX, y / 2 - startY / 2);
                    if (uiPixel is null)
                    {
                        AppendPair(_pairs[x, y], _pairs[x, y + 1]);
                    }
                    else AppendUIPixel(uiPixel);
                }
                if (y + 2 < maxY)
                    _output.AppendLine();
            }
            RenderStringBuilder();
        }
        State = ProcessState.Stopped;
    }
    private void RenderStringBuilder()
    {
        _output.Append("\e[H\e[3J");
        _writer.Write(_output);
        _writer.Flush();
    }
    private void AppendOutput(RGB foregroundColor, RGB backgroundColor, string output)
    {
        RGB rgb = foregroundColor;
        if (!rgb.Equals(_currentForegroundColor))
        {
            AppendRGBToOutput(ANSIForeground, _currentForegroundColor = rgb);
        }
        rgb = backgroundColor;
        if (!rgb.Equals(_currentBackgroundColor))
        {
            AppendRGBToOutput(ANSIBackground, _currentBackgroundColor = rgb);
        }
        _output.Append(output);
    }
    private void AppendRGBToOutput(string where, RGB color)
    {
        _output.Append(where);
        _output.Append(color.Red).Append(';').Append(color.Green).Append(';').Append(color.Blue);
        _output.Append('m');
    }
    private void AppendPair(Pixel upperPixel, Pixel lowerPixel) => AppendOutput(upperPixel.GetRGB(), lowerPixel.GetRGB(), Pixel.Output.ToString());
    private void AppendUIPixel(UIPixel uiPixel) => AppendOutput(uiPixel.ForegroundColor, uiPixel.BackgroundColor, uiPixel.Output);
    private static Pixel[,] CreateMap(Scene scene)
    {
        var newPixelMap = new Pixel[scene.Width, scene.Height];
        for (int y = 0; y < scene.Height; y++)
        for (int x = 0; x < scene.Width; x++)
            newPixelMap[x, y] = scene.GetPixel(x, y);
        return newPixelMap;
    }
}