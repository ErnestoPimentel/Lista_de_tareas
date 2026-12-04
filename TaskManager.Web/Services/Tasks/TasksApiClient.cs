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
        if(!_tokenSession.IsAuthenticated ||
            string.IsNullOrWhiteSpace(_tokenSession.AccessToken))
        {
            throw new UnauthorizedAccessException("La sesión venció. Inicia sesión nuevamente.");
        }

        using var request = new HttpRequestMessage(HttpMethod.Get, "api/tasks");

        request.Headers.Authorization = new AuthenticationHeaderValue(
            "Bearer",
            _tokenSession.AccessToken
        );

        using var response = await _httpClient.SendAsync(
            request,
            cancellationToken
        );

        if(response.StatusCode == HttpStatusCode.Unauthorized)
        {
            throw new UnauthorizedAccessException("La sesión venció. Inicia sesión nuevamente.");
        }

        response.EnsureSuccessStatusCode();

        var tasks = await response.Content
            .ReadFromJsonAsync<IReadOnlyCollection<TaskResponse>>(
            cancellationToken: cancellationToken);

        return tasks ?? Array.Empty<TaskResponse>();

    }
}
