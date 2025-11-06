using SkillMapping.Shared.DTOs;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace SkillMapping.Shared.Utilities
{
    public class ClientRequest
    {
        public static async Task<string> SendAsync(HttpClient client, HttpMethod method, string url, HttpContent? content, string? csrfToken = null)
        {
            var request = new HttpRequestMessage(method, url);
            // Add CSRF token if provided
            if (!string.IsNullOrEmpty(csrfToken))
            {
                request.Headers.Add("RequestVerificationToken", csrfToken);
            }

            if (content != null)
            {
                request.Content = content;
            }
            //var response = await client.SendAsync(request);
            HttpResponseMessage response = await client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead);
            if (response.IsSuccessStatusCode)
            {
                //throw new HttpRequestException($"Error fetching data: {response.StatusCode}");
                response.EnsureSuccessStatusCode();
            }
            
            var jsonString = await response.Content.ReadAsStringAsync();
            return jsonString;
        }

        /// <summary>
        /// Generic function to call API
        /// </summary>
        /// <typeparam name="T">T is DTO or dynamic with 3rd party API</typeparam>
        /// <param name="client">HttpClient</param>
        /// <param name="method">Request Method</param>
        /// <param name="url">URL endpoint</param>
        /// <param name="content">Has data or not</param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public static async Task<T> SendAndGetDataAsync<T>(HttpClient client, HttpMethod method, string url, HttpContent? content, string? csrfToken = null)
        {
            var res = await SendAsync(client, method, url, content, csrfToken);
            var typeOfObject = typeof(T).Name;
            if (typeOfObject == "BaseResponse" || typeOfObject == "Object")
            {
                try
                {
                    return JsonConvert.DeserializeObject<T>(res) ?? default(T)!;
                }
                catch (JsonException)
                {
                    throw new Exception(res);
                }
            }

            // Parse BaseResponse data to DTO
            var baseResponse = JsonConvert.DeserializeObject<BaseResponse>(res);
            if (baseResponse == null)
            {
                throw new Exception($"Error: {baseResponse?.Message ?? "Failed to fetch data."}");
            }
            if (baseResponse.Data == null) return default(T)!;
            var data = baseResponse.Data.ToString();
            return JsonConvert.DeserializeObject<T>(data!) ?? default(T)!;
        }

        public static async Task<T> SendAsJsonAsync<T>(HttpClient client, HttpMethod method, string url, object? data = null, string? csrfToken = null)
        {
            var content = data == null ? null : new StringContent(JsonConvert.SerializeObject(data), null, "application/json");
            var res = await SendAndGetDataAsync<T>(client, method, url, content, csrfToken);
            return res;
        }

        public static async Task<T> SendAsFormDataAsync<T>(HttpClient client, HttpMethod method, string url, List<KeyValuePair<string, string>>? data = null, string? csrfToken = null)
        {
            var content = data == null ? null : new FormUrlEncodedContent(data);
            var res = await SendAndGetDataAsync<T>(client, method, url, content, csrfToken);
            return res;
        }
    }
}
