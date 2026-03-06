
using AutoMapper;

using MediatR;
using MovieApi.Domain.Entities;
using MovieAPI.Application.Featues.Categories.Dtos;
using MovieAPI.Application.Services.Repositories;

namespace MovieAPI.Application.Featues.Categories.Queries.GetByIdCategory;

public class GetByIdCategoryQuery : IRequest<CategoryDto>
{
    public int Id { get; set; }

    public class GetByIdCategoryQueryHandler : IRequestHandler<GetByIdCategoryQuery, CategoryDto>
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IMapper _mapper;
       
        public GetByIdCategoryQueryHandler(ICategoryRepository categoryRepository, IMapper mapper
                                      )
        {
            _categoryRepository = categoryRepository;
            _mapper = mapper;
           
        }


        public async Task<CategoryDto> Handle(GetByIdCategoryQuery request, CancellationToken cancellationToken)
        {

            Category? category = await _categoryRepository.GetAsync(b => b.Id == request.Id);
            CategoryDto categoryDto = _mapper.Map<CategoryDto>(category);
            return categoryDto;
        }
    }
}