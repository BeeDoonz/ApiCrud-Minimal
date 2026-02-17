namespace Person.Models;

public class PersonModel
{
    public PersonModel(string name, int idade)
    {
        Name = name;
        Id = Guid.NewGuid();
        Idade = idade;

    }
    public Guid Id { get; init; }
    public string Name { get; private set; }
    public int Idade { get; set; }

    public void ChanceName(string name, int idade)
    {
        Name = name;
        Idade = idade;
    }

    public void SoftDeletePerson()
    {
        Name = "Desativado";
        
    }
}
