using SushinelliSukaldea.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace SushinelliSukaldea.Services
{
    public sealed class SushinelliApi : ISushinelliApi
    {
        private readonly HttpClient _http;

        public SushinelliApi(HttpClient http)
        {
            _http = http;
            _http.BaseAddress = new Uri(ApiEndpoints.BaseUrl);
            _http.Timeout = TimeSpan.FromSeconds(10);
        }

        public async Task<IReadOnlyList<SukaldekoPlatera>> LortuPrestatzekoPlaterakAsync(CancellationToken ct = default(CancellationToken))
        {
            var data = await _http.GetFromJsonAsync<List<SukaldekoPlatera>>(ApiEndpoints.SukaldeaPendienteak, ct);
            return data ?? new List<SukaldekoPlatera>();
        }

        public async Task<ApiResult> MarkatuPrestatutaAsync(IEnumerable<int> itemIds, CancellationToken ct = default(CancellationToken))
        {
            var json = JsonSerializer.Serialize(itemIds.ToArray());
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var resp = await _http.PostAsync(ApiEndpoints.MarkatuPrestatuta, content, ct);

            if (resp.IsSuccessStatusCode)
                return ApiResult.Ok();

            var body = await resp.Content.ReadAsStringAsync();
            return ApiResult.Fail($"Errorea APIan: {(int)resp.StatusCode} {resp.ReasonPhrase ?? ""} {body}");
        }
    }
}
