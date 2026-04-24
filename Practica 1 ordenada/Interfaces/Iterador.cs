using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practica_1_ordenada.Interfaces
{
    public interface Iterador
    {
        bool fin();
        void siguiente();
        object actual();
    }
}
