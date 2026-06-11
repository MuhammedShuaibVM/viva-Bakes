using Microsoft.EntityFrameworkCore;
using viva_Bakes.Models;

namespace viva_Bakes.Data
{
    public static class DatabaseInitializer
    {
        public static void InitializeAllBranches()
        {
            foreach (var branch in BranchRegistry.All)
            {
                using var db = CreateContext(branch);
                db.Database.EnsureCreated();
                if (!db.Categories.Any())
                {
                    SeedBranch(db, branch);
                }
            }
        }

        public static BakeryDbContext CreateContext(BranchInfo branch)
        {
            var options = new DbContextOptionsBuilder<BakeryDbContext>()
                .UseSqlite(branch.ConnectionString)
                .Options;
            return new BakeryDbContext(options);
        }

        private static void SeedBranch(BakeryDbContext db, BranchInfo branch)
        {
            db.AboutDetails.Add(new AboutDetails
            {
                Id = "main",
                StoreName = branch.DisplayName,
                Title = "Baked With Gold & Love",
                Description = $"Welcome to {branch.DisplayName}. Fresh pastries, cakes, and breads crafted daily for {branch.LocationLabel}.",
                Story = $"At {branch.DisplayName}, we bring the Viva Bakes experience to {branch.LocationLabel}. Every loaf and pastry is baked with premium ingredients and local care.",
                Hours = "Monday - Sunday: 7:00 AM - 9:00 PM",
                Address = branch.DefaultAddress,
                Phone = branch.DefaultPhone,
                Email = $"hello.{branch.Slug}@vivabakes.com"
            });

            db.Categories.AddRange(
                new Category { Id = "cat-pastries", Name = "Gold-Leaf Pastries", Description = "Crisp, flaky, and buttery French croissants and delicate puff pastries.", ImageUrl = "/images/cat_pastry.jpg" },
                new Category { Id = "cat-cakes", Name = "Imperial Cakes", Description = "Luxurious, multi-layered gourmet cakes adorned with fine chocolate and edible gold.", ImageUrl = "/images/cat_cake.jpg" },
                new Category { Id = "cat-breads", Name = "Artisanal Breads", Description = "Stone-baked, slow-fermented sourdoughs and rich, buttery brioche loaves.", ImageUrl = "/images/cat_bread.jpg" },
                new Category { Id = "cat-cookies", Name = "Gourmet Treats", Description = "Exquisite French macarons, chocolate truffles, and high-end cookies.", ImageUrl = "/images/cat_treat.jpg" }
            );

            db.Products.AddRange(
                new Product
                {
                    Id = "prod-croissant",
                    Name = "Signature Golden Croissant",
                    Description = "Our legendary French-style croissant, meticulously layered with premium butter.",
                    Price = 45.00m,
                    CategoryId = "cat-pastries",
                    ImageUrl = "/images/prod_croissant.jpg",
                    IsFeatured = true,
                    IsAvailable = true
                },
                new Product
                {
                    Id = "prod-truffle",
                    Name = "Royal Gold Chocolate Truffle Cake",
                    Description = "Decadent dark chocolate sponge with Belgian ganache and edible gold leaves.",
                    Price = 480.00m,
                    CategoryId = "cat-cakes",
                    ImageUrl = "/images/prod_truffle.jpg",
                    IsFeatured = true,
                    IsAvailable = true
                },
                new Product
                {
                    Id = "prod-macarons",
                    Name = "Golden Honey French Macarons",
                    Description = "A luxurious box of six crisp macarons with wild honey ganache.",
                    Price = 140.00m,
                    CategoryId = "cat-cookies",
                    ImageUrl = "/images/prod_macarons.jpg",
                    IsFeatured = true,
                    IsAvailable = true
                },
                new Product
                {
                    Id = "prod-sourdough",
                    Name = "36-Hour Artisanal Sourdough",
                    Description = "Slow-fermented for 36 hours and stone-baked.",
                    Price = 85.00m,
                    CategoryId = "cat-breads",
                    ImageUrl = "/images/prod_sourdough.jpg",
                    IsFeatured = false,
                    IsAvailable = true
                },
                new Product
                {
                    Id = "prod-brioche",
                    Name = "Honey-Glazed Brioche Crown",
                    Description = "Light-as-air brioche glazed with raw local honey.",
                    Price = 95.00m,
                    CategoryId = "cat-breads",
                    ImageUrl = "/images/prod_brioche.jpg",
                    IsFeatured = true,
                    IsAvailable = true
                },
                new Product
                {
                    Id = "prod-eclair",
                    Name = "Imperial Chocolate Éclair",
                    Description = "Choux pastry with vanilla bean cream and dark chocolate ganache.",
                    Price = 65.00m,
                    CategoryId = "cat-pastries",
                    ImageUrl = "/images/prod_eclair.jpg",
                    IsFeatured = true,
                    IsAvailable = true
                }
            );

            db.SaveChanges();
        }
    }
}
