namespace SmartStockWebAPI.Common.Constants
{
    public static class SystemMessages
    {
        public const string SUCCESS = "Request successful";
        public const string GET_SUCCESS = "Get data successfully";
        public const string CREATE_SUCCESS = "Resource created successfully";
        public const string UPDATE_SUCCESS = "Resource updated successfully";
        public const string DELETE_SUCCESS = "Resource deleted successfully";
        
        public const string VALIDATION_FAILED = "Validation failed";
        public const string NOT_FOUND = "Resource does not exist";
        public const string CONFLICT = "Duplicate data or business rule conflict";
        public const string INTERNAL_ERROR = "Server-side error";
        public const string UNAUTHORIZED = "Authentication required";
        public const string FORBIDDEN = "No permission to perform this action";

        // Issue Messages
        public const string ISSUE_SUBMITTED = "Issue submitted for approval.";
        public const string ISSUE_APPROVED = "Issue approved.";
        public const string ISSUE_REJECTED = "Issue rejected.";
        public const string ISSUE_POSTED = "Issue posted and stock deducted.";
        public const string INVALID_STATUS_DRAFT = "Only DRAFT issues can be updated or submitted.";
        public const string INVALID_STATUS_APPROVAL = "Invalid status for approval.";
        public const string ONLY_APPROVED_CAN_POST = "Only APPROVED issues can be posted.";
    }
}
