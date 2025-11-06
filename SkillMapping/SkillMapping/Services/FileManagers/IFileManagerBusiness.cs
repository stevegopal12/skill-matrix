using SkillMapping.Shared.DTOs;
using SkillMapping.Shared.DTOs.FileManagers;

namespace SkillMapping.Services.FileManagers
{
    public interface IFileManagerBusiness
    {
        public Task<BaseResponse> SaveFileChunkSize(IFormFile file, UploadFileDTO fileDTO);
        public Task<BaseResponse> SaveFileTemplate(IFormFile file, UploadFileDTO fileDTO);
        public Task<BaseResponse> Remove(Guid fileUID);
        public Task<BaseResponse> CheckRecentFileUploaded();
        public Task<BaseResponse> GetNewestVoyageTemplate();
        public Task<BaseResponse> GetFileByPath(string relativePath);
    }
}
