using Recipes.Business;
using Recipes.Data;
using NUnit.Framework;
using Recipes;
namespace Recipes_Test
{
	public class Tests
	{
        [TestFixture]
        public class DatabaseTests
        {
            private CategoryService _categoryService;

            [SetUp]
            public void Setup()
            {
                _categoryService = new CategoryService();
            }

            [Test]
            public void Test1_Create_ShouldAddNewCategory()
            {
                Category newCat = new Category { Title = "Тест Create" };
                _categoryService.Create(newCat);

                Assert.That(newCat.Id, Is.GreaterThan(0), "ID-то трябва да е по-голямо от 0 след запис.");
            }

            [Test]
            public void Test2_Read_ShouldReturnCategory()
            {
                Category newCat = new Category { Title = "Тест Read" };
                _categoryService.Create(newCat);

                var fetchedCategory = _categoryService.GetById(newCat.Id);

                Assert.That(fetchedCategory, Is.Not.Null);
                Assert.That(fetchedCategory.Title, Is.EqualTo("Тест Read"));
            }

            [Test]
            public void Test3_Update_ShouldChangeCategoryTitle()
            {
                Category catToUpdate = new Category { Title = "Старо Име" };
                _categoryService.Create(catToUpdate);

                catToUpdate.Title = "Ново Име";
                _categoryService.Update(catToUpdate);

                var updatedCategory = _categoryService.GetById(catToUpdate.Id);

                Assert.That(updatedCategory.Title, Is.EqualTo("Ново Име"));
            }

            [Test]
            public void Test4_Delete_ShouldRemoveCategory()
            {
                Category catToDelete = new Category { Title = "Тест Delete" };
                _categoryService.Create(catToDelete);

                _categoryService.Delete(catToDelete.Id);

                var deletedCategory = _categoryService.GetById(catToDelete.Id);

                Assert.That(deletedCategory, Is.Null);
            }
        }
    }
}