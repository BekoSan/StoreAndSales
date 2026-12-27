using Dapper;
using StoreAndSalesLibrary.Internal;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace StoreAndSalesLibrary.DataAccess
{
    public class RoleData
    {
        private readonly SqlDataAccess _sql = new SqlDataAccess();

        public List<string> GetPermissions(int roleId)
        {
            return _sql.LoadData<string, dynamic>("sp_GetRolePermissions", new { RoleId = roleId }, _sql.GetConnectionName());
        }

        public void SavePermissions(int roleId, IEnumerable<string> permissions)
        {
            var table = new DataTable();
            table.Columns.Add("Permission", typeof(string));
            foreach (string permission in permissions.Distinct())
            {
                table.Rows.Add(permission);
            }

            var p = new DynamicParameters();
            p.Add("@RoleId", roleId);
            p.Add("@Permissions", table.AsTableValuedParameter("dbo.PermissionListType"));
            Run("sp_SaveRolePermissions", p);
        }

        public int CreateRole(string roleName)
        {
            var p = new DynamicParameters();
            p.Add("@RoleName", roleName);
            p.Add("@Id", dbType: DbType.Int32, direction: ParameterDirection.Output);
            Run("sp_CreateRole", p);
            return p.Get<int>("@Id");
        }

        public void DeleteRole(int roleId)
        {
            var p = new DynamicParameters();
            p.Add("@Id", roleId);
            Run("sp_DeleteRole", p);
        }

        private void Run(string procedure, DynamicParameters p)
        {
            using (var c = new SqlConnection(_sql.GetConnectionString(_sql.GetConnectionName())))
            {
                c.Execute(procedure, p, commandType: CommandType.StoredProcedure);
            }
        }
    }
}
