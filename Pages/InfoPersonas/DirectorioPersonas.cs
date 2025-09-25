using BlazorServer.Modelos;

namespace BlazorServer.Pages.InfoPersonas
{
    public partial class DirectorioPersonas
    {
        public List<Persona> Personas { get; set; }
        public DirectorioPersonas()
        {
            Personas = new List<Persona>
            {
                new Persona
                {
                    Name = "Juan",
                    Apellido1 = "Rodriguez",
                    Apellido2 = "Martinez",
                    direcciones = new List<Direcciones>
                    {
                        new Direcciones
                        {
                            TipoDireccion = " Casa propia ",
                            Calle = "Jose Antonio Diaz, Col Centro",
                            NumeroExterior = "269",
                            NumeroInterior = "",
                            Ciudad = "Colima"
                        },
                        new Direcciones
                        {
                            TipoDireccion = " Trabajo ",
                            Calle = " Acapulco",
                            NumeroExterior = "22",
                            NumeroInterior = "22-A",
                            Ciudad = "Villa de Álvarez"
                        }
                    }
                },
                new Persona 
                {
                    Name = "Lupita",
                    Apellido1 = "Ramírez",
                    Apellido2 = "Martinez",
                    direcciones = new List<Direcciones>()
                    {
                    new Direcciones
                    {
                            TipoDireccion = " Casa",
                            Calle = " Calle 20",
                            NumeroExterior = "21",
                            NumeroInterior = "23-B",
                            Ciudad = "Manzanillo"
                    }
                }
            },
            new Persona
            {
                Name = "Alexander",
                Apellido1= "Castaño",
                Apellido2= "López",
                direcciones = new List<Direcciones>()
            }
            };
        }
    }
}
