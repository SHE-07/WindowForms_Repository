using System;
using System.Collections.Generic;

namespace SQLRepository.LibraryRepository.Interface
{



    /// <summary>
    /// Интерфейс с событиями до которых в процессе разработки мможно привязать или назначить обработчик
    /// </summary>
    public interface IEventHandler
    {
        /// <summary>
        /// Событие отвечающее за передачи объекта "Exception" в подпизчика функции. 
        /// </summary>
        event EventHandler<Exception> EventWithException;
        /// <summary>
        /// Событие отвечающее за передачу коллекции List<string>, в подписчика функции.
        /// </summary>
        event EventHandler<List<string>> EventWithList;
    }
}
