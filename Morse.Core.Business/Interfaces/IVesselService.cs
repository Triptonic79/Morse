using Morse.Core.Models.Vessel;

namespace Morse.Core.Business.Interfaces;

public interface IVesselService
{
    Task<IEnumerable<VesselEntity>> GetAllAsync();
    Task<VesselEntity?> GetByIdAsync(Guid id);
    Task<VesselEntity?> GetByIMONumberAsync(string imoNumber);
    Task ValidateAsync(VesselEntity vessel);
}
