using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerOnboarding.Entities {
    public class CustomerProfilingTbl {
        public string CustomerName { get; set; } = string.Empty;
        public string CustomerNumber { get; set; }
        public int RiskScore { get; set; }
        public string RiskLevel { get; set; } = string.Empty;
    }
}
