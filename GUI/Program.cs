using Avalonia.Remote.Protocol.Input;
using CrossPlatformDrawer;
using CrossPlatformDrawer.Shapes;
using SkiaSharp;
using System;


namespace CrossoutCalc
{
    class Program
    {
        static void Main(string[] args)
        {
            
            CPDrawer drawer = new CPDrawer(400, 400, false);
            drawer.BackgroundColor = SKColors.White;
            drawer.ShowFPS = true;
            Topbar(drawer);
            mouse(drawer);

            Console.ReadLine();
        }
        static void Topbar(CPDrawer drawer)
        {
            var TopbarGroup = drawer.AddGroup(0, 0);
            var TopbarRect = new CRectangle(0, 0, 400, 50, SKColors.LightGray);

            TopbarGroup.Add(TopbarRect);
            return;
        }
        static void mouse(CPDrawer drawer)
        {
            drawer.MouseMove += (point, drawer) =>
            {
                Console.WriteLine($"Mouse at: {point.X}, {point.Y}");
                drawer.Render();
            };
            
        }
        void Draw(CPDrawer drawer)
        {

            drawer.Render();
        }
    }
}