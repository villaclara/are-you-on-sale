using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.ReplyMarkups;

namespace Bot.MinimalApi.UserCommands;

public class StartCmd(long chatId, TelegramBotClient bot) : IUserCommand
{
	public long ChatId => chatId;

	public async Task<Message> ExecuteMeAsync()
	{
		var replyMarkup = new ReplyKeyboardMarkup()
			.AddButton(new KeyboardButton("Товари"))
			.AddButton(new KeyboardButton("Додати товар"));
		replyMarkup.OneTimeKeyboard = true;
		replyMarkup.ResizeKeyboard = true;

		return await bot.SendTextMessageAsync(ChatId, "Привіт!\nПросто додай товар і я автоматично буду перевіряти та сповіщати тебе коли зміниться ціна на товар.\n" +
			"\nВикористовуй меню зліва для перегляду доступних команд. Або ж включи мою клавіатуру (іконка зліва від смайлика в полі тексту)." +
			"\nДоступні команди: \n<b>/add</b> - Додати товар до трекінгу.\n<b>/getall</b> - Отримати мої всі товари.",
			parseMode: Telegram.Bot.Types.Enums.ParseMode.Html,
			replyMarkup: replyMarkup);
	}
}
