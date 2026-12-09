using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LABA1_TANATAROV
{
    public class TIME
    {
        private int hours=0;
        public int Hours
        {
            get
            {
                return hours;
            }
            set
            {
                if (value > 23 || value < 0)
                {
                    throw new Exception("НЕ КОРРЕКТНОЕ ЗНАЧЕНИЕ ЧАСА");
                }
                hours = value;
            }
        }
        private int minutes=0;
        public int Minutes
        {
            get
            {
                return minutes;
            }
            set
            {
                if (value > 59 || value < 0)
                {
                    throw new Exception("НЕ КОРРЕКТНОЕ ЗНАЧЕНИЕ МИНУТ");
                }
                minutes = value;
            }

        }
        private int seconds=0;
        public int Seconds
        {
            get
            {
                return seconds;
            }
            set
            {
                if (value > 59 || value < 0)
                {
                    throw new Exception("НЕ КОРРЕКТНОЕ ЗНАЧЕНИЕ СЕКУНД");
                }
                seconds = value;
            }
        }
        public TIME (int h, int m, int s)
        {
            Hours = h;
            Minutes = m;
            Seconds = s;
        }
        public int VsegoSekund()
        {
            return Hours * 3600 + Minutes * 60 + Seconds;
        }
        public void Plus5seconds()
        {
            seconds = seconds + 5;
            if (seconds >= 60)
            {
                minutes += seconds / 60;
                seconds = seconds % 60;
                if (minutes >= 60)
                {
                    hours += minutes / 60;
                    minutes = minutes % 60;
                    if (hours >= 24)
                    {
                        hours = hours % 24;
                    }
                }
            }
            
        }

    }
}
