using System.Data;
using System.Threading.Tasks;

namespace SQLRepository.LibraryRepository.Interface
{
    public interface IDBmanagment
    {
        /// <summary>
        /// Получает шаблон документа из БД по его названию.
        /// </summary>
        byte[] GetDocumentTemplate(string templateName);

        /// <summary>
        /// Метод изменяет нынешнее подключение по ссылке , принимает на вход обьект для изменения и конструктор строки подключения 
        /// </summary>
        void DbConnection();

        /// <summary>
        /// Ассинхронная версия DbConnection
        /// </summary>
        Task DbConnectionAsync();

        /// <summary>
        /// Метод выполняет функцию которая возвращает число
        /// </summary>
        int RequestFunction(string nameFan, string[] parametrs);

        /// <summary>
        /// Асихронная версия метода RequestFunction 
        /// </summary>
        /// <returns>Возвращает число, является результатом запроса</returns>
        Task<int> RequestFunction(string nameFan);

        /// <summary>
        /// Метод выполняет запрос на заполнение данными таблицу
        /// </summary>
        void RequestExcetionForTable(ref DataTable dt, string cmdText, string[] parametrs = null);

        /// <summary>
        /// Метод выполняет запрос на заполнение данными таблицу - асихронный
        /// </summary>
        Task<DataTable> RequestExcetionForTableAsync(DataTable dt, string cmdText, string[] parametrs = null);

        /// <summary>
        /// Метод принимает на вход текст, по которому будет производится замена, 
        /// и массив параметров, элементы массива всталяются в текст команды
        /// </summary>
        string InsertOfParametrs(string textCmd, string[] paramenrsList);

        /// <summary>
        /// Выполняет запрос без возврата данных (синхронно).
        /// Используется для INSERT, UPDATE, DELETE.
        /// </summary>
        /// <param name="sql">SQL-запрос.</param>
        /// <returns>Количество затронутых строк.</returns>
        int ExecuteNonQuery(string sql);

        /// <summary>
        /// Выполняет запрос без возврата данных (асинхронно).
        /// Используется для INSERT, UPDATE, DELETE.
        /// </summary>
        /// <param name="sql">SQL-запрос.</param>
        /// <returns>Количество затронутых строк.</returns>
        Task<int> ExecuteNonQueryAsync(string sql);
    }
}