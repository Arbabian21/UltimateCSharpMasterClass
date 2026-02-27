Console.WriteLine("Create a new cookie recipe! Available ingredients are:");








public interface IIngredient
{
    public int Id { get; }
    public string Name { get; }
    public abstract string PreparationInstructions => "Add to other ingredeients."
}

public abstract class Flour : IIngredient
{
    public abstract int Id { get; }
    public abstract string Name { get; }
    public virtual string PreparationInstructions => "Sieve " + base.PreparationInstructions();
}

public class Wheat : Flour
{
    public override int Id { get; } = 1;
    public override string Name { get; } = "Wheat";
}
public class Coconut : Flour
{
    public override int Id { get; } = 2;
    public override string Name { get; } = "Wheat";
}
public class Butter : IIngredient
{
    public int Id { get; } = 1;
    public string Name { get; } = "Wheat";
    public string PreparationInstructions { get; }
}
public class Chocolate : IIngredient
{
    public int Id { get; } = 1;
    public string Name { get; } = "Wheat";
    public string preparationInstructions { get; }
}
public class Sugar : IIngredient
{
    public int Id { get; } = 1;
    public string Name { get; } = "Wheat";
    public string preparationInstructions { get; }
}
public class Cardamom : IIngredient
{
    public int Id { get; } = 1;
    public string Name { get; } = "Wheat";
    public string preparationInstructions { get; }
}
public class Cinnamon : IIngredient
{
    public int Id { get; } = 1;
    public string Name { get; } = "Wheat";
    public string preparationInstructions { get; }
}
public class Cocoa : IIngredient
{
    public int Id { get; } = 1;
    public string Name { get; } = "Wheat";
    public string preparationInstructions { get; }
}