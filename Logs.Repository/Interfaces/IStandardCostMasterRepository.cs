using Logs.Entities.DbModel;
using Logs.Entities.DBModels;

namespace Logs.Repository.Interfaces
{
    public interface IStandardCostMasterRepository
    {
        Task<DataResponse> GetAllStandardCostMasters();
        Task<DataResponse> GetStandardCostMasterById(int id);
        Task<DataResponse> SaveOrUpdateStandardCostMaster(StandardCostMaster master, List<StandardCostDetail> details);
        Task<DataResponse> DeleteStandardCostMaster(int id);
    }
}
