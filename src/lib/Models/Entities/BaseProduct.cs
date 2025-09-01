using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Models.Enums;

namespace Models.Entities;

public record class BaseProduct
{
	/// <summary>
	/// Id.
	/// </summary>
	public int Id { get; set; }

	/// <summary>
	/// Name of the product.
	/// </summary>
	public string Name { get; set; } = null!;

	/// <summary>
	/// Link where product was retrieved.
	/// </summary>
	public string OriginLink { get; set; } = null!;

	/// <summary>
	/// Id of the Shop for product.
	/// </summary>
	public int ShopId { get; set; }

	/// <summary>
	/// Base price for the product.
	/// </summary>
	public decimal OriginPrice { get; set; }

	/// <summary>
	/// Current price for the product in case there is ALREADY a sale.
	/// </summary>
	public decimal CurrentPrice { get; set; }

	public Shop Shop { get; set; } = null!;
}
