using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;

namespace LinqAssignment01
{
    public class Product
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; } = string.Empty;
        // Primary property used by Program
        public string CategoryName { get; set; } = string.Empty;
        // Compatibility property for code that expects "Category"
        public string Category
        {
            get => CategoryName;
            set => CategoryName = value;
        }
        public decimal UnitPrice { get; set; }
        public int UnitsInStock { get; set; }

        public override string ToString() => $"ProductID: {ProductID}, ProductName: {ProductName}, Category: {CategoryName}, UnitPrice: {UnitPrice:C}, UnitsInStock: {UnitsInStock}";
    }

    public class Category
    {
        public int CategoryID { get; set; }
        public string CategoryName { get; set; } = string.Empty;
    }

    public class Order
    {
        public int OrderID { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal Total { get; set; }

        public override string ToString() => $"Order Id: {OrderID}, Date: {OrderDate:d}, Total: {Total}";
    }

    public class Customer
    {
        public string CustomerID { get; set; } = string.Empty;
        // Primary used by Program
        public string CompanyName { get; set; } = string.Empty;
        // Compatibility property for code expecting CustomerName
        public string CustomerName
        {
            get => CompanyName;
            set => CompanyName = value;
        }

        public string Address { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string Region { get; set; } = string.Empty;
        public string PostalCode { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Fax { get; set; } = string.Empty;

        public List<Order> Orders { get; set; } = new List<Order>();

        public override string ToString() => $"{CustomerID}, {CompanyName}, {Address}, {City}, {Region}, {PostalCode}, {Country}, {Phone}, {Fax}";
    }

    public static class ListGenerators
    {
        public static List<Product> GetProducts()
        {
            return new List<Product>
            {
                new Product { ProductID = 1, ProductName = "Chai", CategoryName = "Beverages", UnitPrice = 18.00m, UnitsInStock = 39 },
                new Product { ProductID = 2, ProductName = "Chang", CategoryName = "Beverages", UnitPrice = 19.00m, UnitsInStock = 17 },
                new Product { ProductID = 3, ProductName = "Aniseed Syrup", CategoryName = "Condiments", UnitPrice = 10.00m, UnitsInStock = 13 },
                new Product { ProductID = 4, ProductName = "Chef Anton's Cajun Seasoning", CategoryName = "Condiments", UnitPrice = 22.00m, UnitsInStock = 0 },
                new Product { ProductID = 5, ProductName = "Chef Anton's Gumbo Mix", CategoryName = "Condiments", UnitPrice = 21.35m, UnitsInStock = 0 },
                new Product { ProductID = 6, ProductName = "Grandma's Boysenberry Spread", CategoryName = "Condiments", UnitPrice = 25.00m, UnitsInStock = 120 },
                new Product { ProductID = 7, ProductName = "Unicorn Premium Laptop", CategoryName = "Computers", UnitPrice = 1500.00m, UnitsInStock = 5 },
                new Product { ProductID = 8, ProductName = "Dragon Desktop", CategoryName = "Computers", UnitPrice = 2500.00m, UnitsInStock = 2 },
                new Product { ProductID = 9, ProductName = "Budget Mouse", CategoryName = "Accessories", UnitPrice = 9.99m, UnitsInStock = 150 },
                new Product { ProductID = 10, ProductName = "Luxury Headphones", CategoryName = "Accessories", UnitPrice = 350.00m, UnitsInStock = 0 }
            };
        }

        public static List<Category> GetCategories()
        {
            return new List<Category>
            {
                new Category { CategoryID = 1, CategoryName = "Beverages" },
                new Category { CategoryID = 2, CategoryName = "Condiments" },
                new Category { CategoryID = 3, CategoryName = "Computers" },
                new Category { CategoryID = 4, CategoryName = "Accessories" }
            };
        }

        public static List<Customer> GetCustomersFromXml(string xmlPath)
        {
            if (!File.Exists(xmlPath))
            {
                return new List<Customer>
                {
                    new Customer
                    {
                        CustomerID = "ALFKI",
                        CompanyName = "Alfreds Futterkiste",
                        Orders = new List<Order>
                        {
                            new Order { OrderID = 10643, OrderDate = new DateTime(1997,8,25), Total = 814.50m },
                            new Order { OrderID = 10692, OrderDate = new DateTime(1998,10,3), Total = 878.00m }
                        }
                    },
                    new Customer
                    {
                        CustomerID = "ANATR",
                        CompanyName = "Ana Trujillo Emparedados y helados",
                        Orders = new List<Order>
                        {
                            new Order { OrderID = 10308, OrderDate = new DateTime(1996,9,18), Total = 88.80m }
                        }
                    }
                };
            }

            var doc = XDocument.Load(xmlPath);
            var customers = doc.Descendants("customer").Select(c => new Customer
            {
                CustomerID = (string)c.Attribute("id")!,
                CompanyName = (string)c.Element("company")!,
                Orders = c.Descendants("order").Select(o => new Order
                {
                    OrderID = (int)o.Attribute("orderid")!,
                    OrderDate = DateTime.Parse((string)o.Element("orderdate")!),
                    Total = decimal.Parse((string)o.Element("total")!)
                }).ToList()
            }).ToList();

            return customers;
        }

        public static string[] GetDictionaryWords(string path)
        {
            if (!File.Exists(path))
            {
                return new[] { "apple", "banana", "cherry", "date", "elephant", "fig", "grape" };
            }

            return File.ReadAllLines(path);
        }
    }
}
