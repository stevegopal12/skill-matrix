namespace SkillMapping.Shared.Utilities
{
    public class Constants
    {
        public static string INTERNAL_API = "/internal/api";
        public static string EXTERNAL_API = "/api";

        public const string DATA_NULL = "COM_ERR_DATA_NOT_FOUND";
        public const string USER_BLOCKED = "COM_ERR_USER_BLOCKED";
        public const string USER_MISSING_PASSWORD = "COM_ERR_USER_MISSING_PASSWORD";
        public const string ERROR_NOTI = "SYS_ERR";
        public const string ERROR_EVENTBUS = "SYS_ERR";
        public const string REQUIRE_DATA = "_ERR_REQUIRED";
        public const string FK_INVALID = "_ERR_FK_INVALID";
        public const string DUPLICATE_DATA = "_ERR_DUPLICATE";
        public const string INVALID_DATA = "_ERR_INVALID";
        public const string NOT_FOUND_DATA = "_ERR_NOT_FOUND";
        public const string NOT_MATCH = "_ERR_NOT_MATCH";
        public const string LIMIT_LENGHTH = "_ERR_LIMIT_LENGHTH";
        public const string MAX_LENGTH = "_ERR_MAX_LENGTH";
        public const string LIMIT = "_ERR_LIMIT";

        public const string SUCCESS_CREATE = "_SUCCESS_CREATE";
        public const string SUCCESS_UPDATE = "_SUCCESS_UPDATE";
        public const string SUCCESS_DELETE = "_SUCCESS_DELETE";
        public const string SUCCESS_RESTORE = "_SUCCESS_RESTORE";

        public const string SUCCESS_VERIFY = "_SUCCESS_VERIFY";

        // Azure account status
        public const string USER_SUSPENDED = "_COM_ERR_USER_SUSPENDED";
        public const string USER_UNSUBSCRIBED = "_COM_ERR_USER_UNSUBSCRIBED";

        public const int PER_PAGE = 20;
        public const int PER_PAGE_ALL = 100;

        public const string POWERBI_CREDENTIAL_SETTING_KEY = "PowerBiCredential";
        public const string POWERBI_SETTING_KEY = "PowerBi";

        // File Management
        public const int FILE_CHUNK_SIZE = 1024 * 1024; // default 1MB chunks
        public const int FILE_LIMIT_SIZE = 10 * FILE_CHUNK_SIZE;


    }
}
