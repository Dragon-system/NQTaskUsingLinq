using Microsoft.EntityFrameworkCore;
using NQTaskUsingLinq.DataAccess;
using NQTaskUsingLinq.Models;
using System.Net.Http.Headers;
using System.Numerics;

namespace NQTaskUsingLinq
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ApplicationDbContext context = new ApplicationDbContext();
            //1 - List all customers' first and last names along with their email addresses.//
            var customer = context.Customers.AsQueryable().Select(c => new
            {
                c.FirstName,
                c.LastName,
                c.Email
            });
            foreach (var item in customer)
            {
                Console.WriteLine($"CustomerFirstName: {item.FirstName} CustomerLastName: {item.LastName} CustomerEmail: {item.Email}");
            }

            //2 - Retrieve all orders processed by a specific staff member(e.g., staff_id = 3).

            var ordersByStaff = context.Orders.Where(o => o.StaffId == 3);
            foreach (var item in ordersByStaff)
            {
                Console.WriteLine($"Order ID: {item.OrderId}, Customer ID: {item.CustomerId}, Order Date: {item.OrderDate}");
            }

            //3 - Get all products that belong to a category named "Mountain Bikes".

            var products = context.Products
                .Where(p => p.Category.CategoryName == "Mountain Bikes")
                .ToList();

            foreach (var product in products)
            {
                Console.WriteLine(product.ProductName);
            }

            //4 - Count the total number of orders per store.
            var ordersPerStore = context.Orders
            .GroupBy(o => o.StoreId)
            .Select(g => new
            {
                StoreId = g.Key,
                OrderCount = g.Count()
            })
            .ToList();
            foreach (var item in ordersPerStore)
            {
                Console.WriteLine($"StoreId: {item.StoreId} OrderCount: {item.OrderCount}");
            }

            //5 - List all orders that have not been shipped yet(shipped_date is null).
            var unshippedOrders = context.Orders.AsQueryable()
                .Where(o => o.ShippedDate == null).ToList();

            foreach (var item in unshippedOrders)
            {
                Console.WriteLine($"OrderId: {item.OrderId} OrderDate: {item.OrderDate}");

            }
            //6 - Display each customer’s full name and the number of orders they have placed.
            var Customer = context.Customers.AsQueryable()
                .Select(c => new
                {
                    FullName = c.FirstName + " " + c.LastName,
                    OrderCount = c.Orders.Count()
                }).ToList();
            foreach (var item in Customer)
            {
                Console.WriteLine($"Customer_FullName: {item.FullName} Customer_OrderCount: {item.OrderCount}");

            }

            //7 - List all products that have never been ordered(not found in order_items).
             var productsNeverOrdered = context.Products
                .Where(p => !context.OrderItems.Any(oi => oi.ProductId == p.ProductId))
                .ToList();
            foreach (var item in productsNeverOrdered)
            {
                Console.WriteLine($"ProductName: {item.ProductName}");
            }

            //8 - Display products that have a quantity of less than 5 in any store stock.

            var Stock = context.Stocks
            .Where(s => s.Quantity < 5)
            .ToList();
            foreach (var item in Stock)
            {
                Console.WriteLine($"ProductId: {item.ProductId} StoreId: {item.StoreId} Quantity: {item.Quantity}");
                ;
            }

            //9 - Retrieve the first product from the products table.
            var firstProduct = context.Products.FirstOrDefault();
            Console.WriteLine($"ProductName: {firstProduct!.ProductName} ProductId: {firstProduct!.ProductId}: ModelYear {firstProduct!.ModelYear}");

            //10 - Retrieve all products from the products table with a certain model year.


            var ProductYers = context.Products.AsQueryable().Where(p => p.ModelYear == 2018);

            foreach (var item in ProductYers)
            {
                Console.WriteLine($"id : {item.ProductId} FName: {item.ProductName} ModelYear: {item.ModelYear} ");
            }

            //11 - Display each product with the number of times it was ordered.
            var OrderProducte = context.Products.AsQueryable()
                .Select(p => new
                {
                    p.ProductId,
                    p.ProductName,
                    OrderCount = p.OrderItems.Count()
                }).ToList();
            foreach (var item in OrderProducte)
            {
                Console.WriteLine($"ProductId: {item.ProductId} ProductName: {item.ProductName} OrderCount: {item.OrderCount}");

            }
            //12 - Count the number of products in a specific category.
             var ProductCategory = context.Products.AsQueryable()
                .Where(e => e.CategoryId == 2)
                .Count();
            Console.WriteLine($"Number of products in category : {ProductCategory}");

            //13 - Calculate the average list price of products.

                var AveragePrice = context.Products.AsQueryable()
                    .Select(e => e.ListPrice).Average();

            Console.WriteLine($"Average Price: {AveragePrice}");


            //14 - Retrieve a specific product from the products table by ID.

            var product0 = context.Products.Find(10);
            Console.WriteLine($"id : {product0.ProductId} FName: {product0.ProductName} ModelYear: {product0.ModelYear} ");

            //15 - List all products that were ordered with a quantity greater than 3 in any order.
            var productsOrderedMoreThan3 = context.Products.AsQueryable()
              .Include(p => p.OrderItems)
                .Where(p => p.OrderItems.Any(oi => oi.Quantity > 3))
                .ToList();




            foreach (var item in productsOrderedMoreThan3)
            {
                Console.WriteLine($"ProductId: {item.ProductId} ProductName: {item.ProductName} ModelYear: {item.ModelYear} ");
            }

            //16 - Display each staff member’s name and how many orders they processed.
            var staffOrders = context.Staffs.AsQueryable()
                .Select(s => new
                {
                    FuallName = s.FirstName + " " + s.LastName,
                    OrderCount = s.Orders.Count()
                }).ToList();

            foreach (var item in staffOrders)
            {
                Console.WriteLine($"StaffFName: {item.FuallName} OrderCount: {item.OrderCount}");
            }


            //17 - List active staff members only(active = true) along with their phone numbers.
            var activeStaff = context.Staffs.AsQueryable()
                .Where(s => s.Active == 1);
            foreach (var item in activeStaff)
            {
                Console.WriteLine($"StaffName: {item.FirstName} PhoneNumber: {item.Phone} Active: {item.Active} ");
            }


            //18 - List all products with their brand name and category name.
            var Pro_bra_cat = context.Products.AsQueryable()
               .Select(e => new { e.ProductId, e.Category, e.Brand });
            foreach (var item in Pro_bra_cat)
            {
                Console.WriteLine($"Productid: {item.ProductId}  Brand: {item.Brand.BrandName} Category: {item.Category.CategoryName} ");
            }

            //19 - Retrieve orders that are completed.
            var orders = context.Orders.AsQueryable()
                .Where(e => e.OrderStatus == 1);
            foreach (var item in orders)
            {
                Console.WriteLine($" OrderStatus {item.OrderStatus} OrderId: {item.OrderId} CustomerId: {item.CustomerId} OrderDate: {item.OrderDate}");
            }

            //20 - List each product with the total quantity sold(sum of quantity from order_items).
          var totalSoldPerProduct = context.OrderItems
    .GroupBy(oi => new { oi.ProductId, oi.Product.ProductName })
    .Select(g => new
    {
        g.Key.ProductId,
        g.Key.ProductName,
        TotalQuantity = g.Sum(x => x.Quantity)

    })
    .ToList();

            foreach (var item in totalSoldPerProduct)
            {
                Console.WriteLine($"ProductId: {item.ProductId}, ProductName: {item.ProductName}, TotalSold: {item.TotalQuantity}");
            }




        }

    }
}
