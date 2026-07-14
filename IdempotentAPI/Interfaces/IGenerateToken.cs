using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SampleCodeSnippet.IdempotentAPI.Interfaces {
    public interface IGenerateToken {
        string Generatetoken(string user);
    }
}
