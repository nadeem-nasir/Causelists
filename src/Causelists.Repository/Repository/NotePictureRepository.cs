using System;
using System.Collections.Generic;
using Causelists.Common.Interfaces;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;
using Causelists.Common.AppSettings;
using Dapper;
namespace Causelists.Repository
{
    public class NotePictureRepository : RepositoryBase,  INotePictureRepository
    {
        public NotePictureRepository(ConnectionString connectionString):base(connectionString) { }

        public async Task<int> DeleteAsync(int id)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();
                    return await connection.DeleteAsync<dto.NotePicture>(id);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async Task<IEnumerable<dto.NotePicture>> GetAllAsync()
        {
            using (var connection = MyDapper.CreateConnection(GetConnectionString))
            {
                connection.Open();

                return await connection.GetListAsync<dto.NotePicture>();
            }
        }

        public async Task<IEnumerable<dto.NotePicture>> GetWhereAsync(object filters)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();
                    return await connection.GetListAsync<dto.NotePicture>(filters);

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<dto.NotePicture> GetByIdAsync(int id)
        {
            using (var connection = MyDapper.CreateConnection(GetConnectionString))
            {
                connection.Open();
                return await connection.GetAsync<dto.NotePicture>(id);
            }
        }

        public async Task<int?> InsertAsync(dto.NotePicture organization)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();
                    return await connection.InsertAsync(organization);

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<int> InsertAsync(List<dto.NotePicture> notePicture)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();
                    return await connection.ExecuteAsync("INSERT INTO NotePicture VALUES ( @NoteId, @PictureMimeType, @PictureFilename, @OriginalFilename, @FileExtension ) ", notePicture);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public async Task<int?> UpdateAsync(dto.NotePicture organization)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();

                    return await connection.UpdateAsync(organization);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
