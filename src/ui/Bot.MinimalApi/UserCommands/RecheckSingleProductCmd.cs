using Bot.MinimalApi.Extensions;
using Bot.MinimalApi.Utils;
using Core.EventArgs;
using Core.Interfaces;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.ReplyMarkups;

namespace Bot.MinimalApi.UserCommands;

public class RecheckSingleProductCmd(long chatId, Guid pId, int messageId, ITrackProductService trackService, TelegramBotClient bot, IProductService productService) : IUserCommand
{
	public long ChatId => chatId;

	private bool _isPChanged = false;

	public async Task<Message> ExecuteMeAsync()
	{
		trackService.ProductChanged += HandleProductChanged;

		var product = productService.GetProductByIdForUser(pId, ChatId);
		if (product != null)
		{
			await trackService.DoPriceCheckForSingleProductAsync(product);

			if (!_isPChanged)
			{
				var inlineKb = new InlineKeyboardMarkup()
				.AddButton(InlineKeyboardButton.WithCallbackData("Речек ціни", ConstantCommands.CHCK_PRODUCT_CMD + " " + product.ProductId))
				.AddButton(InlineKeyboardButton.WithCallbackData("Видалити", ConstantCommands.DEL_SINGLE_PRODUCT_CMD + " " + product.ProductId))
				.AddNewRow()
				.AddButton(InlineKeyboardButton.WithCallbackData("Назад", ConstantCommands.BACK_TO_LIST_EDIT_MSG_CMD));

				return await bot.EditMessageTextAsync(ChatId, messageId,
					$"[{DateTime.Now}]" + "\nТовар не змінився.\n\n" + product.ToHtml_ProductFull(), parseMode: Telegram.Bot.Types.Enums.ParseMode.Html,
					replyMarkup: inlineKb);
			}
		}
		trackService.ProductChanged -= HandleProductChanged;

		return null;
	}

	private async void HandleProductChanged(object? sender, ProductChangedEventArgs args)
	{
		_isPChanged = true;

		var inlineKb = new InlineKeyboardMarkup()
				.AddButton(InlineKeyboardButton.WithUrl("Відкрити в Веб", args.OldProduct.OriginLink));

		await bot.SendTextMessageAsync(ChatId,
			args.To_Html_ProductChangedArgsToString(),
			parseMode: Telegram.Bot.Types.Enums.ParseMode.Html,
			replyMarkup: inlineKb);

	}

}
