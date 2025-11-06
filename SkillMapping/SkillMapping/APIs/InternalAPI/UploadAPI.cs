using SkillMapping.Services.FileManagers;
using SkillMapping.Shared.DTOs;
using SkillMapping.Shared.DTOs.FileManagers;
using SkillMapping.Shared.Utilities;
using Microsoft.AspNetCore.Mvc;

namespace SkillMapping.APIs.InternalAPI
{
    public class UploadAPI
    {
        public UploadAPI(WebApplication app)
        {
            var routeBuilder = app.MapGroup($"{Constants.INTERNAL_API}/file/");

            routeBuilder.MapPost("/upload-file", UploadFile);
            routeBuilder.MapPost("/upload-chunk", UploadFileChunkSize);

            routeBuilder.MapPost("/upload-template", UploadFileTemplate);
                //.WithMetadata(new ApiAuthorizeAttribute("SuperAdmin"));

            routeBuilder.MapGet("/upload-recently", CheckRecentFileUploaded);

            routeBuilder.MapDelete("/{fileUID}", DeleteFile);

            routeBuilder.MapGet("/get-newest-voyage-template", GetNewestVoyageTemplate);
            routeBuilder.MapGet("/get-file-infor-by-path", GetFileByPath);
        }
        public async Task<BaseResponse> GetFileByPath(string path,[FromServices] IFileManagerBusiness fileBusiness)
        {
            return await fileBusiness.GetFileByPath(path);
        }
        [IgnoreAntiforgeryToken]
        public async Task<BaseResponse> UploadFile(IFormFile file, [FromServices] IFileManagerBusiness fileBusiness)
        {
            if (file == null || file.Length == 0)
            {
                return new BaseResponse
                {
                    StatusCode = 400,
                    Message = "FILE_INVALID"
                };
            }
            var fileDTO = new UploadFileDTO
            {
                FileName = Path.GetFileName(file.FileName), 
                TotalSize = file.Length,                   
                ChunkIndex = 0,                           
                TotalChunks = 1,                            
                FileCategory = "Default"                  
            };

            return await fileBusiness.SaveFileChunkSize(file, fileDTO);
        }
        public async Task<BaseResponse> UploadFileChunkSize(IFormFile file, [FromForm] UploadFileDTO fileDTO, [FromServices] IFileManagerBusiness fileBusiness)
        {
            return await fileBusiness.SaveFileChunkSize(file, fileDTO);
        }
        public async Task<BaseResponse> UploadFileTemplate(IFormFile file, [FromForm] UploadFileDTO fileDTO, [FromServices] IFileManagerBusiness fileBusiness)
        {
            return await fileBusiness.SaveFileTemplate(file, fileDTO);
        }

        public async Task<BaseResponse> DeleteFile(Guid fileUID, [FromServices] IFileManagerBusiness fileBusiness)
        {
            return await fileBusiness.Remove(fileUID);
        }

        public async Task<BaseResponse> CheckRecentFileUploaded([FromServices] IFileManagerBusiness fileBusiness)
        {
            return await fileBusiness.CheckRecentFileUploaded();
        }
        public async Task<BaseResponse> GetNewestVoyageTemplate([FromServices] IFileManagerBusiness fileBusiness)
        {
            return await fileBusiness.GetNewestVoyageTemplate();
        }
    }
}
