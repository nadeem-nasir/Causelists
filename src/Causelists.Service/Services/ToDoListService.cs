using Causelists.Common.Interfaces;
using dto = Causelists.Common.DTO;
using System.Threading.Tasks;
using Causelists.Service.Interfaces;
using System.Collections.Generic;
using System;
using System.Linq;

namespace Causelists.Service.Services
{
    public class ToDoListService : ServiceBase, IToDoListService
    {
        private readonly ILawyerRepository _lawyerRepository;
        private readonly IToDoListRepository _toDoListRepository;
        private readonly ILawyerToDoListRepository _lawyerToDoListRepository;
        public ToDoListService(ILawyerRepository lawyerRepository,
            IToDoListRepository toDoListRepository,
            ILawyerToDoListRepository lawyerToDoListRepository)
        {
            this._lawyerRepository = lawyerRepository;
            this._toDoListRepository = toDoListRepository;
            this._lawyerToDoListRepository = lawyerToDoListRepository;

        }
        public  async Task<dto.RepositoryActionResult<dto.ToDoList>> DeleteAsync(int id)
        {
            try
            {
                var toDoList = await _toDoListRepository.GetByIdAsync(id);


                if (toDoList != null)
                {
                    await _toDoListRepository.DeleteAsync(id);
                    return new dto.RepositoryActionResult<dto.ToDoList>(null, dto.RepositoryActionStatus.Deleted);
                }
                return new dto.RepositoryActionResult<dto.ToDoList>(null, dto.RepositoryActionStatus.NotFound);
            }
            catch (Exception ex)
            {
                return new dto.RepositoryActionResult<dto.ToDoList>(null, dto.RepositoryActionStatus.Error, ex);
            }
        }

        public async Task<dto.ToDoList> GetByIdAsync(int id)
        {
            return await _toDoListRepository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<dto.ToDoList>> GetListPagedAsync(int pageNumber, int rowsPerPage, string conditions, string orderBy, object parameters = null)
        {
            try
            {
                return await _toDoListRepository.GetListPagedAsync(pageNumber, rowsPerPage, conditions, orderBy, parameters);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async  Task<IEnumerable<dto.ToDoList>> GetToDoListAllAsync()
        {
            return await _toDoListRepository.GetAllAsync();
        }
        public async Task<IEnumerable<dto.ToDoList>> GetWhereAsync(object filters)
        {
            try
            {
                return await _toDoListRepository.GetWhereAsync(filters);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<int?> InsertToDoListAsync(dto.ToDoList ToDoList)
        {
            try
            {
               return await _toDoListRepository.InsertAsync(ToDoList);
                // if(result.HasValue && ToDoList.LawyerId > 0)
                //{
                //    //await _lawyerToDoListRepository.InsertAsync(new dto.LawyerToDoList
                //    //{ LawyerId = ToDoList.LawyerId, ToDoListId = result.Value });

                //}
                //return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<dto.RepositoryActionResult<dto.ToDoList>> UpdateToDoListAsync(dto.ToDoList toDoList)
        {
            try
            {
                var updateResult = await this._toDoListRepository.UpdateAsync(toDoList);
                if (updateResult.HasValue && updateResult.Value > 0)
                {
                    return new dto.RepositoryActionResult<dto.ToDoList>(null, dto.RepositoryActionStatus.Updated);
                }
                else
                {
                    return new dto.RepositoryActionResult<dto.ToDoList>(null, dto.RepositoryActionStatus.Error);
                }
            }
            catch (Exception ex)
            {
                return new dto.RepositoryActionResult<dto.ToDoList>(null, dto.RepositoryActionStatus.Error, ex);
            }
        }

        //public Task<dto.RepositoryActionResult<dto.ToDoList>> UpdateToDoListAsync(dto.ToDoList ToDoList)
        //{
        //    throw new NotImplementedException();
        //}
        public async Task<IEnumerable<dto.ToDoList>> GetToDoListByLawyerId(int lawyerId)
        {
            return await this._toDoListRepository.GetToDoListByLawyerId(lawyerId);
        }
    }
}
