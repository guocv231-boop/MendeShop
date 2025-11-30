using Microsoft.AspNetCore.Mvc;
using MendesShop.Models;

namespace MendesShop.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            var viewModel = new HomeViewModel
            {
                Products = GetProducts(),
                Categories = GetCategories()
            };

            return View(viewModel);
        }

        private List<Product> GetProducts()
        {
            return new List<Product>
    {
        new Product
        {
            Id = 1,
            Name = "Jaqueta de Couro Masculina",
            Category = "Jaquetas",
            Price = 48.00M,
            OldPrice = 75.00M,
            ImageUrl = "https://images.unsplash.com/photo-1551028719-00167b16eac5?w=500",
            Rating = 4,
            Badge = "15%",
            Stock = 50
        },
        new Product
        {
            Id = 2,
            Name = "Camisa de Algodão Premium",
            Category = "Camisetas",
            Price = 45.00M,
            OldPrice = 56.00M,
            ImageUrl = "https://images.unsplash.com/photo-1596755094514-f87e34085b2c?w=500",
            Rating = 5,
            Badge = "Oferta",
            Stock = 87
        },
        new Product
        {
            Id = 3,
            Name = "Tênis Esportivo Nike",
            Category = "Calçados",
            Price = 299.00M,
            OldPrice = 450.00M,
            ImageUrl = "https://images.unsplash.com/photo-1542291026-7eec264c27ff?w=500",
            Rating = 5,
            Stock = 30
        },
        new Product
        {
            Id = 4,
            Name = "Relógio Smartwatch",
            Category = "Acessórios",
            Price = 599.00M,
            OldPrice = 799.00M,
            ImageUrl = "https://images.unsplash.com/photo-1523275335684-37898b6baf30?w=500",
            Rating = 4,
            Badge = "Novo",
            Stock = 25
        },
        new Product
        {
            Id = 5,
            Name = "Óculos de Sol Ray-Ban",
            Category = "Acessórios",
            Price = 199.00M,
            OldPrice = 350.00M,
            ImageUrl = "https://images.unsplash.com/photo-1572635196237-14b3f281503f?w=500",
            Rating = 5,
            Stock = 40
        },
        new Product
        {
            Id = 6,
            Name = "Mochila Executiva",
            Category = "Bolsas",
            Price = 149.00M,
            OldPrice = 200.00M,
            ImageUrl = "https://images.unsplash.com/photo-1553062407-98eeb64c6a62?w=500",
            Rating = 4,
            Badge = "Top",
            Stock = 35
        }
    };
        }

        private List<Category> GetCategories()
        {
            return new List<Category>
            {
                new Category { Id = 1, Name = "Vestidos", IconUrl = "👗", ProductCount = 53 },
                new Category { Id = 2, Name = "Roupas de Inverno", IconUrl = "🧥", ProductCount = 58 },
                new Category { Id = 3, Name = "Óculos", IconUrl = "🕶️", ProductCount = 68 },
                new Category { Id = 4, Name = "Calçados", IconUrl = "👟", ProductCount = 84 }
            };
        }
    }

    public class HomeViewModel
    {
        public List<Product> Products { get; set; }
        public List<Category> Categories { get; set; }
    }
}