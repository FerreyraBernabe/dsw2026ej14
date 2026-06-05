using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej14.Presentation.Presenters
{
    public class GestorPresenters
    {
        private readonly IServiceProvider _provider;
        public GestorPresenters(IServiceProvider provider) 
        {
            _provider = provider;   
        }
        public void NavegarA<T>() 
        {
            _ = _provider.GetService(typeof(T));
        }
    }
}
