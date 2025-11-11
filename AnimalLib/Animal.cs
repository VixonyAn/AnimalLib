namespace AnimalLib
{
    public class Animal
    {
		public int Id { get; set; }
		public string Category { get; set; }
		public int Age { get; set; }
		public double Price { get; set; }

		public Animal(string category, int age, double price)
		{
			if (category.Length < 2) { throw new ArgumentException("Category must be at least 2 characters long"); }
			Category = category;
			if (age <= 0) { throw new ArgumentException("Age cannot be 0 or negative"); }
			Age = age;
			if (price < 10 || price > 10000) { throw new ArgumentException("Price must be between 10 and 10000"); }
			Price = price;
		}

		public Animal(int id, string category, int age, double price)
		{
			Id = id;
			if (category.Length < 2) { throw new ArgumentException("Category must be at least 2 characters long"); }
			Category = category;
			if (age <= 0) { throw new ArgumentException("Age cannot be 0 or negative"); }
			Age = age;
			if (price < 10 || price > 10000) { throw new ArgumentException("Price must be between 10 and 10000"); }
			Price = price;
		}

		public override string ToString()
		{
			return $"Id: {Id}\n" +
				   $"Category: {Category}" +
				   $"Age: {Age}" +
				   $"Price: {Price}";
		}
	}
}
