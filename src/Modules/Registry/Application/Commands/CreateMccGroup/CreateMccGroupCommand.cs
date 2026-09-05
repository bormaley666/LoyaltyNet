using FluentResults;
using LoyaltyNet.Infrastructure.Mediator.Abstractions;
using LoyaltyNet.Modules.Registry.Domain.ValueObjects;

namespace LoyaltyNet.Modules.Registry.Application.Commands.CreateMccGroup;

public sealed class CreateMccGroupCommand : ICommand<Result>
{
    /// <summary>
    /// ctor
    /// </summary>
    /// <param name="code"></param>
    /// <param name="name"></param>
    /// <param name="description"></param>
    public CreateMccGroupCommand(MccGroupCode code, string name, string? description)
    {
        Code = code;
        Name = name;
        Description = description;
    }

    public MccGroupCode Code { get; }
    
    public string Name { get; }
    
    public string? Description { get; }
}
