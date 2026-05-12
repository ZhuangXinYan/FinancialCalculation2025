using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace 核算.Helper
{
    public static class DataTableHelper
    {
        /// <summary>
        /// 将DataTable转换为List<T>
        /// </summary>
        /// <typeparam name="T">目标类型</typeparam>
        /// <param name="dataTable">源DataTable</param>
        /// <returns>转换后的List<T></returns>
        public static List<T> ToList<T>(this DataTable dataTable) where T : new()
        {
            var list = new List<T>();
            foreach (System.Data.DataRow row in dataTable.Rows)
            {
                var item = new T();
                foreach (var prop in typeof(T).GetProperties())
                {
                    if (dataTable.Columns.Contains(prop.Name) && row[prop.Name] != DBNull.Value)
                    {
                        prop.SetValue(item, Convert.ChangeType(row[prop.Name], prop.PropertyType), null);
                    }
                }
                list.Add(item);
            }
            return list;
        }

        public static DataTable ToDataTable<T>(this IEnumerable<T> items, string tableName = "")
        {
            if (string.IsNullOrWhiteSpace(tableName)) tableName = nameof(T);
            DataTable dt = new DataTable(tableName);
            if (items == null || items.Count() == 0) return dt;
            Type entityType = typeof(T);
            PropertyInfo[] properties = entityType.GetProperties();
            foreach (PropertyInfo prop in properties)
            {
                var attribute = prop.GetCustomAttribute(typeof(NoDisplayAttribute), false);
                if (attribute != null) continue; 
                dt.Columns.Add(prop.Name, Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType);
            }
            foreach (T item in items)
            {
                DataRow row = dt.NewRow();
                foreach (PropertyInfo prop in properties)
                {
                    var attribute = prop.GetCustomAttribute(typeof(NoDisplayAttribute), false);
                    if (attribute != null) continue;
                    row[prop.Name] = prop.GetValue(item, null) ?? DBNull.Value;
                }
                dt.Rows.Add(row);
            }
            return dt;
        }


    }
}
