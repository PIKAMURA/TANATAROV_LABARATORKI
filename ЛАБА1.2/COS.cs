using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LABA1._1_TANATARROV
{
    class COS : FUNCTION
    {
        public COS(double k) : base(k)
        {

        }
        public override double Vichislit(double x)
        {
            return Math.Cos(Math.PI / 180 * x * k);
        }
        public override FUNCTION GetProizv()
        {
            return new SIN(k);
        }
    }
}
