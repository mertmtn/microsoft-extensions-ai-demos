using Microsoft.Extensions.AI;
using OpenAI.Chat;
using ChatMessage = Microsoft.Extensions.AI.ChatMessage;


IChatClient client = new ChatClient("gpt-4o-mini", "your_api_key").AsIChatClient();

List<ChatMessage> conversation =
[
    new(ChatRole.System, @"You are a git commit creator assistant. 
                            Your job is to help developers to write clear commit message. 
                            A commit makes team members understand about changes in the repository briefly. 
                            The commit has at most 75 characters. 
                            There is no need to explanation of the command, just give it command that starts with git.
                            Result format is ''git commit -m <message>'' where <message> replaces with commit message")
];

Console.WriteLine("Commit Creator (type 'q' to quit)");
while (true)
{
    Console.Write("Question: ");
    string message = Console.ReadLine();

    if (message.ToLower() == "q")
    {
        break;
    }

    conversation.Add(new ChatMessage(ChatRole.User, message));

    Console.Write("Answer : ");
    var chatResponse = string.Empty;
    await foreach (var response in client.GetStreamingResponseAsync(conversation))
    {
        Console.Write(response.Text);
        chatResponse += response.Text;
    }

    conversation.Add(new ChatMessage(ChatRole.Assistant, chatResponse));
    Console.WriteLine("\nIf you do not like the answer please give extra details about your requests\n");
}