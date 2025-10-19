using Logs.Entities.DBModels;

namespace Logs.Repository.Interfaces
{
    public interface IStandardCostDetailRepository
    {
        Task<DataResponse> GetDetailsByMasterId(int masterId);
        Task<DataResponse> DeleteDetail(int detailId);
    }
}
