# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and where an operation offers an `…AsResult` sibling, that sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AdobeCampaignClient](src/AdobeCampaign/AdobeCampaignClient.cs)

## CustomResources

> Source: [CustomResources](src/AdobeCampaign/Api/CustomResources.cs)

<details>
<summary><code>Task&lt;PaginatedResponse&gt; ListCustomResources(ListCustomResourcesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves records from a standalone custom resource not linked to profiles.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CustomResources.ListCustomResources(new ListCustomResourcesRequest
    {
        CusResourceName = "Example Campaign",
        XApiKey = "some example string",
    });
    // TODO: Handle 'response' of type PaginatedResponse
}
catch (ApiException<ListCustomResourcesError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListCustomResourcesRequest](src/AdobeCampaign/Requests/CustomResources/ListCustomResourcesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PaginatedResponse](src/AdobeCampaign/Models/PaginatedResponse.cs)</code>

**OnError**: <code>[ApiException](src/AdobeCampaign/Core/Exceptions/ApiException.cs)&lt;[ListCustomResourcesError](src/AdobeCampaign/Errors/ListCustomResourcesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PaginatedResponse&gt; ListProfileLinkedCustomResources(ListProfileLinkedCustomResourcesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves records from a profile-linked custom resource. Custom resources are defined with the cus prefix in Campaign Standard.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CustomResources.ListProfileLinkedCustomResources(
        new ListProfileLinkedCustomResourcesRequest
        {
            CusResourceName = "Example Campaign",
            XApiKey = "some example string",
        });
    // TODO: Handle 'response' of type PaginatedResponse
}
catch (ApiException<ListProfileLinkedCustomResourcesError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListProfileLinkedCustomResourcesRequest](src/AdobeCampaign/Requests/CustomResources/ListProfileLinkedCustomResourcesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PaginatedResponse](src/AdobeCampaign/Models/PaginatedResponse.cs)</code>

**OnError**: <code>[ApiException](src/AdobeCampaign/Core/Exceptions/ApiException.cs)&lt;[ListProfileLinkedCustomResourcesError](src/AdobeCampaign/Errors/ListProfileLinkedCustomResourcesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## DataManagement

> Source: [DataManagement](src/AdobeCampaign/Api/DataManagement.cs)

<details>
<summary><code>Task SessionWrite(SessionWriteRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Writes data records to a Campaign schema. The _operation attribute on the entity element controls the behavior: insert (create new), insertOrUpdate (create or update if exists), update (modify existing), delete (remove record). SOAP Action: xtk:session#Write

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DataManagement.SessionWrite(new SessionWriteRequest { SoapAction = SoapAction.XtkSessionWrite });
}
catch (ApiException<SessionWriteError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SessionWriteRequest](src/AdobeCampaign/Requests/DataManagement/SessionWriteRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AdobeCampaign/Core/Exceptions/ApiException.cs)&lt;[SessionWriteError](src/AdobeCampaign/Errors/SessionWriteError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task SessionWriteCollection(SessionWriteCollectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Writes a collection of data records to a Campaign schema in a single call. Each entity element in the collection can have its own _operation attribute. SOAP Action: xtk:session#WriteCollection

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DataManagement.SessionWriteCollection(new SessionWriteCollectionRequest
    {
        SoapAction = SoapActionSessionWriteCollection.XtkSessionWriteCollection,
    });
}
catch (ApiException<SessionWriteCollectionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SessionWriteCollectionRequest](src/AdobeCampaign/Requests/DataManagement/SessionWriteCollectionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AdobeCampaign/Core/Exceptions/ApiException.cs)&lt;[SessionWriteCollectionError](src/AdobeCampaign/Errors/SessionWriteCollectionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Delivery

> Source: [Delivery](src/AdobeCampaign/Api/Delivery.cs)

<details>
<summary><code>Task DeliveryPrepareAndStart(DeliveryPrepareAndStartRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Prepares and immediately starts sending a delivery. Combines the preparation (target calculation, personalization) and sending steps. SOAP Action: nms:delivery#PrepareAndStart

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Delivery.DeliveryPrepareAndStart(new DeliveryPrepareAndStartRequest
    {
        SoapAction = SoapActionAdobeCampaignClassicDeliveryApi.NmsDeliveryPrepareAndStart,
    });
}
catch (ApiException<DeliveryPrepareAndStartError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeliveryPrepareAndStartRequest](src/AdobeCampaign/Requests/Delivery/DeliveryPrepareAndStartRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AdobeCampaign/Core/Exceptions/ApiException.cs)&lt;[DeliveryPrepareAndStartError](src/AdobeCampaign/Errors/DeliveryPrepareAndStartError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task SubmitDelivery(SubmitDeliveryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Submits a delivery for processing. The delivery must be in a valid state for submission. SOAP Action: nms:delivery#SubmitDelivery

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Delivery.SubmitDelivery(new SubmitDeliveryRequest
    {
        SoapAction = SoapActionSubmitDelivery.NmsDeliverySubmitDelivery,
    });
}
catch (ApiException<SubmitDeliveryError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SubmitDeliveryRequest](src/AdobeCampaign/Requests/Delivery/SubmitDeliveryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AdobeCampaign/Core/Exceptions/ApiException.cs)&lt;[SubmitDeliveryError](src/AdobeCampaign/Errors/SubmitDeliveryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## MarketingHistoryApi

> Source: [MarketingHistoryApi](src/AdobeCampaign/Api/MarketingHistoryApi.cs)

<details>
<summary><code>Task&lt;MarketingHistory&gt; GetMarketingHistory(GetMarketingHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the marketing event history for a specific profile, including delivery logs and mirror page links.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MarketingHistoryApi.GetMarketingHistory(new GetMarketingHistoryRequest
    {
        Pkey = "some example string",
        XApiKey = "some example string",
    });
    // TODO: Handle 'response' of type MarketingHistory
}
catch (ApiException<GetMarketingHistoryError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetMarketingHistoryRequest](src/AdobeCampaign/Requests/MarketingHistoryApi/GetMarketingHistoryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[MarketingHistory](src/AdobeCampaign/Models/MarketingHistory.cs)</code>

**OnError**: <code>[ApiException](src/AdobeCampaign/Core/Exceptions/ApiException.cs)&lt;[GetMarketingHistoryError](src/AdobeCampaign/Errors/GetMarketingHistoryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Metadata

> Source: [Metadata](src/AdobeCampaign/Api/Metadata.cs)

<details>
<summary><code>Task&lt;ResourceMetadata&gt; GetResourceMetadata(GetResourceMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves metadata for a Campaign Standard resource, including field definitions, data types, available filters, and data policies.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Metadata.GetResourceMetadata(new GetResourceMetadataRequest
    {
        ResourceName = "Example Campaign",
        XApiKey = "some example string",
    });
    // TODO: Handle 'response' of type ResourceMetadata
}
catch (ApiException<GetResourceMetadataError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetResourceMetadataRequest](src/AdobeCampaign/Requests/Metadata/GetResourceMetadataRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ResourceMetadata](src/AdobeCampaign/Models/ResourceMetadata.cs)</code>

**OnError**: <code>[ApiException](src/AdobeCampaign/Core/Exceptions/ApiException.cs)&lt;[GetResourceMetadataError](src/AdobeCampaign/Errors/GetResourceMetadataError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## OrganizationalUnits

> Source: [OrganizationalUnits](src/AdobeCampaign/Api/OrganizationalUnits.cs)

<details>
<summary><code>Task&lt;PaginatedOrgUnitResponse&gt; ListOrgUnits(ListOrgUnitsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the list of organizational units used for access control and data partitioning.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationalUnits.ListOrgUnits(new ListOrgUnitsRequest
    {
        XApiKey = "some example string",
    });
    // TODO: Handle 'response' of type PaginatedOrgUnitResponse
}
catch (ApiException<ListOrgUnitsError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListOrgUnitsRequest](src/AdobeCampaign/Requests/OrganizationalUnits/ListOrgUnitsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PaginatedOrgUnitResponse](src/AdobeCampaign/Models/PaginatedOrgUnitResponse.cs)</code>

**OnError**: <code>[ApiException](src/AdobeCampaign/Core/Exceptions/ApiException.cs)&lt;[ListOrgUnitsError](src/AdobeCampaign/Errors/ListOrgUnitsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Privacy

> Source: [Privacy](src/AdobeCampaign/Api/Privacy.cs)

<details>
<summary><code>Task&lt;PrivacyRequestResponse&gt; CreatePrivacyRequest(CreatePrivacyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a GDPR or CCPA privacy request for data access or deletion. Supports both access requests (retrieve all data for a data subject) and delete requests (remove all data for a data subject).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Privacy.CreatePrivacyRequest(new CreatePrivacyRequest
    {
        XApiKey = "some example string",
        Body = new PrivacyRequest
        {
            Name = "some example string",
            NamespaceName = "some example string",
            ReconciliationValue = "some example string",
            Regulation = Regulation.Gdpr,
            Type = TypeEnum.Access,
        },
    });
    // TODO: Handle 'response' of type PrivacyRequestResponse
}
catch (ApiException<CreatePrivacyRequestError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreatePrivacyRequest](src/AdobeCampaign/Requests/Privacy/CreatePrivacyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PrivacyRequestResponse](src/AdobeCampaign/Models/PrivacyRequestResponse.cs)</code>

**OnError**: <code>[ApiException](src/AdobeCampaign/Core/Exceptions/ApiException.cs)&lt;[CreatePrivacyRequestError](src/AdobeCampaign/Errors/CreatePrivacyRequestError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ProfileAndServices

> Source: [ProfileAndServices](src/AdobeCampaign/Api/ProfileAndServices.cs)

<details>
<summary><code>Task&lt;Service&gt; CreateService(CreateServiceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new subscription service.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ProfileAndServices.CreateService(new CreateServiceRequest
    {
        XApiKey = "some example string",
        Body = new ServiceCreate { Label = "some example string" },
    });
    // TODO: Handle 'response' of type Service
}
catch (ApiException<CreateServiceError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateServiceRequest](src/AdobeCampaign/Requests/ProfileAndServices/CreateServiceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Service](src/AdobeCampaign/Models/Service.cs)</code>

**OnError**: <code>[ApiException](src/AdobeCampaign/Core/Exceptions/ApiException.cs)&lt;[CreateServiceError](src/AdobeCampaign/Errors/CreateServiceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteService(DeleteServiceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a specific subscription service by its PKEY identifier.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ProfileAndServices.DeleteService(new DeleteServiceRequest
    {
        Pkey = "some example string",
        XApiKey = "some example string",
    });
}
catch (ApiException<DeleteServiceError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteServiceRequest](src/AdobeCampaign/Requests/ProfileAndServices/DeleteServiceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AdobeCampaign/Core/Exceptions/ApiException.cs)&lt;[DeleteServiceError](src/AdobeCampaign/Errors/DeleteServiceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Service&gt; GetService(GetServiceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a specific subscription service by its PKEY identifier.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ProfileAndServices.GetService(new GetServiceRequest
    {
        Pkey = "some example string",
        XApiKey = "some example string",
    });
    // TODO: Handle 'response' of type Service
}
catch (ApiException<GetServiceError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetServiceRequest](src/AdobeCampaign/Requests/ProfileAndServices/GetServiceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Service](src/AdobeCampaign/Models/Service.cs)</code>

**OnError**: <code>[ApiException](src/AdobeCampaign/Core/Exceptions/ApiException.cs)&lt;[GetServiceError](src/AdobeCampaign/Errors/GetServiceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PaginatedServiceResponse&gt; ListServices(ListServicesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a paginated list of subscription services.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ProfileAndServices.ListServices(new ListServicesRequest
    {
        XApiKey = "some example string",
    });
    // TODO: Handle 'response' of type PaginatedServiceResponse
}
catch (ApiException<ListServicesError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListServicesRequest](src/AdobeCampaign/Requests/ProfileAndServices/ListServicesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PaginatedServiceResponse](src/AdobeCampaign/Models/PaginatedServiceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AdobeCampaign/Core/Exceptions/ApiException.cs)&lt;[ListServicesError](src/AdobeCampaign/Errors/ListServicesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Service&gt; UpdateService(UpdateServiceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Partially updates a subscription service with the provided attributes.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ProfileAndServices.UpdateService(new UpdateServiceRequest
    {
        Pkey = "some example string",
        XApiKey = "some example string",
        Body = new ServiceUpdate(),
    });
    // TODO: Handle 'response' of type Service
}
catch (ApiException<UpdateServiceError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateServiceRequest](src/AdobeCampaign/Requests/ProfileAndServices/UpdateServiceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Service](src/AdobeCampaign/Models/Service.cs)</code>

**OnError**: <code>[ApiException](src/AdobeCampaign/Core/Exceptions/ApiException.cs)&lt;[UpdateServiceError](src/AdobeCampaign/Errors/UpdateServiceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Profiles

> Source: [Profiles](src/AdobeCampaign/Api/Profiles.cs)

<details>
<summary><code>Task&lt;Profile&gt; CreateProfile(CreateProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new recipient profile with the provided attributes.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Profiles.CreateProfile(new CreateProfileRequest
    {
        XApiKey = "some example string",
        Body = new ProfileCreate { Email = "user@example.com" },
    });
    // TODO: Handle 'response' of type Profile
}
catch (ApiException<CreateProfileError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateProfileRequest](src/AdobeCampaign/Requests/Profiles/CreateProfileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Profile](src/AdobeCampaign/Models/Profile.cs)</code>

**OnError**: <code>[ApiException](src/AdobeCampaign/Core/Exceptions/ApiException.cs)&lt;[CreateProfileError](src/AdobeCampaign/Errors/CreateProfileError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteProfile(DeleteProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a specific recipient profile by its PKEY identifier.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Profiles.DeleteProfile(new DeleteProfileRequest
    {
        Pkey = "some example string",
        XApiKey = "some example string",
    });
}
catch (ApiException<DeleteProfileError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteProfileRequest](src/AdobeCampaign/Requests/Profiles/DeleteProfileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AdobeCampaign/Core/Exceptions/ApiException.cs)&lt;[DeleteProfileError](src/AdobeCampaign/Errors/DeleteProfileError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Profile&gt; GetProfile(GetProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a specific recipient profile by its PKEY identifier.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Profiles.GetProfile(new GetProfileRequest
    {
        Pkey = "some example string",
        XApiKey = "some example string",
    });
    // TODO: Handle 'response' of type Profile
}
catch (ApiException<GetProfileError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetProfileRequest](src/AdobeCampaign/Requests/Profiles/GetProfileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Profile](src/AdobeCampaign/Models/Profile.cs)</code>

**OnError**: <code>[ApiException](src/AdobeCampaign/Core/Exceptions/ApiException.cs)&lt;[GetProfileError](src/AdobeCampaign/Errors/GetProfileError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PaginatedProfileResponse&gt; ListProfiles(ListProfilesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a paginated list of recipient profiles. Supports filtering, sorting, and pagination through query parameters.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Profiles.ListProfiles(new ListProfilesRequest { XApiKey = "some example string" });
    // TODO: Handle 'response' of type PaginatedProfileResponse
}
catch (ApiException<ListProfilesError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListProfilesRequest](src/AdobeCampaign/Requests/Profiles/ListProfilesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PaginatedProfileResponse](src/AdobeCampaign/Models/PaginatedProfileResponse.cs)</code>

**OnError**: <code>[ApiException](src/AdobeCampaign/Core/Exceptions/ApiException.cs)&lt;[ListProfilesError](src/AdobeCampaign/Errors/ListProfilesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Profile&gt; UpdateProfile(UpdateProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Partially updates a recipient profile with the provided attributes.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Profiles.UpdateProfile(new UpdateProfileRequest
    {
        Pkey = "some example string",
        XApiKey = "some example string",
        Body = new ProfileUpdate(),
    });
    // TODO: Handle 'response' of type Profile
}
catch (ApiException<UpdateProfileError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateProfileRequest](src/AdobeCampaign/Requests/Profiles/UpdateProfileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Profile](src/AdobeCampaign/Models/Profile.cs)</code>

**OnError**: <code>[ApiException](src/AdobeCampaign/Core/Exceptions/ApiException.cs)&lt;[UpdateProfileError](src/AdobeCampaign/Errors/UpdateProfileError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## QueryDefinitionApi

> Source: [QueryDefinitionApi](src/AdobeCampaign/Api/QueryDefinitionApi.cs)

<details>
<summary><code>Task ExecuteQuery(ExecuteQueryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Executes a query against a Campaign schema using the xtk:queryDef interface. Supports operations: get (single record, error if missing), getIfExists (single record, null if missing), select (multiple records with pagination), and count (record count). Uses XPath expressions for field selection and WHERE conditions. SOAP Action: xtk:queryDef#ExecuteQuery

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.QueryDefinitionApi.ExecuteQuery(new ExecuteQueryRequest
    {
        SoapAction = SoapActionAdobeCampaignClassicQueryDefinitionApi.XtkQueryDefExecuteQuery,
    });
}
catch (ApiException<ExecuteQueryError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ExecuteQueryRequest](src/AdobeCampaign/Requests/QueryDefinitionApi/ExecuteQueryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AdobeCampaign/Core/Exceptions/ApiException.cs)&lt;[ExecuteQueryError](src/AdobeCampaign/Errors/ExecuteQueryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## RealTimeEvents

> Source: [RealTimeEvents](src/AdobeCampaign/Api/RealTimeEvents.cs)

<details>
<summary><code>Task PushEvent(PushEventOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Pushes a single real-time event to the Message Center execution instance for transactional message processing. The event must include the event type and recipient context data. Supports email, SMS, and push notification channels. SOAP Action: nms:rtEvent#PushEvent

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.RealTimeEvents.PushEvent(new PushEventOperationRequest
    {
        SoapAction = SoapActionAdobeCampaignClassicRealTimeEventsApi.NmsRtEventPushEvent,
    });
}
catch (ApiException<PushEventError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PushEventOperationRequest](src/AdobeCampaign/Requests/RealTimeEvents/PushEventOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AdobeCampaign/Core/Exceptions/ApiException.cs)&lt;[PushEventError](src/AdobeCampaign/Errors/PushEventError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PushEvents(PushEventsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Pushes a batch of real-time events to the Message Center execution instance for transactional message processing. More efficient than individual PushEvent calls when sending multiple events. SOAP Action: nms:batchEvent#PushEvents

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.RealTimeEvents.PushEvents(new PushEventsOperationRequest
    {
        SoapAction = SoapActionPushEvents.NmsBatchEventPushEvents,
    });
}
catch (ApiException<PushEventsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PushEventsOperationRequest](src/AdobeCampaign/Requests/RealTimeEvents/PushEventsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AdobeCampaign/Core/Exceptions/ApiException.cs)&lt;[PushEventsError](src/AdobeCampaign/Errors/PushEventsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## SessionManagement

> Source: [SessionManagement](src/AdobeCampaign/Api/SessionManagement.cs)

<details>
<summary><code>Task SessionLogon(SessionLogonOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Authenticates with username and password credentials and returns session and security tokens. These tokens must be passed as cookie (__sessiontoken) and header (X-Security-Token) on all subsequent requests. SOAP Action: xtk:session#Logon

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.SessionManagement.SessionLogon(new SessionLogonOperationRequest
    {
        SoapAction = SoapActionAdobeCampaignClassicSessionManagementApi.XtkSessionLogon,
    });
}
catch (ApiException<SessionLogonError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SessionLogonOperationRequest](src/AdobeCampaign/Requests/SessionManagement/SessionLogonOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AdobeCampaign/Core/Exceptions/ApiException.cs)&lt;[SessionLogonError](src/AdobeCampaign/Errors/SessionLogonError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task SessionLogout(SessionLogoutRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Invalidates the current session and security tokens. SOAP Action: xtk:session#Logout

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.SessionManagement.SessionLogout(new SessionLogoutRequest
    {
        SoapAction = SoapActionSessionLogout.XtkSessionLogout,
    });
}
catch (ApiException<SessionLogoutError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SessionLogoutRequest](src/AdobeCampaign/Requests/SessionManagement/SessionLogoutRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AdobeCampaign/Core/Exceptions/ApiException.cs)&lt;[SessionLogoutError](src/AdobeCampaign/Errors/SessionLogoutError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Subscription

> Source: [Subscription](src/AdobeCampaign/Api/Subscription.cs)

<details>
<summary><code>Task Subscribe(SubscribeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Subscribes a recipient to an information service. Requires the service name and a recipient DOM element. SOAP Action: nms:subscription#Subscribe

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Subscription.Subscribe(new SubscribeRequest
    {
        SoapAction = SoapActionAdobeCampaignClassicSubscriptionApi.NmsSubscriptionSubscribe,
    });
}
catch (ApiException<SubscribeError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SubscribeRequest](src/AdobeCampaign/Requests/Subscription/SubscribeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AdobeCampaign/Core/Exceptions/ApiException.cs)&lt;[SubscribeError](src/AdobeCampaign/Errors/SubscribeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task Unsubscribe(UnsubscribeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Unsubscribes a recipient from an information service. SOAP Action: nms:subscription#Unsubscribe

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Subscription.Unsubscribe(new UnsubscribeRequest
    {
        SoapAction = SoapActionUnsubscribe.NmsSubscriptionUnsubscribe,
    });
}
catch (ApiException<UnsubscribeError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UnsubscribeRequest](src/AdobeCampaign/Requests/Subscription/UnsubscribeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AdobeCampaign/Core/Exceptions/ApiException.cs)&lt;[UnsubscribeError](src/AdobeCampaign/Errors/UnsubscribeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## SubscriptionsApi

> Source: [SubscriptionsApi](src/AdobeCampaign/Api/SubscriptionsApi.cs)

<details>
<summary><code>Task SubscribeProfile(SubscribeProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Subscribes a profile to a subscription service by providing the service PKEY in the request body.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.SubscriptionsApi.SubscribeProfile(new SubscribeProfileRequest
    {
        Pkey = "some example string",
        XApiKey = "some example string",
        Body = new SubscriptionRequestAdobeCampaignStandardSubscriptionsApi
        {
            Service = new ServiceAdobeCampaignStandardSubscriptionsApi(),
        },
    });
}
catch (ApiException<SubscribeProfileError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SubscribeProfileRequest](src/AdobeCampaign/Requests/SubscriptionsApi/SubscribeProfileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AdobeCampaign/Core/Exceptions/ApiException.cs)&lt;[SubscribeProfileError](src/AdobeCampaign/Errors/SubscribeProfileError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UnsubscribeProfile(UnsubscribeProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes a profile subscription from a service.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.SubscriptionsApi.UnsubscribeProfile(new UnsubscribeProfileRequest
    {
        ServicePkey = "example_value",
        ProfilePkey = "example_value",
        XApiKey = "some example string",
    });
}
catch (ApiException<UnsubscribeProfileError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UnsubscribeProfileRequest](src/AdobeCampaign/Requests/SubscriptionsApi/UnsubscribeProfileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AdobeCampaign/Core/Exceptions/ApiException.cs)&lt;[UnsubscribeProfileError](src/AdobeCampaign/Errors/UnsubscribeProfileError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## TransactionalMessages

> Source: [TransactionalMessages](src/AdobeCampaign/Api/TransactionalMessages.cs)

<details>
<summary><code>Task&lt;TransactionalEventStatus&gt; GetTransactionalEventStatus(GetTransactionalEventStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the current processing status of a previously triggered transactional event. Statuses include pending, processing, processed, deliveryFailed, routingFailed, targetingFailed, tooOld, and ignored.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.TransactionalMessages.GetTransactionalEventStatus(new GetTransactionalEventStatusRequest
    {
        TransactionalApi = "example_value",
        EventId = "CAM123456",
        XApiKey = "some example string",
    });
    // TODO: Handle 'response' of type TransactionalEventStatus
}
catch (ApiException<GetTransactionalEventStatusError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetTransactionalEventStatusRequest](src/AdobeCampaign/Requests/TransactionalMessages/GetTransactionalEventStatusRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[TransactionalEventStatus](src/AdobeCampaign/Models/TransactionalEventStatus.cs)</code>

**OnError**: <code>[ApiException](src/AdobeCampaign/Core/Exceptions/ApiException.cs)&lt;[GetTransactionalEventStatusError](src/AdobeCampaign/Errors/GetTransactionalEventStatusError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;TransactionalEventResponse&gt; TriggerTransactionalEvent(TriggerTransactionalEventRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Sends a transactional event to trigger a personalized message. The transactionalAPI path segment corresponds to the event configuration name. Events are processed asynchronously and support email, SMS, and push notification channels.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.TransactionalMessages.TriggerTransactionalEvent(new TriggerTransactionalEventRequest
    {
        TransactionalApi = "example_value",
        EventId = "CAM123456",
        XApiKey = "some example string",
        Body = new TransactionalEvent(),
    });
    // TODO: Handle 'response' of type TransactionalEventResponse
}
catch (ApiException<TriggerTransactionalEventError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TriggerTransactionalEventRequest](src/AdobeCampaign/Requests/TransactionalMessages/TriggerTransactionalEventRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[TransactionalEventResponse](src/AdobeCampaign/Models/TransactionalEventResponse.cs)</code>

**OnError**: <code>[ApiException](src/AdobeCampaign/Core/Exceptions/ApiException.cs)&lt;[TriggerTransactionalEventError](src/AdobeCampaign/Errors/TriggerTransactionalEventError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Workflow

> Source: [Workflow](src/AdobeCampaign/Api/Workflow.cs)

<details>
<summary><code>Task WorkflowPostEvent(WorkflowPostEventOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Sends an asynchronous signal event to a workflow, triggering a transition from an external signal activity. Can include parameters passed as XML variables. SOAP Action: xtk:workflow#PostEvent

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Workflow.WorkflowPostEvent(new WorkflowPostEventOperationRequest
    {
        SoapAction = SoapActionWorkflowPostEvent.XtkWorkflowPostEvent,
    });
}
catch (ApiException<WorkflowPostEventError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[WorkflowPostEventOperationRequest](src/AdobeCampaign/Requests/Workflow/WorkflowPostEventOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AdobeCampaign/Core/Exceptions/ApiException.cs)&lt;[WorkflowPostEventError](src/AdobeCampaign/Errors/WorkflowPostEventError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task WorkflowStart(WorkflowStartRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts a workflow by its internal ID. The workflow must be in a stopped state. SOAP Action: xtk:workflow#Start

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Workflow.WorkflowStart(new WorkflowStartRequest
    {
        SoapAction = SoapActionAdobeCampaignClassicWorkflowApi.XtkWorkflowStart,
    });
}
catch (ApiException<WorkflowStartError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[WorkflowStartRequest](src/AdobeCampaign/Requests/Workflow/WorkflowStartRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AdobeCampaign/Core/Exceptions/ApiException.cs)&lt;[WorkflowStartError](src/AdobeCampaign/Errors/WorkflowStartError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task WorkflowStop(WorkflowStopRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Stops a running workflow by its internal ID. SOAP Action: xtk:workflow#Stop

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Workflow.WorkflowStop(new WorkflowStopRequest { SoapAction = SoapActionWorkflowStop.XtkWorkflowStop });
}
catch (ApiException<WorkflowStopError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[WorkflowStopRequest](src/AdobeCampaign/Requests/Workflow/WorkflowStopRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AdobeCampaign/Core/Exceptions/ApiException.cs)&lt;[WorkflowStopError](src/AdobeCampaign/Errors/WorkflowStopError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Workflows

> Source: [Workflows](src/AdobeCampaign/Api/Workflows.cs)

<details>
<summary><code>Task ControlWorkflow(ControlWorkflowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Sends a control command to a workflow. Supported commands are start, pause, resume, and stop. Commands are executed asynchronously.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Workflows.ControlWorkflow(new ControlWorkflowRequest
    {
        WorkflowId = "CAM123456",
        XApiKey = "some example string",
        Body = new WorkflowCommand { Method = Method.Start },
    });
}
catch (ApiException<ControlWorkflowError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ControlWorkflowRequest](src/AdobeCampaign/Requests/Workflows/ControlWorkflowRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AdobeCampaign/Core/Exceptions/ApiException.cs)&lt;[ControlWorkflowError](src/AdobeCampaign/Errors/ControlWorkflowError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

