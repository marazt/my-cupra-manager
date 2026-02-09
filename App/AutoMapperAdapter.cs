using AutoMapper;

namespace App;

public class AutoMapperAdapter : IMapper
{
    private readonly AutoMapper.IMapper _mapper;
    private readonly ILogger<AutoMapperAdapter> _logger;
    private readonly IDateTimeProvider _dateTimeProvider;

    public AutoMapperAdapter(AutoMapper.IMapper mapper,
        ILogger<AutoMapperAdapter> logger,
        IDateTimeProvider dateTimeProvider)
    {
        _mapper = mapper;
        _logger = logger;
        _dateTimeProvider = dateTimeProvider;
    }

    public TDestination Map<TDestination>(object source)
    {
        return _mapper.Map<TDestination>(source);
    }

    public TDestination Map<TSource, TDestination>(TSource source, TDestination destination)
    {
        return _mapper.Map(source, destination);
    }

    public bool TryMap(object source, Type destinationType, out object? destination)
    {
        destination = null;
        try
        {
            destination = _mapper.Map(source, source.GetType(), destinationType);
            return true;
        }
        catch (AutoMapperMappingException e)
        {
            _logger.LogWarning(e, "Unable to convert from {SourceType} to {TargetType}", source.GetType(),
                destinationType);
            return false;
        }
    }

    public IQueryable<TDestination> ProjectTo<TDestination>(IQueryable source)
    {
        return _mapper.ProjectTo<TDestination>(source, CreateParameters());
    }

    /// <summary>
    /// Creates additional runtime values for mapping.
    /// Used as described in the documentation: https://docs.automapper.org/en/v12.0.1/Queryable-Extensions.html#parameterization
    /// </summary>
    private Dictionary<string, object> CreateParameters()
    {
        return new Dictionary<string, object>
        {
            {nameof(ProjectionContext.UtcNow), _dateTimeProvider.UtcNow},
            {nameof(ProjectionContext.UtcToday), _dateTimeProvider.UtcToday}
        };
    }
}
