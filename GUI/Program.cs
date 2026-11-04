using Avalonia.Remote.Protocol.Input;
using CrossPlatformDrawer;
using CrossPlatformDrawer.Shapes;
using SkiaSharp;
using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;

namespace CrossoutCalc
{
	class Program
	{
		static void Main(string[] args)
		{
			CPDrawer drawer = new CPDrawer(400, 400, false);
			int topbar_height = 50;
			drawer.BackgroundColor = SKColors.White;
			Topbar(drawer, topbar_height); // Draw the top bar with categories
			rareaty(topbar_height, drawer); // Draw the rarity sections
			Console.ReadLine();

		}

		static void Topbar(CPDrawer drawer, int topbar_height)
		{
			string[] Root_categories = { "weapons", "movement", "hardwaer", "cabin", "cart"};
			bool[] Root_categories_selected = new bool[Root_categories.Length];
			Root_categories_selected[0] = true; // Default selection for the first category
			
			string[] weapons = {"machinegun", "shotgun", "autocannon", "cannon", "rocket", "Grenade Launcher", "Energy Weapon", "Crossbow", "Melee Weapon", "Flame Weapon", "Cryogenic Weapon", "Minelayers", "Disk Launchers", "Drones", "Uncategorized Weapons"};
			
			mouse_root_cat(drawer, Root_categories, Root_categories_selected);

			CRectangle[] rec = new CRectangle[Root_categories.Length];
			var TopbarGroup = drawer.AddGroup(0, 0);
			var back = new CRectangle(0, 0, 400, topbar_height, SKColors.LightGray);
			TopbarGroup.Add(back);
			
			
			for (int i = 0; i < Root_categories.Length; i++){
				if (i == 0){
					rec[i] = new CRectangle(5+(50*0), 5, 40, 40, SKColors.Red);
				}
				else
				{
					rec[i] = new CRectangle(5 + (50*i), 5, 40, 40, SKColors.White);
				}
				TopbarGroup.Add(rec[i]);
			}

			switch (Root_categories_selected)
			{
				case bool[] selected when selected[0] == true:
					drawer.AddRectangle(0, topbar_height, drawer.Width, topbar_height * 2, SKColors.LightGray);
					DrawItem(drawer);
					for (int i = 0; i < weapons.Length; i++)
					{
						drawer.AddText(weapons[i], 10, i * (100 + weapons[i].Length), topbar_height * 2, SKColors.Black);
					}

					break;
				case bool[] selected when selected[1] == true:
					drawer.AddRectangle(0, topbar_height, drawer.Width, topbar_height * 3, SKColors.LightGray);
					Console.WriteLine("Selected category: movement");
					break;
				case bool[] selected when selected[2] == true:
					drawer.AddRectangle(0, topbar_height, drawer.Width, topbar_height * 2, SKColors.LightGray);		
					Console.WriteLine("Selected category: hardwaer");
					break;
				case bool[] selected when selected[3] == true:
					drawer.AddRectangle(0, topbar_height, drawer.Width, topbar_height * 2, SKColors.LightGray);
					Console.WriteLine("Selected category: cabin");
					break;
				case bool[] selected when selected[4] == true:
					drawer.AddRectangle(0, topbar_height, drawer.Width, topbar_height * 2, SKColors.LightGray);
					Console.WriteLine("Selected category: cart");
					break;
				default:
					Console.WriteLine("No category selected.");
					break;
			}
			drawer.Render();
			return;
		}

		static void rareaty(int topbar_height, CPDrawer drawer)
		{
			CRectangle[] rec = new CRectangle[5];
			var rareatyGroup = drawer.AddGroup(0, topbar_height);
			string[] color_rgb = {"#ffffff", "#0066cc", "#32cac8", "#b900ff", "#ff6600", "#f74120"};
			for (int i = 0; i < rec.Length; i++){
				rec[i] = new CRectangle(0, topbar_height*(1+i), drawer.Width, topbar_height, SKColor.Parse(color_rgb[i]));
				rareatyGroup.Add(rec[i]);
			}
			drawer.Render();
			return;
		}

		static void mouse_root_cat(CPDrawer drawer, string[] Root_categories, bool[] Root_categories_selected)
		{
			drawer.MouseLeftClick += (point, draer) =>
			{
				Console.WriteLine($"pos: {point.X}, {point.Y}");
				
				if(point.X >= 5 && point.X <= 245 && point.Y >= 5 && point.Y <= 45)
				{	
					for (int i = 0; i < Root_categories.Length; i++)
					{
						if(point.X >= 5 + (50 * i) && point.X <= 5 + (50 * i) + 40 && point.Y >= 5 && point.Y <= 45)
						{
							Console.WriteLine($"{5+50*i}, {point.X}");
							Console.WriteLine($"{Root_categories[i]}");
							Root_categories_selected[i] = true;
							drawer.AddRectangle(5+(50*i), 5, 40, 40, SKColors.Red);
						} else {
							drawer.AddRectangle(5+(50*i), 5, 40, 40, SKColors.White);
						}
					}
				}
			};
			drawer.Render();
		}
		static void Draw(CPDrawer drawer)
		{
			
		}

		static void DrawItem(CPDrawer drawer)
		{
			string[] items = Directory.GetFiles("../Items/");
			for (int i = 0; i < items.Length; i++)
            {
				Console.WriteLine(items[i]);
            }
            
        }
	}
}
