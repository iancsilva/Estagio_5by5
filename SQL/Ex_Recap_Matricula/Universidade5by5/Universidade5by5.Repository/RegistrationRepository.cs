using Microsoft.Data.SqlClient;
using Universidade5by5.Data;
using Universidade5by5.Models;

namespace Universidade5by5.Repository
{
    public class RegistrationRepository
    {
        public SqlConnection Connection { get; set; }

        public RegistrationRepository()
        {
            Connection = new ConnectionDB().CreateConnection();
        }

        public bool InsertRegistration(Registration registration)
        {
            try
            {
                Connection.Open();
                string query = "EXEC SP_CadastrarMatricula @Year, @pSemester, @pFK_Student";
                SqlCommand command = new SqlCommand(query, Connection);

                command.Parameters.AddWithValue("@Year", registration.Year);
                command.Parameters.AddWithValue("@pSemester", registration.Semester);
                command.Parameters.AddWithValue("@pFK_Student", registration.FK_Student);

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

        public List<Registration> GetAllRegistrations()
        {
            List<Registration> registrations = new List<Registration>();
            try
            {
                Connection.Open();
                string query = "SELECT * FROM Matricula";
                SqlCommand command = new SqlCommand(query, Connection);
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    int id = Convert.ToInt32(reader["ID"]);
                    int year = Convert.ToInt32(reader["ANO"]);
                    int semester = Convert.ToInt32(reader["SEMESTRE"]);
                    string status = reader["STATUS"].ToString();
                    int fkStudent = Convert.ToInt32(reader["FK_Aluno"]);
                    Registration registration = new Registration(year, semester, fkStudent, status, id);
                    registrations.Add(registration);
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
            return registrations;
        }

        public List<Registration> GetRegistrationsByRAStudent(int fk_Student)
        {
            List<Registration> registrations = new List<Registration>();

            try
            {
                Connection.Open();

                string query = "SELECT * FROM Matricula WHERE FK_Aluno = @FK_Aluno";
                SqlCommand command = new SqlCommand(query, Connection);
                command.Parameters.AddWithValue("@FK_Aluno", fk_Student);

                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    int id = Convert.ToInt32(reader["ID"]);
                    int year = Convert.ToInt32(reader["ANO"]);
                    int semester = Convert.ToInt32(reader["SEMESTRE"]);
                    string status = reader["STATUS"].ToString();
                    int fkStudent = Convert.ToInt32(reader["FK_Aluno"]);
                    Registration registration = new Registration(year, semester, fkStudent, status, id);
                    registrations.Add(registration);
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
            return registrations;
        }

        public int DeleteRegistrationById(int id)
        {
            int rowsAffected = 0;

            try
            {
                Connection.Open();

                string query = "DELETE FROM Matricula WHERE ID = @ID";
                SqlCommand command = new SqlCommand(query, Connection);
                command.Parameters.AddWithValue("@ID", id);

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

        public int UpdateRegistrationById(int id, int newYear, int newSemester)
        {
            int rowsAffected = 0;

            try
            {
                Connection.Open();

                string query = "UPDATE Matricula SET ANO = @newYear, SEMESTRE = @newSemester WHERE ID = @ID";
                SqlCommand command = new SqlCommand(query, Connection);
                command.Parameters.AddWithValue("@newYear", newYear);
                command.Parameters.AddWithValue("@newSemester", newSemester);
                command.Parameters.AddWithValue("@ID", id);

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
