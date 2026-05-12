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
    public static class PriceService
    {
        public static List<T_Price> GetAll(int? customerId)
        {
            var sql = @"select * from T_Price                         
                        where isdelete <> 1";
            if (customerId.HasValue && customerId.Value > 0)
            {
                sql += " and CustomerId = @customerId";
            }
            using (var conn = SqliteHelper.GetConnection())
            {
                return conn.Query< T_Price > (sql, new { customerId }).ToList();
            }
        }

        public static T_Price GetById(int Id)
        {
            var sql = @"select * from T_Price
                        where isdelete <> 1 and Id=@Id";
            using (var conn = SqliteHelper.GetConnection())
            {
                return conn.Query<T_Price>(sql, new { Id }).FirstOrDefault();
            }
        }

        public static T_Price GetCustomerPrice(int customerId, int expressId, int areaId,int weightId)
        {
            var sql = @"select * from T_Price
                        where isdelete <> 1 and CustomerId=@customerId and ExpressId=@expressId and ExpressAreaId=@areaId and WeightGradeId=@weightId";
            using (var conn = SqliteHelper.GetConnection())
            {
                return conn.Query<T_Price>(sql, new { customerId, expressId, areaId, weightId }).FirstOrDefault();
            }
        }


        public static int Add(T_Price entity)
        {
            var sql = @"insert into T_Price(CustomerId, CustomerName, ExpressId, ExpressName, ExpressAreaId, ExpressAreaName,WeightGradeId,WeightGradeName,Price,CreateTime, IsDelete, Remarks)
                        values(@CustomerId, @CustomerName,@ExpressId, @ExpressName, @ExpressAreaId, @ExpressAreaName,@WeightGradeId,@WeightGradeName,@Price,@CreateTime,@IsDelete,@Remarks)";
            using (var conn = SqliteHelper.GetConnection())
            {
                return conn.Execute(sql, entity);
            }
        }

        public static int Update(T_Price entity)
        {
            var sql = @"update T_Price
                        set CustomerId=@CustomerId, CustomerName=@CustomerName,ExpressId=@ExpressId, ExpressName=@ExpressName, 
                            ExpressAreaId=@ExpressAreaId, ExpressAreaName=@ExpressAreaName,
                            WeightGradeId=@WeightGradeId, WeightGradeName=@WeightGradeName,
                            Price=@Price,       
                            UpdateTime=@UpdateTime, IsDelete=@IsDelete, Remarks=@Remarks
                        where Id=@Id";
            using (var conn = SqliteHelper.GetConnection())
            {
                return conn.Execute(sql, entity);
            }
        }

        public static int Delete(int id)
        {
            var sql = @"update T_Price
                        set IsDelete=1
                        where Id=@Id";
            using (var conn = SqliteHelper.GetConnection())
            {
                return conn.Execute(sql, new { Id = id });
            }
        }
    }
}
