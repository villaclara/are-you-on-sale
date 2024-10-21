using Bot.MinimalApi.Utils;
using Core.Interfaces;
using Telegram.Bot;
using Telegram.Bot.Types;

namespace Bot.MinimalApi.UserCommands;

public class UserCommandFactory(
	IProductBaseService productBaseService,
	IProductService productService,
	ITrackProductService trackProductService,
	TelegramBotClient bot) : IUserCommandFactory
{
	public IUserCommand CreateUserCmdFromMessage(Message message)
	{
		if (message.Text!.StartsWith("https"))
		{
			message.Text = ConstantCommands.ADD_NEW_PRODUCT_LINK_SENT_CMD + " " + message.Text; // "new https://test.link"
		}

		// Checking if message received is "Додати товар". 
		// Because Space symbol is used in all other commands and not changing it will return UnknownCmd.
		// I'm to lazy to change all others, so did this.
		if (message.Text!.StartsWith("Додати"))
		{
			message.Text = "/add";
		}

		IUserCommand userCMD = message.Text!.Split(" ")[0] switch
		{
			// "/start"
			ConstantCommands.START_CMD => new StartCmd(
				chatId: message.From!.Id,
				bot),

			// "/add" or "Додати товар" from start menu
			ConstantCommands.ADD_NEW_PRODUCT_CMD or "Додати товар" => new AddProductCmd(
				chatId: message.From!.Id,
				message: message.Text,
				bot,
				productBaseService,
				productService),

			// "/getall" or "Товари" from start menu
			ConstantCommands.GET_ALL_PRODUCTS_CMD or "Товари" => new GetAllProductsCmd(
				chatId: message.From!.Id,
				productService,
				bot),

			// "/new"
			ConstantCommands.ADD_NEW_PRODUCT_LINK_SENT_CMD => new AddProductCmd(
				chatId: message.From!.Id,
				message: message.Text.Split(" ")[1],
				bot,
				productBaseService,
				productService),

			_ => new UnknownCmd(message.From!.Id, bot)
		};


		return userCMD;
	}

	public IUserCommand CreateUserCmdFromCallbackQuery(CallbackQuery query)
	{
		IUserCommand userCMD = query.Data!.Split(" ")[0] switch
		{
			// "/q_get_e"
			ConstantCommands.GET_SINGLE_PRODUCT_CMD => new GetSingleProductCmd(
				chatId: query.From.Id,
				pId: Guid.Parse(query.Data.Split(" ")[1]),
				messageId: query.Message!.MessageId,
				productService,
				bot),

			// "/q_back_e"
			ConstantCommands.BACK_TO_LIST_EDIT_MSG_CMD => new GetAllProductsCmd(
				chatId: query.From.Id,
				productService,
				bot,
				editCurrentMessage: true,
				messageId: query.Message!.MessageId),

			// "/q_del"
			ConstantCommands.DEL_SINGLE_PRODUCT_CMD => new RemoveAskProductCmd(
				chatId: query.From.Id,
				pId: Guid.Parse(query.Data.Split(" ")[1]),
				messageId: query.Message!.MessageId,
				bot),

			// "/q_back_d"
			ConstantCommands.BACK_TO_LIST_EDIT_MSG_W_DEL_CMD => new RemoveSureProductCmd(
				chatId: query.From.Id,
				pId: Guid.Parse(query.Data.Split(" ")[1]),
				messageId: query.Message!.MessageId,
				bot,
				productService),


			// "/q_rstr_e"
			ConstantCommands.RSTR_PRODUCT_CMD => new RestoreProductCmd(
				chatId: query.From.Id,
				pId: Guid.Parse(query.Data.Split(" ")[1]),
				messageId: query.Message!.MessageId,
				productService,
				bot),

			// "/q_chck_e"
			ConstantCommands.CHCK_PRODUCT_CMD => new RecheckSingleProductCmd(
				chatId: query.From.Id,
				pId: Guid.Parse(query.Data.Split(" ")[1]),
				messageId: query.Message!.MessageId,
				trackService: trackProductService,
				bot,
				productService),

			_ => new UnknownCmd(query.From!.Id, bot)
		};

		return userCMD;
	}



}
