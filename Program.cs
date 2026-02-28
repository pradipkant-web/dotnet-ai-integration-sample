using Microsoft.SemanticKernel;

var apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY");

if (string.IsNullOrEmpty(apiKey))
{
    Console.WriteLine("OpenAI API key not found. Please set OPENAI_API_KEY.");
    return;
}

var builder = Kernel.CreateBuilder();

builder.AddOpenAIChatCompletion(
    "gpt-4o-mini",
    apiKey
);

var kernel = builder.Build();

Console.WriteLine("AI Chatbot started! Type 'exit' or 'quit' to stop.");
Console.WriteLine("-----------------------------------");

while (true)
{
    Console.Write("You: ");
    var userInput = Console.ReadLine();

    if (string.Equals(userInput, "exit", StringComparison.OrdinalIgnoreCase) ||
        string.Equals(userInput, "quit", StringComparison.OrdinalIgnoreCase))
    {
        break;
    }

    try
    {
        var response = await kernel.InvokePromptAsync(userInput);
        Console.WriteLine($"AI: {response}");
        Console.WriteLine();
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }
}

Console.WriteLine("Goodbye!");