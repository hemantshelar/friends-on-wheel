using System.ClientModel;
using FriendsOnWheel.Agent.Application.Abstractions;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using OpenAI;
using FoWChatOptions = FriendsOnWheel.Contracts.Options.ChatOptions;

namespace FriendsOnWheel.Agent.Infrastructure.Configuration;

public sealed class ChatClientFactory(
    IOptions<FoWChatOptions> options,
    ILoggerFactory loggerFactory) : IChatClientFactory
{
    public IChatClient CreateChatClient()
    {
        var inner = CreateInnerClient(options.Value);
        return CreateFunctionInvokingClient(inner);
    }

    private static IChatClient CreateInnerClient(FoWChatOptions chatOptions)
    {
        Validate(chatOptions);

        var provider = chatOptions.Provider.Trim();
        if (provider.Equals("OpenAI", StringComparison.OrdinalIgnoreCase) ||
            provider.Equals("DockerModelRunner", StringComparison.OrdinalIgnoreCase) ||
            provider.Equals("Docker", StringComparison.OrdinalIgnoreCase))
        {
            return CreateOpenAiCompatible(chatOptions);
        }

        throw new InvalidOperationException(
            $"Unknown Chat:Provider '{chatOptions.Provider}'. Use OpenAI or DockerModelRunner.");
    }

    private IChatClient CreateFunctionInvokingClient(IChatClient inner)
    {
        var client = new FunctionInvokingChatClient(inner, loggerFactory)
        {
            AllowConcurrentInvocation = false,
        };

        return client;
    }

    private static IChatClient CreateOpenAiCompatible(FoWChatOptions chatOptions)
    {
        var endpoint = chatOptions.Endpoint.TrimEnd('/');
        var openAiClient = new OpenAIClient(
            new ApiKeyCredential(string.IsNullOrWhiteSpace(chatOptions.ApiKey) ? "not-needed" : chatOptions.ApiKey),
            new OpenAIClientOptions { Endpoint = new Uri(endpoint) });

        return openAiClient.GetChatClient(chatOptions.Model).AsIChatClient();
    }

    private static void Validate(FoWChatOptions chatOptions)
    {
        if (string.IsNullOrWhiteSpace(chatOptions.Endpoint))
        {
            throw new InvalidOperationException($"{FoWChatOptions.SectionName}:Endpoint is required.");
        }

        if (string.IsNullOrWhiteSpace(chatOptions.Model))
        {
            throw new InvalidOperationException($"{FoWChatOptions.SectionName}:Model is required.");
        }
    }
}
