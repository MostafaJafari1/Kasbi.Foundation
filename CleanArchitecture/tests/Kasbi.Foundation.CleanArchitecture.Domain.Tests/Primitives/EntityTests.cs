using Kasbi.Foundation.CleanArchitecture.Domain.Abstractions;
using Kasbi.Foundation.CleanArchitecture.Domain.Primitives;
using Xunit;

namespace Kasbi.Foundation.CleanArchitecture.Domain.Tests.Primitives;

public sealed class EntityTests
{
    [Fact]
    public void Constructor_preserves_identity()
    {
        var id = Guid.NewGuid();
        IEntity<Guid> entity = new Trip(id);

        Assert.Equal(id, entity.Id);
    }

    [Fact]
    public void Constructor_rejects_empty_guid()
        => Assert.Throws<ArgumentException>(() => new Trip(Guid.Empty));

    [Fact]
    public void Constructor_rejects_default_numeric_id()
        => Assert.Throws<ArgumentException>(() => new Driver(0));

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("\t")]
    public void Constructor_rejects_blank_string(string id)
        => Assert.Throws<ArgumentException>(() => new Document(id));

    [Fact]
    public void Constructor_rejects_null_id()
        => Assert.Throws<ArgumentNullException>(() => new Document(null!));

    [Fact]
    public void Entities_with_the_same_type_and_id_are_equal()
    {
        var id = Guid.NewGuid();
        Entity<Guid> first = new Trip(id);
        Entity<Guid> second = new Trip(id);

        Assert.True(first.Equals(second));
        Assert.True(first.Equals((object)second));
        Assert.True(first == second);
        Assert.False(first != second);
        Assert.Equal(first.GetHashCode(), second.GetHashCode());
        Assert.Single(new HashSet<Entity<Guid>> { first, second });
    }

    [Fact]
    public void Entities_with_different_ids_are_not_equal()
    {
        Entity<Guid> first = new Trip(Guid.NewGuid());
        Entity<Guid> second = new Trip(Guid.NewGuid());

        Assert.False(first.Equals(second));
        Assert.True(first != second);
    }

    [Fact]
    public void Entities_with_different_types_are_not_equal_even_with_the_same_id()
    {
        var id = Guid.NewGuid();
        Entity<Guid> trip = new Trip(id);
        Entity<Guid> payment = new Payment(id);

        Assert.False(trip.Equals(payment));
        Assert.False(payment.Equals(trip));
        Assert.True(trip != payment);
    }

    [Fact]
    public void Equality_is_null_safe_and_reflexive()
    {
        Entity<Guid> entity = new Trip(Guid.NewGuid());
        Entity<Guid>? absent = null;

        Assert.True(entity.Equals(entity));
        Assert.False(entity.Equals((Entity<Guid>?)null));
        Assert.False(entity.Equals((object)"unrelated"));
        Assert.False(entity == absent);
        Assert.False(absent == entity);
        Assert.True(absent == (Entity<Guid>?)null);
        Assert.True(entity != absent);
    }

    [Fact]
    public void Numeric_and_string_ids_have_value_equality()
    {
        Assert.Equal(new Driver(23), new Driver(23));
        Assert.Equal(new Document("DOC-1"), new Document("DOC-1"));
    }

    [Fact]
    public void Strongly_typed_ids_are_supported()
    {
        var id = new DispatchId(Guid.NewGuid());

        Assert.Equal(id, new Dispatch(id).Id);
        Assert.Equal(new Dispatch(id), new Dispatch(id));
        Assert.Throws<ArgumentException>(() => new Dispatch(default));
    }

    private sealed class Trip(Guid id) : Entity<Guid>(id);
    private sealed class Payment(Guid id) : Entity<Guid>(id);
    private sealed class Driver(long id) : Entity<long>(id);
    private sealed class Document(string id) : Entity<string>(id);
    private readonly record struct DispatchId(Guid Value);
    private sealed class Dispatch(DispatchId id) : Entity<DispatchId>(id);
}
