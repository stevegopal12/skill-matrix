namespace SkillMapping.Shared.DTOs.FileManagers
{
    public class FileDTO
    {
        public Guid FileUID { get; set; }

        public string? FileName { get; set; }

        public double? FileSize { get; set; }

        public string? FilePath { get; set; }

        public string? FileKind { get; set; }
        public string? Category { get; set; }

        public DateTime CreatedDate { get; set; }
    }
}
