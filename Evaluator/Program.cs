using Microsoft.Extensions.AI;
using Microsoft.Extensions.AI.Evaluation;
using Microsoft.Extensions.AI.Evaluation.Quality; 
using OpenAI.Chat; 
using ChatMessage = Microsoft.Extensions.AI.ChatMessage;
using ChatRole = Microsoft.Extensions.AI.ChatRole;

IEvaluator evaluator = new CompositeEvaluator(
    new CoherenceEvaluator(),
    new CompletenessEvaluator(),
    new FluencyEvaluator(),
    new GroundednessEvaluator(),
    new RelevanceEvaluator() 
);

List<ChatMessage> messages =
[
    new(ChatRole.System,
        @"You're an AI assistant that can answer questions related to country and its capital city.
        Keep your responses concise and try to stay under 100 words."),
    new(ChatRole.User,"What is the capital city of France")
];


IChatClient chatClient = new ChatClient("gpt-4o-mini", "your_api_key").AsIChatClient();

// Provide context to evaluators that need it
List<EvaluationContext> context = [
    new CompletenessEvaluatorContext("Paris is the capital city of France"),
    new EquivalenceEvaluatorContext("Paris is the capital city of France"),
    new GroundednessEvaluatorContext("According to the city history sources, Paris is the capital City of France")
];

//// Evaluate the response
ChatConfiguration chatConfig = new(chatClient);
ChatResponse response = await chatClient.GetResponseAsync(messages);

EvaluationResult evalResult = await evaluator.EvaluateAsync
                                            (messages, response, chatConfig, context);

//// Display the evaluation metrics
foreach (var kvp in evalResult.Metrics)
{
    EvaluationMetric metric = kvp.Value;
    string reason = metric.Reason ?? "No Reason Provided";
    string value = metric.ToString() ?? "No Value";
    if (metric is NumericMetric num)
    {
        double? numValue = num.Value;
        if (numValue.HasValue)
        {
            value = numValue.Value.ToString("F1");
        }
        else
        {
            value = "No value";
        }
    }
    Console.WriteLine($"{metric.Name} => {reason}: {value}");
}