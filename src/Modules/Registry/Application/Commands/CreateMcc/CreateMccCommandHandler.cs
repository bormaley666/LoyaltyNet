using System;
using System.Threading;
using System.Threading.Tasks;
using FluentResults;
using LoyaltyNet.Infrastructure.Mediator.Abstractions;
using LoyaltyNet.Modules.Registry.Domain;
using LoyaltyNet.Modules.Registry.Domain.Entities;
using LoyaltyNet.Modules.Registry.Domain.Repositories;

namespace LoyaltyNet.Modules.Registry.Application.Commands.CreateMcc;

/// <summary>
/// Обработчик <see cref="CreateMccCommand"/>
/// </summary>
/// <param name="repository"></param>
/// <param name="unitOfWork"></param>
public sealed class CreateMccCommandHandler(IMccRepository repository, IRegistryUnitOfWork unitOfWork) : ICommandHandler<CreateMccCommand, Result>
{
    /// <inheritdoc/>
    public async Task<Result> HandleAsync(CreateMccCommand command, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        if (await repository.ExistsByCodeAsync(command.Code, cancellationToken))
        {
            return MccErrors.AlreadyExists(command.Code);
        }

        var mcc = new Mcc(command.Code, command.Name, null, DateTimeOffset.UtcNow);

        repository.Add(mcc);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Ok();
    }
}
