
using Dsw2026Ej14.Data.Interfaces;
using Dsw2026Ej14.Domain.Entities;
using Dsw2026Ej14.Presentation.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej14.Presentation.Presenters
{
    public class AddVehiculosPresenter : IAddVehiculosPresenter
    {
        private readonly IAddVehiculosView _vista;
        private readonly IPersistencia _datos;

        public AddVehiculosPresenter(IAddVehiculosView vista, IPersistencia datos)
        {
            _datos = datos;
            _vista = vista;
            _vista.SetPresenter(this);
            _vista.AgregarVehiculo();
        }

        public List<Sucursal> ObtenerSucursales()
        {
            return _datos.GetSucursales();
        }

        public bool AgregarVehiculoElectrico(string patente, string marca, string modelo, int anio,
            double capacidadCarga, Sucursal sucursal, double kwhBase)
        {
            VehiculoElectrico vehiculo = new VehiculoElectrico(patente, marca, modelo, anio,
                capacidadCarga, sucursal, kwhBase);
            return _datos.AgregarVehiculo(vehiculo);
        }

        public bool AgregarVehiculoCombustible(string patente, string marca, string modelo, int anio,
            double capacidadCarga, Sucursal sucursal, double kilometrosPorLitro, double litrosExtra)
        {
            VehiculoCombustible vehiculo = new VehiculoCombustible(patente, marca, modelo, anio,
                capacidadCarga, sucursal, kilometrosPorLitro, litrosExtra);
            return _datos.AgregarVehiculo(vehiculo);
        }
    }
}
