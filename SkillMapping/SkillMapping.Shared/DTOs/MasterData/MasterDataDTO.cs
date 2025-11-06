﻿﻿using System;
using System.ComponentModel.DataAnnotations;

namespace SkillMapping.Shared.DTOs.MasterData
{
    public class MasterDataDTO
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = "MasterData type is required.")]
        public int? Type { get; set; }
        public bool TypeError { get; set; }

        [Required(ErrorMessage = "MasterData typeEnum is required.")]
        [StringLength(100, ErrorMessage = "MasterData typeEnum cannot exceed 100 characters.")]
        public string TypeEnum { get; set; }

        [Required(ErrorMessage = "MasterData value is required.")]
        public string Value { get; set; }
        public bool ValueError { get; set; }
        
        [Required(ErrorMessage = "MasterData displayValue is required.")]
        [StringLength(200, ErrorMessage = "MasterData displayValue cannot exceed 200 characters.")]
        [MinLength(2, ErrorMessage = "MasterData displayValue must be at least 2 characters.")]
        public string DisplayValue { get; set; }
        public bool DisplayValueError { get; set; }

        public bool IsActive { get; set; } = true;

        public bool? IsDeleted { get; set; } = false;

        [Required(ErrorMessage = "MasterData title is required.")]
        [StringLength(200, ErrorMessage = "MasterData title cannot exceed 200 characters.")]
        [MinLength(2, ErrorMessage = "MasterData title must be at least 2 characters.")]
        public string Title { get; set; }
        public bool TitleError { get; set; }

        [Required(ErrorMessage = "MasterData displayOrder is required.")]
        public int? DisplayOrder { get; set; }
        public bool DisplayOrderError { get; set; }
    }
}
