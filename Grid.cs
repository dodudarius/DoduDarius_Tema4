using OpenTK.Graphics.OpenGL;
using System.Drawing;

namespace Tema04
{
    class Grid
    {
        private readonly Color colorisation;
        private bool visibility;

        // slightly transparent-like feel via darker gray (OpenGL fixed pipeline Color3 ignores alpha)
        private readonly Color GRIDCOLOR = Color.FromArgb(90, 95, 105);

        private const int GRIDSTEP = 10;
        private const int UNITS = 50;
        private const int POINT_OFFSET = GRIDSTEP * UNITS;
        private const int MICRO_OFFSET = 1;

        public Grid()
        {
            colorisation = GRIDCOLOR;
            visibility = true;
        }

        public void Show() => visibility = true;
        public void Hide() => visibility = false;
        public void ToggleVisibility() => visibility = !visibility;

        public void Draw()
        {
            if (!visibility) return;

            GL.LineWidth(1.0f);
            GL.Begin(PrimitiveType.Lines);
            GL.Color3(colorisation);

            for (int i = -GRIDSTEP * UNITS; i <= GRIDSTEP * UNITS; i += GRIDSTEP)
            {
                // XZ plane: parallel with Oz
                GL.Vertex3(i + MICRO_OFFSET, 0, POINT_OFFSET);
                GL.Vertex3(i + MICRO_OFFSET, 0, -POINT_OFFSET);

                // XZ plane: parallel with Ox
                GL.Vertex3(POINT_OFFSET, 0, i + MICRO_OFFSET);
                GL.Vertex3(-POINT_OFFSET, 0, i + MICRO_OFFSET);
            }

            GL.End();
        }
    }
}
