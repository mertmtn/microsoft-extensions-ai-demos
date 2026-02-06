using Microsoft.Extensions.AI;
using OllamaSharp;
using System.Text;

var prompt = new StringBuilder();

prompt.AppendLine("You will analyze the sentiment of the following food product reviews of restaurant order website. Each line is its own review. Output the sentiment of each review in a bulleted list and then provide a generate sentiment of all reviews. ");

prompt.AppendLine("Delicious and fresh, exceeded my expectations!");
prompt.AppendLine("Food arrived cold and soggy.");
prompt.AppendLine("Missing items in the order, very disappointed.");
prompt.AppendLine("Great taste and fast delivery, will order again!");
prompt.AppendLine("It was okay, nothing too special.");
prompt.AppendLine("Absolutely loved it, fresh and tasty!");
prompt.AppendLine("It was fine, met expectations.");
prompt.AppendLine("Wrong order received, very frustrating experience.");
prompt.AppendLine("Fast service and everything was hot!");
prompt.AppendLine("Great value for money, highly recommended!");

IChatClient client = new OllamaApiClient(new Uri("http://localhost:11434/"), "gemma3");

var streamingResponse = client.GetStreamingResponseAsync(prompt.ToString());
await foreach (var update in streamingResponse)
{
    Console.Write(update);
} 