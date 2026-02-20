namespace WC.Shared.Config
{
    public class ConfigurationOptions
    {
        public ConnectionStrings ConnectionStrings { get; set; } = new ConnectionStrings();
        public Integrations Integrations { get; set; } = new Integrations();
        public ToggleSettings ToggleSettings { get; set; } = new ToggleSettings();
        public DataProtections DataProtections { get; set; } = new DataProtections();
        public CorsAllowedOrigins CorsAllowedOrigins { get; set; } = new CorsAllowedOrigins();
        public AuditLogs AuditLogs { get; set; } = new AuditLogs();
        public TenantDetails TenantDetails { get; set; } = new TenantDetails();
        public DomainConfigurations DomainConfigurations { get; set; } = new DomainConfigurations();
        public ERP ERP { get; set; } = new ERP();
        public Security Security { get; set; } = new Security();
    }
    public class ConnectionStrings
    {  
        public string DatabaseConnection { get; set; } = string.Empty;
        public int CommandTimeout { get; set; }
    }
    public class CorsAllowedOrigins
    {
        public string AllowedDomains { get; set; } = string.Empty;
        public string AllowedHeaders { get; set; } = string.Empty;
    }
    public class ToggleSettings
    {
        public bool DisplayStackTrace { get; set; } = false;
        public bool RequestLogEnabled { get; set; } = false;
        public bool DomainValidationEnabled { get; set; } = false;
        public bool AuthCheckEnabled { get; set; } = false;
        public bool CookieEnabled { get; set; } = false;
    }
    public class Integrations
    {
        public int DocumentSections { get; set; }
        public string ApplicationUrl { get; set; } = string.Empty;
    }
    public class DataProtections
    {
        public string Purpose { get; set; } = string.Empty;     
    }
    public class AuditLogs
    {
        public bool AuditLogEnable { get; set; } =false;
    }

    public class DomainConfigurations
    {
        public string AllowedDomains { get; set; } = string.Empty;
        public string CookieDomain { get; set; } = string.Empty;
        public string DomainApiKey { get; set; } = string.Empty;
        public string LambdaApiKey { get; set; } = string.Empty;
        public uint ExpiryTimeBufferInMinutes { get; set; } = 0;
    }
    public class TenantDetails
    {
        public string TenantId { get; set; } = string.Empty;
        public string SiteUrl { get; set; } = string.Empty;
        public ObeFlow ObeFlow { get; set; } = new ObeFlow();
        public AppOnlyFlow AppOnlyFlow { get; set; } = new AppOnlyFlow();
        public FolderDetails FolderDetails { get; set; } = new FolderDetails();

    }

    public class ObeFlow: AppRegistrationConfig
    {
    }
    public class AppOnlyFlow: AppRegistrationConfig
    {
        public string FromEmail { get; set; } = string.Empty;
        public string GraphScope { get; set; } = string.Empty;
        public string FrontEndUrl { get; set; } = string.Empty;
        public string SystemUser { get; set; } = string.Empty;
        public string SkippedJobsEmailList { get; set; } = string.Empty;
        public int EmailExpiryInHours { get; set; }
        public string DmsBusinessEmailList { get; set; } = string.Empty;
    }
    public class AppRegistrationConfig
    {
        public string AppClientId { get; set; } = string.Empty;
        public string X509CertificatePath { get; set; } = string.Empty;
        public string X509CertificatePassword { get; set; } = string.Empty;
        public string Scope { get; set; } = string.Empty;
        public string Thumbprint { get; set; } = string.Empty;
        public string GraphUrl { get; set; } = string.Empty;
    }

    public class FolderDetails
    { 
        public string DocumentLibraryPath { get; set; } = string.Empty;
        public string RealtivePath { get; set; } = string.Empty;
        public string EmailTemplatesPath { get; set; } = string.Empty;

    }

    public class ERP
    {
        public string UatClientUrl { get; set; } = string.Empty;
        public string ApiKey { get; set; } = string.Empty;
        public int Tdays { get; set; }
        public int TdaysForAccessChange { get; set; }
        public int ArchiveHours { get; set; }
        public int ActionDmsDays { get; set; }
    }
    public class Security
    { 
        public string ApiKey { get; set; } = string.Empty;
        public string HmacKey { get; set; } = string.Empty;
        public string EncryptionKey { get; set; } = string.Empty;
    }
}
