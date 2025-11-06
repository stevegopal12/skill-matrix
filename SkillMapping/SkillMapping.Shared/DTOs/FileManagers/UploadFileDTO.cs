namespace SkillMapping.Shared.DTOs.FileManagers
{
    public class UploadFileDTO
    {
        public string? FileName { get; set; }
        public long TotalSize { get; set; }
        public int ChunkIndex { get; set; }
        public int TotalChunks { get; set; }
        public string? FileCategory { get; set; }
    }
}
