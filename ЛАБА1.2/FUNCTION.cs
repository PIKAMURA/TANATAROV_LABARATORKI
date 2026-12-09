using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LABA1._1_TANATARROV
{
    internal class FUNCTION : IFUNCTION
    {
        protected double k = 0;
        public FUNCTION(double k)
        {
            this.k = k;
        }

        public virtual double Vichislit(double x)
        {
            return k * x;
        }
        public virtual FUNCTION GetProizv()
        {
            return this;
        }
    }
}
