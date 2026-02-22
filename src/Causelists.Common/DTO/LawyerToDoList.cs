using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Causelists.Common.DTO
{
    [Table("LawyerToDoList")]
    public partial class LawyerToDoList :BaseDTO
    {
        [Key]
        public int LawyerId { get; set; }
        public int ToDoListId { get; set; }

        public virtual Lawyer Lawyer { get; set; }
        public virtual ToDoList ToDoList { get; set; }
    }
}
