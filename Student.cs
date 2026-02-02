using System;
using System.Collections.Generic;
using System.Text;

namespace StudentRollCall
{
    internal class Student
    {
        private int rollNum;

        public int RollNum
        {
            get { return rollNum; }

            set { rollNum = value; }
        }

        public string Name{ get; set; }

        public int Physics { get; set; }
        public int Chemistry { get; set; }

        public int ComputerApplicaion { get; set; }



        public string Division { get; set; }






    }


}


