using SchoolApp.Repository.Implement;
using SchoolApp.Services.Implement;
using SchoolApp.View;

class Program
{
    static void Main(string[] args)
    {
        var repo = new EtudiantRepositoryImpl();
        var service = new EtudiantServiceImpl(repo);
        var view = new ConsoleView(service);

        view.Demarrer();
    }
}
