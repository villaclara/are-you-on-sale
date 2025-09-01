using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models.Entities;

public record class User
{
	/// <summary>
	/// Id - ChatId from telegram.
	/// </summary>
	public long Id { get; set; }

	/// <summary>
	/// Collection of all products for this instance of user.
	/// </summary>
	public ICollection<Product> Products { get; set; } = [];
}
