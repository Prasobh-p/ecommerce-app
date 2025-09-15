using System.Collections.Generic;
using ecommerce_backend.Models; // adjust namespace as per your project

namespace ecommerce_backend.Data
{
    public static class MockData
    {
        public static List<Product> Products = new List<Product>
        {
            new Product { Id = 1, Name = "Apple Watch", Price = 25000, Category = "Electronics", ImageUrl = "/images/watch.jpeg", IsInStock = true },
            new Product { Id = 2, Name = "Google Pixel 9 Pro", Price = 90000, Category = "Electronics", ImageUrl = "/images/Google Pixel 9 pro.jpeg", IsInStock = true },
            new Product { Id = 3, Name = "iPhone 17 Pro Max", Price = 120000, Category = "Electronics", ImageUrl = "/images/iPhone 17 Pro Max.jpeg", IsInStock = true },
            new Product { Id = 4, Name = "Nike Dunk", Price = 15000, Category = "Fashion", ImageUrl = "/images/Nike Dunk, both high….jpeg", IsInStock = true },
            new Product { Id = 5, Name = "Air Jordan 4 shoes", Price = 18000, Category = "Fashion", ImageUrl = "/images/Air Jordan 4 shoes.jpeg", IsInStock = true },
            new Product { Id = 6, Name = "Black T-Shirt", Price = 800, Category = "Fashion", ImageUrl = "/images/blacktshirt.jpeg", IsInStock = true },
            new Product { Id = 7, Name = "Half Sleeve Shirt", Price = 1200, Category = "Fashion", ImageUrl = "/images/halfsleev.jpeg", IsInStock = true },
            new Product { Id = 8, Name = "White Shirt", Price = 1100, Category = "Fashion", ImageUrl = "/images/whiteshirt.jpeg", IsInStock = true },
            new Product { Id = 9, Name = "Rectangle Sunglasses", Price = 2000, Category = "Fashion", ImageUrl = "/images/rectanglesunglass.jpeg", IsInStock = true },
            new Product { Id = 10, Name = "iPad", Price = 50000, Category = "Electronics", ImageUrl = "/images/ipad.jpeg", IsInStock = true },
            new Product { Id = 11, Name = "Laptop", Price = 50000, Category = "Electronics", ImageUrl = "/images/laptop.jpeg", IsInStock = true },
            new Product { Id = 12, Name = "Smart Watches - itel", Price = 3500, Category = "Electronics", ImageUrl = "/images/Smart Watches - itel.jpeg", IsInStock = true },
            new Product { Id = 13, Name = "Baseball Hat", Price = 500, Category = "Fashion", ImageUrl = "/images/Baseball Hat.jpeg", IsInStock = true },
            new Product { Id = 14, Name = "Chino Pants", Price = 1200, Category = "Fashion", ImageUrl = "/images/Chino Pants.jpeg", IsInStock = true },
            new Product { Id = 15, Name = "T-Shirt", Price = 800, Category = "Fashion", ImageUrl = "/images/tshirt.jpeg", IsInStock = true },
            new Product { Id = 16, Name = "Brushed Cotton Shirt", Price = 1000, Category = "Fashion", ImageUrl = "/images/brushed cotton.jpeg", IsInStock = true },
            new Product { Id = 17, Name = "OnePlus Phone", Price = 45000, Category = "Electronics", ImageUrl = "/images/oneplus.jpeg", IsInStock = true },
            new Product { Id = 18, Name = "iPhone", Price = 95000, Category = "Electronics", ImageUrl = "/images/iphone.jpeg", IsInStock = true },
            new Product { Id = 19, Name = "Nike Shoes", Price = 15000, Category = "Fashion", ImageUrl = "/images/nike.jpeg", IsInStock = true },
            new Product { Id = 20, Name = "bracelet", Price = 15000, Category = "Fashion", ImageUrl = "/images/bracelet.jpeg", IsInStock = true },




        };
    }
}
