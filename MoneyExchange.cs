using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//FName: Huynh Tu Anh
//LName: Chau
//Date: 25th July 2023
//Description: This class supports Money_Exchange form. It contains 6 private fields equivalent to 6 different currencies, and methods to convert from one to another.
namespace Project
{
    internal class MoneyExchange
    {

        
        public MoneyExchange() { }
       
        public static double CAD, USD, EUR, GBP, VND, PESO;
        public static void fromCAD(double value)
        {
            CAD = value;
            USD = value * 0.76;
            EUR = value * 0.69;
            GBP = value * 0.59;
            VND = value * 17923.17;
            PESO = value * 41.32;
        }
        public static void fromUSD(double value)
        {
            CAD = value * 1.32;
            USD = value;
            EUR = value * 0.91;
            GBP = value * 0.78;
            VND = value * 23655;
            PESO = value * 54.53;
        }
        public static void fromEUR(double value)
        {
            CAD = value * 1.46;
            USD = value * 1.10;
            EUR = value;
            GBP = value * 0.86;
            VND = value * 26112.75;
            PESO = value * 60.28;
        }
        public static void fromGBP(double value)
        {
            CAD = value * 1.69;
            USD = value * 1.28;
            EUR = value * 1.16;
            GBP = value;
            VND = value * 30361;
            PESO = value * 69.97;
        }
        public static void fromVND(double value)
        {
            CAD = value * 0.00006;
            USD = value * 0.000042;
            EUR = value * 0.000038;
            GBP = value * 0.000033;
            VND = value;
            PESO = value * 0.0023;
        }

    }
    
}
