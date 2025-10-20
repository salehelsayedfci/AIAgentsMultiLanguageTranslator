using System.ClientModel;
using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Workflows;
using Microsoft.Extensions.AI;
using OpenAI.Chat;

//1
//This is to create the chat client to the ai model that we want
//This is the client that we will use to send messages to the ai model
//First we will pass the name of the ai model
//API key for the endpoint that we will use to contact with for the ai model
//For github you can check the follwoing URL https://github.com/marketplace/models
//OpenAI.OpenAIClientOptions is the options that we will use to contact with the ai model
//Endpoint is the url of the endpoint of the ai model
//AsIChatClient is the interface that we will use to send messages to the ai model

IChatClient chatClient = new ChatClient(
    "gpt-4.1-mini"
    , new ApiKeyCredential("")
    , new OpenAI.OpenAIClientOptions()
    {
        Endpoint = new Uri("https://models.github.ai/inference"),
    }).AsIChatClient();

//2
//Create the Agents 
//Agent for each task

AIAgent frenshAgent = new ChatClientAgent(
        chatClient,
        new ChatClientAgentOptions()
        {
            Name = "FrenchAgent",
            Instructions = "You are a translation assistant that translates the provided text to French."
        }
    );

AIAgent spanishAgent = new ChatClientAgent(
        chatClient,
        new ChatClientAgentOptions()
        {
            Name = "SpanishAgent",
            Instructions = "You are a translation assistant that translates the provided text to Spanish."
        }
    );


string qualityReviewerInstructions = """
    You are a multilingual translation quality reviewer.
    Check the translations for grammar accuracy, tone consistency, and cultural fit
    compared to the original English text.

    Give a brief summary with a quality rating (Excellent / Good / Needs Review).

    Example output:
    Quality: Excellent
    Feedback: Accurate translation, friendly tone preserved, minor punctuation tweaks only.
    """;
AIAgent qualityReviewerAgent = new ChatClientAgent(
        chatClient,
        new ChatClientAgentOptions()
        {
            Name = "QualityReviewerAgent",
            Instructions = qualityReviewerInstructions
        }
    );


string summaryInstructions = """
    You are a localization summary assistant.
    Summarize the translation results below.
    For each language, list:
    - Translation quality
    - Tone feedback
    - Any corrections made

    Then, provide an overall summary in 3–5 lines.

    Example output:
    === Localization Summary ===
    French: Excellent (minor punctuation fixes)
    Spanish: Good (tone consistent)
    All translations reviewed successfully.
    """;
AIAgent summaryAgent = new ChatClientAgent(
        chatClient,
        new ChatClientAgentOptions()
        {
            Name = "SummaryAgent",
            Instructions= summaryInstructions
        }
    );

//3
//Workflow that connect the pervious agents and identify the flow of work
AIAgent workflowAgent = await AgentWorkflowBuilder.BuildSequential(
    frenshAgent,
    spanishAgent,
    qualityReviewerAgent,
    summaryAgent
    ).AsAgentAsync();


//4
//Get the user input
//Run the Workflow and return the result on it

Console.Write("\nYou: ");
string userInput = Console.ReadLine() ?? string.Empty;

AgentRunResponse response = await workflowAgent.RunAsync(userInput);
Console.WriteLine();

foreach (var message in response.Messages)
{
    //message.AuthorName is the agent name
    Console.ForegroundColor = message.AuthorName switch
    {
        "FrenchAgent" => ConsoleColor.Blue,
        "SpanishAgent" => ConsoleColor.Cyan,
        "QualityReviewerAgent" => ConsoleColor.Yellow,
        "SummaryAgent" => ConsoleColor.Green,
        _ => ConsoleColor.White,
    };
    Console.WriteLine($"{message.AuthorName}");
    //
    Console.ForegroundColor = ConsoleColor.White;
    Console.WriteLine($"{message.Text}");
    Console.WriteLine();
}