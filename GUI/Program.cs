using Avalonia.Remote.Protocol.Input;
using CrossPlatformDrawer;
using CrossPlatformDrawer.Shapes;
using SkiaSharp;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Drawing;
using System.IO;
using System.Net.Security;
using System.Runtime.CompilerServices;
using System.Security;
using System.Security.Cryptography.X509Certificates;
using System.Xml;

namespace GUI
{
    class Program
    {
        // Key: Item file name (e.g. "Vector"), Value: Its parsed stats and resource costs
        static Dictionary<string, ItemData> ItemRegistry = new(StringComparer.OrdinalIgnoreCase);

        // Move scrolling variables to class level so both Topbar and DrawItem can see them
        static int scrollOffsetX = 0;
        static int scrollOffsetY = 0;
        static int maxScrollX = 0;
        static int maxScrollY = 0;

        public class ResourceBill
        {
            public int Scrap { get; set; }
            public int Copper { get; set; }
            public int Wire { get; set; }
            public int Plastic { get; set; }
            public int Ore { get; set; }
            public int Coin { get; set; }
        }

        public struct LayoutBounds
        {
            public int[] MaxItemCounts { get; set; }
            public int TotalContentWidth { get; set; }
            public int TotalContentHeight { get; set; }
        }

        public class ItemData
        {
            public string Name { get; set; } = "";
            public string Class { get; set; } = "";
            public string Cat { get; set; } = "";

            // Crafting Resources
            public int Scrap { get; set; }
            public int Copper { get; set; }
            public int Wire { get; set; }
            public int Plastic { get; set; }
            public int Ore { get; set; }
            public int Coin { get; set; }

            // Item Sp[]ecifications / Stats
            public string Fac { get; set; } = "";
            public int Add { get; set; }
            public int Ammo { get; set; }
            public int Mass { get; set; }
            public int Energy { get; set; }
            public int Acc { get; set; }
            public int Range { get; set; }
            public int Fire { get; set; }
            public int Hit { get; set; }
            public List<RecipeComponent> Recipe { get; set; } = new List<RecipeComponent>();
        }

        public class RecipeComponent
        {
            public string ItemName { get; set; } = "";
            public int Quantity { get; set; }
        }

        static void Main()
        {
            CPDrawer drawer = new(400, 400, false, default);
            int topbar_height = 50;
            drawer.BackgroundColor = SKColors.White;
            // PopItems(drawer, topbar_height);
            Rarity(topbar_height, drawer);
            Topbar(drawer, topbar_height);

            Console.ReadLine();
        }

            
        // static void PopItems(drawer, topbar_height);

        static void Topbar(CPDrawer drawer, int topbar_height)
        {
            Dictionary<string, string[]> categories = new()
            {
                {
                    "weapons",
                    ["Machine gun", "Shotgun", "Autocannon", "Cannon", "Rocket", "Grenade Launcher", "Energy Weapon", "Crossbow", "Melee Weapon", "Flame Weapon", "Cryogenic Weapon", "Minelayers", "Disk Launchers", "Drones", "Uncategorized Weapons"]
                },
                {
                    "movement",
                    ["Wheels", "Tracks", "Hovers", "Mechanical Legs", "Robotic Legs", "Augers", "Rolling-based", "Air cushions", "Rotors"]
                },
                {
                    "hardware",
                    ["Special modules", "Power nodes", "Stealth", "Radars", "Scopes", "Spread stabilizers", "Structure fortifiers", "Generators", "Engines", "Boosters", "Coolers", "Ammunition", "Recharge Boosters"]
                },
                {
                    "cabin",
                    ["Light", "Medium", "Heavy"]
                },
                {
                    "cart",
                    ["Structural", "Decor"]
                }
            };

            string[] root_categories = [.. categories.Keys];
            string selected_category = "weapons";

            drawer.AddRectangle(0, 0, drawer.Width, topbar_height, SKColors.LightGray);
            for (int i = 0; i < root_categories.Length; i++)
            {
                SKColor btnColor = (root_categories[i] == selected_category) ? SKColors.Red : SKColors.White;
                drawer.AddRectangle(5 + (50 * i), 5, 40, 40, btnColor);
            }
            RenderSelectedCategoryContent();

            void RenderSelectedCategoryContent()
            {
                scrollOffsetX = ((scrollOffsetX < 0) ? 0 : scrollOffsetX);

                if (!categories.TryGetValue(selected_category, out string[]? activeSubcategories) || activeSubcategories == null) return;

                Rarity(topbar_height, drawer);
                drawer.AddRectangle(0, 0, 400, topbar_height, SKColors.LightGray);
                for (int i = 0; i < root_categories.Length; i++)
                {
                    SKColor btnColor = (root_categories[i] == selected_category) ? SKColors.Red : SKColors.White;
                    drawer.AddRectangle(5 + (50 * i), 5, 40, 40, btnColor);
                }
                LayoutBounds bounds = DrawItem(drawer, activeSubcategories, topbar_height);
                int[] max_item_counts = bounds.MaxItemCounts;

                // Update dynamic bounds scrolling limits reactively
                maxScrollX = Math.Max(0, bounds.TotalContentWidth - drawer.Width);
                maxScrollY = Math.Max(0, bounds.TotalContentHeight - drawer.Height);

                scrollOffsetX = Math.Clamp(scrollOffsetX, 0, maxScrollX);
                scrollOffsetY = Math.Clamp(scrollOffsetY, 0, maxScrollY);

                int currentXMarker = 10;
                int graphicItemSizeWithPadding = topbar_height + 10;

                for (int i = 0; i < activeSubcategories.Length; i++)
                {
                    int textLabelColumnWidth = 120 + (activeSubcategories[i].Length * 4);
                    int maxGraphicWidthOccupied = max_item_counts[i] * graphicItemSizeWithPadding;
                    int totalAllocatedColumnWidth = Math.Max(textLabelColumnWidth, maxGraphicWidthOccupied);

                    // Apply horizontal shift boundary logic to title texts
                    drawer.AddText(activeSubcategories[i], 12, currentXMarker - scrollOffsetX, (topbar_height * 2) - 15, SKColors.Black);
                    currentXMarker += totalAllocatedColumnWidth;
                }
                // Console.WriteLine(scrollOffsetX);
                drawer.Render();
            }

            drawer.MouseLeftClick += (point, drwr) =>
            {
                Console.WriteLine($"x: {point.X}, y: {point.Y}");
                if (point.Y >= 5 && point.Y <= 45)
                {
                    bool selectionChanged = false;
                    for (int i = 0; i < root_categories.Length; i++)
                    {
                        int btnLeft = 5 + (50 * i);
                        int btnRight = btnLeft + 40;

                        if (point.X >= btnLeft && point.X <= btnRight)
                        {
                            selected_category = root_categories[i];
                            selectionChanged = true;
                        }
                    }

                    if (selectionChanged)
                    {
                        scrollOffsetX = 0;
                        scrollOffsetY = 0;

                        drawer.AddRectangle(0, 0, 400, topbar_height, SKColors.LightGray);
                        for (int i = 0; i < root_categories.Length; i++)
                        {
                            SKColor btnColor = (root_categories[i] == selected_category) ? SKColors.Red : SKColors.White;
                            drawer.AddRectangle(5 + (50 * i), 5, 40, 40, btnColor);
                        }
                        
                        RenderSelectedCategoryContent();
                    }
                }
            };

            drawer.MouseScroll += (delta, drwr) =>
            {
                int scrollSpeed = 30;


                if (selected_category != "cart")
                {
                    scrollOffsetX = scrollOffsetX + (Convert.ToInt32(delta) * scrollSpeed);
                }
                else
                {
                    scrollOffsetY = scrollOffsetY + (Convert.ToInt32(delta) * scrollSpeed);
                }

                drwr.Clear();
                Rarity(topbar_height, drwr);
                RenderSelectedCategoryContent();
            };



        }

        static void Rarity(int topbar_height, CPDrawer drawer)
        {
            CRectangle[] rec = new CRectangle[6]; // Adjusted size to match 6 color options
            var rarityGroup = drawer.AddGroup(0, topbar_height);
            string[] color_rgb = ["#ffffff", "#0066cc", "#32cac8", "#b900ff", "#ff6600", "#f74120"];
            for (int i = 0; i < rec.Length; i++)
            {
                rec[i] = new CRectangle(0, topbar_height * (1 + i) - scrollOffsetY, drawer.Width, topbar_height, SKColor.Parse(color_rgb[i]));
                rarityGroup.Add(rec[i]);
            }
            drawer.AddRectangle(0, topbar_height, drawer.Width, topbar_height, SKColors.LightGray);
            drawer.Render();
        }

        static LayoutBounds DrawItem(CPDrawer drawer, string[] cat_sub, int topbar_height)
        {
            int[] max_item_counts = new int[cat_sub.Length];
            int[,] cat_sub_offset = new int[6, cat_sub.Length];

            int maxPixelXReached = drawer.Width;
            int maxPixelYReached = drawer.Height;

            string? item = null;

            if (OperatingSystem.IsWindows())
            {
                try
                {
                    var currentDir = Directory.GetParent(Directory.GetCurrentDirectory());
                    if (currentDir != null && currentDir.Parent != null && currentDir.Parent.Parent != null)
                    {
                        item = Path.Combine(currentDir.Parent.Parent.FullName, "Item");
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Unable to access folder: {ex.Message}", "Permisions");
                    throw;
                }
            }
            else if (OperatingSystem.IsLinux())
            {
                try
                {
                    item = Path.Combine(Directory.GetCurrentDirectory(), "Item");
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Unable to access folder: {ex.Message}", "Permisions");
                    throw;
                }
            }

            if (item == null || !Directory.Exists(item))
            {
                Debug.WriteLine("Cannot find items directory", "DisallowNull");
                return new LayoutBounds { MaxItemCounts = max_item_counts, TotalContentWidth = maxPixelXReached, TotalContentHeight = maxPixelYReached };
            }

            List<string> files = new(Directory.GetFiles(item, "*.txt"));
            files.RemoveAll(file => string.Equals(Path.GetFileNameWithoutExtension(file), "preset", StringComparison.OrdinalIgnoreCase));
            
            for (int i = 0; i < files.Count; i++)
            {
                
                ItemData currentItem = new() { Name = Path.GetFileNameWithoutExtension(files[i]) };
                string[] lines = File.ReadAllLines(files[i]);
                foreach (string line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line) || !line.Contains('=')) continue;

                    string[] parts = line.Split('=', 2);
                    string key = parts[0].Trim().ToLower();
                    string val = parts[1].Trim();

                    if (string.IsNullOrEmpty(val)) continue;

                    switch (key)
                    {
                        case "class": currentItem.Class = val.ToLower(); break;
                        case "cat": currentItem.Cat = val; break;
                        case "fac": currentItem.Fac = val; break;
                        case "scrap": currentItem.Scrap = int.TryParse(val, out int scr) ? scr : 0; break;
                        case "copper": currentItem.Copper = int.TryParse(val, out int cop) ? cop : 0; break;
                        case "wire": currentItem.Wire = int.TryParse(val, out int wir) ? wir : 0; break;
                        case "plastic": currentItem.Plastic = int.TryParse(val, out int pla) ? pla : 0; break;
                        case "ore": currentItem.Ore = int.TryParse(val, out int oreg) ? oreg : 0; break;
                        case "coin": currentItem.Coin = int.TryParse(val, out int coi) ? coi : 0; break;
                        case "add":
                            if (val.Contains(','))
                            {
                                string[] componentParts = val.Split(',', 2);
                                string subItemName = componentParts[0].Replace(".txt", "").Trim();
                                int quantity = int.TryParse(componentParts[1].Trim(), out int qty) ? qty : 1;
                                currentItem.Recipe.Add(new RecipeComponent
                                {
                                    ItemName = subItemName,
                                    Quantity = quantity
                                });
                            }
                            break;
                        case "ammo": currentItem.Ammo = int.TryParse(val, out int am) ? am : 0; break;
			            //case "batt": currentItem.Battery = int.TryParse(val, out int batt) ? batt : 0; break;
                        case "mass": currentItem.Mass = int.TryParse(val, out int mas) ? mas : 0; break;
                        case "energy": currentItem.Energy = int.TryParse(val, out int en) ? en : 0; break;
                        case "acc": currentItem.Acc = int.TryParse(val, out int ac) ? ac : 0; break;
                        case "range": currentItem.Range = int.TryParse(val, out int ran) ? ran : 0; break;
                        case "fire": currentItem.Fire = int.TryParse(val, out int fi) ? fi : 0; break;
                        case "hit": currentItem.Hit = int.TryParse(val, out int ht) ? ht : 0; break;
                    }
                }
                int currentClassIndex = -1;
                int currentCatIndex = -1;
                int y = 0;
                switch (currentItem.Class)
                {
                    case "common": currentClassIndex = 0; y = topbar_height * 2; break;
                    case "rare": currentClassIndex = 1; y = topbar_height * 3; break;
                    case "special": currentClassIndex = 2; y = topbar_height * 4; break;
                    case "epic": currentClassIndex = 3; y = topbar_height * 5; break;
                    case "legendary": currentClassIndex = 4; y = topbar_height * 6; break;
                    case "relic": currentClassIndex = 5; y = topbar_height * 7; break;
                    default: y = 600; break;
                }
                for (int g = 0; g < cat_sub.Length; g++)
                {
                    if (string.Equals(currentItem.Cat.Trim(), cat_sub[g].Trim(), StringComparison.OrdinalIgnoreCase))
                    {
                        currentCatIndex = g;
                        break;
                    }
                }
                if (currentCatIndex != -1 && currentClassIndex != -1)
                {
                    cat_sub_offset[currentClassIndex, currentCatIndex]++;
                    if (max_item_counts[currentCatIndex] < cat_sub_offset[currentClassIndex, currentCatIndex])
                    {
                        max_item_counts[currentCatIndex] = cat_sub_offset[currentClassIndex, currentCatIndex];
                    }
                    int textLabelColumnWidth = 120 + (cat_sub[currentCatIndex].Length * 4);
                    int maxGraphicWidthOccupied = max_item_counts[currentCatIndex] * (topbar_height + 10);
                    int totalAllocatedColumnWidth = Math.Max(textLabelColumnWidth, maxGraphicWidthOccupied);

                    int currentColumnPosition = cat_sub_offset[currentClassIndex, currentCatIndex] - 1;
                    int itemSpacing = topbar_height + 10;
                    int x = currentColumnPosition * itemSpacing + totalAllocatedColumnWidth * ((currentCatIndex > 0) ? 1 : 0);
                    if (x + itemSpacing > maxPixelXReached) maxPixelXReached = x + itemSpacing;
                    if (y + itemSpacing > maxPixelYReached) maxPixelYReached = y + itemSpacing;
                    int scrolledX = x - scrollOffsetX;
                    int scrolledY = y - scrollOffsetY;
                    string imagePath = Path.Combine(item, "images", $"{Path.GetFileNameWithoutExtension(files[i])}.png");
                    if (File.Exists(imagePath) && scrolledX >= -topbar_height && scrolledX <= drawer.Width && scrolledY >= topbar_height && scrolledY <= drawer.Height)
                    {
                        drawer.AddImage(imagePath, scrolledX, scrolledY, topbar_height, topbar_height);
                        // Console.WriteLine($"x offset:{x}, item: {currentItem.Name}");
                    }
                }
                ItemRegistry[currentItem.Name] = currentItem;
            }
                        
            return new LayoutBounds
            {
                MaxItemCounts = max_item_counts,
                TotalContentWidth = maxPixelXReached,
                TotalContentHeight = maxPixelYReached
            };
        }
        public static ResourceBill CalculateTotalCosts(string itemName, int multiplier = 1)
        {
            HashSet<string> currentRecipeBranchPath = new(StringComparer.OrdinalIgnoreCase);
            return CalculateTotalCostsInternal(itemName, multiplier, currentRecipeBranchPath);
        }
        private static ResourceBill CalculateTotalCostsInternal(string itemName, int multiplier, HashSet<string> visitedPath)
        {
            ResourceBill bill = new();
            if (!ItemRegistry.TryGetValue(itemName, out ItemData? item) || item == null)
            {
                Debug.WriteLine($"Warning: Recipe component '{itemName}' not found in registry.");
                return bill;
            }
            if (visitedPath.Contains(itemName))
            {
                Debug.WriteLine($"CRITICAL RECIPE ERROR: Circular dependency detected on '{itemName}'! Breaking loop to prevent crash.");
                return bill;
            }
            visitedPath.Add(itemName);
            bill.Scrap += item.Scrap * multiplier;
            bill.Copper += item.Copper * multiplier;
            bill.Wire += item.Wire * multiplier;
            bill.Plastic += item.Plastic * multiplier;
            bill.Ore += item.Ore * multiplier;
            bill.Coin += item.Coin * multiplier;
            foreach (var component in item.Recipe)
            {
                ResourceBill subBill = CalculateTotalCostsInternal(component.ItemName, component.Quantity * multiplier, visitedPath);
                bill.Scrap += subBill.Scrap;
                bill.Copper += subBill.Copper;
                bill.Wire += subBill.Wire;
                bill.Plastic += subBill.Plastic;
                bill.Ore += subBill.Ore;
                bill.Coin += subBill.Coin;
            }
            visitedPath.Remove(itemName);
            return bill;
        }
    }
}
