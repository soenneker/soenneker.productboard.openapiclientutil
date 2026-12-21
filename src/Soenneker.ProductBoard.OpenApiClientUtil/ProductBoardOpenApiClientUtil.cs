using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;
using Soenneker.Extensions.ValueTask;
using Soenneker.ProductBoard.HttpClients.Abstract;
using Soenneker.ProductBoard.OpenApiClientUtil.Abstract;
using Soenneker.ProductBoard.OpenApiClient;
using Soenneker.Utils.AsyncSingleton;

namespace Soenneker.ProductBoard.OpenApiClientUtil;

/// <inheritdoc cref="IProductBoardOpenApiClientUtil" />
public sealed class ProductBoardOpenApiClientUtil : IProductBoardOpenApiClientUtil
{
    private static readonly AnonymousAuthenticationProvider _authenticationProvider = new();
    private readonly AsyncSingleton<ProductBoardOpenApiClient> _client;

    public ProductBoardOpenApiClientUtil(IProductBoardOpenApiHttpClient httpClientUtil)
    {
        _client = new AsyncSingleton<ProductBoardOpenApiClient>(httpClientUtil, static async (state, token) =>
        {
            var clientProvider = (IProductBoardOpenApiHttpClient)state;
            HttpClient httpClient = await clientProvider.Get(token).NoSync();

            var requestAdapter = new HttpClientRequestAdapter(_authenticationProvider, httpClient: httpClient)
            {
                BaseUrl = httpClient.BaseAddress!.ToString().TrimEnd('/')
            };

            return new ProductBoardOpenApiClient(requestAdapter);
        });
    }

    public ValueTask<ProductBoardOpenApiClient> Get(CancellationToken cancellationToken = default)
    {
        return _client.Get(cancellationToken);
    }

    public void Dispose()
    {
        _client.Dispose();
    }

    public ValueTask DisposeAsync()
    {
        return _client.DisposeAsync();
    }
}
