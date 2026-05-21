using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace thiskeyword
{
    class student
    {
        int sid;
        string sname;
        public  student(int sid, string sname)
        {
            this.sid = sid;
            this.sname = sname;
        }
        public void display()
        {
            Console.WriteLine("student id is " + sid);
            Console.WriteLine("student name is " + sname);
        }
    }
        internal class student
    {
        static void Main(string[] args)
        {
            student obj = new student(101,"rama");
            obj.display();
        }
    }
}
