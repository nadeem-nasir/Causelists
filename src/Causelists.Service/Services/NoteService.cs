
using Causelists.Common.Interfaces;
using dto = Causelists.Common.DTO;
using System.Threading.Tasks;
using Causelists.Service.Interfaces;
using System.Collections.Generic;
using System;

namespace Causelists.Service.Services
{
    public class NoteService : ServiceBase, INoteService
    {
        private INoteRepository _noteRepository;
        private IPictureRepository _pictureRepository;
        public NoteService(INoteRepository noteRepository, 
            IPictureRepository pictureRepository)
        {
            this._noteRepository =  noteRepository;
            this._pictureRepository = pictureRepository;

        }
        public async Task<dto.RepositoryActionResult<dto.Note>> DeleteAsync(int id)
        {
            try
            {
                var Note = await _noteRepository.GetByIdAsync(id);
                if (Note != null)
                {
                    await _noteRepository.DeleteAsync(id);
                    return new dto.RepositoryActionResult<dto.Note>(null, dto.RepositoryActionStatus.Deleted);
                }
                return new dto.RepositoryActionResult<dto.Note>(null, dto.RepositoryActionStatus.NotFound);
            }
            catch (Exception ex)
            {
                return new dto.RepositoryActionResult<dto.Note>(null, dto.RepositoryActionStatus.Error, ex);
            }
        }

        public async Task<dto.Note> GetByIdAsync(int id)
        {
            return await _noteRepository.GetByIdAsync(id);

        }

        public async Task<IEnumerable<dto.Note>> GetNoteAllAsync()
        {
            return await _noteRepository.GetAllAsync();
        }

        public async Task<IEnumerable<dto.Note>> GetNoteAllAsync(int lawyerId)
        {
            return await _noteRepository.GetAllAsync(lawyerId);
        }

        public async Task<IEnumerable<dto.Note>> GetNoteAllAsync(int lawyerId, int caseId)
        {
            return await _noteRepository.GetAllAsync(lawyerId, caseId);
        }

        public async Task<IEnumerable<dto.Note>> GetWhereAsync(object filters)
        {
            try
            {
                return await _noteRepository.GetWhereAsync(filters);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<int?> InsertNoteAsync(dto.Note Note)
        {
            try
            {
                return await _noteRepository.InsertAsync(Note);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<int?> InsertNoteAsync(List<dto.NotePicture> notePicture)
        {
            try
            {
                return await _noteRepository.InsertAsync(notePicture);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<dto.RepositoryActionResult<dto.Note>> UpdateNoteAsync(dto.Note Note)
        {
            try
            {
                var result = await _noteRepository.UpdateAsync(Note);
                if (result.HasValue && result.Value > 0)
                {
                    return new dto.RepositoryActionResult<dto.Note>(null, dto.RepositoryActionStatus.Updated);
                }
                return new dto.RepositoryActionResult<dto.Note>(null, dto.RepositoryActionStatus.NotFound);
            }
            catch (Exception ex)
            {
                return new dto.RepositoryActionResult<dto.Note>(null, dto.RepositoryActionStatus.Error, ex);
            }
        }

        //public async Task<IEnumerable<dto.Note>> GetListPagedAsync(int pageNumber, int rowsPerPage, string conditions, string orderBy, object parameters = null)
        //{
        //    try
        //    {
        //        return await _noteRepository.GetListPagedAsync(pageNumber, rowsPerPage, conditions, orderBy, parameters);
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}


        //public async Task<IEnumerable<dto.Note>> GetListPagedAsync(int caseId, int pageNumber, int pageSize)
        //{
        //    try
        //    {
        //        return await _noteRepository.GetListPagedAsync(caseId, pageNumber, pageSize);
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}

    }
}
