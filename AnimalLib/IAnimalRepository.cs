
namespace AnimalLib
{
	public interface IAnimalRepository
	{
		Animal Add(Animal animal);
		Animal Delete(int Id);
		List<Animal> GetAll();
		List<Animal> Get(string? filterLetters, int? minAge, int? maxAge, int? minPrice, double? maxPrice, string? sortBy);
		List<Animal> GetByCategory(string category);
		Animal GetById(int id);
		Animal Update(int id, Animal animal);
	}
}