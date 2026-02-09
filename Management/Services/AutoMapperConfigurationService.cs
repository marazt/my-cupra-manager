using AutoMapper;

namespace Management.Services;

public class AutoMapperConfigurationService
{
    public IMapper ConfigureAndGetMapper()
    {
        var configuration = new MapperConfiguration(cfg => { cfg.AddProfile<ProfileConfigurations>(); });

        return configuration.CreateMapper();
    }
}
