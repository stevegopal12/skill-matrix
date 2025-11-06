using Microsoft.JSInterop;
using System.Net;
using System.Net.Http.Headers;

namespace SkillMapping.Client
{
    public class JwtAuthorizationMessageHandler : DelegatingHandler
    {
        private readonly IJSRuntime _js;
        private readonly Lazy<Task<IJSObjectReference>> _moduleTask;

        public JwtAuthorizationMessageHandler(IJSRuntime js)
        {
            _js = js;
            _moduleTask = new Lazy<Task<IJSObjectReference>>(() =>
                js.InvokeAsync<IJSObjectReference>(
                    "import", "./js/authInterceptor.js").AsTask());
        }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken)
        {

            if (_js is IJSInProcessRuntime)
            {
 
                await SetAuthorizationHeader(request);
            }
            else
            {

                await Task.Delay(100, cancellationToken);
                await SetAuthorizationHeader(request);
            }

            var response = await base.SendAsync(request, cancellationToken);

            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                await HandleUnauthorizedResponse();
            }

            return response;
        }

        private async Task SetAuthorizationHeader(HttpRequestMessage request)
        {
            try
            {
                var token = await _js.InvokeAsync<string>("sessionStorage.getItem", "accessToken");
                if (!string.IsNullOrEmpty(token))
                {
                    request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
                }
            }
            catch (JSException ex) when (ex.Message.Contains("has not been initialized"))
            {

                Console.WriteLine("JS Runtime not available, next step authorization header");
            }
            catch (InvalidOperationException)
            {
              
                Console.WriteLine("JS Interop not available");
            }
        }

        private async Task HandleUnauthorizedResponse()
        {
            /// DO SOME THING
        }
    }
}