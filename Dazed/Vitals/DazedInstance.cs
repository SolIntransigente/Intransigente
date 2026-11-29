using System.ComponentModel;
using System.Diagnostics;
using Dazed.Vitals.AssetReference;
using Dazed.Vitals.Audio;
using Dazed.Vitals.Enforcer;
using Dazed.Vitals.Rendering;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;

namespace Dazed.Vitals
{
    public class DazedInstance : GameWindow
    {
        public static Stopwatch LastUpdateCall { get; private set; } = new();
        /// <summary>
        /// True when the game is ran to be played
        /// </summary>
        internal static bool IsContextRuntime { get; private set; }

        public static bool HasQuit { get; private set; }
        internal static LoggingDomain LoggingDomain { get; } = new("Runtime", "SIN");
        internal static EventContractor EventContractor;

        private static SplashScreen SplashScreen = null!;

        private readonly static KeyCombination _reloadShadersCombo = new(Keys.LeftControl, Keys.F8);

        public DazedInstance(GameWindowSettings gameWindowSettings, NativeWindowSettings nativeWindowSettings) : base(gameWindowSettings, nativeWindowSettings)
        {
            MaximumSize = new(CurrentMonitor.HorizontalResolution, CurrentMonitor.VerticalResolution);
            ClientSize = MaximumSize.Value;
            AlwaysOnTop = false;
            IsContextRuntime = true;

            EventContractor = new();
            SplashScreen = new();
            SplashScreen.OnEndReached += EndSplashScreen;
        }

        protected override void OnLoad()
        {
            base.OnLoad();
            QuadData.SetQuadShader();
            Artist.Initialize();
            Artist.SetResolution(ClientSize.X, ClientSize.Y);
            
            UpdateFrequency = 60;
            // VSync = VSyncMode.Off;

            SplashScreen.Start();
        }

        private void EndSplashScreen()
        {
            SplashScreen.OnEndReached -= EndSplashScreen;
            //TODO: Load main menu / start of game
        }

        protected override void OnClosing(CancelEventArgs e)
        {
            EventContractor.EngineContractsEnabled = true;
            EventContractor.CallContracts(ContractInfo.QuitInfo);
            // Phone.Quit();
            HasQuit = true;
            LastUpdateCall.Stop();
            OmniSonus.Terminate();
            base.OnClosing(e);
        }

        protected override void OnFramebufferResize(FramebufferResizeEventArgs e)
        {
            base.OnFramebufferResize(e);
            Artist.SetResolution(e.Width, e.Height);
        }

        protected override void OnUpdateFrame(FrameEventArgs args)
        {
            LastUpdateCall.Start();
            base.OnUpdateFrame(args);
            Chronos.UpdateDeltaTime(Convert.ToSingle(args.Time));
            Input.UpdateInputState(KeyboardState, MouseState);

#if DEBUG
            if (Input.IsKeyDown(Keys.F10))
                Console.Clear();

            if (_reloadShadersCombo.FirstHoldSecondPressed())
            {
                ProgramFuncs.RetrieveDataFiles();
                Artist.TriggerAllShadersReload();
            }
#else
            if (_reloadShadersCombo.FirstHoldSecondPressed())
                Artist.TriggerAllShadersReload();
#endif
            if (Input.KeyJustPressed(Keys.F11))
            {
                switch (WindowState)
                {
                    case WindowState.Fullscreen:
                        WindowState = WindowState.Maximized;
                        break;
                    default:
                        WindowState = WindowState.Fullscreen;
                        break;
                }
            }
            EventContractor.EngineContractsEnabled = true;
            EventContractor.CallContracts(ContractInfo.UpdateInfo);
            // Phone.Update();
            LastUpdateCall.Restart();
        }
        protected override void OnRenderFrame(FrameEventArgs args)
        {
            base.OnRenderFrame(args);
            if (HasQuit)
                return;
            EventContractor.EngineContractsEnabled = true;
            // EventContractor.CallContracts(ContractInfo.DrawInfo);
            // Phone.Draw();
            Artist.DrawFrame(args);
            SwapBuffers();
        }
    }
}
