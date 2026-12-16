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
    }
}
