using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
namespace ADO_CRUD.Models
{
    public class StudentDAL
    {
        string cs;

        public StudentDAL()
        {
            cs = ConfigurationManager.ConnectionStrings["ConStr"].ConnectionString;
        }

        public List<Student> GetAll()
        {
            List<Student> students = new List<Student>();

            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("select Id, Name, Course from students", con);
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while(dr.Read())
                {
                    Student student = new Student()
                    {
                        Id = (int)dr["Id"],
                        Name = (string)dr["Name"],
                        Course = dr["Course"].ToString()
                    };

                    students.Add(student);
                }

                return students;
            }
        }
    }
}
                
                