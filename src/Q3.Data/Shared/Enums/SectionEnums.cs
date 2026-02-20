using System.ComponentModel;

namespace WC.Data.Shared.Enums
{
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

        [Description("Supplement")]
        Supplement,
    }

    public enum PreEngagementSubsectionEnums
    {
        [Description("RCC")]
        RCC = 1,

        [Description("Client acceptance form")]
        ClientAcceptanceForm = 2,

        [Description("Engagement acceptance form")]
        EngagementAcceptanceForm = 3,

        [Description("Engagement letter/contracts")]
        EngagementLetterContracts = 4,

        [Description("Any other document(s)")]
        AnyOtherDocuments = 5
    }
}
