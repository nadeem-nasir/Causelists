using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Causelists.Common.DTO
{
    [Table("ToDoList")]
    public partial class ToDoList :BaseDTO
    {
        public ToDoList()
        {
            LawyerToDoList = new HashSet<LawyerToDoList>();
        }

        [Key]
        public int ToDoListId { get; set; }
        [Required]
        public string ToDoListName { get; set; }
        public string ToDoListDescriptions { get; set; }
        public DateTime? ToDoListReminderDateTime { get; set; }
        public DateTime? ToDoListDeletedDateTime { get; set; }

        public virtual ICollection<LawyerToDoList> LawyerToDoList { get; set; }

        [Editable(false)]
        public int LawyerId { get; set; }
    }
}
