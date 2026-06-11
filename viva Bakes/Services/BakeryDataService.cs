using Microsoft.EntityFrameworkCore;
using viva_Bakes.Data;
using viva_Bakes.Models;

namespace viva_Bakes.Services
{
    public class BakeryDataService
    {
        private readonly IBranchContextAccessor _branchAccessor;

        public BakeryDataService(IBranchContextAccessor branchAccessor)
        {
            _branchAccessor = branchAccessor;
        }

        private BakeryDbContext GetDb()
        {
            var branch = _branchAccessor.Current
                ?? throw new InvalidOperationException("No branch selected for this request.");
            return DatabaseInitializer.CreateContext(branch);
        }

        public List<Category> GetCategories()
        {
            using var db = GetDb();
            return db.Categories.AsNoTracking().ToList();
        }

        public Category? GetCategory(string id)
        {
            using var db = GetDb();
            return db.Categories.AsNoTracking().FirstOrDefault(c => c.Id == id);
        }

        public void SaveCategory(Category category)
        {
            using var db = GetDb();
            if (string.IsNullOrEmpty(category.Id))
            {
                category.Id = "cat-" + Guid.NewGuid().ToString("N")[..8];
            }

            var existing = db.Categories.Find(category.Id);
            if (existing == null)
            {
                db.Categories.Add(category);
            }
            else
            {
                db.Entry(existing).CurrentValues.SetValues(category);
            }

            db.SaveChanges();
        }

        public void DeleteCategory(string id)
        {
            using var db = GetDb();
            var cat = db.Categories.Find(id);
            if (cat != null)
            {
                db.Categories.Remove(cat);
                db.SaveChanges();
            }
        }

        public List<Product> GetProducts()
        {
            using var db = GetDb();
            return db.Products.AsNoTracking().ToList();
        }

        public Product? GetProduct(string id)
        {
            using var db = GetDb();
            return db.Products.AsNoTracking().FirstOrDefault(p => p.Id == id);
        }

        public void SaveProduct(Product product)
        {
            using var db = GetDb();
            if (string.IsNullOrEmpty(product.Id))
            {
                product.Id = "prod-" + Guid.NewGuid().ToString("N")[..8];
            }

            var existing = db.Products.Find(product.Id);
            if (existing == null)
            {
                db.Products.Add(product);
            }
            else
            {
                db.Entry(existing).CurrentValues.SetValues(product);
            }

            db.SaveChanges();
        }

        public void DeleteProduct(string id)
        {
            using var db = GetDb();
            var prod = db.Products.Find(id);
            if (prod != null)
            {
                db.Products.Remove(prod);
                db.SaveChanges();
            }
        }

        public AboutDetails GetAboutDetails()
        {
            using var db = GetDb();
            return db.AboutDetails.AsNoTracking().FirstOrDefault(a => a.Id == "main")
                ?? new AboutDetails();
        }

        public void SaveAboutDetails(AboutDetails about)
        {
            using var db = GetDb();
            const string aboutId = "main";
            var existing = db.AboutDetails.Find(aboutId);
            if (existing == null)
            {
                about.Id = aboutId;
                db.AboutDetails.Add(about);
            }
            else
            {
                existing.StoreName = about.StoreName;
                existing.Title = about.Title;
                existing.Description = about.Description;
                existing.Story = about.Story;
                existing.Hours = about.Hours;
                existing.Address = about.Address;
                existing.Phone = about.Phone;
                existing.Email = about.Email;
                if (!string.IsNullOrEmpty(about.HeroImageUrl))
                {
                    existing.HeroImageUrl = about.HeroImageUrl;
                }
                if (!string.IsNullOrEmpty(about.StoryImageUrl))
                {
                    existing.StoryImageUrl = about.StoryImageUrl;
                }
            }

            db.SaveChanges();
        }

        public List<Order> GetOrders()
        {
            using var db = GetDb();
            return db.Orders
                .AsNoTracking()
                .Include(o => o.Items)
                .OrderByDescending(o => o.OrderDate)
                .ToList();
        }

        public Order? GetOrder(string id)
        {
            using var db = GetDb();
            return db.Orders
                .AsNoTracking()
                .Include(o => o.Items)
                .FirstOrDefault(o => o.Id == id);
        }

        public List<Order> GetOrdersByPhone(string phone)
        {
            using var db = GetDb();
            return db.Orders
                .AsNoTracking()
                .Include(o => o.Items)
                .OrderByDescending(o => o.OrderDate)
                .AsEnumerable()
                .Where(o => PhoneNormalizer.Matches(o.CustomerPhone, phone))
                .ToList();
        }

        public Order? GetOrderForCustomer(string orderId, string phone)
        {
            var order = GetOrder(orderId);
            if (order == null || !PhoneNormalizer.Matches(order.CustomerPhone, phone))
            {
                return null;
            }

            return order;
        }

        public void AddOrder(Order order)
        {
            using var db = GetDb();
            if (string.IsNullOrEmpty(order.Id))
            {
                order.Id = "VIVA-" + DateTime.Now.ToString("yyMMdd") + "-" + Guid.NewGuid().ToString("N")[..4].ToUpperInvariant();
            }

            order.OrderDate = DateTime.Now;
            order.Status = "Pending";

            foreach (var item in order.Items)
            {
                item.OrderId = order.Id;
            }

            db.Orders.Add(order);
            db.SaveChanges();
        }

        public void SaveOrder(Order order)
        {
            using var db = GetDb();
            var existing = db.Orders.Include(o => o.Items).FirstOrDefault(o => o.Id == order.Id);
            if (existing == null)
            {
                return;
            }

            existing.CustomerName = order.CustomerName;
            existing.CustomerPhone = order.CustomerPhone;
            existing.CustomerEmail = order.CustomerEmail;
            existing.CustomerAddress = order.CustomerAddress;
            existing.Notes = order.Notes;
            existing.Status = order.Status;
            existing.AdminReply = order.AdminReply;

            db.SaveChanges();
        }
    }
}
