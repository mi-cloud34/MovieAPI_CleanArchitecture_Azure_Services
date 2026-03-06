using AutoMapper;
using Core.Application.Pipelines.Authorization;
using MediatR;
using MovieApi.Domain.Entities;
using MovieAPI.Application.Featues.Categories.Constants;
using MovieAPI.Application.Featues.Categories.Dtos;
using MovieAPI.Application.Services.Repositories;
using MovieAPI.Domain.Constants;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieAPI.Application.Featues.Categories.Commands.UpdateCategory
{
    public class UpdateCategoryCommand : IRequest<UpdateCategoryDto>,ISecuredRequest

    {
        public string CategoryName { get; set; }
        public bool Status { get; set; }
        public string? Description { get; set; }
        public string[] Roles => new[] { AdminOperationClaims.Admin, CategoryOperationClaims.CategoryUpdate };
        public class UpdateCategoryCommandHandler : IRequestHandler<UpdateCategoryCommand, UpdateCategoryDto>
        {
            private readonly ICategoryRepository _categoryRepository;
            private readonly IMapper _mapper;
            public UpdateCategoryCommandHandler(ICategoryRepository categoryRepository,IMapper mapper)
            {
                _categoryRepository = categoryRepository;
                _mapper = mapper;
                
            }
            public async Task<UpdateCategoryDto> Handle(UpdateCategoryCommand request, CancellationToken cancellationToken)
            {
                Category mappedCategory = _mapper.Map<Category>(request);
                await _categoryRepository.UpdateAsync(mappedCategory);
                UpdateCategoryDto updateCategoryDto = _mapper.Map<UpdateCategoryDto>(mappedCategory);
                return updateCategoryDto;
            }
        }
    }
}
