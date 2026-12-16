using System.Reflection;

namespace Kasbi.Foundation.CleanArchitecture.Domain.Primitives;

public abstract class Enumeration<TEnum>
    : IEquatable<Enumeration<TEnum>>
    where TEnum : Enumeration<TEnum>
{
    private static readonly Dictionary<int, TEnum> _enumerations =
        CreateEnumerations();

    protected Enumeration(int value, string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        Value = value;
        Name = name;
    }

    public int Value { get; }

    public string Name { get; }

    public static IReadOnlyCollection<TEnum> GetValues()
        => _enumerations.Values.ToList();

    public static TEnum? FromValue(int value)
        => _enumerations.TryGetValue(value, out var enumeration)
            ? enumeration
            : null;

    public static TEnum? FromName(string name)
        => _enumerations.Values
            .SingleOrDefault(e => e.Name == name);

    public bool Equals(Enumeration<TEnum>? other)
        => other is not null &&
           GetType() == other.GetType() &&
           Value == other.Value;

    public override bool Equals(object? obj)
        => obj is Enumeration<TEnum> other && Equals(other);

    public override int GetHashCode()
        => HashCode.Combine(GetType(), Value);

    public override string ToString()
        => Name;

    public static bool operator ==(
        Enumeration<TEnum>? left,
        Enumeration<TEnum>? right)
        => object.Equals(left, right);

    public static bool operator !=(
        Enumeration<TEnum>? left,
        Enumeration<TEnum>? right)
        => !object.Equals(left, right);

    private static Dictionary<int, TEnum> CreateEnumerations()
    {
        var enumerationType = typeof(TEnum);

        return enumerationType
            .GetFields(
                BindingFlags.Public |
                BindingFlags.Static |
                BindingFlags.DeclaredOnly)
            .Where(f => enumerationType.IsAssignableFrom(f.FieldType))
            .Select(f => (TEnum)f.GetValue(null)!)
            .ToDictionary(e => e.Value);
    }
}