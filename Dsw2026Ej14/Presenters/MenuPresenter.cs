using Dsw2026Ej14.Presentation.Views;
using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej14.Presentation.Presenters
{
    public class MenuPresenter
    {
        private MenuView _vista;
        public MenuPresenter(MenuView vista) 
        {
            _vista = vista;
        }
        public void ListarVehiculos()
        {
            _ = new ListarVehiculosView();
        }
        public void AddVehiculos() 
        {
            _ = new AddVehiculosView();
        }

    }
}
