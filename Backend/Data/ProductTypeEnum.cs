using System.Runtime.Serialization;

public enum ProductType
{
    [EnumMember(Value = "stocked")]         Stocked,
    [EnumMember(Value = "fresh_critical")]  FreshCritical,
    [EnumMember(Value = "weight_unique")]   WeightUnique,
    [EnumMember(Value = "climate_sensitive")] ClimateSensitive,
    [EnumMember(Value = "variable_supply")] VariableSupply
}