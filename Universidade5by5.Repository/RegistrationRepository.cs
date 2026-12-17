using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using Univerdade5by5.Models;
using Universidade5by5.Data;

namespace Universidade5by5.Repository
{
    public class RegistrationRepository
    {
        public SqlConnection Connection { get; set; }

        public RegistrationRepository()
        {
            Connection = ConnectionDB.CreateConnection();
        }

        public bool InsertRegistration(Registration registration)
        {
            try
            {
                Connection.Open();
                string query = "SP_cadastrar_matricula";

                int idMatricula = 0;

                List<string> PKdisciplinas = new List<string>();

                using (SqlCommand command = new SqlCommand(query, Connection))
                {

                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@pAno", registration.Ano);
                    command.Parameters.AddWithValue("@pSemestre", registration.Semestre);
                    command.Parameters.AddWithValue("@pFK_Aluno", registration.FK_Aluno);

                    command.ExecuteNonQuery();

                }

                query = "SELECT id FROM matricula where ano = @pAno and semestre = @pSemestre and fk_aluno = @pFk_aluno";

                using (SqlCommand command = new SqlCommand(query, Connection))
                {
                    command.Parameters.AddWithValue("@pAno", registration.Ano);
                    command.Parameters.AddWithValue("@pSemestre", registration.Semestre);
                    command.Parameters.AddWithValue("@pFk_aluno", registration.FK_Aluno);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            idMatricula = Convert.ToInt32(reader[0]);
                        }
                    }


                }

                query = "SELECT sigla FROM disciplina";

                using (SqlCommand command = new SqlCommand(query, Connection))
                using (SqlDataReader reader = command.ExecuteReader())
                { 
                    while (reader.Read())
                    {
                        PKdisciplinas.Add(reader[0].ToString());
                    }
                }


                foreach(var item in PKdisciplinas)
                {
                    query = "SP_cadastrar_disciplina_matricula";
                    using (SqlCommand command = new SqlCommand(query, Connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        command.Parameters.AddWithValue("@pSiglaDisciplina", item);
                        command.Parameters.AddWithValue("@pIdMatricula", idMatricula);

                        command.ExecuteNonQuery();
                    }
                }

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

        public bool UpdateRegistration(Registration registration)
        {
            try
            {
                Connection.Open();

                string query = "SP_update_matricula";

                SqlCommand command = new SqlCommand(query, Connection);

                command.CommandType= CommandType.StoredProcedure;

                command.Parameters.AddWithValue("@pID", registration.Id);
                command.Parameters.AddWithValue("@pNovoAno", registration.Ano);
                command.Parameters.AddWithValue("@pNovoSemestre", registration.Semestre);
                command.Parameters.AddWithValue("@pNovoStatus", registration.Status);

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
