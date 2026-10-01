using CrossPlatformDrawer;
using CrossPlatformDrawer.Shapes;
using HarfBuzzSharp;
using SkiaSharp;

namespace CPDrawerDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            CPDrawer drawer = new CPDrawer(400, 400);
            drawer.ContinuousUpdate = false;
            drawer.BackgroundColor = SKColors.White;
            Topbar(drawer);
            drawer.Render();


            Console.ReadLine();
        }
        static void Topbar(CPDrawer drawer)
        {
            var TopbarGroup = drawer.AddGroup(0, 0);
            var TopbarRect = new CRectangle(0, 0, 400, 50, SKColors.LightGray);

            TopbarGroup.Add(TopbarRect);
            return;
        }
    }
}