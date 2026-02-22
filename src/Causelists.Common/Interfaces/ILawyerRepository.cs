using System.Collections.Generic;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;


namespace Causelists.Common.Interfaces
{
    public interface ILawyerRepository
    {

        Task<dto.Lawyer> GetByIdAsync(int id);
        Task<IEnumerable<dto.Lawyer>> GetWhereAsync(object filters);    
        Task<IEnumerable<dto.Lawyer>> GetAllAsync();
        Task<int?> InsertAsync(dto.Lawyer lawyer);
        Task<int?>  UpdateAsync(dto.Lawyer lawyer);
        Task<int> DeleteAsync(int id);

        Task<IEnumerable<dto.LawyerProfile>> GetLawyerProfile(string query, object filters);
        Task<IEnumerable<dto.LawyerShortProfile>> GetLawyersNearToExpireDate(string query, object filters);

        Task<int> UpdateLawyerPartial(string sql, object param = null);
        Task<int?> UpdateAsync(dto.LawyerProfile lawyer);
        Task<IEnumerable<dto.Lawyer>> SearchLawyer(string city);
    }
}

//https://github.com/Paymentsense/Dapper.SimpleSave/wiki/Tutorial:-Saving-data-to-a-database
//for relation ships
//insert 
//https://stackoverflow.com/questions/24664773/insert-data-in-child-object-using-dapper
//Task<List<dto.Lawyer>> GetWhereAsync(Expression<Func<dto.Lawyer, bool>> predicate);