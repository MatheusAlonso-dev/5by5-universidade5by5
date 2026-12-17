using System.Data;
using Microsoft.Data.SqlClient;
using Univerdade5by5.Models;
using Universidade5by5.Data;

namespace Universidade5by5.Repository
{
    public class StudentRepository
    {
        public SqlConnection Connection { get; set; }

        public StudentRepository()
        {
            Connection = ConnectionDB.CreateConnection();
        }

        public bool InsertStudent(Student student)
        {
            try
            {
                Connection.Open();
                
                string query = "INSERT INTO Aluno (RA, Nome, CPF) VALUES (@RA, @Nome, @CPF)";
                
                SqlCommand command = new SqlCommand(query, Connection);
                
                command.Parameters.AddWithValue("@RA", student.RA);
                command.Parameters.AddWithValue("@Nome", student.Name);
                command.Parameters.AddWithValue("@CPF", student.CPF);
                
                command.ExecuteNonQuery();
                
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

        public bool InsertStudentProcedure(Student student) {
            try {
                Connection.Open();

                string query = "SP_CadastrarAluno";

                SqlCommand command = new SqlCommand(query, Connection);

                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.AddWithValue("@pRA", student.RA);
                command.Parameters.AddWithValue("@pNOME", student.Name);
                command.Parameters.AddWithValue("@pCPF", student.CPF);

                command.ExecuteNonQuery();

                if (student.Phones.Any())
                {
                    string queryPhone = "SP_CadastrarTelefone";

                    foreach (var phone in student.Phones)
                    {
                        SqlCommand commandPhone = new SqlCommand(queryPhone, Connection);

                        commandPhone.CommandType = CommandType.StoredProcedure;

                        commandPhone.Parameters.AddWithValue("@pRA", student.RA);
                        commandPhone.Parameters.AddWithValue("@pTipo", phone.Type);
                        commandPhone.Parameters.AddWithValue("@pTelefone", phone.Number);

                        commandPhone.ExecuteNonQuery();

                    }

                }

                return true;

            }
            catch (SqlException ex) {
                Console.WriteLine(ex.Message);
                return false;
            }
            finally {
                Connection.Close();
            }
        }

        public bool UpdateStudentProcedure(Student student)
        {
            try
            {
                Connection.Open();

                string query = "SP_atualizar_aluno";

                SqlCommand command = new SqlCommand(query, Connection);

                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.AddWithValue("@pRA", student.RA);

                if(student.CPF != null)
                {
                    command.Parameters.AddWithValue("@pNovoCPF", student.CPF);
                }

                if(student.Name != null)
                {
                    command.Parameters.AddWithValue("@pNovoNome", student.Name);
                }

                command.ExecuteNonQuery();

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

        public bool DeleteStudent(int ra)
        {
            try{
                Connection.Open();

                string query = "SP_deletar_aluno";

                SqlCommand command = new SqlCommand(query, Connection);

                command.CommandType= CommandType.StoredProcedure;

                command.Parameters.AddWithValue("@pRA", ra);

                command.ExecuteNonQuery();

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
