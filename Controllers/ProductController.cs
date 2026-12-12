using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebApplication2.Models;
using WebApplication2.Models.Repositories;
using WebApplication2.ViewModels;
using Microsoft.AspNetCore.Mvc.Filters;

namespace WebApplication2.Controllers
{
    [Authorize(Roles = "Admin,Manager")]

    public class ProductController : Controller
    {
        private const long MaxImageSizeBytes = 5 * 1024 * 1024;
        private static readonly HashSet<string> AllowedImageExtensions = new(StringComparer.OrdinalIgnoreCase)
        {
            ".jpg", ".jpeg", ".png", ".gif", ".webp"
        };

        private readonly IProductRepository repository;
        private readonly ICategoryRepository categoryRepository;
        private readonly IWebHostEnvironment hostingEnvironment;
        public ProductController(IProductRepository repository, ICategoryRepository categoryRepository, IWebHostEnvironment hostingEnvironment)
        {
            this.repository = repository;
            this.categoryRepository = categoryRepository;
            this.hostingEnvironment = hostingEnvironment;
        }
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            ViewData["Categories"] = categoryRepository.GetAll();
            base.OnActionExecuting(context);
        }
        [AllowAnonymous]
        public IActionResult Index(int? categoryId, int page = 1)
        {
            const int pageSize = 4;

            IQueryable<Product> productsQuery = repository.GetAllProducts();

            if (categoryId.HasValue)
            {
                productsQuery = productsQuery.Where(p => p.CategoryId == categoryId);
            }

            var totalProducts = productsQuery.Count();
            var totalPages = (int)Math.Ceiling((double)totalProducts / pageSize);
            page = Math.Clamp(page, 1, Math.Max(totalPages, 1));

            var products = productsQuery
                .OrderBy(p => p.Name)               // un tri est nécessaire pour Skip/Take
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.TotalPages = totalPages;
            ViewBag.CurrentPage = page;
            ViewBag.CategoryId = categoryId;

            return View(products);
        }
        [AllowAnonymous]

        public IActionResult Details(int id)
        {
            var product = repository.GetById(id);
            return product is null ? NotFound() : View(product);
        }

        public IActionResult Create()
        {
            PopulateCategories();
            return View(new CreateViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateViewModel model)
        {
            ValidateCategory(model.CategoryId);

            if (model.ImagePath is not null)
            {
                ValidateImage(model.ImagePath, nameof(model.ImagePath));
            }

            if (!ModelState.IsValid)
            {
                PopulateCategories(model.CategoryId);
                return View(model);
            }

            var webRootPath = hostingEnvironment.WebRootPath
                ?? Path.Combine(hostingEnvironment.ContentRootPath, "wwwroot");
            var uploadsFolder = Path.Combine(webRootPath, "images");
            Directory.CreateDirectory(uploadsFolder);

            var uniqueFileName = $"{Guid.NewGuid():N}{Path.GetExtension(model.ImagePath!.FileName)}";
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);
            await using (var stream = new FileStream(filePath, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            {
                await model.ImagePath.CopyToAsync(stream);
            }

            var product = new Product
            {
                Name = model.Name,
                Price = model.Price,
                QteStock = model.QteStock,
                CategoryId = model.CategoryId,
                Image = uniqueFileName
            };

            repository.Add(product);
            return RedirectToAction(nameof(Details), new { id = product.ProductId });
        }

        public IActionResult Edit(int id)
        {
            var product = repository.GetById(id);
            if (product is null)
            {
                return NotFound();
            }

            PopulateCategories(product.CategoryId);
            var model = new EditViewModel
            {
                ProductId = product.ProductId,
                Name = product.Name,
                Price = product.Price,
                QteStock = product.QteStock,
                CategoryId = product.CategoryId,
                ExistingImagePath = product.Image
            };
            return View(model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditViewModel model)
        {
            var existingProduct = repository.GetById(model.ProductId);
            if (existingProduct is null)
            {
                return NotFound();
            }

            // La nouvelle image est facultative en modification
            ModelState.Remove(nameof(model.ImagePath));
            ModelState.Remove(nameof(model.ExistingImagePath));

            ValidateCategory(model.CategoryId);
            if (model.ImagePath is { Length: > 0 })
            {
                ValidateImage(model.ImagePath, nameof(model.ImagePath));
            }

            if (!ModelState.IsValid)
            {
                model.ExistingImagePath = existingProduct.Image;
                PopulateCategories(model.CategoryId);
                return View(model);
            }

            var oldImage = existingProduct.Image;

            var product = new Product
            {
                ProductId = model.ProductId,
                Name = model.Name,
                Price = model.Price,
                QteStock = model.QteStock,
                CategoryId = model.CategoryId,
                Image = oldImage
            };

            if (model.ImagePath is { Length: > 0 })
            {
                product.Image = await SaveImageAsync(model.ImagePath);
            }

            if (repository.Update(product) is null)
            {
                return NotFound();
            }

            // Si une nouvelle image a été envoyée, on supprime l'ancienne
            if (product.Image != oldImage && !string.IsNullOrEmpty(oldImage))
            {
                var webRootPath = hostingEnvironment.WebRootPath
                    ?? Path.Combine(hostingEnvironment.ContentRootPath, "wwwroot");
                var oldPath = Path.Combine(webRootPath, "images", Path.GetFileName(oldImage));
                if (System.IO.File.Exists(oldPath))
                {
                    System.IO.File.Delete(oldPath);
                }
            }

            return RedirectToAction(nameof(Details), new { id = model.ProductId });
        }


        public IActionResult Delete(int id)
        {
            var product = repository.GetById(id);
            return product is null ? NotFound() : View(product);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            if (repository.GetById(id) is null)
            {
                return NotFound();
            }

            repository.Delete(id);
            return RedirectToAction(nameof(Index));
        }

        private void PopulateCategories(int? selectedCategoryId = null)
        {
            var categories = categoryRepository.GetAll();
            ViewBag.HasCategories = categories.Count > 0;
            ViewBag.CategoryId = new SelectList(categories, "CategoryId", "CategoryName", selectedCategoryId);
        }

        private void ValidateCategory(int categoryId)
        {
            if (categoryRepository.GetById(categoryId) is null)
            {
                ModelState.AddModelError(nameof(Product.CategoryId), "Veuillez sélectionner une catégorie valide.");
            }
        }

        private void ValidateImage(IFormFile imageFile, string modelStateKey)
        {
            var extension = Path.GetExtension(imageFile.FileName);
            if (!AllowedImageExtensions.Contains(extension))
            {
                ModelState.AddModelError(modelStateKey, "Choisissez une image JPG, PNG, GIF ou WebP.");
            }
            else if (imageFile.Length > MaxImageSizeBytes)
            {
                ModelState.AddModelError(modelStateKey, "L’image ne doit pas dépasser 5 Mo.");
            }
        }

        private async Task<string> SaveImageAsync(IFormFile imageFile)
        {
            var webRootPath = hostingEnvironment.WebRootPath
                ?? Path.Combine(hostingEnvironment.ContentRootPath, "wwwroot");
            var uploadsFolder = Path.Combine(webRootPath, "images");
            Directory.CreateDirectory(uploadsFolder);

            var uniqueFileName = $"{Guid.NewGuid():N}{Path.GetExtension(imageFile.FileName)}";
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);
            await using var stream = new FileStream(filePath, FileMode.CreateNew, FileAccess.Write, FileShare.None);
            await imageFile.CopyToAsync(stream);
            return uniqueFileName;
        }
    }
}
