using System;
using System.Threading.Tasks;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Networking;

namespace ThreeDEducation.API
{
    /// <summary>
    /// Требует пакет "Newtonsoft Json" (com.unity.nuget.newtonsoft-json) через Package Manager.
    /// </summary>
    public class ApiClient
    {
        private readonly string _baseUrl;
        private string _accessToken;

        public ApiClient(string baseUrl)
        {
            _baseUrl = baseUrl.TrimEnd('/');
        }

        public void SetAccessToken(string accessToken)
        {
            _accessToken = accessToken;
        }

        public async Task<T> GetAsync<T>(string path)
        {
            using var request = UnityWebRequest.Get(_baseUrl + path);
            ApplyHeaders(request);

            await SendAsync(request);

            return JsonConvert.DeserializeObject<T>(request.downloadHandler.text);
        }

        public Task<TResponse> PostAsync<TRequest, TResponse>(string path, TRequest body)
        {
            return SendWithBodyAsync<TRequest, TResponse>(UnityWebRequest.kHttpVerbPOST, path, body);
        }

        public Task<TResponse> PutAsync<TRequest, TResponse>(string path, TRequest body)
        {
            return SendWithBodyAsync<TRequest, TResponse>(UnityWebRequest.kHttpVerbPUT, path, body);
        }

        public async Task DeleteAsync(string path)
        {
            using var request = UnityWebRequest.Delete(_baseUrl + path);
            request.downloadHandler = new DownloadHandlerBuffer();
            ApplyHeaders(request);

            await SendAsync(request);
        }

        private async Task<TResponse> SendWithBodyAsync<TRequest, TResponse>(string method, string path, TRequest body)
        {
            var json = JsonConvert.SerializeObject(body);
            using var request = new UnityWebRequest(_baseUrl + path, method);
            var bodyRaw = System.Text.Encoding.UTF8.GetBytes(json);
            request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");
            ApplyHeaders(request);

            await SendAsync(request);

            return JsonConvert.DeserializeObject<TResponse>(request.downloadHandler.text);
        }

        private void ApplyHeaders(UnityWebRequest request)
        {
            if (!string.IsNullOrEmpty(_accessToken))
            {
                request.SetRequestHeader("Authorization", $"Bearer {_accessToken}");
            }
        }

        private static Task SendAsync(UnityWebRequest request)
        {
            var tcs = new TaskCompletionSource<bool>();

            request.SendWebRequest().completed += _ =>
            {
                if (request.result != UnityWebRequest.Result.Success)
                {
                    tcs.SetException(new Exception($"{request.method} {request.url} failed: {request.error}"));
                }
                else
                {
                    tcs.SetResult(true);
                }
            };

            return tcs.Task;
        }
    }
}
