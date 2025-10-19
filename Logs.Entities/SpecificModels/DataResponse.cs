using System;
using System.Collections.Generic;

namespace Logs.Entities.DBModels;
[Serializable]
public class DataResponse
{
	ResultStatus _resultStatus;
	public DataResponse()
	{
		_resultStatus = new ResultStatus();
		_resultStatus.ErrorCode = ErrorTypes.NoError.ToString();

	}

	public ResultStatus Status
	{
		get
		{
			return _resultStatus;
		}
		set
		{
			_resultStatus = value;
		}
	}
	public List<string> Errors { get; set; } = new();
	public dynamic DataValue { get; set; }

	public bool IsOperationSuccess()
	{
		if (this.Status != null && this.Status.IsSuccess) return true;

		return false;
	}
}
[Serializable]
public class ResultStatus
{
	public bool IsSuccess { get; set; }
	public string Message { get; set; }
	public long TotalRecordCount { get; set; }
	public string DataValueType { get; set; }
	public string OperationName { get; set; }

	public string ErrorCode { get; set; }
	public string ErrorTechnicalDetails { get; set; }
	public int? ApplicationErrorLogID { get; set; }
	public int? InsertedCount { get; set; }
	public int? UpdatedCount { get; set; }
	public List<string> Errors { get; set; } = new();
}
public enum ErrorTypes
{
	NoError = 0,
	DBError = 1,
	DuplicateValue = 2,
	NullParameter = 3,

	CanNotSave = 10,

	NotFound = 20,
	Exception = 21,
	ValidationError = 22,
	SystemException = 21,
	RecordsDoesNotExist = 22,
	DeletedRecord = 23,
	BuisnessLogicFail = 24,
	MemberDateValidation = 25,
	MemberAssemblyDateValidation = 26,

	UserNotInCurrentSystem = 100,

}
