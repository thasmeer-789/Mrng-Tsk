using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mrng_Tsk
{
    internal class List
    {
        public void ShowList()
        {
            List<Student> students = new List<Student>();

            Student s1 = new Student()
            {
                id = 1,
                name = "sami"
            };


            Student s2 = new Student()
            {
                id = 2,
                name = "gangeeeee"
            };

            students.Add(s1);
            students.Add(s2);
            students.Remove(s1);

            foreach (Student details in students)
            {
                if (details.id == 2)
                {
                    details.name = "gangoooo";
                }
                Console.WriteLine(details.id);
                Console.WriteLine(details.name);
            }
        }
    }
}
