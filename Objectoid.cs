using OpenTK;
using OpenTK.Graphics.OpenGL;
using System.Collections.Generic;
using System.Drawing;

namespace Tema04
{
    class Objectoid
    {
        private bool visibility;
        private Color color;
        private List<Vector3d> coordList;
        private readonly Randomizer rando;

        private const double GRAVITY_OFFSET = 1.0;

        public Objectoid(bool gravity_status)
        {
            rando = new Randomizer();

            visibility = true;

            // palette color (nicer than full random)
            color = rando.RandomPaletteColor();

            coordList = new List<Vector3d>();

            int size_offset = rando.RandomInt(3, 7);
            int height_offset = rando.RandomInt(40, 60);
            int radial_offset = rando.RandomInt(5, 15);

            coordList.Add(new Vector3d(0 * size_offset + radial_offset, 0 * size_offset + height_offset, 1 * size_offset + radial_offset));
            coordList.Add(new Vector3d(0 * size_offset + radial_offset, 0 * size_offset + height_offset, 0 * size_offset + radial_offset));
            coordList.Add(new Vector3d(1 * size_offset + radial_offset, 0 * size_offset + height_offset, 1 * size_offset + radial_offset));
            coordList.Add(new Vector3d(1 * size_offset + radial_offset, 0 * size_offset + height_offset, 0 * size_offset + radial_offset));
            coordList.Add(new Vector3d(1 * size_offset + radial_offset, 1 * size_offset + height_offset, 1 * size_offset + radial_offset));
            coordList.Add(new Vector3d(1 * size_offset + radial_offset, 1 * size_offset + height_offset, 0 * size_offset + radial_offset));
            coordList.Add(new Vector3d(0 * size_offset + radial_offset, 1 * size_offset + height_offset, 1 * size_offset + radial_offset));
            coordList.Add(new Vector3d(0 * size_offset + radial_offset, 1 * size_offset + height_offset, 0 * size_offset + radial_offset));
            coordList.Add(new Vector3d(0 * size_offset + radial_offset, 0 * size_offset + height_offset, 1 * size_offset + radial_offset));
            coordList.Add(new Vector3d(0 * size_offset + radial_offset, 0 * size_offset + height_offset, 0 * size_offset + radial_offset));
        }

        public void Draw()
        {
            if (!visibility) return;

            GL.Color3(color);
            GL.Begin(PrimitiveType.QuadStrip);
            foreach (var vert in coordList)
                GL.Vertex3(vert);
            GL.End();
        }

        public void UpdatePosition(bool gravityEnabled)
        {
            if (!gravityEnabled || !visibility) return;
            if (GroundCollision()) return;

            for (int i = 0; i < coordList.Count; i++)
                coordList[i] = new Vector3d(coordList[i].X, coordList[i].Y - GRAVITY_OFFSET, coordList[i].Z);
        }

        public bool GroundCollision()
        {
            foreach (Vector3d v in coordList)
            {
                if (v.Y <= 0)
                    return true;
            }
            return false;
        }

        public void ToggleVisibility() => visibility = !visibility;
    }
}
