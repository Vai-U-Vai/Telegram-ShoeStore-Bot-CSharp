using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Shoes_Telegram_bot_WpfApp.ShoesStorage;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Shoes_Telegram_bot_WpfApp.Connect
{
    internal class SqlRepository<TEntity> : IRepository<TEntity> where TEntity : class
    {
        private readonly ApDbContext _context;

        public SqlRepository(ApDbContext context)
        {
            _context = context;
        }

        public async Task<TEntity?> GetByIdAsync(int id)
        {
            return await _context.Set<TEntity>().FindAsync(id);
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync()
        {
            return await _context.Set<TEntity>().ToListAsync();
        }

        public async Task AddAsync(TEntity entity)
        {
            _context.Set<TEntity>().Add(entity);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(TEntity entity)
        {
            _context.Entry(entity).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.Set<TEntity>().FindAsync(id);
            if (entity != null)
            {
                _context.Set<TEntity>().Remove(entity);
                await _context.SaveChangesAsync();
            }
        }

        //    private string BuildSqlQuery(
        //string? desiredSeason,
        //string? desiredGender,
        //string? desiredSize,
        //List<string> desiredNames,
        //List<string> desiredFirms,
        //Func<IQueryable<TEntity>, IQueryable<TEntity>> include)
        //    {
        //        // Динамическое формирование SQL запроса
        //        string sqlQuery = @"
        //    SELECT s.Name AS ShoeName,
        //           STRING_AGG(sz.SizeName, ', ') AS Sizes,
        //           STRING_AGG(st.Name, ', ') AS StoreNames
        //    FROM Shoes s
        //    JOIN ShoeSizes ss ON s.Id = ss.ShoesId
        //    JOIN Sizes sz ON sz.SizeId = ss.SizeId
        //    JOIN Stores st ON st.StoreId = ss.StoreId
        //    WHERE 1=1";

        //        // Добавление параметров к запросу
        //        List<SqlParameter> parameters = new List<SqlParameter>();

        //        if (!string.IsNullOrEmpty(desiredSeason))
        //        {
        //            sqlQuery += " AND i.Season = @Season";
        //            parameters.Add(new SqlParameter("@Season", desiredSeason));
        //        }

        //        if (!string.IsNullOrEmpty(desiredGender))
        //        {
        //            sqlQuery += " AND i.Gender = @Gender";
        //            parameters.Add(new SqlParameter("@Gender", desiredGender));
        //        }

        //        // Пример условия для desiredSize: предположим, что размеры хранятся в таблице Sizes
        //        if (!string.IsNullOrEmpty(desiredSize))
        //        {
        //            sqlQuery += @"
        //        AND EXISTS (
        //            SELECT 1
        //            FROM ShoeSizes ss
        //            JOIN Sizes sz ON sz.SizeId = ss.SizeId
        //            WHERE ss.ShoesId = s.Id
        //            AND sz.SizeName = @DesiredSize
        //        )";
        //            parameters.Add(new SqlParameter("@DesiredSize", desiredSize));
        //        }

        //        // Пример условия для desiredNames: предположим, что названия хранятся в таблице Shoes
        //        if (desiredNames != null && desiredNames.Any())
        //        {
        //            sqlQuery += @"
        //        AND s.Name IN (";
        //            for (int i = 0; i < desiredNames.Count; i++)
        //            {
        //                string paramName = $"@Name{i}";
        //                sqlQuery += paramName;
        //                parameters.Add(new SqlParameter(paramName, desiredNames[i]));
        //                if (i < desiredNames.Count - 1)
        //                    sqlQuery += ", ";
        //            }
        //            sqlQuery += ")";
        //        }

        //        // Пример условия для desiredFirms: предположим, что фирмы хранятся в таблице Shoes
        //        if (desiredFirms != null && desiredFirms.Any())
        //        {
        //            sqlQuery += @"
        //        AND s.Firm IN (";
        //            for (int i = 0; i < desiredFirms.Count; i++)
        //            {
        //                string paramName = $"@Firm{i}";
        //                sqlQuery += paramName;
        //                parameters.Add(new SqlParameter(paramName, desiredFirms[i]));
        //                if (i < desiredFirms.Count - 1)
        //                    sqlQuery += ", ";
        //            }
        //            sqlQuery += ")";
        //        }

        //        // Если задана функция include, применяем её к запросу
        //        if (include != null)
        //        {
        //            var includedQuery = include(_context.Set<TEntity>());
        //            sqlQuery += $" {includedQuery.ToQueryString()}";
        //        }

        //        // Группировка по обуви
        //        sqlQuery += @"
        //    GROUP BY s.Name";

        //        // Возврат сформированного SQL запроса
        //        return sqlQuery;
        //    }

        //private async Task<IEnumerable<TEntity>> ExecuteSqlQueryAsync(string sqlQuery, List<SqlParameter> parameters)
        //{
        //    // Логирование SQL запроса в файл query_log.txt
        //    LogSqlQuery(sqlQuery, parameters);

        //    try
        //    {
        //        // Выполнение запроса к базе данных и получение результатов
        //        var result = await _context.Set<TEntity>()
        //            .FromSqlRaw(sqlQuery, parameters.ToArray())
        //            .ToListAsync();

        //        return result;
        //    }
        //    catch (Exception ex)
        //    {
        //        // Логирование ошибки выполнения запроса, если необходимо
        //        // Обработка исключения или выброс исключения дальше по стеку
        //        throw new Exception("Error executing SQL query", ex);
        //    }
        //}

        // Метод для логирования SQL запроса в файл
        private void LogSqlQuery(string? sqlQuery, List<SqlParameter> parameters)
        {
            try
            {
                // Формирование строки для записи в лог
                var logMessage = new StringBuilder();
                logMessage.AppendLine($"SQL Query executed at {DateTime.UtcNow}");
                logMessage.AppendLine("Query:");
                logMessage.AppendLine(sqlQuery);
                logMessage.AppendLine("Parameters:");
                foreach (var parameter in parameters)
                {
                    logMessage.AppendLine($"{parameter.ParameterName}: {parameter.Value}");
                }
                logMessage.AppendLine(new string('-', 20));

                // Запись строки в файл query_log.txt
                var logFilePath = "query_log.txt";
                using (StreamWriter writer = new StreamWriter(logFilePath, true))
                {
                    writer.WriteLine(logMessage.ToString());
                }
            }
            catch (Exception ex)
            {
                // Логирование ошибки записи лога, если необходимо
                // Обработка исключения или выброс исключения дальше по стеку
                throw new Exception("Error logging SQL query", ex);
            }
        }


        public async Task<IEnumerable<TEntity>> FindAsync(
     string? desiredSeason = null,
     string? desiredGender = null,
     string? desiredSize = null,
     List<string>? desiredNames = null,
     List<string>? desiredFirms = null)
        {
            var sql = new StringBuilder(@"
               SELECT s.Id, s.Article, s.Name, s.Firm, s.Season, s.Gender,s.Picture, s.Title, sz.SizeName,
                ss.QuantityInStock as Quantity, st.Name AS StoreName, st.Location
                FROM Shoes s
                JOIN ShoeSizes ss ON s.Id = ss.ShoesId
                JOIN Sizes sz ON ss.SizeId = sz.SizeId
                JOIN Stores st ON ss.StoreId = st.StoreId
                WHERE 1=1");

            var parameters = new List<object>();

            if (!string.IsNullOrEmpty(desiredSeason))
            {
                sql.Append(" AND s.Season = @Season");
                parameters.Add(new SqlParameter("@Season", desiredSeason));
            }
            if (!string.IsNullOrEmpty(desiredGender))
            {
                sql.Append(" AND s.Gender = @Gender");
                parameters.Add(new SqlParameter("@Gender", desiredGender));
            }
            if (!string.IsNullOrEmpty(desiredSize))
            {
                sql.Append(" AND sz.SizeName = @Size");
                parameters.Add(new SqlParameter("@Size", desiredSize));
            }
            if (desiredNames != null && desiredNames.Any())
            {
                sql.Append(" AND s.Name IN (" + string.Join(",", desiredNames.Select((_, index) => $"@Name{index}")) + ")");
                parameters.AddRange(desiredNames.Select((name, index) => new SqlParameter($"@Name{index}", name)));
            }
            if (desiredFirms != null && desiredFirms.Any())
            {
                sql.Append(" AND s.Firm IN (" + string.Join(",", desiredFirms.Select((_, index) => $"@Firm{index}")) + ")");
                parameters.AddRange(desiredFirms.Select((firm, index) => new SqlParameter($"@Firm{index}", firm)));
            }
            sql.Append(" GROUP BY s.Name, sz.SizeName, s.id, s.Article, s.Firm," +
                " s.Season, s.Gender,s.Picture, s.Title, st.Name, st.Location, ss.QuantityInStock");

            var result = await _context.Set<TEntity>().FromSqlRaw(sql.ToString(), parameters.ToArray()).ToListAsync();
            return result;
        }

        public async Task<IEnumerable<string?>> GetSeasonsNames(string seasonName)
        {
            var result = await _context.Set<Shoes>()
                                .Where(shoe => shoe.Season == seasonName)
                                .Select(shoe => shoe.Name)
                                .Distinct()
                                .ToListAsync();
            return result;
        }
        public async Task<IEnumerable<string?>> GetSeasonsFirms(string seasonName)
        {
            var result = await _context.Set<Shoes>()
                                .Where(shoe => shoe.Season == seasonName)
                                .Select(shoe => shoe.Firm)
                                .Distinct()
                                .ToListAsync();
            return result;
        }

        public async Task<IEnumerable<string?>> GetAllNamesAsync()
        {
            return await _context.Set<Shoes>().Select(shoe => shoe.Name).Distinct().ToListAsync();
        }

        public async Task<IEnumerable<string?>> GetAllFirmsAsync()
        {
            return await _context.Set<Shoes>().Select(shoe => shoe.Firm).Distinct().ToListAsync();
        }

        public async Task<IEnumerable<string?>> GetAccessibleSizesAsync()
        {
            return await _context.Set<Size>().Select(size => size.SizeName).Distinct().ToListAsync();
        }

        public async Task<IEnumerable<ShoeSizeInfo>> GetConditionSizesAsync(int shoeId, string? name, string? gender, string? size, string? firm)
        {
            var parameters = new List<SqlParameter>();
            var sqlQuery = new StringBuilder(@"select
             s.SizeName,
            sh.Gender,            
            STRING_AGG(st.Name, ', ') AS StoreName           
                from Sizes s
                join ShoeSizes ss on s.SizeId = ss.SizeId
                join Stores st on st.StoreId = ss.StoreId
                join Shoes sh on sh.Id = ss.ShoesId
                where 1=1");
            if (name != null)
            {
                sqlQuery.Append(" and sh.Name = @Name");
                parameters.Add(new SqlParameter("@Name", name));
            }
            if (gender != null)
            {
                sqlQuery.Append(" and sh.Gender = @Gender");
                parameters.Add(new SqlParameter("@Gender", gender));
            }
            if (size != null)
            {
                sqlQuery.Append(" and s.SizeName = @SizeName");
                parameters.Add(new SqlParameter("@SizeName", size));
            }
            if (firm != null)
            {
                sqlQuery.Append(" and sh.Firm = @Firm");
                parameters.Add(new SqlParameter("@Firm", firm));
            }
            sqlQuery.Append($" and sh.id = {shoeId}\n");
            sqlQuery.Append("GROUP BY s.SizeName," +
                                        "sh.Gender");
            var result = await _context.Database.SqlQueryRaw<ShoeSizeInfo>(sqlQuery.ToString(), parameters.ToArray()).ToListAsync();

            return result;
        }
        public async Task<IEnumerable<string>> GetStoresByShoeIdAsync(int shoeId)
        {
            var sqlQuery = new StringBuilder(@"
        SELECT DISTINCT st.Name AS StoreName
        FROM Stores st
        JOIN ShoeSizes ss ON st.StoreId = ss.StoreId
        JOIN Shoes sh ON ss.ShoesId = sh.Id
        WHERE sh.Id = @ShoeId");

            var parameters = new List<SqlParameter>
    {
        new SqlParameter("@ShoeId", shoeId)
    };

            var storeNames = await _context.Database.SqlQueryRaw<string>(
                sqlQuery.ToString(), parameters.ToArray()).ToListAsync();

            return storeNames;
        }

    }
}
