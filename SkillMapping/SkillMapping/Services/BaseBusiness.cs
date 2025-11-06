using SkillMapping.Services.CurrentUsers;
using SkillMapping.Shared.DTOs;
using SkillMapping.Shared.Utilities;
using Newtonsoft.Json;

namespace SkillMapping.Services
{
    public class BaseBusiness: IDisposable
    {
        protected ICurrentUserBusiness _currentUser;
        protected readonly ILogger _logger;

        public BaseBusiness(ICurrentUserBusiness currentUserBusiness, ILogger logger)
        {
            _currentUser = currentUserBusiness;
            _logger = logger;
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                // các đối tượng có Dispose gọi ở đây
                //if (context != null) context.Dispose();
            }
        }

        ~BaseBusiness()
        {
            Dispose();
        }

        protected BaseResponse DefineResponse(int statusCode, string message, object? data = null)
        {
            return new BaseResponse()
            {
                StatusCode = statusCode,
                Message = message,
                Data = data
            };
        }

        protected BaseResponse SuccessResponse(object? data = null, string message = "success")
        {
            return new BaseResponse()
            {
                StatusCode = 200,
                Data = data,
                Message = message,
            };
        }

        protected BaseResponse DataNullResponse()
        {
            return new BaseResponse()
            {
                StatusCode = 404,
                Message = Constants.DATA_NULL,
            };
        }

        protected BaseResponse BadRequestResponse(string message)
        {
            _logger.LogError("Exception caught: {Message}", message);
            return new BaseResponse()
            {
                StatusCode = 400,
                Message = message,
            };
        }

        protected BaseResponse NotFoundResponse(string message)
        {
            _logger.LogError("Exception caught: {Message}", message);
            return new BaseResponse()
            {
                StatusCode = 404,
                Message = message,
            };
        }

        protected BaseResponse CatchErrorResponse(Exception e)
        {
            _logger.LogError(e, "Exception caught: {Message}", e.Message);
            return new BaseResponse()
            {
                StatusCode = 500,
                Data = e.Message,
                Message = Constants.ERROR_NOTI,
            };
        }
    }
}
