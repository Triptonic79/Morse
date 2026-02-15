using Morse.Business.Exceptions;
using Morse.Core.Business.Interfaces;
using Morse.Core.Interfaces.Repositories;
using Morse.Core.Models.Company;

namespace Morse.Business.Services;

public class CompanyService : ICompanyService
{
    private readonly IRepository<CompanyEntity> _repository;

    public CompanyService(IRepository<CompanyEntity> repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<CompanyEntity>> GetAllAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<CompanyEntity?> GetByIdAsync(Guid id)
    {
        return await _repository.GetByIdAsync(id);
    }

    public async Task<CompanyEntity> CreateAsync(CompanyEntity company)
    {
        await ValidateAsync(company);
        return await _repository.AddAsync(company);
    }

    public Task ValidateAsync(CompanyEntity company)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(company.Name))
            errors.Add("Company name is required.");

        if (string.IsNullOrWhiteSpace(company.IMOCompanyNumber))
            errors.Add("IMO company number is required.");

        if (company.IMOCompanyNumber.Length > 0 && !company.IMOCompanyNumber.StartsWith("IMO"))
            errors.Add("IMO company number must start with 'IMO'.");

        if (string.IsNullOrWhiteSpace(company.Country))
            errors.Add("Country is required.");

        if (company.PasTenantId == Guid.Empty)
            errors.Add("PAS tenant is required.");

        if (errors.Count > 0)
            throw new ValidationException(errors);

        return Task.CompletedTask;
    }
}
