using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using WebApplication2.Models;
using WebApplication2.Models.Help;
using WebApplication2.Models.Repositories;
using WebApplication2.ViewModels;

namespace WebApplication2.Controllers
{
    public class PanierController : Controller
    {
        readonly IProductRepository productRepository;
        readonly ICategoryRepository categoryRepository;
        readonly IOrderRepository orderRepository;
        private readonly UserManager<IdentityUser> userManager;

        public PanierController(IProductRepository productRepository,
                                ICategoryRepository categoryRepository,
                                IOrderRepository orderRepository,
                                UserManager<IdentityUser> userManager)
        {
            this.productRepository = productRepository;
            this.categoryRepository = categoryRepository;
            this.orderRepository = orderRepository;
            this.userManager = userManager;
        }

        // Alimente le menu latéral des catégories
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            ViewData["Categories"] = categoryRepository.GetAll();
            base.OnActionExecuting(context);
        }

        public IActionResult Index()
        {
            ViewBag.Liste = ListeCart.Instance.Items;
            ViewBag.total = ListeCart.Instance.GetSubTotal();
            return View();
        }

        public IActionResult AddProduct(int id)
        {
            var product = productRepository.GetById(id);
            if (product is null) return NotFound();

            var dejaDansLePanier = ListeCart.Instance.Items
                .FirstOrDefault(i => i.Prod.ProductId == id)?.quantite ?? 0;

            if (dejaDansLePanier + 1 > product.QteStock)
            {
                TempData["ErrorMessage"] = $"Stock insuffisant pour « {product.Name} » (disponible : {product.QteStock}).";
                return RedirectToAction("Index", "Product");
            }

            ListeCart.Instance.AddItem(product);

            ViewBag.Liste = ListeCart.Instance.Items;
            ViewBag.total = ListeCart.Instance.GetSubTotal();
            return View();
        }

        [HttpPost]
        public IActionResult PlusProduct(int id)
        {
            var product = productRepository.GetById(id);
            if (product is null) return NotFound();

            var dejaDansLePanier = ListeCart.Instance.Items
                .FirstOrDefault(i => i.Prod.ProductId == id)?.quantite ?? 0;

            if (dejaDansLePanier + 1 > product.QteStock)
            {
                TempData["ErrorMessage"] = $"Stock insuffisant pour « {product.Name} » (disponible : {product.QteStock}).";
                return Json(new { ct = 0 });
            }

            ListeCart.Instance.AddItem(product);
            var trouve = ListeCart.Instance.Items.FirstOrDefault(i => i.Prod.ProductId == id);

            return Json(new
            {
                ct = 1,
                Total = ListeCart.Instance.GetSubTotal(),
                Quatite = trouve?.quantite ?? 0,
                TotalRow = trouve?.TotalPrice ?? 0f
            });
        }

        [HttpPost]
        public IActionResult MinusProduct(int id)
        {
            var product = productRepository.GetById(id);
            if (product is null) return NotFound();

            ListeCart.Instance.SetLessOneItem(product);
            var trouve = ListeCart.Instance.Items.FirstOrDefault(i => i.Prod.ProductId == id);

            if (trouve != null)
            {
                return Json(new
                {
                    ct = 1,
                    Total = ListeCart.Instance.GetSubTotal(),
                    Quatite = trouve.quantite,
                    TotalRow = trouve.TotalPrice
                });
            }
            return Json(new { ct = 0, Total = ListeCart.Instance.GetSubTotal() });
        }

        [HttpPost]
        public IActionResult RemoveProduct(int id)
        {
            var product = productRepository.GetById(id);
            if (product is null) return NotFound();

            ListeCart.Instance.RemoveItem(product);
            return Json(new { Total = ListeCart.Instance.GetSubTotal() });
        }

        // ---------- Commande ----------

        // GET: /Panier/Checkout
        [Authorize]
        [HttpGet]
        public IActionResult Checkout()
        {
            var cartItems = ListeCart.Instance.Items.ToList();
            if (cartItems.Count == 0)
            {
                return RedirectToAction(nameof(Index));
            }

            var viewModel = new OrderViewModel
            {
                CartItems = cartItems.Select(item => new CartItemViewModel
                {
                    ProductName = item.Prod.Name,
                    Quantity = item.quantite,
                    Price = item.Prod.Price
                }).ToList(),
                TotalAmount = ListeCart.Instance.GetSubTotal()
            };
            return View(viewModel);
        }

        // POST: /Panier/Checkout
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(OrderViewModel model)
        {
            var user = await userManager.GetUserAsync(User);
            if (user == null)
            {
                TempData["ErrorMessage"] = "Utilisateur non authentifié.";
                return RedirectToAction("Login", "Account", new { returnUrl = Request.Path });
            }

            var cartItems = ListeCart.Instance.Items.ToList();
            if (cartItems.Count == 0)
            {
                return RedirectToAction(nameof(Index));
            }

            // Les articles et le montant viennent toujours du panier côté serveur
            model.CartItems = cartItems.Select(item => new CartItemViewModel
            {
                ProductName = item.Prod.Name,
                Quantity = item.quantite,
                Price = item.Prod.Price
            }).ToList();
            model.TotalAmount = ListeCart.Instance.GetSubTotal();

            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Une erreur est survenue. Veuillez vérifier les informations.";
                return View(model);
            }

            var order = new Order
            {
                CustomerName = user.UserName ?? string.Empty,
                Email = user.Email ?? string.Empty,
                Address = model.Address,
                TotalAmount = model.TotalAmount,
                OrderDate = DateTime.Now,
                UserId = user.Id,
                Items = model.CartItems.Select(item => new OrderItem
                {
                    ProductName = item.ProductName,
                    Quantity = item.Quantity,
                    Price = item.Price
                }).ToList()
            };

            var quantites = cartItems.ToDictionary(i => i.Prod.ProductId, i => i.quantite);

            if (!orderRepository.TryPlaceOrder(order, quantites, out var erreur))
            {
                ModelState.AddModelError(string.Empty, erreur ?? "Impossible de valider la commande.");
                return View(model);
            }

            ListeCart.Instance.Items.Clear();
            TempData["SuccessMessage"] = "Votre commande a été passée avec succès.";
            return RedirectToAction(nameof(Confirmation), new { orderId = order.Id });
        }

        // GET: /Panier/Confirmation
        [Authorize]
        public async Task<IActionResult> Confirmation(int orderId)
        {
            var user = await userManager.GetUserAsync(User);
            var order = orderRepository.GetById(orderId);

            // Un utilisateur ne peut voir que ses propres commandes
            if (order == null || user == null || order.UserId != user.Id)
            {
                return NotFound();
            }
            return View(order);
        }
    }
}