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
        static readonly int Topbar_height = 50;
        static readonly CPDrawer Drawer = new(400, 400, false, default);

        static int font_ = 10;

        public class ResourceBill
        {
            public int Scrap { get; set; }
            public int Copper { get; set; }
            public int Wire { get; set; }
            public int Plastic { get; set; }
            public int Eletronics { get; set; }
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
            public int Eletronics { get; set; }
            public int Ore { get; set; }
            public int Coin { get; set; }
            public int Battery { get; set;}

            // Item Specifications / Stats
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
            public int LocoX { get; set; } = -10000;
            public int LocoY { get; set; } = -10000;
        }

        public class RecipeComponent
        {
            public string ItemName { get; set; } = "";
            public int Quantity { get; set; }
        }

        public class Cart
        {
            public string CartName { get; set; } = "Cart";
            public string[] CartItem { get; set; } = [""];


        }

        static void Main()
        {
            
            Drawer.BackgroundColor = SKColors.White;
            Topbar();
            Console.ReadLine();
        }
        static void Topbar()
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

            Drawer.AddRectangle(0, 0, Drawer.Width, Topbar_height, SKColors.LightGray);
            for (int i = 0; i < root_categories.Length; i++)
            {
                SKColor btnColor = (root_categories[i] == selected_category) ? SKColors.Red : SKColors.White;
                Drawer.AddRectangle(5 + (50 * i), 5, 40, 40, btnColor);
            }
            RenderSelectedCategoryContent();

            void RenderSelectedCategoryContent()
            {
                scrollOffsetX = (scrollOffsetX < 0) ? 0 : scrollOffsetX;

                if (!categories.TryGetValue(selected_category, out string[]? activeSubcategories) || activeSubcategories == null) return;
                if (selected_category == "cart")
                {
                    CartGUI();
                }
                else
                {
                    Rarity();
                }
                
                Drawer.AddRectangle(0, 0, 400, Topbar_height, SKColors.LightGray);
                for (int i = 0; i < root_categories.Length; i++)
                {
                    SKColor btnColor = (root_categories[i] == selected_category) ? SKColors.Red : SKColors.White;
                    Drawer.AddRectangle(5 + (50 * i), 5, 40, 40, btnColor);
                }
                LayoutBounds bounds = DrawItem(activeSubcategories);
                int[] max_item_counts = bounds.MaxItemCounts;

                // Update dynamic bounds scrolling limits reactively
                maxScrollX = Math.Max(0, bounds.TotalContentWidth - Drawer.Width);
                maxScrollY = Math.Max(0, bounds.TotalContentHeight - Drawer.Height);

                scrollOffsetX = Math.Clamp(scrollOffsetX, 0, maxScrollX);
                scrollOffsetY = Math.Clamp(scrollOffsetY, 0, maxScrollY);

                int currentXMarker = 10;
                int graphicItemSizeWithPadding = Topbar_height + 10;

                for (int i = 0; i < activeSubcategories.Length; i++)
                {
                    int textLabelColumnWidth = 120 + (activeSubcategories[i].Length * 4);
                    int maxGraphicWidthOccupied = max_item_counts[i] * graphicItemSizeWithPadding;
                    int totalAllocatedColumnWidth = Math.Max(textLabelColumnWidth, maxGraphicWidthOccupied);

                    // Apply horizontal shift boundary logic to title texts
                    Drawer.AddText(activeSubcategories[i], 12, currentXMarker - scrollOffsetX, (Topbar_height * 2) - 15, SKColors.Black);
                    currentXMarker += totalAllocatedColumnWidth;
                }
                // Console.WriteLine(scrollOffsetX);
                Drawer.Render();
            }

            Drawer.MouseLeftClick += (point, drwr) =>
            {
                RenderSelectedCategoryContent();
                Console.WriteLine($"x: {point.X}, y: {point.Y}", "info");
                if (point.Y <= 45)
                {
                    bool selectionChanged = false;
                    for (int i = 0; i < root_categories.Length; i++)
                    {
                        int btnLeft = 5 + (50 * i);
                        int btnRight = btnLeft + 40;

                        if (point.X >= btnLeft && point.X <= btnRight && selected_category != root_categories[i])
                        {
                            selected_category = root_categories[i];
                            selectionChanged = true;
                        }
                    }
                    
                    if (selectionChanged)
                    {
                        scrollOffsetX = 0;
                        scrollOffsetY = 0;

                        Drawer.AddRectangle(0, 0, 400, Topbar_height, SKColors.LightGray);
                        for (int i = 0; i < root_categories.Length; i++)
                        {
                            SKColor btnColor = (root_categories[i] == selected_category) ? SKColors.Red : SKColors.White;
                            Drawer.AddRectangle(5 + (50 * i), 5, 40, 40, btnColor);
                        }
                        RenderSelectedCategoryContent();
                    }
                    
                }
                for (int i = 0; i < ItemRegistry.Count; i++)
                {
                    if (ItemRegistry[ItemRegistry.Keys.ElementAt(i)].LocoX < point.X && ItemRegistry[ItemRegistry.Keys.ElementAt(i)].LocoX + Topbar_height > point.X && ItemRegistry[ItemRegistry.Keys.ElementAt(i)].LocoY < point.Y && ItemRegistry[ItemRegistry.Keys.ElementAt(i)].LocoY + 50 > point.Y)
                    {
                        RenderSelectedCategoryContent();
                        Console.WriteLine($"tRUE ITEM:{ItemRegistry[ItemRegistry.Keys.ElementAt(i)].Name}");
                        ItemSlectGUI(ItemRegistry[ItemRegistry.Keys.ElementAt(i)].Name);
                    }
                }
            };

            Drawer.MouseScroll += (delta, drwr) =>
            {
                int scrollSpeed = 30;


                if (selected_category != "cart")
                {
                    scrollOffsetX =+ (Convert.ToInt32(delta) * scrollSpeed);
                }
                else
                {
                    scrollOffsetY =+ (Convert.ToInt32(delta) * scrollSpeed);
                }

                RenderSelectedCategoryContent();
            };



        }

        static void Rarity()
        {
            CRectangle[] rec = new CRectangle[6]; // Adjusted size to match 6 color options
            var rarityGroup = Drawer.AddGroup(0, Topbar_height);
            string[] color_rgb = ["#ffffff", "#0066cc", "#32cac8", "#b900ff", "#ff6600", "#f74120"];
            
            for (int i = 0; i < rec.Length; i++)
            {
                rec[i] = new CRectangle(0, Topbar_height * (1 + i), Drawer.Width, Topbar_height, SKColor.Parse(color_rgb[i]));
                rarityGroup.Add(rec[i]);
            }
            
            Drawer.AddRectangle(0, Topbar_height, Drawer.Width, Topbar_height, SKColors.LightGray);
            Drawer.Render();
        }

        static LayoutBounds DrawItem(string[] cat_sub)
        {
            int[] max_item_counts = new int[cat_sub.Length];
            int[,] cat_sub_counts = new int[6, cat_sub.Length];

            int maxPixelXReached = Drawer.Width;
            int maxPixelYReached = Drawer.Height;

            string? item = null;

            item = Path.Combine(AppContext.BaseDirectory, "Item");

            if (item == null || !Directory.Exists(item))
            {
                Trace.WriteLine("Cannot find items directory", "DisallowNull");
                return new LayoutBounds { MaxItemCounts = max_item_counts, TotalContentWidth = maxPixelXReached, TotalContentHeight = maxPixelYReached };
            }

            List<string> files = [.. Directory.GetFiles(item, "*.txt")];
            files.RemoveAll(file => string.Equals(Path.GetFileNameWithoutExtension(file), "preset", StringComparison.OrdinalIgnoreCase));
            // Store valid items alongside their grid coordinates for Pass 2
            var itemsToDraw = new List<(ItemData Data, int ClassIdx, int CatIdx, int SlotIdx, int Y)>();

            // PASS 1: Load from cache or parse file, then count items per column
            foreach (string file in files)
            {
                string itemName = Path.GetFileNameWithoutExtension(file);

                // Check if already in ItemRegistry; if not, parse it from the file
                if (!ItemRegistry.TryGetValue(itemName, out ItemData? currentItem))
                {
                    currentItem = new ItemData { Name = itemName };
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
                            case "elec": currentItem.Eletronics = int.TryParse(val, out int ele) ? ele : 0; break;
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
                }

                // Calculate grid placement for BOTH cached and newly parsed items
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

                    int y = Topbar_height * (2 + currentClassIndex);
                    itemsToDraw.Add((currentItem, currentClassIndex, currentCatIndex, slotIndex, y));
                }
            }

            // Calculate the cumulative starting X position for every subcategory column
            int itemSpacing = Topbar_height + 10;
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
            foreach (var (Data, ClassIdx, CatIdx, SlotIdx, Y) in itemsToDraw)
            {
                Data.LocoX = -50;
                Data.LocoY = -50;
                int x = columnStartX[CatIdx] + (SlotIdx * itemSpacing);
                if (Y + itemSpacing > maxPixelYReached) maxPixelYReached = Y + itemSpacing;

                int scrolledX = x - scrollOffsetX;
                int scrolledY = Y - scrollOffsetY;

                string imagePath = Path.Combine(item, "images", $"{Data.Name}.png");
                //Console.WriteLine(imagePath);
                if (File.Exists(imagePath) &&
                    scrolledX >= -Topbar_height && scrolledX <= Drawer.Width &&
                    scrolledY >= Topbar_height && scrolledY <= Drawer.Height)
                {
                    Data.LocoX = scrolledX;
                    Data.LocoY = scrolledY;
                    Drawer.AddImage(imagePath, scrolledX, scrolledY, Topbar_height, Topbar_height);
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

        static void CartGUI()
        {
            Drawer.AddRectangle(0, Topbar_height, Drawer.Width, Topbar_height * 7, SKColors.LightGray);
            
            Drawer.MouseLeftClick += (point, drwr) =>
            {


                for (int i = 0; i < ItemRegistry.Keys.Count; i++)
                {
                    // Console.WriteLine(ItemRegistry.Keys.ElementAt(i));

                    
                }
            };
        }
        static void ItemSlectGUI(string ItemName)
        {
            int Width = Topbar_height;
            int Height = Topbar_height;

            string name = $"Name: {ItemRegistry[ItemName].Name}";
            int _name = ItemRegistry[ItemName].LocoY + 5;
            string faction =  $"Faction: {ItemRegistry[ItemName].Fac}";
            int _faction = _name + Drawer.MeasureText(faction, font_).Height + 5;
            string scrap = $"Scrap: {ItemRegistry[ItemName].Scrap}";
            int _scrap = _faction + Drawer.MeasureText(scrap, font_).Height + 5;
            string copper = $"Copper: {ItemRegistry[ItemName].Copper}";
            int _copper = _scrap + Drawer.MeasureText(copper, font_).Height + 5;
            string wire = $"Wires: {ItemRegistry[ItemName].Wire}";
            int _wire = _copper + Drawer.MeasureText(wire, font_).Height + 5;
            string plastic = $"Plastic: {ItemRegistry[ItemName].Plastic}";
            int _plastic = _wire + Drawer.MeasureText(plastic, font_).Height + 5;
            string battery = $"Batterey: {ItemRegistry[ItemName].Battery}";
            int _battery = _plastic + Drawer.MeasureText(battery, font_).Height + 5;
            string eletronics = $"Eletronics: {ItemRegistry[ItemName].Eletronics}";
            int _eletronics = _battery + Drawer.MeasureText(eletronics, font_).Height + 5;
            string ore = $"Ore: {ItemRegistry[ItemName].Ore}";
            int _ore = _eletronics + Drawer.MeasureText(ore, font_).Height + 5;
            string coin = $"Coin: {ItemRegistry[ItemName].Coin}";
            int _coin = _ore + Drawer.MeasureText(coin, font_).Height + 5;
            Height = _coin;
            Width = Math.Max(Width, Drawer.MeasureText(name, font_).Width);
            Width = Math.Max(Width, Drawer.MeasureText(faction, font_).Width);
            Width = Math.Max(Width, Drawer.MeasureText(scrap, font_).Width);
            Width = Math.Max(Width, Drawer.MeasureText(copper, font_).Width);
            Width = Math.Max(Width, Drawer.MeasureText(wire, font_).Width);
            Width = Math.Max(Width, Drawer.MeasureText(plastic, font_).Width);
            Width = Math.Max(Width, Drawer.MeasureText(eletronics, font_).Width);
            Width = Math.Max(Width, Drawer.MeasureText(ore, font_).Width);
            Width = Math.Max(Width, Drawer.MeasureText(coin, font_).Width);
            Width = Math.Max(Width, Drawer.MeasureText(battery, font_).Width);

            string[] dependency = new string[ItemRegistry[ItemName].Recipe.Count];
            int[] _dependency = new int[ItemRegistry[ItemName].Recipe.Count];

            if (ItemRegistry[ItemName].Recipe.TryGetNonEnumeratedCount(out int dependency_count))
            {
                Console.WriteLine("Hello");
                Console.WriteLine(dependency_count);
                for (int i = 0; i < dependency_count; i++)
                {
                    dependency[i] = $"Item dependency: {ItemRegistry[ItemName].Recipe[i].ItemName}, Quantity: {ItemRegistry[ItemName].Recipe[i].Quantity}";
                    Width = Math.Max(Width, Drawer.MeasureText(dependency[i], font_).Width);
                    _dependency[i] = (i == 0) ? _coin + Drawer.MeasureText(coin, font_).Height + 5 : (_dependency[i - 1] + Drawer.MeasureText(dependency[i], font_).Height + 5);
                    Height = _dependency[i];
                }
            }
            int y = ItemRegistry[ItemName].LocoY + Height > Drawer.Height ? Math.Abs(Drawer.Height - Height) : ItemRegistry[ItemName].LocoY;
            Drawer.AddRectangle(ItemRegistry[ItemName].LocoX + Topbar_height, y, Width, Height, SKColors.White, 2, SKColors.Black);
            
            Drawer.AddTextAligned(name, ItemRegistry[ItemName].LocoX + Topbar_height, _name, font_, SKColors.Black);
            Drawer.AddTextAligned(faction, ItemRegistry[ItemName].LocoX + Topbar_height, _faction, font_, SKColors.Black);
            Drawer.AddTextAligned(scrap, ItemRegistry[ItemName].LocoX + Topbar_height, _scrap, font_, SKColors.Black);
            Drawer.AddTextAligned(copper, ItemRegistry[ItemName].LocoX + Topbar_height, _copper, font_, SKColors.Black);
            Drawer.AddTextAligned(wire, ItemRegistry[ItemName].LocoX + Topbar_height, _wire, font_, SKColors.Black);
            Drawer.AddTextAligned(plastic, ItemRegistry[ItemName].LocoX + Topbar_height, _plastic, font_, SKColors.Black);
            Drawer.AddTextAligned(battery, ItemRegistry[ItemName].LocoX + Topbar_height, _battery, font_, SKColors.Black);
            Drawer.AddTextAligned(eletronics, ItemRegistry[ItemName].LocoX + Topbar_height, _eletronics, font_, SKColors.Black);
            Drawer.AddTextAligned(ore, ItemRegistry[ItemName].LocoX + Topbar_height, _ore, font_,SKColors.Black);
            Drawer.AddTextAligned(coin, ItemRegistry[ItemName].LocoX + Topbar_height, _coin, font_, SKColors.Black);

            if (ItemRegistry[ItemName].Recipe.TryGetNonEnumeratedCount(out int _dependency_count))
            {
                for (int i = 0; i < _dependency_count; i++)
                {
                    Console.WriteLine(dependency[i]);
                    Drawer.AddTextAligned(dependency[i], ItemRegistry[ItemName].LocoX + Topbar_height, _dependency[i], font_, SKColors.Black);
                }
            }
            return;
        }
    }
}