using System;
using System.Collections.Generic;
using System.Text;

namespace CleanTeeth.Application.Exceptions
{
    public class MediatorException(string message) : Exception(message)
    {
    }
}
