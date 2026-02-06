


using Microsoft.Extensions.AI;
using Microsoft.Extensions.AI.Evaluation;
using Microsoft.Extensions.AI.Evaluation.Quality;
using Microsoft.Extensions.AI.Evaluation.Reporting;
using Microsoft.Extensions.AI.Evaluation.Reporting.Formats.Html;
using Microsoft.Extensions.AI.Evaluation.Reporting.Storage;
using OpenAI.Chat;
using System.Diagnostics;
using ChatMessage = Microsoft.Extensions.AI.ChatMessage;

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

 
// Generate a report using the official Microsoft.Extensions.AI.Evaluation.Reporting
ReportingConfiguration reportConfig = DiskBasedReportingConfiguration.Create(
    storageRootPath: @"D:\Report",
    chatConfiguration: chatConfig,
    executionName: $"{DateTime.Now:yyyyMMddTHHmmss}",
    evaluators:
                [
                    new CoherenceEvaluator(),
                    new CompletenessEvaluator(),
                    new FluencyEvaluator(),
                    new GroundednessEvaluator(),
                    new RelevanceEvaluator()
                ]);

// Start a scenario run to capture results for this scenario
await using (ScenarioRun run = await reportConfig.CreateScenarioRunAsync(
                 scenarioName: "capital city"))
{
    // Use our CHAT model to generate a response
    ChatResponse response = await chatClient.GetResponseAsync(messages);

    // Use the EVALUATION model to grade the response using our evaluators
    EvaluationResult evalResult = await run.EvaluateAsync(messages, response, context);

} // This disposes the run, writing the results to disk. This is important before we read those results


List<ScenarioRunResult> results = [];
await foreach (var name in reportConfig.ResultStore.GetLatestExecutionNamesAsync())
{
    await foreach (var result in reportConfig.ResultStore.ReadResultsAsync(name))
    {
        results.Add(result);
    }
}

// Generate the report from our results
string reportFilePath = Path.Combine(@"D:\Report", "evaluation_report.html");
IEvaluationReportWriter writer = new HtmlReportWriter(reportFilePath);
await writer.WriteReportAsync(results);

// Open the report in the default browser
Process.Start(new ProcessStartInfo
{
    FileName = reportFilePath,
    UseShellExecute = true
});
