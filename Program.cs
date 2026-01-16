using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tema04
{
    internal class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            using (var window = new Window3D())
            {
                window.Run(60.0);
            }
        }
    }
}
