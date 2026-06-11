namespace viva_Bakes.Models
{
    public class Category
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;

        public string GetDisplayImageUrl()
        {
            if (string.IsNullOrEmpty(ImageUrl) || (ImageUrl.StartsWith("/images/") && !ImageUrl.StartsWith("/images/uploaded/")))
            {
                return ImageUrl switch
                {
                    "/images/cat_pastry.jpg" => "https://images.unsplash.com/photo-1555507036-ab1f4038808a?auto=format&fit=crop&w=600&q=80",
                    "/images/cat_cake.jpg" => "https://images.unsplash.com/photo-1578985545062-69928b1d9587?auto=format&fit=crop&w=600&q=80",
                    "/images/cat_bread.jpg" => "https://images.unsplash.com/photo-1549931319-a545dcf3bc73?auto=format&fit=crop&w=600&q=80",
                    "/images/cat_treat.jpg" => "https://images.unsplash.com/photo-1569718212165-3a8278d5f624?auto=format&fit=crop&w=600&q=80",
                    _ => "https://images.unsplash.com/photo-1509440159596-0249088772ff?auto=format&fit=crop&w=600&q=80"
                };
            }
            return ImageUrl;
        }
    }

    public class Product
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string CategoryId { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public bool IsFeatured { get; set; } = false;
        public bool IsAvailable { get; set; } = true;

        public string GetDisplayImageUrl()
        {
            if (string.IsNullOrEmpty(ImageUrl) || (ImageUrl.StartsWith("/images/") && !ImageUrl.StartsWith("/images/uploaded/")))
            {
                return ImageUrl switch
                {
                    "/images/prod_croissant.jpg" => "https://images.unsplash.com/photo-1555507036-ab1f4038808a?auto=format&fit=crop&w=600&q=80",
                    "/images/prod_truffle.jpg" => "https://images.unsplash.com/photo-1578985545062-69928b1d9587?auto=format&fit=crop&w=600&q=80",
                    "/images/prod_macarons.jpg" => "https://images.unsplash.com/photo-1569718212165-3a8278d5f624?auto=format&fit=crop&w=600&q=80",
                    "/images/prod_sourdough.jpg" => "https://images.unsplash.com/photo-1549931319-a545dcf3bc73?auto=format&fit=crop&w=600&q=80",
                    "/images/prod_brioche.jpg" => "https://images.unsplash.com/photo-1607958996333-41aef7caefaa?auto=format&fit=crop&w=600&q=80",
                    "/images/prod_eclair.jpg" => "https://images.unsplash.com/photo-1601004890684-d8cbf643f5f2?auto=format&fit=crop&w=600&q=80",
                    _ => "https://images.unsplash.com/photo-1509440159596-0249088772ff?auto=format&fit=crop&w=600&q=80"
                };
            }
            return ImageUrl;
        }
    }

    public class AboutDetails
    {
        public string Id { get; set; } = "main";
        public string StoreName { get; set; } = "Viva Bakes & Cafe";
        public string Title { get; set; } = "Baked With Love";
        public string Description { get; set; } = "A premium boutique bakery dedicated to crafting artisanal delights, luxurious desserts, and oven-fresh breads using the finest ingredients.";
        public string Story { get; set; } = "Founded on the principles of quality, elegance, and pure passion, Viva Bakes has become the neighborhood’s beloved cafe. Every single loaf of bread, croissant, and pastry is meticulously crafted by hand, ensuring that every bite is an unforgettable culinary experience.";
        public string Hours { get; set; } = "Mon - Sun: 7:00 AM - 9:00 PM";
        public string Address { get; set; } = "123 Golden Crust Blvd, Suite A, Bakery Town";
        public string Phone { get; set; } = "+1 (555) 123-4567";
        public string Email { get; set; } = "hello@vivabakes.com";
        public string HeroImageUrl { get; set; } = string.Empty;
        public string StoryImageUrl { get; set; } = string.Empty;

        public string GetDisplayHeroImageUrl()
        {
            if (string.IsNullOrEmpty(HeroImageUrl))
            {
                return "https://images.unsplash.com/photo-1509440159596-0249088772ff?auto=format&fit=crop&w=1920&q=80";
            }
            return HeroImageUrl;
        }

        public string GetDisplayStoryImageUrl()
        {
            if (string.IsNullOrEmpty(StoryImageUrl))
            {
                return "https://images.unsplash.com/photo-1556910103-1c02745aae4d?auto=format&fit=crop&w=800&q=80";
            }
            return StoryImageUrl;
        }
    }

    public class OrderItem
    {
        public int Id { get; set; }
        public string OrderId { get; set; } = string.Empty;
        public string ProductId { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice => UnitPrice * Quantity;
    }

    public class Order
    {
        public string Id { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public string CustomerPhone { get; set; } = string.Empty;
        public string CustomerEmail { get; set; } = string.Empty;
        public string CustomerAddress { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; } = DateTime.Now;
        public string Status { get; set; } = "Pending"; // Pending, Confirmed, Completed, Cancelled
        public List<OrderItem> Items { get; set; } = new List<OrderItem>();
        public string AdminReply { get; set; } = string.Empty;
        public decimal TotalAmount => Items.Sum(i => i.TotalPrice);
    }
}
