using System.Data;
using System.Dynamic;
using SkillMapping.Dal.Utilities;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace SkillMapping.Dal.Repositories
{
    public interface IDataAccess
    {
        public List<dynamic> ExecuteStoredProcedure(string dataSetName, string storedProcedureName, SqlParameter[]? parameters);
        public List<dynamic> ToDynamic(DataTable dt);
    }

    public class DataAccess: IDataAccess
    {
        public static string? sqlDataSource;
        private readonly ILogger<DataAccess> _logger;

        public DataAccess(ILogger<DataAccess> logger)
        {
            _logger = logger;
            sqlDataSource = ApplicationDbContext.GetSessionByName("ConnectionStrings", "SimulatorDatabase");
        }

        public List<dynamic> ExecuteStoredProcedure(string dataSetName, string storedProcedureName, SqlParameter[]? parameters)
        {
            try
            {
                DataSet ds = new(dataSetName);
                using (SqlConnection myCon = new(sqlDataSource))
                {
                    myCon.Open();
                    using (SqlCommand myCommand = new(storedProcedureName, myCon))
                    {
                        myCommand.CommandType = CommandType.StoredProcedure;

                        if (parameters != null)
                        {
                            myCommand.Parameters.AddRange(parameters);
                        }

                        SqlDataAdapter da = new();
                        da.SelectCommand = myCommand;
                        da.Fill(ds);
                        myCon.Close();
                    }
                }

                var results = ToDynamic(ds.Tables[0]);
                return results;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                _logger.LogCritical(ex.StackTrace);
                throw;
            }
        }

        public List<dynamic> ToDynamic(DataTable dt)
        {
            var dynamicDt = new List<dynamic>();
            foreach (DataRow row in dt.Rows)
            {
                var dyn = new ExpandoObject();
                try
                {
                    foreach (DataColumn column in dt.Columns)
                    {
                        var dic = (IDictionary<string, object>)dyn!;
                        dic[column.ColumnName] = row[column];
                    }
                    var temp = JsonConvert.DeserializeObject<Dictionary<string, object>>(JsonConvert.SerializeObject(dyn));
                    if (temp != null)
                    {
                        dynamicDt.Add(temp);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogInformation(JsonConvert.SerializeObject(dyn));
                    _logger.LogError(ex.Message);
                    _logger.LogCritical(ex.StackTrace);
                }
            }
            return dynamicDt;
        }

    }
}
