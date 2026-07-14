using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SampleCodeSnippet.RDX_Cardvalidation.Model {
    public class CustomerResponse {
        public Result Result { get; set; } = new();
        public Customer Customer { get; set; } = new();
    }

}
