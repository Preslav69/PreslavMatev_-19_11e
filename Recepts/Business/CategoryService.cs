using Recipes.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Recipes.Business
{
	public class CategoryService
	{
		private readonly AppDbContext _context = new AppDbContext();

		public void Create(Category category)
		{
			_context.Categories.Add(category);
			_context.SaveChanges();
		}

		public Category GetById(int id) => _context.Categories.Find(id);
		public List<Category> GetAll() => _context.Categories.ToList();

		public void Update(Category category)
		{
			var existing = _context.Categories.Find(category.Id);
			if (existing != null)
			{
				existing.Title = category.Title;
				_context.SaveChanges();
			}
		}

		public void Delete(int id)
		{
			var category = _context.Categories.Find(id);
			if (category != null)
			{
				_context.Categories.Remove(category);
				_context.SaveChanges();
			}
		}
	}
}
