using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Common;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Web;
using System.Web.UI;
using System.Xml.Linq;

namespace RandomCourseFBook.Models
{
    public class DefaultDataService
    {
        private static String ConnectionString;
        public static List<MarkRange> markRanges = null;
      

        public DefaultDataService() {
            ConnectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

            markRanges = new List<MarkRange>();
            markRanges.Add(new MarkRange { Symbol = "F", MinOfRange = 0, MaxOfRange = 59 });
            markRanges.Add(new MarkRange { Symbol = "D", MinOfRange = 60, MaxOfRange = 64 });
            markRanges.Add(new MarkRange { Symbol = "D+", MinOfRange = 65, MaxOfRange = 69 });
            markRanges.Add(new MarkRange { Symbol = "C", MinOfRange = 70, MaxOfRange = 74 });
            markRanges.Add(new MarkRange { Symbol = "C+", MinOfRange = 75, MaxOfRange = 79 });
            markRanges.Add(new MarkRange { Symbol = "B", MinOfRange = 80, MaxOfRange = 84 });
            markRanges.Add(new MarkRange { Symbol = "B+", MinOfRange = 85, MaxOfRange = 89 });
            markRanges.Add(new MarkRange { Symbol = "A", MinOfRange = 90, MaxOfRange = 94 });
            markRanges.Add(new MarkRange { Symbol = "A+", MinOfRange = 95, MaxOfRange = 100 });
        }


    




        public List<Student> getAllStudentsByMarkRange(int min, int max)
        {
            List<Student> students = new List<Student>();
            //TODO: get all students whose grade falls between min and max (inclusive)
            try
            {
               using (SqlConnection myconnection = new SqlConnection(ConnectionString))
                     {
                       myconnection.Open();
                       string query = "SELECT * FROM Students WHERE Grade BETWEEN @Min AND @Max";
                       using (SqlCommand GradeSearch = new SqlCommand(query, myconnection))
                        {
                         GradeSearch.Parameters.AddWithValue("@Min", min);
                         GradeSearch.Parameters.AddWithValue("@Max", max);
 
                       using (SqlDataReader reader = GradeSearch.ExecuteReader())
                             {
                             while (reader.Read())
                              {
                                students.Add(new Student
                                 {
                                  ID = reader.GetInt32(0),
                                  FirstName = reader.GetString(1),
                                  Surname = reader.GetString(2),
                                  Sex = reader.GetString(3),
                                  Grade = reader.GetInt32(4)
                                  });
                    }
                  }
                }
              }
             
            }
            catch (Exception err)
            {
                
                throw new Exception("Error retrieving students by mark range", err);
            }
            return students;
        }


        public List<Student> getAllStudentsBySexAndMarkRange(String sex, int min, int max)
        {
            List<Student> students = new List<Student>();
            //TODO: get all students whose grade falls between min and max (inclusive) and whose recorded sex matches the method's first argument

            try
            {
                using (SqlConnection myconnection = new SqlConnection(ConnectionString))
                {
                    myconnection.Open();
                    string query = "SELECT * FROM Students WHERE Grade BETWEEN @Min AND @Max  and Sex = @Sex ";
                    using (SqlCommand GradeSearch = new SqlCommand(query, myconnection))
                    {
                        GradeSearch.Parameters.AddWithValue("@Min", min);
                        GradeSearch.Parameters.AddWithValue("@Max", max);
                        GradeSearch.Parameters.AddWithValue("@Sex", sex);

                        using (SqlDataReader reader = GradeSearch.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                students.Add(new Student
                                {
                                    ID = reader.GetInt32(0),
                                    FirstName = reader.GetString(1),
                                    Surname = reader.GetString(2),
                                    Sex = reader.GetString(3),
                                    Grade = reader.GetInt32(4)
                                });
                            }
                        }
                    }
                }

            }
            catch (Exception err)
            {

                throw new Exception("Error retrieving students by mark range and sex", err);
            }
            return students;

          
        }

        public List<Image> getAllImages() {
            List<Image> images = new List<Image>();
            //TODO: Retrieve all the information associated with the images

            try
            {
                using (var myconnection = new SqlConnection(ConnectionString))
                using (var ImgCommand = new SqlCommand(
                    @"SELECT StudentID, B64Image  FROM Images ;", myconnection))
                {
                    myconnection.Open();
                    using (var r = ImgCommand.ExecuteReader())
                    {
                        int rawImg = r.GetOrdinal("B64Image");
                        int stdId = r.GetOrdinal("StudentID");
                        

                        while (r.Read())
                        {
                            string base64 = null;

                            if (!r.IsDBNull(rawImg))
                            {
                                var fieldType = r.GetFieldType(rawImg);

                                if (fieldType == typeof(string))
                                {
                                    base64 = r.GetString(rawImg);
                                }
                                else
                                {
                                    var bytes = r.GetSqlBytes(rawImg).Value;
                                    base64 = Convert.ToBase64String(bytes);
                                }
                            }

                            images.Add(new Image
                            {
                                StudentID = r.GetInt32(stdId),
                                ImageRaw = base64
                            });
                        }
                    }
                }
            }
            catch (Exception err)
            {
                throw new Exception("Error trying to retrieve images", err);
            }


            return images;
        }
    }
}