using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SushinelliSukaldea.Models;
using SushinelliSukaldea.Services;

namespace SushinelliSukaldea.Controllers
{
    public sealed class SukaldeaKontroladorea
    {
        private readonly ISushinelliApi _api;

        public ObservableCollection<SukaldekoPlatera> PrestatzekoPlaterak { get; }

        public SukaldeaKontroladorea(ISushinelliApi api)
        {
            _api = api;
            PrestatzekoPlaterak = new ObservableCollection<SukaldekoPlatera>();
        }

        public async Task KargatuAsync(CancellationToken ct = default(CancellationToken))
        {
            PrestatzekoPlaterak.Clear();
            var items = await _api.LortuPrestatzekoPlaterakAsync(ct);
            foreach (var it in items)
                PrestatzekoPlaterak.Add(it);
        }

        public async Task<ApiResult> PrestatuEginAsync(IEnumerable<SukaldekoPlatera> aukeratuak, CancellationToken ct = default(CancellationToken))
        {
            var list = aukeratuak.ToList();
            if (list.Count == 0)
                return ApiResult.Fail("Ez duzu ezer aukeratu.");

            var ids = list.Select(x => x.Id).ToArray();
            var result = await _api.MarkatuPrestatutaAsync(ids, ct);

            if (!result.Ondo)
                return result;

            foreach (var it in list)
                PrestatzekoPlaterak.Remove(it);

            return ApiResult.Ok("Mezua iritsi zaio");
        }
    }
}
