using System.ComponentModel;

namespace WC.Shared.Enums
{
    public enum Roles
    {
        [Description("Engagement Partner (EP)")]
        EngagementPartner = 1,

        [Description("Engagement Leader (EL)")]
        EngagementLeader = 2,

        [Description("Engagement Team (ET)")]
        EngagementTeam = 3,

        [Description("Engagement Quality Reviewer (EQR)")]
        EngagementQualityReviewer = 4,

        [Description("Risk and Quality Pillar Leader (R&Q)")]
        RiskAndQualityPillarLeader = 5,

        [Description("Quality & Risk Management Group Leader (QRMG)")]
        QualityRiskManagementGroupLeader = 6,

        [Description("Administrator")]
        Administrator = 7
    }
}


