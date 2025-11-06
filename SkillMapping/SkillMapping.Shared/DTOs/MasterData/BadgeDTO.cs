using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SkillMapping.Shared.DTOs.MasterData
{
    public class BadgeDTO
    {
        public Guid Id { get; set; }
        [Required(ErrorMessage = "Name is required.")]
        [StringLength(100, ErrorMessage = "Name must be less than 100 characters.")]
        public string Name { get; set; }
        public bool NameError { get; set; }
        [Required(ErrorMessage = "Description is required.")]
        [StringLength(250, ErrorMessage = "Description must be less than 250 characters.")]
        public string Description { get; set; }
        public bool DescriptionError { get; set; }
        [StringLength(250, ErrorMessage = "Sub Description must be less than 250 characters.")]
        public string? SubDescription { get; set; }
        public bool SubDescriptionError { get; set; }
        [Required(ErrorMessage = "Please upload an image.")]
        public string? ImgPath { get; set; }
        public bool ImgPathError { get; set; }
        //[Range(0, 1000, ErrorMessage = "Point must be between 1 and 1000.")]
        public int? Point { get; set; }
        public bool PointError { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
