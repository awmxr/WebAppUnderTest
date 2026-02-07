using RestSharp;

namespace EPShop.Services
{
    public interface IApiHelper
    {
        Task<RestResponse<T>> RestSharpAsync<T>(string baseUrl, string webServiceAddress, Method methodType, object body = null, bool addToken = false);
    }
}