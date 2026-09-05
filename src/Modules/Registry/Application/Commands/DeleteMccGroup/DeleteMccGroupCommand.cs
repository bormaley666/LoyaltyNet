using FluentResults;
using LoyaltyNet.Infrastructure.Mediator.Abstractions;
using LoyaltyNet.Modules.Registry.Domain.ValueObjects;

namespace LoyaltyNet.Modules.Registry.Application.Commands.DeleteMccGroup;

public sealed class DeleteMccGroupCommand : ICommand<Result>
{
    /// <summary>
    /// ctor
    /// </summary>
    /// <param name="code"></param>
    public DeleteMccGroupCommand(MccGroupCode code)
    {
        Code = code;
    }

    public MccGroupCode Code { get; }
}
