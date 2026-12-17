using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using Univerdade5by5.Models;
using Universidade5by5.Data;

namespace Universidade5by5.Repository
{
    public class DisciplineRepository
    {
        public SqlConnection Connection { get; set; }

        public DisciplineRepository()
        {
            Connection = ConnectionDB.CreateConnection();
        }

        public bool InsertDiscipline(Discipline discipline)
        {
            try
            {
                Connection.Open();
                string query = "SP_cadastrar_disciplina";
                SqlCommand command = new SqlCommand(query, Connection);

                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.AddWithValue("@pSigla", discipline.Acronym);
                command.Parameters.AddWithValue("@pNome", discipline.Name);
                command.Parameters.AddWithValue("@pEmenta", discipline.Syllabus);
                command.Parameters.AddWithValue("@pCargaHoraria", discipline.Workload);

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

        public bool UpdateDiscipline(string acronym, Discipline discipline)
        {
            try
            {
                Connection.Open();

                string Query = "SP_atualizar_disciplina";

                SqlCommand command = new SqlCommand(Query, Connection);

                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.AddWithValue("@pSigla", acronym);
                command.Parameters.AddWithValue("@pNovaSigla", discipline.Acronym);
                command.Parameters.AddWithValue("@pNovoNome", discipline.Name);
                command.Parameters.AddWithValue("@pNovaEmenta", discipline.Syllabus);
                command.Parameters.AddWithValue("@pNovaCargaHoraria", discipline.Workload);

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

        public bool DeleteDiscipline(string acronym)
        {
            try
            {
                Connection.Open();

                string query = "SP_deletar_disciplina";

                SqlCommand command = new SqlCommand(query, Connection);
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.AddWithValue("@pSigla",acronym);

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
