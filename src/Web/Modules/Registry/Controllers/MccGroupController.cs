using System.Collections.Generic;
using System.Net.Mime;
using System.Threading.Tasks;
using LoyaltyNet.Infrastructure.Mediator.Abstractions;
using LoyaltyNet.Modules.Registry.Application.Commands.AttachToGroup;
using LoyaltyNet.Modules.Registry.Application.Commands.CreateMccGroup;
using LoyaltyNet.Modules.Registry.Application.Commands.DeleteMccGroup;
using LoyaltyNet.Modules.Registry.Application.Commands.DetachFromGroup;
using LoyaltyNet.Modules.Registry.Application.Commands.UpdateMccGroup;
using LoyaltyNet.Modules.Registry.Application.Queries.GetMccGroupList;
using LoyaltyNet.Modules.Registry.Domain.ValueObjects;
using LoyaltyNet.Web.Infrastructure;
using LoyaltyNet.Web.Infrastructure.Validation;
using LoyaltyNet.Web.Modules.Registry.Models;
using LoyaltyNet.Web.Modules.Registry.Models.Requests;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace LoyaltyNet.Web.Modules.Registry.Controllers;

[Tags("Справочники. MCC-группы")]
[ApiController]
[Route("api/v1/registry/mcc-groups")]
internal sealed class MccGroupController(IQueryMediator queries, ICommandMediator commands) : ApiController
{
    /// <summary>
    /// Получение списка категорий
    /// </summary>
    /// <returns></returns>
    [HttpGet]
    [Produces(MediaTypeNames.Application.Json)]
    [SwaggerResponse(200, "Успешное выполнение запроса", typeof(IList<MccGroupModel>))]
    public async Task<IList<MccGroupModel>> GetMccGroupsAsync()
    {
        var groups = await queries.SendAsync(new GetMccGroupListQuery());

        return groups.ToModelList();
    }

    /// <summary>
    /// Создание категории
    /// </summary>
    /// <param name="request">Параметры запроса</param>
    /// <returns></returns>
    [HttpPost]
    [Consumes(MediaTypeNames.Application.Json)]
    [Produces(MediaTypeNames.Application.Json)]
    [SwaggerResponse(204, "Успешное выполнение запроса")]
    [SwaggerResponse(400, "Некорректные входные данные")]
    [SwaggerResponse(400, "Ресурс не может быть создан или изменен по причине каких-либо ограничений")]
    public async Task<IActionResult> CreateMccGroupAsync(CreateMccGroupRequest request)
    {
        var result = await commands.SendAsync(new CreateMccGroupCommand(new MccGroupCode(request.Code), request.Name, request.Description));

        return result.IsSuccess ? Created() : Problem(result);
    }

    /// <summary>
    /// Обновление категории
    /// </summary>
    /// <param name="code">Код категории</param>
    /// <param name="request">Параметры запроса</param>
    /// <returns></returns>
    [HttpPatch("{code:int}")]
    [Consumes(MediaTypeNames.Application.Json)]
    [Produces(MediaTypeNames.Application.Json)]
    [SwaggerResponse(204, "Успешное выполнение запроса")]
    [SwaggerResponse(400, "Некорректные входные данные")]
    [SwaggerResponse(404, "Ресурс не найден")]
    [SwaggerResponse(400, "Ресурс не может быть создан или изменен по причине каких-либо ограничений")]
    public async Task<IActionResult> UpdateMccGroupAsync([CategoryCode] int code, UpdateMccGroupRequest request)
    {
        var result = await commands.SendAsync(new UpdateMccGroupCommand(new MccGroupCode(code), request.Name, request.Description));

        return result.IsSuccess ? NoContent() : Problem(result);
    }

    /// <summary>
    /// Удаление категории
    /// </summary>
    /// <param name="code">Код категории</param>
    /// <returns></returns>
    [HttpDelete("{code:int}")]
    [Produces(MediaTypeNames.Application.Json)]
    [SwaggerResponse(204, "Успешное выполнение запроса")]
    [SwaggerResponse(404, "Ресурс не найден")]
    [SwaggerResponse(409, "Ресурс не может быть создан или изменен по причине каких-либо ограничений")]
    public async Task<IActionResult> DeleteMccGroupAsync([CategoryCode] int code)
    {
        var result = await commands.SendAsync(new DeleteMccGroupCommand(new MccGroupCode(code)));

        return result.IsSuccess ? NoContent() : Problem(result);
    }

    /// <summary>
    /// Добавление MCC-кода в список категории
    /// </summary>
    /// <param name="code">Код категории</param>
    /// <param name="mccCode">Код MCC</param>
    /// <returns></returns>
    [HttpPut("{code:int}/mcc/{mccCode}")]
    [Produces(MediaTypeNames.Application.Json)]
    [SwaggerResponse(204, "Успешное выполнение запроса")]
    [SwaggerResponse(404, "Ресурс не найден")]
    [SwaggerResponse(400, "Ресурс не может быть создан или изменен по причине каких-либо ограничений")]
    public async Task<IActionResult> AttachToGroupAsync([CategoryCode] int code, [MccCode] string mccCode)
    {
        var result = await commands.SendAsync(new AttachToGroupCommand(new MccGroupCode(code), new MccCode(mccCode)));

        return result.IsSuccess ? NoContent() : Problem(result);
    }

    /// <summary>
    /// Удаление MCC-кода из списка категории
    /// </summary>
    /// <param name="code">Код категории</param>
    /// <param name="mccCode">Код MCC</param>
    /// <returns></returns>
    [HttpDelete("{code:int}/mcc/{mccCode}")]
    [Produces(MediaTypeNames.Application.Json)]
    [SwaggerResponse(204, "Успешное выполнение запроса")]
    [SwaggerResponse(404, "Ресурс не найден")]
    [SwaggerResponse(400, "Ресурс не может быть создан или изменен по причине каких-либо ограничений")]
    public async Task<IActionResult> DetachFromGroupAsync([CategoryCode] int code, [MccCode] string mccCode)
    {
        var result = await commands.SendAsync(new DetachFromGroupCommand(new MccGroupCode(code), new MccCode(mccCode)));

        return result.IsSuccess ? NoContent() : Problem(result);
    }
}
