using Logs.Entities.DbModel;
using Logs.Entities.DBModels;

namespace Logs.Repository.Interfaces
{
    public interface IBrokerMasterRepository
    {
        Task<DataResponse> GetAllBrokerMasters();
    }
}