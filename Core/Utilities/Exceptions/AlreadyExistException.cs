using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Utilities.Exceptions
{
    public class AlreadyExistException:Exception
    {
        public AlreadyExistException(string message):base(message)
        {

        }
        public AlreadyExistException():base("Already Exist")
        {

        }
    }
}
