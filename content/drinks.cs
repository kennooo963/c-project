using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;

namespace content
{
    public class Selection
    {
        public static string Drinks(int choice)
        {
         if (choice == 1)
         {
         return "latte selected";
         }
         else if (choice == 2)
         {
         return "espresso selected";
         }
         else if (choice == 3)
            {
         return "americano selected";       
            }
         else
            {
                return"invalid";
            }
        }
    }
}