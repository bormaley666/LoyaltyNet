using System;
using System.Threading;
using System.Threading.Tasks;
using FluentResults;
using LoyaltyNet.Infrastructure.Mediator.Abstractions;
using LoyaltyNet.Modules.Registry.Domain;
using LoyaltyNet.Modules.Registry.Domain.Repositories;
using LoyaltyNet.Modules.Registry.Domain.Services;

namespace LoyaltyNet.Modules.Registry.Application.Commands.DetachFromGroup;

public sealed class DetachFromGroupCommandHandler : ICommandHandler<DetachFromGroupCommand, Result>
{
    private readonly IMccGroupService _categoryService;
    private readonly IMccGroupRepository _categoryRepository;
    private readonly IMccRepository _mccRepository;
    private readonly IRegistryUnitOfWork _unitOfWork;

    /// <summary>
    /// ctor
    /// </summary>
    /// <param name="categoryService"></param>
    /// <param name="categoryRepository"></param>
    /// <param name="mccRepository"></param>
    /// <param name="unitOfWork"></param>
    public DetachFromGroupCommandHandler(
        IMccGroupService categoryService,
        IMccGroupRepository categoryRepository,
        IMccRepository mccRepository,
        IRegistryUnitOfWork unitOfWork)
    {
        _categoryService = categoryService;
        _categoryRepository = categoryRepository;
        _mccRepository = mccRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> HandleAsync(DetachFromGroupCommand command, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        var category = await _categoryRepository.GetByCodeAsync(command.Code, cancellationToken);
        if (category is null)
        {
            return MccGroupErrors.NotFound(command.Code);
        }

        var mcc = await _mccRepository.GetByCodeAsync(command.MccCode, cancellationToken);
        if (mcc is null)
        {
            return MccErrors.NotFound(command.MccCode);
        }

        var result = _categoryService.DetachFromCategory(category, mcc);
        if (result.IsFailed)
        {
            return Result.Fail(result.Errors);
        }

        _mccRepository.Add(result.Value);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Ok();
    }
}
