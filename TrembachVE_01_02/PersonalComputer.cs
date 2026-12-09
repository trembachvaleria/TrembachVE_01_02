using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace TrembachVE_01_02
{
    public class PersonalComputer : Computer
    {
        private double p;

        //проверка на положительный винчестер
        public PersonalComputer(string name, double clock, double ram, double p) : base(name, clock, ram)
        {
            if (p <= 0)
            {
                throw new ArgumentException("Объём винчестера должен быть больше 0!");
            }
            this.p = p;
        }

        //расчет p
        public override double Q()
        {
            if (p > 1500)
            {
                return base.Q() - 0.5 * p;
            }
            return base.Q() + 0.8 * p;
        }

        //вывод информации
        public override string GetInfo()
        {
            return base.GetInfo() + $"; винчестер: {p:0.##} Гб; Qp = {Q():F2}";
        }
    }
}
