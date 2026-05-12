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
    public static class WeightGradeService
    {
        public static List<T_WeightGrade> GetAll()
        {
            var sql = @"select * from T_WeightGrade
                        where isdelete <> 1";
            using (var conn = SqliteHelper.GetConnection())
            {
                return conn.Query<T_WeightGrade>(sql).ToList();
            }
        }

        public static T_WeightGrade GetById(int Id)
        {
            var sql = @"select * from T_WeightGrade
                        where isdelete <> 1 and Id=@Id";
            using (var conn = SqliteHelper.GetConnection())
            {
                return conn.Query<T_WeightGrade>(sql, new { Id }).FirstOrDefault();
            }
        }

        public static List<T_WeightGrade> GetByExpressId(int expressId, bool isSpecial = false)
        {
            var sql = @"select * from T_WeightGrade
                        where isdelete <> 1 and ExpressId=@expressId and SpecialGrade = @isSpecial";
            using (var conn = SqliteHelper.GetConnection())
            {
                return conn.Query<T_WeightGrade>(sql, new { expressId, isSpecial }).ToList();
            }
        }


        public static T_WeightGrade GetByName(string name)
        {
            var sql = @"select * from T_WeightGrade
                        where isdelete <> 1 and Name=@name";
            using (var conn = SqliteHelper.GetConnection())
            {
                return conn.Query<T_WeightGrade>(sql, new { name }).FirstOrDefault();
            }
        }

        public static int Add(T_WeightGrade entity)
        {
            var sql = @"insert into T_WeightGrade(Name, StartWeight, EndWeight, SpecialGrade,ExpressId, ExpressName,  IsDelete, Remarks)
                        values(@Name, @StartWeight, @EndWeight, @SpecialGrade,@ExpressId, @ExpressName,@IsDelete,@Remarks)";
            using (var conn = SqliteHelper.GetConnection())
            {
                return conn.Execute(sql, entity);
            }
        }

        public static int Update(T_WeightGrade entity)
        {
            var sql = @"update T_WeightGrade
                        set Name=@Name, StartWeight=@StartWeight, EndWeight = @EndWeight, SpecialGrade = @SpecialGrade,ExpressId=@ExpressId, ExpressName=@ExpressName,  IsDelete=@IsDelete, Remarks=@Remarks
                        where Id=@Id";
            using (var conn = SqliteHelper.GetConnection())
            {
                return conn.Execute(sql, entity);
            }
        }

        public static int Delete(int id)
        {
            var sql = @"update T_WeightGrade
                        set IsDelete=1
                        where Id=@Id";
            using (var conn = SqliteHelper.GetConnection())
            {
                return conn.Execute(sql, new { Id = id });
            }
        }
    }
}
