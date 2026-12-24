using Dapper;
using StoreAndSalesLibrary.Internal;
using StoreAndSalesLibrary.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StoreAndSalesLibrary.DataAccess
{
    public class UserData 
    {
        private  SqlDataAccess _sql = new SqlDataAccess();

        public void CreateUser(UserModel user)
        {
            var p = new DynamicParameters();

            p.Add("@Id", 0, DbType.Int32, ParameterDirection.Output);
            p.Add("@UserName", user.UserName);
            p.Add("@Password", PasswordHasher.Hash(user.Password));
            p.Add("@RoleId", user.RoleId);

            _sql.SaveData("sp_CreateUser", p, _sql.GetConnectionName());
        }

        public void EditUser(UserModel user)
        {
            var p = new DynamicParameters();

            p.Add("@UserId", user.Id);
            p.Add("@UserName", user.UserName);
            // كلمة مرور فارغة = إبقاء الحالية (NULL يتركها الإجراء كما هي)
            string newHash = string.IsNullOrEmpty(user.Password) ? null : PasswordHasher.Hash(user.Password);
            p.Add("@Password", newHash, DbType.String);
            p.Add("@RoleId", user.RoleId);

            _sql.SaveData("sp_EditUser", p, _sql.GetConnectionName());
        }

        public void DeleteUser(int userId)
        {
            var p = new { UserId = userId };

            _sql.SaveData("sp_RemoveUser", p, _sql.GetConnectionName());
        }

        public UserModel GetUserById(int userId)
        {
            var p = new { UserId = userId };

            return _sql.LoadData<UserModel, dynamic>("sp_GetUserById", p, _sql.GetConnectionName()).First();
        }

        // بصمة وهمية لمعادلة زمن الاستجابة عند إدخال اسم مستخدم غير موجود
        private static readonly Lazy<string> _dummyHash = new Lazy<string>(() => PasswordHasher.Hash("dummy"));

        public UserModel UserLogin(UserModel user)
        {
            string connection = _sql.GetConnectionName();

            var found = _sql.LoadData<UserModel, dynamic>("sp_Login", new { user.UserName }, connection)
                .FirstOrDefault();

            if (found == null)
            {
                PasswordHasher.Verify(user.Password, _dummyHash.Value);
                return null;
            }

            if (!PasswordHasher.Verify(user.Password, found.Password) || !found.Status)
            {
                return null;
            }

            // نجح الدخول: حوّل كلمة مرور هذا المستخدم ثم باقي الكلمات القديمة إلى بصمات
            if (PasswordHasher.NeedsRehash(found.Password))
            {
                SetMigratedPassword(found.Id, found.Password, PasswordHasher.Hash(user.Password), connection);
            }
            MigrateLegacyPasswords(connection);

            found.Password = null;
            return found;
        }

        private void SetMigratedPassword(int userId, string oldValue, string newHash, string connection)
        {
            try
            {
                _sql.SaveData("sp_MigrateUserPassword",
                    new { UserId = userId, OldPassword = oldValue, NewPassword = newHash }, connection);
            }
            catch
            {
                // التحويل محاولة إضافية ولا يجب أن يمنع الدخول، وسيُعاد عند الدخول التالي
            }
        }

        // تحوّل أي كلمات مرور ما زالت نصاً صريحاً. تعمل بعد أول دخول ناجح
        private void MigrateLegacyPasswords(string connection)
        {
            try
            {
                var legacy = _sql.LoadData<UserModel, dynamic>("sp_GetUsersForPasswordMigration", null, connection);

                foreach (var u in legacy)
                {
                    SetMigratedPassword(u.Id, u.Password, PasswordHasher.Hash(u.Password), connection);
                }
            }
            catch
            {
                // محاولة إضافية
            }
        }

        public List<UserModel> GetAllUsers()
        {
            return _sql.LoadData<UserModel, dynamic>("sp_GetAllUsers", null, _sql.GetConnectionName());
        }

        public List<UserRoleModel> GetAllRoles()
        {
            return _sql.LoadData<UserRoleModel, dynamic>("sp_GetAllRoles", null, _sql.GetConnectionName()); ;
        }

    }
}
