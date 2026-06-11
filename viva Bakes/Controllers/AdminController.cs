using Microsoft.AspNetCore.Http;
using viva_Bakes.Models;
using viva_Bakes.Services;
using Microsoft.AspNetCore.Mvc;

namespace viva_Bakes.Controllers
{
    public class AdminController : Controller
    {
        private readonly BakeryDataService _dataService;
        private readonly IWebHostEnvironment _env;
        private readonly IBranchContextAccessor _branchAccessor;
        private string AdminAuthCookieName =>
            "viva_admin_auth_" + (_branchAccessor.Current?.Slug ?? "default");

        public AdminController(BakeryDataService dataService, IWebHostEnvironment env, IBranchContextAccessor branchAccessor)
        {
            _dataService = dataService;
            _env = env;
            _branchAccessor = branchAccessor;
        }

        private string GetUploadFolder()
        {
            var slug = _branchAccessor.Current?.Slug ?? "shared";
            var uploadsFolder = Path.Combine(_env.WebRootPath, "images", "uploaded", slug);
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            return uploadsFolder;
        }

        private static string ToUploadUrl(string slug, string fileName) =>
            $"/images/uploaded/{slug}/{fileName}";

        private bool IsAdminAuthenticated()
        {
            return Request.Cookies.TryGetValue(AdminAuthCookieName, out var val) && val == "authorized";
        }

        // GET: /Admin/Login
        public IActionResult Login()
        {
            if (IsAdminAuthenticated())
            {
                return RedirectToAction("Dashboard");
            }
            return View();
        }

        // POST: /Admin/Login
        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            if (username == "admin" && password == "viva_admin")
            {
                var cookieOptions = new CookieOptions
                {
                    HttpOnly = true,
                    Expires = DateTimeOffset.Now.AddHours(2)
                };
                Response.Cookies.Append(AdminAuthCookieName, "authorized", cookieOptions);
                return RedirectToAction("Dashboard");
            }

            ViewBag.ErrorMessage = "Invalid username or password.";
            return View();
        }

        // GET: /Admin/Logout
        public IActionResult Logout()
        {
            Response.Cookies.Delete(AdminAuthCookieName);
            return RedirectToAction("Login");
        }

        // GET: /Admin/Dashboard
        public IActionResult Dashboard()
        {
            if (!IsAdminAuthenticated()) return RedirectToAction("Login");

            var orders = _dataService.GetOrders();
            var products = _dataService.GetProducts();
            var categories = _dataService.GetCategories();

            ViewBag.TotalOrders = orders.Count;
            ViewBag.TotalSales = orders.Where(o => o.Status == "Completed").Sum(o => o.TotalAmount);
            ViewBag.PendingOrders = orders.Count(o => o.Status == "Pending");
            ViewBag.TotalProducts = products.Count;

            // Pass recent orders
            return View(orders.Take(5).ToList());
        }

        // --- Category CRUD ---
        public IActionResult Categories()
        {
            if (!IsAdminAuthenticated()) return RedirectToAction("Login");
            var categories = _dataService.GetCategories();
            return View(categories);
        }

        public IActionResult CategoryForm(string? id)
        {
            if (!IsAdminAuthenticated()) return RedirectToAction("Login");
            
            var category = new Category();
            if (!string.IsNullOrEmpty(id))
            {
                var existing = _dataService.GetCategory(id);
                if (existing != null) category = existing;
            }
            return View(category);
        }

        [HttpPost]
        public IActionResult SaveCategory(Category category, IFormFile? imageFile)
        {
            if (!IsAdminAuthenticated()) return RedirectToAction("Login");
            
            if (string.IsNullOrEmpty(category.Name))
            {
                ModelState.AddModelError("Name", "Category name is required.");
                return View("CategoryForm", category);
            }

            if (imageFile != null && imageFile.Length > 0)
            {
                try
                {
                    var slug = _branchAccessor.Current!.Slug;
                    var uploadsFolder = GetUploadFolder();
                    var uniqueFileName = "cat_" + Guid.NewGuid().ToString("N")[..8] + Path.GetExtension(imageFile.FileName);
                    var filePath = Path.Combine(uploadsFolder, uniqueFileName);
                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        imageFile.CopyTo(fileStream);
                    }
                    category.ImageUrl = ToUploadUrl(slug, uniqueFileName);
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "File upload failed: " + ex.Message);
                    return View("CategoryForm", category);
                }
            }

            _dataService.SaveCategory(category);
            TempData["SuccessMessage"] = "Category saved successfully!";
            return RedirectToAction("Categories");
        }

        public IActionResult DeleteCategory(string id)
        {
            if (!IsAdminAuthenticated()) return RedirectToAction("Login");
            _dataService.DeleteCategory(id);
            TempData["SuccessMessage"] = "Category deleted successfully!";
            return RedirectToAction("Categories");
        }

        // --- Product CRUD ---
        public IActionResult Products(string? q)
        {
            if (!IsAdminAuthenticated()) return RedirectToAction("Login");
            var products = ProductSearchFilters.Apply(_dataService.GetProducts(), q);
            ViewBag.Categories = _dataService.GetCategories();
            ViewBag.SearchQuery = q;
            return View(products);
        }

        public IActionResult ProductForm(string? id)
        {
            if (!IsAdminAuthenticated()) return RedirectToAction("Login");
            
            var product = new Product();
            if (!string.IsNullOrEmpty(id))
            {
                var existing = _dataService.GetProduct(id);
                if (existing != null) product = existing;
            }
            
            ViewBag.Categories = _dataService.GetCategories();
            return View(product);
        }

        [HttpPost]
        public IActionResult SaveProduct(Product product, IFormFile? imageFile)
        {
            if (!IsAdminAuthenticated()) return RedirectToAction("Login");
            
            if (string.IsNullOrEmpty(product.Name) || product.Price <= 0 || string.IsNullOrEmpty(product.CategoryId))
            {
                ViewBag.Categories = _dataService.GetCategories();
                ModelState.AddModelError("", "Please fill in all required fields.");
                return View("ProductForm", product);
            }

            if (imageFile != null && imageFile.Length > 0)
            {
                try
                {
                    var slug = _branchAccessor.Current!.Slug;
                    var uploadsFolder = GetUploadFolder();
                    var uniqueFileName = "prod_" + Guid.NewGuid().ToString("N")[..8] + Path.GetExtension(imageFile.FileName);
                    var filePath = Path.Combine(uploadsFolder, uniqueFileName);
                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        imageFile.CopyTo(fileStream);
                    }
                    product.ImageUrl = ToUploadUrl(slug, uniqueFileName);
                }
                catch (Exception ex)
                {
                    ViewBag.Categories = _dataService.GetCategories();
                    ModelState.AddModelError("", "File upload failed: " + ex.Message);
                    return View("ProductForm", product);
                }
            }

            _dataService.SaveProduct(product);
            TempData["SuccessMessage"] = "Product saved successfully!";
            return RedirectToAction("Products");
        }

        public IActionResult DeleteProduct(string id)
        {
            if (!IsAdminAuthenticated()) return RedirectToAction("Login");
            _dataService.DeleteProduct(id);
            TempData["SuccessMessage"] = "Product deleted successfully!";
            return RedirectToAction("Products");
        }

        // --- About Details Edit ---
        public IActionResult About()
        {
            if (!IsAdminAuthenticated()) return RedirectToAction("Login");
            var about = _dataService.GetAboutDetails();
            return View(about);
        }

        [HttpPost]
        public IActionResult SaveAbout(AboutDetails about, IFormFile? heroImageFile, IFormFile? storyImageFile)
        {
            if (!IsAdminAuthenticated()) return RedirectToAction("Login");

            if (string.IsNullOrEmpty(about.StoreName) || string.IsNullOrEmpty(about.Title))
            {
                ModelState.AddModelError("", "Store Name and Title are required.");
                return View("About", about);
            }

            var existing = _dataService.GetAboutDetails();
            existing.StoreName = about.StoreName.Trim();
            existing.Title = about.Title.Trim();
            existing.Description = (about.Description ?? string.Empty).Trim();
            existing.Story = (about.Story ?? string.Empty).Trim();
            existing.Hours = (about.Hours ?? string.Empty).Trim();
            existing.Address = (about.Address ?? string.Empty).Trim();
            existing.Phone = (about.Phone ?? string.Empty).Trim();
            existing.Email = (about.Email ?? string.Empty).Trim();

            // Hero image upload
            if (heroImageFile != null && heroImageFile.Length > 0)
            {
                try
                {
                    var slug = _branchAccessor.Current!.Slug;
                    var uploadsFolder = GetUploadFolder();
                    var uniqueFileName = "hero_" + Guid.NewGuid().ToString("N")[..8] + Path.GetExtension(heroImageFile.FileName);
                    var filePath = Path.Combine(uploadsFolder, uniqueFileName);
                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        heroImageFile.CopyTo(fileStream);
                    }
                    existing.HeroImageUrl = ToUploadUrl(slug, uniqueFileName);
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Hero image upload failed: " + ex.Message);
                    return View("About", existing);
                }
            }
            else if (!string.IsNullOrEmpty(about.HeroImageUrl))
            {
                existing.HeroImageUrl = about.HeroImageUrl;
            }

            // Story image upload
            if (storyImageFile != null && storyImageFile.Length > 0)
            {
                try
                {
                    var slug = _branchAccessor.Current!.Slug;
                    var uploadsFolder = GetUploadFolder();
                    var uniqueFileName = "story_" + Guid.NewGuid().ToString("N")[..8] + Path.GetExtension(storyImageFile.FileName);
                    var filePath = Path.Combine(uploadsFolder, uniqueFileName);
                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        storyImageFile.CopyTo(fileStream);
                    }
                    existing.StoryImageUrl = ToUploadUrl(slug, uniqueFileName);
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Story image upload failed: " + ex.Message);
                    return View("About", existing);
                }
            }
            else if (!string.IsNullOrEmpty(about.StoryImageUrl))
            {
                existing.StoryImageUrl = about.StoryImageUrl;
            }

            _dataService.SaveAboutDetails(existing);
            TempData["SuccessMessage"] = "About details updated successfully!";
            return RedirectToAction("About");
        }

        // --- Order CRUD & Replies ---
        public IActionResult Orders(string? status, string? q)
        {
            if (!IsAdminAuthenticated()) return RedirectToAction("Login");
            
            var orders = _dataService.GetOrders();
            if (!string.IsNullOrEmpty(status))
            {
                orders = orders.Where(o => o.Status.Equals(status, StringComparison.OrdinalIgnoreCase)).ToList();
                ViewBag.CurrentStatus = status;
            }

            if (!string.IsNullOrWhiteSpace(q))
            {
                var term = q.Trim();
                orders = orders.Where(o =>
                    o.Id.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    o.CustomerName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    o.CustomerPhone.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    o.Items.Any(i => i.ProductName.Contains(term, StringComparison.OrdinalIgnoreCase))).ToList();
                ViewBag.OrderSearchQuery = q;
            }

            return View(orders);
        }

        public IActionResult OrderDetails(string id)
        {
            if (!IsAdminAuthenticated()) return RedirectToAction("Login");
            
            var order = _dataService.GetOrder(id);
            if (order == null)
            {
                return RedirectToAction("Orders");
            }
            return View(order);
        }

        [HttpPost]
        public IActionResult ReplyToOrder(string id, string status, string adminReply)
        {
            if (!IsAdminAuthenticated()) return RedirectToAction("Login");

            var order = _dataService.GetOrder(id);
            if (order != null)
            {
                order.Status = status;
                order.AdminReply = adminReply ?? string.Empty;
                _dataService.SaveOrder(order);
                TempData["SuccessMessage"] = $"Order {id} has been updated successfully!";
            }

            return RedirectToAction("OrderDetails", new { id });
        }
        [HttpPost]
        public IActionResult CancelOrder(string id)
        {
            if (!IsAdminAuthenticated()) return RedirectToAction("Login");
            var order = _dataService.GetOrder(id);
            if (order != null)
            {
                order.Status = "Cancelled";
                _dataService.SaveOrder(order);
                TempData["SuccessMessage"] = $"Order {id} cancelled successfully!";
            }
            return RedirectToAction("Orders");
        }
    }
}
