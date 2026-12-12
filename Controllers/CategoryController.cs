using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using WebApplication2.Models;
using WebApplication2.Models.Repositories;

namespace WebApplication2.Controllers
{
    [Authorize(Roles = "Admin,Manager")]

    public class CategoryController : Controller
    {
        private readonly ICategoryRepository repository;

        public CategoryController(ICategoryRepository repository)
        {
            this.repository = repository;
        }
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            ViewData["Categories"] = repository.GetAll();
            base.OnActionExecuting(context);
        }

        [AllowAnonymous]

        public IActionResult Index()
        {
            return View(repository.GetAll());
        }
        [AllowAnonymous]

        public IActionResult Details(int id)
        {
            var category = repository.GetById(id);
            return category is null ? NotFound() : View(category);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("CategoryName")] Category category)
        {
            if (!ModelState.IsValid)
            {
                return View(category);
            }

            repository.Add(category);
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var category = repository.GetById(id);
            return category is null ? NotFound() : View(category);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, [Bind("CategoryName")] Category category)
        {
            if (repository.GetById(id) is null)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                category.CategoryId = id;
                return View(category);
            }

            category.CategoryId = id;
            if (repository.Update(category) is null)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(int id)
        {
            var category = repository.GetById(id);
            return category is null ? NotFound() : View(category);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var category = repository.GetById(id);
            if (category is null)
            {
                return NotFound();
            }

            if (category.Products.Count > 0)
            {
                ModelState.AddModelError(string.Empty, "Cette catégorie contient des produits et ne peut pas être supprimée.");
                return View("Delete", category);
            }

            repository.Delete(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
