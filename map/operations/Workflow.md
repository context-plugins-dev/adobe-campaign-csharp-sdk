<!-- Generated file — do not edit; regenerated with the SDK. -->

# Workflow — operations

Accessor: `client.Workflow` · Source: `src/AdobeCampaign/Api/Workflow.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### WorkflowPostEvent

- **Server group**: `DefaultAdobeCampaignClassicDataManagementApi`
- **Auth**: `options.SessionToken`
- **Signature**: `WorkflowPostEvent(WorkflowPostEventOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SoapAction`
- **Returns**: `void` (Task)
- **Error**: `ApiException<WorkflowPostEventError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `WorkflowPostEventOperationRequest` | `src/AdobeCampaign/Requests/Workflow/WorkflowPostEventOperationRequest.cs` |
| `SoapAction2` | `src/AdobeCampaign/Models/Enums/SoapAction2.cs` |
| `WorkflowPostEventError` | `src/AdobeCampaign/Errors/WorkflowPostEventError.cs` |

### WorkflowStart

- **Server group**: `DefaultAdobeCampaignClassicDataManagementApi`
- **Auth**: `options.SessionToken`
- **Signature**: `WorkflowStart(WorkflowStartRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SoapAction`
- **Returns**: `void` (Task)
- **Error**: `ApiException<WorkflowStartError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `WorkflowStartRequest` | `src/AdobeCampaign/Requests/Workflow/WorkflowStartRequest.cs` |
| `SoapActionAdobeCampaignClassicWorkflowApi` | `src/AdobeCampaign/Models/Enums/SoapActionAdobeCampaignClassicWorkflowApi.cs` |
| `WorkflowStartError` | `src/AdobeCampaign/Errors/WorkflowStartError.cs` |

### WorkflowStop

- **Server group**: `DefaultAdobeCampaignClassicDataManagementApi`
- **Auth**: `options.SessionToken`
- **Signature**: `WorkflowStop(WorkflowStopRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SoapAction`
- **Returns**: `void` (Task)
- **Error**: `ApiException<WorkflowStopError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `WorkflowStopRequest` | `src/AdobeCampaign/Requests/Workflow/WorkflowStopRequest.cs` |
| `SoapAction1AdobeCampaignClassicWorkflowApi` | `src/AdobeCampaign/Models/Enums/SoapAction1AdobeCampaignClassicWorkflowApi.cs` |
| `WorkflowStopError` | `src/AdobeCampaign/Errors/WorkflowStopError.cs` |

