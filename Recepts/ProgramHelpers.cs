using Recipes.Business;
using Recipes.Data;

internal static class ProgramHelpers
{
	static void Main(string[] args)
	{
		CategoryService categoryService = new CategoryService();

		while (true)
		{
			Console.Clear();
			Console.ForegroundColor = ConsoleColor.Cyan;
			Console.WriteLine("Menu");
			Console.ResetColor();
			Console.WriteLine("1. Добави нова Категория (CREATE)");
			Console.WriteLine("2. Покажи всички Категории (READ)");
			Console.WriteLine("3. Редактирай Категория (UPDATE)");
			Console.WriteLine("4. Изтрий Категория (DELETE)");
			Console.WriteLine("5. Изход");
			Console.ForegroundColor = ConsoleColor.Cyan;
			Console.ResetColor();
			Console.Write("Избери опция (1-5): ");

			string choice = Console.ReadLine();

			switch (choice)
			{
				case "1":
					Console.Clear();
					Console.Write("Въведи име на новата категория: ");
					string title = Console.ReadLine();

					if (!string.IsNullOrEmpty(title))
					{
						Category newCat = new Category { Title = title };
						categoryService.Create(newCat);
						Console.ForegroundColor = ConsoleColor.Green;
						Console.WriteLine("\nКатегорията беше добавена в базата данни!");
					} else
					{
						Console.ForegroundColor = ConsoleColor.Red;
						Console.WriteLine("\nИмето не може да бъде празно!");
					}
					break;

				case "2":
					Console.Clear();
					Console.WriteLine("Списък с всички категории\n");
					List<Category> categories = categoryService.GetAll();

					if (categories.Count == 0)
					{
						Console.WriteLine("Няма намерени категории.");
					}
					foreach (var cat in categories)
					{
						Console.WriteLine($"ID: {cat.Id} | Име: {cat.Title}");
					}
					break;

				case "3":
					Console.Clear();
					Console.Write("Въведи ID на категорията за редакция: ");
					if (int.TryParse(Console.ReadLine(), out int updateId))
					{
						var catToUpdate = categoryService.GetById(updateId);
						if (catToUpdate != null)
						{
							Console.Write($"Въведи ново име за '{catToUpdate.Title}': ");
							string newTitle = Console.ReadLine();
							catToUpdate.Title = newTitle;
							categoryService.Update(catToUpdate);
							Console.ForegroundColor = ConsoleColor.Green;
							Console.WriteLine("\nКатегорията беше редактирана!");
						} else
						{
							Console.ForegroundColor = ConsoleColor.Red;
							Console.WriteLine("\nНе е намерена категория с такова ID.");
						}
					}
					break;

				case "4":
					Console.Clear();
					Console.Write("Въведи ID на категорията за ИЗТРИВАНЕ: ");
					if (int.TryParse(Console.ReadLine(), out int deleteId))
					{
						var catToDelete = categoryService.GetById(deleteId);
						if (catToDelete != null)
						{
							categoryService.Delete(deleteId);
							Console.ForegroundColor = ConsoleColor.Green;
							Console.WriteLine("\nКатегорията е изтрита успешно!");
						} else
						{
							Console.ForegroundColor = ConsoleColor.Red;
							Console.WriteLine("\nНе е намерена категория с такова ID.");
						}
					}
					break;

				case "5":
					Console.ForegroundColor = ConsoleColor.Yellow;
					Console.WriteLine("\nДовиждане!");
					Console.ResetColor();
					return;

				default:
					Console.ForegroundColor = ConsoleColor.Red;
					Console.WriteLine("\nНевалидна опция! Опитай пак.");
					break;
			}

			Console.ResetColor();
			Console.WriteLine("\nНатисни [Enter] за връщане към менюто...");
			Console.ReadLine();
		}
	}
}