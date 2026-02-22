using System;
using System.Collections.Generic;
using Causelists.Common.Interfaces;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;
using Causelists.Common.AppSettings;
using Dapper;
using System.Linq;
namespace Causelists.Repository
{
    public class NoteRepository : RepositoryBase, INoteRepository
    {
        public NoteRepository(ConnectionString connectionString) : base(connectionString) { }

        public async Task<int> DeleteAsync(int id)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();
                    var isDeleted = await connection.ExecuteAsync("DELETE FROM NotePicture WHERE NoteId = @NoteId  ", new { NoteId = id });
                    if (isDeleted > 0)
                    {
                        return await connection.DeleteAsync<dto.Note>(id);
                    }
                    return 0;                   
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async Task<IEnumerable<dto.Note>> GetAllAsync()
        {
            using (var connection = MyDapper.CreateConnection(GetConnectionString))
            {
                connection.Open();

                return await connection.GetListAsync<dto.Note>();
            }
        }

        public async Task<IEnumerable<dto.Note>> GetAllAsync(int lawyerId)
        {
            var pictureDictionary = new Dictionary<int, dto.Note>();
            using (var connection = MyDapper.CreateConnection(GetConnectionString))
            {
                var sql = @"SELECT n.*, np.*  FROM [dbo].[Note] n  " +
                            "LEFT JOIN[dbo].[NotePicture] np on n.NoteId = np.NoteId   " +
                            //"LEFT JOIN[dbo].[Picture] p on np.PictureId = p.PictureId  " +
                            "INNER JOIN[dbo].[LawyerCase] lc on n.CaseId = lc.CaseId   " +
                            "WHERE lc.LawyerId = @LawyerId "; //AND p.PicturePictureBinary IS NOT  NULL
                var param = new DynamicParameters();
                param.Add("@LawyerId", lawyerId);
                connection.Open();
                var result = await connection.QueryAsync<dto.Note, dto.NotePicture, dto.Note>(sql, (n, np) =>
             {
                 dto.Note noteEntry;
                 if (!pictureDictionary.TryGetValue(n.NoteId, out noteEntry))
                 {
                     noteEntry = n;
                     noteEntry.NotePicture = new List<dto.NotePicture>();
                     pictureDictionary.Add(noteEntry.NoteId, noteEntry);
                 }
                 noteEntry.NotePicture.Add(np);
                 return noteEntry;
             }, param, splitOn: "NoteId");
                return result;
            }
        }

        public async Task<IEnumerable<dto.Note>> GetAllAsync(int lawyerId, int caseId)
        {
            var pictureDictionary = new Dictionary<int, dto.Note>();
            using (var connection = MyDapper.CreateConnection(GetConnectionString))
            {
                var sql = @"SELECT n.* , np.* FROM[dbo].[Note] n  " +
                            "LEFT JOIN[dbo].[NotePicture] np on n.NoteId = np.NoteId   " +
                            //"LEFT JOIN[dbo].[Picture] p on np.PictureId = p.PictureId  " +
                            "INNER JOIN[dbo].[LawyerCase] lc on n.CaseId = lc.CaseId   " +
                            "WHERE lc.LawyerId = @LawyerId AND n.CaseId = @caseId  ";
                var param = new DynamicParameters();
                param.Add("@LawyerId", lawyerId);
                param.Add("@caseId", caseId);
                connection.Open();
                var result = await connection.QueryAsync<dto.Note, dto.NotePicture, dto.Note>(sql, (n, p) =>
                {
                    dto.Note noteEntry;
                    if (!pictureDictionary.TryGetValue(n.NoteId, out noteEntry))
                    {
                        noteEntry = n;
                        noteEntry.NotePicture = new List<dto.NotePicture>();
                        pictureDictionary.Add(n.NoteId, noteEntry);
                    }
                    if (!noteEntry.NotePicture.Contains(p))
                    {
                      noteEntry.NotePicture.Add(p);
                    }
                    return noteEntry;
                }, param, splitOn: "NoteId");
                return result.Distinct();
            }
        }

        public async Task<IEnumerable<dto.Note>> GetWhereAsync(object filters)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();
                    return await connection.GetListAsync<dto.Note>(filters);

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<dto.Note> GetByIdAsync(int id)
        {
            using (var connection = MyDapper.CreateConnection(GetConnectionString))
            {
                connection.Open();
                return await connection.GetAsync<dto.Note>(id);
            }
        }

        public async Task<int?> InsertAsync(dto.Note noteToInsert)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();
                    var noteId = await connection.InsertAsync(noteToInsert);
                    if (noteId.HasValue)
                    {
                        foreach (var picture in noteToInsert.NotePicture)
                        {
                            var pictureId = await connection.InsertAsync(picture);
                            if (noteId.HasValue && pictureId.HasValue && pictureId.Value > 0)
                            {
                                var notePicture = new dto.NotePicture { NoteId = noteId.Value, OriginalFilename= picture.PictureFilename};
                                await connection.InsertAsync(notePicture);
                            }
                        }
                        return noteId;
                    }
                    return null;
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

        public async Task<int?> UpdateAsync(dto.Note organization)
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
