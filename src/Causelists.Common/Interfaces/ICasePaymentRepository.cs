using System.Collections.Generic;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;

namespace Causelists.Common.Interfaces
{
    public interface  ICasePaymentRepository
    {
        Task<dto.CasePayment> GetByIdAsync(int id);
        Task<IEnumerable<dto.CasePayment>> GetWhereAsync(object filters);
        Task<IEnumerable<dto.CasePayment>> GetAllAsync();
        Task<int?> InsertAsync(dto.CasePayment entityToInsert);
        Task<int?> UpdateAsync(dto.CasePayment entityToUpdate);
        Task<int> DeleteAsync(int id);

    }
}
