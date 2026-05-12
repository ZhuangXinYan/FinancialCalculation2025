using Dapper;
using Siia.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 核算.Service
{
    public static class FieldConfigService
    {
        public static Models.Entity.T_FieldConfig GetByCode(string fieldCode) 
        {
            var sql = @"select * from T_FieldConfig
                        where isdelete <> 1 and FieldCode=@FieldCode";
            using (var conn = SqliteHelper.GetConnection())
            {
                return conn.Query<Models.Entity.T_FieldConfig>(sql, new { FieldCode = fieldCode }).FirstOrDefault();
            }
        }
        public static List<Models.Entity.T_FieldConfig> GetAll()
        {
            var sql = @"select * from T_FieldConfig
                        where isdelete <> 1";
            using (var conn = SqliteHelper.GetConnection())
            {
                return conn.Query<Models.Entity.T_FieldConfig>(sql).ToList();
            }
        }
        public static Models.Entity.T_FieldConfig GetById(int Id)
        {
            var sql = @"select * from T_FieldConfig
                        where isdelete <> 1 and Id=@Id";
            using (var conn = SqliteHelper.GetConnection())
            {
                return conn.Query<Models.Entity.T_FieldConfig>(sql, new { Id }).FirstOrDefault();
            }
        }
        public static int Add(Models.Entity.T_FieldConfig entity)
        {
            var sql = @"insert into T_FieldConfig(FieldCode, FieldName, FieldValue, CreateTime, IsDelete, Remarks)
                        values(@FieldCode, @FieldName, @FieldValue, @CreateTime, @IsDelete, @Remarks)";
            using (var conn = SqliteHelper.GetConnection())
            {
                return conn.Execute(sql, entity);
            }
        }

        public static int AddRange(List<Models.Entity.T_FieldConfig> entities)
        {
            var sql = @"insert into T_FieldConfig(FieldCode, FieldName, FieldValue, CreateTime, IsDelete, Remarks)
                        values(@FieldCode, @FieldName, @FieldValue, @CreateTime, @IsDelete, @Remarks)";
            using (var conn = SqliteHelper.GetConnection())
            {
                return conn.Execute(sql, entities);
            }
        }

        public static int Update(Models.Entity.T_FieldConfig entity)
        {
            var sql = @"update T_FieldConfig
                        set FieldCode=@FieldCode, FieldName=@FieldName, FieldValue=@FieldValue, UpdateTime=@UpdateTime, IsDelete=@IsDelete, Remarks=@Remarks
                        where Id=@Id";
            using (var conn = SqliteHelper.GetConnection())
            {
                return conn.Execute(sql, entity);
            }
        }
        public static int Delete()
        {
            var sql = @"delete from T_FieldConfig";
            using (var conn = SqliteHelper.GetConnection())
            {
                return conn.Execute(sql);
            }
        }
    }
}
