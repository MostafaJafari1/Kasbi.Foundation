using Kasbi.Foundation.CleanArchitecture.Contracts.Infrastructure.Data.Write;
using FluentValidation;
using Kasbi.Foundation.CleanArchitecture.Common;
using Kasbi.Foundation.CleanArchitecture.Common.Errors;
using Kasbi.Foundation.Extensions.MediatR.CQRS.Commands;
using Kasbi.Foundation.Extensions.MediatR.CQRS.Events;
using Kasbi.Foundation.CleanArchitecture.Domain.Abstractions;
using Kasbi.Foundation.Extensions.MediatR.CQRS.Queries;
using Kasbi.Foundation.Extensions.MediatR.Transactions;
using global::MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Xunit;

namespace Kasbi.Foundation.Extensions.MediatR.Tests;

public sealed class MediatorTests
{
    [Fact]
    public async Task Send_NoValueCommandAndGenericCommandAndQuery()
    {
        using var provider = BuildProvider();
        using var scope = provider.CreateScope();
        var sender = scope.ServiceProvider.GetRequiredService<ISender>();
        var state = scope.ServiceProvider.GetRequiredService<ExecutionState>();

        Result command = await sender.Send(new CancelTrip(12));
        Result<long> created = await sender.Send(new CreateTrip(17));
        Result<long> query = await sender.Send(new GetTrip(17));

        Assert.True(command.IsSuccess);
        Assert.Equal(17L, created.Value);
        Assert.Equal(17L, query.Value);
        Assert.Equal(3, state.HandlerCalls);
        Assert.Equal(0, state.TransactionsStarted);
    }

    [Fact]
    public async Task Validation_ShortCircuitsBothResultTypes()
    {
        using var provider = BuildProvider();
        using var scope = provider.CreateScope();
        var sender = scope.ServiceProvider.GetRequiredService<ISender>();
        var state = scope.ServiceProvider.GetRequiredService<ExecutionState>();

        Result failed = await sender.Send(new CancelTrip(0));
        Result<long> typed = await sender.Send(new CreateTrip(0));

        Assert.True(failed.IsFailure);
        Assert.Equal(ErrorType.Validation, failed.Error.Type);
        Assert.Equal("TripId.Trip.Invalid", failed.Error.Code);
        Assert.True(typed.IsFailure);
        Assert.Equal(ErrorType.Validation, typed.Error.Type);
        Assert.Equal(0, state.HandlerCalls);
        Assert.Equal(0, state.TransactionsStarted);
    }

    [Theory]
    [InlineData(true, 1)]
    [InlineData(false, 0)]
    public async Task Transaction_CommitOnlyOnSuccess(bool succeed, int expectedCommits)
    {
        using var provider = BuildProvider();
        using var scope = provider.CreateScope();
        var sender = scope.ServiceProvider.GetRequiredService<ISender>();
        var state = scope.ServiceProvider.GetRequiredService<ExecutionState>();

        var result = await sender.Send(new SaveTrip(1, succeed));

        Assert.Equal(succeed, result.IsSuccess);
        Assert.Equal(1, state.TransactionsStarted);
        Assert.Equal(expectedCommits, state.Commits);
        Assert.Equal(1, state.Disposals);
    }

    [Fact]
    public async Task Transaction_ValidationFailureDoesNotBeginTransaction()
    {
        using var provider = BuildProvider();
        using var scope = provider.CreateScope();
        var sender = scope.ServiceProvider.GetRequiredService<ISender>();
        var state = scope.ServiceProvider.GetRequiredService<ExecutionState>();

        var result = await sender.Send(new SaveTrip(0, true));

        Assert.True(result.IsFailure);
        Assert.Equal(0, state.TransactionsStarted);
        Assert.Equal(0, state.HandlerCalls);
    }

    [Fact]
    public async Task Transaction_ExceptionDisposesWithoutCommit()
    {
        using var provider = BuildProvider();
        using var scope = provider.CreateScope();
        var sender = scope.ServiceProvider.GetRequiredService<ISender>();
        var state = scope.ServiceProvider.GetRequiredService<ExecutionState>();

        await Assert.ThrowsAsync<InvalidOperationException>(() => sender.Send(new SaveTrip(1, true, true)));

        Assert.Equal(1, state.TransactionsStarted);
        Assert.Equal(0, state.Commits);
        Assert.Equal(1, state.Disposals);
    }

    [Fact]
    public async Task Cancellation_StopsExecution()
    {
        using var provider = BuildProvider();
        using var scope = provider.CreateScope();
        var sender = scope.ServiceProvider.GetRequiredService<ISender>();
        var state = scope.ServiceProvider.GetRequiredService<ExecutionState>();

        using var cts = new CancellationTokenSource();
        cts.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => sender.Send(new SaveTrip(1, true), cts.Token));

        Assert.Equal(0, state.TransactionsStarted);
        Assert.Equal(0, state.HandlerCalls);
    }

    [Fact]
    public async Task TransactionalCommand_WithoutFactoryFailsBeforeExecution()
    {
        using var provider = BuildProvider(includeTransactions: false);
        using var scope = provider.CreateScope();
        var sender = scope.ServiceProvider.GetRequiredService<ISender>();
        var state = scope.ServiceProvider.GetRequiredService<ExecutionState>();

        await Assert.ThrowsAsync<InvalidOperationException>(() => sender.Send(new SaveTrip(1, true)));

        Assert.Equal(0, state.TransactionsStarted);
        Assert.Equal(0, state.HandlerCalls);
    }

    [Fact]
    public async Task NativeMediatRRequest_StillWorksWithFoundationRegistered()
    {
        using var provider = BuildProvider();
        using var scope = provider.CreateScope();
        var sender = scope.ServiceProvider.GetRequiredService<ISender>();

        Assert.Equal(7, await sender.Send(new NativeRequest()));
    }

    [Fact]
    public async Task DomainEvent_PublishesUsingConcreteEventType()
    {
        using var provider = BuildProvider();
        using var scope = provider.CreateScope();
        var publisher = scope.ServiceProvider.GetRequiredService<IPublisher>();
        var state = scope.ServiceProvider.GetRequiredService<ExecutionState>();
        IDomainEvent domainEvent = new TripCreated(Guid.NewGuid(), DateTimeOffset.UtcNow);

        await publisher.PublishDomainEventAsync(domainEvent);

        Assert.Equal(domainEvent.EventId, state.LastEventId);
    }

    [Fact]
    public async Task Logging_RecordsExpectedFailureOnceWithoutErrorMessage()
    {
        var logs = new RecordingLoggerProvider();
        using var provider = BuildProvider(logs: logs);
        using var scope = provider.CreateScope();
        var sender = scope.ServiceProvider.GetRequiredService<ISender>();

        var result = await sender.Send(new SaveTrip(1, false));

        Assert.True(result.IsFailure);
        Assert.Single(logs.Entries.Where(x => x.Level == LogLevel.Information &&
            x.Message.Contains("Trip.Conflict")));
        Assert.DoesNotContain(logs.Entries, x => x.Message.Contains("Trip conflict."));
        Assert.DoesNotContain(logs.Entries, x => x.Message.StartsWith("Completed"));
    }

    private static ServiceProvider BuildProvider(bool includeTransactions = true, RecordingLoggerProvider? logs = null)
    {
        var services = new ServiceCollection();
        services.AddScoped<ExecutionState>();

        if (logs is not null)
            services.AddLogging(builder => builder.AddProvider(logs).SetMinimumLevel(LogLevel.Debug));

        services.AddFoundationMediatR(typeof(MediatorTests).Assembly);

        if (includeTransactions)
            services.AddFoundationMediatRTransactions<TransactionFactory>();

        return services.BuildServiceProvider(new ServiceProviderOptions
        {
            ValidateScopes = true,
            ValidateOnBuild = true
        });
    }

    public sealed record CancelTrip(long TripId) : ICommand;
    public sealed record CreateTrip(long TripId) : ICommand<long>;
    public sealed record GetTrip(long TripId) : IQuery<long>;
    public sealed record SaveTrip(long TripId, bool Succeed, bool Throw = false) : ICommand, ITransactionalCommand;
    public sealed record NativeRequest : IRequest<int>;

    public sealed record TripCreated(Guid EventId, DateTimeOffset OccurredAt) : IDomainEvent;

    public sealed class TripCreatedHandler(ILogger<TripCreatedHandler> logger, ExecutionState state)
        : BaseDomainEventHandler<TripCreated>(logger)
    {
        protected override Task HandleAsync(TripCreated domainEvent, CancellationToken cancellationToken)
        {
            state.LastEventId = domainEvent.EventId;
            return Task.CompletedTask;
        }
    }

    public sealed class NativeHandler : IRequestHandler<NativeRequest, int>
    {
        public Task<int> Handle(NativeRequest request, CancellationToken cancellationToken) => Task.FromResult(7);
    }

    public sealed class CancelTripValidator : AbstractValidator<CancelTrip>
    {
        public CancelTripValidator() =>
            RuleFor(x => x.TripId).GreaterThan(0).WithErrorCode("Trip.Invalid");
    }

    public sealed class CreateTripValidator : AbstractValidator<CreateTrip>
    {
        public CreateTripValidator() =>
            RuleFor(x => x.TripId).GreaterThan(0).WithErrorCode("Trip.Invalid");
    }

    public sealed class SaveTripValidator : AbstractValidator<SaveTrip>
    {
        public SaveTripValidator() =>
            RuleFor(x => x.TripId).GreaterThan(0).WithErrorCode("Trip.Invalid");
    }

    public sealed class CancelHandler(ILogger<CancelHandler> logger, ExecutionState state)
        : BaseCommandHandler<CancelTrip>(logger)
    {
        protected override Task<Result> HandleAsync(CancelTrip command, CancellationToken cancellationToken)
        {
            state.HandlerCalls++;
            return Task.FromResult(Result.Success());
        }
    }

    public sealed class CreateHandler(ILogger<CreateHandler> logger, ExecutionState state)
        : BaseCommandHandler<CreateTrip, long>(logger)
    {
        protected override Task<Result<long>> HandleAsync(CreateTrip command, CancellationToken cancellationToken)
        {
            state.HandlerCalls++;
            return Task.FromResult<Result<long>>(command.TripId);
        }
    }

    public sealed class GetHandler(ILogger<GetHandler> logger, ExecutionState state)
        : BaseQueryHandler<GetTrip, long>(logger)
    {
        protected override Task<Result<long>> HandleAsync(GetTrip query, CancellationToken cancellationToken)
        {
            state.HandlerCalls++;
            return Task.FromResult<Result<long>>(query.TripId);
        }
    }

    public sealed class SaveHandler(ILogger<SaveHandler> logger, ExecutionState state)
        : BaseCommandHandler<SaveTrip>(logger)
    {
        protected override Task<Result> HandleAsync(SaveTrip command, CancellationToken cancellationToken)
        {
            state.HandlerCalls++;

            if (command.Throw)
                throw new InvalidOperationException("Handler failed.");

            return Task.FromResult(command.Succeed
                ? Result.Success()
                : Result.Failure(Error.Conflict("Trip.Conflict", "Trip conflict.")));
        }
    }

    private sealed class RecordingLoggerProvider : ILoggerProvider
    {
        public List<(LogLevel Level, string Message)> Entries { get; } = [];

        public ILogger CreateLogger(string categoryName) => new RecordingLogger(Entries);

        public void Dispose() { }

        private sealed class RecordingLogger(List<(LogLevel Level, string Message)> entries) : ILogger
        {
            public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

            public bool IsEnabled(LogLevel logLevel) => true;

            public void Log<TState>(LogLevel logLevel, EventId eventId, TState state,
                Exception? exception, Func<TState, Exception?, string> formatter)
                => entries.Add((logLevel, formatter(state, exception)));
        }
    }

    public sealed class ExecutionState
    {
        public Guid? LastEventId { get; set; }
        public int HandlerCalls { get; set; }
        public int TransactionsStarted { get; set; }
        public int Commits { get; set; }
        public int Disposals { get; set; }
    }

    public sealed class TransactionFactory(ExecutionState state) : ICommandTransactionFactory
    {
        public Task<ICommandTransaction> BeginAsync(CancellationToken cancellationToken)
        {
            state.TransactionsStarted++;
            return Task.FromResult<ICommandTransaction>(new TestTransaction(state));
        }
    }

    private sealed class TestTransaction(ExecutionState state) : ICommandTransaction
    {
        public Task CommitAsync(CancellationToken cancellationToken)
        {
            state.Commits++;
            return Task.CompletedTask;
        }

        public ValueTask DisposeAsync()
        {
            state.Disposals++;
            return ValueTask.CompletedTask;
        }
    }
}
