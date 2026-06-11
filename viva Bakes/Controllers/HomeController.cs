using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using viva_Bakes.Models;
using viva_Bakes.Services;

namespace viva_Bakes.Controllers
{
    public class HomeController : Controller
    {
        private readonly BakeryDataService _dataService;

        public HomeController(BakeryDataService dataService)
        {
            _dataService = dataService;
        }

        public IActionResult Index()
        {
            var categories = _dataService.GetCategories();
            var products = _dataService.GetProducts().Where(p => p.IsFeatured && p.IsAvailable).Take(6).ToList();
            var about = _dataService.GetAboutDetails();

            ViewBag.Categories = categories;
            ViewBag.FeaturedProducts = products;
            ViewBag.About = about;

            return View();
        }

        public IActionResult Menu(string? category, string? q)
        {
            var categories = _dataService.GetCategories();
            var products = _dataService.GetProducts().Where(p => p.IsAvailable);

            if (!string.IsNullOrEmpty(category))
            {
                products = products.Where(p => p.CategoryId == category);
                ViewBag.CurrentCategory = category;
            }

            products = ProductSearchFilters.Apply(products, q);
            ViewBag.SearchQuery = q;
            ViewBag.Categories = categories;
            return View(products.ToList());
        }

        public IActionResult Cart()
        {
            return View();
        }

        [HttpPost]
        public IActionResult PlaceOrder(string customerName, string customerPhone, string customerEmail, string customerAddress, string notes, string cartItemsJson)
        {
            if (string.IsNullOrEmpty(customerName) || string.IsNullOrEmpty(customerPhone) || string.IsNullOrEmpty(cartItemsJson))
            {
                TempData["ErrorMessage"] = "Please fill in all required customer details and ensure your cart is not empty.";
                return RedirectToAction("Cart");
            }

            try
            {
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var cartItems = JsonSerializer.Deserialize<List<OrderItemHelper>>(cartItemsJson, options);
                
                if (cartItems == null || cartItems.Count == 0)
                {
                    TempData["ErrorMessage"] = "Your cart is empty.";
                    return RedirectToAction("Cart");
                }

                var order = new Order
                {
                    CustomerName = customerName,
                    CustomerPhone = customerPhone,
                    CustomerEmail = customerEmail ?? string.Empty,
                    CustomerAddress = customerAddress ?? "Store Pickup",
                    Notes = notes ?? string.Empty,
                    Status = "Pending",
                    AdminReply = "Thank you for baking with us! We have received your order and will confirm it shortly."
                };

                foreach (var item in cartItems)
                {
                    var product = _dataService.GetProduct(item.ProductId);
                    if (product != null)
                    {
                        order.Items.Add(new OrderItem
                        {
                            ProductId = product.Id,
                            ProductName = product.Name,
                            Quantity = item.Quantity,
                            UnitPrice = product.Price
                        });
                    }
                }

                _dataService.AddOrder(order);
                TempData["TrackedPhone"] = customerPhone;
                TempData["TrackedOrderId"] = order.Id;
                TempData["OrderPlaced"] = true;
                return RedirectToAction("OrderConfirmation", new { id = order.Id });
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Order processing failed: {ex.Message}";
                return RedirectToAction("Cart");
            }
        }


        // User Cancel Order
        [HttpPost]
        public IActionResult CancelOrder(string id)
        {
            var order = _dataService.GetOrder(id);
            if (order != null && order.Status.ToLower() == "pending")
            {
                order.Status = "Cancelled";
                _dataService.SaveOrder(order);
                TempData["SuccessMessage"] = "Your order has been cancelled.";
            }
            return RedirectToAction("OrderConfirmation", new { id = id });
        }

        [HttpGet]
        public IActionResult TrackOrders(string? phone, string? orderId)
        {
            if (!string.IsNullOrWhiteSpace(phone))
            {
                return TrackOrdersLookup(phone, orderId);
            }

            return View(new OrderTrackerViewModel { Phone = string.Empty, OrderId = orderId });
        }

        [HttpPost]
        [ActionName("TrackOrders")]
        public IActionResult TrackOrdersSubmit(string phone, string? orderId)
        {
            return TrackOrdersLookup(phone, orderId);
        }

        private IActionResult TrackOrdersLookup(string phone, string? orderId)
        {
            var model = new OrderTrackerViewModel
            {
                Phone = phone?.Trim() ?? string.Empty,
                OrderId = orderId?.Trim(),
                HasSearched = true
            };

            if (string.IsNullOrWhiteSpace(model.Phone))
            {
                model.ErrorMessage = "Please enter the mobile number you used when placing the order.";
                return View("TrackOrders", model);
            }

            if (!string.IsNullOrWhiteSpace(model.OrderId))
            {
                var order = _dataService.GetOrderForCustomer(model.OrderId, model.Phone);
                if (order == null)
                {
                    model.ErrorMessage = "No order found with that ID and phone number. Please check and try again.";
                    model.Orders = _dataService.GetOrdersByPhone(model.Phone);
                    return View("TrackOrders", model);
                }

                return RedirectToAction(nameof(OrderConfirmation), new { id = order.Id });
            }

            model.Orders = _dataService.GetOrdersByPhone(model.Phone);
            if (model.Orders.Count == 0)
            {
                model.ErrorMessage = "No orders found for this phone number at this shop.";
            }
            else if (model.Orders.Count == 1)
            {
                return RedirectToAction(nameof(OrderConfirmation), new { id = model.Orders[0].Id });
            }

            return View("TrackOrders", model);
        }

        public IActionResult OrderConfirmation(string id)
        {
            var order = _dataService.GetOrder(id);
            if (order == null)
            {
                return RedirectToAction(nameof(TrackOrders));
            }

            ViewBag.TrackedPhone = TempData["TrackedPhone"] ?? order.CustomerPhone;
            return View(order);
        }

        public IActionResult MyOrders()
        {
            return RedirectToAction(nameof(TrackOrders));
        }

        public IActionResult Privacy()
        {
            return View();
        }

        // Helper class for deserialization
        private class OrderItemHelper
        {
            public string ProductId { get; set; } = string.Empty;
            public int Quantity { get; set; }
        }
    }
}
