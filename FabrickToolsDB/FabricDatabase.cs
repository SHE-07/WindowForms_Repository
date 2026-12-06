using SQLRepository.LibraryRepository.Interface;
using SQLRepository.LibraryRepository.PostgreSQL;
using System;
using System.Collections.Generic;

namespace SQLRepository.FabrickToolsDB
{
    public static class FabricDatabase
    {
        /// <summary>
        ///     Метод, отвечающий за присваивание интерфейсам, интерфейс для взаимодействия с базой данной.
        /// </summary>
        /// <param name="bmanagment"></param>
        /// <param name="handler"></param>
        /// <param name="connectionBuilder"></param>
        /// <param name="databaseType"></param>
        /// <param name="keyValuePairs"></param>
        /// <exception cref="ArgumentNullException"></exception>
        public static void GetDBmanagment( 
            ref IDBmanagment bmanagment, 
            ref IEventHandler handler, 
            ref IDbStringConnectionBuilder connectionBuilder, 
            string databaseType, 
            Dictionary<string, string> keyValuePairs)
        {
            if (keyValuePairs.Equals(null))
            {
                throw new ArgumentNullException("Cписок с параметрами для командной строки пуст ");
            }
            if (bmanagment.Equals(null))
            {
                throw new ArgumentNullException("Ссылка на переменную интерфейса для управления БД - Пуст !");
            }
            if (handler.Equals(null))
            {
                throw new ArgumentNullException("Ссылка на переменную интерфейса для событий   БД - Пуст !");
            }
            if (connectionBuilder.Equals(null))
            {
                throw new ArgumentNullException("Ссылка на переменную интерфейса для управления строкой подключения  БД - Пуст !");
            }
            if (string.IsNullOrEmpty(databaseType))
            {
                throw new ArgumentNullException("Тип СУБД не выбран - ошибка !");
            }
            switch (databaseType)
            {
                case "PostgreSQL":
                    var ObjectStringConnection = new PostgreSQLStringBiulder(keyValuePairs);
                    var ObgectToolsManagment = new PostgreSQLToolsManagment((PostgreSQLStringBiulder)ObjectStringConnection);
                    bmanagment = (IDBmanagment)ObgectToolsManagment;
                    handler = (IEventHandler)ObgectToolsManagment;
                    connectionBuilder = (IDbStringConnectionBuilder)ObjectStringConnection;
                    break;
            }
        }
    }
}
