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
            public int Battery { get; set;}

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
            public List<RecipeComponent> Recipe { get; set; } = [];
            public int LocoX { get; set; }
            public int LocoY { get; set; }
        }

        public class RecipeComponent
        {
            public string ItemName { get; set; } = "";
            public int Quantity { get; set; }
        }

        public class Cart
        {
            public string CartName { get; set; } = "Cart";
            public string[] CartItem { get; set; }


        }

        static void Main()
        {
            CPDrawer drawer = new(400, 400, false, default);
            int topbar_height = 50;
            drawer.BackgroundColor = SKColors.White;
            Topbar(drawer, topbar_height);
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
                    ["Item"]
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
                scrollOffsetX = (scrollOffsetX < 0) ? 0 : scrollOffsetX;

                if (!categories.TryGetValue(selected_category, out string[]? activeSubcategories) || activeSubcategories == null) return;
                if (selected_category == "cart")
                {
                    CartGUI(drawer, topbar_height);
                }
                else
                {
                    Rarity(topbar_height, drawer);
                }
                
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
                
                Console.WriteLine($"x: {point.X}, y: {point.Y}", "info");
                if (point.Y <= 45)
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
                        
                    }

                }
                for (int i = 0; i < ItemRegistry.Count; i++)
                {
                    if (ItemRegistry[ItemRegistry.Keys.ElementAt(i)].LocoX < point.X && ItemRegistry[ItemRegistry.Keys.ElementAt(i)].LocoX > point.X)
                    {
                        Console.WriteLine(ItemRegistry[ItemRegistry.Keys.ElementAt(i)].Name);
                    }
                }
                RenderSelectedCategoryContent();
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
                rec[i] = new CRectangle(0, topbar_height * (1 + i), drawer.Width, topbar_height, SKColor.Parse(color_rgb[i]));
                rarityGroup.Add(rec[i]);
            }
            
            drawer.AddRectangle(0, topbar_height, drawer.Width, topbar_height, SKColors.LightGray);
            drawer.Render();
        }

        static LayoutBounds DrawItem(CPDrawer drawer, string[] cat_sub, int topbar_height)
        {
            int[] max_item_counts = new int[cat_sub.Length];
            int[,] cat_sub_counts = new int[6, cat_sub.Length];

            int maxPixelXReached = drawer.Width;
            int maxPixelYReached = drawer.Height;

            string? item = null;

            item = Path.Combine(AppContext.BaseDirectory, "Item");

            if (item == null || !Directory.Exists(item))
            {
                Trace.WriteLine("Cannot find items directory", "DisallowNull");
                return new LayoutBounds { MaxItemCounts = max_item_counts, TotalContentWidth = maxPixelXReached, TotalContentHeight = maxPixelYReached };
            }

            List<string> files = new(Directory.GetFiles(item, "*.txt"));
            files.RemoveAll(file => string.Equals(Path.GetFileNameWithoutExtension(file), "preset", StringComparison.OrdinalIgnoreCase));

            // Store valid items alongside their grid coordinates for Pass 2
            var itemsToDraw = new List<(ItemData Data, int ClassIdx, int CatIdx, int SlotIdx, int Y)>();

            // PASS 1: Parse files and count items per column so column widths are finalized
            foreach (string file in files)
            {
                ItemData currentItem = new() { Name = Path.GetFileNameWithoutExtension(file) };
                foreach (string line in File.ReadAllLines(file))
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
                        case "batt": currentItem.Battery = int.TryParse(val, out int bat) ? bat : 0; break;
                        case "add":
                            if (val.Contains(','))
                            {
                                string[] componentParts = val.Split(',', 2);
                                string subItemName = componentParts[0].Replace(".txt", "").Trim();
                                int quantity = int.TryParse(componentParts[1].Trim(), out int qty) ? qty : 1;
                                currentItem.Recipe.Add(new RecipeComponent { ItemName = subItemName, Quantity = quantity });
                            }
                            break;
                        case "ammo": currentItem.Ammo = int.TryParse(val, out int am) ? am : 0; break;
                        case "mass": currentItem.Mass = int.TryParse(val, out int mas) ? mas : 0; break;
                        case "energy": currentItem.Energy = int.TryParse(val, out int en) ? en : 0; break;
                        case "acc": currentItem.Acc = int.TryParse(val, out int ac) ? ac : 0; break;
                        case "range": currentItem.Range = int.TryParse(val, out int ran) ? ran : 0; break;
                        case "fire": currentItem.Fire = int.TryParse(val, out int fi) ? fi : 0; break;
                        case "hit": currentItem.Hit = int.TryParse(val, out int ht) ? ht : 0; break;
                    }
                }

                ItemRegistry[currentItem.Name] = currentItem;

                int currentClassIndex = currentItem.Class switch
                {
                    "common" => 0,
                    "rare" => 1,
                    "special" => 2,
                    "epic" => 3,
                    "legendary" => 4,
                    "relic" => 5,
                    _ => -1
                };

                int currentCatIndex = Array.FindIndex(cat_sub, c =>
                    string.Equals(currentItem.Cat.Trim(), c.Trim(), StringComparison.OrdinalIgnoreCase));

                if (currentCatIndex != -1 && currentClassIndex != -1)
                {
                    int slotIndex = cat_sub_counts[currentClassIndex, currentCatIndex]++;
                    if (max_item_counts[currentCatIndex] < cat_sub_counts[currentClassIndex, currentCatIndex])
                    {
                        max_item_counts[currentCatIndex] = cat_sub_counts[currentClassIndex, currentCatIndex];
                    }

                    int y = topbar_height * (2 + currentClassIndex);
                    itemsToDraw.Add((currentItem, currentClassIndex, currentCatIndex, slotIndex, y));
                }
            }

            // Calculate the cumulative starting X position for every subcategory column
            int itemSpacing = topbar_height + 10;
            int[] columnStartX = new int[cat_sub.Length];
            int runningX = 10; // Matches currentXMarker = 10 in RenderSelectedCategoryContent

            for (int c = 0; c < cat_sub.Length; c++)
            {
                columnStartX[c] = runningX;
                int textLabelColumnWidth = 120 + (cat_sub[c].Length * 4);
                int maxGraphicWidthOccupied = max_item_counts[c] * itemSpacing;
                runningX += Math.Max(textLabelColumnWidth, maxGraphicWidthOccupied);
            }
            maxPixelXReached = Math.Max(maxPixelXReached, runningX);

            // PASS 2: Draw each item using its column's true starting X
            foreach (var entry in itemsToDraw)
            {
                int x = columnStartX[entry.CatIdx] + (entry.SlotIdx * itemSpacing);
                if (entry.Y + itemSpacing > maxPixelYReached) maxPixelYReached = entry.Y + itemSpacing;

                int scrolledX = x - scrollOffsetX;
                int scrolledY = entry.Y - scrollOffsetY;

                string imagePath = Path.Combine(item, "images", $"{entry.Data.Name}.png");
                if (File.Exists(imagePath) &&
                    scrolledX >= -topbar_height && scrolledX <= drawer.Width &&
                    scrolledY >= topbar_height && scrolledY <= drawer.Height)
                {
                    entry.Data.LocoX = scrolledX;
                    entry.Data.LocoY = scrolledY;
                    drawer.AddImage(imagePath, scrolledX, scrolledY, topbar_height, topbar_height);
                }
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
                Trace.WriteLine($"Warning: Recipe component '{itemName}' not found in registry.");
                return bill;
            }
            if (visitedPath.Contains(itemName))
            {
                Trace.WriteLine($"CRITICAL RECIPE ERROR: Circular dependency detected on '{itemName}'! Breaking loop to prevent crash.");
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

        static void CartGUI(CPDrawer drawer, int topbar_height)
        {
            drawer.AddRectangle(0, topbar_height, drawer.Width, topbar_height * 7, SKColors.LightGray);
            
            drawer.MouseLeftClick += (point, drwr) =>
            {


                for (int i = 0; i < ItemRegistry.Keys.Count; i++)
                {
                    // Console.WriteLine(ItemRegistry.Keys.ElementAt(i));

                    
                }
            };
        }
    }
}