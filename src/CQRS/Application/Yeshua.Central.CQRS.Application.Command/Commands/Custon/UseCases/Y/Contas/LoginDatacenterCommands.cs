namespace Command.UseCase;

public partial record LoginOutputCommand
{
    public List<string> DatacenterPermissions { get; set; } = [];
}
