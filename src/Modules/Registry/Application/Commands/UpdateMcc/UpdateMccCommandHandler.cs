using System;
using System.Threading;
using System.Threading.Tasks;
using FluentResults;
using LoyaltyNet.Infrastructure.Mediator.Abstractions;
using LoyaltyNet.Modules.Registry.Domain;
using LoyaltyNet.Modules.Registry.Domain.Repositories;
using LoyaltyNet.Modules.Registry.Domain.Services;

namespace LoyaltyNet.Modules.Registry.Application.Commands.UpdateMcc;

public sealed class UpdateMccCommandHandler : ICommandHandler<UpdateMccCommand, Result>
{
    private readonly IMccService _mccService;
    private readonly IMccRepository _repository;
    private readonly IRegistryUnitOfWork _unitOfWork;

    /// <summary>
    /// ctor
    /// </summary>
    /// <param name="mccService"></param>
    /// <param name="repository"></param>
    /// <param name="unitOfWork"></param>
    public UpdateMccCommandHandler(IMccService mccService, IMccRepository repository, IRegistryUnitOfWork unitOfWork)
    {
        _mccService = mccService;
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> HandleAsync(UpdateMccCommand command, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        var mcc = await _repository.GetByCodeAsync(command.Code, cancellationToken);
        if (mcc is null)
        {
            return MccErrors.NotFound(command.Code);
        }

        if (mcc.IsEquivalentTo(command.NewName))
        {
            return Result.Ok();
        }

        var newMcc = _mccService.UpdateMcc(mcc, command.NewName);

        _repository.Add(newMcc);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Ok();
    }
}
