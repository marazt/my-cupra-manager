using Core.Enums;
using Management.Dtos;

namespace Management.Services;

public interface IServiceActionService
{
    Task<ServiceActionDto> CreateServiceAction(ServiceActionDto serviceAction);
    Task DeleteServiceAction(Guid? serviceActionId);
    Task<ServiceActionDto> UpdateServiceAction(ServiceActionDto serviceAction);
    Task<(List<ServiceActionDto> Items, int TotalCount)> GetServiceActions(Guid vehicleId, DateTime? startDate, DateTime? endDate, ServiceActionType? serviceAction, int skip = 0, int take = 50);
    Task<ServiceActionDto> GetServiceAction(Guid serviceActionId);
}
