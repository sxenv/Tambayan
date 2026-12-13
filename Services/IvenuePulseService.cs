using Tambayan.Models;

namespace Tambayan.Services;

public interface IVenuePulseService
{
    Task<string> GetEffectiveCrowdStatusAsync(int venueId);
    Task RecordPulseAsync(CrowdPulse pulse);
}
