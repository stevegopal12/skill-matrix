using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SkillMapping.Shared.Utilities
{
    public static class BreadcrumbData
    {

        /// <summary>
        /// When we have new Page add mappings in this file follow format
        ///   { uri Contains this string, new List<string> { "Link 1", "Link 2" } },
        /// </summary>
        public static readonly Dictionary<string, List<string>> Mappings = new()
    {
        { "User/ProfileSetting", new List<string> { "My Profile", "Profile Settings" } },
        { "vessels", new List<string> { "Vessel Information" } },
        // Cii
        { "cii/overview", new List<string> { "CII Dashboard", "Overview" } },
        { "cii/spectrum", new List<string> { "CII Dashboard", "CII Spectrum" } },
        { "cii/vessel-analysis", new List<string> { "CII Dashboard", "Vessel Analysis" } },
        { "cii/technical-factors", new List<string> { "CII Dashboard", "Technical / Operational Factors" } },
        //eumrv
        { "mrv/feet-overview", new List<string> { "EU-MRV", "Fleet Overview" } },
        { "mrv/vessel-view", new List<string> { "EU-MRV", "Vessel View" } },
        { "mrv/report", new List<string> { "EU-MRV", "Report" } },
        { "mrv/efficiency", new List<string> { "EU-MRV", "Efficiency" } },

        
        { "Voyage", new List<string> { "Voyage Report" } },

        { "global-libraries/event-type", new List<string> { "Libraries", "Event Type" } },
        { "global-libraries/port-type", new List<string> { "Libraries", "Ports" } },
        { "global-libraries/vessel-type", new List<string> { "Libraries", "Vessel Type" } },
        { "global-libraries/fuel-type", new List<string> { "Libraries", "Fuel Type" } },
        { "eu-mrv/overview", new List<string> { "EU-MRV", "Overview" } },

        { "/User/Management", new List<string> { "User Data", "User Management" } },
        { "/User/Tenant", new List<string> { "User Data", "Tenant Management" } }
 
    };
    }
}
