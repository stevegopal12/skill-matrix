
using SkillMapping.Client.SharedState;
using SkillMapping.Shared.DTOs;
using SkillMapping.Shared.DTOs.FileManagers;
using SkillMapping.Shared.Utilities;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Newtonsoft.Json;

namespace SkillMapping.Client.Services.Generic
{
    public class FileService: Service<BaseResponse>, IFileService
    {
        private UploadFileState _uploadFileState;

        public FileService(IHttpClientFactory httpClientFactory, NavigationManager navigationManager, UploadFileState uploadFileState)
            : base(httpClientFactory, navigationManager, "file")
        {
            _uploadFileState = uploadFileState;
        }

        /// <summary>
        /// Call API to upload file to Server
        /// </summary>
        /// <param name="file"></param>
        /// <param name="chunk"></param>
        /// <param name="chunkIndex"></param>
        /// <param name="totalChunks"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<BaseResponse> UploadFileChunkSize(IBrowserFile file, ArraySegment<byte> chunk, int chunkIndex, long totalChunks, string? csrfToken = null)
        {

            var url = $"{Constants.INTERNAL_API}/{_endpoint}/upload-chunk";

            var content = new MultipartFormDataContent
            {
                { new ByteArrayContent(chunk.ToArray()), "file", file.Name },
                { new StringContent(file.Name), "FileName" },
                { new StringContent(file.Size.ToString()), "TotalSize" },
                { new StringContent(chunkIndex.ToString()), "ChunkIndex" },
                { new StringContent(totalChunks.ToString()), "TotalChunks" }
            };
            var res = await ClientRequest.SendAsync(_httpClient, HttpMethod.Post, url, content, csrfToken);
            var baseResponse = JsonConvert.DeserializeObject<BaseResponse>(res);
            if (baseResponse == null)
            {
                throw new Exception($"Error: {baseResponse?.Message ?? "Failed to fetch data."}");
            }
            return baseResponse;
        }
        public async Task<BaseResponse> UploadFileTemplate(IBrowserFile file, string? csrfToken = null)
        {
            try
            {
                string url = $"{Constants.INTERNAL_API}/{_endpoint}/upload-template";
                using var content = new MultipartFormDataContent();
                using var stream = file.OpenReadStream(file.Size); // Read file stream

                content.Add(new StreamContent(stream), "file", file.Name); // Attach file
                content.Add(new StringContent(file.Name), "FileName");
                content.Add(new StringContent(file.Size.ToString()), "TotalSize");
                var res = await ClientRequest.SendAsync(_httpClient, HttpMethod.Post, url, content, csrfToken);
                var baseResponse = JsonConvert.DeserializeObject<BaseResponse>(res);
                if (baseResponse == null)
                {
                    throw new Exception($"Error: {baseResponse?.Message ?? "Failed to fetch data."}");
                }
                return baseResponse;
            }
            catch (Exception ex) {
                throw;
            }
        }

        /// <summary>
        /// handle the upload file in chunk size
        /// </summary>
        /// <param name="file"></param>
        /// <param name="chunkSize">= 1024 * 1024; // 1MB chunks</param>
        /// <returns></returns>
        public async Task<BaseResponse> HandleUploadFileInChunks(IBrowserFile file, long chunkSize, string? csrfToken = null)
        {

            var buffer = new byte[chunkSize];
            long totalSize = file.Size;
            long totalChunks = (long)Math.Ceiling((double)totalSize / chunkSize);
            long bytesSent = 0;
            int chunkIndex = 0;
            BaseResponse finalResponse = null;
            using var stream = file.OpenReadStream(long.MaxValue);
            while (bytesSent < totalSize)
            {
                int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
                if (bytesRead == 0) break;

                var chunk = new ArraySegment<byte>(buffer, 0, bytesRead);

                // Call API
                var response = await UploadFileChunkSize(file, chunk, chunkIndex, totalChunks, csrfToken);
                if (response.StatusCode != 200)
                {
                    Console.WriteLine($"Error uploading chunk {chunkIndex}");
                    return response;
                }

                bytesSent += bytesRead;
                chunkIndex++;

                // Update progress percentage
                _uploadFileState.CurrentValue = (int)((bytesSent / (double)totalSize) * 100);
                finalResponse = response;
            }

            Console.WriteLine("Upload complete!");
            
            return finalResponse;
        }

        public async Task<BaseResponse> CheckRecentFileUploaded()
        {
  
                var url = $"{Constants.INTERNAL_API}/{_endpoint}/upload-recently";
                var res = await ClientRequest.SendAndGetDataAsync<BaseResponse>(_httpClient, HttpMethod.Get, url, null);
                return res;

        }

        public async Task<BaseResponse> GetNewestVoyageTemplate()
        {
            var url = $"{Constants.INTERNAL_API}/{_endpoint}/get-newest-voyage-template";
            var res = await ClientRequest.SendAndGetDataAsync<BaseResponse>(_httpClient, HttpMethod.Get, url, null);
            return res;
        }
        public async Task<FileDTO> GetFileByPath(string path)
        {
            var url = $"{Constants.INTERNAL_API}/{_endpoint}/get-file-infor-by-path?path={path}";
            var res = await ClientRequest.SendAndGetDataAsync<FileDTO>(_httpClient, HttpMethod.Get, url, null);
            return res;
        }
    }
}
