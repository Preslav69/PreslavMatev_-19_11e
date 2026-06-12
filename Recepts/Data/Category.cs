using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Recipes.Data
{
	public class Category
	{
		[Key]
		public int Id { get; set; } 

		[Required]
		[MaxLength(20)]
		public string Title { get; set; }  

		public virtual ICollection<Recipe> Recipes { get; set; } = new List<Recipe>();
	}
}
