using AutoMapper;
using Core.Entities;
using Core.Enums;
using Management.Dtos;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Persistence;

namespace Management.Services;

public class ServiceActionService : IServiceActionService
{
    private readonly IMapper _mapper;
    private readonly ManagementDbContext _dbContext;
    private readonly ILogger _logger;

    public ServiceActionService(IMapper mapper, ManagementDbContext dbContext, ILogger<ServiceActionService> logger)
    {
        _mapper = mapper;
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task<ServiceActionDto> CreateServiceAction(ServiceActionDto serviceAction)
    {
        var serviceActionEntity = _mapper.Map<ServiceActionDto, ServiceActionEntity>(serviceAction);

        serviceActionEntity.UpdatedAt = DateTime.UtcNow;

        _dbContext.ServiceActions.Add(serviceActionEntity);
        await _dbContext.SaveChangesAsync();

        var updatedServiceAction = _mapper.Map<ServiceActionEntity, ServiceActionDto>(serviceActionEntity);

        return updatedServiceAction;
    }

    public async Task DeleteServiceAction(Guid? serviceActionId)
    {
        if (serviceActionId == null || serviceActionId == Guid.Empty)
        {
            return;
        }

        var serviceActionEntity = await _dbContext.ServiceActions
            .FirstAsync(e => e.Id == serviceActionId);

        await Task.Run(() => _dbContext.ServiceActions.Remove(serviceActionEntity));
        await _dbContext.SaveChangesAsync();
    }

    public async Task<ServiceActionDto> UpdateServiceAction(ServiceActionDto serviceAction)
    {
        if (serviceAction.Id == Guid.Empty)
        {
            return await CreateServiceAction(serviceAction);
        }

        var serviceActionEntity = await _dbContext.ServiceActions
                .FirstAsync(e => e.Id == serviceAction.Id);

        serviceActionEntity.Description = serviceAction.Description;
        serviceActionEntity.Date = serviceAction.Date ?? DateTime.UtcNow;
        serviceActionEntity.VehicleId = serviceAction.VehicleId;
        serviceActionEntity.Price = serviceAction.Price;
        serviceActionEntity.ActionType = serviceAction.ActionType;
        serviceActionEntity.UpdatedAt = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync();

        var updatedServiceAction = _mapper.Map<ServiceActionEntity, ServiceActionDto>(serviceActionEntity);

        return updatedServiceAction;
    }

    public async Task<(List<ServiceActionDto> Items, int TotalCount)> GetServiceActions(Guid serviceActionId, DateTime? startDate, DateTime? endDate,
        ServiceActionType? serviceAction, int skip = 0, int take = 50)
    {
        var serviceActionEntities = _dbContext.ServiceActions.OrderBy(e => e.Date);
        var filteredServiceActionEntities = serviceAction == null ? serviceActionEntities : serviceActionEntities.Where(e => e.ActionType == serviceAction);

        var subserviceActionEntities = filteredServiceActionEntities
            .Skip(skip)
            .Take(take);

        var serviceActions = subserviceActionEntities
            .Select(e => _mapper.Map<ServiceActionEntity, ServiceActionDto>(e))
            .ToList();

        return (serviceActions, filteredServiceActionEntities.Count());
    }

    public async Task<ServiceActionDto> GetServiceAction(Guid serviceActionId)
    {
        var serviceActionEntity = _dbContext.ServiceActions.First(e => e.Id == serviceActionId);
        var serviceAction = _mapper.Map<ServiceActionEntity, ServiceActionDto>(serviceActionEntity);
        return serviceAction;
    }
}
