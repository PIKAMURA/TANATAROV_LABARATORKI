using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LABA1._1_TANATARROV
{
    class SIN : FUNCTION
    {
        public SIN(double k) : base(k)
        {

        }
        public override double Vichislit(double x)
        {
            return Math.Sin(Math.PI / 180 * x * k);
        }
        public override FUNCTION GetProizv()
        {
            return new COS(k);
        }

    }
}
