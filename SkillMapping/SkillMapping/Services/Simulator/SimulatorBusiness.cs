using System.Data;
using SkillMapping.Services.CurrentUsers;
using SkillMapping.Shared.DTOs;
using Microsoft.Data.SqlClient;
using SkillMapping.Dal.Repositories;
using SkillMapping.Services.User;

namespace SkillMapping.Services.Simulator
{
    public class SimulatorBusiness : BaseBusiness, ISimulatorBusiness
    {
        private IDataAccess _dataAccess;
        private ILogger<SimulatorBusiness> _logger;
        public SimulatorBusiness(ICurrentUserBusiness currentUserBusiness, IDataAccess dataAccess, ILogger<SimulatorBusiness> logger) : base(currentUserBusiness,logger)
        {
            _logger = logger;
            _dataAccess = dataAccess;
        }

        public Task<BaseResponse> GetVesselName()
        {
            try
            {
                var data = _dataAccess.ExecuteStoredProcedure("VesselList", "SP_CII_SIMULATOR_GET_VESSEL", null);
                return Task.FromResult(SuccessResponse(data));
            }
            catch (Exception ex)
            {
                return Task.FromResult(CatchErrorResponse(ex));
            }
        }

        public Task<BaseResponse> GetFuelDetails()
        {
            try
            {
                var data = _dataAccess.ExecuteStoredProcedure("FuelType", "SP_CII_SIMULATOR_GET_FUEL_TYPE", null);
                return Task.FromResult(SuccessResponse(data));
            }
            catch (Exception ex)
            {
                return Task.FromResult(CatchErrorResponse(ex));
            }
        }

        public Task<BaseResponse> GetPortDetails()
        {
            try
            {
                var data = _dataAccess.ExecuteStoredProcedure("PortList", "SP_CII_SIMULATOR_GET_PORT", null);
                return Task.FromResult(SuccessResponse(data));
            }
            catch (Exception ex)
            {
                return Task.FromResult(CatchErrorResponse(ex));
            }
        }

        public Task<BaseResponse> GetVesselDetails(string vesselName, int year)
        {
            SqlParameter[] parameters =
            [
                new SqlParameter("@VESSEL_NAME", SqlDbType.NVarChar) { Value = vesselName.Equals("\"\"") ? DBNull.Value : vesselName },
                new SqlParameter("@VESSEL_REFERENCE_YEAR", SqlDbType.Int) { Value = year }
            ];

            try
            {
                var data = _dataAccess.ExecuteStoredProcedure("VesselYearList", "SP_CII_SIMULATOR_VESSEL_DETAIL", parameters);
                return Task.FromResult(SuccessResponse(data));
            }
            catch (Exception ex)
            {
                return Task.FromResult(CatchErrorResponse(ex));
            }
        }

        public Task<BaseResponse> GetVesselYearDetails(string vesselName, int year)
        {
            SqlParameter[] parameters =
            [
                new SqlParameter("@VESSEL_NAME", SqlDbType.NVarChar) { Value = vesselName.Equals("\"\"") ? DBNull.Value : vesselName },
                new SqlParameter("@VESSEL_REFERENCE_YEAR", SqlDbType.Int) { Value = year }
            ];

            try
            {
                var data = _dataAccess.ExecuteStoredProcedure("VesselRequiredYearList", "SP_CII_SIMULATOR_GET_CII_REFERENCE", parameters);
                return Task.FromResult(SuccessResponse(data));
            }
            catch (Exception ex)
            {
                return Task.FromResult(CatchErrorResponse(ex));
            }
        }
    }
}
