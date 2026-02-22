using Causelists.Service.Interfaces;
using Causelists.Web.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;
using System.Linq;
using Microsoft.AspNetCore.Http.Extensions;
using System.Threading;

namespace Causelists.Web.Controllers.ApiControllers
{
    [Produces("application/json")]
    [Route("api/CaseNote")]
    [Authorize]
    public class CaseNoteController : BaseApiController
    {
        private readonly UserManager<CauselistsIdentityUser> _userManager;
        private readonly INoteService _noteService;
        private readonly IPictureService _pictureService;
        private readonly IClerckService _clerckService;
        private readonly IHostingEnvironment _env;
        private readonly string UploadBaseUrl;
        public CaseNoteController(UserManager<CauselistsIdentityUser> userManager,
            INoteService noteService,
            IPictureService pictureService,
             IClerckService clerckService, IHostingEnvironment env) : base(userManager)
        {
            this._userManager = userManager;
            this._noteService = noteService;
            this._pictureService = pictureService;
            this._clerckService = clerckService;
            this._env = env;
            this.UploadBaseUrl = "content/casenotes";
        }

        /// <summary>
        /// get all case notes 
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var user = await GetCurrentUserAsync();
            int lawyerId = GetCurrentUserLawyerId();
            if (user == null)
            {
                return StatusCode(StatusCodes.Status400BadRequest);
            }
            
            var item = await this._noteService.GetNoteAllAsync(lawyerId);
            return new ObjectResult(item);
        }

        [HttpGet("Case/{caseId:int}", Name = "GetByCaseId")]
        public async Task<IActionResult> GetByCaseId(int caseId)
        {
            //var hosturl = Request.GetDisplayUrl();
            var location = new Uri($"{Request.Scheme}://{Request.Host}");
            var apiBaseUrl = location.AbsoluteUri;

            try
            {
                var user = await GetCurrentUserAsync();
                int lawyerId = GetCurrentUserLawyerId();
                if (user == null || caseId <= 0)
                {
                    return StatusCode(StatusCodes.Status400BadRequest);
                }
                
                var availableNotes = await this._noteService.GetNoteAllAsync(lawyerId, caseId);
                var retNotes = dto.Note.ToNoteViewModel(availableNotes, lawyerId, UploadBaseUrl, apiBaseUrl);
                return new ObjectResult(retNotes);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// get case notes by Id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("{id}", Name = "GetCaseNote")]
        public async Task<IActionResult> GetById([FromRoute]int id)
        {
            var item = await this._noteService.GetByIdAsync(id);
            if (item == null)
            {
                return StatusCode(StatusCodes.Status404NotFound);
            }
            return new ObjectResult(item);
        }

        /// <summary>
        /// create a new case note 
        /// </summary>
        /// <param name="noteFiles"></param>
        /// <param name="noteDescriptions"></param>
        /// <param name="caseId"></param>
        /// <param name="noteId"></param>

        /// <returns></returns>

        /*
    [HttpPost]
    public async Task<IActionResult> Create([FromForm] ICollection<IFormFile> noteFiles,
        [FromForm] string noteDescriptions,
        [FromForm] int caseId,
        [FromForm] int noteId)
    {
        try
        {
            if ((noteFiles == null || noteFiles.Count <= 0) && string.IsNullOrEmpty(noteDescriptions))
            {
                return StatusCode(StatusCodes.Status400BadRequest);
            }
            var noteToInsert = new dto.Note
            {
                CaseId = caseId,
                NoteCreationDate = System.DateTime.UtcNow,

                NoteDescriptions = noteDescriptions,
            };
            foreach (var notePicture in noteFiles)
            {
                var fileDB = new dto.Picture();
                var fileName = ContentDispositionHeaderValue.Parse(notePicture.ContentDisposition).FileName.Trim('"');
                using (var memoryStream = new MemoryStream())
                {
                    await notePicture.CopyToAsync(memoryStream);
                    fileDB.PictureId = 0;
                    fileDB.PicturePictureBinary = memoryStream.ToArray();
                    fileDB.PictureMimeType = notePicture.ContentType;
                    fileDB.PictureSeoFilename = string.Empty;
                    fileDB.PictureAltAttribute = string.Empty;
                    fileDB.PictureTitleAttribute = string.Empty;
                    fileDB.PictureIsNew = true;
                    fileDB.PictureFilename = fileName;
                    noteToInsert.NotePicture.Add(fileDB);
                }
            }
            var result = await this._noteService.InsertNoteAsync(noteToInsert);
            if (result.HasValue && result.Value > 0)
            {
                noteToInsert.NoteId = result.Value;
                return CreatedAtRoute("GetCaseNote", new { id = noteToInsert.NoteId }, noteToInsert);
            }
            return StatusCode(StatusCodes.Status400BadRequest);
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }
     */

        //[HttpPost("Uploads", Name = "Uploads")]
        [HttpPost]
        public async Task<IActionResult> Uploads([FromForm] ICollection<IFormFile> noteFiles,
            [FromForm] string noteDescriptions,
            [FromForm] int caseId,
            [FromForm] int noteId)
        {
            try
            {
                var user = await GetCurrentUserAsync();
                int lawyerId = GetCurrentUserLawyerId();
                if (user == null)
                {
                    return StatusCode(StatusCodes.Status400BadRequest);
                }
                

                if ((noteFiles == null || noteFiles.Count <= 0) && string.IsNullOrEmpty(noteDescriptions))
                {
                    return StatusCode(StatusCodes.Status400BadRequest);
                }
                var noteToInsert = new dto.Note
                {
                    CaseId = caseId,
                    NoteCreationDate = System.DateTime.UtcNow,
                    NoteDescriptions = noteDescriptions,
                };

                var insertNoteId = await this._noteService.InsertNoteAsync(noteToInsert);

                if (noteFiles.Count > 0 && insertNoteId.HasValue)
                {
                    List<dto.NotePicture> notePictureToInsert = new List<dto.NotePicture>();
                    //base path for all lawers notes
                    var uploadPath = Path.Combine(_env.ContentRootPath, "Uploads/casenotes");

                    //Create folder with lawyerId. This folder will have all the notes of a lawyer 
                    uploadPath = Path.Combine(uploadPath, lawyerId.ToString());

                    if (!Directory.Exists(uploadPath))
                    {
                        Directory.CreateDirectory(uploadPath);
                    }
                    //Case
                    uploadPath = Path.Combine(uploadPath, caseId.ToString());

                    if (!Directory.Exists(uploadPath))
                    {
                        Directory.CreateDirectory(uploadPath);
                    }
                    
                      //Note                  
                        uploadPath = Path.Combine(uploadPath, insertNoteId.Value.ToString());
                        if (!Directory.Exists(uploadPath))
                        {
                            Directory.CreateDirectory(uploadPath);
                        }
                    
                    foreach (var notePicture in noteFiles)
                    {                       
                        var fileDB = new dto.NotePicture();
                        var originalFilename = ContentDispositionHeaderValue.Parse(notePicture.ContentDisposition).FileName.Trim('"');
                        //var originalFilename = Path.GetFileName(notePicture.FileName);
                        string fileId = Guid.NewGuid().ToString().Replace("-", "");
                        var fileExtension = Path.GetExtension(originalFilename);
                        fileId = string.Format("{0}{1}", fileId, fileExtension);

                        var fileUploadPath = Path.Combine(uploadPath, fileId);
                        using (var stream = new FileStream(fileUploadPath, FileMode.Create))
                        {
                            await notePicture.CopyToAsync(stream);
                        }
                        //insertinto case notes
                        fileDB.PictureMimeType = notePicture.ContentType;
                        fileDB.PictureFilename = fileId;
                        fileDB.OriginalFilename = originalFilename;
                        fileDB.FileExtension = fileExtension;
                        fileDB.NoteId = insertNoteId.Value;
                        notePictureToInsert.Add(fileDB);
                    }
                    //Insert alll into case notes pictures 
                    var result = await this._noteService.InsertNoteAsync(notePictureToInsert);
                }
                if (insertNoteId.HasValue && insertNoteId.Value > 0)
                {
                    noteToInsert.NoteId = insertNoteId.Value;
                    return CreatedAtRoute("GetCaseNote", new { id = noteToInsert.NoteId }, noteToInsert);
                }             
                return StatusCode(StatusCodes.Status400BadRequest);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
       


        /// <summary>
        /// full update the case note 
        /// </summary>
        /// <param name="note"></param>
        /// <returns></returns>
        [HttpPut]
        public async Task<IActionResult> Put([FromBody] dto.Note note)
        {
            try
            {
                if (note == null || !ModelState.IsValid)
                {
                    return StatusCode(StatusCodes.Status400BadRequest);
                }
                var result = await this._noteService.UpdateNoteAsync(note);
                if (result.Status == dto.RepositoryActionStatus.Updated)
                {
                    return StatusCode(StatusCodes.Status200OK);
                }
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        /// <summary>
        /// delete case note
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete("{id}", Name = "DeleteCaseNote")]
        public async Task<IActionResult> Delete([FromRoute]int id)
        {
            try
            {
                var user = await GetCurrentUserAsync();
                int lawyerId = GetCurrentUserLawyerId();
                if (user == null)
                {
                    return StatusCode(StatusCodes.Status400BadRequest);
                }
                

                var uploadPath = Path.Combine(_env.ContentRootPath, "Uploads/casenotes");

                //This folder will have all the notes of a lawyer 
                uploadPath = Path.Combine(uploadPath, lawyerId.ToString());
                
                var noteTobeDeleted = await this._noteService.GetByIdAsync(id);

                if (noteTobeDeleted != null)
                {
                    uploadPath = Path.Combine(uploadPath, noteTobeDeleted.CaseId.ToString());
                }

                //noteId
                var uploadPathNote  = Path.Combine(uploadPath, id.ToString());

                var result = await this._noteService.DeleteAsync(id);
                if (result.Status == dto.RepositoryActionStatus.Deleted)
                {
                    if (Directory.Exists(uploadPathNote))
                    {
                        DeleteDirectory(uploadPathNote);
                    }
                    //delete the physical pictures 
                   
                    //If case folder is empty then delete the case folder 
                    if (Directory.Exists(uploadPath) && Directory.GetFiles(uploadPath).Count() <= 0)
                    {
                        DeleteDirectory(uploadPath);
                    }
                    return StatusCode(StatusCodes.Status204NoContent);
                }
                else if (result.Status == dto.RepositoryActionStatus.NotFound)
                {
                    return StatusCode(StatusCodes.Status404NotFound);
                }
                return StatusCode(StatusCodes.Status400BadRequest);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }




        /// <summary>
        ///  Depth-first recursive delete, with handling for descendant directories open in Windows Explorer.
        /// </summary>
        /// <param name="path">Directory path</param>
        private void DeleteDirectory(string path)
        {
            if (string.IsNullOrEmpty(path))
                throw new ArgumentNullException(path);

            //find more info about directory deletion
            //and why we use this approach at https://stackoverflow.com/questions/329355/cannot-delete-directory-with-directory-deletepath-true

            foreach (var directory in Directory.GetDirectories(path))
            {
                DeleteDirectory(directory);
            }

            try
            {
                DeleteDirectoryRecursive(path);
            }
            catch (IOException)
            {
                DeleteDirectoryRecursive(path);
            }
            catch (UnauthorizedAccessException)
            {
                DeleteDirectoryRecursive(path);
            }
        }

        private static void DeleteDirectoryRecursive(string path)
        {
            Directory.Delete(path, true);
            const int maxIterationToWait = 10;
            var curIteration = 0;
            //according to the documentation(https://msdn.microsoft.com/ru-ru/library/windows/desktop/aa365488.aspx) 
            //System.IO.Directory.Delete method ultimately (after removing the files) calls native 
            //RemoveDirectory function which marks the directory as "deleted". That's why we wait until 
            //the directory is actually deleted. For more details see https://stackoverflow.com/a/4245121
            while (Directory.Exists(path))
            {
                curIteration += 1;
                if (curIteration > maxIterationToWait)
                    return;
                Thread.Sleep(100);
            }
        }
    }
}


//string convert = caseNotesModel.NoteFiles.Replace("data:image/png;base64,", String.Empty);
//convert = caseNotesModel.NoteFiles.Replace("data:image/jpeg;base64,", String.Empty);

//byte[] image64 = Convert.FromBase64String(convert);
//var image = File(image64, "image/jpeg");
//  FileContentResult fileContentResult = new FileContentResult();

//var data = Request.Body;
//Request.Body.Position = 0;

//string content = await new StreamReader(Request.Body).ReadToEndAsync();

//CaseNotesModel caseNotesModel = JsonConvert.DeserializeObject<CaseNotesModel>(content);
//caseNotesModel.CaseId = content
//[HttpPost]
//[Route("api/CaseNote/CreateNC")]
//public async Task<IActionResult> CreateNC([FromForm] string caseId, [FromForm] string noteId, [FromForm] string noteDescriptions, [FromForm] IFormFile noteFiles)
//{
//    try
//    {
//        var data = Request;
//        CaseNotesModel caseNotesModel = new CaseNotesModel();
//        if (caseNotesModel == null || !ModelState.IsValid)
//        {
//            return StatusCode(StatusCodes.Status400BadRequest);
//        }
//        //set note 

//        var noteToInsert = new dto.Note
//        {
//            CaseId = caseNotesModel.CaseId,
//            NoteCreationDate = System.DateTime.UtcNow,
//            NoteDescriptions = caseNotesModel.NoteDescriptions,
//        };

//        //if (caseNotesModel.NoteFiles != null && caseNotesModel.NoteFiles.Length > 0)
//        //{
//            //foreach (var notePicture in caseNotesModel.NoteFiles)
//            //{
//            //    var fileDB = new dto.Picture();
//                //convert base64 to string
//                //convert into byte
//                //read then 
//                //var fileName = ContentDispositionHeaderValue.Parse(notePicture.ContentDisposition).FileName.Trim('"');
//                //using (var memoryStream = new MemoryStream())
//                //{
//                //    await notePicture.CopyToAsync(memoryStream);
//                //    fileDB.PictureId = 0;
//                //    fileDB.PicturePictureBinary = memoryStream.ToArray();
//                //    fileDB.PictureMimeType = notePicture.ContentType;
//                //    fileDB.PictureSeoFilename = string.Empty;
//                //    fileDB.PictureAltAttribute = string.Empty;
//                //    fileDB.PictureTitleAttribute = string.Empty;
//                //    fileDB.PictureIsNew = true;
//                //    fileDB.PictureFilename = fileName;
//                //    noteToInsert.NotePicture.Add(fileDB);                           
//                //}
//            //}
//        //}
//        var result = await this._noteService.InsertNoteAsync(noteToInsert);
//        if (result.HasValue && result.Value > 0)
//        {
//            noteToInsert.NoteId = result.Value;
//            return CreatedAtRoute("GetCaseNote", new { id = noteToInsert.NoteId }, noteToInsert);
//        }
//        return StatusCode(StatusCodes.Status400BadRequest);
//    }
//    catch (Exception)
//    {
//        return StatusCode(StatusCodes.Status500InternalServerError);
//    }
//}