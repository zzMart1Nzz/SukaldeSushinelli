using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SushinelliSukaldea.Models;

namespace SushinelliSukaldea.Services
{
    public interface ISushinelliApi
    {
        Task<IReadOnlyList<SukaldekoPlatera>> LortuPrestatzekoPlaterakAsync(CancellationToken ct = default(CancellationToken));
        Task<ApiResult> MarkatuPrestatutaAsync(IEnumerable<int> itemIds, CancellationToken ct = default(CancellationToken));
    }
}
