using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LABA1._1_TANATARROV
{
    class TAN : FUNCTION
    {
        public TAN(double k) : base(k)
        {

        }
        public override double Vichislit(double x)
        {
            return Math.Tan(Math.PI / 180 * x * k);
        }
        public override FUNCTION GetProizv()
        {
            return new TANproiz(k);
        }
    }
}
