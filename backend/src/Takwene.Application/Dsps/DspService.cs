using Microsoft.EntityFrameworkCore;
using Takwene.Application.Common;

namespace Takwene.Application.Dsps;

public record DspDto(int Id, string Name);

public interface IDspService
{
    Task<IReadOnlyList<DspDto>> GetAllAsync(CancellationToken ct);
}

public class DspService(IApplicationDbContext db) : IDspService
{
    public async Task<IReadOnlyList<DspDto>> GetAllAsync(CancellationToken ct) =>
        await db.Dsps.AsNoTracking().OrderBy(d => d.Name).Select(d => new DspDto(d.Id, d.Name)).ToListAsync(ct);
}
