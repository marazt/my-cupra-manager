using AutoMapper;
using Core.Entities;
using Management.Dtos;
using Microsoft.Extensions.Logging;
using Persistence;

namespace Management.Services;

public class UpdateService : IUpdateService
{
    private readonly IMapper _mapper;
    private readonly ManagementDbContext _dbContext;
    private readonly ILogger _logger;

    public UpdateService(IMapper mapper, ManagementDbContext dbContext, ILogger<UpdateService> logger)
    {
        _mapper = mapper;
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task<(List<UpdateDto> Items, int TotalCount)> GetUpdates(int skip = 0, int take = 50)
    {
        var updateEntities = _dbContext
            .Updates
            .OrderByDescending(u => u.CreatedAt);

        var subUpdateEntities = updateEntities
            .Skip(skip)
            .Take(take);

        var updates = subUpdateEntities.Select(e => _mapper.Map<UpdateEntity, UpdateDto>(e)).ToList();

        return (updates, updateEntities.Count());
    }
}
