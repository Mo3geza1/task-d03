namespace task_d03
{

class instructor
    {
    public int instructorid { get; set; }
    public string instructorname { get; set; }
    public string Specialization { get; set; }
        instructor(int id,string name,string spech)
        {
        this.instructorid = id;
        this.instructorname = name;
        this.Specialization = spech;
        }
    public string printdetails()
        {
            return $"his id is {instructorid}\n his name is {instructorname}\n his specialization is {Specialization}";
        }
    }



   class courses
    {
    public int course_id {  get; set; }
    public string title {  get; set; }
    public instructor instructor { get; set; }
        public courses(int i,string t, instructor ins)
        {
            this.course_id = i;
            this.title = t;
            instructor=ins;
        }
    public string printdetails()
        {
            return $"course_id is {course_id}\n title is {title}\n instructor is {instructor}";
        }
    }


    class student
    {
        public int id { get; set; }
        public string name { get; set; }
        public int age { get; set; }
        List<courses> course = new List<courses>();
        public void addcourse(int i, string t, instructor ins)
        {
            course.Add(new courses(i, t, ins));
        }

        public bool enrool(courses coursse)   //bounnnns
        {
            for (int i = 0; i < course.Count; i++)
            {

                if (course[i] == coursse)
                    return true;
            }
            return false;
        }
        public bool Enroll(courses c)
        {
            for (int i = 0; i < course.Count; i++)
            {
                if (course[i] == c)
                    return false;
            }
            course.Add(c);
            return true;
        }
        public string printdetails()
        {

            return $"his name is {name}\n his id is {id}\n his age is {age}\n his courses is{course}";
        }

        class studentmanager
        {
            List<student> students = new List<student>();
            List<courses> course = new List<courses>();
            List<instructor> instructors = new List<instructor>();
            public bool addstudent(student std)
            {
                students.Add(std);
                return true;
            }
            public bool addcourse(courses cou)
            {
                course.Add(cou);
                return true;
            }
            public bool addinstructor(instructor ins)
            {
                instructors.Add(ins);
                return true;
            }
            public student FindStudent(int studentId)
            {
                for (int i = 0; i < students.Count; i++)
                {
                    if (students[i].id == studentId)
                        return students[i];
                }
                return null;
            }
            public courses findcourse(int courseid)
            {
                for (int i = 0; i < course.Count; i++)
                {
                    if (course[i].course_id == courseid)
                    {
                        return course[i];
                    }
                }
                return null;
            }
            public instructor findinstructor(int instructorid)
            {
                for (int i = 0; i < instructors.Count; i++)
                {
                    if (instructors[i].instructorid == instructorid)
                    {
                        return instructors[i];
                    }
                }
                return null;
            }
            public bool EnrollStudentInCourse(int studentId, int courseId)
            {
                student s = FindStudent(studentId);
                courses c = findcourse(courseId);

                if (s == null || c == null)
                    return false;

                return s.Enroll(c);
            }
            internal class Program
            {
                static void Main(string[] args)
                {
                    

                }


            }
        }
    }
}
