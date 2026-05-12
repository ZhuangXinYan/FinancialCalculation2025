using Siia.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using 核算.Models.Entity;
using Dapper;

namespace 核算.Service
{
    public static class ExpressAreaService
    {       
        public static List<T_ExpressArea> GetAll()
        {
            var sql = @"select * from T_ExpressArea                        
                        where isdelete <> 1";
            using (var conn = SqliteHelper.GetConnection())
            {
                return conn.Query<T_ExpressArea>(sql).ToList();
            }
        }

        public static T_ExpressArea GetById(int Id)
        {
            var sql = @"select * from T_ExpressArea 
                        where isdelete <> 1 and Id=@Id";
            using (var conn = SqliteHelper.GetConnection())
            {
                return conn.Query<T_ExpressArea>(sql, new { Id }).FirstOrDefault();
            }
        }

        public static List<T_ExpressArea> GetByCustomerId(int customerId, bool isSpecialArea = false)
        {
            var sql = @"select * from T_ExpressArea 
                        where isdelete <> 1 and CustomerId=@customerId and ifnull(IsSpecialArea,0)=@isSpecialArea";
            using (var conn = SqliteHelper.GetConnection())
            {
                return conn.Query<T_ExpressArea>(sql, new { customerId, isSpecialArea }).ToList();
            }
        }

        public static List<T_ExpressArea> GetByExpressId(int expressId)
        {
            var sql = @"select * from T_ExpressArea 
                        where isdelete <> 1 and ExpressId=@expressId";
            using (var conn = SqliteHelper.GetConnection())
            {
                return conn.Query<T_ExpressArea>(sql, new { expressId }).ToList();
            }
        }

        public static List<T_ExpressArea> GetByExpressAndCustomerId(int expressId,int customerId)
        {
            var sql = @"select * from T_ExpressArea 
                        where isdelete <> 1 and ExpressId=@expressId and CustomerId =@customerId";
            using (var conn = SqliteHelper.GetConnection())
            {
                return conn.Query<T_ExpressArea>(sql, new { expressId, customerId }).ToList();
            }
        }

        public static T_ExpressArea GetByName(string name)
        {
            var sql = @"select * from T_ExpressArea
                        where isdelete <> 1 and AreaName=@name";
            using (var conn = SqliteHelper.GetConnection())
            {
                return conn.Query<T_ExpressArea>(sql, new { name }).FirstOrDefault();
            }
        }

        public static int Add(T_ExpressArea entity)
        {
            var sql = @"insert into T_ExpressArea(ExpressId, ExpressName, AreaName, CustomerId, CustomerName, ProvinceName, IsDelete, Remarks)
                        values(@ExpressId, @ExpressName,@AreaName,@CustomerId, @CustomerName, @ProvinceName,@IsDelete,@Remarks)";
            using (var conn = SqliteHelper.GetConnection())
            {
                return conn.Execute(sql, entity);
            }
        }

        public static int Update(T_ExpressArea entity)
        {
            var sql = @"update T_ExpressArea
                        set ExpressId=@ExpressId, ExpressName=@ExpressName, AreaName = @AreaName, 
                        CustomerId=@CustomerId, CustomerName=@CustomerName, ProvinceName=@ProvinceName,
                        IsDelete=@IsDelete, Remarks=@Remarks
                        where Id=@Id";
            using (var conn = SqliteHelper.GetConnection())
            {
                return conn.Execute(sql, entity);
            }
        }

        public static int Delete(int id)
        {
            var sql = @"update T_ExpressArea
                        set IsDelete=1
                        where Id=@Id";
            using (var conn = SqliteHelper.GetConnection())
            {
                return conn.Execute(sql, new { Id = id });
            }
        }   
    }
}
