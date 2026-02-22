using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Causelists.Common.DTO
{
    [Table("Lawyer")]
    public partial class Lawyer :BaseDTO
    {
        public Lawyer()
        {
            LawyerCase = new HashSet<LawyerCase>();
            LawyerCity = new HashSet<LawyerCity>();
            LawyerCourt = new HashSet<LawyerCourt>();
            LawyerToDoList = new HashSet<LawyerToDoList>();
            OrganizationLawyer = new HashSet<OrganizationLawyer>();
        }

        [Key]
        [Required]
        public int LawyerId { get; set; }
        public string LawyerName { get; set; }
        public string LawyerQualifications { get; set; }
        public string LawyerServices { get; set; }
        public string LawyerExperience { get; set; }
        public int? LawyerAddressId { get; set; }
        public int? LawyerEmailId { get; set; }
        public int? LawyerPhoneId { get; set; }

        public virtual ICollection<LawyerCase> LawyerCase { get; set; }
        public virtual ICollection<LawyerCity> LawyerCity { get; set; }
        public virtual ICollection<LawyerCourt> LawyerCourt { get; set; }
        public virtual ICollection<LawyerToDoList> LawyerToDoList { get; set; }
        public virtual ICollection<OrganizationLawyer> OrganizationLawyer { get; set; }
        public virtual Address LawyerAddress { get; set; }
        public virtual Email LawyerEmail { get; set; }
        public virtual Phone LawyerPhone { get; set; }

        public string LawyerFBUrl { get; set; }
        public string LawyerTwitter { get; set; }
        public int? LawyerProfilePictureId { get; set; }
        public int? IdentityUserId { get; set; }
    }

    [Table("Lawyer")]
    public partial class LawyerProfile : BaseDTO
    {
        public LawyerProfile()
        {
            SelectedLawyerCity = new List<SelectItem>();
            AvailableCity = new List<SelectItem>();
            LawyerAddress = new Address();
        }
        [Key]
        [Required] // cehck if realy need this
        public int LawyerId { get; set; } 
        public int? IdentityUserId { get; set; }
        public string LawyerName { get; set; }
        public string LawyerQualifications { get; set; }
        public string LawyerServices { get; set; }
        public string LawyerExperience { get; set; }
        public string LawyerFBUrl { get; set; }
        public string LawyerTwitter { get; set; }


       
        public int? LawyerProfilePictureId { get; set; }

        public int? LawyerAddressId { get; set; } = 0;
        public int? LawyerEmailId { get; set; } = 0;
        public int? LawyerPhoneId { get; set; } = 0;

        //Additional properties not in database
        [Editable(false)]
        public string LawyerProfilePictureUrl { get; set; }
        [Editable(false)]
        public virtual string LawyerEmail { get; set; }
        [Editable(false)]
        public virtual string LawyerPhone { get; set; }
        [Editable(false)]
        public virtual Address LawyerAddress { get; set; }
        [Editable(false)]
        public virtual List<SelectItem> SelectedLawyerCity { get; set; }

        [Editable(false)]
        public virtual List<SelectItem> AvailableCity { get; set; }

        [Editable(false)]
        public bool isClerck { get; set; } = false;
        //Picture url
    }

    [Table("Lawyer")]
    public partial class LawyerShortProfile : BaseDTO
    {
        [Key]
        [Required] // cehck if realy need this
        public int LawyerId { get; set; }
        public int? IdentityUserId { get; set; }
        public string LawyerName { get; set; }
        
        public  string Email { get; set; }
        
        public  string Username { get; set; }
       
        public DateTime ExpiryDateTime { get; set; }
        
        public int RemainingDays { get; set; }

    }

}

/* 
 https://stackoverflow.com/questions/43328906/angular2-component-p-multiselect-primeng
 
     */
