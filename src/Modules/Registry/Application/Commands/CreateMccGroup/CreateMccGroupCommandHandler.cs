using System;
using System.Threading;
using System.Threading.Tasks;
using FluentResults;
using LoyaltyNet.Infrastructure.Mediator.Abstractions;
using LoyaltyNet.Modules.Registry.Domain;
using LoyaltyNet.Modules.Registry.Domain.Entities;
using LoyaltyNet.Modules.Registry.Domain.Repositories;

namespace LoyaltyNet.Modules.Registry.Application.Commands.CreateMccGroup;

/// <summary>
/// Обработчик <see cref="CreateMccGroupCommand"/>
/// </summary>
/// <remarks>
/// ctor
/// </remarks>
/// <param name="repository"></param>
/// <param name="unitOfWork"></param>
public sealed class CreateMccGroupCommandHandler(IMccGroupRepository repository, IRegistryUnitOfWork unitOfWork)
    : ICommandHandler<CreateMccGroupCommand, Result>
{
    /// <inheritdoc/>
    public async Task<Result> HandleAsync(CreateMccGroupCommand command, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        if (await repository.ExistsByCodeAsync(command.Code, cancellationToken))
        {
            return MccGroupErrors.AlreadyExists(command.Code);
        }

        var group = new MccGroup(command.Code, command.Name, command.Description, [], DateTimeOffset.UtcNow);

        repository.Add(group);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Ok();
    }
}
