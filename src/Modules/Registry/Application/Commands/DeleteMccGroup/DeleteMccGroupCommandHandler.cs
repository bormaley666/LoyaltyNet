using System;
using System.Threading;
using System.Threading.Tasks;
using FluentResults;
using LoyaltyNet.Infrastructure.Mediator.Abstractions;
using LoyaltyNet.Modules.Registry.Domain;
using LoyaltyNet.Modules.Registry.Domain.Repositories;
using LoyaltyNet.Modules.Registry.Domain.Services;

namespace LoyaltyNet.Modules.Registry.Application.Commands.DeleteMccGroup;

/// <summary>
/// Обработчик <see cref="DeleteMccGroupCommand"/>
/// </summary>
/// <remarks>
/// ctor
/// </remarks>
/// <param name="groupService"></param>
/// <param name="repository"></param>
/// <param name="mccCommandRepository"></param>
/// <param name="unitOfWork"></param>
public sealed class DeleteMccGroupCommandHandler(IMccGroupService groupService, IMccGroupRepository repository,
    IMccRepository mccCommandRepository, IRegistryUnitOfWork unitOfWork) : ICommandHandler<DeleteMccGroupCommand, Result>
{
    /// <inheritdoc/>
    public async Task<Result> HandleAsync(DeleteMccGroupCommand command, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        var category = await repository.GetByCodeAsync(command.Code, cancellationToken);
        if (category is null)
        {
            return MccGroupErrors.NotFound(command.Code);
        }

        var mccs = groupService.Deactivate(category);
        mccCommandRepository.AddRange(mccs);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Ok();
    }
}
