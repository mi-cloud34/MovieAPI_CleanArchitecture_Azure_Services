using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieAPI.Application.Services.SemantikKernelService
{
    public interface ISemanticKernelService
    {
        Task<string> RunPromptAsync(
            string prompt,
            Dictionary<string, string> variables);
    }

}
