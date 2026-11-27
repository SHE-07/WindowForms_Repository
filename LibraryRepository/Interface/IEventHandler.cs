using System;
using System.Collections.Generic;

namespace SQLRepository.LibraryRepository.Interface
{



    /// <summary>
    /// Интерфейс с событиями до которых в процессе разработки мможно привязать или назначить обработddчик
    /// </summary>
    public interface IEventHandler
    {
        event EventHandler<Exception> EventWithException;
        event EventHandler<List<string>> EventWithList;
    }
}
