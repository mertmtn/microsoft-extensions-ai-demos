using Microsoft.Extensions.AI;
using OllamaSharp;

//var endpoint = new Uri("http://localhost:11434/");
//var modelName = "gemma3";

//IChatClient client = new OllamaApiClient(new Uri("http://localhost:11434/"), "gemma3");

//var prompt = @"On Ottoman Empire term, who conquered Istanbul? 
//                Only one sentence with the format; 
//                'Istanbul is conquered in <<year>> by <<name>>'";

//var response = await client.GetResponseAsync(prompt);

//Console.WriteLine(response.Text);

//////////////////////////////////////////////
///
  
//////////////////////////////////////////////

//var endpoint = new Uri("http://localhost:11434/");
//var modelName = "gemma3";

//IChatClient client = new OllamaApiClient(endpoint, modelName);
//List<ChatMessage> history =
//[
//    new(ChatRole.System, @"You are a git commit creator assistant. 
//                            Your job is to help developers to write clear commit message. 
//                            A commit makes team members understand about changes in the repository briefly. 
//                            The commit has at most 50 characters. 
//                            There is no need to explanation of the command, just give it command that starts with git.
//                            Result format is ''git commit -m <message>'' where <message> replaces with commit message")
//];

//Console.WriteLine("Commit Creator (type 'q' to quit)");
//while (true)
//{
//    Console.Write("Question: ");
//    string message = Console.ReadLine();

//    if (message.ToLower() == "q")
//    {
//        break;
//    }

//    history.Add(new ChatMessage(ChatRole.User, message));

//    var getStreamingResponse = client.GetStreamingResponseAsync(history);
//    var chatResponse = await getStreamingResponse.ToChatResponseAsync();

//    Console.Write("Answer : ");

//    await foreach (var stream in getStreamingResponse)
//    {
//        Console.Write(stream);
//    }

//    history.AddMessages(chatResponse);
//    Console.WriteLine("\nIf you do not like the answer please give extra details about your requests\n");
//}

