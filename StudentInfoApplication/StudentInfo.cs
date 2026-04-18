using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentInfoApplication
{
    internal class StudentInfo
    {
        private string studentID;
        private string firstName;
        private string lastName;

        public StudentInfo()
        {
            studentID = "";
            firstName = "";
            lastName = "";
        }

        
        public StudentInfo(string id, string fname, string lname)
        {
            this.studentID = id;
            this.firstName = fname;
            this.lastName = lname;
        }
        public string StudentID
        {
            get { return studentID; }
            set { studentID = value; }
        }

        public string FirstName
        {
            get { return firstName; }
            set { firstName = value; }
        }

        public string LastName
        {
            get { return lastName; }
            set { lastName = value; }
        }
    }
}
