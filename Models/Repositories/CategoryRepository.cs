using Microsoft.EntityFrameworkCore;

namespace WebApplication2.Models.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly AppDbContext context;
        public CategoryRepository(AppDbContext context)
        {
            this.context = context;
        }
        public void Add(Category t)
        {
            context.Categories.Add(t);
            context.SaveChanges();
        }
        public void Delete(int CategoryId)
        {
            Category? c1 = context.Categories.Find(CategoryId);
            if (c1 != null)
            {
                context.Categories.Remove(c1);
                context.SaveChanges();
            }
        }
        public IList<Category> GetAll()
        {
            return context.Categories
                .Include(c => c.Products)
                .OrderBy(c => c.CategoryName)
                .ToList();
        }
        public Category? GetById(int CategoryId)
        {
            return context.Categories
                .Include(c => c.Products)
                .SingleOrDefault(c => c.CategoryId == CategoryId);
        }
        public Category? Update(Category t)
        {
            var existingCategory = context.Categories.Find(t.CategoryId);
            if (existingCategory != null)
            {
                existingCategory.CategoryName = t.CategoryName;
                // Update other properties as needed
                context.SaveChanges();
            }
            return existingCategory;
        }
    }

}

