namespace BlazorDragonBallApi.Models
{
    public class Character
    {
        public string Name { get; set; }

        public Planet OriginPlanet { get; set; }

        public List<Transformation> Transformations { get; set; }
    }

    public class Planet
    {
        public string Name { get; set; }
    }

    public class Transformation
    {
        public string Name { get; set; }
    }
}