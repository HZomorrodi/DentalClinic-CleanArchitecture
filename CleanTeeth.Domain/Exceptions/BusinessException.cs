using System;
using System.Collections.Generic;
using System.Text;

namespace CleanTeeth.Application.Exceptions
{
    public class BusinessException(string message) : Exception(message)
    {
    }
}
