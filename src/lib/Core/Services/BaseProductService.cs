using Core.Interfaces;
using Core.Services.ShopServices;
using Models.Entities;
using Models.Enums;

namespace Core.Services;

public class BaseProductService : IBaseProductService
{
	public async Task<BaseProduct?> GetProductBaseFromOriginAsync(int i, string originUrl)
	{
		//return originType switch
		//{
		//	OriginType.RZ => await RZ_Collector.GetProductBaseFromShopAsync(originUrl),
		//	_ => throw new Exception()
		//};

		return await RZ_Collector.GetProductBaseFromShopAsync(originUrl);
	}

	public Task<BaseProduct?> TryGetProductBaseFromAnyOriginAsync(string originUrl)
	{
		throw new NotImplementedException();
	}


}
