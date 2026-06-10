using DCS.Application.Abstractions;
using DCS.Application.Features.CreateSnag;
using DCS.Application.Features.CreateWorkflowDefinition;
using DCS.Application.Features.GetSnags;
using DCS.Application.Features.GetWorkflowDefinitionByCode;
using DCS.Domain.Common;
using Microsoft.Extensions.DependencyInjection;

namespace DCS.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ISender, Sender>();

        services.AddScoped<IRequestHandler<CreateWorkflowDefinitionCommand, Result<WorkflowSummaryResponse>>, CreateWorkflowDefinitionHandler>();
        services.AddScoped<IRequestHandler<GetWorkflowDefinitionByCodeQuery, Result<WorkflowDetailResponse>>, GetWorkflowDefinitionByCodeHandler>();
        services.AddScoped<IRequestHandler<CreateSnagCommand, Result<SnagResponse>>, CreateSnagHandler>();
        services.AddScoped<IRequestHandler<GetSnagsQuery, Result<IReadOnlyList<SnagListItem>>>, GetSnagsHandler>();

        return services;
    }
}
