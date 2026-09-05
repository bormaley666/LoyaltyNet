using FluentResults;
using LoyaltyNet.Infrastructure.Mediator.Abstractions;
using LoyaltyNet.Modules.Registry.Domain.ValueObjects;

namespace LoyaltyNet.Modules.Registry.Application.Commands.AttachToGroup;

public sealed class AttachToGroupCommand : ICommand<Result>
{
    /// <summary>
    /// ctor
    /// </summary>
    /// <param name="code"></param>
    /// <param name="mccCode"></param>
    public AttachToGroupCommand(MccGroupCode code, MccCode mccCode)
    {
        Code = code;
        MccCode = mccCode;
    }

    public MccGroupCode Code { get; }
    
    public MccCode MccCode { get; }
}
