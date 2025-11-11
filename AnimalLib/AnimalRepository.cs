using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace AnimalLib
{
	public class AnimalRepository : IAnimalRepository
	{
		#region Instance Fields
		private List<Animal> _animals;
		private static int _nextId = 4;
		#endregion

		#region Constructor
		public AnimalRepository()
		{
			_animals = new List<Animal>();
			_animals.Add(new Animal(1, "Cat", 5, 800));
			_animals.Add(new Animal(2, "Cat", 2, 1200));
			_animals.Add(new Animal(3, "Bird", 13, 6000));
		}
		#endregion

		#region Methods
		public List<Animal> GetAll()
		{
			return _animals;
		}

		public List<Animal> Get(string? filterLetters, int? minAge, int? maxAge, int? minPrice, double? maxPrice, string? sortBy)
		{
			if (filterLetters != null)
			{
				_animals = _animals.Where(a => a.Category != null && a.Category.Contains(filterLetters, StringComparison.OrdinalIgnoreCase)).ToList();
			}
			if (minAge != 0)
			{
				_animals = _animals.Where(a => a.Age >= minAge).ToList();
			}
			if (maxAge != 0)
			{
				_animals = _animals.Where(a => a.Age <= maxAge).ToList();
			}
			if (minPrice != 0)
			{
				_animals = _animals.Where(a => a.Price >= minPrice).ToList();
			}
			if (maxPrice != 0)
			{
				_animals = _animals.Where(a => a.Price <= maxPrice).ToList();
			}
			if (sortBy != null)
			{
				if (sortBy == "Category")
				{
					_animals = _animals.OrderBy(a => a.Category).ToList();
				}
				else if (sortBy == "Age")
				{
					_animals = _animals.OrderBy(a => a.Age).ToList();
				}
				else if (sortBy == "Price")
				{
					_animals = _animals.OrderBy(a => a.Price).ToList();
				}
			}
			return _animals;
		}
		public Animal GetById(int id)
		{
			foreach (Animal a in _animals)
			{
				if (a.Id == id)
					return a;
			}
			return null;
		}
		public List<Animal> GetByCategory(string category)
		{
			List<Animal> animals = new List<Animal>();
			foreach (Animal a in _animals)
			{
				if (a.Category == category)
					animals.Add(a);
			}
			return animals;
		}
		public Animal Add(Animal animal)
		{
			animal.Id = _nextId++;
			_animals.Add(animal);
			return animal;
		}
		public Animal Delete(int Id)
		{
			Animal animal = GetById(Id);
			_animals.Remove(animal);
			return animal;
		}
		public Animal Update(int id, Animal animal)
		{
			Animal animalToUpdate = GetById(id);
			animalToUpdate = animal;
			animal.Id = id;
			return animal;
		}
		#endregion
	}
}
