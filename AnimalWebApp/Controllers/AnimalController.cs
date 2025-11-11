using AnimalLib;
using Microsoft.AspNetCore.Mvc;

namespace AnimalWebApp.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class AnimalController : Controller
	{
		private AnimalRepository repo;

		public AnimalController(AnimalRepository rep)
		{ // Dependency Injection
			repo = rep;
		}

		// GET: api/<AnimalController>
		[HttpGet]
		public IEnumerable<Animal> Get()
		{
			return repo.Get(null, null, null, null, null, null);
		}

		// GET api/<AnimalController>/2
		[HttpGet("{id}")]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public Animal Get(int id)
		{
			return repo.GetById(id);
		}

		// GET api/<AnimalController>/Cat
		[HttpGet("{category}")]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public IEnumerable<Animal> Get(string category)
		{
			return repo.GetByCategory(category);
		}

		// POST api/<AnimalController>
		[HttpPost]
		public void Post([FromBody] Animal value)
		{
			repo.Add(value);
		}

		// PUT api/<AnimalController>/3
		[HttpPut("{id}")]
		[ProducesResponseType(StatusCodes.Status201Created)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		public void Put(int id, [FromBody] Animal value)
		{
			repo.Update(id, value);
		}

		// DELETE api/<AnimalController>/3
		[HttpDelete("{id}")]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public void Delete(int id)
		{
			repo.Delete(id);
		}
	}
}