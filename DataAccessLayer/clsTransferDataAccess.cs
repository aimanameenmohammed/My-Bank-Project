using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net.NetworkInformation;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class clsTransferDataAccess
    {




        public static DataTable GetAllTransfersData()
        {

            DataTable dt = new DataTable();

            //I joined Four tables  and  Create view for them.

            //            create view ViewTransferLogsData as
            //            (
            //          select TransferLogs.ID, SenderPerson.FullName as SenderName ,ReceivePerson.FullName as ReceiveName,
//            TransferLogs.SenderBalanceBefore,TransferLogs.ReceiveBalanceBefore,TransferLogs.Amount,TransferLogs.SenderBalanceAfter as
//            SenderBalanceAfter,
//TransferLogs.ReceiveBalanceAfter as ReceiveBalanceAfter,UserPersons.FullName as PerformedBy,TransferLogs.DateTime as TransferDate from
//TransferLogs
//join Clients as SenderClients on SenderClients.ID = TransferLogs.SenderClientID join Clients as ReceiveClients on
//ReceiveClients.ID = TransferLogs.RecieveClientID join Persons as SenderPerson on SenderPerson.ID = SenderClients.PersonID
//join Persons as ReceivePerson on ReceivePerson.ID = ReceiveClients.PersonID join Users on Users.ID = TransferLogs.UserID join
//Persons as UserPersons on UserPersons.ID = Users.PersonID
////)

            string query = "select * from ViewTransferLogsData";


            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();

                SqlDataReader Reader = command.ExecuteReader();

                if (Reader.HasRows)
                {
                    dt.Load(Reader);
                }

                Reader.Close();
            }
            catch (Exception ex)
            {
            }

            finally
            {
                connection.Close();
            }



            return dt;
        }






        public static bool AddTransferLogsHistory(DateTime Date, int SenderClientID, int ReceiveClientID, decimal SenderBalanceBefore, decimal ReceiveBalanceBefore, decimal Amount,
            decimal  SenderBalanceAfter,decimal ReceiveBalanceAfter,int UserID)
        {


            int EffectedRow = 0;

            string query = @"Insert into TransferLogs(DateTime,SenderClientID,ReceiveClientID,SenderBalanceBefore,ReceiveBalanceBefore,Amount,
                                SenderBalanceAfter,ReceiveBalanceAfter,UserID)
                             values (@DateTime,@SenderClientID,@ReceiveClientID,@SenderBalanceBefore,@ReceiveBalanceBefore,@Amount,
                          @SenderBalanceAfter,@ReceiveBalanceAfter,@UserID)";




            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@DateTime", Date);
            command.Parameters.AddWithValue("@SenderClientID", SenderClientID);
            command.Parameters.AddWithValue("@ReceiveClientID", ReceiveClientID);
            command.Parameters.AddWithValue("@SenderBalanceBefore", SenderBalanceBefore);
            command.Parameters.AddWithValue("@ReceiveBalanceBefore", ReceiveBalanceBefore);
            command.Parameters.AddWithValue("@Amount", Amount);
            command.Parameters.AddWithValue("@SenderBalanceAfter", SenderBalanceAfter);
            command.Parameters.AddWithValue("@ReceiveBalanceAfter", ReceiveBalanceAfter);
            command.Parameters.AddWithValue("@UserID", UserID);

            try
            {

                connection.Open();



                EffectedRow = command.ExecuteNonQuery();
            }

            catch (Exception ex)
            {
            }
            finally
            { connection.Close(); }


            return (EffectedRow > 0);

        }











    }










}
