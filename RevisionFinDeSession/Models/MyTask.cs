using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection.Metadata;

namespace RevisionFinDeSession.Models
{
    public class MyTask
    {
        [Key]
        public int Id { get; set; }

        [StringLength(64, MinimumLength = 4)]
        public string Name { get; set; }
        [StringLength(1024, MinimumLength = 10)]
        public string Comments { get; set; }
        public DateTime? CompletionDate { get; set; }

        [ForeignKey("Project")]
        [Required(ErrorMessage = "Vous devez choisir un projet.")]
        public int ProjectId { get; set; }

        [ValidateNever]
        public Project Project { get; set; }    

    }
}
