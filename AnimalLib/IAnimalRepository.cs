
namespace AnimalLib
{
	public interface IAnimalRepository
	{
		Animal Add(Animal animal);
		Animal Delete(int Id);
		List<Animal> Get(string? sortby);
		List<Animal> GetByCategory(string category);
		Animal GetById(int id);
		Animal Update(int id, Animal animal);
	}
}