using System;
using System.Collections.Generic;
using System.Text;

namespace AssignmentC_Advanced02
{
    #region 1. Product Model


    //1. Product Model
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Category { get; set; } // Electronics, Clothing, Food, Books
        public double Price { get; set; }
        public int Stock { get; set; }
    } 
    #endregion
}
