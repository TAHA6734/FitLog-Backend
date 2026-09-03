using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace FitLog.Domain.Exceptions
{
    public class UnauthorizedActionException : Exception
    {
        public UnauthorizedActionException(string message = "Bu işlem için yetkiniz yok."):base(message) { }
    }
}
