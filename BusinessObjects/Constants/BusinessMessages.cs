namespace BusinessObjects.Constants
{
    public static class BusinessMessages
    {
        public const string ISSUE_NOT_FOUND = "Không tìm thấy phiếu xuất kho.";
        public const string ISSUE_ONLY_EDIT_DRAFT = "Chỉ có thể chỉnh sửa phiếu ở trạng thái nháp.";
        public const string ISSUE_ONLY_CREATOR_EDIT = "Chỉ có người tạo bản nháp mới được phép chỉnh sửa.";
        public const string ISSUE_ONLY_SUBMIT_DRAFT = "Chỉ có thể gửi duyệt phiếu ở trạng thái nháp.";
        public const string ISSUE_ONLY_APPROVE_DRAFT_PENDING = "Chỉ có thể duyệt phiếu ở trạng thái nháp hoặc chờ duyệt.";
        public const string ISSUE_ONLY_CANCEL_DRAFT_PENDING = "Chỉ có thể hủy phiếu ở trạng thái nháp hoặc chờ duyệt.";
        public const string ISSUE_CANCELLED_REMARK = " (Đã bị hủy)";
        public const string ISSUE_ONLY_POST_APPROVED = "Chỉ có thể nhập/xuất kho phiếu đã được duyệt.";
        public const string STOCK_NOT_FOUND_FOR_LOCATION = "Không có tồn kho cho sản phẩm ID {0} ở vị trí kho này.";
        public const string STOCK_NOT_ENOUGH = "Tồn kho không đủ cho sản phẩm ID {0}. Hiện tại: {1}, Yêu cầu: {2}";
        public const string SERIAL_NOT_AVAILABLE = "Serial {0} không có sẵn để xuất.";
        public const string ISSUE_DETAIL_EMPTY = "Phiếu xuất kho phải có ít nhất một sản phẩm.";

        public const string AUTH_INVALID_CREDENTIALS = "Sai tài khoản hoặc mật khẩu.";
        public const string AUTH_ACCOUNT_LOCKED = "Tài khoản của bạn đã bị khóa.";
        public const string AUTH_USER_NOT_FOUND = "Không tìm thấy người dùng.";
        public const string AUTH_PHONE_EXISTS = "Số điện thoại này đã được sử dụng bởi người dùng khác.";
        public const string AUTH_INCORRECT_PASSWORD = "Mật khẩu hiện tại không chính xác.";
        public const string AUTH_EMAIL_EXISTS = "Email này đã được sử dụng.";
        public const string ROLE_NOT_FOUND = "Vai trò không tồn tại.";
        public const string ADMIN_CANNOT_LOCK_SELF = "Admin không thể tự khóa tài khoản của chính mình.";
        public const string ROLE_NAME_EXISTS = "Tên vai trò này đã tồn tại.";
        public const string PERMISSION_NOT_FOUND = "Một hoặc nhiều quyền hạn không hợp lệ.";
    }
}
