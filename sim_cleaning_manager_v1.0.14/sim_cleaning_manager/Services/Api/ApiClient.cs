using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using sim_cleaning_manager.Constants;
using sim_cleaning_manager.Services.Storage;

namespace sim_cleaning_manager.Services.Api;

public sealed class ApiClient
{
	private readonly HttpClient _httpClient;
	private readonly TokenStorage _tokenStorage;
	private static readonly JsonSerializerOptions JsonOptions = new()
	{
		PropertyNameCaseInsensitive = true
	};

	public ApiClient(TokenStorage tokenStorage)
	{
		_tokenStorage = tokenStorage;
		_httpClient = new HttpClient
		{
			BaseAddress = new Uri(ApiConfig.BaseUrl, UriKind.Absolute),
			Timeout = TimeSpan.FromSeconds(30)
		};
	}

	public async Task<TResponse?> GetAsync<TResponse>(
		string endpoint,
		CancellationToken cancellationToken = default)
	{
		using var request = await CreateRequestAsync(HttpMethod.Get, endpoint);
		using var response = await _httpClient.SendAsync(request, cancellationToken);
		return await ReadResponseAsync<TResponse>(response, cancellationToken);
	}

	public async Task<TResponse?> PostAsync<TRequest, TResponse>(
		string endpoint,
		TRequest requestBody,
		CancellationToken cancellationToken = default)
	{
		using var request = await CreateRequestAsync(HttpMethod.Post, endpoint);
		request.Content = JsonContent.Create(requestBody, options: JsonOptions);
		using var response = await _httpClient.SendAsync(request, cancellationToken);
		return await ReadResponseAsync<TResponse>(response, cancellationToken);
	}

	public async Task PostAsync<TRequest>(
		string endpoint,
		TRequest requestBody,
		CancellationToken cancellationToken = default)
	{
		using var request = await CreateRequestAsync(HttpMethod.Post, endpoint);
		request.Content = JsonContent.Create(requestBody, options: JsonOptions);
		using var response = await _httpClient.SendAsync(request, cancellationToken);
		await EnsureSuccessAsync(response, cancellationToken);
	}

	public async Task<TResponse?> PutAsync<TRequest, TResponse>(
		string endpoint,
		TRequest requestBody,
		CancellationToken cancellationToken = default)
	{
		using var request = await CreateRequestAsync(HttpMethod.Put, endpoint);
		request.Content = JsonContent.Create(requestBody, options: JsonOptions);
		using var response = await _httpClient.SendAsync(request, cancellationToken);
		return await ReadResponseAsync<TResponse>(response, cancellationToken);
	}

	public async Task DeleteAsync(
		string endpoint,
		CancellationToken cancellationToken = default)
	{
		using var request = await CreateRequestAsync(HttpMethod.Delete, endpoint);
		using var response = await _httpClient.SendAsync(request, cancellationToken);
		await EnsureSuccessAsync(response, cancellationToken);
	}

	private async Task<HttpRequestMessage> CreateRequestAsync(
		HttpMethod method,
		string endpoint)
	{
		var request = new HttpRequestMessage(method, endpoint);
		var token = await _tokenStorage.GetTokenAsync();

		if (!string.IsNullOrWhiteSpace(token))
		{
			request.Headers.Authorization =
				new AuthenticationHeaderValue("Bearer", token);
		}

		request.Headers.Accept.Add(
			new MediaTypeWithQualityHeaderValue("application/json"));

		return request;
	}

	private static async Task<TResponse?> ReadResponseAsync<TResponse>(
		HttpResponseMessage response,
		CancellationToken cancellationToken)
	{
		await EnsureSuccessAsync(response, cancellationToken);
		return await response.Content.ReadFromJsonAsync<TResponse>(
			JsonOptions,
			cancellationToken);
	}

	private static async Task EnsureSuccessAsync(
		HttpResponseMessage response,
		CancellationToken cancellationToken)
	{
		if (response.IsSuccessStatusCode)
			return;

		var statusCode = response.StatusCode;
		var message = statusCode switch
		{
			HttpStatusCode.Unauthorized =>
				"Authentication failed or your session has expired.",
			HttpStatusCode.Forbidden =>
				"You do not have permission to perform this action.",
			HttpStatusCode.NotFound =>
				"The requested resource was not found.",
			HttpStatusCode.BadRequest =>
				"The request could not be accepted by the server.",
			_ =>
				$"The server returned an error ({(int)statusCode})."
		};

		throw new ApiException(statusCode, message);
	}
}

public sealed class ApiException : Exception
{
	public HttpStatusCode StatusCode { get; }

	public ApiException(HttpStatusCode statusCode, string message)
		: base(message)
	{
		StatusCode = statusCode;
	}
}
