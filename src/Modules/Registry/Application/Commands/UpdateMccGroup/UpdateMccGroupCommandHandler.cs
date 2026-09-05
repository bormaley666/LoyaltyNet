using System;
using System.Threading;
using System.Threading.Tasks;
using FluentResults;
using LoyaltyNet.Infrastructure.Mediator.Abstractions;
using LoyaltyNet.Modules.Registry.Domain;
using LoyaltyNet.Modules.Registry.Domain.Repositories;
using LoyaltyNet.Modules.Registry.Domain.Services;

namespace LoyaltyNet.Modules.Registry.Application.Commands.UpdateMccGroup;

/// <summary>
/// Обработчик <see cref="UpdateMccGroupCommand"/>
/// </summary>
/// <remarks>
/// ctor
/// </remarks>
/// <param name="categoryService"></param>
/// <param name="repository"></param>
/// <param name="unitOfWork"></param>
public sealed class UpdateMccGroupCommandHandler(IMccGroupService categoryService,
    IMccGroupRepository repository, IRegistryUnitOfWork unitOfWork) : ICommandHandler<UpdateMccGroupCommand, Result>
{

    /// <inheritdoc/>
    public async Task<Result> HandleAsync(UpdateMccGroupCommand command, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        var group = await repository.GetByCodeAsync(command.Code, cancellationToken);
        if (group is null)
        {
            return MccGroupErrors.NotFound(command.Code);
        }

        if (group.IsEquivalentTo(command.Name, command.Description))
        {
            return Result.Ok();
        }

        var newCategory = categoryService.Update(group, command.Name, command.Description);

        repository.Add(newCategory);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Ok();
    }
}
