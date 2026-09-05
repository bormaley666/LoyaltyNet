using System;
using System.Threading;
using System.Threading.Tasks;
using FluentResults;
using LoyaltyNet.Infrastructure.Mediator.Abstractions;
using LoyaltyNet.Modules.Registry.Domain;
using LoyaltyNet.Modules.Registry.Domain.Repositories;

namespace LoyaltyNet.Modules.Registry.Application.Commands.DeleteMcc;

/// <summary>
/// ctor
/// </summary>
/// <param name="repository"></param>
/// <param name="unitOfWork"></param>
public sealed class DeleteMccCommandHandler(IMccRepository repository, IRegistryUnitOfWork unitOfWork) : ICommandHandler<DeleteMccCommand, Result>
{
    public async Task<Result> HandleAsync(DeleteMccCommand command, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        var mcc = await repository.GetByCodeAsync(command.Code, cancellationToken);
        if (mcc is null)
        {
            return MccErrors.NotFound(command.Code);
        }

        mcc.Deactivate();
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Ok();
    }
}
