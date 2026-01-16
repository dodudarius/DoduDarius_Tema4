using OpenTK;
using OpenTK.Graphics;
using OpenTK.Graphics.OpenGL;
using OpenTK.Input;
using System;
using System.Collections.Generic;
using System.Drawing;

namespace Tema04
{
    /// <summary>
    /// The graphic window. Contains the canvas (viewport to be draw).
    /// </summary>
    class Window3D : GameWindow
    {
        private KeyboardState previousKeyboard;
        private MouseState previousMouse;

        private readonly Randomizer rando;
        private readonly Axes ax;
        private readonly Grid grid;
        private readonly Camera3DIsometric cam;

        private bool displayMarker;
        private ulong updatesCounter;
        private ulong framesCounter;

        private MassiveObject objy;
        private readonly List<Objectoid> rainOfObjects;

        private bool gravityEnabled = true;

        // A dark, neutral background (easy on eyes).
        private readonly Color DEFAULT_BKG_COLOR = Color.FromArgb(18, 20, 24);

        public Window3D() : base(1280, 768, new GraphicsMode(32, 24, 0, 8))
        {
            VSync = VSyncMode.On;

            rando = new Randomizer();
            ax = new Axes();
            grid = new Grid();
            cam = new Camera3DIsometric();

            objy = new MassiveObject(Color.FromArgb(170, 120, 255)); // lavender-ish
            rainOfObjects = new List<Objectoid>();

            DisplayHelp();
            displayMarker = false;
            updatesCounter = 0;
            framesCounter = 0;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            GL.Enable(EnableCap.DepthTest);
            GL.DepthFunc(DepthFunction.Less);
            GL.Hint(HintTarget.PolygonSmoothHint, HintMode.Nicest);

            GL.ClearColor(DEFAULT_BKG_COLOR);
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            GL.ClearColor(DEFAULT_BKG_COLOR);
            GL.Viewport(0, 0, Width, Height);

            Matrix4 perspectiva = Matrix4.CreatePerspectiveFieldOfView(
                MathHelper.PiOver3,
                (float)Width / Height,
                1,
                1024);

            GL.MatrixMode(MatrixMode.Projection);
            GL.LoadMatrix(ref perspectiva);

            cam.SetCamera();
        }

        protected override void OnUpdateFrame(FrameEventArgs e)
        {
            base.OnUpdateFrame(e);
            updatesCounter++;

            if (displayMarker)
                TimeStampIt("update", updatesCounter.ToString());

            var currentKeyboard = Keyboard.GetState();
            var currentMouse = Mouse.GetState();

            if (currentKeyboard[Key.Escape])
                Exit();

            if (currentKeyboard[Key.H] && !previousKeyboard[Key.H])
                DisplayHelp();

            if (currentKeyboard[Key.R] && !previousKeyboard[Key.R])
            {
                GL.ClearColor(DEFAULT_BKG_COLOR);
                ax.Show();
                grid.Show();
                // optional: keep objects, or reset them
                // rainOfObjects.Clear();
            }

            if (currentKeyboard[Key.K] && !previousKeyboard[Key.K])
                ax.ToggleVisibility();

            if (currentKeyboard[Key.V] && !previousKeyboard[Key.V])
                grid.ToggleVisibility();

            if (currentKeyboard[Key.O] && !previousKeyboard[Key.O])
                objy.ToggleVisibility();

            if (currentKeyboard[Key.B] && !previousKeyboard[Key.B])
            {
                // Background from a nice palette, not full RGB noise.
                GL.ClearColor(rando.RandomPaletteColor());
            }

            // camera control (isometric mode)
            if (currentKeyboard[Key.W]) cam.MoveForward();
            if (currentKeyboard[Key.S]) cam.MoveBackward();
            if (currentKeyboard[Key.A]) cam.MoveLeft();
            if (currentKeyboard[Key.D]) cam.MoveRight();
            if (currentKeyboard[Key.Q]) cam.MoveUp();
            if (currentKeyboard[Key.E]) cam.MoveDown();

            // helper functions
            if (currentKeyboard[Key.L] && !previousKeyboard[Key.L])
                displayMarker = !displayMarker;

            if (currentKeyboard[Key.G] && !previousKeyboard[Key.G])
                gravityEnabled = !gravityEnabled;

            if (currentMouse[MouseButton.Left] && !previousMouse[MouseButton.Left])
                rainOfObjects.Add(new Objectoid(gravityEnabled));

            if (currentMouse[MouseButton.Right] && !previousMouse[MouseButton.Right])
                rainOfObjects.Clear();

            // update physics
            foreach (var obj in rainOfObjects)
                obj.UpdatePosition(gravityEnabled);

            previousKeyboard = currentKeyboard;
            previousMouse = currentMouse;
        }

        protected override void OnRenderFrame(FrameEventArgs e)
        {
            base.OnRenderFrame(e);
            framesCounter++;

            if (displayMarker)
                TimeStampIt("render", framesCounter.ToString());

            GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);

            grid.Draw();
            ax.Draw();
            objy.Draw();

            foreach (var obj in rainOfObjects)
                obj.Draw();

            SwapBuffers();
        }

        private void DisplayHelp()
        {
            Console.WriteLine("\n MENIU");
            Console.WriteLine(" (H) - meniul");
            Console.WriteLine(" (ESC) - parasire aplicatie");
            Console.WriteLine(" (K) - schimbare vizibilitate sistem de axe");
            Console.WriteLine(" (R) - reseteaza scena la valori implicite");
            Console.WriteLine(" (B) - schimbare culoare de fundal (paleta)");
            Console.WriteLine(" (V) - schimbare vizibilitate linii grid");
            Console.WriteLine(" (O) - toggle obiect importat");
            Console.WriteLine(" (W,A,S,D) - deplasare camera (izometric)");
            Console.WriteLine(" (Q,E) - deplasare camera sus/jos");
            Console.WriteLine(" (G) - toggle gravitatie");
            Console.WriteLine(" (Mouse Left Click) - adauga obiect");
            Console.WriteLine(" (Mouse Right Click) - sterge toate obiectele");
        }

        private void TimeStampIt(string source, string counter)
        {
            string dt = DateTime.Now.ToString("hh:mm:ss.ffff");
            Console.WriteLine(" TSTAMP from <" + source + "> on iteration <" + counter + ">: " + dt);
        }
    }
}
