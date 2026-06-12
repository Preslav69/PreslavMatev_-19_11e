using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Recipes.Data
{
	public class Recipe
	{
		[Key]
		public int Id { get; set; }  

		[Required]
		[MaxLength(20)]
		public string Title { get; set; } 
		[MaxLength(500)]
		public string Description { get; set; } 

		[MaxLength(100)]
		public string Comments { get; set; } 

		public int CategoryId { get; set; }
		public virtual Category Category { get; set; }
	}
}
