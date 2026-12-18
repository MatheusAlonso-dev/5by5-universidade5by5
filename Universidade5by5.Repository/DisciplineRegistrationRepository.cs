using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;
using Universidade5by5.Data;

namespace Universidade5by5.Repository
{
    public class DisciplineRegistrationRepository
    {
        public SqlConnection Connection { get; set; }

        public DisciplineRegistrationRepository()
        {
            Connection = ConnectionDB.CreateConnection();
        }

        public bool UpdateGrade1(int idRegistration, int grade1)
        {
            try
            {
                Connection.Open();
                string query = "update DisciplinaMatricula set nota1 = @pGrade1 where id = @pIdRegistration";

                
                using (SqlCommand command = new SqlCommand(query, Connection))
                {
                    command.Parameters.AddWithValue("@pIdRegistration", idRegistration);
                    command.Parameters.AddWithValue("@pGrade1", grade1);

                    command.ExecuteNonQuery();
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

        public bool UpdateGrade2(int idRegistration, int grade2)
        {
            try
            {
                Connection.Open();
                string query = "update DisciplinaMatricula set nota2 = @pGrade2 where id = @pIdRegistration";


                using (SqlCommand command = new SqlCommand(query, Connection))
                {
                    command.Parameters.AddWithValue("@pIdRegistration", idRegistration);
                    command.Parameters.AddWithValue("@pGrade2", grade2);

                    command.ExecuteNonQuery();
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

        public bool UpdateSub(int idRegistration, int sub)
        {
            try
            {
                Connection.Open();
                string query = "update DisciplinaMatricula set sub = @pSub where id = @pIdRegistration";


                using (SqlCommand command = new SqlCommand(query, Connection))
                {
                    command.Parameters.AddWithValue("@pIdRegistration", idRegistration);
                    command.Parameters.AddWithValue("@pSub", sub);

                    command.ExecuteNonQuery();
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
