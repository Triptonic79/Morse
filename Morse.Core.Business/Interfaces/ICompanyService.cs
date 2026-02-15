using Morse.Core.Models.Company;

namespace Morse.Core.Business.Interfaces;

public interface ICompanyService
{
    Task<IEnumerable<CompanyEntity>> GetAllAsync();
    Task<CompanyEntity?> GetByIdAsync(Guid id);
    Task<CompanyEntity> CreateAsync(CompanyEntity company);
    Task ValidateAsync(CompanyEntity company);
}
