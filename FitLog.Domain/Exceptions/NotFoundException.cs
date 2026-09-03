using System;
using System.Collections.Generic;
using System.Text;

namespace FitLog.Domain.Exceptions
{
    public class NotFoundException : Exception
    {
        public NotFoundException(string message)  : base(message) {}
        public NotFoundException(string entityName,string key)
            : base($"{entityName} bulunamadı.(Id:{key}") { }
    }
}
