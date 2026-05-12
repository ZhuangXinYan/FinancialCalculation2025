using Dapper;
using Siia.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NPOI.SS.Formula.Functions;
using 核算.Helper;
using 核算.Models.Entity.Base;

namespace 核算.Service
{
    public abstract class BaseService<T> where T : BaseEntity, new()
    {
        private readonly string _tableName;
        private readonly string[] _columns;
        private readonly string[] _displayColumns;
        private readonly bool _isLocalDeleted;

        protected BaseService()
        {
            _tableName =GetTableName();
            _columns = GetColumns();
            _displayColumns = GetDisplayColumns();
            _isLocalDeleted = IsLocalDeleted();
        }

        private string GetTableName()
        {
            var type = typeof(T);
            var attrs = type.GetCustomAttributes(typeof(TableAttribute), false);
            return attrs.Length > 0 ? ((TableAttribute)attrs[0]).TableName : type.Name;
        }

        private string[] GetColumns()
        {
            return typeof(T).GetProperties()
                .Where(p => !IsIgnoreAttribute(p))
                .Select(p => p.Name).ToArray();
        }
        
        private bool IsIgnoreAttribute(PropertyInfo property)
        {
            return property.GetCustomAttributes(typeof(IgnoreAttribute), false).Length > 0;
        }
        
        private string[] GetDisplayColumns()
        {
            return typeof(T).GetProperties()
                .Where(p => !IsNoDisplayAttribute(p))
                .Select(p => p.Name).ToArray();
        }
        
        private bool IsNoDisplayAttribute(PropertyInfo property)
        {
            return property.GetCustomAttributes(typeof(NoDisplayAttribute), false).Length > 0;
        }
        
        private bool IsLocalDeleted()
        {
            return typeof(T).GetProperties()
                .Any(p => p.GetCustomAttributes(typeof(LocalDeletedAttribute), false).Length > 0);
        }
        
        /// <summary>
        /// 获取所有未删除的记录
        /// </summary>
        public List<T> GetAll()
        {
            using (var conn = SqliteHelper.GetConnection())
            {
                
                return conn.Query<T>($"SELECT {string.Join(",", _displayColumns)} FROM {_tableName} WHERE IsDelete = 0").ToList();
            }
        }

        /// <summary>
        /// 根据ID获取记录
        /// </summary>
        public T GetById(int id)
        {
            var sql = $"SELECT * FROM {_tableName} WHERE Id = @Id AND IsDelete = 0";
            if (_isLocalDeleted)
            {
                sql = $"SELECT * FROM {_tableName} WHERE Id = @Id";
            }
            using (var conn = SqliteHelper.GetConnection())
            {
                return conn.Query<T>(sql, new { Id = id }).FirstOrDefault();
            }
        }

        /// <summary>
        /// 根据条件获取记录列表
        /// </summary>
        public List<T> GetByCondition(string condition, object parameters = null)
        {
            using (var conn = SqliteHelper.GetConnection())
            {
                var whereClause = string.IsNullOrEmpty(condition) ? "" : $"WHERE {condition}";
                return conn.Query<T>($"SELECT * FROM {_tableName} {whereClause} AND IsDelete = 0", parameters).ToList();
            }
        }

        /// <summary>
        /// 根据条件获取单条记录
        /// </summary>
        public T GetFirstByCondition(string condition, object parameters = null)
        {
            using (var conn = SqliteHelper.GetConnection())
            {
                var whereClause = string.IsNullOrEmpty(condition) ? "" : $"WHERE {condition}";
                return conn.Query<T>($"SELECT * FROM {_tableName} {whereClause} AND IsDelete = 0 LIMIT 1", parameters).FirstOrDefault();
            }
        }

        /// <summary>
        /// 新增记录
        /// </summary>
        public int Insert(T entity)
        {
            using (var conn = SqliteHelper.GetConnection())
            {
                var columns = string.Join(",", _columns);
                var paramNames = _columns.Select(c => $"@{c}").ToArray();
                var sql = $"INSERT INTO {_tableName} ({columns}) VALUES ({string.Join(",", paramNames)})";
                return conn.Execute(sql, entity);
            }
        }

        /// <summary>
        /// 更新记录
        /// </summary>
        public int Update(T entity)
        {
            using (var conn = SqliteHelper.GetConnection())
            {
                var setClause = string.Join(",", _columns.Select(c => $"{c}=@{c}"));
                var sql = $"UPDATE {_tableName} SET {setClause},UpdateTime=@UpdateTime WHERE Id = @Id";
                return conn.Execute(sql, entity);
            }
        }

        /// <summary>
        /// 伪删除（标记IsDelete为1）
        /// </summary>
        public int Delete(int id)
        {
            using (var conn = SqliteHelper.GetConnection())
            {
                return conn.Execute($"UPDATE {_tableName} SET IsDelete = 1,UpdateTime=@UpdateTime WHERE Id = @Id",
                    new { Id = id, UpdateTime = DateTime.Now });
            }
        }

        /// <summary>
        /// 批量伪删除
        /// </summary>
        public int DeleteBatch(IEnumerable<int> ids)
        {
            using (var conn = SqliteHelper.GetConnection())
            {
                return conn.Execute($"UPDATE {_tableName} SET IsDelete = 1,UpdateTime=@UpdateTime WHERE Id IN @Ids",
                    new { Ids = ids.ToArray(), UpdateTime = DateTime.Now });
            }
        }

        /// <summary>
        /// 真实删除记录
        /// </summary>
        public int RealDelete(int id)
        {
            using (var conn = SqliteHelper.GetConnection())
            {
                return conn.Execute($"DELETE FROM {_tableName} WHERE Id = @Id", new { Id = id });
            }
        }

        /// <summary>
        /// 根据条件删除记录
        /// </summary>
        public int DeleteByCondition(string condition, object parameters = null)
        {
            using (var conn = SqliteHelper.GetConnection())
            {
                var sql = string.IsNullOrEmpty(condition)
                    ? $"UPDATE {_tableName} SET IsDelete = 1,UpdateTime=@UpdateTime"
                    : $"UPDATE {_tableName} SET IsDelete = 1,UpdateTime=@UpdateTime WHERE {condition}";
                return conn.Execute(sql, parameters);
            }
        }

        /// <summary>
        /// 获取记录总数
        /// </summary>
        public int GetCount(string condition = "", object parameters = null)
        {
            using (var conn = SqliteHelper.GetConnection())
            {
                var whereClause = string.IsNullOrEmpty(condition) ? "WHERE IsDelete = 0" : $"WHERE {condition} AND IsDelete = 0";
                return conn.ExecuteScalar<int>($"SELECT COUNT(*) FROM {_tableName} {whereClause}", parameters);
            }
        }

        /// <summary>
        /// 分页查询
        /// </summary>
        public List<T> GetByPage(int pageIndex, int pageSize, string orderBy = "Id DESC", string condition = "", object parameters = null)
        {
            using (var conn = SqliteHelper.GetConnection())
            {
                var whereClause = string.IsNullOrEmpty(condition) ? "WHERE IsDelete = 0" : $"WHERE {condition} AND IsDelete = 0";
                var offset = (pageIndex - 1) * pageSize;
                var sql = $"SELECT * FROM {_tableName} {whereClause} ORDER BY {orderBy} LIMIT @PageSize OFFSET @Offset";
                parameters = parameters ?? new DynamicParameters();
                ((DynamicParameters)parameters).Add("PageSize", pageSize);
                ((DynamicParameters)parameters).Add("Offset", offset);
                return conn.Query<T>(sql, parameters).ToList();
            }
        }

        /// <summary>
        /// 判断记录是否存在
        /// </summary>
        public bool Exists(string condition, object parameters = null)
        {
            using (var conn = SqliteHelper.GetConnection())
            {
                var whereClause = string.IsNullOrEmpty(condition) ? "WHERE IsDelete = 0" : $"WHERE {condition} AND IsDelete = 0";
                return conn.ExecuteScalar<int>($"SELECT COUNT(*) FROM {_tableName} {whereClause}", parameters) > 0;
            }
        }

        /// <summary>
        /// 执行SQL查询返回列表
        /// </summary>
        public List<T> Query(string sql, object parameters = null)
        {
            using (var conn = SqliteHelper.GetConnection())
            {
                return conn.Query<T>(sql, parameters).ToList();
            }
        }

        /// <summary>
        /// 执行SQL查询返回单条记录
        /// </summary>
        public T QueryFirst(string sql, object parameters = null)
        {
            using (var conn = SqliteHelper.GetConnection())
            {
                return conn.Query<T>(sql, parameters).FirstOrDefault();
            }
        }

        /// <summary>
        /// 执行SQL语句
        /// </summary>
        public int Execute(string sql, object parameters = null)
        {
            using (var conn = SqliteHelper.GetConnection())
            {
                return conn.Execute(sql, parameters);
            }
        }
    }
}
