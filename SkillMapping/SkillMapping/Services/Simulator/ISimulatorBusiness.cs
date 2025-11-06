using SkillMapping.Shared.DTOs;

namespace SkillMapping.Services.Simulator
{
    public interface ISimulatorBusiness
    {
        public Task<BaseResponse> GetVesselName();
        public Task<BaseResponse> GetPortDetails();
        public Task<BaseResponse> GetFuelDetails();
        public Task<BaseResponse> GetVesselDetails(string vesselName, int year);
        public Task<BaseResponse> GetVesselYearDetails(string vesselName, int year);
    }
}
