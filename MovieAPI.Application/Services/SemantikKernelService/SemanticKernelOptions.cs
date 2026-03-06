using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieAPI.Application.Services.SemantikKernelService
{
  
    public class SemanticKernelOptions
    {
        public string Provider { get; set; } = "OpenAI";
        public string ModelId { get; set; } = null!;
        public string ApiKey { get; set; } = null!;
        public string Endpoint { get; set; } = "";
        public string DeploymentName { get; set; } = "";
    }

}
