using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using MovieApi.Domain.Entities;
using MovieAPI.Application.Featues.Tags.Dtos;
using MovieAPI.Application.Services.Repositories;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieAPI.Application.Featues.Tags.Commands.CreateTag
{
    public class CreateTagCommand : IRequest<CreatedTagDto>
    {

        public string Title { get; set; }
        public class CreateTagCommandHandler : IRequestHandler<CreateTagCommand, CreatedTagDto>
        {
            ITagRepository _tagRepository;
            private readonly IMapper _mapper;
            private readonly DbContext _baseDbContext;

            public CreateTagCommandHandler(ITagRepository tagRepository, IMapper mapper,DbContext dbContext)
            {
                _tagRepository = tagRepository;
                _mapper = mapper;
                _baseDbContext = dbContext;

            }

            public async Task<CreatedTagDto> Handle(CreateTagCommand request, CancellationToken cancellationToken)
            {
                Tag mappedTag = _mapper.Map<Tag>(request);

                 
                _baseDbContext.AddAsync(mappedTag);
                //Conservation createConservation = //await _conservationRepository.AddAsync(mappedConservation);
                CreatedTagDto createdTagDto = _mapper.Map<CreatedTagDto>(mappedTag);
                return createdTagDto;

            }
        }
    }
}
