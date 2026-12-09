using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LABA1._1_TANATARROV
{
    class TANproiz : FUNCTION
    {
        public TANproiz(double k) : base(k)
        {

        }
        public override double Vichislit(double x)
        {
            return 1 / (Math.Cos(x * k) * Math.Cos(x * k));
        }
    }
}
