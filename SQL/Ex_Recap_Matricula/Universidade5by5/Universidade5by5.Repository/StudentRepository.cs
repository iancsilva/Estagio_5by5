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

        public List<Student> GetAllStudents()
        {
            List<Student> students = new List<Student>();
            try
            {
                Connection.Open();
                string query = "SELECT * FROM Aluno";
                SqlCommand command = new SqlCommand(query, Connection);
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    int ra = Convert.ToInt32(reader["RA"]);
                    string name = reader["NOME"].ToString();
                    string cpf = reader["CPF"].ToString();
                    string situation = reader["SITUACAO"].ToString();
                    Student student = new Student(ra, name, cpf, situation);
                    students.Add(student);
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
            return students;
        }

        public List<Student> GetAllStudentsWithPhones()
        {
            List<Student> studentsWithPhones = new List<Student>();
            try
            {
                Connection.Open();
                string query = "SELECT A.RA, A.NOME, A.CPF, A.SITUACAO, T.NUMERO, T.TIPO FROM Aluno A LEFT JOIN Telefone T ON A.RA = T.FK_Aluno";
                SqlCommand command = new SqlCommand(query, Connection);
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    int ra = Convert.ToInt32(reader["RA"]);
                    string name = reader["NOME"].ToString();
                    string cpf = reader["CPF"].ToString();
                    string situation = reader["SITUACAO"].ToString();

                    Student student = new Student(ra, name, cpf, situation);

                    string number = reader["NUMERO"].ToString();
                    string type = reader["TIPO"].ToString();

                    if (!string.IsNullOrEmpty(number) && !string.IsNullOrEmpty(type))
                    {
                        student.AddPhone(new Phone(number, type));
                    }

                    studentsWithPhones.Add(student);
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
            return studentsWithPhones;
        }

        public Student? GetStudentsByRA(int RA)
        {
            Student? student = null;

            try
            {
                Connection.Open();

                string query = "SELECT * FROM Aluno WHERE RA = @RA";
                SqlCommand command = new SqlCommand(query, Connection);
                command.Parameters.AddWithValue("@RA", RA);

                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    int ra = Convert.ToInt32(reader["RA"]);
                    string name = reader["NOME"].ToString();
                    string cpf = reader["CPF"].ToString();
                    string situation = reader["SITUACAO"].ToString();
                    student = new Student(ra, name, cpf, situation);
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
            return student;
        }

        public int DeleteStudentByRA(int RA)
        {
            int rowsAffected = 0;

            try
            {
                Connection.Open();

                string query = "DELETE FROM Aluno WHERE RA = @RA";
                SqlCommand command = new SqlCommand(query, Connection);
                command.Parameters.AddWithValue("@RA", RA);
                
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

        public int UpdateStudentByRA(int RAStudentToBeUpdated, string newName, string newCpf)
        {
            int rowsAffected = 0;

            try
            {
                Connection.Open();

                string query = "UPDATE Aluno SET NOME = @newNOME, CPF = @newCPF WHERE RA = @RA";
                SqlCommand command = new SqlCommand(query, Connection);
                command.Parameters.AddWithValue("@newNOME", newName);
                command.Parameters.AddWithValue("@newCPF", newCpf);
                command.Parameters.AddWithValue("@RA", RAStudentToBeUpdated);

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
