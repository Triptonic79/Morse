using Microsoft.EntityFrameworkCore;
using Morse.Business.Exceptions;
using Morse.Core.Business.Interfaces;
using Morse.Core.Interfaces.Repositories;
using Morse.Core.Models.Vessel;
using Morse.Infrastructure.Data;

namespace Morse.Business.Services;

public class VesselService : IVesselService
{
    private readonly IRepository<VesselEntity> _repository;
    private readonly MorseDbContext _dbContext;

    public VesselService(IRepository<VesselEntity> repository, MorseDbContext dbContext)
    {
        _repository = repository;
        _dbContext = dbContext;
    }

    public async Task<IEnumerable<VesselEntity>> GetAllAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<VesselEntity?> GetByIdAsync(Guid id)
    {
        return await _repository.GetByIdAsync(id);
    }

    public async Task<VesselEntity?> GetByIMONumberAsync(string imoNumber)
    {
        return await _dbContext.Vessels
            .FirstOrDefaultAsync(v => v.IMONumber == imoNumber && !v.IsDeleted);
    }

    public Task ValidateAsync(VesselEntity vessel)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(vessel.Name))
            errors.Add("Vessel name is required.");

        if (string.IsNullOrWhiteSpace(vessel.IMONumber))
            errors.Add("IMO number is required.");

        if (vessel.IMONumber.Length > 0 && vessel.IMONumber.Length < 5)
            errors.Add("IMO number must be at least 5 characters.");

        if (string.IsNullOrWhiteSpace(vessel.Flag))
            errors.Add("Flag state is required.");

        if (vessel.GrossTonnage <= 0)
            errors.Add("Gross tonnage must be greater than zero.");

        if (vessel.CompanyId == Guid.Empty)
            errors.Add("Company is required.");

        if (errors.Count > 0)
            throw new ValidationException(errors);

        return Task.CompletedTask;
    }
}
