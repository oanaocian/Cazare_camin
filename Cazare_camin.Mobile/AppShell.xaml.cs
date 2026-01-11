using Cazare_camin.Mobile.Views;

namespace Cazare_camin.Mobile;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        
        // Register routes for detail pages
        Routing.RegisterRoute("studentDetail", typeof(StudentDetailPage));
        Routing.RegisterRoute("caminDetail", typeof(CaminDetailPage));
        Routing.RegisterRoute("cameraDetail", typeof(CameraDetailPage));
        Routing.RegisterRoute("aplicareDetail", typeof(AplicareDetailPage));
        Routing.RegisterRoute("alocareDetail", typeof(AlocareDetailPage));
        Routing.RegisterRoute("plataDetail", typeof(PlataDetailPage));
    }
}
