using System.ComponentModel;

namespace WC.Shared.Enums
{
    public static class Enum
    {
        public static string GetDescription<T>(this T enumValue)
        {
            
                var fieldInfo = enumValue?.GetType()?.GetField(enumValue.ToString() ?? "");

                if (fieldInfo != null)
                {
                    var descriptionAttributes = (DescriptionAttribute[])fieldInfo.GetCustomAttributes(typeof(DescriptionAttribute), false);

                    if (descriptionAttributes != null && descriptionAttributes.Length > 0)
                    {
                        return descriptionAttributes[0].Description;
                    }
                }
            
            return string.Empty;
        }

        public enum ResponseMessagesList
        {
            [Description("Data successfully retrieved")]
            DataSuccessfullyRetrieved,
            [Description("No record found")]
            NoRecordFound,
            [Description("Data saved successfully")]
            SavedSuccessfully,
            [Description("Data not saved")]
            NotSaved,
            [Description("Data updated successfully")]
            UpdatedSuccessfully,
            [Description("Not updated")]
            NotUpdated,
            [Description("Already exists")]
            AlreadyExists,
            [Description("Record deleted successfully")]
            DeleteSuccessfully,
            [Description("Record not deleted")]
            NotDeleted,
            [Description("Invalid field")]
            InvalidField,
            [Description("Failure")]
            Failure

        }

        public enum AuthorizationKey
        {
            [Description("Bearer ")]
            Bearer,
            [Description("sub")]
            Sub,
            [Description("upn")]
            Upn,
            [Description("unique_name")]
            UniqueName
        }

        public enum JwtClaims
        {
            [Description("Bearer ")]
            Bearer,
            [Description("upn")]
            Upn,
            [Description("unique_name")]
            UniqueName,
            [Description("sub")]
            Sub,
            [Description("name")]
            Name,
            [Description("given_name")]
            GivenName,
            [Description("family_name")]
            FamilyName,
            [Description("email_verified")]
            EmailVerified,
            [Description("exp")]
            Expiry
        }

        public enum FileOperations
        {
            [Description("Folder not found for file upload")]
            FolderNotFound,

            [Description("Failed to delete file from sharepoint")]
            FileNotDeletedSharepoint,

            [Description("File not found on sharepoint")]
            FileNotFoundSharepoint,

            [Description("File path is null or empty")]
            FilePathEmpty,

            [Description("File(s) uploaded successfully")]
            FileUploadedSuccessfully,

            [Description("File deleted successfully")]
            FileDeletedSuccessfully,

            [Description("File details not found")]
            FileDetailsNotFound
        }

        public enum SectionEnums
        {
            [Description("Pre-engagement Execution")]
            PreEngagementExecution = 1,

            [Description("Planning")]
            Planning,

            [Description("Engagement Execution")]
            EngagementExecution,

            [Description("Engagement Quality Review")]
            EngagementQualityReview,

            [Description("Consultation")]
            Consultation,

            [Description("Deliverables")]
            Deliverables,

            [Description("Management Representation")]
            ManagementRepresentation,

            [Description("Hard Files")]
            HardFiles,

            [Description("Final Declaration")]
            FinalDeclaration,
        }
    }
    
}
