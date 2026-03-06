
using AutoMapper;

using MediatR;
using MovieApi.Domain.Entities;
using MovieAPI.Application.Featues.Categories.Models;
using MovieAPI.Application.Services.Repositories;

namespace MovieAPI.Application.Featues.Categories.Queries.GetListCategory;

public class GetListCategoryQuery : IRequest<CategoryListModel>
{

    public class GetListCategoryQueryHandler : IRequestHandler<GetListCategoryQuery, CategoryListModel>
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IMapper _mapper;

        public GetListCategoryQueryHandler(ICategoryRepository categoryRepository, IMapper mapper)
        {
            _categoryRepository = categoryRepository;
            _mapper = mapper;
        }

        public async Task<CategoryListModel> Handle(GetListCategoryQuery request, CancellationToken cancellationToken)
        {
            List<Category?> category = (List<Category?>)await _categoryRepository.GetAllAsync();
            CategoryListModel mappedCategoryListModel = _mapper.Map<CategoryListModel>(category);
            return mappedCategoryListModel;
        }
    }
}