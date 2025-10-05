using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalesDataBase.SalesDataBaseModels
{
    internal class Product
    {
        public int  ProductId { get; set; }
        public string Name { get; set; }
        
        public double Price { get; set; }
        public double Quantity { get; set; }
        public Sale Sales { get; set; }


    }
}
