using SkillMapping.Dal.Entities;
using SkillMapping.Dal.Repositories.FileManagement;
using SkillMapping.Helpers;
using SkillMapping.Services.CurrentUsers;
using SkillMapping.Services.User;
using SkillMapping.Shared.DTOs;
using SkillMapping.Shared.DTOs.FileManagers;
using SkillMapping.Shared.Enums;
using SkillMapping.Shared.Utilities;
using Microsoft.AspNetCore.StaticFiles;

namespace SkillMapping.Services.FileManagers
{
    public class FileManagerBusiness : BaseBusiness, IFileManagerBusiness
    {
        private readonly string _uploadFolder = "wwwroot/Uploads";
        private readonly string _uploadPath = "";
        private static readonly string[] AllowedExtensions = { /*".xls", ".xlsx" ,*/".png", ".jpg", ".jpeg" };
        private static readonly string[] AllowedMimeTypes = {
            //"application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", // .xlsx
            //"application/vnd.ms-excel" , // .xls
            "image/png", // .png
            "image/jpeg"
        };

        private IFileManagerRepository _fileRepository;
        private readonly IDTOConverter<The_File_Management, FileDTO> _dtoConverter;
        private ILogger<FileManagerBusiness> _logger;
        public FileManagerBusiness(IFileManagerRepository fileRepository, ICurrentUserBusiness currentUserBusiness, ILogger<FileManagerBusiness> logger): base(currentUserBusiness, logger)
        {
            _uploadPath = Path.Combine(Directory.GetCurrentDirectory(), _uploadFolder);

            // Create upload directory if it doesn't exist
            if (!Directory.Exists(_uploadPath))
            {
                Directory.CreateDirectory(_uploadPath);
            }
            _logger = logger;

            _fileRepository = fileRepository;
            _dtoConverter = new GenericDTOConverter<The_File_Management, FileDTO>();
        }

        public async Task<BaseResponse> SaveFileChunkSize(IFormFile file, UploadFileDTO fileDTO)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequestResponse("FILE_INVALID");
            }

            var fileProvider = new FileExtensionContentTypeProvider();
            // Figures out what the content type should be based on the file name.  
            if (!fileProvider.TryGetContentType(file.FileName, out string contentType))
            {
                throw new ArgumentOutOfRangeException($"Unable to find Content Type for file name {file.FileName}.");
            }

            string extension = Path.GetExtension(file.FileName).ToLower();
            if (!AllowedExtensions.Contains(extension))
            {
                // "Invalid file extension. Only .xls and .xlsx files are allowed.";
                return BadRequestResponse("INVALID_FILE_EXTENTION");
            }

            if (!AllowedMimeTypes.Contains(contentType))
            {
                // "Invalid file type. Please upload a valid Excel file.";
                return BadRequestResponse("INVALID_FILE_TYPE");
            }

            if (file.Length >= Constants.FILE_LIMIT_SIZE)
            {
                return BadRequestResponse("FILE_INVALID_SIZE");
            }
            Guid userId = new Guid();
            if (_currentUser.GetCurrentUserId() != null)
            {
                userId = Guid.Parse(_currentUser.GetCurrentUserId());

                var find = await _fileRepository.FindAsync(x => x.FileName == fileDTO.FileName && x.CreatedBy == userId && x.FileKind == ImportFileKind.Temp.ToString());
                if (find.Any())
                {
                    return BadRequestResponse("EXISTED_TEMP_FILE");
                }
            }
      
            string tempFilePath = Path.Combine(_uploadPath, $"{fileDTO.FileName}.part_{fileDTO.ChunkIndex}");
            string message = "CHUNK_UPLOADED";

            // Save the chunk
            using (var stream = new FileStream(tempFilePath, FileMode.Create, FileAccess.Write))
            {
                await file.CopyToAsync(stream);
            }

            // Check if all chunks are uploaded
            FileDTO? fileData = null;
            var chunkFiles = Directory.GetFiles(_uploadPath, $"{fileDTO.FileName}.part_*");
            if (chunkFiles.Length == fileDTO.TotalChunks)
            {
                string finalFile = await MergeChunks(fileDTO.FileName, fileDTO.TotalChunks);
    
                // Save file information to database

                The_File_Management fileEntity = new()
                {
                    FileName = fileDTO.FileName,
                    FileSize = fileDTO.TotalSize,
                    FileKind = ImportFileKind.Temp.ToString(),
                    FilePath = finalFile,
                    Category = fileDTO.FileCategory,
                    CreatedBy = userId,
                    CreatedDate = DateTime.Now,
                    ModifiedBy = userId,
                    ModifiedDate = DateTime.Now,
                };
                await _fileRepository.AddAsync(fileEntity);

                fileData = _dtoConverter.ToDTO(fileEntity, fileData);
                message = "FILE_UPLOADED_SUCCESSFULLY";
            }

            return SuccessResponse(fileData, message);
        }

        private async Task<string> MergeChunks(string? fileName, int totalChunks)
        {
            var prefixFileName = DateTime.Now.ToString("yyyyMMddHHmmss");
            string filePathDb = $"{_uploadFolder}/{prefixFileName}_{fileName}";

            filePathDb = $"{_uploadFolder}/{fileName}"; 

            string finalFilePath = Path.Combine(Directory.GetCurrentDirectory(), filePathDb);

            using (var finalStream = new FileStream(finalFilePath, FileMode.Create))
            {
                for (int i = 0; i < totalChunks; i++)
                {
                    string chunkPath = Path.Combine(_uploadPath, $"{fileName}.part_{i}");
                    using (var chunkStream = new FileStream(chunkPath, FileMode.Open))
                    {
                        await chunkStream.CopyToAsync(finalStream);
                    }
                    File.Delete(chunkPath);
                }
            }
            return filePathDb;
        }

        public async Task<BaseResponse> Remove(Guid fileUID)
        {
            try
            {
                // find file data
                var find = await _fileRepository.GetByIdAsync(fileUID);
                if (find == null)
                {
                    return NotFoundResponse("NOT_FOUND");
                }

                var filePath = Path.Combine(Directory.GetCurrentDirectory(), find.FilePath);

                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                    await _fileRepository.DeleteAsync(find);
                    return SuccessResponse(null, "File deleted successfully");
                }
                else
                {
                    return NotFoundResponse("File not found");
                }
            }
            catch (Exception ex)
            {
                return DefineResponse(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        public async Task<BaseResponse> GetFileByPath(string relativePath)
        {
            try
            {
                if (string.IsNullOrEmpty(relativePath))
                    return BadRequestResponse("INVALID_PATH");

                // tìm file trong DB theo path
                var entity = await _fileRepository.FindAsync(x => x.FilePath == relativePath);

                if (entity == null || !entity.Any())
                    return NotFoundResponse("FILE_NOT_FOUND");

                // Convert sang DTO
                FileDTO? fileDTO = null;
                fileDTO = _dtoConverter.ToDTO(entity.First(), fileDTO);

                return SuccessResponse(fileDTO);
            }
            catch (Exception ex)
            {
                return DefineResponse(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// find the recent file uploaded with kind by Temp
        /// </summary>
        /// <returns></returns>
        public async Task<BaseResponse> CheckRecentFileUploaded()
        {
            var userId = Guid.Parse(_currentUser.GetCurrentUserId());
            var find = await _fileRepository.FindAsync(x => x.CreatedBy == userId && x.FileKind == ImportFileKind.Temp.ToString() && x.Category != null);
            FileDTO? fileDTO = null;
            if (find.Any())
            {
                fileDTO = _dtoConverter.ToDTO(find.First(), fileDTO);
            }
            return SuccessResponse(fileDTO);
        }

        public async Task<BaseResponse> GetNewestVoyageTemplate()
        {

            var find = await _fileRepository.FindAsync(x=>x.Category != null);
            FileDTO? fileDTO = null;
            if (find.Any())
            {
                fileDTO = _dtoConverter.ToDTO(find.Last(), fileDTO);
            }
            return SuccessResponse(fileDTO);
        }

        public async Task<BaseResponse> SaveFileTemplate(IFormFile file, UploadFileDTO fileDTO)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequestResponse("FILE_INVALID");
            }

            var fileProvider = new FileExtensionContentTypeProvider();
            // Figures out what the content type should be based on the file name.  
            if (!fileProvider.TryGetContentType(file.FileName, out string contentType))
            {
                throw new ArgumentOutOfRangeException($"Unable to find Content Type for file name {file.FileName}.");
            }

            string extension = Path.GetExtension(file.FileName).ToLower();
            if (!AllowedExtensions.Contains(extension))
            {
                // "Invalid file extension. Only .xls and .xlsx files are allowed.";
                return BadRequestResponse("INVALID_FILE_EXTENTION");
            }

            if (!AllowedMimeTypes.Contains(contentType))
            {
                // "Invalid file type. Please upload a valid Excel file.";
                return BadRequestResponse("INVALID_FILE_TYPE");
            }

            if (file.Length >= Constants.FILE_LIMIT_SIZE)
            {
                return BadRequestResponse("FILE_INVALID_SIZE");
            }
            var userId = Guid.Parse(_currentUser.GetCurrentUserId());
            var userRole = _currentUser.GetCurrentUserRole();

            if (userRole != nameof(Shared.Enums.UserRole.SuperAdmin)){
                return DefineResponse(403, "UNAUTHORIZED");
            }


            string tempFilePath = Path.Combine(_uploadPath, $"{fileDTO.FileName}");

            // Save the chunk
            using (var stream = new FileStream(tempFilePath, FileMode.Create, FileAccess.Write))
            {
                await file.CopyToAsync(stream);
            }

            // Check if all chunks are uploaded
            FileDTO? fileData = null;


            // Save file information to database

            The_File_Management fileEntity = new()
            {
                FileName = fileDTO.FileName,
                FileSize = fileDTO.TotalSize,
                FileKind = ImportFileKind.Temp.ToString(),
                FilePath = tempFilePath,
                Category = fileDTO.FileCategory,
                CreatedBy = userId,
                CreatedDate = DateTime.Now,
                ModifiedBy = userId,
                ModifiedDate = DateTime.Now,
            };
            await _fileRepository.AddAsync(fileEntity);

            fileData = _dtoConverter.ToDTO(fileEntity, fileData);
            string message = "FILE_UPLOADED_SUCCESSFULLY";


            return SuccessResponse(fileData, message);
        }
    }
}
