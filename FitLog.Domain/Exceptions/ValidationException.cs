using System;
using System.Collections.Generic;
using System.Text;

namespace FitLog.Domain.Exceptions
{
    public class ValidationException : Exception
    {
        public IDictionary<string, string[]> Errors { get; }
        public ValidationException() :base("Bir veya daha fazla doğrulama hatası oluştu."){ 
            Errors = new Dictionary<string, string[]>();
            
        }
        public ValidationException(IDictionary<string, string[]> errors) : this()
        {
            Errors = errors;
        }
        public ValidationException(string message) : base(message) {
        
            Errors = new Dictionary<string, string[]>();
        }
    }
}
