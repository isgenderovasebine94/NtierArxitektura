using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Utilities.Result.Abstract
{
    public interface IDataResult<T>
    {
        public T Data { get; }
        public bool Success { get; set; }
        public string Message { get; set; }
    }
}
