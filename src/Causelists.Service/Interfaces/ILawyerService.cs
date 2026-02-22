using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;

namespace Causelists.Service.Interfaces
{
    public interface ILawyerService:IServiceBase
    {

        Task<dto.Lawyer> GetLawyerByIdAsync(int id);
        Task<IEnumerable<dto.Lawyer>> GetLawyerWhereAsync(object filters);
        Task<IEnumerable<dto.Lawyer>> GetLawyerAllAsync();
        Task<int?> InsertLawyerAsync(dto.Lawyer organization);
        Task<int?> UpdateLawyerAsync(dto.Lawyer organization);
        Task<dto.RepositoryActionResult<dto.Lawyer>> DeleteLawyerAsync(int id);
        Task<dto.LawyerProfile> GetLawyerProfileAsync(int identityUserId);
        Task<IEnumerable<dto.LawyerShortProfile>> GetLawyersNearToExpireDate(int remainingDays);

        Task<int> InsertOrUpdateLawyerProfilePictureAsync(dto.Picture profilePicture, int identityUserId);
        Task<dto.RepositoryActionResult<dto.LawyerProfile>> UpdateLawyerProfileAsync(dto.LawyerProfile lawyerProfile);
        Task<IEnumerable<dto.Lawyer>> SearchLawyer(string city);
    }
}
