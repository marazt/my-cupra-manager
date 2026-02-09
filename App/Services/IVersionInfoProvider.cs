using App.Dtos;

namespace App.Services;

public interface IVersionInfoProvider
{
    Task<VersionInfoDtoOut> GetVersionInfo();
}
