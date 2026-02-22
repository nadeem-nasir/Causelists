using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
namespace Causelists.Common.DTO
{
    [Table("Note")]
    public partial class Note :BaseDTO
    {
        public Note()
        {
            NotePicture = new HashSet<NotePicture>();
        }
        [Key]
        public int NoteId { get; set; }
        public int CaseId { get; set; }
        public string NoteDescriptions { get; set; }
        public DateTime? NoteCreationDate { get; set; }
        public DateTime? NoteDeletedDate { get; set; }
        public virtual ICollection<NotePicture> NotePicture { get; set; }

        public  static IEnumerable<NoteViewModel> ToNoteViewModel(IEnumerable<Note> noteEntityModel, int lawyerId, string uploadBaseUrl, string BaseUrl)
        {
            List<NoteViewModel> noteViewModel = new List<NoteViewModel>();
            foreach (var noteEntity in noteEntityModel)
            {
                var viewModel = new NoteViewModel();
                viewModel.NoteId = noteEntity.NoteId;
                viewModel.CaseId = noteEntity.CaseId;
                viewModel.NoteDescriptions = noteEntity.NoteDescriptions;
                viewModel.NoteCreationDate = noteEntity.NoteCreationDate;
                viewModel.NoteDeletedDate = noteEntity.NoteDeletedDate;
                
                    foreach (var notePicture in noteEntity?.NotePicture)
                    {
                    if (notePicture != null)
                    {
                        var pictureViewModel = new PhysicalPictureViewModel();                      
                        pictureViewModel.PictureMimeType = notePicture.PictureMimeType;
                        pictureViewModel.PictureFilename = notePicture.PictureFilename;
                        pictureViewModel.NoteId = notePicture.NoteId;
                        pictureViewModel.OriginalFilename = notePicture.OriginalFilename;
                        pictureViewModel.FileExtension = notePicture.FileExtension;
                        pictureViewModel.RelativePictureUrl = string.Format("{0}/{1}/{2}/{3}/{4}" , uploadBaseUrl, lawyerId, noteEntity.CaseId, notePicture.NoteId, notePicture.PictureFilename);

                        pictureViewModel.AbsolutePictureUrl = string.Format("{0}{1}", BaseUrl, pictureViewModel.RelativePictureUrl);
                        viewModel.NotePicture.Add(pictureViewModel);
                    }

                }
                
                noteViewModel.Add(viewModel);
            }
            return noteViewModel;
        }
    }
    
    public partial class NoteViewModel 
    {
        public NoteViewModel()
        {
            NotePicture = new HashSet<PhysicalPictureViewModel>();
        }               
        public int NoteId { get; set; }
        public int CaseId { get; set; }
        public string NoteDescriptions { get; set; }
        public DateTime? NoteCreationDate { get; set; }
        public DateTime? NoteDeletedDate { get; set; }
        public virtual ICollection<PhysicalPictureViewModel> NotePicture { get; set; }
        //public virtual ICollection<PictureViewModel> NotePicture { get; set; }
    }

    public partial class PhysicalPictureViewModel
    {
        public int NoteId { get; set; }
        public string PictureMimeType { get; set; }
        public string PictureFilename { get; set; }
        public string OriginalFilename { get; set; }
        public string FileExtension { get; set; }
        public string RelativePictureUrl { get; set; }
        public string AbsolutePictureUrl { get; set; }
    }
    public partial class PictureViewModel 
    {
        public PictureViewModel()
        {
           
        }
        public int PictureId { get; set; }
        public string PicturePictureBase64Url { get; set; }
        public string PictureMimeType { get; set; }
        public string PictureSeoFilename { get; set; }
        public string PictureAltAttribute { get; set; }
        public string PictureTitleAttribute { get; set; }
        public bool PictureIsNew { get; set; }
        public string PictureFilename { get; set; }
    }


}
