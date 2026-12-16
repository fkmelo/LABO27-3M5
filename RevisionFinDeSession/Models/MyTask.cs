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

        [Display(Name = "Name")]
        [StringLength(64, MinimumLength = 4, ErrorMessage = "ErreurNom")]
        public string Name { get; set; }

        [Display(Name = "Comments")]
        [Required(ErrorMessage = "ErreurComments")]
        [StringLength(1024, MinimumLength = 10, ErrorMessage = "ErreurCommentsLengthErreurCommentsLength")]
        public string Comments { get; set; }
        public DateTime? CompletionDate { get; set; }

        [ForeignKey("Project")]
        [Display(Name = "Project")]
        public int ProjectId { get; set; }

        [ValidateNever]
        public Project Project { get; set; }    

    }
}
