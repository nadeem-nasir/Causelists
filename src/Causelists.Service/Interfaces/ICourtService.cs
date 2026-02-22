using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;

namespace Causelists.Service.Interfaces
{
    public interface ICourtService : IServiceBase
    {
        Task<dto.Court> GetByIdAsync(int id);
        Task<IEnumerable<dto.Court>> GetCourtsAllAsync(int lawyerId, int page, int pageSize);
        Task<dto.RepositoryActionResult<dto.Court>> DeleteAsync(int id);
        Task<IEnumerable<dto.Court>> GetWhereAsync(object filters);
        Task<int?> InsertCourtAsync(dto.Court Court);
        //Task<int?> UpdateCourtAsync(dto.Court Court);
        Task<dto.RepositoryActionResult<dto.Court>> UpdateCourtAsync(dto.Court court);
        Task<IEnumerable<dto.Court>> GetListPagedAsync(int pageNumber, int rowsPerPage, string conditions, string orderBy, object parameters = null);
        Task<IEnumerable<dto.Court>> SearchCourt(string courtName, int lawyerId);
        Task<dto.Court> SearchCourtByName(string courtName, int lawyerId);
    }
}
