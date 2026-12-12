using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using WebApplication2.Models.Repositories;

namespace WebApplication2.Controllers
{
    [Authorize]
    public class CommandeController : Controller
    {
        readonly IOrderRepository orderRepository;
        readonly ICategoryRepository categoryRepository;
        readonly UserManager<IdentityUser> userManager;

        public CommandeController(IOrderRepository orderRepository,
                                  ICategoryRepository categoryRepository,
                                  UserManager<IdentityUser> userManager)
        {
            this.orderRepository = orderRepository;
            this.categoryRepository = categoryRepository;
            this.userManager = userManager;
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            ViewData["Categories"] = categoryRepository.GetAll();
            base.OnActionExecuting(context);
        }

        // Mes commandes
        public async Task<IActionResult> Index()
        {
            var user = await userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            ViewData["Titre"] = "Mes commandes";
            ViewData["ToutesLesCommandes"] = false;
            return View(orderRepository.GetByUserId(user.Id));
        }

        // Toutes les commandes (Admin / Manager)
        [Authorize(Roles = "Admin,Manager")]
        public IActionResult Toutes()
        {
            ViewData["Titre"] = "Toutes les commandes";
            ViewData["ToutesLesCommandes"] = true;
            return View("Index", orderRepository.GetAll());
        }

        // Détail d'une commande
        public async Task<IActionResult> Details(int id)
        {
            var user = await userManager.GetUserAsync(User);
            var order = orderRepository.GetById(id);
            if (order == null || user == null) return NotFound();

            bool estGestionnaire = User.IsInRole("Admin") || User.IsInRole("Manager");
            if (order.UserId != user.Id && !estGestionnaire)
            {
                return Forbid();
            }
            return View(order);
        }
    }
}