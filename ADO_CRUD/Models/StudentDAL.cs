using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
namespace ADO_CRUD.Models
{
    public class StudentDAL
    {
        private readonly string cs;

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
                while (dr.Read())
                {
                    students.Add(new Student()
                    {
                        Id = (int)dr["Id"],
                        Name = dr["Name"].ToString(),
                        Course = dr["Course"].ToString()
                    });
                }
                return students;
            }
        }
            
        public Student GetStudent(int id)
        {
            using(SqlConnection con = new SqlConnection(cs))
            {
               
                SqlCommand cmd = new SqlCommand("Select Id, Name, Course from students where Id = @Id", con);
                cmd.Parameters.AddWithValue("@Id", id);
                con.Open();
                {
                    SqlDataReader dr = cmd.ExecuteReader();
                    if(dr.Read())
                    {
                        return new Student()
                        {
                            Id = Convert.ToInt32(dr["Id"]),
                            Name = dr["Name"].ToString(),
                            Course = dr["Course"].ToString()
                        };
                    }
                }

                return null;
            }
        }
                    
        public void AddStudent(Student std)
        {
            using(SqlConnection con = new SqlConnection(cs))
            {
                string query = "Insert into students(Name, Course) values(@Name, @Course)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Name",std.Name);
                cmd.Parameters.AddWithValue("@Course", std.Course);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateStudent(Student std)
        {
            using(SqlConnection con = new SqlConnection(cs))
            {
                string query = "update students set Name = @Name, Course = @Course where Id = @Id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Id", std.Id);
                cmd.Parameters.AddWithValue("@Name", std.Name);
                cmd.Parameters.AddWithValue("@Course", std.Course);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteStudent(int id)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = "delete from students where Id = @Id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Id", id);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
                    



                    

           
                        
                   
            



                
                        

                   

                    

                


                
                