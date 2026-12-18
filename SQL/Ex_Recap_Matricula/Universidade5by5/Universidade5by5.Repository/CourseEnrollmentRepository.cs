using Microsoft.Data.SqlClient;
using Universidade5by5.Data;
using Universidade5by5.Models;

namespace Universidade5by5.Repository
{
    public class CourseEnrollmentRepository
    {
        public SqlConnection Connection { get; set; }

        public CourseEnrollmentRepository()
        {
            Connection = new ConnectionDB().CreateConnection();
        }

        public bool InsertCourseEnrollment(CourseEnrollment courseEnrollment)
        {
            try
            {
                Connection.Open();
                string query = "EXEC SP_CadastrarDisciplinaMatricula @FK_Discipline, @pFK_Registration";
                SqlCommand command = new SqlCommand(query, Connection);

                command.Parameters.AddWithValue("@FK_Discipline", courseEnrollment.FK_Discipline);
                command.Parameters.AddWithValue("@pFK_Registration", courseEnrollment.FK_Registration);

                int rowsAffected = command.ExecuteNonQuery();


                return true;
            }
            catch (SqlException ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
            finally
            {
                Connection.Close();
            }
        }

        public List<CourseEnrollment> GetAllCourseEnrollments()
        {
            List<CourseEnrollment> courseEnrollments = new List<CourseEnrollment>();
            try
            {
                Connection.Open();
                string query = "SELECT * FROM DisciplinaMatricula";
                SqlCommand command = new SqlCommand(query, Connection);
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    
                    int id = Convert.ToInt32(reader["ID"]);
                    int absences = Convert.ToInt32(reader["FALTAS"]);
                    float? Score1 = reader["NOTA1"] == DBNull.Value? null : Convert.ToSingle(reader["NOTA1"]);
                    float? Score2 = reader["NOTA2"] == DBNull.Value? null : Convert.ToSingle(reader["NOTA2"]);
                    float? Sub = reader["SUB"] == DBNull.Value? null : Convert.ToSingle(reader["SUB"]);
                    float? Final_average = reader["MEDIA_FINAL"] == DBNull.Value? null : Convert.ToSingle(reader["MEDIA_FINAL"]);
                    string? Situation = reader["SITUACAO"] == DBNull.Value? null : reader["SITUACAO"].ToString();
                    string FK_Discipline = reader["FK_DISCIPLINA"].ToString();
                    int FK_Registration = Convert.ToInt32(reader["FK_MATRICULA"]);
                    string? Situation_Registration = reader["SITUACAO_REGISTRO"].ToString();
                    CourseEnrollment courseEnrollment = new CourseEnrollment(absences, Score1, Score2, Sub, Final_average, FK_Discipline, FK_Registration, Situation, Situation_Registration, id);
                    courseEnrollments.Add(courseEnrollment);
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                Connection.Close();
            }
            return courseEnrollments;
        }

        public CourseEnrollment GetCourseEnrollmentsByDisciplineAndRegistration(string fk_discipline, int fk_registration)
        {
            CourseEnrollment courseEnrollment = null;

            try
            {
                Connection.Open();

                string query = "SELECT * FROM DisciplinaMatricula WHERE FK_Disciplina = @FK_Discipline AND FK_Matricula = @FK_Registration";
                SqlCommand command = new SqlCommand(query, Connection);
                command.Parameters.AddWithValue("@FK_Discipline", fk_discipline);
                command.Parameters.AddWithValue("@FK_Registration", fk_registration);

                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    int id = Convert.ToInt32(reader["ID"]);
                    int absences = Convert.ToInt32(reader["FALTAS"]);
                    float? Score1 = reader["NOTA1"] == DBNull.Value ? null : Convert.ToSingle(reader["NOTA1"]);
                    float? Score2 = reader["NOTA2"] == DBNull.Value ? null : Convert.ToSingle(reader["NOTA2"]);
                    float? Sub = reader["SUB"] == DBNull.Value ? null : Convert.ToSingle(reader["SUB"]);
                    float? Final_average = reader["MEDIA_FINAL"] == DBNull.Value ? null : Convert.ToSingle(reader["MEDIA_FINAL"]);
                    string? Situation = reader["SITUACAO"] == DBNull.Value ? null : reader["SITUACAO"].ToString();
                    string FK_Discipline = reader["FK_DISCIPLINA"].ToString();
                    int FK_Registration = Convert.ToInt32(reader["FK_MATRICULA"]);
                    string? Situation_Registration = reader["SITUACAO_REGISTRO"].ToString();
                    courseEnrollment = new CourseEnrollment(absences, Score1, Score2, Sub, Final_average, FK_Discipline, FK_Registration, Situation, Situation_Registration, id);
                    
                }

            }
            catch (SqlException ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                Connection.Close();
            }
            return courseEnrollment;
        }

        public int DeleteCourseEnrollmentByDisciplineAndRegistration(string fk_discipline, int fk_registration)
        {
            int rowsAffected = 0;

            try
            {
                Connection.Open();

                string query = "DELETE FROM DisciplinaMatricula WHERE FK_Disciplina = @FK_Discipline AND FK_Matricula = @FK_Registration";
                SqlCommand command = new SqlCommand(query, Connection);
                command.Parameters.AddWithValue("@FK_Discipline", fk_discipline);
                command.Parameters.AddWithValue("@FK_Registration", fk_registration);

                rowsAffected = command.ExecuteNonQuery();

            }
            catch (SqlException ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                Connection.Close();
            }
            return rowsAffected;
        }

        public int UpdateCourseEnrollmentByDisciplineAndRegistration(int newAbsences, float newScore1, float newScore2, float newSub, float newFinal_average, string fk_discipline, int fk_registration)
        {
            int rowsAffected = 0;

            try
            {
                Connection.Open();

                string query = "UPDATE DisciplinaMatricula SET FALTAS = @newFaltas, NOTA1 = @newScore1, NOTA2 = @newScore2, SUB = @newSub, MEDIA_FINAL = @newFinal_Average, FK_Disciplina = @FK_Discipline, FK_Matricula = @FK_Registration WHERE FK_Disciplina = @FK_Discipline AND FK_Matricula = @FK_Registration";
                SqlCommand command = new SqlCommand(query, Connection);
                command.Parameters.AddWithValue("@newFaltas", newAbsences);
                command.Parameters.AddWithValue("@newScore1", newScore1);
                command.Parameters.AddWithValue("@newScore2", newScore2);
                command.Parameters.AddWithValue("@newSub", newSub);
                command.Parameters.AddWithValue("@newFinal_Average", newFinal_average);
                command.Parameters.AddWithValue("@FK_Discipline", fk_discipline);
                command.Parameters.AddWithValue("@FK_Registration", fk_registration);

                rowsAffected = command.ExecuteNonQuery();

            }
            catch (SqlException ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                Connection.Close();
            }
            return rowsAffected;
        }

    }
}
