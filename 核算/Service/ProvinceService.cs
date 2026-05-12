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
    public static class ProvinceService
    {
        public static List<T_Province> GetAll()
        {
            var sql = @"select Id,Code,Name,FullName from T_Province
                        where isdelete <> 1";
            using (var conn = SqliteHelper.GetConnection())
            {
                return conn.Query<T_Province>(sql).ToList();
            }
        }

        public static T_Province GetById(int Id)
        {
            var sql = @"select * from T_Province
                        where isdelete <> 1 and Id=@Id";
            using (var conn = SqliteHelper.GetConnection())
            {
                return conn.Query<T_Province>(sql, new { Id }).FirstOrDefault();
            }
        }

        public static T_Province GetByName(string name)
        {
            var sql = @"select * from T_Province
                        where isdelete <> 1 and Name=@name";
            using (var conn = SqliteHelper.GetConnection())
            {
                return conn.Query<T_Province>(sql, new { name }).FirstOrDefault();
            }
        }

        public static int Add(T_Province entity)
        {
            var sql = @"insert into T_Province(Code,Name,FullName,IsDelete)
                        values(@Code,@Name,@FullName,@IsDelete)";
            using (var conn = SqliteHelper.GetConnection())
            {
                return conn.Execute(sql, entity);
            }
        }

        public static int Update(T_Province entity)
        {
            var sql = @"update T_Province
                        set Code=@Code, Name=@Name, FullName=@FullName, IsDelete=@IsDelete
                        where Id=@Id";
            using (var conn = SqliteHelper.GetConnection())
            {
                return conn.Execute(sql, entity);
            }
        }

        public static int Delete(int id)
        {
            var sql = @"update T_Province
                        set IsDelete=1
                        where Id=@Id";
            using (var conn = SqliteHelper.GetConnection())
            {
                return conn.Execute(sql, new { Id = id });
            }
        }
    }
}
