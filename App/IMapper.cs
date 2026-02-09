namespace App;

public interface IMapper
{
    /// <summary>
    /// Execute a mapping from the source object to a new destination object.
    /// The source type is inferred from the source object.
    /// </summary>
    /// <typeparam name="TDestination">Destination type to create</typeparam>
    /// <param name="source">Source object to map from</param>
    /// <returns>Mapped destination object</returns>
    TDestination Map<TDestination>(object source);

    /// <summary>
    /// Execute a mapping from the source object to the existing destination object.
    /// </summary>
    /// <typeparam name="TSource">Source type to use</typeparam>
    /// <typeparam name="TDestination">Destination type</typeparam>
    /// <param name="source">Source object to map from</param>
    /// <param name="destination">Destination object to map into</param>
    /// <returns>The mapped destination object, same instance as the <paramref name="destination" /> object</returns>
    TDestination Map<TSource, TDestination>(TSource source, TDestination destination);

    /// <summary>
    /// Tries to execute a mapping from the source object to the new destination object.
    /// </summary>
    /// <param name="source">Source object to map from</param>
    /// <param name="destinationType">Destination type</param>
    /// <param name="destination">Destination object to map into</param>
    /// <returns>False if mapping fails, true otherwise</returns>
    bool TryMap(object source, Type destinationType, out object? destination);

    /// <summary>
    /// Project the input queryable.
    /// </summary>
    /// <param name="source">Queryable source</param>
    /// <typeparam name="TDestination">Destination type</typeparam>
    /// <returns></returns>
    IQueryable<TDestination> ProjectTo<TDestination>(IQueryable source);

    /// <summary>
    /// Execute a mapping from the source object to a new destination object.
    /// The source type is inferred from the source object.
    /// </summary>
    /// <typeparam name="TDestination">Destination type to create</typeparam>
    /// <param name="source">Source object to map from</param>
    /// <returns>Default value of <typeparamref name="TDestination"/> if <paramref name="source"/> is null, otherwise mapped destination object</returns>
    TDestination? MapNullable<TDestination>(object? source)
    {
        return source == null ? default : Map<TDestination>(source);
    }
}
