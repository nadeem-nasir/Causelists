using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;

namespace Causelists.Service.Interfaces
{
    public interface IPictureService : IServiceBase
    {
        Task<dto.Picture >GetByIdAsync(int id);
        Task<IEnumerable<dto.Picture>> GetPictureAllAsync();
        Task<dto.RepositoryActionResult<dto.Picture>> DeleteAsync(int id);
        Task<IEnumerable<dto.Picture>> GetWhereAsync(object filters);
        Task<int?> InsertPictureAsync(dto.Picture Picture);
        Task<dto.RepositoryActionResult<dto.Picture>> UpdatePictureAsync(dto.Picture Picture);
        //Task<IEnumerable<dto.Picture>> GetListPagedAsync(int pageNumber, int rowsPerPage, string conditions, string orderBy, object parameters = null);
        //Task<IEnumerable<dto.Picture>> GetListPagedAsync(int caseId, int pageNumber, int pageSize);
    }
}
