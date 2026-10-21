using StoreAndSalesLibrary.Internal;
using StoreAndSalesLibrary.Models;
using System;
using System.Data;
using System.Data.SqlClient;

namespace StoreAndSalesLibrary.DataAccess
{
    public class StoreTransferData
    {
        private readonly SqlDataAccess _sql = new SqlDataAccess();

        public void CreateTransfer(StoreTransfer transfer)
        {
            using (var connection = new SqlConnection(_sql.GetConnectionString(_sql.GetConnectionName())))
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        using (var command = new SqlCommand("spCreateStoreTransfer", connection, transaction))
                        {
                            command.CommandType = CommandType.StoredProcedure;
                            var idParameter = command.Parameters.Add("@Id", SqlDbType.Int);
                            idParameter.Direction = ParameterDirection.Output;
                            command.Parameters.Add("@FromStoreId", SqlDbType.Int).Value = transfer.FromStoreId;
                            command.Parameters.Add("@ToStoreId", SqlDbType.Int).Value = transfer.ToStoreId;
                            command.Parameters.Add("@TransferDate", SqlDbType.DateTime2).Value = transfer.TransferDate;
                            command.Parameters.Add("@Notes", SqlDbType.NVarChar, 2000).Value = (object)transfer.Notes ?? DBNull.Value;
                            command.Parameters.Add("@UserId", SqlDbType.Int).Value = transfer.UserId;
                            command.ExecuteNonQuery();
                            transfer.Id = Convert.ToInt32(idParameter.Value);
                        }

                        foreach (var detail in transfer.Details)
                        {
                            using (var command = new SqlCommand("spCreateStoreTransferDetail", connection, transaction))
                            {
                                command.CommandType = CommandType.StoredProcedure;
                                command.Parameters.Add("@Id", SqlDbType.Int).Direction = ParameterDirection.Output;
                                command.Parameters.Add("@TransferId", SqlDbType.Int).Value = transfer.Id;
                                command.Parameters.Add("@ItemId", SqlDbType.Int).Value = detail.ItemId;
                                command.Parameters.Add("@UnitId", SqlDbType.Int).Value = detail.UnitId;
                                command.Parameters.Add("@Quantity", SqlDbType.Int).Value = detail.Quantity;
                                command.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}
