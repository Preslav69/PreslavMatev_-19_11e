using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Recipes.Data
{
	public class User
	{
		[Key]
		public int Id { get; set; }

		[Required]
		[MaxLength(20)]
		public string FirstName { get; set; }  

		[Required]
		[MaxLength(20)]
		public string LastName { get; set; }

		[Required]
		[Range(18, 81)]
		public int Age { get; set; } 

		[Required]
		[MaxLength(20)]
		public string Username { get; set; } 

		[Required]
		[MaxLength(70)]
		public string Password { get; set; } 

		[Required]
		[MaxLength(20)]
		public string Email { get; set; } 

		public virtual ICollection<Recipe> Recipes { get; set; } = new List<Recipe>();
	}
}
