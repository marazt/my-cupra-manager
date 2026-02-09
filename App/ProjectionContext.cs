namespace App;

/// <summary>
/// Class holding context for parameter substitution in projections.
/// The property values can be used in ProjectTo expressions only.
/// Documentation: https://docs.automapper.org/en/v12.0.1/Queryable-Extensions.html#parameterization
/// </summary>
public static class ProjectionContext
{
    public class Substitution<T>
    {
        public Substitution(T value)
        {
            Substitute = value;
        }

        public T Substitute { get; }
    }

    public static Substitution<DateTime> UtcNow { get; } = new(default);
    public static Substitution<DateOnly> UtcToday { get; } = new(default);
}
