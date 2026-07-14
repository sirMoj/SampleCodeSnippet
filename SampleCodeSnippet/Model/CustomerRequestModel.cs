using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CustomerOnboarding.Model {
    public class CustomerRequestModel {
        public string CustomerNumber { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
    }
}
