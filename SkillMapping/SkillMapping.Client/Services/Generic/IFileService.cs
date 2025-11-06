
using SkillMapping.Shared.DTOs;
using SkillMapping.Shared.DTOs.FileManagers;
using Microsoft.AspNetCore.Components.Forms;

namespace SkillMapping.Client.Services.Generic
{
    public interface IFileService: IService<BaseResponse>
    {
        /// <summary>
        /// handle the upload file in chunk size
        /// </summary>
        /// <param name="file"></param>
        /// <param name="chunkSize">= 1024 * 1024; // 1MB chunks</param>
        /// <returns></returns>
        public Task<BaseResponse> HandleUploadFileInChunks(IBrowserFile file, long chunkSize, string? csrfToken = null);

        /// <summary>
        /// Call API to upload file to Server
        /// </summary>
        /// <param name="file"></param>
        /// <param name="chunk"></param>
        /// <param name="chunkIndex"></param>
        /// <param name="totalChunks"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public Task<BaseResponse> UploadFileChunkSize(IBrowserFile file, ArraySegment<byte> chunk, int chunkIndex, long totalChunks, string? csrfToken = null);
        public Task<BaseResponse> CheckRecentFileUploaded();
        public Task<BaseResponse> GetNewestVoyageTemplate();
        public Task<FileDTO> GetFileByPath(string path);

    }
}
