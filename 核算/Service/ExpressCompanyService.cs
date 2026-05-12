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
    public class ExpressCompanyService
    {
        public static List<T_ExpressCompany> GetAll()
        {
            var sql = @"select * from T_ExpressCompany
                        where isdelete <> 1";
            using (var conn = SqliteHelper.GetConnection())
            {
                return conn.Query<T_ExpressCompany>(sql).ToList();
            }
        }

        public static T_ExpressCompany GetById(int id)
        {
            var sql = @"select * from T_ExpressCompany
                        where isdelete <> 1 and Id=@id";
            using (var conn = SqliteHelper.GetConnection())
            {
                return conn.Query<T_ExpressCompany>(sql, new { id }).FirstOrDefault();
            }
        }

        public static T_ExpressCompany GetByName(string name)
        {
            var sql = @"select * from T_ExpressCompany
                        where isdelete <> 1 and ExpressName=@name";
            using (var conn = SqliteHelper.GetConnection())
            {
                return conn.Query<T_ExpressCompany>(sql, new { name }).FirstOrDefault();
            }
        }

        public static int Add(T_ExpressCompany entity)
        {
            var sql = @"insert into T_ExpressCompany(ExpressName,IsDelete)
                        values(@ExpressName, @IsDelete)";
            using (var conn  = SqliteHelper.GetConnection())
            {
                return conn.Execute(sql, entity);
            }
        }
    }
}
