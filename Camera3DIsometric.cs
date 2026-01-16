using OpenTK;
using OpenTK.Graphics.OpenGL;

namespace Tema04
{
    class Camera3DIsometric
    {
        private Vector3 eye;
        private Vector3 target;
        private Vector3 up_vector;

        private const int MOVEMENT_UNIT = 1;

        public Camera3DIsometric()
        {
            eye = new Vector3(200, 175, 25);
            target = new Vector3(0, 25, 0);
            up_vector = new Vector3(0, 1, 0);
        }

        public void SetCamera()
        {
            Matrix4 camera = Matrix4.LookAt(eye, target, up_vector);
            GL.MatrixMode(MatrixMode.Modelview);
            GL.LoadMatrix(ref camera);
        }

        private void Translate(Vector3 delta)
        {
            eye += delta;
            target += delta;
            SetCamera();
        }

        public void MoveRight() => Translate(new Vector3(0, 0, -MOVEMENT_UNIT));
        public void MoveLeft() => Translate(new Vector3(0, 0, MOVEMENT_UNIT));
        public void MoveForward() => Translate(new Vector3(-MOVEMENT_UNIT, 0, 0));
        public void MoveBackward() => Translate(new Vector3(MOVEMENT_UNIT, 0, 0));
        public void MoveUp() => Translate(new Vector3(0, MOVEMENT_UNIT, 0));
        public void MoveDown() => Translate(new Vector3(0, -MOVEMENT_UNIT, 0));
    }
}
