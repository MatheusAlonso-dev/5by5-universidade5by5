using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using Univerdade5by5.Models;
using Universidade5by5.Data;

namespace Universidade5by5.Repository
{
    public class PhoneRepository
    {
        public SqlConnection Connection { get; set; }

        public PhoneRepository() {
            Connection = ConnectionDB.CreateConnection();
        }

        public bool InsertPhone(int ra,List<Phone> phones)
        {
            try
            {
                Connection.Open();
                if (phones.Any())
                {
                    string query = "SP_CadastrarTelefone";
                    foreach (var phone in phones)
                    {
                        SqlCommand command = new SqlCommand(query, Connection);

                        command.CommandType = CommandType.StoredProcedure;

                        command.Parameters.AddWithValue("@pRA", ra);
                        command.Parameters.AddWithValue("@pTipo", phone.Type);
                        command.Parameters.AddWithValue("@pTelefone", phone.Number);

                        command.ExecuteNonQuery();

                    }

                    return true;
                }
                else {
                    return false;
                }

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

        public bool UpdatePhone(int ra, Phone phoneBefore, Phone phoneAfter)
        {
            try
            {
                Connection.Open();
                string query = "SP_atualizar_Telefone";

                SqlCommand command = new SqlCommand(query, Connection);

                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.AddWithValue("@pFKAluno", ra);
                command.Parameters.AddWithValue("@pTipo", phoneBefore.Type);
                command.Parameters.AddWithValue("@pNumero", phoneBefore.Number);

                command.Parameters.AddWithValue("@pNovoTipo", phoneAfter.Type);
                command.Parameters.AddWithValue("@pNovoNumero", phoneAfter.Number);

                command.ExecuteNonQuery();

                return true;
            }
            catch (SqlException ex) {
                Console.WriteLine(ex.Message);
                return false;
            }
            finally
            {
                Connection.Close();
            }
        }

        public bool DeletePhone(int ra, List<Phone> phones)
        {
            try
            {
                Connection.Open();
                if (phones.Any())
                {
                    string query = "SP_deletar_telefone";
                    foreach (var phone in phones)
                    {
                        SqlCommand command = new SqlCommand(query, Connection);

                        command.CommandType = CommandType.StoredProcedure;

                        command.Parameters.AddWithValue("@pFKAluno", ra);
                        command.Parameters.AddWithValue("@pTipo", phone.Type);
                        command.Parameters.AddWithValue("@pNumero", phone.Number);

                        command.ExecuteNonQuery();

                    }

                    return true;
                }
                else
                {
                    return false;
                }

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

        public bool SelectPhones()
        {
            try{
                Connection.Open();
                string query = "SELECT * FROM Telefone";

                SqlCommand command = new SqlCommand(query, Connection);
                                
                SqlDataReader reader = command.ExecuteReader();

                List<Phone> list = new List<Phone>();
                while (reader.Read())
                {
                    Console.WriteLine($"Phone: {reader[0]}\nType: {reader[1]}\nStudent RA: {reader[2]}");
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

    }
}
