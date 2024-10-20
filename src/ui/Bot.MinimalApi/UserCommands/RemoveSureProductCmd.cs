using Core.Interfaces;
using Telegram.Bot;
using Telegram.Bot.Types;

namespace Bot.MinimalApi.UserCommands;


/// <summary>
/// The command should only be called when returning back from deleting the <see cref="Models.Entities.Product"/> instance.
/// </summary>
/// <param name="chatId"></param>
/// <param name="pId"></param>
/// <param name="messageId"></param>
/// <param name="bot"></param>
/// <param name="productService"></param>
public class RemoveSureProductCmd(long chatId, Guid pId, int messageId, TelegramBotClient bot, IProductService productService) : IUserCommand
{
	public long ChatId => chatId;

	public async Task<Message> ExecuteMeAsync()
	{
		bool result = await productService.DeleteProductOfUserAsync(ChatId, pId);

		if (result)
		{
			var cmd = new GetAllProductsCmd(ChatId, productService, bot, editCurrentMessage: true, messageId: (int)messageId);
			return await cmd.ExecuteMeAsync();
		}

		var cmd1 = new GetSingleProductCmd(ChatId, pId, messageId, productService, bot);
		return await cmd1.ExecuteMeAsync();
	}
}
