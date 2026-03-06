using AutoMapper;
using Core.Application.Pipelines.Authorization;
using Core.Application.Pipelines.Caching;
using MediatR;
using MovieApi.Domain.Entities;
using MovieAPI.Application.Featues.Categories.Constants;
using MovieAPI.Application.Featues.Categories.Dtos;
using MovieAPI.Application.Services.Repositories;
using MovieAPI.Domain.Constants;

public class DeleteCategoryCommand : IRequest<DeleteCategoryDto>, ICacheRemoverRequest,ISecuredRequest
{

    public int Id { get; set; }
    public bool BypassCache { get; }
    public string CacheKey => "category-list";
    public string[] Roles => new[] { AdminOperationClaims.Admin,CategoryOperationClaims.CategoryDelete };


    public class DeleteCategoryCommandHandler : IRequestHandler<DeleteCategoryCommand, DeleteCategoryDto>
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IMapper _mapper;

        public DeleteCategoryCommandHandler(ICategoryRepository categoryRepository, IMapper mapper)

        {
            _categoryRepository = categoryRepository;
            _mapper = mapper;

        }

        public async Task<DeleteCategoryDto> Handle(DeleteCategoryCommand request, CancellationToken cancellationToken)
        {

            Category mappedCategory = _mapper.Map<Category>(request);
            Category deletedCategory = await _categoryRepository.DeleteAsync(mappedCategory);
            DeleteCategoryDto deletedCategoryDto = _mapper.Map<DeleteCategoryDto>(deletedCategory);
            return deletedCategoryDto;
        }
    }
}