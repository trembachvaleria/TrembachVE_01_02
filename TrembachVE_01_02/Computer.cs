using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrembachVE_01_02
{
    public class Computer
    {
        private string name;
        private double clock;
        private double ram;

        public Computer(string name, double clock, double ram)
        {
            this.name = name;
            this.clock = clock;
            this.ram = ram;
        }

        //расчет Q
        public virtual double Q()
        {
            return 0.5 * clock + ram;
        }

        //вывод информации
        public virtual string GetInfo()
        {
            return $"Процессор: {name}; частота: {clock:0.##} МГц; ОЗУ: {ram:0.##} Мб; Q = {Q():F2}";
        }
    }
}
