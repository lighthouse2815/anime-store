using System.Net.Http.Headers;

namespace AnimeStore.Api.Services;

public class AuthHeaderHandler(TokenStore tokens) : DelegatingHandler
{
    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        if (!string.IsNullOrWhiteSpace(tokens.Token) &&
            request.Headers.Authorization is null)
        {
            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", tokens.Token);
        }

        return base.SendAsync(request, cancellationToken);
    }
}
