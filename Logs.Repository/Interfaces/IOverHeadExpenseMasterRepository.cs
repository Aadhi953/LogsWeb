using Logs.Entities.DbModel;
using Logs.Entities.DBModels;

namespace Logs.Repository.Interfaces
{
    public interface IOverHeadExpenseMasterRepository
    {
        Task<DataResponse> GetAllOverHeadExpenseMasters();
        Task<DataResponse> GetOverHeadExpenseMasterById(int id);
        Task<DataResponse> SaveOrUpdateOverHeadExpenseMaster(OverheadExpenseMaster master, List<OverheadExpenseCost> costs);
        Task<DataResponse> DeleteOverHeadExpenseMaster(int id);
    }
}
