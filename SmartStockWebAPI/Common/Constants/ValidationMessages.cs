namespace SmartStockWebAPI.Common.Constants
{
    public static class ValidationMessages
    {
        public const string PROFILE_FULLNAME_REQUIRED = "Họ và tên không được để trống.";
        public const string PROFILE_OLDPASSWORD_REQUIRED = "Mật khẩu cũ không được để trống.";
        public const string PROFILE_NEWPASSWORD_REQUIRED = "Mật khẩu mới không được để trống.";
        public const string PROFILE_NEWPASSWORD_MINLENGTH = "Mật khẩu mới phải có ít nhất 8 ký tự.";
        public const string PROFILE_PHONE_FORMAT = "Số điện thoại phải bao gồm đúng 10 chữ số.";
        public const string PROFILE_PASSWORD_UPPERCASE = "Mật khẩu phải chứa ít nhất một chữ in hoa.";
        public const string PROFILE_PASSWORD_LOWERCASE = "Mật khẩu phải chứa ít nhất một chữ thường.";
        public const string PROFILE_PASSWORD_NUMBER = "Mật khẩu phải chứa ít nhất một chữ số.";
        public const string PROFILE_PASSWORD_SPECIAL = "Mật khẩu phải chứa ít nhất một ký tự đặc biệt.";
        public const string USER_EMAIL_REQUIRED = "Email không được để trống.";
        public const string USER_EMAIL_INVALID = "Email không đúng định dạng.";
        public const string USER_PASSWORD_REQUIRED = "Mật khẩu không được để trống.";
        public const string USER_ROLE_REQUIRED = "Vui lòng chọn vai trò.";
        public const string ROLE_NAME_REQUIRED = "Tên vai trò không được để trống.";
        public const string STATUS_REQUIRED = "Trạng thái không được để trống.";

        public const string ISSUE_RECEIVER_REQUIRED = "Tên người nhận không được để trống.";
        public const string ISSUE_REASON_REQUIRED = "Lý do xuất không được để trống.";
        public const string ISSUE_DETAIL_REQUIRED = "Phiếu xuất phải có ít nhất một sản phẩm.";
        public const string ISSUE_PRODUCT_INVALID = "Vui lòng chọn sản phẩm hợp lệ.";
        public const string ISSUE_LOCATION_INVALID = "Vui lòng chọn vị trí kho.";
        public const string ISSUE_UNIT_INVALID = "Vui lòng chọn đơn vị tính.";
        public const string ISSUE_QTY_INVALID = "Số lượng xuất phải lớn hơn 0.";
    }
}
