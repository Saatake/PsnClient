namespace PsnClient.PlaygroundApi.Dtos;

public sealed record NpssoAuthRequest(string Npsso);

public sealed record RefreshTokenRequest(string RefreshToken);
