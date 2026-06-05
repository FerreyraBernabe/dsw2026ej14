using Dsw2026Ej14.Data;
using Dsw2026Ej14.Data.Interfaces;
using Dsw2026Ej14.Presentation.Interfaces;
using Dsw2026Ej14.Presentation.Presenters;
using Dsw2026Ej14.Presentation.Views;
using Microsoft.Extensions.DependencyInjection;
using System.ComponentModel.DataAnnotations;

namespace Dsw2026Ej14.Presentation
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region config D.I
            var services = new ServiceCollection(); //Este sería el container DI que menciona la bibliografía
            services.AddTransient<IMenuView, MenuView>();
            services.AddTransient<IMenuPresenter, MenuPresenter>();
            services.AddTransient<IListarVehiculosView, ListarVehiculosView>();
            services.AddTransient<IListarVehiculosPresenter, ListarVehiculosPresenter>();
            services.AddTransient<IAddVehiculosPresenter, AddVehiculosPresenter>();
            services.AddTransient<IAddVehiculosView, AddVehiculosView>();
            services.AddSingleton<GestorPresenters>();
            services.AddSingleton<IPersistencia, Persistencia>();

            //Resolver instancia o dependencia
            var provider  = services.BuildServiceProvider();
            var gestor = provider.GetService<GestorPresenters>();
            var data = provider.GetService<IPersistencia>();
            data.InicializarDatos();
            gestor.NavegarA<IMenuPresenter>();
            #endregion

        }
    }
}
