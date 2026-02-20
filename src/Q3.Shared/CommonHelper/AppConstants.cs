namespace WC.Shared.CommonHelper
{
    public static class AppConstants
    {
        public static class ApiHeaders
        {
            public const string ApiKey = "ApiKey";
            public const string UserKey = "Userkey";
            public const string EmailKey = "Emailkey";
            public const string CookieToken = "IdpToken";
            public const string UserContext = "UserContext";
            public const string CurrentRoleContext = "CurrentRoleContext";
            public const string Authorization = "Authorization";
            public const string Origin = "Origin";
            public const string Referer = "Referer";
        }

        public static class  SharePointConstants
        {
            public const string AppFlowCacheKey = "SharePointAppFlowToken";
            public const string ObeFlowCacheKey = "SharePointObeFlowToken";
        }
        
        public static class Admin
        {
            public const string NoRecordFound = "No record found for businessID =";
            public const string ContentUpdatedSuccessfully = "Guidance content updated successfully.";
            public const string RecordFetchedSuccessfully = "Record Fetched Successfully.";
            public const string NotFound = "No Record Found.";
            public const string PleaseProvideNameorEmail = "Please provide either Name or Email for search.";
            public const string PleaseSearchNameorEmail = "Please search using only one field: Name or LoggedInUserEmail.";
            public const string UsersFetched = "Users fetched successfully.";
            public const string UserUpdatedSuccessfully = "User updated successfully.";
            public const string UserCreatedSuccessfully = "User created successfully.";
            public const string UserActive = "User activated successfully.";
            public const string UserInactive = "User inactivated successfully.";
            public const string UserNotFound = "User not found.";
            public const string UserRoleNotFound = "User role not found.";
            public const string NameIsRequired = "Name is required.";
            public const string EmailIsRequired = "Valid email is required.";
            public const string UserIdRequired = "User id must be greater than 0";
            public const string RoleIsRequired = "Role is required.";
        }

        public static class Teams
        {
            public const string Active = "Active";
            public const string Inactive = "Inactive";
        }
    }
}
