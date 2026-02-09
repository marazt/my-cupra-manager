using Management.Dtos;

namespace Management.Services;

public interface IUpdateService
{
    Task<(List<UpdateDto> Items, int TotalCount)> GetUpdates(int skip = 0, int take = 50);
}
