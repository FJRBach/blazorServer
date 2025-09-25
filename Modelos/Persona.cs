namespace BlazorServer.Modelos
{
    public class Persona
    {
        public string Name { get; set; }
        public string Apellido1 { get; set; }
        public string Apellido2 { get; set; }

        public List<Direcciones> direcciones { get; set; }

    }
}
