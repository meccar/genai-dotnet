using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using OpenAI;
using System.ClientModel;

IConfigurationRoot config = new ConfigurationBuilder().AddUserSecrets<Program>().Build();

var credential = new ApiKeyCredential(config["GitHubModels:Token"]) ?? throw new InvalidOperationException();
var options = new OpenAIClientOptions()
{
    Endpoint = new Uri("https://models.github.ai/inference"),
};

IChatClient client = new OpenAIClient(credential, options).GetChatClient("openai/gpt-5-mini").AsIChatClient();

#region Basic completion

//string promt = "";
//Console.WriteLine($"user >>> {promt}");

//ChatResponse response = await client.GetResponseAsync(promt);

//Console.WriteLine($"assistant >>> {response}");
//Console.WriteLine($"Tokens used: in={response.Usage?.InputTokenCount}, out={response.Usage?.OutputTokenCount}");

#endregion

#region Streaming 

string promt = "Write a short poem about the sea in English.";
Console.WriteLine($"user >>> {promt}");

var responseStream = client.GetStreamingResponseAsync(promt);
await foreach (var message in responseStream)
{
    Console.Write(message.Text);
}

#endregion