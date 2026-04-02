namespace AssignmentC_Advanced02
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Product Catalog
            // Product Catalog

            List<Product> catalog = new()
            {
                new Product { Id=1, Name="Laptop", Category="Electronics", Price=1200, Stock=10 },
                new Product { Id=2, Name="Phone", Category="Electronics", Price=800, Stock=25 },
                new Product { Id=3, Name="T-Shirt", Category="Clothing", Price=30, Stock=100 },
                new Product { Id=4, Name="Jeans", Category="Clothing", Price=60, Stock=50 },
                new Product { Id=5, Name="Chocolate", Category="Food", Price=5, Stock=200 },
                new Product { Id=6, Name="Coffee Beans", Category="Food", Price=15, Stock=80 },
                new Product { Id=7, Name="C# Book", Category="Books", Price=45, Stock=30 },
                new Product { Id=8, Name="Novel", Category="Books", Price=20, Stock=60 },
                new Product { Id=9, Name="Headphones", Category="Electronics", Price=150, Stock=40 },
                new Product { Id=10, Name="Jacket", Category="Clothing", Price=120, Stock=15 }
            };
            #endregion

            #region Task01
            //Task 01 : Smart Product Search

            ProductService.Print(ProductService.SearchProducts(catalog, p => p.Category == "Electronics"),"--- Electronics ---");

            ProductService.Print(ProductService.SearchProducts(catalog, p => p.Price < 50),"--- Under $50 ---");

            ProductService.Print(ProductService.SearchProducts(catalog, p => p.Stock > 0),"--- In Stock ---");

            ProductService.Print(ProductService.SearchProducts(catalog, p => p.Category == "Clothing" && p.Price < 100),"--- Clothing Under $100 ---");
            #endregion

            #region Task 03 : Custom Report Generator

            #region Task 3.1  Print Reports 

            Console.WriteLine("\n--- Short Report ---\n");
            ProductService.PrintReport(catalog, p => Console.WriteLine($"{p.Name} - ${p.Price}"));

            Console.WriteLine("\n--- Detailed Report ---\n");
            ProductService.PrintReport(catalog, p => Console.WriteLine($"[{p.Category}] {p.Name} | Price: ${p.Price} | Stock: {p.Stock}"));
            #endregion

            #region Task 3.2. Transform Products 
            Console.WriteLine("\n--- Summary List ---\n");

            var summary = ProductService.TransformProducts(catalog, p => $"{p.Name} (${p.Price})");
            foreach (var item in summary)
            {
                Console.WriteLine(item);
            }

            Console.WriteLine("\n--- Price Labels ---\n");

            var labels = ProductService.TransformProducts(catalog,p => $"{p.Name}: {(p.Price > 100 ? "Expensive!" : "Affordable")}");
            foreach (var item in labels)
            {
                Console.WriteLine(item);
            }

            #endregion

            #region Task 3.3. Filter Products  
            Console.WriteLine("\n--- Low-Stock Alert ---\n");

            var lowStock = ProductService.FilterProducts(catalog, p => p.Stock < 20);

            foreach (var p in lowStock)
            {
                Console.WriteLine($"[LOW STOCK] {p.Name}: only {p.Stock} left!");
            }

            Console.ReadLine();
            #endregion
            #endregion
        }
    }
}
