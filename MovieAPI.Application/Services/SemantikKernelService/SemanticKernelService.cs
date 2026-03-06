using FluentValidation;
using Microsoft.Extensions.Options;
using Microsoft.SemanticKernel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieAPI.Application.Services.SemantikKernelService
{
 
    public class SemanticKernelService : ISemanticKernelService
    {
        private readonly Kernel _kernel;

        public SemanticKernelService(IOptions<SemanticKernelOptions> options)
        {
            var config = options.Value;

            var builder = Kernel.CreateBuilder();

            switch (config.Provider)
            {
                case "OpenAI":
                    builder.AddOpenAIChatCompletion(
                        modelId: config.ModelId,
                        apiKey: config.ApiKey
                    );
                    break;

                case "AzureOpenAI":
                    builder.AddAzureOpenAIChatCompletion(
                        deploymentName: config.DeploymentName,
                        endpoint: config.Endpoint,
                        apiKey: config.ApiKey
                    );
                    break;

                case "Ollama":
                    builder.AddOpenAIChatCompletion(
                        modelId: config.ModelId,
                        endpoint: new Uri(config.Endpoint),
                        apiKey: "ollama"
                    );
                    break;

                default:
                    throw new Exception("Unsupported Semantic Kernel provider");
            }

            _kernel = builder.Build();
        }

        public async Task<string> RunPromptAsync(
            string prompt,
            Dictionary<string, string>? variables = null)
        {
            var args = new KernelArguments();

            if (variables != null)
            {
                foreach (var item in variables)
                    args[item.Key] = item.Value;
            }

            var result = await _kernel.InvokePromptAsync(prompt, args);

            return result.GetValue<string>() ?? string.Empty;
        }
    }

}

