using Dsw2026Ej14.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej14.Presentation.Interfaces
{
    public interface IAddVehiculosView
    {
        void AgregarVehiculo();
        void SetPresenter(IAddVehiculosPresenter presenter);
    }
}
