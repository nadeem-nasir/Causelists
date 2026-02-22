using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Causelists.Common.DTO
{
    [Table("NotePicture")]
    public partial class NotePicture :BaseDTO
    {
        [Key]
        [Required]
        public int NoteId { get; set; }
        public string PictureMimeType { get; set; }
        public string PictureFilename { get; set; }
        public string OriginalFilename { get; set; }
        public string FileExtension { get; set; }       
    }  
}

//public int PictureId { get; set; }
//public string NotePicturePath { get; set; }      
//public virtual Note Note { get; set; }
//public virtual PhysicalPicture Picture { get; set; }