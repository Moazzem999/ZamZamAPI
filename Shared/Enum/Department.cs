using System.ComponentModel;

namespace ZamZamAPI.Shared.Enum
{
    public enum Department
    {
        [Description("Marketing & Sales")]
        MarketingAndSales = 1,
        [Description("Production")]
        Production = 2,
        [Description("Quality Assurance")]
        QualityAssurance = 3,
        [Description("Human Resources")]
        HumanResources = 4,
        [Description("Accounts & Finance")]
        AccountsAndFinance = 5,
        [Description("IT & Software")]
        ITAndSoftware = 6
    }
}

