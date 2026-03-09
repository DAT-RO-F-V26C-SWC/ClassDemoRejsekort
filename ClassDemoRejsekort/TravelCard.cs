using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;

namespace ClassDemoRejsekort
{
    public class TravelCard
    {
        // instans felter - altid private + variabelnavn understreg+lille bogstav
        private string _name;
        private double _balance;

        // konstruktører - sort set altid public (1 sem = public)
        public TravelCard()
        {
            _name = "";
            _balance = -1;
        }

        public TravelCard(string name, double balance)
        {
            _name = name;
            _balance = balance;
        }

        // properties - altid public + variablenavn stort bogstav
        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }
        public double Balance
        {
            get { return _balance; }
            set { _balance = value; }
        }


        /*
         * Nu kommer metoderne - stort set altid public - metodenavn stort bogstav
         */
        public void InsertMoney(double money)
        {
            _balance = _balance + money;
        }

        public void StartTravel()
        {
            _balance = _balance - 40;
        }

        public double EndTravel(double priceForTravel)
        {
            _balance = _balance - priceForTravel + 40;
            return _balance;
        }

    }
}
