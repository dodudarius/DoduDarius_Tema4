using System.Drawing;
using OpenTK.Graphics.OpenGL;

namespace Tema04
{
    /// <summary>
    /// Renders an XYZ coordinates system for the 3D scene.
    /// </summary>
    class Axes
    {
        private bool myVisibility;
        private const int AXIS_LENGTH = 75;

        // Softer colors than pure Red/Green/Blue.
        private static readonly Color AxisX = Color.FromArgb(255, 120, 120);
        private static readonly Color AxisY = Color.FromArgb(120, 255, 170);
        private static readonly Color AxisZ = Color.FromArgb(120, 170, 255);

        public Axes()
        {
            myVisibility = true;
        }

        public void Draw()
        {
            if (!myVisibility) return;

            GL.LineWidth(2.0f);
            GL.Begin(PrimitiveType.Lines);

            GL.Color3(AxisX);
            GL.Vertex3(0, 0, 0);
            GL.Vertex3(AXIS_LENGTH, 0, 0);

            GL.Color3(AxisY);
            GL.Vertex3(0, 0, 0);
            GL.Vertex3(0, AXIS_LENGTH, 0);

            GL.Color3(AxisZ);
            GL.Vertex3(0, 0, 0);
            GL.Vertex3(0, 0, AXIS_LENGTH);

            GL.End();
            GL.LineWidth(1.0f);
        }

        public void Show() => myVisibility = true;
        public void Hide() => myVisibility = false;
        public void ToggleVisibility() => myVisibility = !myVisibility;
    }
}
