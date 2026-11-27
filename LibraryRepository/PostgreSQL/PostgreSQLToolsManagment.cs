using Npgsql;
using SQLRepository.LibraryRepository.Interface;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace SQLRepository.LibraryRepository.PostgreSQL
{
    public class PostgreSQLToolsManagment : IEventHandler, IDBmanagment
    {
        private PostgreSQLStringBiulder postgreSQLStringBiulder1 = new PostgreSQLStringBiulder();
        private NpgsqlConnectionStringBuilder keyValuePairs = new NpgsqlConnectionStringBuilder();
        private NpgsqlConnection connection = new NpgsqlConnection();
        private NpgsqlTransaction transaction;

        public event EventHandler<Exception> EventWithException;
        public event EventHandler<List<string>> EventWithList;

        public PostgreSQLToolsManagment(PostgreSQLStringBiulder postgreSQLStringBiulder)
        {
            if (postgreSQLStringBiulder == null)
            {
                var ex = new ArgumentNullException("Объект 'КонструкторСтрокиПодключения' пуст ! Остановка выполнения !");
                this.EventWithException?.Invoke(this, ex);
                throw ex;
            }

            this.postgreSQLStringBiulder1 = postgreSQLStringBiulder;
            this.connection.ConnectionString = postgreSQLStringBiulder1.ToString();
        }
        /// <summary>
        /// Безопасное открытие соединения (с проверкой состояния)
        /// </summary>
        public void DbConnection()
        {
            if (this.connection == null)
            {
                throw new ArgumentNullException("connection свойство пустое !");
            }
           
            try
            {
                if (this.connection.State != ConnectionState.Open)
                {
                    this.connection.ConnectionString = this.postgreSQLStringBiulder1.ToString();
                    this.connection.Open();
                }

                if (this.transaction == null)
                {
                    this.transaction = this.connection.BeginTransaction();
                }
            }
            catch (Exception ex)
            {
                this.EventWithException?.Invoke(this, ex);
                throw;
            }
        }

        /// <summary>
        /// Безопасное асинхронное открытие соединения
        /// </summary>
        public async Task DbConnectionAsync()
        {
            if (this.connection == null)
            {
                throw new ArgumentNullException("connection свойство пустое !");
            }
            try
            {
                if (this.connection.State != ConnectionState.Open)
                {
                    this.connection.ConnectionString = this.postgreSQLStringBiulder1.ToString();
                    await this.connection.OpenAsync();
                }

                if (this.transaction == null)
                {
                    this.transaction = this.connection.BeginTransaction();
                }
            }
            catch (Exception ex)
            {
                this.EventWithException?.Invoke(this, ex);
                throw;
            }
        }

        /// <summary>
        /// Закрывает соединение и освобождает ресурсы
        /// </summary>
        public void CloseConnection()
        {
            try
            {
                if (this.transaction != null)
                {
                    this.transaction.Dispose();
                    this.transaction = null;
                }

                if (this.connection != null && this.connection.State == ConnectionState.Open)
                {
                    this.connection.Close();
                }
            }
            catch (Exception ex)
            {
                this.EventWithException?.Invoke(this, ex);
            }
        }

        public byte[] GetDocumentTemplate(string templateName)
        {
            if (string.IsNullOrEmpty(templateName))
            {
                throw new ArgumentNullException("Имя шаблона пустое!");
            }

            try
            {
                this.DbConnection();
                string sql = "SELECT cn_file FROM contract WHERE cn_name = @template_name LIMIT 1;";

                using (var cmd = new NpgsqlCommand(sql, this.connection, this.transaction))
                {
                    cmd.Parameters.AddWithValue("@template_name", templateName);
                    object result = cmd.ExecuteScalar();

                    if (result == null || result == DBNull.Value)
                    {
                        throw new Exception($"Шаблон '{templateName}' не найден в базе данных (или поле cn_file пустое)!");
                    }
                    return (byte[])result;
                }
            }
            catch (Exception ex)
            {
                this.EventWithException?.Invoke(this, ex);
                throw;
            }
            finally
            {
                this.CloseConnection();
            }
        }

        public bool DbConnectionBool(string str)
        {
            if (string.IsNullOrEmpty(str))
            {
                throw new ArgumentNullException("str параметр пуст !");
            }
            try
            {
                using (NpgsqlConnection testConnection = new NpgsqlConnection(str))
                {
                    testConnection.Open();
                    return testConnection.State == ConnectionState.Open;
                }
            }
            catch (Exception ex)
            {
                this.EventWithException?.Invoke(this, ex);
                throw;
            }
        }

        public int RequestFunction(string nameFan, string[] parametrs)
        {
            if (nameFan == null) throw new ArgumentNullException("текст команды пуст !");

            try
            {
                this.DbConnection();
                string sql = $"SELECT {nameFan}();";

                using (var cmd = new NpgsqlCommand(sql, this.connection, this.transaction))
                {
                    int result = cmd.ExecuteNonQuery();
                    this.transaction.Commit();
                    return result;
                }
            }
            catch (Exception ex)
            {
                if (this.transaction != null) this.transaction.Rollback();
                this.EventWithException?.Invoke(this, ex);
                throw;
            }
            finally
            {
                this.CloseConnection();
            }
        }

        public async Task<int> RequestFunction(string nameFan)
        {
            if (nameFan == null) throw new ArgumentNullException("текст команды пуст !");

            try
            {
                await this.DbConnectionAsync();
                string sql = $"SELECT {nameFan}();";

                using (var cmd = new NpgsqlCommand(sql, this.connection, this.transaction))
                {
                    int result = await cmd.ExecuteNonQueryAsync();
                    await this.transaction.CommitAsync();
                    return result;
                }
            }
            catch (Exception ex)
            {
                if (this.transaction != null) await this.transaction.RollbackAsync();
                this.EventWithException?.Invoke(this, ex);
                throw;
            }
            finally
            {
                this.CloseConnection();
            }
        }

        public byte[] RequestFunctionBytes(string nameFan, string[] parametrs)
        {
            if (nameFan == null) throw new ArgumentNullException("текст команды пуст !");

            try
            {
                this.DbConnection();
                string sql = $"SELECT {nameFan}();";

                using (var cmd = new NpgsqlCommand(sql, this.connection, this.transaction))
                {
                    object result = cmd.ExecuteScalar();
                    this.transaction.Commit();
                    return (byte[])result;
                }
            }
            catch (Exception ex)
            {
                if (this.transaction != null) this.transaction.Rollback();
                this.EventWithException?.Invoke(this, ex);
                throw;
            }
            finally
            {
                this.CloseConnection();
            }
        }

        public async Task<byte[]> RequestFunctionBytesAsync(string nameFan, string[] parametrs)
        {
            if (nameFan == null) throw new ArgumentNullException("текст команды пуст !");

            try
            {
                await this.DbConnectionAsync();
                string sql = $"SELECT {nameFan}();";

                using (var cmd = new NpgsqlCommand(sql, this.connection, this.transaction))
                {
                    object result = await cmd.ExecuteScalarAsync();
                    await this.transaction.CommitAsync();
                    return (byte[])result;
                }
            }
            catch (Exception ex)
            {
                if (this.transaction != null) await this.transaction.RollbackAsync();
                this.EventWithException?.Invoke(this, ex);
                throw;
            }
            finally
            {
                this.CloseConnection();
            }
        }

        public void RequestExcetionForTable(ref DataTable dt, string cmdText, string[] parametrs = null)
        {
            if (string.IsNullOrEmpty(cmdText)) throw new ArgumentNullException("Параметр text cmd имеет null значение");

            try
            {
                this.DbConnection();

                string finalSql = parametrs == null ? cmdText : this.InsertOfParametrs(cmdText, parametrs);

                using (var cmd = new NpgsqlCommand(finalSql, this.connection, this.transaction))
                using (var reader = cmd.ExecuteReader())
                {
                    dt.Load(reader);
                }

                this.transaction.Commit();
            }
            catch (Exception ex)
            {
                if (this.transaction != null) this.transaction.Rollback();
                EventWithException?.Invoke(this, ex);
                throw;
            }
            finally
            {
                this.CloseConnection();
            }
        }

        public async Task<DataTable> RequestExcetionForTableAsync(DataTable dt, string cmdText, string[] parametrs = null)
        {
            if (string.IsNullOrEmpty(cmdText)) throw new ArgumentNullException("Параметр text cmd имеет null значение");

            try
            {
                await this.DbConnectionAsync();

                string finalSql = parametrs == null ? cmdText : this.InsertOfParametrs(cmdText, parametrs);

                using (var cmd = new NpgsqlCommand(finalSql, this.connection, this.transaction))
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    dt.Load(reader);
                }

                await this.transaction.CommitAsync();
                return dt;
            }
            catch (Exception ex)
            {
                if (this.transaction != null) await this.transaction.RollbackAsync();
                EventWithException?.Invoke(this, ex);
                throw;
            }
            finally
            {
                this.CloseConnection();
            }
        }

        /// <summary>
        /// Выполняет запрос без возврата данных (синхронно).
        /// Используется для INSERT, UPDATE, DELETE.
        /// </summary>
        public int ExecuteNonQuery(string sql)
        {
            if (string.IsNullOrEmpty(sql)) throw new ArgumentNullException("SQL-запрос пуст.");

            try
            {
                this.DbConnection();

                using (var cmd = new NpgsqlCommand(sql, this.connection, this.transaction))
                {
                    int result = cmd.ExecuteNonQuery();
                    this.transaction.Commit();
                    return result;
                }
            }
            catch (Exception ex)
            {
                if (this.transaction != null) this.transaction.Rollback();
                this.EventWithException?.Invoke(this, ex);
                throw;
            }
            finally
            {
                this.CloseConnection();
            }
        }

        /// <summary>
        /// Выполняет запрос без возврата данных (асинхронно).
        /// Используется для INSERT, UPDATE, DELETE.
        /// </summary>
        public async Task<int> ExecuteNonQueryAsync(string sql)
        {
            if (string.IsNullOrEmpty(sql)) throw new ArgumentNullException("SQL-запрос пуст.");

            try
            {
                await this.DbConnectionAsync();

                using (var cmd = new NpgsqlCommand(sql, this.connection, this.transaction))
                {
                    int result = await cmd.ExecuteNonQueryAsync();
                    await this.transaction.CommitAsync();
                    return result;
                }
            }
            catch (Exception ex)
            {
                if (this.transaction != null) await this.transaction.RollbackAsync();
                this.EventWithException?.Invoke(this, ex);
                throw;
            }
            finally
            {
                this.CloseConnection();
            }
        }

        public string InsertOfParametrs(string textCmd, string[] paramenrsList)
        {
            if (string.IsNullOrEmpty(textCmd))
                throw new Exception("Парметр textCmd - пуст, проверьте указание параметра и повторите попытку !");

            if (paramenrsList == null || paramenrsList.Length == 0)
                throw new Exception("Список параметров paramenrsList - пуст, проверьте указание параметра и повторите попытку !");

            int countAt = textCmd.Count(c => c == '@');
            if (countAt != paramenrsList.Length)
                throw new Exception("Количество спец-элементов в строке и кол-во парметров, не одинаковое кол-во !");

            for (int i = 0; i < paramenrsList.Length; i++)
            {
                textCmd = textCmd.Replace($"@{i + 1}", paramenrsList[i]);
            }
            return textCmd;
        }
    }
}