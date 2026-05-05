using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using SolveTask5.Data;
using SolveTask5.Models;
using System.Diagnostics.Metrics;
using System.Numerics;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SolveTask5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ApplicationDbContext _context = new ApplicationDbContext();

            // 1. - List all customers' first and last names along with their email addresses.
            var customers = _context.Customers
                    .Select(c => new
                    {
                        c.FirstName,
                        c.LastName,
                        c.Email
                    })
                    .ToList();

            foreach (var item in customers)
            {
                Console.WriteLine($"Name: {item.FirstName}, {item.LastName}, Email: {item.Email}");
            }



            //2 - Retrieve all orders processed by a specific staff member(e.g., staff_id = 3).
              var orders = _context.Orders
                .Where(o => o.StaffId == 3);
            foreach (var item in orders)
            {
                Console.WriteLine($"OrderId: {item.OrderId}, StaffId: {item.StaffId}");
            }


            // 3- Get all products that belong to a category named "Mountain Bikes".
            var products = _context.Products
             .Where(p => p.Category.CategoryName == "Mountain Bikes");
            foreach (var item in products)
            {
                Console.WriteLine($"ProductId: {item.ProductId}, ProductName: {item.ProductName}");
            }



            // 4-Count the total number of orders per store. 
            var ordersPerStore = _context.Orders
                    .GroupBy(o => o.StoreId).Select(g => new
                    {
                        StoreId = g.Key,
                        Count = g.Count()
                    });
            foreach (var item in ordersPerStore)
            {
                Console.WriteLine($"StoreId: {item.StoreId}, OrderCount: {item.Count}");
            }


            // 5- List all orders that have not been shipped yet (shipped_date is null).
            var OrderNotShipped = _context.Orders
                    .Where(o => o.ShippedDate == null);
            foreach (var item in OrderNotShipped)
            {
                Console.WriteLine($"OrderId: {item.OrderId}, ShippedDate: {item.ShippedDate}");
            }



            // 6- Display each customer’s full name and the number of orders they have placed.
            var OrderCustomer = _context.Customers
                    .Select(c => new
                    {
                        name = c.FirstName + " " + c.LastName,
                        Count = c.Orders.Count()
                    });
            foreach (var item in OrderCustomer)
            {
                Console.WriteLine($"Name: {item.name}, OrderCount: {item.Count}");
            }



            // 7- List all products that have never been ordered (not found in order_items). 
            var productsNeverOrdered = _context.Products
            .Where(p => !p.OrderItems.Any());
            foreach (var item in productsNeverOrdered)
            {
                Console.WriteLine($"Name: {item.ProductName}, OrderCount: {item.OrderItems.Count}");
            }



            //8- Display products that have a quantity of less than 5 in any store stock. 
            var LowStok = _context.Stocks
                    .Where(s => s.Quantity < 5)
                    .Select(s => new
                    {
                        s.Product.ProductName,
                        s.StoreId,
                        s.Quantity
                    });
            foreach (var item in LowStok)
            {
                Console.WriteLine($"ProductName: {item.ProductName}, StoreId: {item.StoreId}, Quantity: {item.Quantity}");
            }



            //9- Retrieve the first product from the products table.
            var FirstProduct = _context.Products.FirstOrDefault();
            Console.WriteLine($"First Product: {FirstProduct.ProductName}");



            //10- Retrieve all products from the products table with a certain model year.
            var ModelYearProducts = _context.Products
                    .Where(p => p.ModelYear == 2018);
            foreach (var item in ModelYearProducts)
            {
                Console.WriteLine($"ProductId: {item.ProductId}, ProductName: {item.ProductName}, ModelYear: {item.ModelYear}");
            }


            //11- Display each product with the number of times it was ordered
            var orderedproduct = _context.Products.Select(p => new
            {
                p.ProductName,
                OrderCount = p.OrderItems.Count()
            });
            foreach (var item in orderedproduct)
            {
                Console.WriteLine($"ProductName: {item.ProductName}, OrderCount: {item.OrderCount}");
            }



            //12 - Count the number of products in a specific category.
            var specificcategory = _context.Products
                    .Where(p => p.Category.CategoryName == "Mountain Bikes").Count();
            Console.WriteLine($"Number of products in 'Mountain Bikes' category: {specificcategory}");


            //13 - Calculate the average list price of products.
            var ProductAVG = ((int)_context.Products.Average(p => p.ListPrice));
            Console.WriteLine($"Average list price of products: {ProductAVG}");



            //14 - Retrieve a specific product from the products table by ID.
            var ProductById = _context.Products.Find(5);
            Console.WriteLine($"ProductId: {ProductById.ProductId}, ProductName: {ProductById.ProductName}");



            //15 - List all products that were ordered with a quantity greater than 3 in any order. 
            var prodergrater3 = _context.OrderItems
                    .Where(p => p.Quantity < 3).Select(p => p.Product);
            foreach (var item in prodergrater3)
            {
                Console.WriteLine($"ProductId: {item.ProductId}, ProductName: {item.ProductName}");
            }


            //16 - Display each staff member’s name and how many orders they processed. 
            var OrderByStaff = _context.Staffs.Select(s => new
            {
                name = s.FirstName + " " + s.LastName,
                OrderCount = s.Orders.Count()
            });
            foreach (var item in OrderByStaff)
            {
                Console.WriteLine($"Name: {item.name}, OrderCount: {item.OrderCount}");
            }


            //17 - List active staff members only(active = true) along with their phone numbers.
            var ActiveStaff = _context.Staffs
                    .Where(s => s.Active == 1)
                    .Select(s => new
                    {
                        Name = s.FirstName + " " + s.LastName,
                        s.Phone

                    })
                    .ToList();
            foreach (var item in ActiveStaff)
            {
                Console.WriteLine($"Name: {item.Name}, Phone: {item.Phone}");
            }




            //18 - List all products with their brand name and category name.
            var ProductBrandCategory = _context.Products
                    .Select(p => new
                    {
                        p.ProductName,
                        p.Brand.BrandName,
                        p.Category.CategoryName
                    })
                    .ToList();

            foreach (var item in ProductBrandCategory)
            {
                Console.WriteLine($"ProductName: {item.ProductName}, BrandName: {item.BrandName}, CategoryName: {item.CategoryName}");
            }



            //19 - Retrieve orders that are completed. 
            var completedOrders = _context.Orders
                    .Where(o => o.OrderStatus == 4)
                    .ToList();

            foreach (var order in completedOrders)
            {
                Console.WriteLine($"OrderId: {order.OrderId}, Status: {order.OrderStatus}");
            }



            //20 - List each product with the total quantity sold(sum of quantity from order_items).
            var SumOrders = _context.Products.Select(p => new
            {
                p.ProductName,
                TotalQuantitySold = p.OrderItems.Sum(oi => oi.Quantity)
            });
            foreach (var item in SumOrders)
            {
                Console.WriteLine($"ProductName: {item.ProductName}, TotalQuantitySold: {item.TotalQuantitySold}");
            }





            }
    }
}
