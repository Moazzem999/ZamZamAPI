using System.ComponentModel;

namespace ZamZamAPI.Shared.Enum
{
    public enum EmploymentType
    {
        [Description("Full-Time")]
        FullTime = 1,
        [Description("Part-Time")]
        PartTime = 2,
        [Description("Contractual")]
        Contractual = 3,
        [Description("Internship")]
        Internship = 4,
        [Description("Temporary")]
        Temporary = 5
    }
}
