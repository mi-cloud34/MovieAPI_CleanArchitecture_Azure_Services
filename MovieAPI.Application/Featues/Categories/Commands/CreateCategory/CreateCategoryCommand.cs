using AutoMapper;
using Core.Application.Pipelines.Authorization;
using Core.Application.Pipelines.Caching;
using Core.Application.Pipelines.Logging;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using MovieApi.Domain.Entities;
using MovieAPI.Application.Featues.Casts.Dtos;
using MovieAPI.Application.Featues.Categories.Constants;
using MovieAPI.Application.Featues.Categories.Dtos;
using MovieAPI.Application.Services.Repositories;
using MovieAPI.Application.Services.SemantikKernelService;
using MovieAPI.Domain.Constants;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieAPI.Application.Featues.Categories.Commands.CreateCategory
{
    public class CreateCategoryCommand : IRequest<CreatedCategoryDto>, ISecuredRequest, ILoggableRequest, ICacheRemoverRequest
    {
        public string CategoryName { get; set; }
        public bool Status { get; set; }
        public string? Description { get; set; }
        public bool BypassCache { get; }
        public string CacheKey => "category-list";
        public string[] Roles => new[] {AdminOperationClaims.Admin,CategoryOperationClaims.CategoryAdd };
        public class CreateCategoryCommandHandler : IRequestHandler<CreateCategoryCommand, CreatedCategoryDto>
        {
            ICategoryRepository _categoryRepository;
            private readonly IMapper _mapper;
            private readonly ISemanticKernelService _semanticKernelService;

            public CreateCategoryCommandHandler(ICategoryRepository categoryRepository, IMapper mapper,ISemanticKernelService semanticKernelService)
            {
                _categoryRepository = categoryRepository;
                _mapper = mapper;
              _semanticKernelService = semanticKernelService;   

            }

            public async Task<CreatedCategoryDto> Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
            {
                Category mappedCategory = _mapper.Map<Category>(request);
                string prompt = $"""
You are a professional  category editor.

Improve the following movie description:
- Make it fluent
- Fix grammar
- Keep original meaning
- Do NOT add fake information
- Do NOT change movie facts



Original description:
{mappedCategory.Description}

Return only the improved description.
""";

                string aiSummary = await _semanticKernelService.RunPromptAsync(
                   prompt,
                    new Dictionary<string, string>
                    {
                       
                        ["description"] = mappedCategory.Description
                    });
                if (!string.IsNullOrWhiteSpace(aiSummary))
                {
                    mappedCategory.Description = aiSummary;
                }

                _categoryRepository.AddAsync(mappedCategory);
                
                CreatedCategoryDto createdCategoryDto = _mapper.Map<CreatedCategoryDto>(mappedCategory);
                return createdCategoryDto;

            }
        }
    }
}
