using Raylib_cs;
using System;

namespace ShadersApp
{
    class Program
    {
        const string WindowTitle = "Hello, shaders!";

        static Program()
        {
            Raylib.SetConfigFlags(ConfigFlags.ResizableWindow);
        }

        [System.STAThread]
        public static void Main(string[] args)
        {
            Raylib.InitWindow(800, 480, WindowTitle);
            Raylib.SetTargetFPS(60);
            
            while (!Raylib.WindowShouldClose())
            {
                var time = Raylib.GetTime();
                double lastTime = 0d;

                if (Math.Truncate(time) > lastTime)
                {
                    string extraTitle = new string('!', (int)Math.Truncate(time));
                    Raylib.SetWindowTitle(WindowTitle + extraTitle);
                    lastTime = Math.Truncate(time);
                }

                Raylib.BeginDrawing();
                Raylib.ClearBackground(Color.Black);

                Raylib.DrawFPS(10, 10);
                Raylib.DrawText($"Time: {time:F2}", 10, 30, 18, Color.White);

                Raylib.EndDrawing();
            }

            Raylib.CloseWindow();
        }
    }
}