using System;
using System.Collections.Generic;

namespace ProductSkuGenerator
{
    public class Product
    {
        public string Brand { get; private set; }
        public string Category { get; private set; }
        public string Color { get; private set; }
        public string Size { get; private set; }
        public int Year { get; private set; }
        public string CustomCode { get; private set; }
        public string Sku { get; private set; }

        // Constructor stores product attributes
        public Product(string brand, string category, string color, string size, int year, string customCode)
        {
            Brand = brand.Trim();
            Category = category.Trim();
            Color = color.Trim();
            Size = size.Trim();
            Year = year;
            CustomCode = string.IsNullOrWhiteSpace(customCode) ? null : customCode.Trim();
        }

        // Generates SKU: BRAND(3) - CAT(2) - COLOR(2) - SIZE - YEAR(last2) - optional code
        public string GenerateSku(HashSet<string> existingSkus)
        {
            string brandCode = Brand.Length >= 3 ? Brand.Substring(0, 3) : Brand;
            string categoryCode = Category.Length >= 2 ? Category.Substring(0, 2) : Category;
            string colorCode = Color.Length >= 2 ? Color.Substring(0, 2) : Color;
            string yearCode = (Year % 100).ToString("D2");

            string baseSku = $"{brandCode}-{categoryCode}-{colorCode}-{Size.ToUpper()}-{yearCode}";

            if (!string.IsNullOrEmpty(CustomCode))
                baseSku += $"-{CustomCode.ToUpper()}";

            baseSku = baseSku.ToUpper();

            // Ensure uniqueness
            string uniqueSku = baseSku;
            int counter = 1;
            while (existingSkus.Contains(uniqueSku))
            {
                uniqueSku = $"{baseSku}-{counter}";
                counter++;
            }

            existingSkus.Add(uniqueSku); // Reserve the SKU
            Sku = uniqueSku;
            return uniqueSku;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            List<string> allowedCategories = new List<string> { "Shoes", "Shirt", "Pants", "Bag" };
            List<string> allowedColors = new List<string> { "Red", "Blue", "Black", "White" };
            HashSet<string> existingSkus = new HashSet<string>();

            Console.Write("How many products do you want to add? ");
            int productCount = int.Parse(Console.ReadLine());

            List<Product> products = new List<Product>();

            for (int i = 0; i < productCount; i++)
            {
                Console.WriteLine($"\n--- Product #{i + 1} ---");

                Console.Write("Enter brand: ");
                string brand = Console.ReadLine();

                // Validate category
                string category;
                while (true)
                {
                    Console.Write($"Enter category ({string.Join(", ", allowedCategories)}): ");
                    category = Console.ReadLine();
                    if (allowedCategories.Contains(category, StringComparer.OrdinalIgnoreCase))
                        break;
                    Console.WriteLine("❌ Invalid category. Please try again.");
                }

                // Validate color
                string color;
                while (true)
                {
                    Console.Write($"Enter color ({string.Join(", ", allowedColors)}): ");
                    color = Console.ReadLine();
                    if (allowedColors.Contains(color, StringComparer.OrdinalIgnoreCase))
                        break;
                    Console.WriteLine("❌ Invalid color. Please try again.");
                }

                Console.Write("Enter size (e.g., M, L, XL, 42): ");
                string size = Console.ReadLine();

                Console.Write("Enter year (e.g., 2025): ");
                int year = int.Parse(Console.ReadLine());

                Console.Write("Enter custom code (optional, press Enter to skip): ");
                string customCode = Console.ReadLine();

                // Create product
                Product product = new Product(brand, category, color, size, year, customCode);

                // Generate SKU
                string sku = product.GenerateSku(existingSkus);
                Console.WriteLine($"✅ Generated SKU: {sku}");

                products.Add(product);
            }

            // Show all SKUs
            Console.WriteLine("\n--- All Generated SKUs ---");
            foreach (var p in products)
            {
                Console.WriteLine($"{p.Sku} ({p.Brand} - {p.Category} - {p.Color} - {p.Size} - {p.Year})");
            }
        }
    }
}
