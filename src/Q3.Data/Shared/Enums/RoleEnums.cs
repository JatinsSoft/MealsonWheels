using System.ComponentModel;

namespace WC.Data.Shared.Enums
{
    public enum Roles
    {
        [Category("EP")]
        [Description("Engagement Partner (EP)")]
        EngagementPartner = 1,

        [Category("EL")]
        [Description("Engagement Leader (EL)")]
        EngagementLeader = 2,

        [Category("ET")]
        [Description("Engagement Team (ET)")]
        EngagementTeam = 3,

        [Category("EQR")]
        [Description("Engagement Quality Reviewer (EQR)")]
        EngagementQualityReviewer = 4,

        [Category("R&Q")]
        [Description("Risk and Quality Pillar Leader (R&Q)")]
        RiskAndQualityPillarLeader = 5,

        [Category("QRMG")]
        [Description("Quality & Risk Management Group Leader (QRMG)")]
        QualityRiskManagementGroupLeader = 6,

        [Category("Admin")]
        [Description("Administrator")]
        Administrator = 7
    }
}


