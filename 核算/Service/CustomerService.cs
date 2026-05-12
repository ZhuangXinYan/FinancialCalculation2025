using Dapper;
using Siia.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using 核算.Models.Entity;

namespace 核算.Service
{
    public static class CustomerService
    {
        public static List<T_Customer> GetAll()
        {
            var sql = @"select * from T_Customer
                        where isdelete <> 1";
            using (var conn = SqliteHelper.GetConnection())
            {
                return conn.Query<T_Customer>(sql).ToList();
            }
        }

        public static T_Customer GetById(int Id)
        {
            var sql = @"select * from T_Customer
                        where isdelete <> 1 and Id=@Id";
            using (var conn = SqliteHelper.GetConnection())
            {
                return conn.Query<T_Customer>(sql, new { Id }).FirstOrDefault();
            }
        }

        public static List<T_Customer> GetByExpressId(int expressId)
        {
            var sql = @"select * from T_Customer
                        where isdelete <> 1 and ExpressId=@expressId";
            using (var conn = SqliteHelper.GetConnection())
            {
                return conn.Query<T_Customer>(sql, new { expressId }).ToList();
            }
        }

        public static T_Customer GetByName(string name)
        {
            var sql = @"select * from T_Customer
                        where isdelete <> 1 and CustomerName=@name";
            using (var conn = SqliteHelper.GetConnection())
            {
                return conn.Query<T_Customer>(sql, new { name }).FirstOrDefault();
            }
        }

        public static int Add(T_Customer entity)
        {
            var sql = @"insert into T_Customer(CustomerCode,CustomerName,FloatingWeight,ExpressId, ExpressName, IsDelete, Remarks,IsReturnCosts,IsDifferentiateType)
                        values(@CustomerCode,@CustomerName,@FloatingWeight,@ExpressId, @ExpressName,@IsDelete,@Remarks,@IsReturnCosts,@IsDifferentiateType)"; 
            using (var conn = SqliteHelper.GetConnection())
            {
                return conn.Execute(sql, entity);
            }
        }

        public static int Update(T_Customer entity)
        {
            var sql = @"update T_Customer
                        set CustomerCode=@CustomerCode, 
                        CustomerName=@CustomerName, 
                        FloatingWeight=@FloatingWeight,
                        ExpressId=@ExpressId, 
                        ExpressName=@ExpressName, 
                        IsDelete=@IsDelete,
                        Remarks=@Remarks,
                        IsReturnCosts=@IsReturnCosts
                        IsDifferentiateType=@IsDifferentiateType
                        where Id=@Id";
            using (var conn = SqliteHelper.GetConnection())
            {
                return conn.Execute(sql, entity);
            }
        }

        public static int Delete(int id)
        {
            var sql = @"update T_Customer
                        set IsDelete=1
                        where Id=@Id";
            using (var conn = SqliteHelper.GetConnection())
            {
                return conn.Execute(sql, new { Id = id });
            }
        }
    }
}
