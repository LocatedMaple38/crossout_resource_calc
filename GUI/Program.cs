using Avalonia.Remote.Protocol.Input;
using CrossPlatformDrawer;
using SkiaSharp;
using System;

namespace CrossoutCalc
{
	class Program
	{
		static string[] cat = {"wepons", "movement", "hardwaer", "cabin", "cart"};
		static CPDrawer drawer = new CPDrawer(400, 400, false);
		
		static void Main(string[] args)
		{
			drawer.BackgroundColor = SKColors.White;
			Topbar();
			mouse();
			Console.ReadLine();
		}

		static void Topbar()
		{
			var TopbarGroup = drawer.AddGroup(0, 0);
			drawer.AddRectangle(0, 0, 400, 50, SKColors.LightGray);
			for (int i = 0; i < cat.Length; i++){
                                drawer.AddRectangle(5+(50*i), 5, 40, 40, SKColors.White);
                        }	
			//TopbarGroup.Add(TopbarRect);
			return;
		}

		static void mouse()
		{
			drawer.MouseLeftClick += (point, draer) =>
			{
				Console.WriteLine($"pos: {point.X}, {point.Y}");
				
				for (int i = 0; i < cat.Length; i++)
				{
					if(point.X >= (5+(50*i)) && point.X >= 40 && point.Y >= 5 && point.Y <= 40)
					{
						drawer.AddRectangle(5+(50*i), 5, 40, 40, SKColors.Red);
					}
				}
			};
		}

		void Draw()
		{

		}
	}
}
