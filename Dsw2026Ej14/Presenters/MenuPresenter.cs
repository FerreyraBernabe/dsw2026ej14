using Dsw2026Ej14.Presentation.Interfaces;
using Dsw2026Ej14.Presentation.Views;
using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej14.Presentation.Presenters
{
    public class MenuPresenter :IMenuPresenter
    {
        private readonly IMenuView _vista;
        private readonly GestorPresenters _gestor;
        public MenuPresenter(IMenuView vista, GestorPresenters gestor) 
        {
            _vista = vista;
            _gestor = gestor;
            _vista.SetPresentador(this);
            _vista.DibujarMenu();
        }
        public void ListarVehiculos()
        {
            _gestor.NavegarA<IListarVehiculosPresenter>();
        }
        public void AddVehiculos() 
        {
            _gestor.NavegarA<IAddVehiculosPresenter>();
        }

    }
}
