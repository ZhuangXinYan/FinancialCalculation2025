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
    public class ExpressGoodsTypeService
    {
        public static List<T_ExpressGoodsType> GetAll()
        {
            var sql = @"select * from T_ExpressGoodsType
                        where isdelete <> 1";
            using (var conn = SqliteHelper.GetConnection())
            {
                return conn.Query<T_ExpressGoodsType>(sql).ToList();
            }
        }

        public static T_ExpressGoodsType GetById(int id)
        {
            var sql = @"select * from T_ExpressGoodsType
                        where isdelete <> 1 and Id=@id";
            using (var conn = SqliteHelper.GetConnection())
            {
                return conn.Query<T_ExpressGoodsType>(sql, new { id }).FirstOrDefault();
            }
        }

        public static List<T_ExpressGoodsType> GetByExpressId(int expressId)
        {
            var sql = @"select * from T_ExpressGoodsType
                        where isdelete <> 1 and ExpressId=@expressId";
            using (var conn = SqliteHelper.GetConnection())
            {
                return conn.Query<T_ExpressGoodsType>(sql, new { expressId }).ToList();
            }
        }

        public static int Add(T_ExpressGoodsType entity)
        {
            var sql = @"insert into T_ExpressGoodsType(ExpressId,ExpressName,GoodsTypeName, IsDelete)
                        values(@ExpressId,@ExpressName,@GoodsTypeName,@IsDelete)";
            using (var conn = SqliteHelper.GetConnection())
            {
                return conn.Execute(sql, entity);
            }
        }
    }
}
