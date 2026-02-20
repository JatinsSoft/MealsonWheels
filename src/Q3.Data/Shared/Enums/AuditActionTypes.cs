
namespace WC.Data.Shared.Enums
{
    public class AuditActionTypes
    {
        public enum AuditLogActionTypeEnum
        {
            CreateDocument = 1,
            UploadDocument = 2,
            DeleteDocument = 3,
            AddComment = 4,
            ReplyOrResolveComment = 5,
            SectionSignOff = 6,
            FinalDeclarationSignOff = 7,
            SignOffByEP = 8,
            SignOffByEL = 9,
            SignOffByEQR = 10,
            CheckStatus = 11,
            ViewSection = 12,
            ViewDocument = 13,
            ViewComment = 14,
            DownloadDocument = 15,
            CreateJob,
            CloseJob,
            DeleteComment,
            EditComment
        }

        public enum TeamAccessActionTypeEnum
        {
            AddMember = 1,
            EditMember = 2,
            ActivateMember = 3,
            DeactivateMember = 4
        }
    }
}
