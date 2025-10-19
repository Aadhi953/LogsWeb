using Logs.Entities.DBModels;

namespace Logs.Repository.Interfaces
{
    public interface IOverHeadExpenseCostRepository
    {
        Task<DataResponse> GetCostsByMasterId(int masterId);
        Task<DataResponse> DeleteCost(int costId);
    }
}
