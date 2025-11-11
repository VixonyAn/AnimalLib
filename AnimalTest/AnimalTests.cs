using AnimalLib;
namespace AnimalTest
{
	[TestClass]
	public sealed class AnimalTests
	{
		#region Test Animal
		[TestMethod]
		public void TestCategoryValid()
		{
			//Arrange
			Animal cat = new Animal("Cat", 5, 800);

			//Act
			string category = cat.Category;

			//Assert
			Assert.AreEqual("Cat", category);
		}

		[TestMethod]
		[ExpectedException(typeof(ArgumentException))]
		public void TestCategoryFail()
		{
			//Arrange
			Animal cat = new Animal("C", 5, 800);

			//Act

			//Assert
			Assert.Fail();
		}

		[TestMethod]
		public void TestPriceValid()
		{
			//Arrange
			Animal cat = new Animal("Cat", 5, 10);

			//Act
			string category = cat.Category;

			//Assert
			Assert.AreEqual("Cat", category);
		}

		[TestMethod]
		[ExpectedException(typeof(ArgumentException))]
		public void TestPriceFail()
		{
			//Arrange
			Animal cat = new Animal("Cat", 5, 12000);

			//Act

			//Assert
			Assert.Fail();
		}
		#endregion

		#region Test AnimalRepository
		[TestMethod]
		public void TestGetById()
		{
			//Arrange
			IAnimalRepository repo = new AnimalRepository();

			//Act
			Animal animalSearch = repo.GetById(1);
			Animal animalExisting = new Animal(1, "Cat", 5, 800);

			//Assert
			Assert.AreEqual(animalExisting.Id, animalSearch.Id);
			Assert.AreEqual(animalExisting.Category, animalSearch.Category);
			Assert.AreEqual(animalExisting.Age, animalSearch.Age);
			Assert.AreEqual(animalExisting.Price, animalSearch.Price);
		}

		[TestMethod]
		public void TestGetByIdNotFound()
		{
			//Arrange
			IAnimalRepository repo = new AnimalRepository();

			//Act
			Animal animalSearch = repo.GetById(0);

			//Assert
			Assert.AreEqual(null, animalSearch);
		}

		[TestMethod]
		public void TestGetByCategory()
		{
			//Arrange
			IAnimalRepository repo = new AnimalRepository();
			string category = "Cat";

			//Act
			List<Animal> foundAnimals = repo.GetByCategory(category);

			//Assert
			Assert.AreEqual(2, foundAnimals.Count);
		}

		[TestMethod]
		public void TestGetByCategoryFail()
		{
			//Arrange
			IAnimalRepository repo = new AnimalRepository();
			string category = "Dog";

			//Act
			List<Animal> foundAnimals = repo.GetByCategory(category);

			//Assert
			Assert.AreEqual(0, foundAnimals.Count);
		}

		[TestMethod]
		public void TestAdd()
		{
			//Arrange
			IAnimalRepository repo = new AnimalRepository();
			List<Animal> animalList = repo.Get(null);
			int countBefore = animalList.Count;

			//Act
			repo.Add(new Animal("Dog", 3, 950));
			animalList = repo.Get(null);
			int countAfter = animalList.Count;

			//Assert
			Assert.AreEqual(countBefore+1, countAfter);
		}

		[TestMethod]
		[ExpectedException(typeof(ArgumentException))]
		public void TestAddFail()
		{
			//Arrange
			IAnimalRepository repo = new AnimalRepository();

			//Act
			repo.Add(new Animal("Frog", 8, 5));

			//Assert
			Assert.Fail();
		}
		#endregion
	}
}
