namespace sim_cleaning_manager.Services.Storage;

public sealed class TokenStorage
{
	private const string TokenKey = "auth_token";

	public Task<string?> GetTokenAsync() =>
		SecureStorage.Default.GetAsync(TokenKey);

	public async Task SaveTokenAsync(string token)
	{
		if (string.IsNullOrWhiteSpace(token))
			throw new ArgumentException("Token cannot be empty.", nameof(token));

		await SecureStorage.Default.SetAsync(TokenKey, token);
	}

	public async Task<bool> HasTokenAsync() =>
		!string.IsNullOrWhiteSpace(await GetTokenAsync());

	public void RemoveToken() => SecureStorage.Default.Remove(TokenKey);
}
