using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Application.Common.Exceptions
{
    /// <summary>
    /// la methode base donc nous aide a passer et alimenter les parametre de la classe mere
    /// </summary>
    public class NotFoundException :Exception
    {
        public NotFoundException(string name, object key):base ($"{name} with key {key} was not found"){ }
    }
}
