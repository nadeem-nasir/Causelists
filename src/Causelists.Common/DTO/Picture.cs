using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Causelists.Common.DTO
{
    [Table("Picture")]
    public partial class Picture :BaseDTO
    {
        public Picture()
        {
            //NotePicture = new HashSet<NotePicture>();
        }

        [Key]
        public int PictureId { get; set; }
        public byte[] PicturePictureBinary { get; set; }
        public string PictureMimeType { get; set; }
        public string PictureSeoFilename { get; set; }
        public string PictureAltAttribute { get; set; }
        public string PictureTitleAttribute { get; set; }
        public bool PictureIsNew { get; set; }
        public string PictureFilename { get; set; }

        //[Editable(false)]
        //public virtual ICollection<NotePicture> NotePicture { get; set; }

    }

    public partial class PhysicalPicture : BaseDTO
    {
        public int NoteId { get; set; }
        public string PictureMimeType { get; set; }
        public string PictureFilename { get; set; }
        public string OriginalFilename { get; set; }
        public string FileExtension { get; set; }

        //public string PictureMimeType { get; set; }
        //public string PictureFilename { get; set; }
        //public string OriginalFilename { get; set; }
        //public string FileExtension { get; set; }
    }
}

//OriginalFilename