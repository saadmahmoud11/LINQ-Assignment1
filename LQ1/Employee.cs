namespace LQ1;

public class Employee : IComparable<Employee>
{
    public int CompareTo(Employee? other)
    {
        if (other is null) return 1;
        return this.Id.CompareTo(other?.Id);
    }

    public int Id { get; set; }
    public string Name { get; set; }
    public decimal Salary { get; set; }

    public override string ToString() =>
         $"Id: {Id}, Name: {Name}, Salary: {Salary}";

    public override bool Equals(object? obj)
    {
        var emp = obj as Employee;
        if (emp == null)
            return false;
        return this.Id == emp.Id &&
               this.Name == emp.Name &&
               this.Salary == emp.Salary;
    }
    public override int GetHashCode()
    {
        return HashCode.Combine(Id, Name, Salary);
    }
    

}
