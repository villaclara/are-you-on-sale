using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models.Entities;

public record class Shop
{
	/// <summary>
	/// Id of the Shop.
	/// </summary>
	public int Id { get; set; }

	/// <summary>
	/// Name of the Shop.
	/// </summary>
	public required string Name { get; set; }

	/// <summary>
	/// Default link for the Shop.
	/// </summary>
	public string DefaultLink { get; set; } = null!;
}
