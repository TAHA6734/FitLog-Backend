using System;
using System.Collections.Generic;
using System.Text;

namespace FitLog.Domain.Exceptions
{
    public class DuplicateFollowException : Exception
    {
        public DuplicateFollowException() : base("Bu kullanıcıyı zaten tekip ediyorsunuz."){ }
    }
}
