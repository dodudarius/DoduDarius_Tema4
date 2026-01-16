using OpenTK;
using OpenTK.Graphics.OpenGL;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;

namespace Tema04
{
    public class MassiveObject
    {
        private const string FILENAME = "assets/slime.obj";
        private const int FACTOR_SCALARE_IMPORT = 100;

        private List<Vector3> coordsList;
        private bool visibility;
        private readonly Color meshColor;
        private bool hasError;

        public MassiveObject(Color col)
        {
            meshColor = col;

            try
            {
                coordsList = LoadFromObjFile(FILENAME);

                if (coordsList.Count == 0)
                {
                    Console.WriteLine("Crearea obiectului a esuat: obiect negasit/coordonate lipsa!");
                    hasError = true;
                    return;
                }

                visibility = false; // keep as original behavior
                hasError = false;

                Console.WriteLine("Obiect 3D incarcat - " + coordsList.Count + " vertexuri disponibile!");
            }
            catch
            {
                Console.WriteLine("ERROR: assets file <" + FILENAME + "> is missing!!!");
                hasError = true;
            }
        }

        public void ToggleVisibility()
        {
            if (!hasError) visibility = !visibility;
        }

        public void Draw()
        {
            if (hasError || !visibility) return;

            GL.Color3(meshColor);
            GL.Begin(PrimitiveType.Triangles);
            foreach (var vert in coordsList)
                GL.Vertex3(vert);
            GL.End();
        }

        private List<Vector3> LoadFromObjFile(string fname)
        {
            List<Vector3> vlc3 = new List<Vector3>();

            foreach (var line in File.ReadLines(fname))
            {
                var t = line.Trim();
                if (t.Length <= 2) continue;

                // vertex line: "v x y z"
                if (t.StartsWith("v "))
                {
                    string[] block = t.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                    if (block.Length == 4)
                    {
                        float xval = float.Parse(block[1].Trim()) * FACTOR_SCALARE_IMPORT;
                        float yval = float.Parse(block[2].Trim()) * FACTOR_SCALARE_IMPORT;
                        float zval = float.Parse(block[3].Trim()) * FACTOR_SCALARE_IMPORT;

                        vlc3.Add(new Vector3((int)xval, (int)yval, (int)zval));
                    }
                }
            }

            return vlc3;
        }
    }
}
