using Logs.Entities.DBModels;

namespace Logs.Repository.Utils
{
	public static class DataResponseHelper
	{
		public static DataResponse CreateResponse(
			bool isSuccess,
			string operationName,
			string message,
			object data = null,
			string errorCode = null,
			int? applicationErrorLogId = null,
			List<string> errors = null)
		{
			return new DataResponse
			{
				DataValue = isSuccess ? data : null,
				Status = new ResultStatus
				{
					IsSuccess = isSuccess,
					Message = message,
					OperationName = operationName,
					ErrorCode = errorCode,
					ApplicationErrorLogID = applicationErrorLogId
				},
				Errors = errors ?? new List<string>()
			};
		}
	}
}
