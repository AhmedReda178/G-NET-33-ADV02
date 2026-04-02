using System;
using System.Collections.Generic;
using System.Text;

namespace AssignmentC_Advanced02
{
    #region ProductService
    public static class ProductService
    {
        #region Search Method
        // =========================================
        // Search Method
        // Func<Product,bool>
        // =========================================
        public static List<Product> SearchProducts(List<Product> products, Func<Product, bool> filter)
        {
            List<Product> result = new();

            foreach (var p in products)
            {
                if (filter(p))
                    result.Add(p);
            }

            return result;
        }
        #endregion

        #region Print Helper 
        // =========================================
        // Print Helper 
        // =========================================
        public static void Print(List<Product> list, string title)
        {
            Console.WriteLine($"\n{title}\n");

            foreach (var p in list)
            {
                Console.WriteLine($"{p.Name} - ${p.Price} (Stock: {p.Stock})");
            }
        }
        #endregion

        #region PrintReport
        // =========================================
        // PrintReport
        // Action<Product> 
        // =========================================
        public static void PrintReport(List<Product> products, Action<Product> action)
        {
            foreach (var p in products)
            {
                action(p);
            }
        }
        #endregion

        #region TransformProducts
        // =========================================
        // TransformProducts
        // Func<Product,T>
        // =========================================
        public static List<T> TransformProducts<T>(List<Product> products, Func<Product, T> transform)
        {
            List<T> result = new();

            foreach (var p in products)
            {
                result.Add(transform(p));
            }

            return result;
        }

        #endregion


        #region FilterProducts
        // =========================================
        // FilterProducts
        // Predicate<Product> 
        // =========================================
        public static List<Product> FilterProducts(List<Product> products, Predicate<Product> predicate)
        {
            List<Product> result = new();

            foreach (var p in products)
            {
                if (predicate(p))
                    result.Add(p);
            }

            return result;
        }
        #endregion


    } 
    #endregion
}
