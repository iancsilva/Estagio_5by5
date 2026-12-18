using Microsoft.Data.SqlClient;
using Universidade5by5.Data;
using Universidade5by5.Models;

namespace Universidade5by5.Repository
{
    public class DisciplineRepository
    {
        public SqlConnection Connection { get; set; }

        public DisciplineRepository()
        {
            Connection = new ConnectionDB().CreateConnection();
        }

        public bool InsertDiscipline(Discipline discipline)
        {
            try
            {
                Connection.Open();
                string query = "EXEC SP_CadastrarDisciplina @pSIGLA, @pNOME, @pEMENTA, @pCARGA_HORARIA";
                SqlCommand command = new SqlCommand(query, Connection);

                command.Parameters.AddWithValue("@pSIGLA", discipline.SIGLA);
                command.Parameters.AddWithValue("@pNOME", discipline.NOME);
                command.Parameters.AddWithValue("@pEMENTA", discipline.EMENTA);
                command.Parameters.AddWithValue("@pCARGA_HORARIA", discipline.CARGA_HORARIA);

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

        public List<Discipline> GetAllDisciplines()
        {
            List<Discipline> disciplines = new List<Discipline>();
            try
            {
                Connection.Open();

                string query = "SELECT * FROM Disciplina";
                SqlCommand command = new SqlCommand(query, Connection);
                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    string sigla = reader["SIGLA"].ToString();
                    string name = reader["NOME"].ToString();
                    string syllabus = reader["EMENTA"].ToString();
                    int workload = Convert.ToInt32(reader["CARGA_HORARIA"]);
                    string situation = reader["SITUACAO"].ToString();

                    Discipline discipline = new Discipline(sigla, name, syllabus, workload, situation);

                    disciplines.Add(discipline);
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
            return disciplines;
        }

        public Discipline? GetDisciplineBySigla(string SIGLA)
        {
            Discipline? discipline = null;

            try
            {
                Connection.Open();

                string query = "SELECT * FROM Disciplina WHERE SIGLA = @SIGLA";
                SqlCommand command = new SqlCommand(query, Connection);
                command.Parameters.AddWithValue("@SIGLA", SIGLA);

                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    string sigla = reader["SIGLA"].ToString();
                    string name = reader["NOME"].ToString();
                    string syllabus = reader["EMENTA"].ToString();
                    int workload = Convert.ToInt32(reader["CARGA_HORARIA"]);
                    string situation = reader["SITUACAO"].ToString();
                    discipline = new Discipline(sigla, name, syllabus, workload, situation);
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
            return discipline;
        }

        public int DeleteDisciplineBySigla(string SIGLA)
        {
            int rowsAffected = 0;

            try
            {
                Connection.Open();

                string query = "DELETE FROM Disciplina WHERE SIGLA = @SIGLA";
                SqlCommand command = new SqlCommand(query, Connection);
                command.Parameters.AddWithValue("@SIGLA", SIGLA);
                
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

        public int UpdateDisciplineBySigla(string SIGLA, string newName, string newSyllabus, int newWorkload)
        {
            int rowsAffected = 0;

            try
            {
                Connection.Open();

                string query = "UPDATE Disciplina SET NOME = @newNOME, EMENTA = @newSyllabus, CARGA_HORARIA = @newWorkload WHERE SIGLA = @SIGLA";
                SqlCommand command = new SqlCommand(query, Connection);
                command.Parameters.AddWithValue("@newNOME", newName);
                command.Parameters.AddWithValue("@newSyllabus", newSyllabus);
                command.Parameters.AddWithValue("@newWorkload", newWorkload);
                command.Parameters.AddWithValue("@SIGLA", SIGLA);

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
