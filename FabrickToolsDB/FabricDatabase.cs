using SQLRepository.LibraryRepository;
using SQLRepository.LibraryRepository.Interface;
using SQLRepository.LibraryRepository.PostgreSQL;
using System;
using System.Collections.Generic;

namespace SQLRepository.FabrickToolsDB
{
    public static class FabricDatabase
    {
        /// <summary>
        /// Метод который по типу СУБД выдает определенный интерфейс для работы с базой
        /// </summary>
        /// <param name="bmanagment"></param>
        /// <param name="handler"></param>
        /// <param name="dbString"></param>
        /// <param name="databaseType"></param>
        /// <param name="keyValuePairs"></param>
        /// <exception cref="ArgumentNullException"></exception>
        public static void GetDBmanagment(
            ref IDBmanagment bmanagment,
            ref IEventHandler handler,
            ref IDbStringConnectionBuilder connectionBuilder,
            string databaseType,
            Dictionary<string, string> keyValuePairs
            )
        {

            if (keyValuePairs == null)
            {
                throw new ArgumentNullException("keyValuePairs - список с параметрами для командной строки пуст ");

            }
            switch (databaseType)
            {
                case "PostgreSQL":
                    var conncmd = new PostgreSQLStringBiulder(keyValuePairs);
                    var r = new PostgreSQLToolsManagment((PostgreSQLStringBiulder)conncmd);
                    bmanagment = (IDBmanagment)r;
                    handler = (IEventHandler)r;
                    connectionBuilder = (IDbStringConnectionBuilder)conncmd;

                    break;
            }
        }
    }
}
