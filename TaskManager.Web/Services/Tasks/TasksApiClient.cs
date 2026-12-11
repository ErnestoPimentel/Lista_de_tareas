using Microsoft.AspNetCore.Components;
using System.Net;
using System.Net.Http.Headers;
using TaskManager.Application.DTOs.Tasks;
using TaskManager.Web.Services.Authentication;

namespace TaskManager.Web.Services.Tasks;

public sealed class TasksApiClient
{
    private readonly HttpClient _httpClient;
    private readonly TokenSession _tokenSession;

    public TasksApiClient(HttpClient httpClient, TokenSession tokenSession, NavigationManager navigationManager)
    {
        _httpClient = httpClient;
        _tokenSession = tokenSession;
        _httpClient.BaseAddress = new Uri(navigationManager.BaseUri);
    }

    public async Task<IReadOnlyCollection<TaskResponse>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        using var request = CreateAuthenticatedRequest(HttpMethod.Get, "api/tasks");

        using var response = await _httpClient.SendAsync(
            request,
            cancellationToken);
        EnsureAuthorizedResponse(response);
        response.EnsureSuccessStatusCode();

        var tasks = await response.Content
            .ReadFromJsonAsync<IReadOnlyCollection<TaskResponse>>(
                cancellationToken: cancellationToken);

        return tasks ?? Array.Empty<TaskResponse>();
    }

    public async Task<TaskResponse> CreateAsync(
        CreateTaskRequest task,
        CancellationToken cancellationToken = default)
    {
        using var request = CreateAuthenticatedRequest(
            HttpMethod.Post,
            "api/tasks");

        request.Content = JsonContent.Create(task);

        using var response = await _httpClient.SendAsync(
            request,
            cancellationToken);

        EnsureAuthorizedResponse(response);

        response.EnsureSuccessStatusCode();

        var createdTask = await response.Content
            .ReadFromJsonAsync<TaskResponse>(
            cancellationToken: cancellationToken);

        return createdTask ?? throw new InvalidOperationException("La API no devolvió la tarea creada");
    }

    private HttpRequestMessage CreateAuthenticatedRequest(
        HttpMethod method,
        string uri)
    {
        if(!_tokenSession.IsAuthenticated || string.IsNullOrWhiteSpace(_tokenSession.AccessToken))
        {
            throw new UnauthorizedAccessException("La sesión venció. Inicia sesión nuevamente");
        }

        var request = new HttpRequestMessage(method, uri);
        request.Headers.Authorization = new AuthenticationHeaderValue(
            "Bearer",
            _tokenSession.AccessToken);

        return request;
    }

    private static void EnsureAuthorizedResponse(
        HttpResponseMessage response)
    {
        if(response.StatusCode == HttpStatusCode.Unauthorized)
        {
            throw new UnauthorizedAccessException("La sesión venció. Inicia sesión nuevamente.");
        }
    }
}
