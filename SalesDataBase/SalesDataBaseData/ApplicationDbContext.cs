using Microsoft.EntityFrameworkCore;
using SalesDataBase.SalesDataBaseModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalesDataBase.SalesDataBaseData
{
    internal class ApplicationDbContext :DbContext
    {

        public DbSet<Sale> Sales  { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Store> Stores { get; set; }
        public DbSet<Product> Products { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);

            optionsBuilder.UseSqlServer("Data Source=.;Initial Catalog=Sales521;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False"); 

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            //Sale
            modelBuilder.Entity<Sale>()
                .HasKey(nameof(Sale.SaleId));

            //Customer
            modelBuilder.Entity<Customer>()
                .HasKey(nameof(Customer.CustomerId));

            modelBuilder.Entity<Customer>()
                .Property(nameof(Customer.Email))
                .HasMaxLength(80)    
                .IsUnicode(true);

            modelBuilder.Entity<Customer>()
               .Property(nameof(Customer.CreditCardNumber))
               .IsRequired();

            modelBuilder.Entity<Customer>()
               .Property(nameof(Customer.Name))
               .HasMaxLength(100)
               .IsUnicode(true);

            //Product
            modelBuilder.Entity<Product>()
                .HasKey(nameof(Product.ProductId));

            modelBuilder.Entity<Product>()
                .Property(nameof(Product.Name))
                .HasMaxLength(50)
                .IsUnicode(true);

          /*  modelBuilder.Entity<Product>()
                .Property(nameof(Product.Quantity.IsRealNumber));*/
           

            //Store
            modelBuilder.Entity<Store>()
                .HasKey(nameof (Store.StoreId));


        }



    }

}
