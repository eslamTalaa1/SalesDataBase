using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalesDataBase.SalesDataBaseModels
{
    internal class Sale
    {
        public int SaleId { get; set; }
        public DateTime Date { get; set; }

        public int CustomerId { get; set; }
        public List<Customer> Customers { get; set; }

        public int ProductId { get; set; }
        public List<Product> Products { get; set; }

        public int StoreId { get; set; }
        public List<Store> Stores { get; set; }



    }
}
