using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;


namespace Causelists.Common.Interfaces
{
    public interface ICourtRepository
    {

        Task<dto.Court> GetByIdAsync(int id);
        Task<IEnumerable<dto.Court>> GetWhereAsync(object filters);
        Task<IEnumerable<dto.Court>> GetAllAsync(int lawyerId, int page, int pageSize);
        Task<int?> InsertAsync(dto.Court entityToInsert);
        Task<int?> UpdateAsync(dto.Court entityToUpdate);
        Task<int> DeleteAsync(int id);
        Task<IEnumerable<dto.Court>> GetListPagedAsync(int pageNumber, int rowsPerPage, string conditions, string orderBy, object parameters = null);
        Task<IEnumerable<dto.Court>> SearchCourt(string courtName, int lawyerId);
        Task<dto.Court> GetCourtByName(string courtName, int lawyerId);
        


    }
}
