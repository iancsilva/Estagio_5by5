using Microsoft.Data.SqlClient;
using Universidade5by5.Data;
using Universidade5by5.Models;

namespace Universidade5by5.Repository
{
    public class StudentRepository
    {
        public SqlConnection Connection { get; set; }

        public StudentRepository()
        {
            Connection = new ConnectionDB().CreateConnection();
        }

        public bool InsertStudent(Student student)
        {
            try
            {
                Connection.Open();
                string query = "EXEC SP_CadastrarAluno @pRA, @NOME, @pCPF, @pTelefone, @pTipoTelefone";
                SqlCommand command = new SqlCommand(query, Connection);
                
                student.Phones.ForEach(phone =>
                {
                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@pRA", student.RA);
                    command.Parameters.AddWithValue("@NOME", student.Name);
                    command.Parameters.AddWithValue("@pCPF", student.CPF);
                    command.Parameters.AddWithValue("@pTelefone", phone.Number);
                    command.Parameters.AddWithValue("@pTipoTelefone", phone.Type);
                    int rowsAffected = command.ExecuteNonQuery();

                });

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

    }
}
