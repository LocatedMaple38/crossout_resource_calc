using Avalonia.Remote.Protocol.Input;
using CrossPlatformDrawer;
using CrossPlatformDrawer.Shapes;
using SkiaSharp;
using System;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;

namespace GUI
{
	class Program
	{
		static void Main()
		{
			CPDrawer drawer = new(400, 400, false, default);
			int topbar_height = 50;
			drawer.BackgroundColor = SKColors.White;
            Rareaty(topbar_height, drawer); // Draw the rarity sections
            Topbar(drawer, topbar_height); // Draw the top bar with categories
			
			Console.ReadLine();

		}

		static void Topbar(CPDrawer drawer, int topbar_height)
		{
			string[] Root_categories = ["weapons", "movement", "hardwaer", "cabin", "cart"];
			bool[] Root_categories_selected = new bool[Root_categories.Length];
			Root_categories_selected[0] = true; // Default selection for the first category
			
			string[] weapons = ["machinegun", "shotgun", "autocannon", "cannon", "rocket", "Grenade Launcher", "Energy Weapon", "Crossbow", "Melee Weapon", "Flame Weapon", "Cryogenic Weapon", "Minelayers", "Disk Launchers", "Drones", "Uncategorized Weapons"];
			
			Mouse_root_cat(drawer, Root_categories, Root_categories_selected);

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
					DrawItem(drawer, weapons, topbar_height);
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

		static void Rareaty(int topbar_height, CPDrawer drawer)
		{
			CRectangle[] rec = new CRectangle[5];
			var rareatyGroup = drawer.AddGroup(0, topbar_height);
			string[] color_rgb = ["#ffffff", "#0066cc", "#32cac8", "#b900ff", "#ff6600", "#f74120"];
			for (int i = 0; i < rec.Length; i++){
				rec[i] = new CRectangle(0, topbar_height*(1+i), drawer.Width, topbar_height, SKColor.Parse(color_rgb[i]));
				rareatyGroup.Add(rec[i]);
			}
			drawer.Render();
			return;
		}

		static void Mouse_root_cat(CPDrawer drawer, string[] Root_categories, bool[] Root_categories_selected)
		{
			drawer.MouseLeftClick += (point, draer) =>
			{				
				if(point.X >= 5 && point.X <= 245 && point.Y >= 5 && point.Y <= 45)
				{	
					for (int i = 0; i < Root_categories.Length; i++)
					{
						if(point.X >= 5 + (50 * i) && point.X <= 5 + (50 * i) + 40 && point.Y >= 5 && point.Y <= 45)
						{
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
		//static void Draw(CPDrawer drawer)
		//{
		//	int x, y;
		//	for (int i = 0; i < strings.Length; i++)
		//	{
		//		switch (strings[i])
		//		{
		//			case strings[i] when strings[i].StartsWith("class="):
		//				switch (strings[i].Substring(6))
		//				{
		//					case "special":

		//						break;
		//					case "epic":
		//						drawer.AddText("Epic Weapon", 10, 10, 20, SKColors.Black);
		//						break;
		//					case "legendary":
		//						drawer.AddText("Legendary Weapon", 10, 10, 20, SKColors.Black);
		//						break;
		//					case "reclic":
		//						break;
		//				}
		//				break;
		//			default:
		//				// Handle other cases
		//				break;
		//		}
		//	}
		//}

		static void DrawItem(CPDrawer drawer, string[] weapons, int topbar_height)
		{

            string item = $"{Directory.GetParent(Directory.GetCurrentDirectory())}/item";
			Console.WriteLine(item);
			
			string[] files = Directory.GetFiles(item, "*.txt");
            for (int i = 0; i < files.Length; i++)
			{
				int x = 0, y = 0;
                string[] s = File.ReadAllLines(files[i]);
				Console.WriteLine(files[i]);
				Console.WriteLine(Path.GetFileNameWithoutExtension(files[i]));
				for (int a = 0; a < s.Length; a++)
				{
					if(s[a].StartsWith("class="))
					{
						Console.WriteLine(s[a]);
						s[a] = s[a][6..];
						Console.WriteLine(s[a]);
						switch (s[a])
						{
							case "common":
								y = topbar_height * 2;
                                break;
							case "rare":
								y = topbar_height * 3;
								break;
							case "special":
								y = topbar_height * 4;
								break;
							case "epic":
								y = topbar_height * 5;
								break;
							case "legendary":
								y = topbar_height * 6;
								break;
							case "relic":
								y = topbar_height * 7;
								break;
							default:
								y = 600;
								break;
						}
					}
					else if (s[a].StartsWith("cat="))
					{
						s[a] = s[a][4..];
						for (int g = 0; g < weapons.Length; x++)
						{
							if(s[a] == weapons[g])
							{
								x = g * (100 + weapons[g].Length);
							}
						}
                        
                        Console.WriteLine(s[a]);
                    }
                    drawer.AddImage($"{Directory.GetParent(Directory.GetCurrentDirectory())}/images/{Path.GetFileNameWithoutExtension(files[i])}.png", x, y, topbar_height, topbar_height);

                }
			}
        }
    }
}
