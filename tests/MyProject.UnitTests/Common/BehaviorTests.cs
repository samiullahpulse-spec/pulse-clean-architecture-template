using FluentValidation;
using MediatR;
using MyProject.Application.Common.Behaviors;
using MyProject.Application.Common.Interfaces;
using MyProject.Domain.Interfaces;
using ValidationException = MyProject.Application.Common.Exceptions.ValidationException;

namespace MyProject.UnitTests.Common;

public sealed class BehaviorTests
{
    public sealed record SampleRequest(string Name) : IRequest<string>;

    public sealed record SampleTransactionalRequest : IRequest<string>, ITransactionalRequest;

    private sealed class SampleRequestValidator : AbstractValidator<SampleRequest>
    {
        public SampleRequestValidator() => RuleFor(r => r.Name).NotEmpty();
    }

    [Fact]
    public async Task ValidationBehavior_throws_with_field_errors_and_skips_handler()
    {
        var behavior = new ValidationBehavior<SampleRequest, string>([new SampleRequestValidator()]);
        var handlerCalled = false;

        var act = () => behavior.Handle(new SampleRequest(""), _ =>
        {
            handlerCalled = true;
            return Task.FromResult("ok");
        }, CancellationToken.None);

        var exception = await act.Should().ThrowAsync<ValidationException>();
        exception.Which.Errors.Should().ContainKey(nameof(SampleRequest.Name));
        handlerCalled.Should().BeFalse();
    }

    [Fact]
    public async Task ValidationBehavior_calls_handler_when_valid()
    {
        var behavior = new ValidationBehavior<SampleRequest, string>([new SampleRequestValidator()]);

        var result = await behavior.Handle(new SampleRequest("x"), _ => Task.FromResult("ok"), CancellationToken.None);

        result.Should().Be("ok");
    }

    [Fact]
    public async Task TransactionBehavior_wraps_only_transactional_requests()
    {
        var unitOfWork = new Mock<IUnitOfWork>();
        unitOfWork
            .Setup(u => u.ExecuteInTransactionAsync(It.IsAny<Func<CancellationToken, Task<string>>>(), It.IsAny<CancellationToken>()))
            .Returns<Func<CancellationToken, Task<string>>, CancellationToken>((op, ct) => op(ct));

        var plain = new TransactionBehavior<SampleRequest, string>(unitOfWork.Object);
        var transactional = new TransactionBehavior<SampleTransactionalRequest, string>(unitOfWork.Object);

        (await plain.Handle(new SampleRequest("x"), _ => Task.FromResult("a"), CancellationToken.None)).Should().Be("a");
        unitOfWork.Verify(
            u => u.ExecuteInTransactionAsync(It.IsAny<Func<CancellationToken, Task<string>>>(), It.IsAny<CancellationToken>()),
            Times.Never);

        (await transactional.Handle(new SampleTransactionalRequest(), _ => Task.FromResult("b"), CancellationToken.None)).Should().Be("b");
        unitOfWork.Verify(
            u => u.ExecuteInTransactionAsync(It.IsAny<Func<CancellationToken, Task<string>>>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }
}
