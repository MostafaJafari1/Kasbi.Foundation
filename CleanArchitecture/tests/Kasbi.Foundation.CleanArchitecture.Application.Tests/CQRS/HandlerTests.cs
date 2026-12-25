using Kasbi.Foundation.CleanArchitecture.Application.Common;
using Kasbi.Foundation.CleanArchitecture.Application.CQRS.Commands;
using Kasbi.Foundation.CleanArchitecture.Application.CQRS.Events;
using Kasbi.Foundation.CleanArchitecture.Application.CQRS.Queries;
using Kasbi.Foundation.CleanArchitecture.Application.Exceptions;
using Kasbi.Foundation.CleanArchitecture.Common;
using Kasbi.Foundation.CleanArchitecture.Common.Errors;
using Kasbi.Foundation.CleanArchitecture.Contracts.Application.CQRS.Commands;
using Kasbi.Foundation.CleanArchitecture.Contracts.Application.CQRS.Event;
using Kasbi.Foundation.CleanArchitecture.Contracts.Application.CQRS.Queries;
using Kasbi.Foundation.CleanArchitecture.Domain.Abstractions;
using Microsoft.Extensions.Logging;
using Xunit;

namespace Kasbi.Foundation.CleanArchitecture.Application.Tests.CQRS;

public sealed class HandlerTests
{
    [Fact]
    public async Task Command_ReturnsResultAndForwardsCancellationToken()
    {
        using var cts = new CancellationTokenSource();
        var logger = new RecordingLogger();
        var command = new SampleCommand();
        var handler = new CommandHandler(logger, (message, token) =>
        {
            Assert.Same(command, message);
            Assert.Equal(cts.Token, token);
            return Task.FromResult(Result<Unit>.Success(Unit.Value));
        });

        var result = await handler.Handle(command, cts.Token);

        Assert.True(result.IsSuccess);
        Assert.Same(Unit.Value, result.Value);
        Assert.Contains(logger.Entries, x => x.Message.StartsWith("Completed Command"));
    }

    [Fact]
    public async Task Query_FailureIsNotLoggedAsSuccess()
    {
        var logger = new RecordingLogger();
        var error = Error.NotFound("Trip.NotFound", "Private error message");
        IQueryHandler<SampleQuery, int> handler = new QueryHandler(logger,
            (_, _) => Task.FromResult(Result<int>.Failure(error)));

        var result = await handler.HandleAsync(new SampleQuery(), CancellationToken.None);

        Assert.Equal(error, result.Error);
        Assert.Contains(logger.Entries, x => x.Level == LogLevel.Information && x.Message.Contains(error.Code));
        Assert.DoesNotContain(logger.Entries, x => x.Message.StartsWith("Completed") || x.Message.Contains(error.Message));
    }

    [Fact]
    public async Task Command_PreCancelledRequestDoesNotRunHandler()
    {
        using var cts = new CancellationTokenSource();
        cts.Cancel();
        var logger = new RecordingLogger();
        var handler = new CommandHandler(logger, (_, _) =>
            throw new InvalidOperationException("Handler should not run."));

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            handler.Handle(new SampleCommand(), cts.Token));

        Assert.DoesNotContain(logger.Entries, x => x.Level >= LogLevel.Error);
    }

    [Fact]
    public async Task Query_CancellationDuringExecutionIsNotAnError()
    {
        using var cts = new CancellationTokenSource();
        var logger = new RecordingLogger();
        var handler = new QueryHandler(logger, (_, token) =>
        {
            cts.Cancel();
            return Task.FromCanceled<Result<int>>(token);
        });

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => handler.Handle(new SampleQuery(), cts.Token));

        Assert.DoesNotContain(logger.Entries, x => x.Level >= LogLevel.Error);
    }

    [Fact]
    public async Task DomainEvent_ForwardsEventAndTokenAndRethrowsUnexpectedException()
    {
        using var cts = new CancellationTokenSource();
        var logger = new RecordingLogger();
        var message = new SampleDomainEvent(Guid.NewGuid(), DateTimeOffset.UtcNow);
        var exception = new InvalidOperationException("Unexpected failure");
        var handler = new DomainHandler(logger, (received, token) =>
        {
            Assert.Same(message, received);
            Assert.Equal(cts.Token, token);
            return Task.FromException(exception);
        });

        var thrown = await Assert.ThrowsAsync<InvalidOperationException>(() => handler.Handle(message, cts.Token));

        Assert.Same(exception, thrown);
        Assert.Contains(logger.Entries, x => x.Level == LogLevel.Error && x.Message.Contains(message.EventId.ToString()));
    }

    [Fact]
    public async Task IntegrationEvent_HandlesEventAndLogsIdentity()
    {
        var logger = new RecordingLogger();
        var message = new SampleIntegrationEvent(Guid.NewGuid(), DateTimeOffset.UtcNow);
        IIntegrationEventHandler<SampleIntegrationEvent> handler = new IntegrationHandler(logger, (received, token) =>
        {
            Assert.Same(message, received);
            Assert.Equal(CancellationToken.None, token);
            return Task.CompletedTask;
        });

        await handler.Handle(message, CancellationToken.None);

        Assert.Contains(logger.Entries, x => x.Message.StartsWith("Completed IntegrationEvent") &&
            x.Message.Contains(message.EventId.ToString()));
    }

    [Fact]
    public async Task Command_NullResultIsAnUnexpectedError()
    {
        var logger = new RecordingLogger();
        var handler = new CommandHandler(logger, (_, _) => Task.FromResult<Result<Unit>>(null!));

        await Assert.ThrowsAsync<InvalidOperationException>(() => handler.Handle(new SampleCommand(), CancellationToken.None));

        Assert.Contains(logger.Entries, x => x.Level == LogLevel.Error);
    }

    [Fact]
    public void AggregateNotFoundException_PreservesIdentityAndValidatesArguments()
    {
        var exception = new AggregateNotFoundException(typeof(SampleCommand), 42);

        Assert.Equal("Application.AggregateNotFound", exception.Code);
        Assert.Equal(typeof(SampleCommand), exception.AggregateType);
        Assert.Equal(42, exception.AggregateId);
        Assert.Throws<ArgumentNullException>(() => new AggregateNotFoundException(null!, 42));
        Assert.Throws<ArgumentNullException>(() => new AggregateNotFoundException(typeof(SampleCommand), null!));
    }

    private sealed record SampleCommand : ICommand<Unit>;
    private sealed record SampleQuery : IQuery<int>;
    private sealed record SampleDomainEvent(Guid EventId, DateTimeOffset OccurredAt) : IDomainEvent;
    private sealed record SampleIntegrationEvent(Guid EventId, DateTimeOffset OccurredAt) : IIntegrationEvent;

    private sealed class CommandHandler(ILogger logger, Func<SampleCommand, CancellationToken, Task<Result<Unit>>> execute)
        : BaseCommandHandler<SampleCommand, Unit>(logger)
    {
        protected override Task<Result<Unit>> HandleAsync(SampleCommand command, CancellationToken cancellationToken)
            => execute(command, cancellationToken);
    }

    private sealed class QueryHandler(ILogger logger, Func<SampleQuery, CancellationToken, Task<Result<int>>> execute)
        : BaseQueryHandler<SampleQuery, int>(logger)
    {
        protected override Task<Result<int>> HandleAsync(SampleQuery query, CancellationToken cancellationToken)
            => execute(query, cancellationToken);
    }

    private sealed class DomainHandler(ILogger logger, Func<SampleDomainEvent, CancellationToken, Task> execute)
        : BaseEventHandler<SampleDomainEvent>(logger)
    {
        protected override Task HandleAsync(SampleDomainEvent domainEvent, CancellationToken cancellationToken)
            => execute(domainEvent, cancellationToken);
    }

    private sealed class IntegrationHandler(ILogger logger, Func<SampleIntegrationEvent, CancellationToken, Task> execute)
        : BaseIntegrationEventHandler<SampleIntegrationEvent>(logger)
    {
        protected override Task HandleAsync(SampleIntegrationEvent integrationEvent, CancellationToken cancellationToken)
            => execute(integrationEvent, cancellationToken);
    }

    private sealed class RecordingLogger : ILogger
    {
        public List<(LogLevel Level, string Message)> Entries { get; } = [];

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state,
            Exception? exception, Func<TState, Exception?, string> formatter)
            => Entries.Add((logLevel, formatter(state, exception)));
    }
}
