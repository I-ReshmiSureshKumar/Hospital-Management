using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalManagement.Context
{
    public class ResultModel<T>
    {
        public bool Success { get; init; }
        public T? Data { get; init; }
        public bool? IsException { get; init; }
        public List<string> Messages { get; init; } = new List<string>();
    }
}
