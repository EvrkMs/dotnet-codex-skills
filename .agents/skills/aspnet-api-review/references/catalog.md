# Типы и методы Microsoft.AspNetCore.App в .NET 10

[Как выбрать API](features.md)

В наборе 211 пространств имён. Имена публичных методов приведены один раз для всех перегрузок. Пустая ячейка означает отсутствие собственных публичных методов категории Ordinary. Свойства, конструкторы, операторы, члены базовых типов и методы расширения ищи отдельно. Наличие типа не означает рекомендацию к применению.

## Microsoft.AspNetCore

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `WebHost` | CreateDefaultBuilder, Start, StartWith |

## Microsoft.AspNetCore.Antiforgery

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.antiforgery?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `AntiforgeryOptions` |  |
| `AntiforgeryTokenSet` |  |
| `AntiforgeryValidationException` |  |
| `IAntiforgeryAdditionalDataProvider` | GetAdditionalData, ValidateAdditionalData |
| `IAntiforgeryMetadata` |  |
| `IAntiforgeryValidationFeature` |  |
| `IAntiforgery` | GetAndStoreTokens, GetTokens, IsRequestValidAsync, SetCookieTokenAndHeader, ValidateRequestAsync |
| `RequireAntiforgeryTokenAttribute` |  |

## Microsoft.AspNetCore.Authentication

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.authentication?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `AccessDeniedContext` |  |
| `AuthenticateResult` | Clone, Fail, NoResult, Success |
| `AuthenticationBuilder` | AddPolicyScheme, AddRemoteScheme, AddScheme |
| `AuthenticationConfigurationProviderExtensions` | GetSchemeConfiguration |
| `AuthenticationFailureException` |  |
| `AuthenticationFeature` |  |
| `AuthenticationHandler<TOptions>` | AuthenticateAsync, ChallengeAsync, ForbidAsync, InitializeAsync |
| `AuthenticationHandlerProvider` | GetHandlerAsync |
| `AuthenticationHttpContextExtensions` | AuthenticateAsync, ChallengeAsync, ForbidAsync, GetTokenAsync, SignInAsync, SignOutAsync |
| `AuthenticationMiddleware` | Invoke |
| `AuthenticationOptions` | AddScheme |
| `AuthenticationProperties` | Clone, GetParameter, GetString, SetParameter, SetString |
| `AuthenticationSchemeBuilder` | Build |
| `AuthenticationSchemeOptions` | Validate |
| `AuthenticationSchemeProvider` | AddScheme, GetAllSchemesAsync, GetDefaultAuthenticateSchemeAsync, GetDefaultChallengeSchemeAsync, GetDefaultForbidSchemeAsync, GetDefaultSignInSchemeAsync, GetDefaultSignOutSchemeAsync, GetRequestHandlerSchemesAsync, GetSchemeAsync, RemoveScheme, TryAddScheme |
| `AuthenticationScheme` |  |
| `AuthenticationService` | AuthenticateAsync, ChallengeAsync, ForbidAsync, SignInAsync, SignOutAsync |
| `AuthenticationTicket` | Clone |
| `AuthenticationTokenExtensions` | GetTokenAsync, GetTokenValue, GetTokens, StoreTokens, UpdateTokenValue |
| `AuthenticationToken` |  |
| `Base64UrlTextEncoder` | Decode, Encode |
| `BaseContext<TOptions>` |  |
| `ClaimActionCollectionMapExtensions` | DeleteClaim, DeleteClaims, MapAll, MapAllExcept, MapCustomJson, MapJsonKey, MapJsonSubKey |
| `HandleRequestContext<TOptions>` | HandleResponse, SkipHandler |
| `HandleRequestResult` | Fail, Handle, NoResult, SkipHandler, Success |
| `IAuthenticateResultFeature` |  |
| `IAuthenticationConfigurationProvider` |  |
| `IAuthenticationFeature` |  |
| `IAuthenticationHandlerProvider` | GetHandlerAsync |
| `IAuthenticationHandler` | AuthenticateAsync, ChallengeAsync, ForbidAsync, InitializeAsync |
| `IAuthenticationRequestHandler` | HandleRequestAsync |
| `IAuthenticationSchemeProvider` | AddScheme, GetAllSchemesAsync, GetDefaultAuthenticateSchemeAsync, GetDefaultChallengeSchemeAsync, GetDefaultForbidSchemeAsync, GetDefaultSignInSchemeAsync, GetDefaultSignOutSchemeAsync, GetRequestHandlerSchemesAsync, GetSchemeAsync, RemoveScheme, TryAddScheme |
| `IAuthenticationService` | AuthenticateAsync, ChallengeAsync, ForbidAsync, SignInAsync, SignOutAsync |
| `IAuthenticationSignInHandler` | SignInAsync |
| `IAuthenticationSignOutHandler` | SignOutAsync |
| `IClaimsTransformation` | TransformAsync |
| `IDataSerializer<TModel>` | Deserialize, Serialize |
| `ISecureDataFormat<TData>` | Protect, Unprotect |
| `ISystemClock` |  |
| `JsonDocumentAuthExtensions` | GetString |
| `NoopClaimsTransformation` | TransformAsync |
| `PolicySchemeHandler` |  |
| `PolicySchemeOptions` |  |
| `PrincipalContext<TOptions>` |  |
| `PropertiesContext<TOptions>` |  |
| `PropertiesDataFormat` |  |
| `PropertiesSerializer` | Deserialize, Read, Serialize, Write |
| `RedirectContext<TOptions>` |  |
| `RemoteAuthenticationContext<TOptions>` | Fail, Success |
| `RemoteAuthenticationEvents` | AccessDenied, RemoteFailure, TicketReceived |
| `RemoteAuthenticationHandler<TOptions>` | HandleRequestAsync, ShouldHandleRequestAsync |
| `RemoteAuthenticationOptions` | Validate |
| `RemoteFailureContext` |  |
| `RequestPathBaseCookieBuilder` | Build |
| `ResultContext<TOptions>` | Fail, NoResult, Success |
| `SecureDataFormat<TData>` | Protect, Unprotect |
| `SignInAuthenticationHandler<TOptions>` | SignInAsync |
| `SignOutAuthenticationHandler<TOptions>` | SignOutAsync |
| `SystemClock` |  |
| `TicketDataFormat` |  |
| `TicketReceivedContext` |  |
| `TicketSerializer` | Deserialize, Read, Serialize, Write |

## Microsoft.AspNetCore.Authentication.BearerToken

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.authentication.bearertoken?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `AccessTokenResponse` |  |
| `BearerTokenDefaults` |  |
| `BearerTokenEvents` | MessageReceivedAsync |
| `BearerTokenOptions` |  |
| `MessageReceivedContext` |  |

## Microsoft.AspNetCore.Authentication.Cookies

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.authentication.cookies?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `ChunkingCookieManager` | AppendResponseCookie, DeleteCookie, GetRequestCookie |
| `CookieAuthenticationDefaults` |  |
| `CookieAuthenticationEvents` | CheckSlidingExpiration, RedirectToAccessDenied, RedirectToLogin, RedirectToLogout, RedirectToReturnUrl, SignedIn, SigningIn, SigningOut, ValidatePrincipal |
| `CookieAuthenticationHandler` |  |
| `CookieAuthenticationOptions` |  |
| `CookieSignedInContext` |  |
| `CookieSigningInContext` |  |
| `CookieSigningOutContext` |  |
| `CookieSlidingExpirationContext` |  |
| `CookieValidatePrincipalContext` | RejectPrincipal, ReplacePrincipal |
| `ICookieManager` | AppendResponseCookie, DeleteCookie, GetRequestCookie |
| `ITicketStore` | RemoveAsync, RenewAsync, RetrieveAsync, StoreAsync |
| `PostConfigureCookieAuthenticationOptions` | PostConfigure |

## Microsoft.AspNetCore.Authentication.OAuth

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.authentication.oauth?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `OAuthChallengeProperties` | SetScope |
| `OAuthCodeExchangeContext` |  |
| `OAuthConstants` |  |
| `OAuthCreatingTicketContext` | RunClaimActions |
| `OAuthDefaults` |  |
| `OAuthEvents` | CreatingTicket, RedirectToAuthorizationEndpoint |
| `OAuthHandler<TOptions>` |  |
| `OAuthOptions` | Validate |
| `OAuthTokenResponse` | Dispose, Failed, Success |

## Microsoft.AspNetCore.Authentication.OAuth.Claims

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.authentication.oauth.claims?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `ClaimActionCollection` | Add, Clear, GetEnumerator, Remove |
| `ClaimAction` | Run |
| `CustomJsonClaimAction` | Run |
| `DeleteClaimAction` | Run |
| `JsonKeyClaimAction` | Run |
| `JsonSubKeyClaimAction` | Run |
| `MapAllClaimsAction` | Run |

## Microsoft.AspNetCore.Authorization

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.authorization?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `AllowAnonymousAttribute` | ToString |
| `AuthorizationBuilder` | AddDefaultPolicy, AddFallbackPolicy, AddPolicy, SetDefaultPolicy, SetFallbackPolicy, SetInvokeHandlersAfterFailure |
| `AuthorizationFailureReason` |  |
| `AuthorizationFailure` | ExplicitFail, Failed |
| `AuthorizationHandler<TRequirement, TResource>` | HandleAsync |
| `AuthorizationHandler<TRequirement>` | HandleAsync |
| `AuthorizationHandlerContext` | Fail, Succeed |
| `AuthorizationMiddleware` | Invoke |
| `AuthorizationOptions` | AddPolicy, GetPolicy |
| `AuthorizationPolicyBuilder` | AddAuthenticationSchemes, AddRequirements, Build, Combine, RequireAssertion, RequireAuthenticatedUser, RequireClaim, RequireRole, RequireUserName |
| `AuthorizationPolicy` | Combine, CombineAsync |
| `AuthorizationResult` | Failed, Success |
| `AuthorizationServiceExtensions` | AuthorizeAsync |
| `AuthorizeAttribute` | ToString |
| `DefaultAuthorizationEvaluator` | Evaluate |
| `DefaultAuthorizationHandlerContextFactory` | CreateContext |
| `DefaultAuthorizationHandlerProvider` | GetHandlersAsync |
| `DefaultAuthorizationPolicyProvider` | GetDefaultPolicyAsync, GetFallbackPolicyAsync, GetPolicyAsync |
| `DefaultAuthorizationService` | AuthorizeAsync |
| `IAllowAnonymous` |  |
| `IAuthorizationEvaluator` | Evaluate |
| `IAuthorizationHandlerContextFactory` | CreateContext |
| `IAuthorizationHandlerProvider` | GetHandlersAsync |
| `IAuthorizationHandler` | HandleAsync |
| `IAuthorizationMiddlewareResultHandler` | HandleAsync |
| `IAuthorizationPolicyProvider` | GetDefaultPolicyAsync, GetFallbackPolicyAsync, GetPolicyAsync |
| `IAuthorizationRequirementData` | GetRequirements |
| `IAuthorizationRequirement` |  |
| `IAuthorizationService` | AuthorizeAsync |
| `IAuthorizeData` |  |

## Microsoft.AspNetCore.Authorization.Infrastructure

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.authorization.infrastructure?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `AssertionRequirement` | HandleAsync, ToString |
| `ClaimsAuthorizationRequirement` | ToString |
| `DenyAnonymousAuthorizationRequirement` | ToString |
| `NameAuthorizationRequirement` | ToString |
| `OperationAuthorizationRequirement` | ToString |
| `PassThroughAuthorizationHandler` | HandleAsync |
| `RolesAuthorizationRequirement` | ToString |

## Microsoft.AspNetCore.Authorization.Policy

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.authorization.policy?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `AuthorizationMiddlewareResultHandler` | HandleAsync |
| `IPolicyEvaluator` | AuthenticateAsync, AuthorizeAsync |
| `PolicyAuthorizationResult` | Challenge, Forbid, Success |
| `PolicyEvaluator` | AuthenticateAsync, AuthorizeAsync |

## Microsoft.AspNetCore.Builder

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.builder?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `AntiforgeryApplicationBuilderExtensions` | UseAntiforgery |
| `ApplicationBuilderExtensions` | UseRequestLocalization |
| `ApplicationBuilder` | Build, New, Use |
| `AuthAppBuilderExtensions` | UseAuthentication |
| `AuthorizationAppBuilderExtensions` | UseAuthorization |
| `AuthorizationEndpointConventionBuilderExtensions` | AllowAnonymous, RequireAuthorization |
| `CertificateForwardingBuilderExtensions` | UseCertificateForwarding |
| `ComponentEndpointConventionBuilder` | Add, Finally |
| `ComponentEndpointRouteBuilderExtensions` | MapBlazorHub |
| `ConfigureHostBuilder` | ConfigureAppConfiguration, ConfigureContainer, ConfigureHostConfiguration, ConfigureServices, UseServiceProviderFactory |
| `ConfigureWebHostBuilder` | ConfigureAppConfiguration, ConfigureServices, GetSetting, UseSetting |
| `ConnectionEndpointRouteBuilderExtensions` | MapConnectionHandler, MapConnections |
| `ConnectionEndpointRouteBuilder` | Add, Finally |
| `ControllerActionEndpointConventionBuilderResourceCollectionExtensions` | WithStaticAssets |
| `ControllerActionEndpointConventionBuilder` | Add, Finally |
| `ControllerEndpointRouteBuilderExtensions` | MapAreaControllerRoute, MapControllerRoute, MapControllers, MapDefaultControllerRoute, MapDynamicControllerRoute, MapFallbackToAreaController, MapFallbackToController |
| `CookiePolicyAppBuilderExtensions` | UseCookiePolicy |
| `CookiePolicyOptions` |  |
| `CookieRedirectEndpointConventionBuilderExtensions` | AllowCookieRedirect, DisableCookieRedirect |
| `CorsEndpointConventionBuilderExtensions` | RequireCors |
| `CorsMiddlewareExtensions` | UseCors |
| `DefaultFilesExtensions` | UseDefaultFiles |
| `DefaultFilesOptions` |  |
| `DeveloperExceptionPageExtensions` | UseDeveloperExceptionPage |
| `DeveloperExceptionPageOptions` |  |
| `DirectoryBrowserExtensions` | UseDirectoryBrowser |
| `DirectoryBrowserOptions` |  |
| `EndpointBuilder` | Build |
| `EndpointRouteBuilderExtensions` | Map, MapDelete, MapFallback, MapGet, MapGroup, MapMethods, MapPatch, MapPost, MapPut |
| `EndpointRoutingApplicationBuilderExtensions` | UseEndpoints, UseRouting |
| `ExceptionHandlerExtensions` | UseExceptionHandler |
| `ExceptionHandlerOptions` |  |
| `FallbackEndpointRouteBuilderExtensions` | MapFallback |
| `FileServerExtensions` | UseFileServer |
| `FileServerOptions` |  |
| `ForwardedHeadersExtensions` | UseForwardedHeaders |
| `ForwardedHeadersOptions` |  |
| `HealthCheckApplicationBuilderExtensions` | UseHealthChecks |
| `HealthCheckEndpointRouteBuilderExtensions` | MapHealthChecks |
| `HostFilteringBuilderExtensions` | UseHostFiltering |
| `HostFilteringServicesExtensions` | AddHostFiltering |
| `HstsBuilderExtensions` | UseHsts |
| `HstsServicesExtensions` | AddHsts |
| `HttpLoggingBuilderExtensions` | UseHttpLogging, UseW3CLogging |
| `HttpLoggingEndpointConventionBuilderExtensions` | WithHttpLogging |
| `HttpMethodOverrideExtensions` | UseHttpMethodOverride |
| `HttpMethodOverrideOptions` |  |
| `HttpMetricsEndpointConventionBuilderExtensions` | DisableHttpMetrics |
| `HttpsPolicyBuilderExtensions` | UseHttpsRedirection |
| `HttpsRedirectionServicesExtensions` | AddHttpsRedirection |
| `HubEndpointConventionBuilder` | Add, Finally |
| `HubEndpointRouteBuilderExtensions` | MapHub |
| `IApplicationBuilder` | Build, New, Use |
| `IEndpointConventionBuilder` | Add, Finally |
| `IHubEndpointConventionBuilder` |  |
| `IISOptions` |  |
| `IISServerOptions` |  |
| `MapExtensions` | Map |
| `MapRouteRouteBuilderExtensions` | MapRoute |
| `MapWhenExtensions` | MapWhen |
| `MvcApplicationBuilderExtensions` | UseMvc, UseMvcWithDefaultRoute |
| `MvcAreaRouteBuilderExtensions` | MapAreaRoute |
| `OutputCacheApplicationBuilderExtensions` | UseOutputCache |
| `PageActionEndpointConventionBuilderResourceCollectionExtensions` | WithStaticAssets |
| `PageActionEndpointConventionBuilder` | Add, Finally |
| `RateLimiterApplicationBuilderExtensions` | UseRateLimiter |
| `RateLimiterEndpointConventionBuilderExtensions` | DisableRateLimiting, RequireRateLimiting |
| `RateLimiterServiceCollectionExtensions` | AddRateLimiter |
| `RazorComponentsEndpointConventionBuilderExtensions` | AddAdditionalAssemblies, WithStaticAssets |
| `RazorComponentsEndpointConventionBuilder` | Add, Finally |
| `RazorComponentsEndpointRouteBuilderExtensions` | MapRazorComponents |
| `RazorPagesEndpointRouteBuilderExtensions` | MapDynamicPageRoute, MapFallbackToAreaPage, MapFallbackToPage, MapRazorPages |
| `RequestDecompressionBuilderExtensions` | UseRequestDecompression |
| `RequestLocalizationOptionsExtensions` | AddInitialRequestCultureProvider |
| `RequestLocalizationOptions` | AddSupportedCultures, AddSupportedUICultures, SetDefaultCulture |
| `RequestTimeoutsIApplicationBuilderExtensions` | UseRequestTimeouts |
| `RequestTimeoutsIEndpointConventionBuilderExtensions` | DisableRequestTimeout, WithRequestTimeout |
| `ResponseCachingExtensions` | UseResponseCaching |
| `ResponseCompressionBuilderExtensions` | UseResponseCompression |
| `ResponseCompressionServicesExtensions` | AddResponseCompression |
| `RewriteBuilderExtensions` | UseRewriter |
| `RouteHandlerBuilder` | Add, Finally |
| `RouteShortCircuitEndpointConventionBuilderExtensions` | ShortCircuit |
| `RouterMiddleware` | Invoke |
| `RoutingBuilderExtensions` | UseRouter |
| `RoutingEndpointConventionBuilderExtensions` | DisableAntiforgery, RequireHost, WithDisplayName, WithFormMappingOptions, WithFormOptions, WithGroupName, WithMetadata, WithName, WithOrder |
| `RunExtensions` | Run |
| `ServerRazorComponentsEndpointConventionBuilderExtensions` | AddInteractiveServerRenderMode |
| `SessionMiddlewareExtensions` | UseSession |
| `SessionOptions` |  |
| `StaticAssetsEndpointRouteBuilderExtensions` | MapStaticAssets |
| `StaticFileExtensions` | UseStaticFiles |
| `StaticFileOptions` |  |
| `StaticFilesEndpointRouteBuilderExtensions` | MapFallbackToFile |
| `StatusCodePagesExtensions` | UseStatusCodePages, UseStatusCodePagesWithReExecute, UseStatusCodePagesWithRedirects |
| `StatusCodePagesOptions` |  |
| `UseExtensions` | Use |
| `UseMiddlewareExtensions` | UseMiddleware |
| `UsePathBaseExtensions` | UsePathBase |
| `UseWhenExtensions` | UseWhen |
| `ValidationEndpointConventionBuilderExtensions` | DisableValidation |
| `WebApplicationBuilder` | Build |
| `WebApplicationOptions` |  |
| `WebApplication` | Create, CreateBuilder, CreateEmptyBuilder, CreateSlimBuilder, DisposeAsync, Run, RunAsync, StartAsync, StopAsync, Use |
| `WebSocketMiddlewareExtensions` | UseWebSockets |
| `WebSocketOptions` |  |
| `WelcomePageExtensions` | UseWelcomePage |
| `WelcomePageOptions` |  |

## Microsoft.AspNetCore.Builder.Extensions

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.builder.extensions?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `MapMiddleware` | Invoke |
| `MapOptions` |  |
| `MapWhenMiddleware` | Invoke |
| `MapWhenOptions` |  |
| `UsePathBaseMiddleware` | Invoke |

## Microsoft.AspNetCore.Components

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `BindConverter` | FormatValue, TryConvertTo, TryConvertToBool, TryConvertToDateOnly, TryConvertToDateTime, TryConvertToDateTimeOffset, TryConvertToDecimal, TryConvertToDouble, TryConvertToFloat, TryConvertToInt, TryConvertToLong, TryConvertToNullableBool, TryConvertToNullableDateOnly, TryConvertToNullableDateTime, TryConvertToNullableDateTimeOffset, TryConvertToNullableDecimal, TryConvertToNullableDouble, TryConvertToNullableFloat, TryConvertToNullableInt, TryConvertToNullableLong, TryConvertToNullableShort, TryConvertToNullableTimeOnly, TryConvertToShort, TryConvertToString, TryConvertToTimeOnly |
| `BindElementAttribute` |  |
| `BindInputElementAttribute` |  |
| `CascadingParameterAttributeBase` |  |
| `CascadingParameterAttribute` |  |
| `CascadingParameterInfo` |  |
| `CascadingTypeParameterAttribute` |  |
| `CascadingValue<TValue>` | Attach, SetParametersAsync |
| `CascadingValueSource<TValue>` | NotifyChangedAsync |
| `ChangeEventArgs` |  |
| `ComponentBase` | SetParametersAsync |
| `Dispatcher` | AssertAccess, CheckAccess, CreateDefault, InvokeAsync |
| `DynamicComponent` | Attach, SetParametersAsync |
| `EditorRequiredAttribute` |  |
| `ElementReferenceContext` |  |
| `ElementReferenceExtensions` | FocusAsync |
| `ElementReference` |  |
| `ErrorBoundaryBase` | Recover |
| `EventCallback<TValue>` | Equals, GetHashCode, InvokeAsync |
| `EventCallbackFactoryBinderExtensions` | CreateBinder |
| `EventCallbackFactoryEventArgsExtensions` | Create |
| `EventCallbackFactory` | Create, CreateInferred |
| `EventCallbackWorkItem` | InvokeAsync |
| `EventCallback` | Equals, GetHashCode, InvokeAsync |
| `EventHandlerAttribute` |  |
| `ExcludeFromInteractiveRoutingAttribute` |  |
| `IComponentActivator` | CreateInstance |
| `IComponentRenderMode` |  |
| `IComponent` | Attach, SetParametersAsync |
| `IHandleAfterRender` | OnAfterRenderAsync |
| `IHandleEvent` | HandleEventAsync |
| `IPersistentComponentStateStore` | GetPersistedStateAsync, PersistStateAsync, SupportsRenderMode |
| `ImportMapDefinition` | Combine, FromResourceCollection, ToString |
| `ImportMap` |  |
| `InjectAttribute` |  |
| `LayoutAttribute` |  |
| `LayoutComponentBase` | SetParametersAsync |
| `LayoutView` | Attach, SetParametersAsync |
| `LocationChangeException` |  |
| `MarkupString` | ToString |
| `NavigationException` |  |
| `NavigationManagerExtensions` | GetUriWithQueryParameter, GetUriWithQueryParameters |
| `NavigationManager` | NavigateTo, NotFound, Refresh, RegisterLocationChangingHandler, ToAbsoluteUri, ToBaseRelativePath |
| `NavigationOptions` |  |
| `OwningComponentBase<TService>` |  |
| `OwningComponentBase` |  |
| `ParameterAttribute` |  |
| `ParameterValue` |  |
| `ParameterView.Enumerator` | MoveNext |
| `ParameterView` | FromDictionary, GetEnumerator, GetValueOrDefault, SetParameterProperties, ToDictionary, TryGetValue |
| `PersistedStateSerializationMode` |  |
| `PersistentComponentStateSerializer<T>` | Persist, Restore |
| `PersistentComponentState` | PersistAsJson, RegisterOnPersisting, RegisterOnRestoring, TryTakeFromJson |
| `PersistentStateAttribute` |  |
| `PersistingComponentStateSubscription` | Dispose |
| `RenderFragment<TValue>` | BeginInvoke, EndInvoke |
| `RenderFragment` | BeginInvoke, EndInvoke |
| `RenderHandle` | DispatchExceptionAsync, Render |
| `RenderModeAttribute` |  |
| `RendererInfo` |  |
| `ResourceAssetCollection` | IsContentSpecificUrl |
| `ResourceAssetProperty` |  |
| `ResourceAsset` |  |
| `ResourcePreloader` |  |
| `RestoreBehavior` |  |
| `RestoreContext` |  |
| `RestoreOptions` |  |
| `RestoringComponentStateSubscription` | Dispose |
| `RouteAttribute` |  |
| `RouteData` |  |
| `RouteView` | Attach, SetParametersAsync |
| `StreamRenderingAttribute` |  |
| `SupplyParameterFromFormAttribute` |  |
| `SupplyParameterFromQueryAttribute` |  |
| `SupplyParameterFromQueryProviderServiceCollectionExtensions` | AddSupplyValueFromQueryProvider |
| `WebElementReferenceContext` |  |

## Microsoft.AspNetCore.Components.Authorization

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.authorization?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `AuthenticationStateChangedHandler` | BeginInvoke, EndInvoke |
| `AuthenticationStateData` |  |
| `AuthenticationStateProvider` | GetAuthenticationStateAsync |
| `AuthenticationState` |  |
| `AuthorizeRouteView` |  |
| `AuthorizeViewCore` |  |
| `AuthorizeView` |  |
| `CascadingAuthenticationState` |  |
| `ClaimData` |  |
| `IHostEnvironmentAuthenticationStateProvider` | SetAuthenticationState |

## Microsoft.AspNetCore.Components.CompilerServices

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.compilerservices?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `RuntimeHelpers` | CreateInferredBindSetter, CreateInferredEventCallback, InvokeAsynchronousDelegate, InvokeSynchronousDelegate, TypeCheck |

## Microsoft.AspNetCore.Components.Endpoints

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.endpoints?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `ComponentTypeMetadata` |  |
| `IComponentPrerenderer` | PrerenderComponentAsync, PrerenderPersistedStateAsync |
| `IRazorComponentEndpointInvoker` | Render |
| `RazorComponentsServiceOptions` |  |
| `RootComponentMetadata` |  |

## Microsoft.AspNetCore.Components.Endpoints.Infrastructure

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.endpoints.infrastructure?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `ComponentEndpointConventionBuilderHelper` | AddRenderMode, GetEndpointRouteBuilder |
| `RenderModeEndpointProvider` | GetEndpointBuilders, Supports |

## Microsoft.AspNetCore.Components.Forms

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.forms?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `AntiforgeryRequestToken` |  |
| `AntiforgeryStateProvider` | GetAntiforgeryToken |
| `AntiforgeryToken` |  |
| `BrowserFileExtensions` | RequestImageFileAsync |
| `DataAnnotationsValidator` |  |
| `EditContextDataAnnotationsExtensions` | AddDataAnnotationsValidation, EnableDataAnnotationsValidation |
| `EditContextFieldClassExtensions` | FieldCssClass, SetFieldCssClassProvider |
| `EditContextProperties` | Remove, TryGetValue |
| `EditContext` | Field, GetValidationMessages, IsModified, IsValid, MarkAsUnmodified, NotifyFieldChanged, NotifyValidationStateChanged, Validate |
| `EditForm` |  |
| `Editor<T>` |  |
| `FieldChangedEventArgs` |  |
| `FieldCssClassProvider` | GetFieldCssClass |
| `FieldIdentifier` | Create, Equals, GetHashCode |
| `FormMappingContext` | GetAllErrors, GetAttemptedValue, GetErrors |
| `FormMappingScope` |  |
| `IBrowserFile` | OpenReadStream |
| `InputBase<TValue>` | SetParametersAsync |
| `InputCheckbox` |  |
| `InputDate<TValue>` |  |
| `InputDateType` |  |
| `InputFileChangeEventArgs` | GetMultipleFiles |
| `InputFile` |  |
| `InputHidden` |  |
| `InputNumber<TValue>` |  |
| `InputRadio<TValue>` |  |
| `InputRadioGroup<TValue>` |  |
| `InputSelect<TValue>` |  |
| `InputTextArea` |  |
| `InputText` |  |
| `RemoteBrowserFileStreamOptions` |  |
| `ValidationMessage<TValue>` |  |
| `ValidationMessageStore` | Add, Clear |
| `ValidationRequestedEventArgs` |  |
| `ValidationStateChangedEventArgs` |  |
| `ValidationSummary` |  |

## Microsoft.AspNetCore.Components.Forms.Mapping

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.forms.mapping?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `FormMappingError` |  |
| `FormValueMappingContext` | SetResult |
| `IFormValueMapper` | CanMap, Map |
| `SupplyParameterFromFormServiceCollectionExtensions` | AddSupplyValueFromFormProvider |

## Microsoft.AspNetCore.Components.HtmlRendering.Infrastructure

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.htmlrendering.infrastructure?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `StaticHtmlRenderer` | BeginRenderingComponent |

## Microsoft.AspNetCore.Components.Infrastructure

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.infrastructure?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `ComponentStatePersistenceManager` | PersistStateAsync, RestoreStateAsync, SetPlatformRenderMode |
| `ComponentsMetricsServiceCollectionExtensions` | AddComponentsMetrics, AddComponentsTracing |
| `PersistentStateProviderServiceCollectionExtensions` | AddSupplyValueFromPersistentComponentStateProvider |
| `RegisterPersistentComponentStateServiceCollectionExtensions` | AddPersistentServiceRegistration |

## Microsoft.AspNetCore.Components.RenderTree

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.rendertree?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `ArrayBuilderSegment<T>` |  |
| `ArrayRange<T>` | Clone |
| `ComponentFrameFlags` |  |
| `EventFieldInfo` |  |
| `NamedEventChangeType` |  |
| `NamedEventChange` |  |
| `RenderBatch` |  |
| `RenderTreeDiff` |  |
| `RenderTreeEditType` |  |
| `RenderTreeEdit` |  |
| `RenderTreeFrameType` |  |
| `RenderTreeFrame` | ToString |
| `Renderer` | DispatchEventAsync, Dispose, DisposeAsync, GetEventArgsType |
| `WebEventDescriptor` |  |
| `WebRenderer` |  |

## Microsoft.AspNetCore.Components.Rendering

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.rendering?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `ComponentState` | DisposeAsync |
| `RenderTreeBuilder` | AddAttribute, AddComponentParameter, AddComponentReferenceCapture, AddComponentRenderMode, AddContent, AddElementReferenceCapture, AddMarkupContent, AddMultipleAttributes, AddNamedEvent, Clear, CloseComponent, CloseElement, CloseRegion, Dispose, GetFrames, OpenComponent, OpenElement, OpenRegion, SetKey, SetUpdatesAttributeName |

## Microsoft.AspNetCore.Components.Routing

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.routing?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `FocusOnNavigate` |  |
| `IHostEnvironmentNavigationManager` | Initialize |
| `INavigationInterception` | EnableNavigationInterceptionAsync |
| `IRoutingStateProvider` |  |
| `IScrollToLocationHash` | RefreshScrollPositionForHash |
| `LocationChangedEventArgs` |  |
| `LocationChangingContext` | PreventNavigation |
| `NavLinkMatch` |  |
| `NavLink` | Dispose |
| `NavigationContext` |  |
| `NavigationLock` |  |
| `NotFoundEventArgs` |  |
| `RazorComponentsEndpointHttpContextExtensions` | AcceptsInteractiveRouting |
| `Router` | Attach, Dispose, SetParametersAsync |

## Microsoft.AspNetCore.Components.Sections

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.sections?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `SectionContent` | Dispose |
| `SectionOutlet` | Dispose |

## Microsoft.AspNetCore.Components.Server

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.server?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `CircuitOptions` |  |
| `CircuitRootComponentOptions` |  |
| `RevalidatingServerAuthenticationStateProvider` |  |
| `ServerAuthenticationStateProvider` | GetAuthenticationStateAsync, SetAuthenticationState |
| `ServerComponentsEndpointOptions` |  |

## Microsoft.AspNetCore.Components.Server.Circuits

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.server.circuits?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `CircuitHandler` | CreateInboundActivityHandler, OnCircuitClosedAsync, OnCircuitOpenedAsync, OnConnectionDownAsync, OnConnectionUpAsync |
| `CircuitInboundActivityContext` |  |
| `Circuit` |  |

## Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.server.protectedbrowserstorage?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `ProtectedBrowserStorageResult<TValue>` |  |
| `ProtectedBrowserStorage` | DeleteAsync, GetAsync, SetAsync |
| `ProtectedLocalStorage` |  |
| `ProtectedSessionStorage` |  |

## Microsoft.AspNetCore.Components.Web

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.web?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `BindAttributes` |  |
| `ClipboardEventArgs` |  |
| `DataTransferItem` |  |
| `DataTransfer` |  |
| `DragEventArgs` |  |
| `ErrorBoundary` |  |
| `ErrorEventArgs` |  |
| `EventHandlers` |  |
| `FocusEventArgs` |  |
| `HeadContent` |  |
| `HeadOutlet` |  |
| `HtmlRenderer` | BeginRenderingComponent, Dispose, DisposeAsync, RenderComponentAsync |
| `IErrorBoundaryLogger` | LogErrorAsync |
| `IJSComponentConfiguration` |  |
| `InteractiveAutoRenderMode` |  |
| `InteractiveServerRenderMode` |  |
| `InteractiveWebAssemblyRenderMode` |  |
| `JSComponentConfigurationExtensions` | RegisterForJavaScript |
| `JSComponentConfigurationStore` |  |
| `KeyboardEventArgs` |  |
| `MouseEventArgs` |  |
| `PageTitle` |  |
| `PointerEventArgs` |  |
| `ProgressEventArgs` |  |
| `RenderMode` |  |
| `TouchEventArgs` |  |
| `TouchPoint` |  |
| `WebEventCallbackFactoryEventArgsExtensions` | Create |
| `WebRenderTreeBuilderExtensions` | AddEventPreventDefaultAttribute, AddEventStopPropagationAttribute |
| `WheelEventArgs` |  |

## Microsoft.AspNetCore.Components.Web.HtmlRendering

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.web.htmlrendering?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `HtmlRootComponent` | ToHtmlString, WriteHtmlTo |

## Microsoft.AspNetCore.Components.Web.Infrastructure

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.web.infrastructure?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `JSComponentInterop` |  |

## Microsoft.AspNetCore.Components.Web.Internal

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.web.internal?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `IInternalWebJSInProcessRuntime` | InvokeJS |

## Microsoft.AspNetCore.Components.Web.Virtualization

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.web.virtualization?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `ItemsProviderDelegate<TItem>` | BeginInvoke, EndInvoke |
| `ItemsProviderRequest` |  |
| `ItemsProviderResult<TItem>` |  |
| `PlaceholderContext` |  |
| `Virtualize<TItem>` | DisposeAsync, RefreshDataAsync |

## Microsoft.AspNetCore.Connections

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.connections?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `AddressInUseException` |  |
| `BaseConnectionContext` | Abort, DisposeAsync |
| `ConnectionAbortedException` |  |
| `ConnectionBuilderExtensions` | Run, Use, UseConnectionHandler |
| `ConnectionBuilder` | Build, Use |
| `ConnectionContext` | Abort |
| `ConnectionDelegate` | BeginInvoke, EndInvoke |
| `ConnectionHandler` | OnConnectedAsync |
| `ConnectionItems` |  |
| `ConnectionResetException` |  |
| `DefaultConnectionContext` | Abort, DisposeAsync |
| `FileHandleEndPoint` |  |
| `FileHandleType` |  |
| `IConnectionBuilder` | Build, Use |
| `IConnectionFactory` | ConnectAsync |
| `IConnectionListenerFactorySelector` | CanBind |
| `IConnectionListenerFactory` | BindAsync |
| `IConnectionListener` | AcceptAsync, UnbindAsync |
| `IMemoryPoolFactory<T>` | Create |
| `IMultiplexedConnectionBuilder` | Build, Use |
| `IMultiplexedConnectionFactory` | ConnectAsync |
| `IMultiplexedConnectionListenerFactory` | BindAsync |
| `IMultiplexedConnectionListener` | AcceptAsync, UnbindAsync |
| `MemoryPoolOptions` |  |
| `MultiplexedConnectionBuilder` | Build, Use |
| `MultiplexedConnectionContext` | AcceptAsync, ConnectAsync |
| `MultiplexedConnectionDelegate` | BeginInvoke, EndInvoke |
| `NamedPipeEndPoint` | Equals, GetHashCode, ToString |
| `TlsConnectionCallbackContext` |  |
| `TlsConnectionCallbackOptions` |  |
| `TransferFormat` |  |
| `UriEndPoint` | ToString |

## Microsoft.AspNetCore.Connections.Abstractions

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.connections.abstractions?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `IStatefulReconnectFeature` | DisableReconnect, OnReconnected |

## Microsoft.AspNetCore.Connections.Features

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.connections.features?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `IConnectionCompleteFeature` | OnCompleted |
| `IConnectionEndPointFeature` |  |
| `IConnectionHeartbeatFeature` | OnHeartbeat |
| `IConnectionIdFeature` |  |
| `IConnectionInherentKeepAliveFeature` |  |
| `IConnectionItemsFeature` |  |
| `IConnectionLifetimeFeature` | Abort |
| `IConnectionLifetimeNotificationFeature` | RequestClose |
| `IConnectionMetricsTagsFeature` |  |
| `IConnectionNamedPipeFeature` |  |
| `IConnectionSocketFeature` |  |
| `IConnectionTransportFeature` |  |
| `IConnectionUserFeature` |  |
| `IMemoryPoolFeature` |  |
| `IPersistentStateFeature` |  |
| `IProtocolErrorCodeFeature` |  |
| `IStreamAbortFeature` | AbortRead, AbortWrite |
| `IStreamClosedFeature` | OnClosed |
| `IStreamDirectionFeature` |  |
| `IStreamIdFeature` |  |
| `ITlsHandshakeFeature` |  |
| `ITransferFormatFeature` |  |

## Microsoft.AspNetCore.CookiePolicy

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.cookiepolicy?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `AppendCookieContext` |  |
| `CookiePolicyMiddleware` | Invoke |
| `DeleteCookieContext` |  |
| `HttpOnlyPolicy` |  |

## Microsoft.AspNetCore.Cors

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.cors?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `CorsPolicyMetadata` |  |
| `DisableCorsAttribute` | ToString |
| `EnableCorsAttribute` | ToString |

## Microsoft.AspNetCore.Cors.Infrastructure

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.cors.infrastructure?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `CorsConstants` |  |
| `CorsMiddleware` | Invoke |
| `CorsOptions` | AddDefaultPolicy, AddPolicy, GetPolicy |
| `CorsPolicyBuilder` | AllowAnyHeader, AllowAnyMethod, AllowAnyOrigin, AllowCredentials, Build, DisallowCredentials, SetIsOriginAllowed, SetIsOriginAllowedToAllowWildcardSubdomains, SetPreflightMaxAge, WithExposedHeaders, WithHeaders, WithMethods, WithOrigins |
| `CorsPolicy` | ToString |
| `CorsResult` | ToString |
| `CorsService` | ApplyResult, EvaluatePolicy, EvaluatePreflightRequest, EvaluateRequest |
| `DefaultCorsPolicyProvider` | GetPolicyAsync |
| `ICorsMetadata` |  |
| `ICorsPolicyMetadata` |  |
| `ICorsPolicyProvider` | GetPolicyAsync |
| `ICorsService` | ApplyResult, EvaluatePolicy |
| `IDisableCorsAttribute` |  |
| `IEnableCorsAttribute` |  |

## Microsoft.AspNetCore.Cryptography.KeyDerivation

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.cryptography.keyderivation?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `KeyDerivationPrf` |  |
| `KeyDerivation` | Pbkdf2 |

## Microsoft.AspNetCore.DataProtection

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.dataprotection?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `DataProtectionAdvancedExtensions` | Protect, ToTimeLimitedDataProtector, Unprotect |
| `DataProtectionBuilderExtensions` | AddKeyEscrowSink, AddKeyManagementOptions, DisableAutomaticKeyGeneration, PersistKeysToFileSystem, PersistKeysToRegistry, ProtectKeysWithCertificate, ProtectKeysWithDpapi, ProtectKeysWithDpapiNG, SetApplicationName, SetDefaultKeyLifetime, UnprotectKeysWithAnyCertificate, UseCryptographicAlgorithms, UseCustomCryptographicAlgorithms, UseEphemeralDataProtectionProvider |
| `DataProtectionCommonExtensions` | CreateProtector, GetDataProtectionProvider, GetDataProtector, Protect, Unprotect |
| `DataProtectionOptions` |  |
| `DataProtectionProvider` | Create |
| `DataProtectionUtilityExtensions` | GetApplicationUniqueIdentifier |
| `EphemeralDataProtectionProvider` | CreateProtector |
| `IDataProtectionBuilder` |  |
| `IDataProtectionProvider` | CreateProtector |
| `IDataProtector` | Protect, Unprotect |
| `IPersistedDataProtector` | DangerousUnprotect |
| `ISecret` | WriteSecretIntoBuffer |
| `ITimeLimitedDataProtector` | CreateProtector, Protect, Unprotect |
| `Secret` | Dispose, Random, WriteSecretIntoBuffer |

## Microsoft.AspNetCore.DataProtection.AuthenticatedEncryption

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.dataprotection.authenticatedencryption?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `AuthenticatedEncryptorFactory` | CreateEncryptorInstance |
| `CngCbcAuthenticatedEncryptorFactory` | CreateEncryptorInstance |
| `CngGcmAuthenticatedEncryptorFactory` | CreateEncryptorInstance |
| `EncryptionAlgorithm` |  |
| `IAuthenticatedEncryptorFactory` | CreateEncryptorInstance |
| `IAuthenticatedEncryptor` | Decrypt, Encrypt |
| `ManagedAuthenticatedEncryptorFactory` | CreateEncryptorInstance |
| `ValidationAlgorithm` |  |

## Microsoft.AspNetCore.DataProtection.AuthenticatedEncryption.ConfigurationModel

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.dataprotection.authenticatedencryption.configurationmodel?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `AlgorithmConfiguration` | CreateNewDescriptor |
| `AuthenticatedEncryptorConfiguration` | CreateNewDescriptor |
| `AuthenticatedEncryptorDescriptorDeserializer` | ImportFromXml |
| `AuthenticatedEncryptorDescriptor` | ExportToXml |
| `CngCbcAuthenticatedEncryptorConfiguration` | CreateNewDescriptor |
| `CngCbcAuthenticatedEncryptorDescriptorDeserializer` | ImportFromXml |
| `CngCbcAuthenticatedEncryptorDescriptor` | ExportToXml |
| `CngGcmAuthenticatedEncryptorConfiguration` | CreateNewDescriptor |
| `CngGcmAuthenticatedEncryptorDescriptorDeserializer` | ImportFromXml |
| `CngGcmAuthenticatedEncryptorDescriptor` | ExportToXml |
| `IAuthenticatedEncryptorDescriptorDeserializer` | ImportFromXml |
| `IAuthenticatedEncryptorDescriptor` | ExportToXml |
| `ManagedAuthenticatedEncryptorConfiguration` | CreateNewDescriptor |
| `ManagedAuthenticatedEncryptorDescriptorDeserializer` | ImportFromXml |
| `ManagedAuthenticatedEncryptorDescriptor` | ExportToXml |
| `XmlExtensions` | MarkAsRequiresEncryption |
| `XmlSerializedDescriptorInfo` |  |

## Microsoft.AspNetCore.DataProtection.Infrastructure

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.dataprotection.infrastructure?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `IApplicationDiscriminator` |  |

## Microsoft.AspNetCore.DataProtection.Internal

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.dataprotection.internal?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `IActivator` | CreateInstance |

## Microsoft.AspNetCore.DataProtection.KeyManagement

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.dataprotection.keymanagement?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `IDeletableKeyManager` | DeleteKeys |
| `IKeyEscrowSink` | Store |
| `IKeyManager` | CreateNewKey, GetAllKeys, GetCacheExpirationToken, RevokeAllKeys, RevokeKey |
| `IKey` | CreateEncryptor |
| `KeyManagementOptions` |  |
| `XmlKeyManager` | CreateNewKey, DeleteKeys, GetAllKeys, GetCacheExpirationToken, RevokeAllKeys, RevokeKey |

## Microsoft.AspNetCore.DataProtection.KeyManagement.Internal

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.dataprotection.keymanagement.internal?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `CacheableKeyRing` |  |
| `DefaultKeyResolution` |  |
| `ICacheableKeyRingProvider` | GetCacheableKeyRing |
| `IDefaultKeyResolver` | ResolveDefaultKeyPolicy |
| `IInternalXmlKeyManager` | CreateNewKey, DeserializeDescriptorFromKeyElement, RevokeSingleKey |
| `IKeyRingProvider` | GetCurrentKeyRing |
| `IKeyRing` | GetAuthenticatedEncryptorByKeyId |

## Microsoft.AspNetCore.DataProtection.Repositories

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.dataprotection.repositories?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `FileSystemXmlRepository` | DeleteElements, GetAllElements, StoreElement |
| `IDeletableElement` |  |
| `IDeletableXmlRepository` | DeleteElements |
| `IXmlRepository` | GetAllElements, StoreElement |
| `RegistryXmlRepository` | DeleteElements, GetAllElements, StoreElement |

## Microsoft.AspNetCore.DataProtection.XmlEncryption

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.dataprotection.xmlencryption?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `CertificateResolver` | ResolveCertificate |
| `CertificateXmlEncryptor` | Encrypt |
| `DpapiNGProtectionDescriptorFlags` |  |
| `DpapiNGXmlDecryptor` | Decrypt |
| `DpapiNGXmlEncryptor` | Encrypt |
| `DpapiXmlDecryptor` | Decrypt |
| `DpapiXmlEncryptor` | Encrypt |
| `EncryptedXmlDecryptor` | Decrypt |
| `EncryptedXmlInfo` |  |
| `ICertificateResolver` | ResolveCertificate |
| `IXmlDecryptor` | Decrypt |
| `IXmlEncryptor` | Encrypt |
| `NullXmlDecryptor` | Decrypt |
| `NullXmlEncryptor` | Encrypt |

## Microsoft.AspNetCore.Diagnostics

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.diagnostics?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `CompilationFailure` |  |
| `DeveloperExceptionPageMiddleware` | Invoke |
| `DiagnosticMessage` |  |
| `ErrorContext` |  |
| `ExceptionHandledType` |  |
| `ExceptionHandlerFeature` |  |
| `ExceptionHandlerMiddleware` | Invoke |
| `ExceptionHandlerSuppressDiagnosticsContext` |  |
| `ICompilationException` |  |
| `IDeveloperPageExceptionFilter` | HandleExceptionAsync |
| `IExceptionHandlerFeature` |  |
| `IExceptionHandlerPathFeature` |  |
| `IExceptionHandler` | TryHandleAsync |
| `IStatusCodePagesFeature` |  |
| `IStatusCodeReExecuteFeature` |  |
| `StatusCodeContext` |  |
| `StatusCodePagesFeature` |  |
| `StatusCodePagesMiddleware` | Invoke |
| `StatusCodeReExecuteFeature` |  |
| `WelcomePageMiddleware` | Invoke |

## Microsoft.AspNetCore.Diagnostics.HealthChecks

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.diagnostics.healthchecks?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `HealthCheckMiddleware` | InvokeAsync |
| `HealthCheckOptions` |  |

## Microsoft.AspNetCore.HostFiltering

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.hostfiltering?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `HostFilteringMiddleware` | Invoke |
| `HostFilteringOptions` |  |

## Microsoft.AspNetCore.Hosting

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.hosting?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `DelegateStartup` | Configure |
| `EnvironmentName` |  |
| `HostingAbstractionsWebHostBuilderExtensions` | CaptureStartupErrors, PreferHostingUrls, Start, SuppressStatusMessages, UseConfiguration, UseContentRoot, UseEnvironment, UseServer, UseShutdownTimeout, UseStartup, UseUrls, UseWebRoot |
| `HostingEnvironmentExtensions` | IsDevelopment, IsEnvironment, IsProduction, IsStaging |
| `HostingStartupAttribute` |  |
| `IApplicationLifetime` | StopApplication |
| `IHostingEnvironment` |  |
| `IHostingStartup` | Configure |
| `IStartupConfigureContainerFilter<TContainerBuilder>` | ConfigureContainer |
| `IStartupConfigureServicesFilter` | ConfigureServices |
| `IStartupFilter` | Configure |
| `IStartup` | Configure, ConfigureServices |
| `IWebHostBuilder` | Build, ConfigureAppConfiguration, ConfigureServices, GetSetting, UseSetting |
| `IWebHostEnvironment` |  |
| `IWebHost` | Start, StartAsync, StopAsync |
| `KestrelServerOptionsSystemdExtensions` | UseSystemd |
| `ListenOptionsConnectionLoggingExtensions` | UseConnectionLogging |
| `ListenOptionsHttpsExtensions` | UseHttps |
| `StartupBase<TBuilder>` | ConfigureContainer, CreateServiceProvider |
| `StartupBase` | Configure, ConfigureServices, CreateServiceProvider |
| `WebHostBuilderContext` |  |
| `WebHostBuilderExtensions` | Configure, ConfigureAppConfiguration, ConfigureLogging, UseDefaultServiceProvider, UseStartup, UseStaticWebAssets |
| `WebHostBuilderHttpSysExtensions` | UseHttpSys |
| `WebHostBuilderIISExtensions` | UseIIS |
| `WebHostBuilderIISExtensions` | UseIISIntegration |
| `WebHostBuilderKestrelExtensions` | ConfigureKestrel, UseKestrel, UseKestrelCore, UseKestrelHttpsConfiguration |
| `WebHostBuilderNamedPipeExtensions` | UseNamedPipes |
| `WebHostBuilderQuicExtensions` | UseQuic |
| `WebHostBuilderSocketExtensions` | UseSockets |
| `WebHostBuilder` | Build, ConfigureAppConfiguration, ConfigureServices, GetSetting, UseSetting |
| `WebHostDefaults` |  |
| `WebHostExtensions` | Run, RunAsync, StopAsync, WaitForShutdown, WaitForShutdownAsync |

## Microsoft.AspNetCore.Hosting.Builder

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.hosting.builder?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `ApplicationBuilderFactory` | CreateBuilder |
| `IApplicationBuilderFactory` | CreateBuilder |

## Microsoft.AspNetCore.Hosting.Infrastructure

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.hosting.infrastructure?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `ISupportsConfigureWebHost` | ConfigureWebHost |
| `ISupportsStartup` | Configure, UseStartup |

## Microsoft.AspNetCore.Hosting.Server

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.hosting.server?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `IHttpApplication<TContext>` | CreateContext, DisposeContext, ProcessRequestAsync |
| `IServerIntegratedAuth` |  |
| `IServer` | StartAsync, StopAsync |
| `ServerIntegratedAuth` |  |

## Microsoft.AspNetCore.Hosting.Server.Abstractions

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.hosting.server.abstractions?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `IHostContextContainer<TContext>` |  |

## Microsoft.AspNetCore.Hosting.Server.Features

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.hosting.server.features?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `IServerAddressesFeature` |  |
| `ServerAddressesFeature` |  |

## Microsoft.AspNetCore.Hosting.StaticWebAssets

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.hosting.staticwebassets?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `StaticWebAssetsLoader` | UseStaticWebAssets |

## Microsoft.AspNetCore.Html

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.html?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `HtmlContentBuilderExtensions` | AppendFormat, AppendHtmlLine, AppendLine, SetContent, SetHtmlContent |
| `HtmlContentBuilder` | Append, AppendHtml, Clear, CopyTo, MoveTo, WriteTo |
| `HtmlFormattableString` | WriteTo |
| `HtmlString` | ToString, WriteTo |
| `IHtmlAsyncContent` | WriteToAsync |
| `IHtmlContentBuilder` | Append, AppendHtml, Clear |
| `IHtmlContentContainer` | CopyTo, MoveTo |
| `IHtmlContent` | WriteTo |

## Microsoft.AspNetCore.Http

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.http?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `AllowCookieRedirectAttribute` |  |
| `AsParametersAttribute` |  |
| `BadHttpRequestException` |  |
| `BindingAddress` | Equals, GetHashCode, Parse, ToString |
| `ConnectionInfo` | GetClientCertificateAsync, RequestClose |
| `CookieBuilder` | Build |
| `CookieOptions` | CreateCookieHeader |
| `CookieSecurePolicy` |  |
| `DefaultEndpointFilterInvocationContext` | GetArgument |
| `DefaultHttpContextFactory` | Create, Dispose |
| `DefaultHttpContext` | Abort, Initialize, Uninitialize |
| `DisableHttpMetricsAttribute` | ToString |
| `EndpointDescriptionAttribute` | ToString |
| `EndpointFilterDelegate` | BeginInvoke, EndInvoke |
| `EndpointFilterExtensions` | AddEndpointFilter, AddEndpointFilterFactory |
| `EndpointFilterFactoryContext` |  |
| `EndpointFilterInvocationContext` | Create, GetArgument |
| `EndpointHttpContextExtensions` | GetEndpoint, SetEndpoint |
| `EndpointMetadataCollection.Enumerator` | Dispose, MoveNext, Reset |
| `EndpointMetadataCollection` | GetEnumerator, GetMetadata, GetOrderedMetadata, GetRequiredMetadata |
| `EndpointSummaryAttribute` | ToString |
| `Endpoint` | ToString |
| `FormCollection.Enumerator` | Dispose, MoveNext |
| `FormCollection` | ContainsKey, GetEnumerator, TryGetValue |
| `FormFileCollection` | GetFile, GetFiles |
| `FormFile` | CopyTo, CopyToAsync, OpenReadStream |
| `FragmentString` | Equals, FromUriComponent, GetHashCode, ToString, ToUriComponent |
| `HeaderDictionary.Enumerator` | Dispose, MoveNext |
| `HeaderDictionaryExtensions` | Append, AppendCommaSeparatedValues, GetCommaSeparatedValues, SetCommaSeparatedValues |
| `HeaderDictionaryTypeExtensions` | AppendList, GetTypedHeaders |
| `HeaderDictionary` | Add, Clear, Contains, ContainsKey, CopyTo, GetEnumerator, Remove, TryGetValue |
| `HostString` | Equals, FromUriComponent, GetHashCode, MatchesAny, ToString, ToUriComponent |
| `HttpContextAccessor` |  |
| `HttpContextServerVariableExtensions` | GetServerVariable |
| `HttpContext` | Abort |
| `HttpMethods` | Equals, GetCanonicalizedValue, IsConnect, IsDelete, IsGet, IsHead, IsOptions, IsPatch, IsPost, IsPut, IsQuery, IsTrace |
| `HttpProtocol` | GetHttpProtocol, IsHttp09, IsHttp10, IsHttp11, IsHttp2, IsHttp3 |
| `HttpRequestJsonExtensions` | HasJsonContentType, ReadFromJsonAsync |
| `HttpRequestRewindExtensions` | EnableBuffering |
| `HttpRequest` | ReadFormAsync |
| `HttpResponseJsonExtensions` | WriteAsJsonAsync |
| `HttpResponseWritingExtensions` | WriteAsync |
| `HttpResponse` | CompleteAsync, OnCompleted, OnStarting, Redirect, RegisterForDispose, RegisterForDisposeAsync, StartAsync |
| `HttpValidationProblemDetails` |  |
| `IBindableFromHttpContext<TSelf>` | BindAsync |
| `IContentTypeHttpResult` |  |
| `IEndpointFilter` | InvokeAsync |
| `IFileHttpResult` |  |
| `IFormCollection` | ContainsKey, TryGetValue |
| `IFormFileCollection` | GetFile, GetFiles |
| `IFormFile` | CopyTo, CopyToAsync, OpenReadStream |
| `IHeaderDictionary` |  |
| `IHttpContextAccessor` |  |
| `IHttpContextFactory` | Create, Dispose |
| `IMiddlewareFactory` | Create, Release |
| `IMiddleware` | InvokeAsync |
| `INestedHttpResult` |  |
| `IProblemDetailsService` | TryWriteAsync, WriteAsync |
| `IProblemDetailsWriter` | CanWrite, WriteAsync |
| `IQueryCollection` | ContainsKey, TryGetValue |
| `IRequestCookieCollection` | ContainsKey, TryGetValue |
| `IResponseCookies` | Append, Delete |
| `IResultExtensions` |  |
| `IResult` | ExecuteAsync |
| `ISession` | Clear, CommitAsync, LoadAsync, Remove, Set, TryGetValue |
| `IStatusCodeHttpResult` |  |
| `IValueHttpResult<TValue>` |  |
| `IValueHttpResult` |  |
| `MiddlewareFactory` | Create, Release |
| `OpenApiRouteHandlerBuilderExtensions` | Accepts, ExcludeFromDescription, Produces, ProducesProblem, ProducesValidationProblem, WithDescription, WithSummary, WithTags |
| `PathString` | Add, Equals, FromUriComponent, GetHashCode, StartsWithSegments, ToString, ToUriComponent |
| `ProblemDetailsContext` |  |
| `ProblemDetailsOptions` |  |
| `ProducesResponseTypeMetadata` | ToString |
| `QueryCollection.Enumerator` | Dispose, MoveNext |
| `QueryCollection` | ContainsKey, GetEnumerator, TryGetValue |
| `QueryString` | Add, Create, Equals, FromUriComponent, GetHashCode, ToString, ToUriComponent |
| `RequestDelegateFactoryOptions` |  |
| `RequestDelegateFactory` | Create, InferMetadata |
| `RequestDelegateMetadataResult` |  |
| `RequestDelegateResult` |  |
| `RequestDelegate` | BeginInvoke, EndInvoke |
| `RequestFormReaderExtensions` | ReadFormAsync |
| `RequestTrailerExtensions` | CheckTrailersAvailable, GetDeclaredTrailers, GetTrailer, SupportsTrailers |
| `ResponseExtensions` | Clear, Redirect |
| `ResponseTrailerExtensions` | AppendTrailer, DeclareTrailer, SupportsTrailers |
| `Results` | Accepted, AcceptedAtRoute, BadRequest, Bytes, Challenge, Conflict, Content, Created, CreatedAtRoute, File, Forbid, InternalServerError, Json, LocalRedirect, NoContent, NotFound, Ok, Problem, Redirect, RedirectToRoute, ServerSentEvents, SignIn, SignOut, StatusCode, Stream, Text, Unauthorized, UnprocessableEntity, ValidationProblem |
| `SameSiteMode` |  |
| `SendFileFallback` | SendFileAsync |
| `SendFileResponseExtensions` | SendFileAsync |
| `SessionExtensions` | Get, GetInt32, GetString, SetInt32, SetString |
| `StatusCodes` |  |
| `StreamResponseBodyFeature` | CompleteAsync, DisableBuffering, Dispose, SendFileAsync, StartAsync |
| `TagsAttribute` | ToString |
| `TypedResults` | Accepted, AcceptedAtRoute, BadRequest, Bytes, Challenge, Conflict, Content, Created, CreatedAtRoute, File, Forbid, InternalServerError, Json, LocalRedirect, NoContent, NotFound, Ok, PhysicalFile, Problem, Redirect, RedirectToRoute, ServerSentEvents, SignIn, SignOut, StatusCode, Stream, Text, Unauthorized, UnprocessableEntity, ValidationProblem, VirtualFile |
| `WebSocketAcceptContext` |  |
| `WebSocketManager` | AcceptWebSocketAsync |

## Microsoft.AspNetCore.Http.Connections

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.http.connections?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `AvailableTransport` |  |
| `ConnectionOptionsSetup` | Configure |
| `ConnectionOptions` |  |
| `HttpConnectionContextExtensions` | GetHttpContext |
| `HttpConnectionDispatcherOptions` |  |
| `HttpTransportType` |  |
| `HttpTransports` |  |
| `LongPollingOptions` |  |
| `NegotiateMetadata` |  |
| `NegotiateProtocol` | ParseResponse, WriteResponse |
| `NegotiationResponse` |  |
| `WebSocketOptions` |  |

## Microsoft.AspNetCore.Http.Connections.Features

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.http.connections.features?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `IHttpContextFeature` |  |
| `IHttpTransportFeature` |  |

## Microsoft.AspNetCore.Http.Extensions

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.http.extensions?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `HttpRequestMultipartExtensions` | GetMultipartBoundary |
| `QueryBuilder` | Add, Equals, GetEnumerator, GetHashCode, ToQueryString, ToString |
| `StreamCopyOperation` | CopyToAsync |
| `UriHelper` | BuildAbsolute, BuildRelative, Encode, FromAbsolute, GetDisplayUrl, GetEncodedPathAndQuery, GetEncodedUrl |

## Microsoft.AspNetCore.Http.Features

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.http.features?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `DefaultSessionFeature` |  |
| `FeatureCollectionExtensions` | GetRequiredFeature |
| `FeatureCollection` | Get, GetEnumerator, Set |
| `FeatureReference<T>` | Fetch, Update |
| `FeatureReferences<TCache>` | Fetch, Initalize |
| `FormFeature` | ReadForm, ReadFormAsync |
| `FormOptions` |  |
| `HttpConnectionFeature` |  |
| `HttpRequestFeature` |  |
| `HttpRequestIdentifierFeature` |  |
| `HttpRequestLifetimeFeature` | Abort |
| `HttpResponseFeature` | OnCompleted, OnStarting |
| `HttpsCompressionMode` |  |
| `IBadRequestExceptionFeature` |  |
| `IEndpointFeature` |  |
| `IFeatureCollection` | Get, Set |
| `IFormFeature` | ReadForm, ReadFormAsync |
| `IHttpActivityFeature` |  |
| `IHttpBodyControlFeature` |  |
| `IHttpConnectionFeature` |  |
| `IHttpExtendedConnectFeature` | AcceptAsync |
| `IHttpMaxRequestBodySizeFeature` |  |
| `IHttpMetricsTagsFeature` |  |
| `IHttpRequestBodyDetectionFeature` |  |
| `IHttpRequestFeature` |  |
| `IHttpRequestIdentifierFeature` |  |
| `IHttpRequestLifetimeFeature` | Abort |
| `IHttpRequestTrailersFeature` |  |
| `IHttpResetFeature` | Reset |
| `IHttpResponseBodyFeature` | CompleteAsync, DisableBuffering, SendFileAsync, StartAsync |
| `IHttpResponseFeature` | OnCompleted, OnStarting |
| `IHttpResponseTrailersFeature` |  |
| `IHttpUpgradeFeature` | UpgradeAsync |
| `IHttpWebSocketFeature` | AcceptAsync |
| `IHttpWebTransportFeature` | AcceptAsync |
| `IHttpsCompressionFeature` |  |
| `IItemsFeature` |  |
| `IQueryFeature` |  |
| `IRequestBodyPipeFeature` |  |
| `IRequestCookiesFeature` |  |
| `IResponseCookiesFeature` |  |
| `IRouteValuesFeature` |  |
| `IServerVariablesFeature` |  |
| `IServiceProvidersFeature` |  |
| `ISessionFeature` |  |
| `ITlsConnectionFeature` | GetClientCertificateAsync |
| `ITlsTokenBindingFeature` | GetProvidedTokenBindingId, GetReferredTokenBindingId |
| `ITrackingConsentFeature` | CreateConsentCookie, GrantConsent, WithdrawConsent |
| `IWebTransportSession` | Abort, AcceptStreamAsync, OpenUnidirectionalStreamAsync |
| `ItemsFeature` |  |
| `QueryFeature` |  |
| `RequestBodyPipeFeature` |  |
| `RequestCookiesFeature` |  |
| `RequestServicesFeature` | Dispose, DisposeAsync |
| `ResponseCookiesFeature` |  |
| `RouteValuesFeature` |  |
| `ServiceProvidersFeature` |  |
| `TlsConnectionFeature` | GetClientCertificateAsync |

## Microsoft.AspNetCore.Http.Features.Authentication

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.http.features.authentication?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `HttpAuthenticationFeature` |  |
| `IHttpAuthenticationFeature` |  |

## Microsoft.AspNetCore.Http.Headers

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.http.headers?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `RequestHeaders` | Append, AppendList, Get, GetList, Set, SetList |
| `ResponseHeaders` | Append, AppendList, Get, GetList, Set, SetList |

## Microsoft.AspNetCore.Http.HttpResults

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.http.httpresults?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `Accepted<TValue>` | ExecuteAsync |
| `AcceptedAtRoute<TValue>` | ExecuteAsync |
| `AcceptedAtRoute` | ExecuteAsync |
| `Accepted` | ExecuteAsync |
| `BadRequest<TValue>` | ExecuteAsync |
| `BadRequest` | ExecuteAsync |
| `ChallengeHttpResult` | ExecuteAsync |
| `Conflict<TValue>` | ExecuteAsync |
| `Conflict` | ExecuteAsync |
| `ContentHttpResult` | ExecuteAsync |
| `Created<TValue>` | ExecuteAsync |
| `CreatedAtRoute<TValue>` | ExecuteAsync |
| `CreatedAtRoute` | ExecuteAsync |
| `Created` | ExecuteAsync |
| `EmptyHttpResult` | ExecuteAsync |
| `FileContentHttpResult` | ExecuteAsync |
| `FileStreamHttpResult` | ExecuteAsync |
| `ForbidHttpResult` | ExecuteAsync |
| `InternalServerError<TValue>` | ExecuteAsync |
| `InternalServerError` | ExecuteAsync |
| `JsonHttpResult<TValue>` | ExecuteAsync |
| `NoContent` | ExecuteAsync |
| `NotFound<TValue>` | ExecuteAsync |
| `NotFound` | ExecuteAsync |
| `Ok<TValue>` | ExecuteAsync |
| `Ok` | ExecuteAsync |
| `PhysicalFileHttpResult` | ExecuteAsync |
| `ProblemHttpResult` | ExecuteAsync |
| `PushStreamHttpResult` | ExecuteAsync |
| `RazorComponentResult<TComponent>` |  |
| `RazorComponentResult` | ExecuteAsync |
| `RedirectHttpResult` | ExecuteAsync, IsLocalUrl |
| `RedirectToRouteHttpResult` | ExecuteAsync |
| `Results<TResult1, TResult2, TResult3, TResult4, TResult5, TResult6>` | ExecuteAsync |
| `Results<TResult1, TResult2, TResult3, TResult4, TResult5>` | ExecuteAsync |
| `Results<TResult1, TResult2, TResult3, TResult4>` | ExecuteAsync |
| `Results<TResult1, TResult2, TResult3>` | ExecuteAsync |
| `Results<TResult1, TResult2>` | ExecuteAsync |
| `ServerSentEventsResult<T>` | ExecuteAsync |
| `SignInHttpResult` | ExecuteAsync |
| `SignOutHttpResult` | ExecuteAsync |
| `StatusCodeHttpResult` | ExecuteAsync |
| `UnauthorizedHttpResult` | ExecuteAsync |
| `UnprocessableEntity<TValue>` | ExecuteAsync |
| `UnprocessableEntity` | ExecuteAsync |
| `Utf8ContentHttpResult` | ExecuteAsync |
| `ValidationProblem` | ExecuteAsync |
| `VirtualFileHttpResult` | ExecuteAsync |

## Microsoft.AspNetCore.Http.Json

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.http.json?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `JsonOptions` |  |

## Microsoft.AspNetCore.Http.Metadata

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.http.metadata?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `AcceptsMetadata` | ToString |
| `FormMappingOptionsMetadata` |  |
| `IAcceptsMetadata` |  |
| `IAllowCookieRedirectMetadata` |  |
| `IDisableCookieRedirectMetadata` |  |
| `IDisableHttpMetricsMetadata` |  |
| `IDisableValidationMetadata` |  |
| `IEndpointDescriptionMetadata` |  |
| `IEndpointMetadataProvider` | PopulateMetadata |
| `IEndpointParameterMetadataProvider` | PopulateMetadata |
| `IEndpointSummaryMetadata` |  |
| `IFormOptionsMetadata` |  |
| `IFromBodyMetadata` |  |
| `IFromFormMetadata` |  |
| `IFromHeaderMetadata` |  |
| `IFromQueryMetadata` |  |
| `IFromRouteMetadata` |  |
| `IFromServiceMetadata` |  |
| `IParameterBindingMetadata` |  |
| `IProducesResponseTypeMetadata` |  |
| `IRequestSizeLimitMetadata` |  |
| `IRouteDiagnosticsMetadata` |  |
| `ISkipStatusCodePagesMetadata` |  |
| `ITagsMetadata` |  |

## Microsoft.AspNetCore.Http.Timeouts

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.http.timeouts?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `DisableRequestTimeoutAttribute` | ToString |
| `IHttpRequestTimeoutFeature` | DisableTimeout |
| `RequestTimeoutAttribute` |  |
| `RequestTimeoutOptions` | AddPolicy |
| `RequestTimeoutPolicy` |  |

## Microsoft.AspNetCore.HttpLogging

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.httplogging?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `HttpLoggingAttribute` |  |
| `HttpLoggingFields` |  |
| `HttpLoggingInterceptorContext` | AddParameter, Disable, Enable, IsAnyEnabled, TryDisable |
| `HttpLoggingOptions` |  |
| `IHttpLoggingInterceptor` | OnRequestAsync, OnResponseAsync |
| `MediaTypeOptions` | AddBinary, AddText, Clear |
| `W3CLoggerOptions` |  |
| `W3CLoggingFields` |  |

## Microsoft.AspNetCore.HttpOverrides

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.httpoverrides?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `CertificateForwardingMiddleware` | Invoke |
| `CertificateForwardingOptions` |  |
| `ForwardedHeadersDefaults` |  |
| `ForwardedHeadersMiddleware` | ApplyForwarders, Invoke |
| `ForwardedHeaders` |  |
| `HttpMethodOverrideMiddleware` | Invoke |
| `IPNetwork` | Contains, Parse, TryParse |

## Microsoft.AspNetCore.HttpsPolicy

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.httpspolicy?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `HstsMiddleware` | Invoke |
| `HstsOptions` |  |
| `HttpsRedirectionMiddleware` | Invoke |
| `HttpsRedirectionOptions` |  |

## Microsoft.AspNetCore.Identity

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.identity?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `AspNetRoleManager<TRole>` |  |
| `AspNetUserManager<TUser>` |  |
| `AuthenticatorTokenProvider<TUser>` | CanGenerateTwoFactorTokenAsync, GenerateAsync, ValidateAsync |
| `ClaimsIdentityOptions` |  |
| `DataProtectionTokenProviderOptions` |  |
| `DataProtectorTokenProvider<TUser>` | CanGenerateTwoFactorTokenAsync, GenerateAsync, ValidateAsync |
| `DefaultPersonalDataProtector` | Protect, Unprotect |
| `DefaultUserConfirmation<TUser>` | IsConfirmedAsync |
| `EmailTokenProvider<TUser>` | CanGenerateTwoFactorTokenAsync, GetUserModifierAsync |
| `ExternalLoginInfo` |  |
| `IEmailSender<TUser>` | SendConfirmationLinkAsync, SendPasswordResetCodeAsync, SendPasswordResetLinkAsync |
| `ILookupNormalizer` | NormalizeEmail, NormalizeName |
| `ILookupProtectorKeyRing` | GetAllKeyIds |
| `ILookupProtector` | Protect, Unprotect |
| `IPasskeyHandler<TUser>` | MakeCreationOptionsAsync, MakeRequestOptionsAsync, PerformAssertionAsync, PerformAttestationAsync |
| `IPasswordHasher<TUser>` | HashPassword, VerifyHashedPassword |
| `IPasswordValidator<TUser>` | ValidateAsync |
| `IPersonalDataProtector` | Protect, Unprotect |
| `IProtectedUserStore<TUser>` |  |
| `IQueryableRoleStore<TRole>` |  |
| `IQueryableUserStore<TUser>` |  |
| `IRoleClaimStore<TRole>` | AddClaimAsync, GetClaimsAsync, RemoveClaimAsync |
| `IRoleStore<TRole>` | CreateAsync, DeleteAsync, FindByIdAsync, FindByNameAsync, GetNormalizedRoleNameAsync, GetRoleIdAsync, GetRoleNameAsync, SetNormalizedRoleNameAsync, SetRoleNameAsync, UpdateAsync |
| `IRoleValidator<TRole>` | ValidateAsync |
| `ISecurityStampValidator` | ValidateAsync |
| `ITwoFactorSecurityStampValidator` |  |
| `IUserAuthenticationTokenStore<TUser>` | GetTokenAsync, RemoveTokenAsync, SetTokenAsync |
| `IUserAuthenticatorKeyStore<TUser>` | GetAuthenticatorKeyAsync, SetAuthenticatorKeyAsync |
| `IUserClaimStore<TUser>` | AddClaimsAsync, GetClaimsAsync, GetUsersForClaimAsync, RemoveClaimsAsync, ReplaceClaimAsync |
| `IUserClaimsPrincipalFactory<TUser>` | CreateAsync |
| `IUserConfirmation<TUser>` | IsConfirmedAsync |
| `IUserEmailStore<TUser>` | FindByEmailAsync, GetEmailAsync, GetEmailConfirmedAsync, GetNormalizedEmailAsync, SetEmailAsync, SetEmailConfirmedAsync, SetNormalizedEmailAsync |
| `IUserLockoutStore<TUser>` | GetAccessFailedCountAsync, GetLockoutEnabledAsync, GetLockoutEndDateAsync, IncrementAccessFailedCountAsync, ResetAccessFailedCountAsync, SetLockoutEnabledAsync, SetLockoutEndDateAsync |
| `IUserLoginStore<TUser>` | AddLoginAsync, FindByLoginAsync, GetLoginsAsync, RemoveLoginAsync |
| `IUserPasskeyStore<TUser>` | AddOrUpdatePasskeyAsync, FindByPasskeyIdAsync, FindPasskeyAsync, GetPasskeysAsync, RemovePasskeyAsync |
| `IUserPasswordStore<TUser>` | GetPasswordHashAsync, HasPasswordAsync, SetPasswordHashAsync |
| `IUserPhoneNumberStore<TUser>` | GetPhoneNumberAsync, GetPhoneNumberConfirmedAsync, SetPhoneNumberAsync, SetPhoneNumberConfirmedAsync |
| `IUserRoleStore<TUser>` | AddToRoleAsync, GetRolesAsync, GetUsersInRoleAsync, IsInRoleAsync, RemoveFromRoleAsync |
| `IUserSecurityStampStore<TUser>` | GetSecurityStampAsync, SetSecurityStampAsync |
| `IUserStore<TUser>` | CreateAsync, DeleteAsync, FindByIdAsync, FindByNameAsync, GetNormalizedUserNameAsync, GetUserIdAsync, GetUserNameAsync, SetNormalizedUserNameAsync, SetUserNameAsync, UpdateAsync |
| `IUserTwoFactorRecoveryCodeStore<TUser>` | CountCodesAsync, RedeemCodeAsync, ReplaceCodesAsync |
| `IUserTwoFactorStore<TUser>` | GetTwoFactorEnabledAsync, SetTwoFactorEnabledAsync |
| `IUserTwoFactorTokenProvider<TUser>` | CanGenerateTwoFactorTokenAsync, GenerateAsync, ValidateAsync |
| `IUserValidator<TUser>` | ValidateAsync |
| `IdentityBuilderExtensions` | AddApiEndpoints, AddDefaultTokenProviders, AddSignInManager |
| `IdentityBuilder` | AddClaimsPrincipalFactory, AddErrorDescriber, AddPasswordValidator, AddPersonalDataProtection, AddRoleManager, AddRoleStore, AddRoleValidator, AddRoles, AddTokenProvider, AddUserConfirmation, AddUserManager, AddUserStore, AddUserValidator |
| `IdentityConstants` |  |
| `IdentityCookieAuthenticationBuilderExtensions` | AddApplicationCookie, AddExternalCookie, AddIdentityCookies, AddTwoFactorRememberMeCookie, AddTwoFactorUserIdCookie |
| `IdentityCookiesBuilder` |  |
| `IdentityErrorDescriber` | ConcurrencyFailure, DefaultError, DuplicateEmail, DuplicateRoleName, DuplicateUserName, InvalidEmail, InvalidRoleName, InvalidToken, InvalidUserName, LoginAlreadyAssociated, PasswordMismatch, PasswordRequiresDigit, PasswordRequiresLower, PasswordRequiresNonAlphanumeric, PasswordRequiresUniqueChars, PasswordRequiresUpper, PasswordTooShort, RecoveryCodeRedemptionFailed, UserAlreadyHasPassword, UserAlreadyInRole, UserLockoutNotEnabled, UserNotInRole |
| `IdentityError` |  |
| `IdentityOptions` |  |
| `IdentityPasskeyData` |  |
| `IdentityPasskeyOptions` |  |
| `IdentityResult` | Failed, ToString |
| `IdentityRole<TKey>` | ToString |
| `IdentityRoleClaim<TKey>` | InitializeFromClaim, ToClaim |
| `IdentityRole` |  |
| `IdentitySchemaVersions` |  |
| `IdentityUser<TKey>` | ToString |
| `IdentityUserClaim<TKey>` | InitializeFromClaim, ToClaim |
| `IdentityUserLogin<TKey>` |  |
| `IdentityUserPasskey<TKey>` |  |
| `IdentityUserRole<TKey>` |  |
| `IdentityUserToken<TKey>` |  |
| `IdentityUser` |  |
| `LockoutOptions` |  |
| `PasskeyAssertionContext` |  |
| `PasskeyAssertionResult<TUser>` |  |
| `PasskeyAssertionResult` | Fail, Success |
| `PasskeyAttestationContext` |  |
| `PasskeyAttestationResult` | Fail, Success |
| `PasskeyAttestationStatementVerificationContext` |  |
| `PasskeyCreationOptionsResult` |  |
| `PasskeyException` |  |
| `PasskeyHandler<TUser>` | MakeCreationOptionsAsync, MakeRequestOptionsAsync, PerformAssertionAsync, PerformAttestationAsync |
| `PasskeyOriginValidationContext` |  |
| `PasskeyRequestOptionsResult` |  |
| `PasskeyUserEntity` |  |
| `PasswordHasher<TUser>` | HashPassword, VerifyHashedPassword |
| `PasswordHasherCompatibilityMode` |  |
| `PasswordHasherOptions` |  |
| `PasswordOptions` |  |
| `PasswordValidator<TUser>` | IsDigit, IsLetterOrDigit, IsLower, IsUpper, ValidateAsync |
| `PasswordVerificationResult` |  |
| `PersonalDataAttribute` |  |
| `PhoneNumberTokenProvider<TUser>` | CanGenerateTwoFactorTokenAsync, GetUserModifierAsync |
| `ProtectedPersonalDataAttribute` |  |
| `RoleManager<TRole>` | AddClaimAsync, CreateAsync, DeleteAsync, Dispose, FindByIdAsync, FindByNameAsync, GetClaimsAsync, GetRoleIdAsync, GetRoleNameAsync, NormalizeKey, RemoveClaimAsync, RoleExistsAsync, SetRoleNameAsync, UpdateAsync, UpdateNormalizedRoleNameAsync |
| `RoleStoreBase<TRole, TKey, TUserRole, TRoleClaim>` | AddClaimAsync, ConvertIdFromString, ConvertIdToString, CreateAsync, DeleteAsync, Dispose, FindByIdAsync, FindByNameAsync, GetClaimsAsync, GetNormalizedRoleNameAsync, GetRoleIdAsync, GetRoleNameAsync, RemoveClaimAsync, SetNormalizedRoleNameAsync, SetRoleNameAsync, UpdateAsync |
| `RoleValidator<TRole>` | ValidateAsync |
| `SecurityStampRefreshingPrincipalContext` |  |
| `SecurityStampValidator<TUser>` | ValidateAsync |
| `SecurityStampValidatorOptions` |  |
| `SecurityStampValidator` | ValidateAsync, ValidatePrincipalAsync |
| `SignInManager<TUser>` | CanSignInAsync, CheckPasswordSignInAsync, ConfigureExternalAuthenticationProperties, CreateUserPrincipalAsync, ExternalLoginSignInAsync, ForgetTwoFactorClientAsync, GetExternalAuthenticationSchemesAsync, GetExternalLoginInfoAsync, GetTwoFactorAuthenticationUserAsync, IsSignedIn, IsTwoFactorClientRememberedAsync, IsTwoFactorEnabledAsync, MakePasskeyCreationOptionsAsync, MakePasskeyRequestOptionsAsync, PasskeySignInAsync, PasswordSignInAsync, PerformPasskeyAssertionAsync, PerformPasskeyAttestationAsync, RefreshSignInAsync, RememberTwoFactorClientAsync, SignInAsync, SignInWithClaimsAsync, SignOutAsync, TwoFactorAuthenticatorSignInAsync, TwoFactorRecoveryCodeSignInAsync, TwoFactorSignInAsync, UpdateExternalAuthenticationTokensAsync, ValidateSecurityStampAsync, ValidateTwoFactorSecurityStampAsync |
| `SignInOptions` |  |
| `SignInResult` | ToString |
| `StoreOptions` |  |
| `TokenOptions` |  |
| `TokenProviderDescriptor` |  |
| `TotpSecurityStampBasedTokenProvider<TUser>` | CanGenerateTwoFactorTokenAsync, GenerateAsync, GetUserModifierAsync, ValidateAsync |
| `TwoFactorSecurityStampValidator<TUser>` |  |
| `UpperInvariantLookupNormalizer` | NormalizeEmail, NormalizeName |
| `UserClaimsPrincipalFactory<TUser, TRole>` |  |
| `UserClaimsPrincipalFactory<TUser>` | CreateAsync |
| `UserLoginInfo` |  |
| `UserManager<TUser>` | AccessFailedAsync, AddClaimAsync, AddClaimsAsync, AddLoginAsync, AddOrUpdatePasskeyAsync, AddPasswordAsync, AddToRoleAsync, AddToRolesAsync, ChangeEmailAsync, ChangePasswordAsync, ChangePhoneNumberAsync, CheckPasswordAsync, ConfirmEmailAsync, CountRecoveryCodesAsync, CreateAsync, CreateSecurityTokenAsync, DeleteAsync, Dispose, FindByEmailAsync, FindByIdAsync, FindByLoginAsync, FindByNameAsync, FindByPasskeyIdAsync, GenerateChangeEmailTokenAsync, GenerateChangePhoneNumberTokenAsync, GenerateConcurrencyStampAsync, GenerateEmailConfirmationTokenAsync, GenerateNewAuthenticatorKey, GenerateNewTwoFactorRecoveryCodesAsync, GeneratePasswordResetTokenAsync, GenerateTwoFactorTokenAsync, GenerateUserTokenAsync, GetAccessFailedCountAsync, GetAuthenticationTokenAsync, GetAuthenticatorKeyAsync, GetChangeEmailTokenPurpose, GetClaimsAsync, GetEmailAsync, GetLockoutEnabledAsync, GetLockoutEndDateAsync, GetLoginsAsync, GetPasskeyAsync, GetPasskeysAsync, GetPhoneNumberAsync, GetRolesAsync, GetSecurityStampAsync, GetTwoFactorEnabledAsync, GetUserAsync, GetUserId, GetUserIdAsync, GetUserName, GetUserNameAsync, GetUsersForClaimAsync, GetUsersInRoleAsync, GetValidTwoFactorProvidersAsync, HasPasswordAsync, IsEmailConfirmedAsync, IsInRoleAsync, IsLockedOutAsync, IsPhoneNumberConfirmedAsync, NormalizeEmail, NormalizeName, RedeemTwoFactorRecoveryCodeAsync, RegisterTokenProvider, RemoveAuthenticationTokenAsync, RemoveClaimAsync, RemoveClaimsAsync, RemoveFromRoleAsync, RemoveFromRolesAsync, RemoveLoginAsync, RemovePasskeyAsync, RemovePasswordAsync, ReplaceClaimAsync, ResetAccessFailedCountAsync, ResetAuthenticatorKeyAsync, ResetPasswordAsync, SetAuthenticationTokenAsync, SetEmailAsync, SetLockoutEnabledAsync, SetLockoutEndDateAsync, SetPhoneNumberAsync, SetTwoFactorEnabledAsync, SetUserNameAsync, UpdateAsync, UpdateNormalizedEmailAsync, UpdateNormalizedUserNameAsync, UpdateSecurityStampAsync, VerifyChangePhoneNumberTokenAsync, VerifyTwoFactorTokenAsync, VerifyUserTokenAsync |
| `UserOptions` |  |
| `UserPasskeyInfo` |  |
| `UserStoreBase<TUser, TKey, TUserClaim, TUserLogin, TUserToken>` | AddClaimsAsync, AddLoginAsync, ConvertIdFromString, ConvertIdToString, CountCodesAsync, CreateAsync, DeleteAsync, Dispose, FindByEmailAsync, FindByIdAsync, FindByLoginAsync, FindByNameAsync, GetAccessFailedCountAsync, GetAuthenticatorKeyAsync, GetClaimsAsync, GetEmailAsync, GetEmailConfirmedAsync, GetLockoutEnabledAsync, GetLockoutEndDateAsync, GetLoginsAsync, GetNormalizedEmailAsync, GetNormalizedUserNameAsync, GetPasswordHashAsync, GetPhoneNumberAsync, GetPhoneNumberConfirmedAsync, GetSecurityStampAsync, GetTokenAsync, GetTwoFactorEnabledAsync, GetUserIdAsync, GetUserNameAsync, GetUsersForClaimAsync, HasPasswordAsync, IncrementAccessFailedCountAsync, RedeemCodeAsync, RemoveClaimsAsync, RemoveLoginAsync, RemoveTokenAsync, ReplaceClaimAsync, ReplaceCodesAsync, ResetAccessFailedCountAsync, SetAuthenticatorKeyAsync, SetEmailAsync, SetEmailConfirmedAsync, SetLockoutEnabledAsync, SetLockoutEndDateAsync, SetNormalizedEmailAsync, SetNormalizedUserNameAsync, SetPasswordHashAsync, SetPhoneNumberAsync, SetPhoneNumberConfirmedAsync, SetSecurityStampAsync, SetTokenAsync, SetTwoFactorEnabledAsync, SetUserNameAsync, UpdateAsync |
| `UserStoreBase<TUser, TRole, TKey, TUserClaim, TUserRole, TUserLogin, TUserToken, TRoleClaim>` | AddToRoleAsync, GetRolesAsync, GetUsersInRoleAsync, IsInRoleAsync, RemoveFromRoleAsync |
| `UserValidator<TUser>` | ValidateAsync |

## Microsoft.AspNetCore.Identity.Data

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.identity.data?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `ForgotPasswordRequest` |  |
| `InfoRequest` |  |
| `InfoResponse` |  |
| `LoginRequest` |  |
| `RefreshRequest` |  |
| `RegisterRequest` |  |
| `ResendConfirmationEmailRequest` |  |
| `ResetPasswordRequest` |  |
| `TwoFactorRequest` |  |
| `TwoFactorResponse` |  |

## Microsoft.AspNetCore.Identity.UI.Services

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.identity.ui.services?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `IEmailSender` | SendEmailAsync |
| `NoOpEmailSender` | SendEmailAsync |

## Microsoft.AspNetCore.Localization

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.localization?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `AcceptLanguageHeaderRequestCultureProvider` | DetermineProviderCultureResult |
| `CookieRequestCultureProvider` | DetermineProviderCultureResult, MakeCookieValue, ParseCookieValue |
| `CustomRequestCultureProvider` | DetermineProviderCultureResult |
| `IRequestCultureFeature` |  |
| `IRequestCultureProvider` | DetermineProviderCultureResult |
| `ProviderCultureResult` |  |
| `QueryStringRequestCultureProvider` | DetermineProviderCultureResult |
| `RequestCultureFeature` |  |
| `RequestCultureProvider` | DetermineProviderCultureResult |
| `RequestCulture` |  |
| `RequestLocalizationMiddleware` | Invoke |

## Microsoft.AspNetCore.Localization.Routing

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.localization.routing?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `RouteDataRequestCultureProvider` | DetermineProviderCultureResult |

## Microsoft.AspNetCore.Mvc

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.mvc?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `AcceptVerbsAttribute` |  |
| `AcceptedAtActionResult` | OnFormatting |
| `AcceptedAtRouteResult` | OnFormatting |
| `AcceptedResult` | OnFormatting |
| `ActionContextAttribute` |  |
| `ActionContext` |  |
| `ActionNameAttribute` |  |
| `ActionResult<TValue>` |  |
| `ActionResult` | ExecuteResult, ExecuteResultAsync |
| `AntiforgeryValidationFailedResult` |  |
| `ApiBehaviorOptions` |  |
| `ApiControllerAttribute` |  |
| `ApiConventionMethodAttribute` |  |
| `ApiConventionTypeAttribute` |  |
| `ApiDescriptionActionData` |  |
| `ApiExplorerSettingsAttribute` |  |
| `AreaAttribute` |  |
| `AutoValidateAntiforgeryTokenAttribute` | CreateInstance |
| `BadRequestObjectResult` |  |
| `BadRequestResult` |  |
| `BindAttribute` |  |
| `BindPropertiesAttribute` |  |
| `BindPropertyAttribute` |  |
| `CacheProfile` |  |
| `ChallengeResult` | ExecuteResultAsync |
| `ClientErrorData` |  |
| `CompatibilityVersion` |  |
| `ConflictObjectResult` |  |
| `ConflictResult` |  |
| `ConsumesAttribute` | Accept, OnResourceExecuted, OnResourceExecuting, SetContentTypes |
| `ContentResult` | ExecuteResultAsync |
| `ControllerAttribute` |  |
| `ControllerBase` | Accepted, AcceptedAtAction, AcceptedAtRoute, BadRequest, Challenge, Conflict, Content, Created, CreatedAtAction, CreatedAtRoute, File, Forbid, LocalRedirect, LocalRedirectPermanent, LocalRedirectPermanentPreserveMethod, LocalRedirectPreserveMethod, NoContent, NotFound, Ok, PhysicalFile, Problem, Redirect, RedirectPermanent, RedirectPermanentPreserveMethod, RedirectPreserveMethod, RedirectToAction, RedirectToActionPermanent, RedirectToActionPermanentPreserveMethod, RedirectToActionPreserveMethod, RedirectToPage, RedirectToPagePermanent, RedirectToPagePermanentPreserveMethod, RedirectToPagePreserveMethod, RedirectToRoute, RedirectToRoutePermanent, RedirectToRoutePermanentPreserveMethod, RedirectToRoutePreserveMethod, SignIn, SignOut, StatusCode, TryUpdateModelAsync, TryValidateModel, Unauthorized, UnprocessableEntity, ValidationProblem |
| `ControllerContextAttribute` |  |
| `ControllerContext` |  |
| `Controller` | Dispose, Json, OnActionExecuted, OnActionExecuting, OnActionExecutionAsync, PartialView, View, ViewComponent |
| `CookieTempDataProviderOptions` |  |
| `CreatedAtActionResult` | OnFormatting |
| `CreatedAtRouteResult` | OnFormatting |
| `CreatedResult` | OnFormatting |
| `DefaultApiConventions` | Create, Delete, Edit, Find, Get, Post, Put, Update |
| `DisableRequestSizeLimitAttribute` | CreateInstance |
| `EmptyResult` | ExecuteResult |
| `FileContentResult` | ExecuteResultAsync |
| `FileResult` |  |
| `FileStreamResult` | ExecuteResultAsync |
| `ForbidResult` | ExecuteResultAsync |
| `FormatFilterAttribute` | CreateInstance |
| `FromBodyAttribute` |  |
| `FromFormAttribute` |  |
| `FromHeaderAttribute` |  |
| `FromQueryAttribute` |  |
| `FromRouteAttribute` |  |
| `FromServicesAttribute` |  |
| `HiddenInputAttribute` |  |
| `HttpDeleteAttribute` |  |
| `HttpGetAttribute` |  |
| `HttpHeadAttribute` |  |
| `HttpOptionsAttribute` |  |
| `HttpPatchAttribute` |  |
| `HttpPostAttribute` |  |
| `HttpPutAttribute` |  |
| `IActionResult` | ExecuteResultAsync |
| `IDesignTimeMvcBuilderConfiguration` | ConfigureMvc |
| `IRequestFormLimitsPolicy` |  |
| `IRequestSizePolicy` |  |
| `IUrlHelper` | Action, Content, IsLocalUrl, Link, RouteUrl |
| `IViewComponentHelper` | InvokeAsync |
| `IViewComponentResult` | Execute, ExecuteAsync |
| `IgnoreAntiforgeryTokenAttribute` |  |
| `JsonOptions` |  |
| `JsonResult` | ExecuteResultAsync |
| `LocalRedirectResult` | ExecuteResultAsync |
| `MiddlewareFilterAttribute<T>` |  |
| `MiddlewareFilterAttribute` | CreateInstance |
| `ModelBinderAttribute<TBinder>` |  |
| `ModelBinderAttribute` |  |
| `ModelMetadataTypeAttribute<T>` |  |
| `ModelMetadataTypeAttribute` |  |
| `MvcOptions` |  |
| `MvcViewOptions` |  |
| `NoContentResult` |  |
| `NonActionAttribute` |  |
| `NonControllerAttribute` |  |
| `NonViewComponentAttribute` |  |
| `NotFoundObjectResult` |  |
| `NotFoundResult` |  |
| `ObjectResult` | ExecuteResultAsync, OnFormatting |
| `OkObjectResult` |  |
| `OkResult` |  |
| `PageRemoteAttribute` |  |
| `PartialViewResult` | ExecuteResultAsync |
| `PhysicalFileResult` | ExecuteResultAsync |
| `ProblemDetails` |  |
| `ProducesAttribute<T>` |  |
| `ProducesAttribute` | OnResultExecuted, OnResultExecuting, SetContentTypes |
| `ProducesDefaultResponseTypeAttribute` |  |
| `ProducesErrorResponseTypeAttribute` |  |
| `ProducesResponseTypeAttribute<T>` |  |
| `ProducesResponseTypeAttribute` |  |
| `RedirectResult` | ExecuteResultAsync |
| `RedirectToActionResult` | ExecuteResultAsync |
| `RedirectToPageResult` | ExecuteResultAsync |
| `RedirectToRouteResult` | ExecuteResultAsync |
| `RemoteAttributeBase` | AddValidation, FormatAdditionalFieldsForClientValidation, FormatErrorMessage, FormatPropertyForClientValidation, IsValid |
| `RemoteAttribute` |  |
| `RequestFormLimitsAttribute` | CreateInstance |
| `RequestSizeLimitAttribute` | CreateInstance |
| `RequireHttpsAttribute` | OnAuthorization |
| `ResponseCacheAttribute` | CreateInstance, GetCacheProfile |
| `ResponseCacheLocation` |  |
| `RouteAttribute` |  |
| `SerializableError` |  |
| `ServiceFilterAttribute<TFilter>` |  |
| `ServiceFilterAttribute` | CreateInstance |
| `SignInResult` | ExecuteResultAsync |
| `SignOutResult` | ExecuteResultAsync |
| `SkipStatusCodePagesAttribute` | OnResourceExecuted, OnResourceExecuting |
| `StatusCodeResult` | ExecuteResult |
| `TempDataAttribute` |  |
| `TypeFilterAttribute<TFilter>` |  |
| `TypeFilterAttribute` | CreateInstance |
| `UnauthorizedObjectResult` |  |
| `UnauthorizedResult` |  |
| `UnprocessableEntityObjectResult` |  |
| `UnprocessableEntityResult` |  |
| `UnsupportedMediaTypeResult` |  |
| `UrlHelperExtensions` | Action, ActionLink, Page, PageLink, RouteUrl |
| `ValidateAntiForgeryTokenAttribute` | CreateInstance |
| `ValidationProblemDetails` |  |
| `ViewComponentAttribute` |  |
| `ViewComponentResult` | ExecuteResultAsync |
| `ViewComponent` | Content, View |
| `ViewDataAttribute` |  |
| `ViewResult` | ExecuteResultAsync |
| `VirtualFileResult` | ExecuteResultAsync |

## Microsoft.AspNetCore.Mvc.Abstractions

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.mvc.abstractions?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `ActionDescriptorExtensions` | GetProperty, SetProperty |
| `ActionDescriptorProviderContext` |  |
| `ActionDescriptor` |  |
| `ActionInvokerProviderContext` |  |
| `IActionDescriptorProvider` | OnProvidersExecuted, OnProvidersExecuting |
| `IActionInvokerProvider` | OnProvidersExecuted, OnProvidersExecuting |
| `IActionInvoker` | InvokeAsync |
| `ParameterDescriptor` |  |

## Microsoft.AspNetCore.Mvc.ActionConstraints

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.mvc.actionconstraints?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `ActionConstraintContext` |  |
| `ActionConstraintItem` |  |
| `ActionConstraintProviderContext` |  |
| `ActionMethodSelectorAttribute` | Accept, IsValidForRequest |
| `ActionSelectorCandidate` |  |
| `HttpMethodActionConstraint` | Accept |
| `IActionConstraintFactory` | CreateInstance |
| `IActionConstraintMetadata` |  |
| `IActionConstraintProvider` | OnProvidersExecuted, OnProvidersExecuting |
| `IActionConstraint` | Accept |

## Microsoft.AspNetCore.Mvc.ApiExplorer

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.mvc.apiexplorer?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `ApiConventionNameMatchAttribute` |  |
| `ApiConventionNameMatchBehavior` |  |
| `ApiConventionResult` |  |
| `ApiConventionTypeMatchAttribute` |  |
| `ApiConventionTypeMatchBehavior` |  |
| `ApiDescriptionExtensions` | GetProperty, SetProperty |
| `ApiDescriptionGroupCollectionProvider` |  |
| `ApiDescriptionGroupCollection` |  |
| `ApiDescriptionGroup` |  |
| `ApiDescriptionProviderContext` |  |
| `ApiDescription` |  |
| `ApiParameterDescription` |  |
| `ApiParameterRouteInfo` |  |
| `ApiRequestFormat` |  |
| `ApiResponseFormat` |  |
| `ApiResponseType` |  |
| `DefaultApiDescriptionProvider` | OnProvidersExecuted, OnProvidersExecuting |
| `IApiDefaultResponseMetadataProvider` |  |
| `IApiDescriptionGroupCollectionProvider` |  |
| `IApiDescriptionGroupNameProvider` |  |
| `IApiDescriptionProvider` | OnProvidersExecuted, OnProvidersExecuting |
| `IApiDescriptionVisibilityProvider` |  |
| `IApiRequestFormatMetadataProvider` | GetSupportedContentTypes |
| `IApiRequestMetadataProvider` | SetContentTypes |
| `IApiResponseMetadataProvider` | SetContentTypes |
| `IApiResponseTypeMetadataProvider` | GetSupportedContentTypes |

## Microsoft.AspNetCore.Mvc.ApplicationModels

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.mvc.applicationmodels?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `ActionModel` |  |
| `ApiConventionApplicationModelConvention` | Apply |
| `ApiExplorerModel` |  |
| `ApiVisibilityConvention` | Apply |
| `ApplicationModelProviderContext` |  |
| `ApplicationModel` |  |
| `AttributeRouteModel` | CombineAttributeRouteModel, CombineTemplates, IsOverridePattern, ReplaceTokens |
| `ClientErrorResultFilterConvention` | Apply |
| `ConsumesConstraintForFormFileParameterConvention` | Apply |
| `ControllerModel` |  |
| `IActionModelConvention` | Apply |
| `IApiExplorerModel` |  |
| `IApplicationModelConvention` | Apply |
| `IApplicationModelProvider` | OnProvidersExecuted, OnProvidersExecuting |
| `IBindingModel` |  |
| `ICommonModel` |  |
| `IControllerModelConvention` | Apply |
| `IFilterModel` |  |
| `IPageApplicationModelConvention` | Apply |
| `IPageApplicationModelPartsProvider` | CreateHandlerModel, CreateParameterModel, CreatePropertyModel, IsHandler |
| `IPageApplicationModelProvider` | OnProvidersExecuted, OnProvidersExecuting |
| `IPageConvention` |  |
| `IPageHandlerModelConvention` | Apply |
| `IPageRouteModelConvention` | Apply |
| `IPageRouteModelProvider` | OnProvidersExecuted, OnProvidersExecuting |
| `IParameterModelBaseConvention` | Apply |
| `IParameterModelConvention` | Apply |
| `IPropertyModel` |  |
| `InferParameterBindingInfoConvention` | Apply |
| `InvalidModelStateFilterConvention` | Apply |
| `PageApplicationModelProviderContext` |  |
| `PageApplicationModel` |  |
| `PageConventionCollection` | AddAreaFolderApplicationModelConvention, AddAreaFolderRouteModelConvention, AddAreaPageApplicationModelConvention, AddAreaPageRouteModelConvention, AddFolderApplicationModelConvention, AddFolderRouteModelConvention, AddPageApplicationModelConvention, AddPageRouteModelConvention, RemoveType |
| `PageHandlerModel` |  |
| `PageParameterModel` |  |
| `PagePropertyModel` |  |
| `PageRouteMetadata` |  |
| `PageRouteModelProviderContext` |  |
| `PageRouteModel` |  |
| `PageRouteTransformerConvention` | Apply |
| `ParameterModelBase` |  |
| `ParameterModel` |  |
| `PropertyModel` |  |
| `RouteTokenTransformerConvention` | Apply |
| `SelectorModel` |  |

## Microsoft.AspNetCore.Mvc.ApplicationParts

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.mvc.applicationparts?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `ApplicationPartAttribute` |  |
| `ApplicationPartFactory` | GetApplicationPartFactory, GetApplicationParts |
| `ApplicationPartManager` | PopulateFeature |
| `ApplicationPart` |  |
| `AssemblyPart` |  |
| `CompiledRazorAssemblyApplicationPartFactory` | GetApplicationParts, GetDefaultApplicationParts |
| `CompiledRazorAssemblyPart` |  |
| `ConsolidatedAssemblyApplicationPartFactory` | GetApplicationParts |
| `DefaultApplicationPartFactory` | GetApplicationParts, GetDefaultApplicationParts |
| `IApplicationFeatureProvider<TFeature>` | PopulateFeature |
| `IApplicationFeatureProvider` |  |
| `IApplicationPartTypeProvider` |  |
| `ICompilationReferencesProvider` | GetReferencePaths |
| `IRazorCompiledItemProvider` |  |
| `NullApplicationPartFactory` | GetApplicationParts |
| `ProvideApplicationPartFactoryAttribute` | GetFactoryType |
| `RelatedAssemblyAttribute` | GetRelatedAssemblies |

## Microsoft.AspNetCore.Mvc.Authorization

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.mvc.authorization?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `AllowAnonymousFilter` |  |
| `AuthorizeFilter` | OnAuthorizationAsync |
| `IAllowAnonymousFilter` |  |

## Microsoft.AspNetCore.Mvc.Controllers

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.mvc.controllers?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `ControllerActionDescriptor` |  |
| `ControllerActivatorProvider` | CreateActivator, CreateAsyncReleaser, CreateReleaser |
| `ControllerBoundPropertyDescriptor` |  |
| `ControllerFeatureProvider` | PopulateFeature |
| `ControllerFeature` |  |
| `ControllerParameterDescriptor` |  |
| `IControllerActivatorProvider` | CreateActivator, CreateAsyncReleaser, CreateReleaser |
| `IControllerActivator` | Create, Release, ReleaseAsync |
| `IControllerFactoryProvider` | CreateAsyncControllerReleaser, CreateControllerFactory, CreateControllerReleaser |
| `IControllerFactory` | CreateController, ReleaseController, ReleaseControllerAsync |
| `ServiceBasedControllerActivator` | Create, Release |

## Microsoft.AspNetCore.Mvc.Core.Infrastructure

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.mvc.core.infrastructure?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `IAntiforgeryValidationFailedResult` |  |

## Microsoft.AspNetCore.Mvc.Cors

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.mvc.cors?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `CorsAuthorizationFilter` | OnAuthorizationAsync |

## Microsoft.AspNetCore.Mvc.DataAnnotations

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.mvc.dataannotations?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `AttributeAdapterBase<TAttribute>` | GetErrorMessage |
| `IAttributeAdapter` | GetErrorMessage |
| `IValidationAttributeAdapterProvider` | GetAttributeAdapter |
| `MvcDataAnnotationsLocalizationOptions` |  |
| `RequiredAttributeAdapter` | AddValidation, GetErrorMessage |
| `ValidationAttributeAdapter<TAttribute>` | AddValidation |
| `ValidationAttributeAdapterProvider` | GetAttributeAdapter |
| `ValidationProviderAttribute` | GetValidationAttributes |

## Microsoft.AspNetCore.Mvc.Diagnostics

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.mvc.diagnostics?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `AfterActionEventData` |  |
| `AfterActionFilterOnActionExecutedEventData` |  |
| `AfterActionFilterOnActionExecutingEventData` |  |
| `AfterActionFilterOnActionExecutionEventData` |  |
| `AfterActionResultEventData` |  |
| `AfterAuthorizationFilterOnAuthorizationEventData` |  |
| `AfterControllerActionMethodEventData` |  |
| `AfterExceptionFilterOnExceptionEventData` |  |
| `AfterHandlerMethodEventData` |  |
| `AfterPageFilterOnPageHandlerExecutedEventData` |  |
| `AfterPageFilterOnPageHandlerExecutingEventData` |  |
| `AfterPageFilterOnPageHandlerExecutionEventData` |  |
| `AfterPageFilterOnPageHandlerSelectedEventData` |  |
| `AfterPageFilterOnPageHandlerSelectionEventData` |  |
| `AfterResourceFilterOnResourceExecutedEventData` |  |
| `AfterResourceFilterOnResourceExecutingEventData` |  |
| `AfterResourceFilterOnResourceExecutionEventData` |  |
| `AfterResultFilterOnResultExecutedEventData` |  |
| `AfterResultFilterOnResultExecutingEventData` |  |
| `AfterResultFilterOnResultExecutionEventData` |  |
| `AfterViewComponentEventData` |  |
| `AfterViewEventData` |  |
| `AfterViewPageEventData` |  |
| `BeforeActionEventData` |  |
| `BeforeActionFilterOnActionExecutedEventData` |  |
| `BeforeActionFilterOnActionExecutingEventData` |  |
| `BeforeActionFilterOnActionExecutionEventData` |  |
| `BeforeActionResultEventData` |  |
| `BeforeAuthorizationFilterOnAuthorizationEventData` |  |
| `BeforeControllerActionMethodEventData` |  |
| `BeforeExceptionFilterOnException` |  |
| `BeforeHandlerMethodEventData` |  |
| `BeforePageFilterOnPageHandlerExecutedEventData` |  |
| `BeforePageFilterOnPageHandlerExecutingEventData` |  |
| `BeforePageFilterOnPageHandlerExecutionEventData` |  |
| `BeforePageFilterOnPageHandlerSelectedEventData` |  |
| `BeforePageFilterOnPageHandlerSelectionEventData` |  |
| `BeforeResourceFilterOnResourceExecutedEventData` |  |
| `BeforeResourceFilterOnResourceExecutingEventData` |  |
| `BeforeResourceFilterOnResourceExecutionEventData` |  |
| `BeforeResultFilterOnResultExecutedEventData` |  |
| `BeforeResultFilterOnResultExecutingEventData` |  |
| `BeforeResultFilterOnResultExecutionEventData` |  |
| `BeforeViewComponentEventData` |  |
| `BeforeViewEventData` |  |
| `BeforeViewPageEventData` |  |
| `EventData.Enumerator` | Dispose, MoveNext |
| `EventData` |  |
| `ViewComponentAfterViewExecuteEventData` |  |
| `ViewComponentBeforeViewExecuteEventData` |  |
| `ViewFoundEventData` |  |
| `ViewNotFoundEventData` |  |

## Microsoft.AspNetCore.Mvc.Filters

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.mvc.filters?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `ActionExecutedContext` |  |
| `ActionExecutingContext` |  |
| `ActionExecutionDelegate` | BeginInvoke, EndInvoke |
| `ActionFilterAttribute` | OnActionExecuted, OnActionExecuting, OnActionExecutionAsync, OnResultExecuted, OnResultExecuting, OnResultExecutionAsync |
| `AuthorizationFilterContext` |  |
| `ExceptionContext` |  |
| `ExceptionFilterAttribute` | OnException, OnExceptionAsync |
| `FilterCollection` | Add, AddService |
| `FilterContext` | FindEffectivePolicy, IsEffectivePolicy |
| `FilterDescriptor` |  |
| `FilterItem` |  |
| `FilterProviderContext` |  |
| `FilterScope` |  |
| `IActionFilter` | OnActionExecuted, OnActionExecuting |
| `IAlwaysRunResultFilter` |  |
| `IAsyncActionFilter` | OnActionExecutionAsync |
| `IAsyncAlwaysRunResultFilter` |  |
| `IAsyncAuthorizationFilter` | OnAuthorizationAsync |
| `IAsyncExceptionFilter` | OnExceptionAsync |
| `IAsyncPageFilter` | OnPageHandlerExecutionAsync, OnPageHandlerSelectionAsync |
| `IAsyncResourceFilter` | OnResourceExecutionAsync |
| `IAsyncResultFilter` | OnResultExecutionAsync |
| `IAuthorizationFilter` | OnAuthorization |
| `IExceptionFilter` | OnException |
| `IFilterContainer` |  |
| `IFilterFactory` | CreateInstance |
| `IFilterMetadata` |  |
| `IFilterProvider` | OnProvidersExecuted, OnProvidersExecuting |
| `IOrderedFilter` |  |
| `IPageFilter` | OnPageHandlerExecuted, OnPageHandlerExecuting, OnPageHandlerSelected |
| `IResourceFilter` | OnResourceExecuted, OnResourceExecuting |
| `IResultFilter` | OnResultExecuted, OnResultExecuting |
| `PageHandlerExecutedContext` |  |
| `PageHandlerExecutingContext` |  |
| `PageHandlerExecutionDelegate` | BeginInvoke, EndInvoke |
| `PageHandlerSelectedContext` |  |
| `ResourceExecutedContext` |  |
| `ResourceExecutingContext` |  |
| `ResourceExecutionDelegate` | BeginInvoke, EndInvoke |
| `ResultExecutedContext` |  |
| `ResultExecutingContext` |  |
| `ResultExecutionDelegate` | BeginInvoke, EndInvoke |
| `ResultFilterAttribute` | OnResultExecuted, OnResultExecuting, OnResultExecutionAsync |

## Microsoft.AspNetCore.Mvc.Formatters

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.mvc.formatters?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `FormatFilter` | GetFormat, OnResourceExecuted, OnResourceExecuting, OnResultExecuted, OnResultExecuting |
| `FormatterCollection<TFormatter>` | RemoveType |
| `FormatterMappings` | ClearMediaTypeMappingForFormat, GetMediaTypeMappingForFormat, SetMediaTypeMappingForFormat |
| `HttpNoContentOutputFormatter` | CanWriteResult, WriteAsync |
| `IInputFormatterExceptionPolicy` |  |
| `IInputFormatter` | CanRead, ReadAsync |
| `IOutputFormatter` | CanWriteResult, WriteAsync |
| `InputFormatterContext` |  |
| `InputFormatterExceptionPolicy` |  |
| `InputFormatterException` |  |
| `InputFormatterResult` | Failure, FailureAsync, NoValue, NoValueAsync, Success, SuccessAsync |
| `InputFormatter` | CanRead, GetSupportedContentTypes, ReadAsync, ReadRequestBodyAsync |
| `MediaTypeCollection` | Add, Insert, Remove |
| `MediaTypeSegmentWithQuality` | ToString |
| `MediaType` | CreateMediaTypeSegmentWithQuality, GetEncoding, GetParameter, IsSubsetOf, ReplaceEncoding |
| `OutputFormatterCanWriteContext` |  |
| `OutputFormatterWriteContext` |  |
| `OutputFormatter` | CanWriteResult, GetSupportedContentTypes, WriteAsync, WriteResponseBodyAsync, WriteResponseHeaders |
| `StreamOutputFormatter` | CanWriteResult, WriteAsync |
| `StringOutputFormatter` | CanWriteResult, WriteResponseBodyAsync |
| `SystemTextJsonInputFormatter` | ReadRequestBodyAsync |
| `SystemTextJsonOutputFormatter` | WriteResponseBodyAsync |
| `TextInputFormatter` | ReadRequestBodyAsync |
| `TextOutputFormatter` | SelectCharacterEncoding, WriteAsync, WriteResponseBodyAsync |
| `XmlDataContractSerializerInputFormatter` | ReadRequestBodyAsync |
| `XmlDataContractSerializerOutputFormatter` | CreateXmlWriter, WriteResponseBodyAsync |
| `XmlSerializerInputFormatter` | ReadRequestBodyAsync |
| `XmlSerializerOutputFormatter` | CreateXmlWriter, WriteResponseBodyAsync |

## Microsoft.AspNetCore.Mvc.Formatters.Xml

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.mvc.formatters.xml?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `DelegatingEnumerable<TWrapped, TDeclared>` | Add, GetEnumerator |
| `DelegatingEnumerator<TWrapped, TDeclared>` | Dispose, MoveNext, Reset |
| `EnumerableWrapperProviderFactory` | GetProvider |
| `EnumerableWrapperProvider` | Wrap |
| `IUnwrappable` | Unwrap |
| `IWrapperProviderFactory` | GetProvider |
| `IWrapperProvider` | Wrap |
| `MvcXmlOptions` |  |
| `ProblemDetailsWrapper` | GetSchema, ReadXml, WriteXml |
| `SerializableErrorWrapperProviderFactory` | GetProvider |
| `SerializableErrorWrapperProvider` | Wrap |
| `SerializableErrorWrapper` | GetSchema, ReadXml, Unwrap, WriteXml |
| `ValidationProblemDetailsWrapper` | WriteXml |
| `WrapperProviderContext` |  |
| `WrapperProviderFactoriesExtensions` | GetWrapperProvider |

## Microsoft.AspNetCore.Mvc.Infrastructure

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.mvc.infrastructure?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `ActionContextAccessor` |  |
| `ActionDescriptorCollectionProvider` | GetChangeToken |
| `ActionDescriptorCollection` |  |
| `ActionResultObjectValueAttribute` |  |
| `ActionResultStatusCodeAttribute` |  |
| `AmbiguousActionException` |  |
| `CompatibilitySwitch<TValue>` |  |
| `ConfigureCompatibilityOptions<TOptions>` | PostConfigure |
| `ContentResultExecutor` | ExecuteAsync |
| `DefaultOutputFormatterSelector` | SelectFormatter |
| `DefaultProblemDetailsFactory` | CreateProblemDetails, CreateValidationProblemDetails |
| `DefaultStatusCodeAttribute` |  |
| `FileContentResultExecutor` | ExecuteAsync |
| `FileResultExecutorBase` |  |
| `FileStreamResultExecutor` | ExecuteAsync |
| `IActionContextAccessor` |  |
| `IActionDescriptorChangeProvider` | GetChangeToken |
| `IActionDescriptorCollectionProvider` |  |
| `IActionInvokerFactory` | CreateInvoker |
| `IActionResultExecutor<TResult>` | ExecuteAsync |
| `IActionResultTypeMapper` | Convert, GetResultDataType |
| `IActionSelector` | SelectBestCandidate, SelectCandidates |
| `IApiBehaviorMetadata` |  |
| `IClientErrorActionResult` |  |
| `IClientErrorFactory` | GetClientError |
| `ICompatibilitySwitch` |  |
| `IConvertToActionResult` | Convert |
| `IHttpRequestStreamReaderFactory` | CreateReader |
| `IHttpResponseStreamWriterFactory` | CreateWriter |
| `IParameterInfoParameterDescriptor` |  |
| `IPropertyInfoParameterDescriptor` |  |
| `IStatusCodeActionResult` |  |
| `LocalRedirectResultExecutor` | ExecuteAsync |
| `ModelStateInvalidFilter` | OnActionExecuted, OnActionExecuting |
| `MvcCompatibilityOptions` |  |
| `ObjectResultExecutor` | ExecuteAsync |
| `OutputFormatterSelector` | SelectFormatter |
| `PhysicalFileResultExecutor` | ExecuteAsync |
| `ProblemDetailsFactory` | CreateProblemDetails, CreateValidationProblemDetails |
| `RedirectResultExecutor` | ExecuteAsync |
| `RedirectToActionResultExecutor` | ExecuteAsync |
| `RedirectToPageResultExecutor` | ExecuteAsync |
| `RedirectToRouteResultExecutor` | ExecuteAsync |
| `VirtualFileResultExecutor` | ExecuteAsync |

## Microsoft.AspNetCore.Mvc.Localization

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.mvc.localization?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `HtmlLocalizer<TResource>` | GetAllStrings, GetString |
| `HtmlLocalizerExtensions` | GetAllStrings, GetHtml |
| `HtmlLocalizerFactory` | Create |
| `HtmlLocalizer` | GetAllStrings, GetString |
| `IHtmlLocalizer<TResource>` |  |
| `IHtmlLocalizerFactory` | Create |
| `IHtmlLocalizer` | GetAllStrings, GetString |
| `IViewLocalizer` |  |
| `LocalizedHtmlString` | WriteTo |
| `ViewLocalizer` | Contextualize, GetAllStrings, GetString |

## Microsoft.AspNetCore.Mvc.ModelBinding

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.mvc.modelbinding?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `BindNeverAttribute` |  |
| `BindRequiredAttribute` |  |
| `BindingBehaviorAttribute` |  |
| `BindingBehavior` |  |
| `BindingInfo` | GetBindingInfo, TryApplyBindingInfo |
| `BindingSourceValueProvider` | ContainsPrefix, Filter, GetValue |
| `BindingSource` | CanAcceptDataFrom, Equals, GetHashCode |
| `CompositeBindingSource` | CanAcceptDataFrom, Create |
| `CompositeValueProvider` | ContainsPrefix, CreateAsync, Filter, GetKeysFromPrefix, GetValue |
| `DefaultModelBindingContext` | CreateBindingContext, EnterNestedScope |
| `DefaultPropertyFilterProvider<TModel>` |  |
| `EmptyBodyBehavior` |  |
| `EmptyModelMetadataProvider` |  |
| `EnumGroupAndName` |  |
| `FormFileValueProviderFactory` | CreateValueProviderAsync |
| `FormFileValueProvider` | ContainsPrefix, GetValue |
| `FormValueProviderFactory` | CreateValueProviderAsync |
| `FormValueProvider` | ContainsPrefix, GetKeysFromPrefix, GetValue |
| `IBinderTypeProviderMetadata` |  |
| `IBindingSourceMetadata` |  |
| `IBindingSourceValueProvider` | Filter |
| `ICollectionModelBinder` | CanCreateInstance |
| `IEnumerableValueProvider` | GetKeysFromPrefix |
| `IKeyRewriterValueProvider` | Filter |
| `IModelBinderFactory` | CreateBinder |
| `IModelBinderProvider` | GetBinder |
| `IModelBinder` | BindModelAsync |
| `IModelMetadataProvider` | GetMetadataForProperties, GetMetadataForType |
| `IModelNameProvider` |  |
| `IPropertyFilterProvider` |  |
| `IRequestPredicateProvider` |  |
| `IValueProviderFactory` | CreateValueProviderAsync |
| `IValueProvider` | ContainsPrefix, GetValue |
| `JQueryFormValueProviderFactory` | CreateValueProviderAsync |
| `JQueryFormValueProvider` | GetValue |
| `JQueryQueryStringValueProviderFactory` | CreateValueProviderAsync |
| `JQueryQueryStringValueProvider` |  |
| `JQueryValueProvider` | ContainsPrefix, Filter, GetKeysFromPrefix, GetValue |
| `ModelAttributes` | GetAttributesForParameter, GetAttributesForProperty, GetAttributesForType |
| `ModelBinderFactoryContext` |  |
| `ModelBinderFactory` | CreateBinder |
| `ModelBinderProviderContext` | CreateBinder |
| `ModelBinderProviderExtensions` | RemoveType |
| `ModelBindingContext.NestedScope` | Dispose |
| `ModelBindingContext` | EnterNestedScope |
| `ModelBindingResult` | Equals, Failed, GetHashCode, Success, ToString |
| `ModelErrorCollection` | Add |
| `ModelError` |  |
| `ModelMetadataProviderExtensions` | GetMetadataForProperty |
| `ModelMetadataProvider` | GetMetadataForConstructor, GetMetadataForParameter, GetMetadataForProperties, GetMetadataForProperty, GetMetadataForType |
| `ModelMetadata` | Equals, GetDisplayName, GetHashCode, GetMetadataForProperties, GetMetadataForType |
| `ModelNames` | CreateIndexModelName, CreatePropertyModelName |
| `ModelPropertyCollection` |  |
| `ModelStateDictionary.Enumerator` | Dispose, MoveNext, Reset |
| `ModelStateDictionary.KeyEnumerable` | GetEnumerator |
| `ModelStateDictionary.KeyEnumerator` | Dispose, MoveNext, Reset |
| `ModelStateDictionary.PrefixEnumerable` | GetEnumerator |
| `ModelStateDictionary.ValueEnumerable` | GetEnumerator |
| `ModelStateDictionary.ValueEnumerator` | Dispose, MoveNext, Reset |
| `ModelStateDictionaryExtensions` | AddModelError, Remove, RemoveAll, TryAddModelException |
| `ModelStateDictionary` | AddModelError, Clear, ClearValidationState, ContainsKey, FindKeysWithPrefix, GetEnumerator, GetFieldValidationState, GetValidationState, MarkFieldSkipped, MarkFieldValid, Merge, Remove, SetModelValue, StartsWithPrefix, TryAddModelError, TryAddModelException, TryGetValue |
| `ModelStateEntry` | GetModelStateForProperty |
| `ModelValidationState` |  |
| `ObjectModelValidator` | GetValidationVisitor, Validate |
| `ParameterBinder` | BindModelAsync |
| `PrefixContainer` | ContainsPrefix, GetKeysFromPrefix |
| `QueryStringValueProviderFactory` | CreateValueProviderAsync |
| `QueryStringValueProvider` | ContainsPrefix, GetKeysFromPrefix, GetValue |
| `RouteValueProviderFactory` | CreateValueProviderAsync |
| `RouteValueProvider` | ContainsPrefix, GetValue |
| `SuppressChildValidationMetadataProvider` | CreateValidationMetadata |
| `TooManyModelErrorsException` |  |
| `UnsupportedContentTypeException` |  |
| `UnsupportedContentTypeFilter` | OnActionExecuted, OnActionExecuting |
| `ValueProviderException` |  |
| `ValueProviderFactoryContext` |  |
| `ValueProviderFactoryExtensions` | RemoveType |
| `ValueProviderResult` | Equals, GetEnumerator, GetHashCode, ToString |

## Microsoft.AspNetCore.Mvc.ModelBinding.Binders

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.mvc.modelbinding.binders?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `ArrayModelBinder<TElement>` | CanCreateInstance |
| `ArrayModelBinderProvider` | GetBinder |
| `BinderTypeModelBinderProvider` | GetBinder |
| `BinderTypeModelBinder` | BindModelAsync |
| `BodyModelBinderProvider` | GetBinder |
| `BodyModelBinder` | BindModelAsync |
| `ByteArrayModelBinderProvider` | GetBinder |
| `ByteArrayModelBinder` | BindModelAsync |
| `CancellationTokenModelBinderProvider` | GetBinder |
| `CancellationTokenModelBinder` | BindModelAsync |
| `CollectionModelBinder<TElement>` | BindModelAsync, CanCreateInstance |
| `CollectionModelBinderProvider` | GetBinder |
| `ComplexObjectModelBinderProvider` | GetBinder |
| `ComplexObjectModelBinder` | BindModelAsync |
| `ComplexTypeModelBinderProvider` | GetBinder |
| `ComplexTypeModelBinder` | BindModelAsync |
| `DateTimeModelBinderProvider` | GetBinder |
| `DateTimeModelBinder` | BindModelAsync |
| `DecimalModelBinder` | BindModelAsync |
| `DictionaryModelBinder<TKey, TValue>` | BindModelAsync, CanCreateInstance |
| `DictionaryModelBinderProvider` | GetBinder |
| `DoubleModelBinder` | BindModelAsync |
| `EnumTypeModelBinderProvider` | GetBinder |
| `EnumTypeModelBinder` |  |
| `FloatModelBinder` | BindModelAsync |
| `FloatingPointTypeModelBinderProvider` | GetBinder |
| `FormCollectionModelBinderProvider` | GetBinder |
| `FormCollectionModelBinder` | BindModelAsync |
| `FormFileModelBinderProvider` | GetBinder |
| `FormFileModelBinder` | BindModelAsync |
| `HeaderModelBinderProvider` | GetBinder |
| `HeaderModelBinder` | BindModelAsync |
| `KeyValuePairModelBinder<TKey, TValue>` | BindModelAsync |
| `KeyValuePairModelBinderProvider` | GetBinder |
| `ServicesModelBinderProvider` | GetBinder |
| `ServicesModelBinder` | BindModelAsync |
| `SimpleTypeModelBinderProvider` | GetBinder |
| `SimpleTypeModelBinder` | BindModelAsync |
| `TryParseModelBinderProvider` | GetBinder |

## Microsoft.AspNetCore.Mvc.ModelBinding.Metadata

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.mvc.modelbinding.metadata?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `BindingMetadataProviderContext` |  |
| `BindingMetadata` |  |
| `BindingSourceMetadataProvider` | CreateBindingMetadata |
| `DataMemberRequiredBindingMetadataProvider` | CreateBindingMetadata |
| `DefaultMetadataDetails` |  |
| `DefaultModelBindingMessageProvider` | SetAttemptedValueIsInvalidAccessor, SetMissingBindRequiredValueAccessor, SetMissingKeyOrValueAccessor, SetMissingRequestBodyRequiredValueAccessor, SetNonPropertyAttemptedValueIsInvalidAccessor, SetNonPropertyUnknownValueIsInvalidAccessor, SetNonPropertyValueMustBeANumberAccessor, SetUnknownValueIsInvalidAccessor, SetValueIsInvalidAccessor, SetValueMustBeANumberAccessor, SetValueMustNotBeNullAccessor |
| `DefaultModelMetadataProvider` | GetMetadataForConstructor, GetMetadataForParameter, GetMetadataForProperties, GetMetadataForProperty, GetMetadataForType |
| `DefaultModelMetadata` | GetMetadataForProperties, GetMetadataForType |
| `DisplayMetadataProviderContext` |  |
| `DisplayMetadata` |  |
| `ExcludeBindingMetadataProvider` | CreateBindingMetadata |
| `IBindingMetadataProvider` | CreateBindingMetadata |
| `ICompositeMetadataDetailsProvider` |  |
| `IDisplayMetadataProvider` | CreateDisplayMetadata |
| `IMetadataDetailsProvider` |  |
| `IValidationMetadataProvider` | CreateValidationMetadata |
| `MetadataDetailsProviderExtensions` | RemoveType |
| `ModelBindingMessageProvider` |  |
| `ModelMetadataIdentity` | Equals, ForConstructor, ForParameter, ForProperty, ForType, GetHashCode |
| `ModelMetadataKind` |  |
| `SystemTextJsonValidationMetadataProvider` | CreateDisplayMetadata, CreateValidationMetadata |
| `ValidationMetadataProviderContext` |  |
| `ValidationMetadata` |  |

## Microsoft.AspNetCore.Mvc.ModelBinding.Validation

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.mvc.modelbinding.validation?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `ClientModelValidationContext` |  |
| `ClientValidatorCache` | GetValidators |
| `ClientValidatorItem` |  |
| `ClientValidatorProviderContext` |  |
| `CompositeClientModelValidatorProvider` | CreateValidators |
| `CompositeModelValidatorProvider` | CreateValidators |
| `IClientModelValidatorProvider` | CreateValidators |
| `IClientModelValidator` | AddValidation |
| `IMetadataBasedModelValidatorProvider` | HasValidators |
| `IModelValidatorProvider` | CreateValidators |
| `IModelValidator` | Validate |
| `IObjectModelValidator` | Validate |
| `IPropertyValidationFilter` | ShouldValidateEntry |
| `IValidationStrategy` | GetChildren |
| `ModelValidationContextBase` |  |
| `ModelValidationContext` |  |
| `ModelValidationResult` |  |
| `ModelValidatorProviderContext` |  |
| `ModelValidatorProviderExtensions` | RemoveType |
| `ValidateNeverAttribute` | ShouldValidateEntry |
| `ValidationEntry` |  |
| `ValidationStateDictionary` | Add, Clear, Contains, ContainsKey, CopyTo, GetEnumerator, Remove, TryGetValue |
| `ValidationStateEntry` |  |
| `ValidationVisitor` | Validate |
| `ValidatorCache` | GetValidators |
| `ValidatorItem` |  |

## Microsoft.AspNetCore.Mvc.Razor

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.mvc.razor?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `HelperResult` | WriteTo |
| `IRazorPageActivator` | Activate |
| `IRazorPageFactoryProvider` | CreateFactory |
| `IRazorPage` | EnsureRenderedBodyOrSections, ExecuteAsync |
| `IRazorViewEngine` | FindPage, GetAbsolutePath, GetPage |
| `ITagHelperActivator` | Create |
| `ITagHelperFactory` | CreateTagHelper |
| `ITagHelperInitializer<TTagHelper>` | Initialize |
| `IViewLocationExpander` | ExpandViewLocations, PopulateValues |
| `LanguageViewLocationExpanderFormat` |  |
| `LanguageViewLocationExpander` | ExpandViewLocations, PopulateValues |
| `RazorPage<TModel>` |  |
| `RazorPageActivator` | Activate |
| `RazorPageBase` | AddHtmlAttributeValue, BeginAddHtmlAttributeValues, BeginContext, BeginWriteAttribute, BeginWriteTagHelperAttribute, CreateTagHelper, DefineSection, EndAddHtmlAttributeValues, EndContext, EndTagHelperWritingScope, EndWriteAttribute, EndWriteTagHelperAttribute, EnsureRenderedBodyOrSections, ExecuteAsync, FlushAsync, Href, InvalidTagHelperIndexerAssignment, SetAntiforgeryCookieAndHeader, StartTagHelperWritingScope, Write, WriteAttributeValue, WriteLiteral |
| `RazorPageFactoryResult` |  |
| `RazorPageResult` |  |
| `RazorPage` | BeginContext, DefineSection, EndContext, EnsureRenderedBodyOrSections, IgnoreBody, IgnoreSection, IsSectionDefined, RenderSection, RenderSectionAsync |
| `RazorViewEngineOptions` |  |
| `RazorViewEngine` | FindPage, FindView, GetAbsolutePath, GetNormalizedRouteValue, GetPage, GetView |
| `RazorView` | RenderAsync |
| `RenderAsyncDelegate` | BeginInvoke, EndInvoke |
| `TagHelperInitializer<TTagHelper>` | Initialize |
| `ViewLocationExpanderContext` |  |

## Microsoft.AspNetCore.Mvc.Razor.Compilation

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.mvc.razor.compilation?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `CompiledViewDescriptor` |  |
| `IViewCompilerProvider` | GetCompiler |
| `IViewCompiler` | CompileAsync |
| `RazorViewAttribute` |  |
| `ViewsFeature` |  |

## Microsoft.AspNetCore.Mvc.Razor.Infrastructure

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.mvc.razor.infrastructure?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `TagHelperMemoryCacheProvider` |  |

## Microsoft.AspNetCore.Mvc.Razor.Internal

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.mvc.razor.internal?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `RazorInjectAttribute` |  |

## Microsoft.AspNetCore.Mvc.Razor.TagHelpers

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.mvc.razor.taghelpers?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `BodyTagHelper` |  |
| `HeadTagHelper` |  |
| `ITagHelperComponentManager` |  |
| `ITagHelperComponentPropertyActivator` | Activate |
| `TagHelperComponentTagHelper` | Init, ProcessAsync |
| `TagHelperFeatureProvider` | PopulateFeature |
| `TagHelperFeature` |  |
| `UrlResolutionTagHelper` | Process |

## Microsoft.AspNetCore.Mvc.RazorPages

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.mvc.razorpages?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `CompiledPageActionDescriptor` |  |
| `IPageActivatorProvider` | CreateActivator, CreateAsyncReleaser, CreateReleaser |
| `IPageFactoryProvider` | CreateAsyncPageDisposer, CreatePageDisposer, CreatePageFactory |
| `IPageModelActivatorProvider` | CreateActivator, CreateAsyncReleaser, CreateReleaser |
| `IPageModelFactoryProvider` | CreateAsyncModelDisposer, CreateModelDisposer, CreateModelFactory |
| `NonHandlerAttribute` |  |
| `PageActionDescriptor` |  |
| `PageBase` | BadRequest, BeginContext, Challenge, Content, EndContext, EnsureRenderedBodyOrSections, File, Forbid, LocalRedirect, LocalRedirectPermanent, LocalRedirectPermanentPreserveMethod, LocalRedirectPreserveMethod, NotFound, Page, Partial, PhysicalFile, Redirect, RedirectPermanent, RedirectPermanentPreserveMethod, RedirectPreserveMethod, RedirectToAction, RedirectToActionPermanent, RedirectToActionPermanentPreserveMethod, RedirectToActionPreserveMethod, RedirectToPage, RedirectToPagePermanent, RedirectToPagePermanentPreserveMethod, RedirectToPagePreserveMethod, RedirectToRoute, RedirectToRoutePermanent, RedirectToRoutePermanentPreserveMethod, RedirectToRoutePreserveMethod, SignIn, SignOut, StatusCode, TryUpdateModelAsync, TryValidateModel, Unauthorized, ViewComponent |
| `PageContextAttribute` |  |
| `PageContext` |  |
| `PageModel` | BadRequest, Challenge, Content, File, Forbid, LocalRedirect, LocalRedirectPermanent, LocalRedirectPermanentPreserveMethod, LocalRedirectPreserveMethod, NotFound, OnPageHandlerExecuted, OnPageHandlerExecuting, OnPageHandlerExecutionAsync, OnPageHandlerSelected, OnPageHandlerSelectionAsync, Page, Partial, PhysicalFile, RedirectPermanent, RedirectPermanentPreserveMethod, RedirectPreserveMethod, RedirectToAction, RedirectToActionPermanent, RedirectToActionPermanentPreserveMethod, RedirectToActionPreserveMethod, RedirectToPage, RedirectToPagePermanent, RedirectToPagePermanentPreserveMethod, RedirectToPagePreserveMethod, RedirectToRoute, RedirectToRoutePermanent, RedirectToRoutePermanentPreserveMethod, RedirectToRoutePreserveMethod, SignIn, SignOut, StatusCode, TryValidateModel, Unauthorized, ViewComponent |
| `PageResult` | ExecuteResultAsync |
| `Page` |  |
| `RazorPagesOptions` |  |

## Microsoft.AspNetCore.Mvc.RazorPages.Infrastructure

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.mvc.razorpages.infrastructure?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `CompiledPageActionDescriptorProvider` | OnProvidersExecuted, OnProvidersExecuting |
| `HandlerMethodDescriptor` |  |
| `HandlerParameterDescriptor` |  |
| `IPageHandlerMethodSelector` | Select |
| `IPageLoader` | Load |
| `PageActionDescriptorProvider` | OnProvidersExecuted, OnProvidersExecuting |
| `PageBoundPropertyDescriptor` |  |
| `PageLoader` | LoadAsync |
| `PageModelAttribute` |  |
| `PageResultExecutor` | ExecuteAsync |
| `PageViewLocationExpander` | ExpandViewLocations, PopulateValues |
| `RazorPageAdapter` | EnsureRenderedBodyOrSections, ExecuteAsync |
| `RazorPageAttribute` |  |
| `ServiceBasedPageModelActivatorProvider` | CreateActivator, CreateReleaser |

## Microsoft.AspNetCore.Mvc.Rendering

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.mvc.rendering?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `CheckBoxHiddenInputRenderMode` |  |
| `FormInputRenderMode` |  |
| `FormMethod` |  |
| `Html5DateRenderingMode` |  |
| `HtmlHelperComponentExtensions` | RenderComponentAsync |
| `HtmlHelperDisplayExtensions` | Display, DisplayFor, DisplayForModel |
| `HtmlHelperDisplayNameExtensions` | DisplayNameFor, DisplayNameForModel |
| `HtmlHelperEditorExtensions` | Editor, EditorFor, EditorForModel |
| `HtmlHelperFormExtensions` | BeginForm, BeginRouteForm |
| `HtmlHelperInputExtensions` | CheckBox, CheckBoxFor, Hidden, HiddenFor, Password, PasswordFor, RadioButton, RadioButtonFor, TextArea, TextAreaFor, TextBox, TextBoxFor |
| `HtmlHelperLabelExtensions` | Label, LabelFor, LabelForModel |
| `HtmlHelperLinkExtensions` | ActionLink, RouteLink |
| `HtmlHelperNameExtensions` | IdForModel, NameForModel |
| `HtmlHelperPartialExtensions` | Partial, PartialAsync, RenderPartial, RenderPartialAsync |
| `HtmlHelperSelectExtensions` | DropDownList, DropDownListFor, ListBox, ListBoxFor |
| `HtmlHelperValidationExtensions` | ValidationMessage, ValidationMessageFor, ValidationSummary |
| `HtmlHelperValueExtensions` | Value, ValueFor, ValueForModel |
| `IHtmlHelper<TModel>` | CheckBoxFor, DisplayFor, DisplayNameFor, DisplayNameForInnerType, DisplayTextFor, DropDownListFor, EditorFor, Encode, HiddenFor, IdFor, LabelFor, ListBoxFor, NameFor, PasswordFor, RadioButtonFor, Raw, TextAreaFor, TextBoxFor, ValidationMessageFor, ValueFor |
| `IHtmlHelper` | ActionLink, AntiForgeryToken, BeginForm, BeginRouteForm, CheckBox, Display, DisplayName, DisplayText, DropDownList, Editor, Encode, EndForm, FormatValue, GenerateIdFromName, GetEnumSelectList, Hidden, Id, Label, ListBox, Name, PartialAsync, Password, RadioButton, Raw, RenderPartialAsync, RouteLink, TextArea, TextBox, ValidationMessage, ValidationSummary, Value |
| `IJsonHelper` | Serialize |
| `MultiSelectList` | GetEnumerator |
| `MvcForm` | Dispose, EndForm |
| `RenderMode` |  |
| `SelectListGroup` |  |
| `SelectListItem` |  |
| `SelectList` |  |
| `TagBuilder` | AddCssClass, CreateSanitizedId, GenerateId, MergeAttribute, MergeAttributes, RenderBody, RenderEndTag, RenderSelfClosingTag, RenderStartTag, WriteTo |
| `TagRenderMode` |  |
| `ValidationSummary` |  |
| `ViewComponentHelperExtensions` | InvokeAsync |
| `ViewContext` | GetFormContextForClientValidation |

## Microsoft.AspNetCore.Mvc.Routing

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.mvc.routing?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `AttributeRouteInfo` |  |
| `DynamicRouteValueTransformer` | FilterAsync, TransformAsync |
| `HttpMethodAttribute` |  |
| `IActionHttpMethodProvider` |  |
| `IRouteTemplateProvider` |  |
| `IRouteValueProvider` |  |
| `IUrlHelperFactory` | GetUrlHelper |
| `KnownRouteValueConstraint` | Match |
| `RouteValueAttribute` |  |
| `UrlActionContext` |  |
| `UrlHelperBase` | Action, Content, IsLocalUrl, Link, RouteUrl |
| `UrlHelperFactory` | GetUrlHelper |
| `UrlHelper` | Action, RouteUrl |
| `UrlRouteContext` |  |

## Microsoft.AspNetCore.Mvc.TagHelpers

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.mvc.taghelpers?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `AnchorTagHelper` | Process |
| `CacheTagHelperBase` |  |
| `CacheTagHelperMemoryCacheFactory` |  |
| `CacheTagHelperOptions` |  |
| `CacheTagHelper` | ProcessAsync |
| `ComponentTagHelper` | ProcessAsync |
| `DistributedCacheTagHelper` | ProcessAsync |
| `EnvironmentTagHelper` | Process |
| `FormActionTagHelper` | Process |
| `FormTagHelper` | Process |
| `GlobbingUrlBuilder` | BuildUrlList |
| `ImageTagHelper` | Process |
| `InputTagHelper` | Process |
| `LabelTagHelper` | ProcessAsync |
| `LinkTagHelper` | Process |
| `OptionTagHelper` | ProcessAsync |
| `PartialTagHelper` | ProcessAsync |
| `PersistComponentStateTagHelper` | ProcessAsync |
| `PersistenceMode` |  |
| `RenderAtEndOfFormTagHelper` | Init, ProcessAsync |
| `ScriptTagHelper` | ProcessAsync |
| `SelectTagHelper` | Init, Process |
| `TagHelperOutputExtensions` | AddClass, CopyHtmlAttribute, MergeAttributes, RemoveClass, RemoveRange |
| `TextAreaTagHelper` | Process |
| `ValidationMessageTagHelper` | ProcessAsync |
| `ValidationSummaryTagHelper` | Process |

## Microsoft.AspNetCore.Mvc.TagHelpers.Cache

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.mvc.taghelpers.cache?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `CacheTagKey` | Equals, GenerateHashedKey, GenerateKey, GetHashCode |
| `DistributedCacheTagHelperFormatter` | DeserializeAsync, SerializeAsync |
| `DistributedCacheTagHelperFormattingContext` |  |
| `DistributedCacheTagHelperService` | ProcessContentAsync |
| `DistributedCacheTagHelperStorage` | GetAsync, SetAsync |
| `IDistributedCacheTagHelperFormatter` | DeserializeAsync, SerializeAsync |
| `IDistributedCacheTagHelperService` | ProcessContentAsync |
| `IDistributedCacheTagHelperStorage` | GetAsync, SetAsync |

## Microsoft.AspNetCore.Mvc.ViewComponents

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.mvc.viewcomponents?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `ContentViewComponentResult` | Execute, ExecuteAsync |
| `DefaultViewComponentDescriptorCollectionProvider` |  |
| `DefaultViewComponentDescriptorProvider` | GetViewComponents |
| `DefaultViewComponentFactory` | CreateViewComponent, ReleaseViewComponent, ReleaseViewComponentAsync |
| `DefaultViewComponentHelper` | Contextualize, InvokeAsync |
| `DefaultViewComponentSelector` | SelectComponent |
| `HtmlContentViewComponentResult` | Execute, ExecuteAsync |
| `IViewComponentActivator` | Create, Release, ReleaseAsync |
| `IViewComponentDescriptorCollectionProvider` |  |
| `IViewComponentDescriptorProvider` | GetViewComponents |
| `IViewComponentFactory` | CreateViewComponent, ReleaseViewComponent, ReleaseViewComponentAsync |
| `IViewComponentInvokerFactory` | CreateInstance |
| `IViewComponentInvoker` | InvokeAsync |
| `IViewComponentSelector` | SelectComponent |
| `ServiceBasedViewComponentActivator` | Create, Release |
| `ViewComponentContextAttribute` |  |
| `ViewComponentContext` |  |
| `ViewComponentConventions` | GetComponentFullName, GetComponentName, IsComponent |
| `ViewComponentDescriptorCollection` |  |
| `ViewComponentDescriptor` |  |
| `ViewComponentFeatureProvider` | PopulateFeature |
| `ViewComponentFeature` |  |
| `ViewViewComponentResult` | Execute, ExecuteAsync |

## Microsoft.AspNetCore.Mvc.ViewEngines

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.mvc.viewengines?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `CompositeViewEngine` | FindView, GetView |
| `ICompositeViewEngine` |  |
| `IViewEngine` | FindView, GetView |
| `IView` | RenderAsync |
| `ViewEngineResult` | EnsureSuccessful, Found, NotFound |

## Microsoft.AspNetCore.Mvc.ViewFeatures

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.mvc.viewfeatures?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `AntiforgeryExtensions` | GetHtml |
| `AttributeDictionary.Enumerator` | Dispose, MoveNext, Reset |
| `AttributeDictionary` | Add, Clear, Contains, ContainsKey, CopyTo, GetEnumerator, Remove, TryGetValue |
| `CookieTempDataProvider` | LoadTempData, SaveTempData |
| `DefaultHtmlGeneratorExtensions` | GenerateForm, GenerateRouteForm |
| `DefaultHtmlGenerator` | Encode, FormatValue, GenerateActionLink, GenerateAntiforgery, GenerateCheckBox, GenerateForm, GenerateGroupsAndOptions, GenerateHidden, GenerateHiddenForCheckbox, GenerateLabel, GeneratePageForm, GeneratePageLink, GeneratePassword, GenerateRadioButton, GenerateRouteForm, GenerateRouteLink, GenerateSelect, GenerateTextArea, GenerateTextBox, GenerateValidationMessage, GenerateValidationSummary, GetCurrentValues |
| `DefaultValidationHtmlAttributeProvider` | AddValidationAttributes |
| `FormContext` | RenderedField |
| `HtmlHelper<TModel>` | CheckBoxFor, Contextualize, DisplayFor, DisplayNameFor, DisplayNameForInnerType, DisplayTextFor, DropDownListFor, EditorFor, HiddenFor, IdFor, LabelFor, ListBoxFor, NameFor, PasswordFor, RadioButtonFor, TextAreaFor, TextBoxFor, ValidationMessageFor, ValueFor |
| `HtmlHelperOptions` |  |
| `HtmlHelper` | ActionLink, AnonymousObjectToHtmlAttributes, AntiForgeryToken, BeginForm, BeginRouteForm, CheckBox, Contextualize, Display, DisplayName, DisplayText, DropDownList, Editor, Encode, EndForm, FormatValue, GenerateIdFromName, GetEnumSelectList, GetFormMethodString, Hidden, Id, Label, ListBox, Name, ObjectToDictionary, PartialAsync, Password, RadioButton, Raw, RenderPartialAsync, RouteLink, TextArea, TextBox, ValidationMessage, ValidationSummary, Value |
| `IAntiforgeryPolicy` |  |
| `IFileVersionProvider` | AddFileVersionToPath |
| `IHtmlGenerator` | Encode, FormatValue, GenerateActionLink, GenerateAntiforgery, GenerateCheckBox, GenerateForm, GenerateGroupsAndOptions, GenerateHidden, GenerateHiddenForCheckbox, GenerateLabel, GeneratePageForm, GeneratePageLink, GeneratePassword, GenerateRadioButton, GenerateRouteForm, GenerateRouteLink, GenerateSelect, GenerateTextArea, GenerateTextBox, GenerateValidationMessage, GenerateValidationSummary, GetCurrentValues |
| `IKeepTempDataResult` |  |
| `IModelExpressionProvider` | CreateModelExpression |
| `ITempDataDictionaryFactory` | GetTempData |
| `ITempDataDictionary` | Keep, Load, Peek, Save |
| `ITempDataProvider` | LoadTempData, SaveTempData |
| `IViewContextAware` | Contextualize |
| `InputType` |  |
| `ModelExplorerExtensions` | GetSimpleDisplayText |
| `ModelExplorer` | GetExplorerForExpression, GetExplorerForModel, GetExplorerForProperty |
| `ModelExpressionProvider` | CreateModelExpression, GetExpressionText |
| `ModelExpression` |  |
| `ModelMetadataProviderExtensions` | GetModelExplorerForType |
| `PartialViewResultExecutor` | ExecuteAsync, FindView |
| `SaveTempDataAttribute` | CreateInstance |
| `SessionStateTempDataProvider` | LoadTempData, SaveTempData |
| `StringHtmlContent` | WriteTo |
| `TempDataDictionaryFactory` | GetTempData |
| `TempDataDictionary` | Add, Clear, ContainsKey, ContainsValue, GetEnumerator, Keep, Load, Peek, Remove, Save, TryGetValue |
| `TemplateInfo` | AddVisited, GetFullHtmlFieldName, Visited |
| `TryGetValueDelegate` | BeginInvoke, EndInvoke |
| `TryGetValueProvider` | CreateInstance |
| `ValidationHtmlAttributeProvider` | AddAndTrackValidationAttributes, AddValidationAttributes |
| `ViewComponentResultExecutor` | ExecuteAsync |
| `ViewContextAttribute` |  |
| `ViewDataDictionary<TModel>` |  |
| `ViewDataDictionaryAttribute` |  |
| `ViewDataDictionaryControllerPropertyActivator` | Activate, GetActivatorDelegate |
| `ViewDataDictionary` | Add, Clear, Contains, ContainsKey, CopyTo, Eval, FormatValue, GetViewDataInfo, Remove, TryGetValue |
| `ViewDataEvaluator` | Eval |
| `ViewDataInfo` |  |
| `ViewExecutor` | ExecuteAsync |
| `ViewResultExecutor` | ExecuteAsync, FindView |

## Microsoft.AspNetCore.Mvc.ViewFeatures.Buffers

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.mvc.viewfeatures.buffers?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `IViewBufferScope` | CreateWriter, GetPage, ReturnSegment |
| `ViewBufferValue` |  |

## Microsoft.AspNetCore.Mvc.ViewFeatures.Infrastructure

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.mvc.viewfeatures.infrastructure?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `TempDataSerializer` | CanSerializeType, Deserialize, Serialize |

## Microsoft.AspNetCore.OutputCaching

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.outputcaching?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `CacheVaryByRules` |  |
| `IOutputCacheBufferStore` | SetAsync, TryGetAsync |
| `IOutputCacheFeature` |  |
| `IOutputCachePolicy` | CacheRequestAsync, ServeFromCacheAsync, ServeResponseAsync |
| `IOutputCacheStore` | EvictByTagAsync, GetAsync, SetAsync |
| `OutputCacheAttribute` |  |
| `OutputCacheContext` |  |
| `OutputCacheOptions` | AddBasePolicy, AddPolicy |
| `OutputCachePolicyBuilder` | AddPolicy, Cache, Expire, NoCache, SetCacheKeyPrefix, SetLocking, SetVaryByHeader, SetVaryByHost, SetVaryByQuery, SetVaryByRouteValue, Tag, VaryByValue, With |

## Microsoft.AspNetCore.RateLimiting

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.ratelimiting?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `DisableRateLimitingAttribute` |  |
| `EnableRateLimitingAttribute` |  |
| `IRateLimiterPolicy<TPartitionKey>` | GetPartition |
| `OnRejectedContext` |  |
| `RateLimiterOptionsExtensions` | AddConcurrencyLimiter, AddFixedWindowLimiter, AddSlidingWindowLimiter, AddTokenBucketLimiter |
| `RateLimiterOptions` | AddPolicy |

## Microsoft.AspNetCore.Razor.Hosting

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.razor.hosting?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `IRazorSourceChecksumMetadata` |  |
| `RazorCompiledItemAttribute` |  |
| `RazorCompiledItemExtensions` | GetChecksumMetadata |
| `RazorCompiledItemLoader` | LoadItems |
| `RazorCompiledItemMetadataAttribute` |  |
| `RazorCompiledItem` |  |
| `RazorConfigurationNameAttribute` |  |
| `RazorExtensionAssemblyNameAttribute` |  |
| `RazorLanguageVersionAttribute` |  |
| `RazorSourceChecksumAttribute` |  |

## Microsoft.AspNetCore.Razor.Runtime.TagHelpers

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.razor.runtime.taghelpers?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `TagHelperExecutionContext` | Add, AddHtmlAttribute, AddTagHelperAttribute, Reinitialize, SetOutputContentAsync |
| `TagHelperRunner` | RunAsync |
| `TagHelperScopeManager` | Begin, End |

## Microsoft.AspNetCore.Razor.TagHelpers

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.razor.taghelpers?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `DefaultTagHelperContent` | Append, AppendHtml, Clear, CopyTo, GetContent, MoveTo, Reinitialize, WriteTo |
| `HtmlAttributeNameAttribute` |  |
| `HtmlAttributeNotBoundAttribute` |  |
| `HtmlAttributeValueStyle` |  |
| `HtmlTargetElementAttribute` |  |
| `ITagHelperComponent` | Init, ProcessAsync |
| `ITagHelper` |  |
| `NullHtmlEncoder` | Encode, FindFirstCharacterToEncode, TryEncodeUnicodeScalar, WillEncode |
| `OutputElementHintAttribute` |  |
| `ReadOnlyTagHelperAttributeList` | ContainsName, IndexOfName, TryGetAttribute, TryGetAttributes |
| `RestrictChildrenAttribute` |  |
| `TagHelperAttributeList` | Add, Clear, Insert, Remove, RemoveAll, RemoveAt, SetAttribute |
| `TagHelperAttribute` | CopyTo, Equals, GetHashCode, MoveTo, WriteTo |
| `TagHelperComponent` | Init, Process, ProcessAsync |
| `TagHelperContent` | Append, AppendFormat, AppendHtml, Clear, CopyTo, GetContent, MoveTo, Reinitialize, SetContent, SetHtmlContent, WriteTo |
| `TagHelperContext` | Reinitialize |
| `TagHelperOutput` | GetChildContentAsync, Reinitialize, SuppressOutput, WriteTo |
| `TagHelper` | Init, Process, ProcessAsync |
| `TagMode` |  |
| `TagStructure` |  |

## Microsoft.AspNetCore.RequestDecompression

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.requestdecompression?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `IDecompressionProvider` | GetDecompressionStream |
| `IRequestDecompressionProvider` | GetDecompressionStream |
| `RequestDecompressionOptions` |  |

## Microsoft.AspNetCore.ResponseCaching

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.responsecaching?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `IResponseCachingFeature` |  |
| `ResponseCachingFeature` |  |
| `ResponseCachingMiddleware` | Invoke |
| `ResponseCachingOptions` |  |

## Microsoft.AspNetCore.ResponseCompression

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.responsecompression?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `BrotliCompressionProviderOptions` |  |
| `BrotliCompressionProvider` | CreateStream |
| `CompressionProviderCollection` | Add |
| `GzipCompressionProviderOptions` |  |
| `GzipCompressionProvider` | CreateStream |
| `ICompressionProvider` | CreateStream |
| `IResponseCompressionProvider` | CheckRequestAcceptsCompression, GetCompressionProvider, ShouldCompressResponse |
| `ResponseCompressionDefaults` |  |
| `ResponseCompressionMiddleware` | Invoke |
| `ResponseCompressionOptions` |  |
| `ResponseCompressionProvider` | CheckRequestAcceptsCompression, GetCompressionProvider, ShouldCompressResponse |

## Microsoft.AspNetCore.Rewrite

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.rewrite?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `ApacheModRewriteOptionsExtensions` | AddApacheModRewrite |
| `IISUrlRewriteOptionsExtensions` | AddIISUrlRewrite |
| `IRule` | ApplyRule |
| `RewriteContext` |  |
| `RewriteMiddleware` | Invoke |
| `RewriteOptionsExtensions` | Add, AddRedirect, AddRedirectToHttps, AddRedirectToHttpsPermanent, AddRedirectToNonWww, AddRedirectToNonWwwPermanent, AddRedirectToWww, AddRedirectToWwwPermanent, AddRewrite |
| `RewriteOptions` |  |
| `RuleResult` |  |

## Microsoft.AspNetCore.Routing

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.routing?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `CompositeEndpointDataSource` | Dispose, GetChangeToken, GetGroupedEndpoints |
| `ContentEncodingMetadata` |  |
| `ControllerLinkGeneratorExtensions` | GetPathByAction, GetUriByAction |
| `DataTokensMetadata` | ToString |
| `DefaultEndpointDataSource` | GetChangeToken |
| `DefaultInlineConstraintResolver` | ResolveConstraint |
| `EndpointDataSource` | GetChangeToken, GetGroupedEndpoints |
| `EndpointGroupNameAttribute` |  |
| `EndpointNameAttribute` |  |
| `EndpointNameMetadata` | ToString |
| `ExcludeFromDescriptionAttribute` | ToString |
| `HostAttribute` | ToString |
| `HttpMethodMetadata` | ToString |
| `IDataTokensMetadata` |  |
| `IDynamicEndpointMetadata` |  |
| `IEndpointAddressScheme<TAddress>` | FindEndpoints |
| `IEndpointGroupNameMetadata` |  |
| `IEndpointNameMetadata` |  |
| `IEndpointRouteBuilder` | CreateApplicationBuilder |
| `IExcludeFromDescriptionMetadata` |  |
| `IHostMetadata` |  |
| `IHttpMethodMetadata` |  |
| `IInlineConstraintResolver` | ResolveConstraint |
| `INamedRouter` |  |
| `IOutboundParameterTransformer` | TransformOutbound |
| `IParameterPolicy` |  |
| `IRouteBuilder` | Build |
| `IRouteCollection` | Add |
| `IRouteConstraint` | Match |
| `IRouteHandler` | GetRequestHandler |
| `IRouteNameMetadata` |  |
| `IRouter` | GetVirtualPath, RouteAsync |
| `IRoutingFeature` |  |
| `ISuppressLinkGenerationMetadata` |  |
| `ISuppressMatchingMetadata` |  |
| `IdentityApiEndpointRouteBuilderExtensions` | MapIdentityApi |
| `InlineRouteParameterParser` | ParseRouteParameter |
| `LinkGeneratorEndpointNameAddressExtensions` | GetPathByName, GetUriByName |
| `LinkGeneratorRouteValuesAddressExtensions` | GetPathByRouteValues, GetUriByRouteValues |
| `LinkGenerator` | GetPathByAddress, GetUriByAddress |
| `LinkOptions` |  |
| `LinkParserEndpointNameAddressExtensions` | ParsePathByEndpointName |
| `LinkParser` | ParsePathByAddress |
| `MatcherPolicy` |  |
| `PageLinkGeneratorExtensions` | GetPathByPage, GetUriByPage |
| `ParameterPolicyFactory` | Create |
| `RequestDelegateRouteBuilderExtensions` | MapDelete, MapGet, MapMiddlewareDelete, MapMiddlewareGet, MapMiddlewarePost, MapMiddlewarePut, MapMiddlewareRoute, MapMiddlewareVerb, MapPost, MapPut, MapRoute, MapVerb |
| `RouteBase` | GetVirtualPath, RouteAsync, ToString |
| `RouteBuilder` | Build |
| `RouteCollection` | Add, GetVirtualPath, RouteAsync |
| `RouteConstraintBuilder` | AddConstraint, AddResolvedConstraint, Build, SetOptional |
| `RouteConstraintMatcher` | Match |
| `RouteContext` |  |
| `RouteCreationException` |  |
| `RouteData.RouteDataSnapshot` | Restore |
| `RouteData` | PushState |
| `RouteDirection` |  |
| `RouteEndpointBuilder` | Build |
| `RouteEndpoint` |  |
| `RouteGroupBuilder` |  |
| `RouteGroupContext` |  |
| `RouteHandlerOptions` |  |
| `RouteHandlerServices` | Map |
| `RouteHandler` | GetRequestHandler, GetVirtualPath, RouteAsync |
| `RouteNameMetadata` | ToString |
| `RouteOptions` | SetParameterPolicy |
| `RouteShortCircuitEndpointRouteBuilderExtensions` | MapShortCircuit |
| `RouteValueDictionary.Enumerator` | Dispose, MoveNext, Reset |
| `RouteValueDictionary` | Add, Clear, ContainsKey, FromArray, GetEnumerator, Remove, TryAdd, TryGetValue |
| `RouteValueEqualityComparer` | Equals, GetHashCode |
| `RouteValuesAddress` | ToString |
| `Route` |  |
| `RoutingFeature` |  |
| `RoutingHttpContextExtensions` | GetRouteData, GetRouteValue |
| `SuppressLinkGenerationMetadata` | ToString |
| `SuppressMatchingMetadata` | ToString |
| `VirtualPathContext` |  |
| `VirtualPathData` |  |

## Microsoft.AspNetCore.Routing.Constraints

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.routing.constraints?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `AlphaRouteConstraint` |  |
| `BoolRouteConstraint` | Match |
| `CompositeRouteConstraint` | Match |
| `DateTimeRouteConstraint` | Match |
| `DecimalRouteConstraint` | Match |
| `DoubleRouteConstraint` | Match |
| `FileNameRouteConstraint` | Match |
| `FloatRouteConstraint` | Match |
| `GuidRouteConstraint` | Match |
| `HttpMethodRouteConstraint` | Match |
| `IntRouteConstraint` | Match |
| `LengthRouteConstraint` | Match |
| `LongRouteConstraint` | Match |
| `MaxLengthRouteConstraint` | Match |
| `MaxRouteConstraint` | Match |
| `MinLengthRouteConstraint` | Match |
| `MinRouteConstraint` | Match |
| `NonFileNameRouteConstraint` | Match |
| `OptionalRouteConstraint` | Match |
| `RangeRouteConstraint` | Match |
| `RegexInlineRouteConstraint` |  |
| `RegexRouteConstraint` | Match |
| `RequiredRouteConstraint` | Match |
| `StringRouteConstraint` | Match |

## Microsoft.AspNetCore.Routing.Internal

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.routing.internal?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `DfaGraphWriter` | Write |

## Microsoft.AspNetCore.Routing.Matching

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.routing.matching?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `CandidateSet` | ExpandEndpoint, IsValidCandidate, ReplaceEndpoint, SetValidity |
| `CandidateState` |  |
| `EndpointMetadataComparer<TMetadata>` | Compare |
| `EndpointMetadataComparer` |  |
| `EndpointSelector` | SelectAsync |
| `HostMatcherPolicy` | ApplyAsync, BuildJumpTable, GetEdges |
| `HttpMethodMatcherPolicy` | ApplyAsync, BuildJumpTable, GetEdges |
| `IEndpointComparerPolicy` |  |
| `IEndpointSelectorPolicy` | AppliesToEndpoints, ApplyAsync |
| `INodeBuilderPolicy` | AppliesToEndpoints, BuildJumpTable, GetEdges |
| `IParameterLiteralNodeMatchingPolicy` | MatchesLiteral |
| `PolicyJumpTableEdge` |  |
| `PolicyJumpTable` | GetDestination |
| `PolicyNodeEdge` |  |

## Microsoft.AspNetCore.Routing.Patterns

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.routing.patterns?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `RoutePatternException` | GetObjectData |
| `RoutePatternFactory` | Combine, Constraint, LiteralPart, ParameterPart, ParameterPolicy, Parse, Pattern, Segment, SeparatorPart |
| `RoutePatternLiteralPart` |  |
| `RoutePatternParameterKind` |  |
| `RoutePatternParameterPart` |  |
| `RoutePatternParameterPolicyReference` |  |
| `RoutePatternPartKind` |  |
| `RoutePatternPart` |  |
| `RoutePatternPathSegment` |  |
| `RoutePatternSeparatorPart` |  |
| `RoutePatternTransformer` | SubstituteRequiredValues |
| `RoutePattern` | GetParameter |

## Microsoft.AspNetCore.Routing.Template

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.routing.template?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `InlineConstraint` |  |
| `RoutePrecedence` | ComputeInbound, ComputeOutbound |
| `RouteTemplate` | GetParameter, GetSegment, ToRoutePattern |
| `TemplateBinderFactory` | Create |
| `TemplateBinder` | BindValues, GetValues, RoutePartsEqual, TryProcessConstraints |
| `TemplateMatcher` | TryMatch |
| `TemplateParser` | Parse |
| `TemplatePart` | CreateLiteral, CreateParameter, ToRoutePatternPart |
| `TemplateSegment` | ToRoutePatternPathSegment |
| `TemplateValuesResult` |  |

## Microsoft.AspNetCore.Routing.Tree

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.routing.tree?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `InboundMatch` |  |
| `InboundRouteEntry` |  |
| `OutboundMatch` |  |
| `OutboundRouteEntry` |  |
| `TreeRouteBuilder` | Build, Clear, MapInbound, MapOutbound |
| `TreeRouter` | GetVirtualPath, RouteAsync |
| `UrlMatchingNode` |  |
| `UrlMatchingTree` |  |

## Microsoft.AspNetCore.Server.HttpSys

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.server.httpsys?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `AuthenticationManager` |  |
| `AuthenticationSchemes` |  |
| `ClientCertificateMethod` |  |
| `DelegationRule` | Dispose |
| `Http503VerbosityLevel` |  |
| `HttpSysDefaults` |  |
| `HttpSysException` |  |
| `HttpSysOptions` |  |
| `HttpSysRequestTimingType` |  |
| `IHttpSysRequestDelegationFeature` | DelegateRequest |
| `IHttpSysRequestInfoFeature` |  |
| `IHttpSysRequestPropertyFeature` | TryGetTlsClientHello |
| `IHttpSysRequestTimingFeature` | TryGetElapsedTime, TryGetTimestamp |
| `IServerDelegationFeature` | CreateDelegationRule |
| `RequestQueueMode` |  |
| `TimeoutManager` |  |
| `UrlPrefixCollection` | Add, Clear, Contains, CopyTo, GetEnumerator, Remove |
| `UrlPrefix` | Create, Equals, GetHashCode, ToString |

## Microsoft.AspNetCore.Server.IIS

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.server.iis?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `BadHttpRequestException` |  |
| `HttpContextExtensions` | GetIISServerVariable |
| `IIISEnvironmentFeature` |  |
| `IISServerDefaults` |  |

## Microsoft.AspNetCore.Server.IISIntegration

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.server.iisintegration?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `IISDefaults` |  |
| `IISHostingStartup` | Configure |
| `IISMiddleware` | Invoke |

## Microsoft.AspNetCore.Server.Kestrel

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.server.kestrel?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `EndpointConfiguration` |  |
| `KestrelConfigurationLoader` | AnyIPEndpoint, Endpoint, HandleEndpoint, Load, LocalhostEndpoint, NamedPipeEndpoint, UnixSocketEndpoint |

## Microsoft.AspNetCore.Server.Kestrel.Core

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.server.kestrel.core?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `BadHttpRequestException` |  |
| `Http2Limits` |  |
| `Http3Limits` |  |
| `HttpProtocols` |  |
| `KestrelServerLimits` |  |
| `KestrelServerOptions` | Configure, ConfigureEndpointDefaults, ConfigureHttpsDefaults, Listen, ListenAnyIP, ListenHandle, ListenLocalhost, ListenNamedPipe, ListenUnixSocket |
| `KestrelServer` | Dispose, StartAsync, StopAsync |
| `ListenOptions` | Build, ToString, Use |
| `MinDataRate` | ToString |

## Microsoft.AspNetCore.Server.Kestrel.Core.Features

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.server.kestrel.core.features?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `IConnectionTimeoutFeature` | CancelTimeout, ResetTimeout, SetTimeout |
| `IDecrementConcurrentConnectionCountFeature` | ReleaseConnection |
| `IHttp2StreamIdFeature` |  |
| `IHttpMinRequestBodyDataRateFeature` |  |
| `IHttpMinResponseDataRateFeature` |  |
| `ISslStreamFeature` |  |
| `ITlsApplicationProtocolFeature` |  |

## Microsoft.AspNetCore.Server.Kestrel.Core.Internal.Http

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.server.kestrel.core.internal.http?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `HttpMethod` |  |
| `HttpParser<TRequestHandler>` | ParseHeaders, ParseRequestLine |
| `HttpScheme` |  |
| `HttpVersionAndMethod` |  |
| `HttpVersion` |  |
| `IHttpHeadersHandler` | OnHeader, OnHeadersComplete, OnStaticIndexedHeader |
| `IHttpRequestLineHandler` | OnStartLine |
| `TargetOffsetPathLength` |  |

## Microsoft.AspNetCore.Server.Kestrel.Https

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.server.kestrel.https?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `CertificateLoader` | LoadFromStoreCert |
| `ClientCertificateMode` |  |
| `HttpsConnectionAdapterOptions` | AllowAnyClientCertificate |
| `TlsHandshakeCallbackContext` |  |
| `TlsHandshakeCallbackOptions` |  |

## Microsoft.AspNetCore.Server.Kestrel.Transport.NamedPipes

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.server.kestrel.transport.namedpipes?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `CreateNamedPipeServerStreamContext` |  |
| `NamedPipeTransportOptions` | CreateDefaultNamedPipeServerStream |

## Microsoft.AspNetCore.Server.Kestrel.Transport.Quic

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.server.kestrel.transport.quic?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `QuicTransportOptions` |  |

## Microsoft.AspNetCore.Server.Kestrel.Transport.Sockets

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.server.kestrel.transport.sockets?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `SocketConnectionContextFactory` | Create, Dispose |
| `SocketConnectionFactoryOptions` |  |
| `SocketTransportFactory` | BindAsync, CanBind |
| `SocketTransportOptions` | CreateDefaultBoundListenSocket |

## Microsoft.AspNetCore.Session

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.session?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `DistributedSessionStore` | Create |
| `DistributedSession` | Clear, CommitAsync, LoadAsync, Remove, Set, TryGetValue |
| `ISessionStore` | Create |
| `SessionDefaults` |  |
| `SessionFeature` |  |
| `SessionMiddleware` | Invoke |

## Microsoft.AspNetCore.SignalR

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.signalr?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `ClientProxyExtensions` | InvokeAsync, SendAsync |
| `DefaultHubLifetimeManager<THub>` | AddToGroupAsync, InvokeConnectionAsync, OnConnectedAsync, OnDisconnectedAsync, RemoveFromGroupAsync, SendAllAsync, SendAllExceptAsync, SendConnectionAsync, SendConnectionsAsync, SendGroupAsync, SendGroupExceptAsync, SendGroupsAsync, SendUserAsync, SendUsersAsync, SetConnectionResultAsync, TryGetReturnType |
| `DefaultUserIdProvider` | GetUserId |
| `DynamicHubClients` | AllExcept, Client, Clients, Group, GroupExcept, Groups, OthersInGroup, User, Users |
| `DynamicHub` |  |
| `GetHttpContextExtensions` | GetHttpContext |
| `Hub<T>` |  |
| `HubCallerContext` | Abort |
| `HubClientsExtensions` | AllExcept, Clients, GroupExcept, Groups, Users |
| `HubConnectionContextOptions` |  |
| `HubConnectionContext` | Abort, WriteAsync |
| `HubConnectionHandler<THub>` | OnConnectedAsync |
| `HubConnectionStore.Enumerator` | Dispose, MoveNext, Reset |
| `HubConnectionStore` | Add, GetEnumerator, Remove |
| `HubException` |  |
| `HubInvocationContext` |  |
| `HubLifetimeContext` |  |
| `HubLifetimeManager<THub>` | AddToGroupAsync, InvokeConnectionAsync, OnConnectedAsync, OnDisconnectedAsync, RemoveFromGroupAsync, SendAllAsync, SendAllExceptAsync, SendConnectionAsync, SendConnectionsAsync, SendGroupAsync, SendGroupExceptAsync, SendGroupsAsync, SendUserAsync, SendUsersAsync, SetConnectionResultAsync, TryGetReturnType |
| `HubMetadata` |  |
| `HubMethodNameAttribute` |  |
| `HubOptions<THub>` |  |
| `HubOptionsExtensions` | AddFilter |
| `HubOptionsSetup<THub>` | Configure |
| `HubOptionsSetup` | Configure |
| `HubOptions` |  |
| `Hub` | Dispose, OnConnectedAsync, OnDisconnectedAsync |
| `IClientProxy` | SendCoreAsync |
| `IGroupManager` | AddToGroupAsync, RemoveFromGroupAsync |
| `IHubActivator<THub>` | Create, Release |
| `IHubCallerClients<T>` | OthersInGroup |
| `IHubCallerClients` | Client |
| `IHubClients<T>` | AllExcept, Client, Clients, Group, GroupExcept, Groups, User, Users |
| `IHubClients` | Client |
| `IHubContext<THub, T>` |  |
| `IHubContext<THub>` |  |
| `IHubContext` |  |
| `IHubFilter` | InvokeMethodAsync, OnConnectedAsync, OnDisconnectedAsync |
| `IHubProtocolResolver` | GetProtocol |
| `IInvocationBinder` | GetParameterTypes, GetReturnType, GetStreamItemType, GetTarget |
| `ISignalRBuilder` |  |
| `ISignalRServerBuilder` |  |
| `ISingleClientProxy` | InvokeCoreAsync |
| `IUserIdProvider` | GetUserId |
| `JsonHubProtocolOptions` |  |
| `SerializedHubMessage` | GetSerializedMessage |
| `SerializedMessage` |  |
| `SignalRConnectionBuilderExtensions` | UseHub |

## Microsoft.AspNetCore.SignalR.Protocol

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.signalr.protocol?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `AckMessage` |  |
| `CancelInvocationMessage` |  |
| `CloseMessage` |  |
| `CompletionMessage` | Empty, ToString, WithError, WithResult |
| `HandshakeProtocol` | GetSuccessfulHandshake, TryParseRequestMessage, TryParseResponseMessage, WriteRequestMessage, WriteResponseMessage |
| `HandshakeRequestMessage` |  |
| `HandshakeResponseMessage` |  |
| `HubInvocationMessage` |  |
| `HubMessage` |  |
| `HubMethodInvocationMessage` |  |
| `HubProtocolConstants` |  |
| `HubProtocolExtensions` | GetMessageBytes |
| `IHubProtocol` | GetMessageBytes, IsVersionSupported, TryParseMessage, WriteMessage |
| `InvocationBindingFailureMessage` |  |
| `InvocationMessage` | ToString |
| `JsonHubProtocol` | GetMessageBytes, IsVersionSupported, TryParseMessage, WriteMessage |
| `PingMessage` |  |
| `RawResult` |  |
| `SequenceMessage` |  |
| `StreamBindingFailureMessage` |  |
| `StreamInvocationMessage` | ToString |
| `StreamItemMessage` | ToString |

## Microsoft.AspNetCore.StaticAssets

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.staticassets?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `StaticAssetDescriptor` |  |
| `StaticAssetProperty` |  |
| `StaticAssetResponseHeader` |  |
| `StaticAssetSelector` |  |
| `StaticAssetsEndpointConventionBuilder` | Add, Finally |

## Microsoft.AspNetCore.StaticAssets.Infrastructure

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.staticassets.infrastructure?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `StaticAssetsEndpointDataSourceHelper` | HasStaticAssetsDataSource, ResolveStaticAssetDescriptors |

## Microsoft.AspNetCore.StaticFiles

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.staticfiles?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `DefaultFilesMiddleware` | Invoke |
| `DirectoryBrowserMiddleware` | Invoke |
| `FileExtensionContentTypeProvider` | TryGetContentType |
| `HtmlDirectoryFormatter` | GenerateContentAsync |
| `IContentTypeProvider` | TryGetContentType |
| `IDirectoryFormatter` | GenerateContentAsync |
| `StaticFileMiddleware` | Invoke |
| `StaticFileResponseContext` |  |

## Microsoft.AspNetCore.StaticFiles.Infrastructure

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.staticfiles.infrastructure?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `SharedOptionsBase` |  |
| `SharedOptions` |  |

## Microsoft.AspNetCore.WebSockets

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.websockets?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `ExtendedWebSocketAcceptContext` |  |
| `WebSocketMiddleware` | Invoke |
| `WebSocketsDependencyInjectionExtensions` | AddWebSockets |

## Microsoft.AspNetCore.WebUtilities

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.webutilities?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `Base64UrlTextEncoder` | Decode, Encode |
| `BufferedReadStream` | EnsureBuffered, EnsureBufferedAsync, Flush, FlushAsync, Read, ReadAsync, ReadLine, ReadLineAsync, Seek, SetLength, Write, WriteAsync |
| `FileBufferingReadStream` | CopyToAsync, DisposeAsync, Flush, Read, ReadAsync, Seek, SetLength, Write, WriteAsync |
| `FileBufferingWriteStream` | DisposeAsync, DrainBufferAsync, Flush, FlushAsync, Read, ReadAsync, Seek, SetLength, Write, WriteAsync |
| `FileMultipartSection` |  |
| `FormMultipartSection` | GetValueAsync |
| `FormPipeReader` | ReadFormAsync |
| `FormReader` | Dispose, ReadForm, ReadFormAsync, ReadNextPair, ReadNextPairAsync |
| `HttpRequestStreamReader` | Peek, Read, ReadAsync, ReadLine, ReadLineAsync, ReadToEndAsync |
| `HttpResponseStreamWriter` | DisposeAsync, Flush, FlushAsync, Write, WriteAsync, WriteLine, WriteLineAsync |
| `KeyValueAccumulator` | Append, GetResults |
| `MultipartReader` | ReadNextSectionAsync |
| `MultipartSectionConverterExtensions` | AsFileSection, AsFormDataSection, GetContentDispositionHeader |
| `MultipartSectionStreamExtensions` | ReadAsStringAsync |
| `MultipartSection` |  |
| `QueryHelpers` | AddQueryString, ParseNullableQuery, ParseQuery |
| `QueryStringEnumerable.EncodedNameValuePair` | DecodeName, DecodeValue |
| `QueryStringEnumerable.Enumerator` | MoveNext |
| `QueryStringEnumerable` | GetEnumerator |
| `ReasonPhrases` | GetReasonPhrase |
| `StreamHelperExtensions` | DrainAsync |
| `WebEncoders` | Base64UrlDecode, Base64UrlEncode, GetArraySizeRequiredToDecode, GetArraySizeRequiredToEncode |

## Microsoft.Extensions.Caching.Distributed

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.extensions.caching.distributed?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `DistributedCacheEntryExtensions` | SetAbsoluteExpiration, SetSlidingExpiration |
| `DistributedCacheEntryOptions` |  |
| `DistributedCacheExtensions` | GetString, GetStringAsync, Set, SetAsync, SetString, SetStringAsync |
| `IBufferDistributedCache` | Set, SetAsync, TryGet, TryGetAsync |
| `IDistributedCache` | Get, GetAsync, Refresh, RefreshAsync, Remove, RemoveAsync, Set, SetAsync |
| `MemoryDistributedCache` | Get, GetAsync, Refresh, RefreshAsync, Remove, RemoveAsync, Set, SetAsync |

## Microsoft.Extensions.Caching.Hybrid

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.extensions.caching.hybrid?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `HybridCacheEntryFlags` |  |
| `HybridCacheEntryOptions` |  |
| `HybridCache` | GetOrCreateAsync, RemoveAsync, RemoveByTagAsync, SetAsync |
| `IHybridCacheSerializer<T>` | Deserialize, Serialize |
| `IHybridCacheSerializerFactory` | TryCreateSerializer |

## Microsoft.Extensions.Caching.Memory

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.extensions.caching.memory?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `CacheEntryExtensions` | AddExpirationToken, RegisterPostEvictionCallback, SetAbsoluteExpiration, SetOptions, SetPriority, SetSize, SetSlidingExpiration, SetValue |
| `CacheExtensions` | Get, GetOrCreate, GetOrCreateAsync, Set, TryGetValue |
| `CacheItemPriority` |  |
| `EvictionReason` |  |
| `ICacheEntry` |  |
| `IMemoryCache` | CreateEntry, GetCurrentStatistics, Remove, TryGetValue |
| `MemoryCacheEntryExtensions` | AddExpirationToken, RegisterPostEvictionCallback, SetAbsoluteExpiration, SetPriority, SetSize, SetSlidingExpiration |
| `MemoryCacheEntryOptions` |  |
| `MemoryCacheOptions` |  |
| `MemoryCacheStatistics` |  |
| `MemoryCache` | Clear, Compact, CreateEntry, Dispose, GetCurrentStatistics, Remove, TryGetValue |
| `MemoryDistributedCacheOptions` |  |
| `PostEvictionCallbackRegistration` |  |
| `PostEvictionDelegate` | BeginInvoke, EndInvoke |

## Microsoft.Extensions.Configuration

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.extensions.configuration?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `BinderOptions` |  |
| `ChainedBuilderExtensions` | AddConfiguration |
| `ChainedConfigurationProvider` | Dispose, GetChildKeys, GetReloadToken, Load, Set, TryGet |
| `ChainedConfigurationSource` | Build |
| `CommandLineConfigurationExtensions` | AddCommandLine |
| `ConfigurationBinder` | Bind, Get, GetValue |
| `ConfigurationBuilder` | Add, Build |
| `ConfigurationDebugViewContext` |  |
| `ConfigurationExtensions` | Add, AsEnumerable, Exists, GetConnectionString, GetRequiredSection |
| `ConfigurationKeyComparer` | Compare |
| `ConfigurationKeyNameAttribute` |  |
| `ConfigurationManager` | Dispose, GetChildren, GetSection |
| `ConfigurationPath` | Combine, GetParentPath, GetSectionKey |
| `ConfigurationProvider` | GetChildKeys, GetReloadToken, Load, Set, ToString, TryGet |
| `ConfigurationReloadToken` | OnReload, RegisterChangeCallback |
| `ConfigurationRootExtensions` | GetDebugView |
| `ConfigurationRoot` | Dispose, GetChildren, GetReloadToken, GetSection, Reload |
| `ConfigurationSection` | GetChildren, GetReloadToken, GetSection, TryGetValue |
| `EnvironmentVariablesExtensions` | AddEnvironmentVariables |
| `FileConfigurationExtensions` | GetFileLoadExceptionHandler, GetFileProvider, SetBasePath, SetFileLoadExceptionHandler, SetFileProvider |
| `FileConfigurationProvider` | Dispose, Load, ToString |
| `FileConfigurationSource` | Build, EnsureDefaults, ResolveFileProvider |
| `FileLoadExceptionContext` |  |
| `IConfigurationBuilder` | Add, Build |
| `IConfigurationManager` |  |
| `IConfigurationProvider` | GetChildKeys, GetReloadToken, Load, Set, TryGet |
| `IConfigurationRoot` | Reload |
| `IConfigurationSection` |  |
| `IConfigurationSource` | Build |
| `IConfiguration` | GetChildren, GetReloadToken, GetSection |
| `IniConfigurationExtensions` | AddIniFile, AddIniStream |
| `JsonConfigurationExtensions` | AddJsonFile, AddJsonStream |
| `KeyPerFileConfigurationBuilderExtensions` | AddKeyPerFile |
| `MemoryConfigurationBuilderExtensions` | AddInMemoryCollection |
| `StreamConfigurationProvider` | Load |
| `StreamConfigurationSource` | Build |
| `UserSecretsConfigurationExtensions` | AddUserSecrets |
| `XmlConfigurationExtensions` | AddXmlFile, AddXmlStream |

## Microsoft.Extensions.Configuration.CommandLine

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.extensions.configuration.commandline?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `CommandLineConfigurationProvider` | Load |
| `CommandLineConfigurationSource` | Build |

## Microsoft.Extensions.Configuration.EnvironmentVariables

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.extensions.configuration.environmentvariables?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `EnvironmentVariablesConfigurationProvider` | Load, ToString |
| `EnvironmentVariablesConfigurationSource` | Build |

## Microsoft.Extensions.Configuration.Ini

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.extensions.configuration.ini?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `IniConfigurationProvider` | Load |
| `IniConfigurationSource` | Build |
| `IniStreamConfigurationProvider` | Load, Read |
| `IniStreamConfigurationSource` | Build |

## Microsoft.Extensions.Configuration.Json

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.extensions.configuration.json?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `JsonConfigurationProvider` | Load |
| `JsonConfigurationSource` | Build |
| `JsonStreamConfigurationProvider` | Load |
| `JsonStreamConfigurationSource` | Build |

## Microsoft.Extensions.Configuration.KeyPerFile

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.extensions.configuration.keyperfile?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `KeyPerFileConfigurationProvider` | Dispose, Load, ToString |
| `KeyPerFileConfigurationSource` | Build |

## Microsoft.Extensions.Configuration.Memory

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.extensions.configuration.memory?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `MemoryConfigurationProvider` | Add, GetEnumerator |
| `MemoryConfigurationSource` | Build |

## Microsoft.Extensions.Configuration.UserSecrets

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.extensions.configuration.usersecrets?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `PathHelper` | GetSecretsPathFromSecretsId |
| `UserSecretsIdAttribute` |  |

## Microsoft.Extensions.Configuration.Xml

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.extensions.configuration.xml?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `XmlConfigurationProvider` | Load |
| `XmlConfigurationSource` | Build |
| `XmlDocumentDecryptor` | CreateDecryptingXmlReader |
| `XmlStreamConfigurationProvider` | Load, Read |
| `XmlStreamConfigurationSource` | Build |

## Microsoft.Extensions.DependencyInjection

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.extensions.dependencyinjection?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `ActivatorUtilitiesConstructorAttribute` |  |
| `ActivatorUtilities` | CreateFactory, CreateInstance, GetServiceOrCreateInstance |
| `AntiforgeryServiceCollectionExtensions` | AddAntiforgery |
| `ApplicationModelConventionExtensions` | Add, RemoveType |
| `AsyncServiceScope` | Dispose, DisposeAsync |
| `AuthenticationCoreServiceCollectionExtensions` | AddAuthenticationCore |
| `AuthenticationServiceCollectionExtensions` | AddAuthentication |
| `AuthorizationServiceCollectionExtensions` | AddAuthorizationCore |
| `BearerTokenExtensions` | AddBearerToken |
| `CascadingAuthenticationStateServiceCollectionExtensions` | AddCascadingAuthenticationState |
| `CascadingValueServiceCollectionExtensions` | AddCascadingValue, TryAddCascadingValue |
| `CertificateForwardingServiceExtensions` | AddCertificateForwarding |
| `ComponentServiceCollectionExtensions` | AddServerSideBlazor |
| `ConnectionsDependencyInjectionExtensions` | AddConnections |
| `CookieExtensions` | AddCookie |
| `CookiePolicyServiceCollectionExtensions` | AddCookiePolicy |
| `CorsServiceCollectionExtensions` | AddCors |
| `DataProtectionServiceCollectionExtensions` | AddDataProtection |
| `DefaultServiceProviderFactory` | CreateBuilder, CreateServiceProvider |
| `DirectoryBrowserServiceExtensions` | AddDirectoryBrowser |
| `EncoderServiceCollectionExtensions` | AddWebEncoders |
| `EndpointMetadataApiExplorerServiceCollectionExtensions` | AddEndpointsApiExplorer |
| `ExceptionHandlerServiceCollectionExtensions` | AddExceptionHandler |
| `FromKeyedServicesAttribute` |  |
| `HealthCheckServiceCollectionExtensions` | AddHealthChecks |
| `HealthChecksBuilderAddCheckExtensions` | AddCheck, AddTypeActivatedCheck |
| `HealthChecksBuilderDelegateExtensions` | AddAsyncCheck, AddCheck |
| `HttpClientBuilderExtensions` | AddAsKeyed, AddDefaultLogger, AddHttpMessageHandler, AddLogger, AddTypedClient, ConfigureAdditionalHttpMessageHandlers, ConfigureHttpClient, ConfigureHttpMessageHandlerBuilder, ConfigurePrimaryHttpMessageHandler, RedactLoggedHeaders, RemoveAllLoggers, RemoveAsKeyed, SetHandlerLifetime, UseSocketsHttpHandler |
| `HttpClientFactoryServiceCollectionExtensions` | AddHttpClient, ConfigureHttpClientDefaults |
| `HttpJsonServiceExtensions` | ConfigureHttpJsonOptions |
| `HttpLoggingServicesExtensions` | AddHttpLogging, AddHttpLoggingInterceptor, AddW3CLogging |
| `HttpServiceCollectionExtensions` | AddHttpContextAccessor |
| `IHealthChecksBuilder` | Add |
| `IHttpClientBuilder` |  |
| `IKeyedServiceProvider` | GetKeyedService, GetRequiredKeyedService |
| `IMvcBuilder` |  |
| `IMvcCoreBuilder` |  |
| `IRazorComponentsBuilder` |  |
| `IServerSideBlazorBuilder` |  |
| `IServiceCollection` |  |
| `IServiceProviderFactory<TContainerBuilder>` | CreateBuilder, CreateServiceProvider |
| `IServiceProviderIsKeyedService` | IsKeyedService |
| `IServiceProviderIsService` | IsService |
| `IServiceScopeFactory` | CreateScope |
| `IServiceScope` |  |
| `ISocketsHttpHandlerBuilder` |  |
| `ISupportRequiredService` | GetRequiredService |
| `IdentityServiceCollectionExtensions` | AddIdentity, AddIdentityApiEndpoints, ConfigureApplicationCookie, ConfigureExternalCookie |
| `IdentityServiceCollectionExtensions` | AddIdentityCore |
| `JsonProtocolDependencyInjectionExtensions` | AddJsonProtocol |
| `KeyedService` |  |
| `LocalizationServiceCollectionExtensions` | AddLocalization |
| `LoggingServiceCollectionExtensions` | AddLogging |
| `MemoryCacheServiceCollectionExtensions` | AddDistributedMemoryCache, AddMemoryCache |
| `MetricsServiceExtensions` | AddMetrics |
| `MvcApiExplorerMvcCoreBuilderExtensions` | AddApiExplorer |
| `MvcCoreMvcBuilderExtensions` | AddApplicationPart, AddControllersAsServices, AddFormatterMappings, AddJsonOptions, AddMvcOptions, ConfigureApiBehaviorOptions, ConfigureApplicationPartManager, SetCompatibilityVersion |
| `MvcCoreMvcCoreBuilderExtensions` | AddApplicationPart, AddAuthorization, AddControllersAsServices, AddFormatterMappings, AddJsonOptions, AddMvcOptions, ConfigureApiBehaviorOptions, ConfigureApplicationPartManager, SetCompatibilityVersion |
| `MvcCoreServiceCollectionExtensions` | AddMvcCore |
| `MvcCorsMvcCoreBuilderExtensions` | AddCors, ConfigureCors |
| `MvcDataAnnotationsMvcBuilderExtensions` | AddDataAnnotationsLocalization |
| `MvcDataAnnotationsMvcCoreBuilderExtensions` | AddDataAnnotations, AddDataAnnotationsLocalization |
| `MvcLocalizationMvcBuilderExtensions` | AddMvcLocalization, AddViewLocalization |
| `MvcLocalizationMvcCoreBuilderExtensions` | AddMvcLocalization, AddViewLocalization |
| `MvcRazorMvcBuilderExtensions` | AddRazorOptions, AddTagHelpersAsServices, InitializeTagHelper |
| `MvcRazorMvcCoreBuilderExtensions` | AddRazorViewEngine, AddTagHelpersAsServices, InitializeTagHelper |
| `MvcRazorPagesMvcBuilderExtensions` | AddRazorPagesOptions, WithRazorPagesAtContentRoot, WithRazorPagesRoot |
| `MvcRazorPagesMvcCoreBuilderExtensions` | AddRazorPages, WithRazorPagesRoot |
| `MvcServiceCollectionExtensions` | AddControllers, AddControllersWithViews, AddMvc, AddRazorPages |
| `MvcViewFeaturesMvcBuilderExtensions` | AddCookieTempDataProvider, AddSessionStateTempDataProvider, AddViewComponentsAsServices, AddViewOptions |
| `MvcViewFeaturesMvcCoreBuilderExtensions` | AddCookieTempDataProvider, AddViews, ConfigureViews |
| `MvcXmlMvcBuilderExtensions` | AddXmlDataContractSerializerFormatters, AddXmlOptions, AddXmlSerializerFormatters |
| `MvcXmlMvcCoreBuilderExtensions` | AddXmlDataContractSerializerFormatters, AddXmlOptions, AddXmlSerializerFormatters |
| `OAuthExtensions` | AddOAuth |
| `OAuthPostConfigureOptions<TOptions, THandler>` | PostConfigure |
| `ObjectFactory<T>` | BeginInvoke, EndInvoke |
| `ObjectFactory` | BeginInvoke, EndInvoke |
| `OptionsBuilderConfigurationExtensions` | Bind, BindConfiguration |
| `OptionsBuilderDataAnnotationsExtensions` | ValidateDataAnnotations |
| `OptionsBuilderExtensions` | ValidateOnStart |
| `OptionsConfigurationServiceCollectionExtensions` | Configure |
| `OptionsServiceCollectionExtensions` | AddOptions, AddOptionsWithValidateOnStart, Configure, ConfigureAll, ConfigureOptions, PostConfigure, PostConfigureAll |
| `OutputCacheConventionBuilderExtensions` | CacheOutput |
| `OutputCacheServiceCollectionExtensions` | AddOutputCache |
| `PageConventionCollectionExtensions` | Add, AddAreaPageRoute, AddPageRoute, AllowAnonymousToAreaFolder, AllowAnonymousToAreaPage, AllowAnonymousToFolder, AllowAnonymousToPage, AuthorizeAreaFolder, AuthorizeAreaPage, AuthorizeFolder, AuthorizePage, ConfigureFilter |
| `PolicyServiceCollectionExtensions` | AddAuthorization, AddAuthorizationBuilder, AddAuthorizationPolicyEvaluator |
| `ProblemDetailsServiceCollectionExtensions` | AddProblemDetails |
| `RazorComponentsRazorComponentBuilderExtensions` | RegisterPersistentService |
| `RazorComponentsServiceCollectionExtensions` | AddRazorComponents |
| `RequestDecompressionServiceExtensions` | AddRequestDecompression |
| `RequestLocalizationServiceCollectionExtensions` | AddRequestLocalization |
| `RequestTimeoutsIServiceCollectionExtensions` | AddRequestTimeouts |
| `ResponseCachingServicesExtensions` | AddResponseCaching |
| `RoutingServiceCollectionExtensions` | AddRouting, AddRoutingCore |
| `ServerRazorComponentsBuilderExtensions` | AddInteractiveServerComponents |
| `ServerSideBlazorBuilderExtensions` | AddCircuitOptions, AddHubOptions |
| `ServiceCollectionContainerBuilderExtensions` | BuildServiceProvider |
| `ServiceCollectionHostedServiceExtensions` | AddHostedService |
| `ServiceCollectionServiceExtensions` | AddKeyedScoped, AddKeyedSingleton, AddKeyedTransient, AddScoped, AddSingleton, AddTransient |
| `ServiceCollection` | Clear, Contains, CopyTo, GetEnumerator, IndexOf, Insert, MakeReadOnly, Remove, RemoveAt |
| `ServiceDescriptor` | Describe, DescribeKeyed, KeyedScoped, KeyedSingleton, KeyedTransient, Scoped, Singleton, ToString, Transient |
| `ServiceKeyAttribute` |  |
| `ServiceKeyLookupMode` |  |
| `ServiceLifetime` |  |
| `ServiceProviderKeyedServiceExtensions` | GetKeyedService, GetKeyedServices, GetRequiredKeyedService |
| `ServiceProviderOptions` |  |
| `ServiceProviderServiceExtensions` | CreateAsyncScope, CreateScope, GetRequiredService, GetService, GetServices |
| `ServiceProvider` | Dispose, DisposeAsync, GetKeyedService, GetRequiredKeyedService, GetService |
| `SessionServiceCollectionExtensions` | AddSession |
| `SignalRDependencyInjectionExtensions` | AddHubOptions, AddSignalR |
| `SignalRDependencyInjectionExtensions` | AddSignalRCore |
| `SocketsHttpHandlerBuilderExtensions` | Configure |
| `TagHelperServicesExtensions` | AddCacheTagHelper, AddCacheTagHelperLimits |
| `ValidationServiceCollectionExtensions` | AddValidation |

## Microsoft.Extensions.DependencyInjection.Extensions

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.extensions.dependencyinjection.extensions?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `ServiceCollectionDescriptorExtensions` | Add, RemoveAll, RemoveAllKeyed, Replace, TryAdd, TryAddEnumerable, TryAddKeyedScoped, TryAddKeyedSingleton, TryAddKeyedTransient, TryAddScoped, TryAddSingleton, TryAddTransient |

## Microsoft.Extensions.Diagnostics.HealthChecks

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.extensions.diagnostics.healthchecks?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `HealthCheckContext` |  |
| `HealthCheckPublisherOptions` |  |
| `HealthCheckRegistration` |  |
| `HealthCheckResult` | Degraded, Healthy, Unhealthy |
| `HealthCheckServiceOptions` |  |
| `HealthCheckService` | CheckHealthAsync |
| `HealthReportEntry` |  |
| `HealthReport` |  |
| `HealthStatus` |  |
| `IHealthCheckPublisher` | PublishAsync |
| `IHealthCheck` | CheckHealthAsync |

## Microsoft.Extensions.Diagnostics.Metrics

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.extensions.diagnostics.metrics?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `ConsoleMetrics` |  |
| `IMetricsBuilder` |  |
| `IMetricsListener` | GetMeasurementHandlers, Initialize, InstrumentPublished, MeasurementsCompleted |
| `IObservableInstrumentsSource` | RecordObservableInstruments |
| `InstrumentRule` |  |
| `MeasurementHandlers` |  |
| `MeterScope` |  |
| `MetricsBuilderConfigurationExtensions` | AddConfiguration |
| `MetricsBuilderConsoleExtensions` | AddDebugConsole |
| `MetricsBuilderExtensions` | AddListener, ClearListeners, DisableMetrics, EnableMetrics |
| `MetricsOptions` |  |

## Microsoft.Extensions.Diagnostics.Metrics.Configuration

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.extensions.diagnostics.metrics.configuration?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `IMetricListenerConfigurationFactory` | GetConfiguration |

## Microsoft.Extensions.FileProviders

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.extensions.fileproviders?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `CompositeFileProvider` | GetDirectoryContents, GetFileInfo, Watch |
| `EmbeddedFileProvider` | GetDirectoryContents, GetFileInfo, Watch |
| `IDirectoryContents` |  |
| `IFileInfo` | CreateReadStream |
| `IFileProvider` | GetDirectoryContents, GetFileInfo, Watch |
| `ManifestEmbeddedFileProvider` | GetDirectoryContents, GetFileInfo, Watch |
| `NotFoundDirectoryContents` | GetEnumerator |
| `NotFoundFileInfo` | CreateReadStream |
| `NullChangeToken` | RegisterChangeCallback |
| `NullFileProvider` | GetDirectoryContents, GetFileInfo, Watch |
| `PhysicalFileProvider` | Dispose, GetDirectoryContents, GetFileInfo, Watch |

## Microsoft.Extensions.FileProviders.Composite

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.extensions.fileproviders.composite?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `CompositeDirectoryContents` | GetEnumerator |

## Microsoft.Extensions.FileProviders.Embedded

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.extensions.fileproviders.embedded?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `EmbeddedResourceFileInfo` | CreateReadStream |

## Microsoft.Extensions.FileProviders.Internal

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.extensions.fileproviders.internal?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `PhysicalDirectoryContents` | GetEnumerator |

## Microsoft.Extensions.FileProviders.Physical

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.extensions.fileproviders.physical?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `ExclusionFilters` |  |
| `PhysicalDirectoryInfo` | CreateReadStream, GetEnumerator |
| `PhysicalFileInfo` | CreateReadStream |
| `PhysicalFilesWatcher` | CreateFileChangeToken, Dispose |
| `PollingFileChangeToken` | RegisterChangeCallback |
| `PollingWildCardChangeToken` |  |

## Microsoft.Extensions.FileSystemGlobbing

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.extensions.filesystemglobbing?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `FilePatternMatch` | Equals, GetHashCode |
| `InMemoryDirectoryInfo` | EnumerateFileSystemInfos, GetDirectory, GetFile |
| `MatcherExtensions` | AddExcludePatterns, AddIncludePatterns, GetResultsInFullPath, Match |
| `Matcher` | AddExclude, AddInclude, Execute |
| `PatternMatchingResult` |  |

## Microsoft.Extensions.FileSystemGlobbing.Abstractions

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.extensions.filesystemglobbing.abstractions?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `DirectoryInfoBase` | EnumerateFileSystemInfos, GetDirectory, GetFile |
| `DirectoryInfoWrapper` | EnumerateFileSystemInfos, GetDirectory, GetFile |
| `FileInfoBase` |  |
| `FileInfoWrapper` |  |
| `FileSystemInfoBase` |  |

## Microsoft.Extensions.FileSystemGlobbing.Internal

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.extensions.filesystemglobbing.internal?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `ILinearPattern` |  |
| `IPathSegment` | Match |
| `IPatternContext` | Declare, PopDirectory, PushDirectory, Test |
| `IPattern` | CreatePatternContextForExclude, CreatePatternContextForInclude |
| `IRaggedPattern` |  |
| `MatcherContext` | Execute |
| `PatternTestResult` | Success |

## Microsoft.Extensions.FileSystemGlobbing.Internal.PathSegments

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.extensions.filesystemglobbing.internal.pathsegments?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `CurrentPathSegment` | Match |
| `LiteralPathSegment` | Equals, GetHashCode, Match |
| `ParentPathSegment` | Match |
| `RecursiveWildcardSegment` | Match |
| `WildcardPathSegment` | Match |

## Microsoft.Extensions.FileSystemGlobbing.Internal.PatternContexts

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.extensions.filesystemglobbing.internal.patterncontexts?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `PatternContext<TFrame>` | Declare, PopDirectory, PushDirectory, Test |
| `PatternContextLinear.FrameData` |  |
| `PatternContextLinearExclude` | Test |
| `PatternContextLinearInclude` | Declare, Test |
| `PatternContextLinear` | PushDirectory, Test |
| `PatternContextRagged.FrameData` |  |
| `PatternContextRaggedExclude` | Test |
| `PatternContextRaggedInclude` | Declare, Test |
| `PatternContextRagged` | PopDirectory, PushDirectory, Test |

## Microsoft.Extensions.FileSystemGlobbing.Internal.Patterns

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.extensions.filesystemglobbing.internal.patterns?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `PatternBuilder` | Build |

## Microsoft.Extensions.Hosting

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.extensions.hosting?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `BackgroundServiceExceptionBehavior` |  |
| `BackgroundService` | Dispose, StartAsync, StopAsync |
| `ConsoleLifetimeOptions` |  |
| `EnvironmentName` |  |
| `Environments` |  |
| `GenericHostBuilderExtensions` | ConfigureWebHostDefaults |
| `GenericHostWebHostBuilderExtensions` | ConfigureSlimWebHost, ConfigureWebHost |
| `HostAbortedException` |  |
| `HostApplicationBuilderSettings` |  |
| `HostApplicationBuilder` | Build, ConfigureContainer |
| `HostBuilderContext` |  |
| `HostBuilder` | Build, ConfigureAppConfiguration, ConfigureContainer, ConfigureHostConfiguration, ConfigureServices, UseServiceProviderFactory |
| `HostDefaults` |  |
| `HostEnvironmentEnvExtensions` | IsDevelopment, IsEnvironment, IsProduction, IsStaging |
| `HostOptions` |  |
| `Host` | CreateApplicationBuilder, CreateDefaultBuilder, CreateEmptyApplicationBuilder |
| `HostingAbstractionsHostBuilderExtensions` | Start, StartAsync |
| `HostingAbstractionsHostExtensions` | Run, RunAsync, Start, StopAsync, WaitForShutdown, WaitForShutdownAsync |
| `HostingEnvironmentExtensions` | IsDevelopment, IsEnvironment, IsProduction, IsStaging |
| `HostingHostBuilderExtensions` | ConfigureAppConfiguration, ConfigureContainer, ConfigureDefaults, ConfigureHostOptions, ConfigureLogging, ConfigureMetrics, ConfigureServices, RunConsoleAsync, UseConsoleLifetime, UseContentRoot, UseDefaultServiceProvider, UseEnvironment |
| `IApplicationLifetime` | StopApplication |
| `IHostApplicationBuilder` | ConfigureContainer |
| `IHostApplicationLifetime` | StopApplication |
| `IHostBuilder` | Build, ConfigureAppConfiguration, ConfigureContainer, ConfigureHostConfiguration, ConfigureServices, UseServiceProviderFactory |
| `IHostEnvironment` |  |
| `IHostLifetime` | StopAsync, WaitForStartAsync |
| `IHost` | StartAsync, StopAsync |
| `IHostedLifecycleService` | StartedAsync, StartingAsync, StoppedAsync, StoppingAsync |
| `IHostedService` | StartAsync, StopAsync |
| `IHostingEnvironment` |  |
| `WebHostBuilderOptions` |  |

## Microsoft.Extensions.Hosting.Internal

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.extensions.hosting.internal?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `ApplicationLifetime` | NotifyStarted, NotifyStopped, StopApplication |
| `ConsoleLifetime` | Dispose, StopAsync, WaitForStartAsync |
| `HostingEnvironment` |  |

## Microsoft.Extensions.Http

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.extensions.http?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `HttpClientFactoryOptions` |  |
| `HttpMessageHandlerBuilder` | Build |
| `IHttpMessageHandlerBuilderFilter` | Configure |
| `ITypedHttpClientFactory<TClient>` | CreateClient |

## Microsoft.Extensions.Http.Logging

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.extensions.http.logging?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `IHttpClientAsyncLogger` | LogRequestFailedAsync, LogRequestStartAsync, LogRequestStopAsync |
| `IHttpClientLogger` | LogRequestFailed, LogRequestStart, LogRequestStop |
| `LoggingHttpMessageHandler` |  |
| `LoggingScopeHttpMessageHandler` |  |

## Microsoft.Extensions.Internal

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.extensions.internal?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `ISystemClock` |  |
| `SystemClock` |  |

## Microsoft.Extensions.Localization

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.extensions.localization?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `IResourceNamesCache` | GetOrAdd |
| `IStringLocalizer<T>` |  |
| `IStringLocalizerFactory` | Create |
| `IStringLocalizer` | GetAllStrings |
| `LocalizationOptions` |  |
| `LocalizedString` | ToString |
| `ResourceLocationAttribute` |  |
| `ResourceManagerStringLocalizerFactory` | Create |
| `ResourceManagerStringLocalizer` | GetAllStrings |
| `ResourceNamesCache` | GetOrAdd |
| `RootNamespaceAttribute` |  |
| `StringLocalizer<TResourceSource>` | GetAllStrings |
| `StringLocalizerExtensions` | GetAllStrings, GetString |

## Microsoft.Extensions.Logging

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `ActivityTrackingOptions` |  |
| `ConsoleLoggerExtensions` | AddConsole, AddConsoleFormatter, AddJsonConsole, AddSimpleConsole, AddSystemdConsole |
| `DebugLoggerFactoryExtensions` | AddDebug |
| `EventId` | Equals, GetHashCode, ToString |
| `EventLoggerFactoryExtensions` | AddEventLog |
| `EventSourceLoggerFactoryExtensions` | AddEventSourceLogger |
| `FilterLoggingBuilderExtensions` | AddFilter |
| `IExternalScopeProvider` | ForEachScope, Push |
| `ILogger<TCategoryName>` |  |
| `ILoggerFactory` | AddProvider, CreateLogger |
| `ILoggerProvider` | CreateLogger |
| `ILogger` | BeginScope, IsEnabled, Log |
| `ILoggingBuilder` |  |
| `ISupportExternalScope` | SetScopeProvider |
| `LogDefineOptions` |  |
| `LogLevel` |  |
| `Logger<T>` |  |
| `LoggerExtensions` | BeginScope, Log, LogCritical, LogDebug, LogError, LogInformation, LogTrace, LogWarning |
| `LoggerExternalScopeProvider` | ForEachScope, Push |
| `LoggerFactoryExtensions` | CreateLogger |
| `LoggerFactoryOptions` |  |
| `LoggerFactory` | AddProvider, Create, CreateLogger, Dispose |
| `LoggerFilterOptions` |  |
| `LoggerFilterRule` | ToString |
| `LoggerMessageAttribute` |  |
| `LoggerMessage` | Define, DefineScope |
| `LoggingBuilderExtensions` | AddConfiguration |
| `LoggingBuilderExtensions` | AddProvider, ClearProviders, Configure, SetMinimumLevel |
| `ProviderAliasAttribute` |  |
| `TraceSourceFactoryExtensions` | AddTraceSource |

## Microsoft.Extensions.Logging.Abstractions

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.abstractions?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `BufferedLogRecord` |  |
| `IBufferedLogger` | LogRecords |
| `LogEntry<TState>` |  |
| `NullLogger<T>` | BeginScope, IsEnabled, Log |
| `NullLoggerFactory` | AddProvider, CreateLogger, Dispose |
| `NullLoggerProvider` | CreateLogger, Dispose |
| `NullLogger` | BeginScope, IsEnabled, Log |

## Microsoft.Extensions.Logging.Configuration

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.configuration?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `ILoggerProviderConfiguration<T>` |  |
| `ILoggerProviderConfigurationFactory` | GetConfiguration |
| `LoggerProviderOptionsChangeTokenSource<TOptions, TProvider>` |  |
| `LoggerProviderOptions` | RegisterProviderOptions |
| `LoggingBuilderConfigurationExtensions` | AddConfiguration |

## Microsoft.Extensions.Logging.Console

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.console?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `ConfigurationConsoleLoggerSettings` | Reload, TryGetSwitch |
| `ConsoleFormatterNames` |  |
| `ConsoleFormatterOptions` |  |
| `ConsoleFormatter` | Write |
| `ConsoleLoggerFormat` |  |
| `ConsoleLoggerOptions` |  |
| `ConsoleLoggerProvider` | CreateLogger, Dispose, SetScopeProvider |
| `ConsoleLoggerQueueFullMode` |  |
| `ConsoleLoggerSettings` | Reload, TryGetSwitch |
| `IConsoleLoggerSettings` | Reload, TryGetSwitch |
| `JsonConsoleFormatterOptions` |  |
| `LoggerColorBehavior` |  |
| `SimpleConsoleFormatterOptions` |  |

## Microsoft.Extensions.Logging.Debug

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.debug?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `DebugLoggerProvider` | CreateLogger, Dispose |

## Microsoft.Extensions.Logging.EventLog

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.eventlog?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `EventLogLoggerProvider` | CreateLogger, Dispose, SetScopeProvider |
| `EventLogSettings` |  |

## Microsoft.Extensions.Logging.EventSource

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.eventsource?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `EventSourceLoggerProvider` | CreateLogger, Dispose |
| `LoggingEventSource.Keywords` |  |
| `LoggingEventSource` |  |

## Microsoft.Extensions.Logging.TraceSource

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.tracesource?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `TraceSourceLoggerProvider` | CreateLogger, Dispose |

## Microsoft.Extensions.ObjectPool

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.extensions.objectpool?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `DefaultObjectPool<T>` | Get, Return |
| `DefaultObjectPoolProvider` | Create |
| `DefaultPooledObjectPolicy<T>` | Create, Return |
| `IPooledObjectPolicy<T>` | Create, Return |
| `IResettable` | TryReset |
| `LeakTrackingObjectPool<T>` | Get, Return |
| `LeakTrackingObjectPoolProvider` | Create |
| `ObjectPool<T>` | Get, Return |
| `ObjectPoolProviderExtensions` | CreateStringBuilderPool |
| `ObjectPoolProvider` | Create |
| `ObjectPool` | Create |
| `PooledObjectPolicy<T>` | Create, Return |
| `StringBuilderPooledObjectPolicy` | Create, Return |

## Microsoft.Extensions.Options

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.extensions.options?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `ConfigurationChangeTokenSource<TOptions>` | GetChangeToken |
| `ConfigureFromConfigurationOptions<TOptions>` |  |
| `ConfigureNamedOptions<TOptions, TDep1, TDep2, TDep3, TDep4, TDep5>` | Configure |
| `ConfigureNamedOptions<TOptions, TDep1, TDep2, TDep3, TDep4>` | Configure |
| `ConfigureNamedOptions<TOptions, TDep1, TDep2, TDep3>` | Configure |
| `ConfigureNamedOptions<TOptions, TDep1, TDep2>` | Configure |
| `ConfigureNamedOptions<TOptions, TDep>` | Configure |
| `ConfigureNamedOptions<TOptions>` | Configure |
| `ConfigureOptions<TOptions>` | Configure |
| `DataAnnotationValidateOptions<TOptions>` | Validate |
| `IConfigureNamedOptions<TOptions>` | Configure |
| `IConfigureOptions<TOptions>` | Configure |
| `IOptions<TOptions>` |  |
| `IOptionsChangeTokenSource<TOptions>` | GetChangeToken |
| `IOptionsFactory<TOptions>` | Create |
| `IOptionsMonitor<TOptions>` | Get, OnChange |
| `IOptionsMonitorCache<TOptions>` | Clear, GetOrAdd, TryAdd, TryRemove |
| `IOptionsSnapshot<TOptions>` | Get |
| `IPostConfigureOptions<TOptions>` | PostConfigure |
| `IStartupValidator` | Validate |
| `IValidateOptions<TOptions>` | Validate |
| `NamedConfigureFromConfigurationOptions<TOptions>` |  |
| `OptionsBuilder<TOptions>` | Configure, PostConfigure, Validate |
| `OptionsCache<TOptions>` | Clear, GetOrAdd, TryAdd, TryRemove |
| `OptionsFactory<TOptions>` | Create |
| `OptionsManager<TOptions>` | Get |
| `OptionsMonitor<TOptions>` | Dispose, Get, OnChange |
| `OptionsMonitorExtensions` | OnChange |
| `OptionsValidationException` |  |
| `OptionsValidatorAttribute` |  |
| `OptionsWrapper<TOptions>` |  |
| `Options` | Create |
| `PostConfigureOptions<TOptions, TDep1, TDep2, TDep3, TDep4, TDep5>` | PostConfigure |
| `PostConfigureOptions<TOptions, TDep1, TDep2, TDep3, TDep4>` | PostConfigure |
| `PostConfigureOptions<TOptions, TDep1, TDep2, TDep3>` | PostConfigure |
| `PostConfigureOptions<TOptions, TDep1, TDep2>` | PostConfigure |
| `PostConfigureOptions<TOptions, TDep>` | PostConfigure |
| `PostConfigureOptions<TOptions>` | PostConfigure |
| `ValidateEnumeratedItemsAttribute` |  |
| `ValidateObjectMembersAttribute` |  |
| `ValidateOptions<TOptions, TDep1, TDep2, TDep3, TDep4, TDep5>` | Validate |
| `ValidateOptions<TOptions, TDep1, TDep2, TDep3, TDep4>` | Validate |
| `ValidateOptions<TOptions, TDep1, TDep2, TDep3>` | Validate |
| `ValidateOptions<TOptions, TDep1, TDep2>` | Validate |
| `ValidateOptions<TOptions, TDep>` | Validate |
| `ValidateOptions<TOptions>` | Validate |
| `ValidateOptionsResultBuilder` | AddError, AddResult, AddResults, Build, Clear |
| `ValidateOptionsResult` | Fail |

## Microsoft.Extensions.Primitives

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.extensions.primitives?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `CancellationChangeToken` | RegisterChangeCallback |
| `ChangeToken` | OnChange |
| `CompositeChangeToken` | RegisterChangeCallback |
| `Extensions` | Append |
| `IChangeToken` | RegisterChangeCallback |
| `InplaceStringBuilder` | Append, ToString |
| `StringSegmentComparer` | Compare, Equals, GetHashCode |
| `StringSegment` | AsMemory, AsSpan, Compare, EndsWith, Equals, GetHashCode, IndexOf, IndexOfAny, IsNullOrEmpty, LastIndexOf, Split, StartsWith, Subsegment, Substring, ToString, Trim, TrimEnd, TrimStart |
| `StringTokenizer.Enumerator` | Dispose, MoveNext, Reset |
| `StringTokenizer` | GetEnumerator |
| `StringValues.Enumerator` | Dispose, MoveNext |
| `StringValues` | Concat, Equals, GetEnumerator, GetHashCode, IsNullOrEmpty, ToArray, ToString |

## Microsoft.Extensions.Validation

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.extensions.validation?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `IValidatableInfoResolver` | TryGetValidatableParameterInfo, TryGetValidatableTypeInfo |
| `IValidatableInfo` | ValidateAsync |
| `SkipValidationAttribute` |  |
| `ValidatableParameterInfo` | ValidateAsync |
| `ValidatablePropertyInfo` | ValidateAsync |
| `ValidatableTypeAttribute` |  |
| `ValidatableTypeInfo` | ValidateAsync |
| `ValidateContext` |  |
| `ValidationErrorContext` |  |
| `ValidationOptions` | TryGetValidatableParameterInfo, TryGetValidatableTypeInfo |

## Microsoft.Extensions.WebEncoders

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.extensions.webencoders?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `WebEncoderOptions` |  |

## Microsoft.Extensions.WebEncoders.Testing

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.extensions.webencoders.testing?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `HtmlTestEncoder` | Encode, FindFirstCharacterToEncode, TryEncodeUnicodeScalar, WillEncode |
| `JavaScriptTestEncoder` | Encode, FindFirstCharacterToEncode, TryEncodeUnicodeScalar, WillEncode |
| `UrlTestEncoder` | Encode, FindFirstCharacterToEncode, TryEncodeUnicodeScalar, WillEncode |

## Microsoft.JSInterop

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.jsinterop?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `DotNetObjectReference<TValue>` | Dispose |
| `DotNetObjectReference` | Create |
| `DotNetStreamReference` | Dispose |
| `IJSInProcessObjectReference` | GetValue, Invoke, InvokeConstructor, SetValue |
| `IJSInProcessRuntime` | GetValue, Invoke, InvokeConstructor, SetValue |
| `IJSObjectReference` | GetValueAsync, InvokeAsync, InvokeConstructorAsync, SetValueAsync |
| `IJSRuntime` | GetValueAsync, InvokeAsync, InvokeConstructorAsync, SetValueAsync |
| `IJSStreamReference` | OpenReadStreamAsync |
| `JSCallResultType` |  |
| `JSDisconnectedException` |  |
| `JSException` |  |
| `JSInProcessObjectReferenceExtensions` | InvokeVoid |
| `JSInProcessRuntimeExtensions` | InvokeVoid |
| `JSInProcessRuntime` | GetValue, Invoke, InvokeConstructor, SetValue |
| `JSInvokableAttribute` |  |
| `JSObjectReferenceExtensions` | GetValueAsync, InvokeAsync, InvokeConstructorAsync, InvokeVoidAsync, SetValueAsync |
| `JSRuntimeExtensions` | GetValueAsync, InvokeAsync, InvokeConstructorAsync, InvokeVoidAsync, SetValueAsync |
| `JSRuntime` | Dispose, GetValueAsync, InvokeAsync, InvokeConstructorAsync, SetValueAsync |

## Microsoft.JSInterop.Implementation

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.jsinterop.implementation?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `JSInProcessObjectReference` | Dispose, GetValue, Invoke, InvokeConstructor, SetValue |
| `JSObjectReferenceJsonWorker` | ReadJSObjectReferenceIdentifier, WriteJSObjectReference |
| `JSObjectReference` | DisposeAsync, GetValueAsync, InvokeAsync, InvokeConstructorAsync, SetValueAsync |
| `JSStreamReference` |  |

## Microsoft.JSInterop.Infrastructure

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.jsinterop.infrastructure?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `DotNetDispatcher` | BeginInvokeDotNet, EndInvokeJS, Invoke, ReceiveByteArray |
| `DotNetInvocationInfo` |  |
| `DotNetInvocationResult` |  |
| `IJSVoidResult` |  |
| `JSCallType` |  |
| `JSInvocationInfo` |  |

## Microsoft.Net.Http.Headers

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/microsoft.net.http.headers?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `CacheControlHeaderValue` | Equals, GetHashCode, Parse, ToString, TryParse |
| `ContentDispositionHeaderValueIdentityExtensions` | IsFileDisposition, IsFormDisposition |
| `ContentDispositionHeaderValue` | Equals, GetHashCode, Parse, SetHttpFileName, SetMimeFileName, ToString, TryParse |
| `ContentRangeHeaderValue` | Equals, GetHashCode, Parse, ToString, TryParse |
| `CookieHeaderValue` | Equals, GetHashCode, Parse, ParseList, ParseStrictList, ToString, TryParse, TryParseList, TryParseStrictList |
| `EntityTagHeaderValue` | Compare, Equals, GetHashCode, Parse, ParseList, ParseStrictList, ToString, TryParse, TryParseList, TryParseStrictList |
| `HeaderNames` |  |
| `HeaderQuality` |  |
| `HeaderUtilities` | ContainsCacheDirective, EscapeAsQuotedString, FormatDate, FormatNonNegativeInt64, IsQuoted, RemoveQuotes, TryParseDate, TryParseNonNegativeInt32, TryParseNonNegativeInt64, TryParseSeconds, UnescapeAsQuotedString |
| `MediaTypeHeaderValueComparer` | Compare |
| `MediaTypeHeaderValue` | Copy, CopyAsReadOnly, Equals, GetHashCode, IsSubsetOf, MatchesMediaType, Parse, ParseList, ParseStrictList, ToString, TryParse, TryParseList, TryParseStrictList |
| `NameValueHeaderValue` | Copy, CopyAsReadOnly, Equals, Find, GetHashCode, GetUnescapedValue, Parse, ParseList, ParseStrictList, SetAndEscapeValue, ToString, TryParse, TryParseList, TryParseStrictList |
| `RangeConditionHeaderValue` | Equals, GetHashCode, Parse, ToString, TryParse |
| `RangeHeaderValue` | Equals, GetHashCode, Parse, ToString, TryParse |
| `RangeItemHeaderValue` | Equals, GetHashCode, ToString |
| `SameSiteMode` |  |
| `SetCookieHeaderValue` | AppendToStringBuilder, Equals, GetHashCode, Parse, ParseList, ParseStrictList, ToString, TryParse, TryParseList, TryParseStrictList |
| `StringWithQualityHeaderValueComparer` | Compare |
| `StringWithQualityHeaderValue` | Equals, GetHashCode, Parse, ParseList, ParseStrictList, ToString, TryParse, TryParseList, TryParseStrictList |

## System.Diagnostics

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.diagnostics?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `EntryWrittenEventArgs` |  |
| `EntryWrittenEventHandler` | BeginInvoke, EndInvoke |
| `EventInstance` |  |
| `EventLogEntryCollection` | CopyTo, GetEnumerator |
| `EventLogEntryType` |  |
| `EventLogEntry` | Equals |
| `EventLogTraceListener` | Close, TraceData, TraceEvent, Write, WriteLine |
| `EventLog` | BeginInit, Clear, Close, CreateEventSource, Delete, DeleteEventSource, EndInit, Exists, GetEventLogs, LogNameFromSourceName, ModifyOverflowPolicy, RegisterDisplayName, SourceExists, WriteEntry, WriteEvent |
| `EventSourceCreationData` |  |
| `OverflowAction` |  |

## System.Diagnostics.Eventing.Reader

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.diagnostics.eventing.reader?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `EventBookmark` |  |
| `EventKeyword` |  |
| `EventLevel` |  |
| `EventLogConfiguration` | Dispose, SaveChanges |
| `EventLogException` | GetObjectData |
| `EventLogInformation` |  |
| `EventLogInvalidDataException` |  |
| `EventLogIsolation` |  |
| `EventLogLink` |  |
| `EventLogMode` |  |
| `EventLogNotFoundException` |  |
| `EventLogPropertySelector` | Dispose |
| `EventLogProviderDisabledException` |  |
| `EventLogQuery` |  |
| `EventLogReader` | CancelReading, Dispose, ReadEvent, Seek |
| `EventLogReadingException` |  |
| `EventLogRecord` | FormatDescription, GetPropertyValues, ToXml |
| `EventLogSession` | CancelCurrentOperations, ClearLog, Dispose, ExportLog, ExportLogAndMessages, GetLogInformation, GetLogNames, GetProviderNames |
| `EventLogStatus` |  |
| `EventLogType` |  |
| `EventLogWatcher` | Dispose |
| `EventMetadata` |  |
| `EventOpcode` |  |
| `EventProperty` |  |
| `EventRecordWrittenEventArgs` |  |
| `EventRecord` | Dispose, FormatDescription, ToXml |
| `EventTask` |  |
| `PathType` |  |
| `ProviderMetadata` | Dispose |
| `SessionAuthentication` |  |
| `StandardEventKeywords` |  |
| `StandardEventLevel` |  |
| `StandardEventOpcode` |  |
| `StandardEventTask` |  |

## System.Formats.Cbor

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.formats.cbor?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `CborConformanceMode` |  |
| `CborContentException` |  |
| `CborReaderState` |  |
| `CborReader` | PeekState, PeekTag, ReadBigInteger, ReadBoolean, ReadByteString, ReadCborNegativeIntegerRepresentation, ReadDateTimeOffset, ReadDecimal, ReadDefiniteLengthByteString, ReadDefiniteLengthTextStringBytes, ReadDouble, ReadEncodedValue, ReadEndArray, ReadEndIndefiniteLengthByteString, ReadEndIndefiniteLengthTextString, ReadEndMap, ReadHalf, ReadInt32, ReadInt64, ReadNull, ReadSimpleValue, ReadSingle, ReadStartArray, ReadStartIndefiniteLengthByteString, ReadStartIndefiniteLengthTextString, ReadStartMap, ReadTag, ReadTextString, ReadUInt32, ReadUInt64, ReadUnixTimeSeconds, Reset, SkipToParent, SkipValue, TryReadByteString, TryReadTextString |
| `CborSimpleValue` |  |
| `CborTag` |  |
| `CborWriter` | Encode, Reset, TryEncode, WriteBigInteger, WriteBoolean, WriteByteString, WriteCborNegativeIntegerRepresentation, WriteDateTimeOffset, WriteDecimal, WriteDouble, WriteEncodedValue, WriteEndArray, WriteEndIndefiniteLengthByteString, WriteEndIndefiniteLengthTextString, WriteEndMap, WriteHalf, WriteInt32, WriteInt64, WriteNull, WriteSimpleValue, WriteSingle, WriteStartArray, WriteStartIndefiniteLengthByteString, WriteStartIndefiniteLengthTextString, WriteStartMap, WriteTag, WriteTextString, WriteUInt32, WriteUInt64, WriteUnixTimeSeconds |

## System.Net.Http

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.net.http?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `HttpClientFactoryExtensions` | CreateClient |
| `HttpMessageHandlerFactoryExtensions` | CreateHandler |
| `IHttpClientFactory` | CreateClient |
| `IHttpMessageHandlerFactory` | CreateHandler |

## System.Security.Claims

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.security.claims?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `PrincipalExtensions` | FindFirstValue |

## System.Security.Cryptography.Xml

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.security.cryptography.xml?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `CipherData` | GetXml, LoadXml |
| `CipherReference` | GetXml, LoadXml |
| `DSAKeyValue` | GetXml, LoadXml |
| `DataObject` | GetXml, LoadXml |
| `DataReference` |  |
| `EncryptedData` | GetXml, LoadXml |
| `EncryptedKey` | AddReference, GetXml, LoadXml |
| `EncryptedReference` | AddTransform, GetXml, LoadXml |
| `EncryptedType` | AddProperty, GetXml, LoadXml |
| `EncryptedXml` | AddKeyNameMapping, ClearKeyNameMappings, DecryptData, DecryptDocument, DecryptEncryptedKey, DecryptKey, Encrypt, EncryptData, EncryptKey, GetDecryptionIV, GetDecryptionKey, GetIdElement, ReplaceData, ReplaceElement |
| `EncryptionMethod` | GetXml, LoadXml |
| `EncryptionPropertyCollection` | Add, Clear, Contains, CopyTo, GetEnumerator, IndexOf, Insert, Item, Remove, RemoveAt |
| `EncryptionProperty` | GetXml, LoadXml |
| `IRelDecryptor` | Decrypt |
| `KeyInfoClause` | GetXml, LoadXml |
| `KeyInfoEncryptedKey` | GetXml, LoadXml |
| `KeyInfoName` | GetXml, LoadXml |
| `KeyInfoNode` | GetXml, LoadXml |
| `KeyInfoRetrievalMethod` | GetXml, LoadXml |
| `KeyInfoX509Data` | AddCertificate, AddIssuerSerial, AddSubjectKeyId, AddSubjectName, GetXml, LoadXml |
| `KeyInfo` | AddClause, GetEnumerator, GetXml, LoadXml |
| `KeyReference` |  |
| `RSAKeyValue` | GetXml, LoadXml |
| `ReferenceList` | Add, Clear, Contains, CopyTo, GetEnumerator, IndexOf, Insert, Item, Remove, RemoveAt |
| `Reference` | AddTransform, GetXml, LoadXml |
| `Signature` | AddObject, GetXml, LoadXml |
| `SignedInfo` | AddReference, CopyTo, GetEnumerator, GetXml, LoadXml |
| `SignedXml` | AddObject, AddReference, CheckSignature, CheckSignatureReturningKey, ComputeSignature, GetIdElement, GetXml, LoadXml |
| `TransformChain` | Add, GetEnumerator |
| `Transform` | GetDigestedOutput, GetOutput, GetXml, LoadInnerXml, LoadInput |
| `XmlDecryptionTransform` | AddExceptUri, GetOutput, LoadInnerXml, LoadInput |
| `XmlDsigBase64Transform` | GetOutput, LoadInnerXml, LoadInput |
| `XmlDsigC14NTransform` | GetDigestedOutput, GetOutput, LoadInnerXml, LoadInput |
| `XmlDsigC14NWithCommentsTransform` |  |
| `XmlDsigEnvelopedSignatureTransform` | GetOutput, LoadInnerXml, LoadInput |
| `XmlDsigExcC14NTransform` | GetDigestedOutput, GetOutput, LoadInnerXml, LoadInput |
| `XmlDsigExcC14NWithCommentsTransform` |  |
| `XmlDsigXPathTransform` | GetOutput, LoadInnerXml, LoadInput |
| `XmlDsigXsltTransform` | GetOutput, LoadInnerXml, LoadInput |
| `XmlLicenseTransform` | GetOutput, LoadInnerXml, LoadInput |

## System.Threading.RateLimiting

[Справка Microsoft](https://learn.microsoft.com/dotnet/api/system.threading.ratelimiting?view=aspnetcore-10.0)

| Тип | Методы |
|---|---|
| `ConcurrencyLimiterOptions` |  |
| `ConcurrencyLimiter` | GetStatistics |
| `FixedWindowRateLimiterOptions` |  |
| `FixedWindowRateLimiter` | GetStatistics, TryReplenish |
| `MetadataName<T>` | Equals, GetHashCode, ToString |
| `MetadataName` | Create |
| `PartitionedRateLimiter<TResource>` | AcquireAsync, AttemptAcquire, Dispose, DisposeAsync, GetStatistics, WithTranslatedKey |
| `PartitionedRateLimiter` | Create, CreateChained |
| `QueueProcessingOrder` |  |
| `RateLimitLease` | Dispose, GetAllMetadata, TryGetMetadata |
| `RateLimitPartition<TKey>` |  |
| `RateLimitPartition` | Get, GetConcurrencyLimiter, GetFixedWindowLimiter, GetNoLimiter, GetSlidingWindowLimiter, GetTokenBucketLimiter |
| `RateLimiterStatistics` |  |
| `RateLimiter` | AcquireAsync, AttemptAcquire, CreateChained, Dispose, DisposeAsync, GetStatistics |
| `ReplenishingRateLimiter` | TryReplenish |
| `SlidingWindowRateLimiterOptions` |  |
| `SlidingWindowRateLimiter` | GetStatistics, TryReplenish |
| `TokenBucketRateLimiterOptions` |  |
| `TokenBucketRateLimiter` | GetStatistics, TryReplenish |


